using UnityEngine;
using SP.Ai;
using SP.Core;

namespace SP.Rts
{
    // Un soldado en combate: decide cada paso del director y se mueve y tira cada cuadro (como conducta de su cerebro, que
    // queda pasivo: no persigue, no sensa y no tira granadas por su cuenta).
    public sealed class SoldadoEnCombate : IConductaDeIA
    {
        const float Llegada = 0.4f, Punteria = 15f;

        readonly CombateRts combate;
        readonly RtsUnidad u;
        readonly VistaDeFrancotirador vista;
        IConductaDeIA anterior;
        RtsUnidad enemigo;
        Vector3 puesto, destino, ancla;
        Orden orden;
        CargaDeFrancotirador carga;
        bool tienePuesto, llego, retirado, hayTiro, cumplioOrden;
        float sinBlanco, flanqueado, sinTiro, enElPuesto, enCamino, sinGolpes = 99f, reintento, proximaGranada;
        int vida;

        public bool Tomado { get; private set; }

        public SoldadoEnCombate(CombateRts combate, RtsUnidad u)
        {
            this.combate = combate;
            this.u = u;
            vida = u.Salud.Current;
            destino = ancla = u.Posicion;
            if (u.Tipo == TipoDeUnidad.Francotirador) vista = new VistaDeFrancotirador(u);
        }

        public float FactorDeDano =>
            !Tomado ? 1f
            : orden == Orden.Mover ? (sinGolpes < 3f ? RtsCatalogo.DanoAvanzando : 1f)
            : tienePuesto && llego ? RtsCatalogo.DanoACubierto
            : tienePuesto && sinGolpes < 3f ? RtsCatalogo.DanoAvanzando : 1f;

        float Alcance => u.Ficha.Alcance;
        static float Plano(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return Mathf.Sqrt(x * x + z * z); }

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
            bool aTiro = d <= Alcance * (Tomado ? 1.15f : 1f);
            if (!Tomado)
            {
                if (!(aTiro && hayTiro) && !(orden == Orden.Mover && sinGolpes < 3f && enemigo != null)) return false;
                Tomar();
            }
            // En marcha la orden manda: solo se suelta al llegar o cuando ya no hay pelea.
            sinBlanco = aTiro || tienePuesto && !llego ? 0f : sinBlanco + dt;
            if (sinBlanco >= RtsCatalogo.SegundosSinBlanco || enemigo == null && orden == Orden.Atacar) { Soltar(); return false; }
            if (orden == Orden.Mover || orden == Orden.AtacarMover) Llegar();
            if (orden != Orden.Mover && enemigo != null) { Puesto(dt); Granada(); }
            return true;
        }

        void NuevaOrden()
        {
            orden = u.Orden; destino = u.Destino;
            // Al cumplir la orden de ir, el puesto se busca junto al punto pedido.
            cumplioOrden = false;
            ancla = u.Posicion;
            retirado = false;
            SoltarPuesto();
        }

        void Llegar()
        {
            if (Plano(u.Posicion, destino) >= u.Radio + 1f) { if (!tienePuesto) ancla = u.Posicion; return; }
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
            float dc = u.Ficha.Vision * u.Ficha.Vision, dt = dc;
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
                if (!llego) { enCamino += dt; if (enCamino > 8f) SoltarPuesto(); return; }
                enElPuesto += dt;
                var estado = combate.Cobertura.Evaluar(puesto, e);
                flanqueado = estado == EstadoDeCobertura.Descubierto ? flanqueado + dt : 0f;
                sinTiro = !hayTiro || d > Alcance ? sinTiro + dt : 0f;
                if (ReglasDeCombate.DebeReubicarse(flanqueado, sinTiro, enElPuesto)) SoltarPuesto();
                else return;
            }
            reintento -= dt;
            if (reintento > 0f || !combate.PuedeBuscar()) return;
            reintento = 1.5f;
            float radio = orden == Orden.Mantener ? 1.5f : cumplioOrden ? RtsCatalogo.RadioAlLlegar : RtsCatalogo.RadioDeCobertura;
            if (combate.Cobertura.Buscar(u.Soldado.Id, u.Posicion, ancla, radio, e, 4f, Alcance, out var p)) Ocupar(p);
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
            if (!Tomado) return false;
            var cerebro = u.Soldado.Brain;
            var motor = u.Soldado.Motor;
            var blanco = enemigo != null && enemigo.Viva ? enemigo.Soldado : null;
            var meta = orden == Orden.Mover || !tienePuesto ? destino : puesto;
            bool marcha = (tienePuesto || orden == Orden.Mover || orden == Orden.AtacarMover && (blanco == null || Plano(u.Posicion, enemigo.Posicion) > Alcance))
                          && Plano(u.Posicion, meta) > Llegada;
            if (marcha)
            {
                llego = false;
                cerebro.GoapMover(meta, blanco, Llegada, dt);
                carga.Avanzar(dt, -1);
                vista?.Cargar(null, 0f);
                if (blanco != null) Tirar(blanco, dt);
                return true;
            }
            llego = tienePuesto;
            // Parado: agachado, la boca no pasa por encima de un parapeto.
            motor.SetCrouching(false);
            if (blanco == null) { carga.Avanzar(dt, -1); vista?.Cargar(null, 0f); return true; }
            if (vista != null) Francotirar(blanco, dt);
            else Tirar(blanco, dt);
            return true;
        }

        void Tirar(SP.Actors.Soldier blanco, float dt)
        {
            var yo = u.Soldado;
            var hacia = blanco.transform.position - yo.transform.position; hacia.y = 0f;
            yo.Motor.LookTowards(blanco.transform.position, dt);
            var arma = yo.Weapon;
            if (arma == null || !hayTiro || hacia.magnitude > Alcance || Vector3.Angle(yo.transform.forward, hacia) > Punteria) return;
            var boca = arma.Muzzle != null ? arma.Muzzle.position : yo.transform.position;
            // Al pecho: apuntando a la cadera, un parapeto delante del blanco se comia todas las balas.
            arma.TryFire(yo.transform.position, (Coberturas.PuntoDeTiro(blanco) - boca).normalized);
        }

        // Quieto: la carga corre mientras vea al blanco a tiro; al llenarse, un tiro y cae.
        void Francotirar(SP.Actors.Soldier blanco, float dt)
        {
            var yo = u.Soldado;
            yo.Motor.LookTowards(blanco.transform.position, dt);
            bool visto = Plano(u.Posicion, enemigo.Posicion) <= Alcance && combate.Director.Niebla(u.Bando).Visible(enemigo.Posicion) && Linea(enemigo);
            bool dispara = carga.Avanzar(dt, visto ? blanco.Id : -1);
            vista.Cargar(visto && !enemigo.Oculta ? blanco.transform : null, carga.Fraccion);
            if (!dispara) return;
            var boca = yo.transform.position + Vector3.up * 0.5f + yo.transform.forward * 0.9f;
            vista.Disparo(combate.Director, boca, blanco.transform.position);
            blanco.Health.Ejecutar(yo.Id, true);
        }

        // ------------------------------------------------------------ toma y suelta
        void Tomar()
        {
            var cerebro = u.Soldado.Brain;
            cerebro.CancelOrder();
            cerebro.Pasivo = true;
            anterior = cerebro.Conducta;
            cerebro.Conducta = this;
            Tomado = true;
            sinBlanco = 0f;
            ancla = u.Posicion;
        }

        public void Soltar()
        {
            if (!Tomado) return;
            Tomado = false;
            SoltarPuesto();
            vista?.Cargar(null, 0f);
            var cerebro = u.Soldado != null ? u.Soldado.Brain : null;
            if (cerebro == null) return;
            cerebro.Pasivo = false;
            cerebro.Conducta = anterior;
            if (cerebro.Quieto != (u.Orden == Orden.Mantener)) cerebro.Quieto = u.Orden == Orden.Mantener;
            u.RelojDeReorden = 1.5f;   // retoma la marcha en el mismo paso
        }

        // Muerte: ademas se quita lo que se le puso al cuerpo, que vuelve a la reserva.
        public void Retirar()
        {
            Soltar();
            SoltarPuesto();
            vista?.Quitar();
        }
    }
}
