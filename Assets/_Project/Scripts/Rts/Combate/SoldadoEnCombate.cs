using UnityEngine;
using SP.Ai;
using SP.Core;

namespace SP.Rts
{
    // Un soldado en combate: decide cada paso del director y se mueve y tira cada cuadro (como conducta de su cerebro, que
    // mientras lo lleva queda pasivo: no persigue ni sensa). Las granadas las tira y las esquiva siempre el, no el cerebro.
    public sealed class SoldadoEnCombate : IConductaConGranadas
    {
        const float Llegada = 0.4f, Punteria = 15f;

        readonly CombateRts combate;
        readonly RtsUnidad u;
        readonly TiroDeFrancotirador tirador;
        readonly EsquivaDeGranada esquiva = new EsquivaDeGranada();
        readonly CaminoDeCombate camino = new CaminoDeCombate();
        readonly IConductaDeIA anterior;
        RtsUnidad enemigo;
        Vector3? masCercano;
        Vector3 puesto, destino, ancla, llegada;
        Orden orden;
        bool tienePuesto, llego, retirado, hayTiro, cumplioOrden;
        float sinBlanco, flanqueado, sinTiro, enElPuesto, enCamino, sinGolpes = 99f, reintento, proximaGranada, sinTiroSuelto;
        int vida;

        public float UltimoTiroDeFrancotirador => tirador != null ? tirador.UltimoTiro : -100f;

        public bool Tomado { get; private set; }

        public SoldadoEnCombate(CombateRts combate, RtsUnidad u)
        {
            this.combate = combate;
            this.u = u;
            vida = u.Salud.Current;
            destino = ancla = u.Posicion;
            if (u.Tipo == TipoDeUnidad.Francotirador) tirador = new TiroDeFrancotirador(combate, u);
            anterior = u.Soldado.Brain.Conducta;
            u.Soldado.Brain.Conducta = this;
        }

        public float FactorDeDano =>
            !Tomado ? 1f
            : orden == Orden.Mover ? RtsCatalogo.DanoAvanzando
            : tienePuesto && llego ? RtsCatalogo.DanoACubierto
            : tienePuesto && sinGolpes < 3f ? RtsCatalogo.DanoAvanzando : 1f;

        float Alcance => u.Ficha.Alcance;
        static float Plano(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }

        // Para el diagnostico de la simulacion.
        public string Describir() => $"{u.Tipo} {orden} tomado={Tomado} puesto={tienePuesto} llego={llego} tiro={hayTiro} d={(enemigo != null ? Plano(u.Posicion, enemigo.Posicion) : -1f):0} bal={u.Soldado.Weapon.CurrentAmmo} pos={u.Posicion.x:0.0},{u.Posicion.z:0.0} spot={puesto.x:0.0},{puesto.z:0.0} camino={enCamino:0} {tirador?.Describir()}";

        // ------------------------------------------------------------ cada paso del director
        public bool Decidir(float dt)
        {
            if (u.Orden != orden || (u.Destino - destino).sqrMagnitude > 1f) NuevaOrden();
            int v = u.Salud.Current;
            sinGolpes = v < vida ? 0f : sinGolpes + dt;
            vida = v;
            if (orden == Orden.Recolectar || orden == Orden.Construir) { Soltar(); return false; }
            Apuntar();
            float d = enemigo != null ? Plano(u.Posicion, enemigo.Posicion) : float.MaxValue;
            // Avanzando se busca cobertura antes de estar encima; quieto o en marcha, recien a tiro.
            float entrada = orden == Orden.AtacarMover || orden == Orden.Patrullar || orden == Orden.Quieto ? Alcance + RtsCatalogo.AnticipoDeCobertura : Alcance;
            bool aTiro = d <= (Tomado ? entrada + 1f : entrada);
            if (!Tomado)
            {
                if (!(aTiro && hayTiro) && !(orden == Orden.Mover && sinGolpes < 3f && enemigo != null)) return false;
                Tomar();
            }
            // En marcha la orden manda: solo se suelta al llegar o cuando ya no hay pelea.
            sinBlanco = aTiro || tienePuesto && !llego ? 0f : sinBlanco + dt;
            if (sinBlanco >= RtsCatalogo.SegundosSinBlanco || enemigo == null && orden == Orden.Atacar) { Soltar(); return false; }
            if (orden == Orden.Mover || orden == Orden.AtacarMover) Llegar();
            sinTiroSuelto = !hayTiro && !tienePuesto ? sinTiroSuelto + dt : 0f;
            if (orden != Orden.Mover && enemigo != null) { Puesto(dt); Granada(); }
            return true;
        }

        void NuevaOrden()
        {
            orden = u.Orden; destino = u.Destino;
            // Un punto pedido sobre un muro no se alcanza: se camina al piso mas cercano.
            llegada = UnityEngine.AI.NavMesh.SamplePosition(destino, out var piso, 3f, UnityEngine.AI.NavMesh.AllAreas) ? piso.position : destino;
            // Al cumplir la orden de ir, el puesto se busca junto al punto pedido.
            cumplioOrden = false;
            ancla = u.Posicion;
            retirado = false;
            if (tienePuesto) combate.Motivos[0]++;
            SoltarPuesto();
        }

        void Llegar()
        {
            if (Plano(u.Posicion, llegada) >= u.Radio + 1f) { if (!tienePuesto) ancla = u.Posicion; return; }
            u.Orden = orden = Orden.Quieto;
            ancla = destino;
            cumplioOrden = true;
        }

        // El enemigo a la vista mas cercano, con preferencia por el que tiene tiro.
        void Apuntar()
        {
            var director = combate.Director;
            if (orden == Orden.Atacar)
            {
                enemigo = u.Objetivo is RtsUnidad o && o.Viva && o.Soldado != null ? o : null;
                hayTiro = enemigo != null && Linea(enemigo);
                return;
            }
            RtsUnidad cercano = null, conTiro = null;
            // Lo que ve el bando en la pelea, no solo el soldado: los de atras tambien se cubren y avanzan de a saltos.
            float radio = Mathf.Max(u.Ficha.Vision, RtsCatalogo.RadioDeLaPelea), dc = radio * radio, dt = dc;
            var lista = director.Unidades;
            var niebla = director.Niebla(u.Bando);
            for (int i = 0; i < lista.Count; i++)
            {
                var o = lista[i];
                if (o.Bando == u.Bando || o.Soldado == null || !o.Viva || !niebla.Visible(o.Posicion)) continue;
                float x = (o.Posicion - u.Posicion).sqrMagnitude;
                if (x < dc) { dc = x; cercano = o; }
                if (x < dt && Linea(o)) { dt = x; conTiro = o; }
            }
            // No cambiar de blanco por nada: el actual sigue si tiene tiro y no hay otro bastante mas cerca.
            if (enemigo != null && enemigo.Viva && enemigo != conTiro && enemigo.Soldado != null && niebla.Visible(enemigo.Posicion)
                && (enemigo.Posicion - u.Posicion).sqrMagnitude < dt * 1.5f && Linea(enemigo)) conTiro = enemigo;
            enemigo = conTiro != null ? conTiro : cercano;
            masCercano = cercano != null ? cercano.Posicion : (Vector3?)null;
            hayTiro = conTiro != null;
        }

        bool Linea(RtsUnidad o) => NavService.HayLineaDeTiro(u.Posicion + Vector3.up * Coberturas.AlturaDeLaBocaDePie, Coberturas.PuntoDeTiro(o.Soldado), u.Raiz, o.Raiz);

        void Puesto(float dt)
        {
            var e = enemigo.Posicion;
            float d = Plano(u.Posicion, e);
            if (ReglasDeCombate.DebeRetirarse(u.Salud.Current, u.Salud.MaxHealth, retirado, orden)
                && combate.Cobertura.Buscar(u.Soldado.Id, u.Posicion, u.Posicion, RtsCatalogo.RadioDeCobertura, e, d + 4f, d + 30f, out var atras))
            {
                retirado = true;
                combate.Retiradas++;
                Ocupar(atras);
                return;
            }
            if (tienePuesto)
            {
                // Si no logra llegar (camino tapado) lo deja.
                if (!llego) { enCamino += dt; if (enCamino > 8f) { combate.Motivos[1]++; Debug.Log($"[trabado] {Describir()} y={u.Posicion.y:0.0} {camino.Describir()} marcha={orden}"); SoltarPuesto(); } return; }
                enElPuesto += dt;
                var estado = combate.Cobertura.Evaluar(puesto, e);
                // Flanqueado: el blanco o el enemigo mas cercano ya no tienen el obstaculo de por medio.
                bool expuesto = estado == EstadoDeCobertura.Descubierto || masCercano.HasValue && !combate.Cobertura.Tapa(puesto, masCercano.Value);
                flanqueado = expuesto ? flanqueado + dt : 0f;
                sinTiro = !hayTiro || d > Alcance ? sinTiro + dt : 0f;
                if (!ReglasDeCombate.DebeReubicarse(flanqueado, sinTiro, enElPuesto)) return;
                // Se muda solo si hay adonde: flanqueado sin otro puesto, aguanta; sin tiro y sin otro, sale a buscarlo.
                if (!combate.PuedeBuscar()) return;
                combate.Motivos[sinTiro >= RtsCatalogo.SegundosSinTiro ? 2 : 3]++;
                if (Elegir(e, d, out var otro) && Plano(otro, puesto) > ModeloDeCobertura.SeparacionEntrePuestos) Ocupar(otro);
                else if (sinTiro >= RtsCatalogo.SegundosSinTiro) SoltarPuesto();
                else flanqueado = 0f;
                return;
            }
            reintento -= dt;
            if (reintento > 0f || !combate.PuedeBuscar()) return;
            reintento = 1f;
            if (Elegir(e, d, out var p)) { combate.Motivos[4]++; Ocupar(p); }
        }

        bool Elegir(Vector3 e, float d, out Vector3 p)
        {
            float radio = orden == Orden.Mantener ? 1.5f : cumplioOrden ? RtsCatalogo.RadioAlLlegar : RtsCatalogo.RadioDeCobertura;
            var modelo = combate.Cobertura;
            // No meterse encima del enemigo para cubrirse.
            float minima = Mathf.Max(4f, Mathf.Min(d - 1f, Alcance * 0.6f));
            if (modelo.Buscar(u.Soldado.Id, u.Posicion, ancla, radio, e, minima, Alcance, out p, otro: masCercano)) return true;
            // Sin puesto a tiro y todavia lejos: avanza de cobertura en cobertura (espera tapado en la segunda linea).
            return d > Alcance && orden != Orden.Mantener && modelo.Buscar(u.Soldado.Id, u.Posicion, ancla, radio, e, Alcance * 0.6f, d - 1f, out p, otro: masCercano);
        }

        void Ocupar(Vector3 p)
        {
            puesto = p; tienePuesto = true; llego = false;
            flanqueado = sinTiro = enElPuesto = enCamino = 0f;
            combate.Cobertura.Reservar(u.Soldado.Id, p);
        }

        void SoltarPuesto()
        {
            if (tienePuesto) combate.Cobertura.Soltar(u.Soldado.Id);
            tienePuesto = llego = false;
        }

        void Granada()
        {
            var director = combate.Director;
            var arma = u.Soldado.Weapon;
            int b = (int)u.Bando;
            if (arma == null || director.Tiempo < combate.GranadaDelBando[b] || director.Tiempo < proximaGranada) return;
            var e = enemigo.Posicion;
            combate.Contar(u, e, RtsCatalogo.RadioDeGrupo, out int juntos, out _);
            combate.Contar(u, e, SP.Combat.Granada.RadioDeExplosion + 1f, out _, out int propios);
            bool aCubierto = combate.Cobertura.Evaluar(e, u.Posicion) == EstadoDeCobertura.Cubierto;
            if (!ReglasDeCombate.PuedeGranada(director.Tiempo, combate.GranadaDelBando[b], proximaGranada, Plano(u.Posicion, e), juntos, aCubierto, propios, arma.Granadas)) return;
            if (!u.Soldado.Brain.OrdenLanzarGranada(e)) { proximaGranada = director.Tiempo + 2f; return; }
            combate.GranadaDelBando[b] = director.Tiempo + RtsCatalogo.SegundosDeGranadaPorBando;
            proximaGranada = director.Tiempo + RtsCatalogo.SegundosDeGranadaPorUnidad;
        }

        // ------------------------------------------------------------ cada cuadro
        public bool Tick(float dt)
        {
            if (Esquivar(dt)) return true;
            if (!Tomado) return false;
            var motor = u.Soldado.Motor;
            var blanco = enemigo != null && enemigo.Viva ? enemigo.Soldado : null;
            // Sin puesto y sin tiro un rato: va hacia el blanco hasta verlo.
            bool rodear = blanco != null && sinTiroSuelto > 2f && orden != Orden.Mover && orden != Orden.Mantener;
            var meta = orden == Orden.Mover ? llegada : tienePuesto ? puesto : rodear ? enemigo.Posicion : destino;
            bool marcha = (tienePuesto || rodear || orden == Orden.Mover || orden == Orden.AtacarMover && (blanco == null || Plano(u.Posicion, enemigo.Posicion) > Alcance))
                          && Plano(u.Posicion, meta) > (llego ? 1f : Llegada);   // ya en el puesto, un empujon no lo hace caminar
            if (marcha)
            {
                llego = false;
                motor.SetRunning(orden == Orden.Mover || tienePuesto && Plano(u.Posicion, puesto) > 1.5f);   // cruza o se cubre corriendo
                motor.SetCrouching(false);
                camino.Ir(u.Raiz, motor, meta, blanco != null ? blanco.transform.position : (Vector3?)null, dt);
                tirador?.Cortar(dt);
                if (blanco != null) Tirar(blanco, dt);
                return true;
            }
            llego = tienePuesto;
            // Parado: agachado, la boca no pasa por encima de un parapeto.
            motor.SetCrouching(false);
            if (tirador != null) tirador.Apuntar(blanco, enemigo, dt);
            else if (blanco != null) Tirar(blanco, dt);
            return true;
        }

        void Tirar(SP.Actors.Soldier blanco, float dt)
        {
            var yo = u.Soldado;
            var hacia = blanco.transform.position - yo.transform.position; hacia.y = 0f;
            yo.Motor.LookTowards(blanco.transform.position, dt);
            var arma = yo.Weapon;
            if (arma == null || !hayTiro || hacia.magnitude > Alcance || Vector3.Angle(yo.transform.forward, hacia) > Punteria) return;
            // Del hombro al pecho: desde la mano o a la cadera, un parapeto se comia las balas.
            var boca = yo.transform.position + Vector3.up * Coberturas.AlturaDeLaBocaDePie + hacia.normalized * 0.5f;
            arma.TryFire(yo.transform.position, (Coberturas.PuntoDeTiro(blanco) - boca).normalized, 0f, boca);
        }

        // Una granada a su alcance real: se corre una vez, unos metros y hacia una cobertura, y vuelve a pelear.
        bool Esquivar(float dt)
        {
            if (esquiva.Nueva(u.Raiz, out var bomba))
            {
                combate.Esquivadas++;
                float radio = SP.Combat.Granada.RadioDeExplosion;
                var contra = enemigo != null ? enemigo.Posicion : u.Posicion - u.Raiz.forward * 10f;
                bool aCubierto = combate.Cobertura.Buscar(u.Soldado.Id, u.Posicion, u.Posicion, radio + 2f, contra, 0f, 60f, out var p, bomba, radio);
                if (!aCubierto)
                {
                    var lejos = u.Posicion - bomba; lejos.y = 0f;
                    p = bomba + (lejos.sqrMagnitude > 0.01f ? lejos.normalized : -u.Raiz.forward) * (radio + 0.7f);
                }
                combate.Motivos[6]++;
                SoltarPuesto();
                if (aCubierto && Tomado && orden != Orden.Mover) Ocupar(p);
                esquiva.Ir(p);
            }
            if (!esquiva.Yendo(u.Posicion, dt, out var meta)) return false;
            tirador?.Cortar(dt);
            var motor = u.Soldado.Motor;
            motor.SetCrouching(false);
            motor.SetRunning(true);
            camino.Ir(u.Raiz, motor, meta, null, dt);
            return true;
        }

        // ------------------------------------------------------------ toma y suelta
        void Tomar()
        {
            var cerebro = u.Soldado.Brain;
            cerebro.CancelOrder();
            cerebro.Pasivo = true;
            Tomado = true;
            sinBlanco = 0f;
            ancla = u.Posicion;
        }

        public void Soltar()
        {
            if (!Tomado) return;
            Tomado = false;
            if (tienePuesto) combate.Motivos[5]++;
            SoltarPuesto();
            tirador?.Cortar(0f);
            var cerebro = u.Soldado != null ? u.Soldado.Brain : null;
            if (cerebro == null) return;
            cerebro.Pasivo = false;
            if (cerebro.Quieto != (u.Orden == Orden.Mantener)) cerebro.Quieto = u.Orden == Orden.Mantener;
            u.RelojDeReorden = 1.5f;   // retoma la marcha en el mismo paso
        }

        // Muerte: ademas se quita lo que se le puso al cuerpo, que vuelve a la reserva.
        public void Retirar()
        {
            Soltar();
            SoltarPuesto();
            tirador?.Quitar();
            var cerebro = u.Soldado != null ? u.Soldado.Brain : null;
            if (cerebro != null && ReferenceEquals(cerebro.Conducta, this)) cerebro.Conducta = anterior;
        }
    }
}
