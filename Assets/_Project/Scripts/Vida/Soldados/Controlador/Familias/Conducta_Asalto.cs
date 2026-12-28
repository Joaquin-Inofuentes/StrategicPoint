using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // Lo comun a los de asalto: moverse a una velocidad dada y mirar si algo solido corta una linea.
    public abstract class SoldadoDeAsalto : SoldadoVida
    {
        static readonly RaycastHit[] tocados = new RaycastHit[16];

        // Camina hacia el punto a 'velocidad' m/s sin tocar hacia donde mira (se puede tirar mientras tanto).
        protected void Marchar(Vector3 destino, float velocidad, float dt)
        {
            var u = destino - Yo.transform.position; u.y = 0f;
            if (u.sqrMagnitude < 0.04f) return;
            Yo.Motor.SetRunning(false);
            Yo.Motor.Move(u.normalized * Mathf.Min(1f, velocidad / Mathf.Max(0.1f, Yo.Motor.MoveSpeed)), dt);
        }

        // Fuego para clavar al enemigo en su sitio: va a la cintura para abajo, que es donde salta la tierra. En el juego un tiro
        // a la cabeza mata al instante, y asi el que cubre se quedaba sin nadie a quien cubrir.
        protected static Vector3 Bajo(Soldier s) => s.transform.position + Vector3.down * 0.2f;

        // El primer solido (no un soldado) entre los dos puntos.
        protected bool Tapa(Vector3 desde, Vector3 hasta, out RaycastHit golpe)
        {
            golpe = default;
            var d = hasta - desde; float largo = d.magnitude;
            if (largo < 0.05f) return false;
            int n = Physics.RaycastNonAlloc(desde, d / largo, tocados, largo, ~0, QueryTriggerInteraction.Ignore);
            float cerca = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                if (tocados[i].collider.GetComponentInParent<Soldier>() != null || tocados[i].distance >= cerca) continue;
                cerca = tocados[i].distance; golpe = tocados[i];
            }
            return cerca < float.MaxValue;
        }
    }

    // ------------------------------------------------------------------ SOL-07: fusilero que avanza por saltos
    [TipoDeTropa("asalto-01")]
    public sealed class Soldado_Asalto01 : SoldadoDeAsalto
    {
        const float Salto = 5.2f, Minima = 7f;
        static readonly AccionGoap[] acciones =
        {
            Acto("cubrir al que corre", 1f).Requiere(H.Observado).Produce(H.Hecho),
            Acto("saltar", 1f).Requiere(H.Observado, false).Requiere(H.Listo).Produce(H.Hecho),
            Acto("apuntar y esperar turno", 2f).Requiere(H.Observado, false).Requiere(H.Listo, false).Produce(H.Hecho),
        };
        Soldier pareja;
        Vector3 posPareja, destino;
        float corriendoDesde = -1f, quietaDesde, turno;
        bool meToca, saltando;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 12, Rafaga = 1, Perdigones = 1, Cargador = 30, Cadencia = 0.25f, Dispersion = 1.2f, Velocidad = 1f, Recarga = 2f, Alcance = 32f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };

        // La pareja esta corriendo si se movio hace un instante.
        bool ParejaCorre(float dt)
        {
            var nueva = AliadoCercano(22f);
            if (nueva != pareja) { pareja = nueva; if (pareja != null) posPareja = pareja.transform.position; corriendoDesde = -1f; return false; }
            if (pareja == null) return false;
            var d = pareja.transform.position - posPareja; d.y = 0f;
            posPareja = pareja.transform.position;
            if (d.magnitude > 0.6f * dt) { if (corriendoDesde < 0f) corriendoDesde = Reloj; quietaDesde = Reloj; }
            else if (Reloj - quietaDesde > 0.2f) corriendoDesde = -1f;
            return corriendoDesde >= 0f;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 20f);
            bool corre = ParejaCorre(dt);
            if (blanco == null) { saltando = false; turno = 0f; Agacharse(false); return false; }
            // Su turno llega cuando la pareja ya hizo el suyo; solo, cuando lleva un rato tirando.
            if (corre && Reloj - corriendoDesde > 0.5f) meToca = true;
            if (pareja == null) { turno += dt; if (turno > 1.8f) meToca = true; }
            if (corre) saltando = false;

            ulong h = H.Enemigo;
            if (corre) h |= H.Observado;
            if (saltando || (meToca && Distancia(blanco.transform.position) > Minima)) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    // Fuego de cobertura: el enemigo apuntado pierde punteria mientras la pareja corre.
                    Estado = "cubriendo"; Frenar(); Agacharse(true);
                    if (Disparar(Bajo(blanco), dt)) ObrasDeTropa.PonerDispersion(blanco, 1.8f, 1.2f);
                    return true;
                case 1:
                    Estado = "saltando"; Agacharse(false);
                    if (!saltando)
                    {
                        var u = blanco.transform.position - Yo.transform.position; u.y = 0f;
                        destino = Yo.transform.position + u.normalized * Mathf.Min(Salto, u.magnitude - Minima + 0.5f);
                        saltando = true; meToca = false; turno = 0f;
                    }
                    if (Ir(destino, 0.3f, dt, true)) saltando = false;
                    return true;
                case 2:
                    Estado = "apuntando"; Frenar(); Agacharse(true);
                    Disparar(Bajo(blanco), dt);
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoBayoneta();
    }

    sealed class HechoBayoneta : HechoDeArena
    {
        const float Ciclo = 5f, Camina = 3f;
        Soldier companero, tirador;
        float quieto, caminando, cubierto, medido, antes = -1f;
        public override string Texto => "Con un companero que avanza a tramos: lo cubre (dispersion enemiga >1,5) y gana 10 m solo cuando el otro esta quieto";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            companero = a.Aliado(3f, 0f, 400); tirador = a.Enemigo(0f, 30f, 900);
            a.Disparale(tirador, companero, 3, 1f);
        }
        public override void Paso(Arena a, float dt)
        {
            float t = a.T % Ciclo;
            bool corre = t < Camina;
            if (corre && companero.Health.IsAlive) companero.transform.position += Vector3.forward * 2.2f * dt;
            float d = a.DistanciaDelSujeto(tirador.transform.position);
            if (antes >= 0f)
            {
                if (corre && t > 0.35f) caminando += antes - d; else if (!corre) quieto += antes - d;
            }
            antes = d;
            if (corre && t > 1.2f)
            {
                medido += dt;
                if (ObrasDeTropa.FactorDeDispersion(tirador) > 1.5f) cubierto += dt;
            }
        }
        public override bool Cumplido(Arena a) => quieto >= 10f && caminando < 1.5f && medido > 2f && cubierto >= 0.7f * medido && a.DanoDelSujeto() > 0;
        public override string Detalle(Arena a) => $"ganaQuieto={quieto:0.0} ganaMientrasCorre={caminando:0.0} cubierto={cubierto:0.0}/{medido:0.0}s dano={a.DanoDelSujeto()}";
    }

    // ------------------------------------------------------------------ SOL-08: granadero de granada cocinada
    [TipoDeTropa("asalto-02")]
    public sealed class Soldado_Asalto02 : SoldadoDeAsalto
    {
        const float Mecha = 3.5f, Vuelo = 1.4f, Gravedad = 14f, Lanzable = 16f;
        const float Cocinado = Mecha - Vuelo - 0.15f;     // la suelta para que estalle apenas toca el suelo
        static readonly AccionGoap[] acciones =
        {
            Acto("acercarse al parapeto", 2f).Requiere(H.Observado).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("cocinar y lanzar", 1f).Requiere(H.Observado).Requiere(H.EnRango).Requiere(H.ConCarga).Requiere(H.Listo).Produce(H.Hecho),
            Acto("esperar el proximo lanzamiento", 3f).Requiere(H.Observado).Requiere(H.Listo, false).Produce(H.Hecho),
            Acto("pistola", 1f).Requiere(H.Observado, false).Produce(H.Hecho),
        };
        int granadas = 4;
        float cocinando = -1f, proxima;
        Vector3 punto;
        bool suelta;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 10, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 0.7f, Dispersion = 2f, Velocidad = 1f, Recarga = 2f, Alcance = 14f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // El enemigo que NO ve (detras de algo) con mas compania cerca.
        Soldier Parapetado()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = 0f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > 40f || Ve(s.transform.position + Vector3.up * 0.3f)) continue;
                float n = 100f - Distancia(s.transform.position);
                for (int j = 0; j < todos.Count; j++)
                    if (Vivo_(todos[j]) && todos[j].Team != Yo.Team && (todos[j].transform.position - s.transform.position).sqrMagnitude < 9f) n += 200f;
                if (mejor == null || n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        // Centro del grupito que rodea al elegido: ahi cae.
        Vector3 Centro3(Soldier s)
        {
            var todos = ActorRegistry.All; var suma = Vector3.zero; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && (todos[i].transform.position - s.transform.position).sqrMagnitude < 9f) { suma += todos[i].transform.position; n++; }
            return n > 0 ? suma / n : s.transform.position;
        }

        protected override bool Decidir(float dt)
        {
            if (cocinando >= 0f) { Cocinar(dt); return true; }
            var tapado = granadas > 0 ? Parapetado() : null;
            var visible = tapado == null ? Enemigo(30f) : null;
            if (tapado == null && visible == null) return false;
            ulong h = 0;
            if (tapado != null) { h |= H.Observado; if (Distancia(tapado.transform.position) <= Lanzable) h |= H.EnRango; }
            if (granadas > 0) h |= H.ConCarga;
            if (Reloj >= proxima) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "acercandose"; Ir(tapado.transform.position, Lanzable - 1f, dt, true); return true;
                case 1:
                    Estado = "cocinando"; punto = Centro3(tapado); cocinando = 0f; suelta = false;
                    Cocinar(dt);
                    return true;
                case 2: Estado = "midiendo"; Frenar(); Mirar(tapado.transform.position, dt); return true;
                case 3:
                    Estado = "pistola"; Frenar(); Mirar(visible.transform.position, dt);
                    if (Distancia(visible.transform.position) > 14f) Ir(visible.transform.position, 12f, dt);
                    else { Disparar(visible, dt); Animar(Clips.Quieto); }   // apunta con la izquierda, sin el gesto de la granada
                    return true;
            }
            return false;
        }

        // Tira del seguro, cuenta con la granada en la mano y la suelta cuando lo que queda de mecha es el vuelo.
        void Cocinar(float dt)
        {
            Frenar(); Mirar(punto, dt); Animar(Clips.Atacar);
            cocinando += dt;
            if (!suelta && cocinando >= Cocinado) { suelta = true; granadas--; Lanzar(); }
            if (cocinando >= 2.35f) { cocinando = -1f; proxima = Reloj + 3f; }
        }

        void Lanzar()
        {
            var yo = Yo;
            float piso = yo.transform.position.y - SoldierMotor.PivoteSobrePiso;
            var desde = yo.transform.position + Vector3.up * 1.1f + yo.transform.forward * 0.4f;
            var hasta = new Vector3(punto.x, piso + 0.1f, punto.z);
            var g = Vector3.down * Gravedad;
            var v = (hasta - desde - g * (0.5f * Vuelo * Vuelo)) / Vuelo;
            var objeto = ObrasDeTropa.Bloque("Granada_Mano", desde, new Vector3(0.12f, 0.12f, 0.34f), Tinta.OlivaOscuro);
            var o = ObrasDeTropa.Crear("granada_mano", yo, desde, 3f, Mecha - Cocinado, objeto);
            bool toco = false;
            o.AlAvanzar = (obra, paso) =>
            {
                if (toco) return;
                float t = obra.Edad;
                var p = desde + v * t + g * (0.5f * t * t);
                // Contra una pared cae al pie de ella.
                if (Tapa(obra.Pos, p, out var muro) && muro.normal.y < 0.5f) { v = Vector3.zero; desde = muro.point + muro.normal * 0.1f - g * (0.5f * t * t); p = obra.Pos; }
                if (p.y <= piso + 0.1f) { p.y = piso + 0.1f; toco = true; obra.Restante = Mathf.Min(obra.Restante, 0.15f); }
                obra.Pos = p;
                if (obra.Objeto != null) { obra.Objeto.transform.position = p; obra.Objeto.transform.Rotate(540f * paso, 0f, 0f); }
            };
            o.AlTerminar = obra =>
            {
                ObrasDeTropa.Explotar(yo, obra.Pos + Vector3.up * 0.2f, obra.Radio, 70);
                if (Application.isPlaying) SP.Vfx.Vfx.Explosion(obra.Pos, 1.2f);
            };
        }

        public override HechoDeArena Hecho() => new HechoCascote();
    }

    sealed class HechoCascote : HechoDeArena
    {
        Soldier e1, e2;
        GameObject muro;
        Obra granada;
        int lanzadas, d1, d2;
        float lanzadaEn = -1f, suelo = -1f, estallo = -1f, desde = 99f;
        public override string Texto => "Desde 16 m o menos, una sola granada de mano cocinada saca 60+ a dos enemigos tras un muro y estalla apenas toca el suelo";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-0.8f, 15f, 900); e2 = a.Enemigo(0.8f, 15.6f, 900);
            muro = a.Muro(0f, 12f, 7f, 2.2f, 0.4f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (estallo >= 0f) return;
            var o = ObrasDeTropa.Buscar("granada_mano", a.Sujeto.Id);
            if (o != null)
            {
                if (o != granada) { granada = o; lanzadas++; lanzadaEn = a.T; desde = a.DistanciaDelSujeto(o.Pos + (e1.transform.position - o.Pos)); }
                if (suelo < 0f && o.Pos.y - a.Origen.y <= 0.15f) suelo = a.T;
            }
            else if (granada != null) { estallo = a.T; d1 = a.DanoA(e1); d2 = a.DanoA(e2); }
        }
        public override bool Cumplido(Arena a) => estallo >= 0f && lanzadas == 1 && suelo >= 0f && estallo - suelo < 0.3f && d1 >= 60 && d2 >= 60 && desde <= 16f && muro != null;
        public override string Detalle(Arena a) => $"lanzadas={lanzadas} lanzada={lanzadaEn:0.0}s suelo={suelo:0.00}s estallo={estallo:0.00}s dano={d1}/{d2} desde={desde:0.0}m";
    }

    // ------------------------------------------------------------------ SOL-09: brechero
    [TipoDeTropa("asalto-03")]
    public sealed class Soldado_Asalto03 : SoldadoDeAsalto
    {
        const float Golpe = 0.9f, Impacto = 0.54f;
        static readonly AccionGoap[] acciones =
        {
            Acto("ir a la barricada", 2f).Requiere(H.Observado).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("embestir", 1f).Requiere(H.Observado).Requiere(H.JuntoAlAliado).Produce(H.Observado, false),
            Acto("entrar", 2f).Requiere(H.Observado, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("escopeta", 1f).Requiere(H.Observado, false).Requiere(H.EnRango).Produce(H.Hecho),
        };
        Obra pared;
        Vector3 golpeadaEn, hueco;
        float ritmo;
        int golpes;
        bool porElHueco;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 12, Rafaga = 1, Perdigones = 8, Cargador = 6, Cadencia = 0.9f, Dispersion = 5f, Velocidad = 0.6f, Recarga = 3f, Alcance = 8f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Shotgun, WeaponKind.Pistol };

        // Que obra rompible corta la linea hasta el enemigo (con el punto donde la corta).
        Obra Barricada(Vector3 enemigo, out Vector3 punto)
        {
            punto = default;
            if (!Tapa(Yo.transform.position + Vector3.up * 0.1f, enemigo + Vector3.up * 0.1f, out var h)) return null;
            var todas = ObrasDeTropa.Todas;
            for (int i = 0; i < todas.Count; i++)
                if (todas[i].Tipo == "muro_rompible" && todas[i].Objeto == h.collider.gameObject) { punto = h.point; return todas[i]; }
            return null;
        }

        protected override bool Decidir(float dt)
        {
            var presa = Enemigo(45f, 0f, false);
            if (presa == null) { golpes = 0; porElHueco = false; return false; }
            var corta = Barricada(presa.transform.position, out var punto);
            if (corta != null && corta != pared) { pared = corta; golpes = 0; ritmo = 0f; }
            if (corta != null) golpeadaEn = punto;
            ulong h = 0;
            if (corta != null) { h |= H.Observado; if (Distancia(golpeadaEn) <= 1.35f) h |= H.JuntoAlAliado; }
            if (Distancia(presa.transform.position) <= 2.6f) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "cargando contra la pared"; ritmo = 0f; Ir(golpeadaEn, 1.2f, dt, true); return true;
                case 1:
                    Estado = "embistiendo"; Frenar(); Mirar(golpeadaEn, dt); Animar(Clips.Atacar);
                    float antes = ritmo; ritmo += dt;
                    if (antes < Impacto && ritmo >= Impacto && ++golpes >= 3) Derribar(presa.transform.position);
                    if (ritmo >= Golpe) ritmo -= Golpe;
                    return true;
                case 2:
                    Estado = "entrando";
                    if (porElHueco && Ir(hueco, 0.35f, dt, true)) porElHueco = false;
                    if (!porElHueco) Ir(presa.transform.position, 2.4f, dt, true);
                    return true;
                case 3:
                    Estado = "escopetazo"; Frenar();
                    Disparar(presa, dt); Animar(Clips.Quieto);   // desde la cadera: sin el gesto del ariete
                    return true;
            }
            return false;
        }

        // Tercer golpe: la pared se viene abajo y quedan escombros; el paso es por el medio del hueco.
        void Derribar(Vector3 enemigo)
        {
            var centro = pared.Pos;
            var u = enemigo - centro; u.y = 0f;
            hueco = new Vector3(centro.x, Yo.transform.position.y, centro.z) + u.normalized * 0.9f;
            porElHueco = true; golpes = 0;
            ObrasDeTropa.Retirar(pared);
            pared = null;
            float piso = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso;
            for (int i = -2; i <= 2; i++)
            {
                var donde = new Vector3(centro.x + i * 0.34f, piso + 0.06f, centro.z + ((i & 1) == 0 ? 0.55f : 0.9f));
                var trozo = ObrasDeTropa.Bloque("Escombro", donde, new Vector3(0.3f, 0.12f, 0.24f), Tinta.Gris);
                trozo.transform.rotation = Quaternion.Euler(0f, i * 37f, i * 11f);
                ObrasDeTropa.Crear("escombro", Yo, donde, 0.3f, 30f, trozo);
            }
            Physics.SyncTransforms();
        }

        public override HechoDeArena Hecho() => new HechoAriete();
    }

    sealed class HechoAriete : HechoDeArena
    {
        Soldier encerrado;
        float fondo, logrado = -1f;
        public override string Texto => "Enemigo encerrado entre muros: rompe el del frente, entra por el hueco y queda a menos de 3 m danandolo en menos de 10 s";
        public override float Segundos => 11f;
        public override void Montar(Arena a)
        {
            encerrado = a.Enemigo(0f, 11f, 900);
            for (int i = -1; i <= 1; i++)
            {
                var m = a.Muro(i * 1.45f, 8f, 1.43f, 2f, 0.35f);
                ObrasDeTropa.Crear("muro_rompible", null, m.transform.position, 0.75f, 999f, m);
            }
            a.Muro(-2.4f, 10.3f, 0.35f, 2f, 4.9f); a.Muro(2.4f, 10.3f, 0.35f, 2f, 4.9f); a.Muro(0f, 12.7f, 5.1f, 2f, 0.35f);
            fondo = a.Origen.z + 8.2f;
        }
        public override void Paso(Arena a, float dt)
        {
            if (logrado < 0f && ObrasDeTropa.Contar("muro_rompible") < 3 && a.Sujeto.transform.position.z > fondo
                && a.DistanciaDelSujeto(encerrado.transform.position) < 3f && a.DanoA(encerrado) > 0) logrado = a.T;
        }
        public override bool Cumplido(Arena a) => logrado >= 0f && logrado < 10f;
        public override string Detalle(Arena a) => $"paredes={ObrasDeTropa.Contar("muro_rompible")}/3 dentro={a.Sujeto.transform.position.z > fondo} dist={a.DistanciaDelSujeto(encerrado.transform.position):0.0} dano={a.DanoA(encerrado)} en={logrado:0.0}s";
    }

    // ------------------------------------------------------------------ SOL-10: tirador designado
    [TipoDeTropa("asalto-04")]
    public sealed class Soldado_Asalto04 : SoldadoDeAsalto
    {
        const int Tiro = 70;
        const float Cerca = 12f;
        static readonly AccionGoap[] acciones =
        {
            Acto("abrir distancia", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("rematar", 1f).Requiere(H.MuyCerca, false).Requiere(H.Observado).Requiere(H.Listo).Produce(H.Hecho),
            Acto("esperar en la horquilla", 2f).Requiere(H.MuyCerca, false).Requiere(H.Listo, false).Produce(H.Hecho),
            Acto("observar", 3f).Requiere(H.MuyCerca, false).Requiere(H.Observado, false).Produce(H.Hecho),
        };
        float listoEn;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = Tiro, Rafaga = 1, Perdigones = 1, Cargador = 10, Cadencia = 1.2f, Dispersion = 0.05f, Velocidad = 1.2f, Recarga = 3.5f, Alcance = 45f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };

        // El remate duplica el dano por debajo del 40 % de vida.
        static int DanoContra(Soldier s) => s.Health.Current < 0.4f * s.Health.MaxHealth ? Tiro * 2 : Tiro;

        // Solo interesa a quien un tiro mata; entre ellos, el que menos vida tiene.
        Soldier Rematable()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; int vida = int.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || s.Health.Current > DanoContra(s) || s.Health.Current >= vida) continue;
                float d = Distancia(s.transform.position);
                if (d < Cerca || d > Ficha.Alcance + 3f || !Ve(Centro(s))) continue;
                mejor = s; vida = s.Health.Current;
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var encima = Enemigo(Cerca);
            var herido = Rematable();
            if (encima == null && herido == null && Enemigo(60f) == null) return false;
            ulong h = 0;
            if (encima != null) h |= H.MuyCerca;
            if (herido != null) h |= H.Observado;
            if (Reloj >= listoEn) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "apartandose"; Ir(Lejos(encima.transform.position, 6f), 0.5f, dt, true); return true;
                case 1:
                    Estado = "rematando"; Frenar();
                    Arma.Espec.Dano = DanoContra(herido);
                    if (Disparar(herido, dt)) listoEn = Reloj + 1.2f;
                    return true;
                case 2: Estado = "viendo caer"; Frenar(); Animar(Clips.Atacar); return true;
                case 3:
                    // Nadie a quien rematar: planta la horquilla y no gasta.
                    Estado = "esperando herido"; Frenar(); Propio(); return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoHorquilla();
    }

    sealed class HechoHorquilla : HechoDeArena
    {
        Soldier sano1, sano2, herido1, herido2;
        public override string Texto => "Entre dos heridos y dos sanos (mas lejos), derriba a los dos heridos de un tiro cada uno y no toca a los sanos";
        public override void Montar(Arena a)
        {
            sano1 = a.Enemigo(-6f, 39f, 900); sano2 = a.Enemigo(6f, 40f, 900);
            herido1 = a.Enemigo(-2f, 31f, 200); herido2 = a.Enemigo(2.5f, 32f, 200);
            herido1.Health.TakeDamage(140, -1); herido2.Health.TakeDamage(140, -1);   // recien heridos: aun no se regeneran
        }
        public override bool Cumplido(Arena a) => !herido1.Health.IsAlive && !herido2.Health.IsAlive && a.BajasDelSujeto() == 2
            && a.Conducta.Arma.Proyectiles == 2 && a.DanoA(sano1) + a.DanoA(sano2) == 0;
        public override string Detalle(Arena a) => $"heridos={herido1.Health.Current}/{herido2.Health.Current} sanos={a.DanoA(sano1) + a.DanoA(sano2)} tiros={a.Conducta.Arma.Proyectiles} bajas={a.BajasDelSujeto()}";
    }

    // ------------------------------------------------------------------ SOL-11: ametrallador ligero que no para
    [TipoDeTropa("asalto-05")]
    public sealed class Soldado_Asalto05 : SoldadoDeAsalto
    {
        const float Paso_ = 1.1f;
        static readonly AccionGoap[] acciones =
        {
            Acto("replegarse a cambiar la cinta", 1f).Requiere(H.ConCarga, false).Produce(H.ConCarga),
            Acto("avanzar barriendo", 1f).Requiere(H.ConCarga).Requiere(H.MuyCerca, false).Produce(H.Hecho),
            Acto("rondar barriendo", 1f).Requiere(H.ConCarga).Requiere(H.MuyCerca).Produce(H.Hecho),
        };
        int abanico;
        float cambiar;
        Soldier apuntado;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 7, Rafaga = 4, Perdigones = 1, Cargador = 150, Cadencia = 0.3f, Dispersion = 2.2f, Velocidad = 1f, Recarga = 7f, Alcance = 26f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Minigun, WeaponKind.Pistol };

        // Centro del grupo a la vista y, por turno, el siguiente del abanico.
        int Grupo(out Vector3 centro, float dt)
        {
            var todos = ActorRegistry.All; centro = Vector3.zero; int n = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > Ficha.Alcance + 12f || !Ve(Centro(s))) continue;
                centro += s.transform.position; n++;
            }
            if (n == 0) return 0;
            centro /= n;
            cambiar -= dt;
            if (cambiar > 0f && Vivo_(apuntado)) return n;
            cambiar = 0.75f;
            int cual = abanico++ % n;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > Ficha.Alcance + 12f || !Ve(Centro(s))) continue;
                if (cual-- == 0) { apuntado = s; break; }
            }
            return n;
        }

        protected override bool Decidir(float dt)
        {
            if (Grupo(out var centro, dt) == 0 && !Arma.Recargando) return false;
            ulong h = 0;
            if (!Arma.Recargando && Arma.Balas > Arma.Espec.Cargador / 5) h |= H.ConCarga;
            if (Distancia(centro) < 7f) h |= H.MuyCerca;
            switch (Planear(acciones, h, H.Hecho | H.ConCarga, H.Hecho | H.ConCarga))
            {
                case 0:
                    Estado = "cambiando cinta";
                    if (!Arma.Recargando) { Arma.Vaciar(); Arma.TryFire(Boca, Yo.transform.forward); }
                    Marchar(Lejos(centro, 4f), Paso_, dt);
                    return true;
                case 1: Estado = "barriendo en marcha"; Marchar(centro, Paso_, dt); break;
                case 2:
                    Estado = "rondando";
                    var radial = centro - Yo.transform.position; radial.y = 0f;
                    Marchar(Yo.transform.position + Vector3.Cross(Vector3.up, radial.normalized) * 3f, Paso_, dt);
                    break;
                default: return false;
            }
            if (apuntado != null && Distancia(apuntado.transform.position) <= Ficha.Alcance) Disparar(Bajo(apuntado), dt);
            else Animar(Clips.Atacar);
            return true;
        }

        public override HechoDeArena Hecho() => new HechoCadena();
    }

    sealed class HechoCadena : HechoDeArena
    {
        Soldier a1, a2, a3;
        Vector3 inicio, antes, marca;
        float quieto, quietoMaximo, rapido, ventana, t, avance;
        bool empezo;
        public override string Texto => "Avanza 8 m sin correr ni detenerse (mas de 0,5 s) hacia tres enemigos en abanico y les pega a los tres";
        public override float Segundos => 13f;
        public override void Montar(Arena a) { a1 = a.Enemigo(-8f, 18f, 900); a2 = a.Enemigo(0f, 20f, 900); a3 = a.Enemigo(8f, 18f, 900); }
        public override void Paso(Arena a, float dt)
        {
            var p = a.Sujeto.transform.position;
            if (!empezo) { empezo = true; inicio = antes = marca = p; return; }
            var d = p - antes; d.y = 0f; antes = p; t += dt;
            if (t < 0.3f) { marca = p; return; }
            if (avance < 8f)
            {
                quieto = d.magnitude < 0.3f * dt ? quieto + dt : 0f;
                quietoMaximo = Mathf.Max(quietoMaximo, quieto);
                ventana += dt;
                if (ventana >= 0.5f) { var v = p - marca; v.y = 0f; rapido = Mathf.Max(rapido, v.magnitude / ventana); ventana = 0f; marca = p; }
                avance = p.z - inicio.z;
            }
        }
        public override bool Cumplido(Arena a) => avance >= 8f && rapido <= 1.5f && quietoMaximo <= 0.5f && a.DanoA(a1) >= 14 && a.DanoA(a2) >= 14 && a.DanoA(a3) >= 14;
        public override string Detalle(Arena a) => $"avance={avance:0.0} maxVel={rapido:0.00} maxQuieto={quietoMaximo:0.00}s dano={a.DanoA(a1)}/{a.DanoA(a2)}/{a.DanoA(a3)}";
    }

    // ------------------------------------------------------------------ SOL-12: lanzacohetes multiple
    [TipoDeTropa("asalto-06")]
    public sealed class Soldado_Asalto06 : SoldadoDeAsalto
    {
        const float Rebufo = 4f, Escalon = 0.22f;
        static readonly AccionGoap[] acciones =
        {
            Acto("cargar tubos", 1f).Requiere(H.ConCarga, false).Produce(H.ConCarga),
            Acto("alinearse con la fila", 2f).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("despejar la espalda", 1f).Requiere(H.EnPuesto).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("andanada", 1f).Requiere(H.ConCarga).Requiere(H.EnPuesto).Requiere(H.Listo).Produce(H.Hecho),
        };
        readonly Soldier[] fila = new Soldier[4];
        int largo, tiro = -1;
        float apunta, escalon, corrido;
        bool puesto;
        Vector3 sitio;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 80, Rafaga = 1, Perdigones = 1, Cargador = 4, Cadencia = 0.2f, Velocidad = 0.092f, Gravedad = 18f, ArcoAlto = true, Radio = 2.4f, Recarga = 9f, Alcance = 35f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rocket, WeaponKind.Pistol };

        // La linea (por dos enemigos) sobre la que caen mas; 'u' apunta alejandose del que tira.
        bool Fila(out Vector3 origen, out Vector3 u)
        {
            var todos = ActorRegistry.All; origen = default; u = Vector3.forward; int mejor = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                if (!Blanco(todos[i])) continue;
                for (int j = 0; j < todos.Count; j++)
                {
                    if (!Blanco(todos[j])) continue;
                    var d = i == j ? todos[i].transform.position - Yo.transform.position : todos[j].transform.position - todos[i].transform.position;
                    d.y = 0f; d.Normalize();
                    int n = 0;
                    for (int k = 0; k < todos.Count; k++)
                        if (Blanco(todos[k]) && Vector3.Cross(todos[k].transform.position - todos[i].transform.position, d).sqrMagnitude < 1.5f) n++;
                    if (n > mejor) { mejor = n; origen = todos[i].transform.position; u = d; }
                }
            }
            if (mejor == 0) return false;
            if (Vector3.Dot(origen - Yo.transform.position, u) < 0f) u = -u;
            return true;
        }

        bool Blanco(Soldier s) => Vivo_(s) && s.Team != Yo.Team && Distancia(s.transform.position) <= 45f;

        // Los cuatro primeros de la fila, del mas cercano al mas lejano.
        void Elegir(Vector3 origen, Vector3 u)
        {
            var todos = ActorRegistry.All; largo = 0;
            float desde = float.NegativeInfinity;
            while (largo < fila.Length)
            {
                Soldier sig = null; float d0 = float.MaxValue;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!Blanco(s) || Vector3.Cross(s.transform.position - origen, u).sqrMagnitude >= 1.5f) continue;
                    float d = Vector3.Dot(s.transform.position - origen, u);
                    if (d > desde + 0.01f && d < d0) { d0 = d; sig = s; }
                }
                if (sig == null) break;
                fila[largo++] = sig; desde = d0;
            }
        }

        bool EspaldaLibre(Vector3 atras)
        {
            var p = Yo.transform.position;
            if (Tapa(p + Vector3.up * 0.3f, p + Vector3.up * 0.3f + atras * Rebufo, out _)) return false;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team) continue;
                var d = s.transform.position - p; d.y = 0f;
                if (d.magnitude < Rebufo && Vector3.Dot(d.normalized, atras) > 0.5f) return false;
            }
            return true;
        }

        protected override bool Decidir(float dt)
        {
            if (tiro >= 0) { Andanada(dt); return true; }
            if (!Fila(out var origen, out var u)) { puesto = false; return false; }
            // Su puesto es el punto del eje de la fila mas cercano a donde esta, a no menos de 10 m del primero.
            if (!puesto)
            {
                float s = Mathf.Min(Vector3.Dot(Yo.transform.position - origen, u), -10f);
                sitio = origen + u * s; puesto = true; corrido = 0f;
            }
            var actual = sitio + u * corrido;
            ulong h = 0;
            if (Arma.Balas > 0 && !Arma.Recargando) h |= H.ConCarga;
            if (Distancia(actual) < 0.4f) h |= H.EnPuesto;
            if (EspaldaLibre(-u)) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho | H.ConCarga, H.Hecho | H.ConCarga))
            {
                case 0:
                    Estado = "cargando"; apunta = 0f; Frenar();
                    if (!Arma.Recargando) Arma.TryFire(Boca, u);   // sin balas: arranca la recarga
                    Propio(); return true;
                case 1: Estado = "alineandose"; apunta = 0f; Ir(actual, 0.3f, dt); return true;
                case 2: Estado = "dando un paso"; apunta = 0f; corrido += 2.5f * dt; Ir(sitio + u * corrido, 0.05f, dt); return true;
                case 3:
                    Estado = "apuntando"; Frenar(); Mirar(origen + u * 3f, dt); Animar(Clips.Atacar);
                    apunta += dt;
                    if (apunta >= Ficha.Aviso && Vector3.Angle(Yo.transform.forward, u) < 8f)
                    {
                        Elegir(origen, u);
                        tiro = 0; escalon = Escalon; apunta = 0f;
                        ObrasDeTropa.Crear("andanada", Yo, Yo.transform.position, 1f, 30f);
                        Andanada(0f);
                    }
                    return true;
            }
            return false;
        }

        // Los tubos salen uno detras de otro, cada uno al lugar de su hombre.
        void Andanada(float dt)
        {
            Estado = "andanada"; Frenar(); Animar(Clips.Atacar);
            escalon += dt;
            if (escalon < Escalon || largo == 0) return;
            var s = fila[Mathf.Min(tiro, largo - 1)];
            var donde = s.transform.position;
            donde.y = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso + 0.1f;
            var boca = Boca;
            if (!Arma.TryFire(boca, Arma.Apuntar(boca, donde))) { if (Arma.Balas == 0) tiro = -1; return; }
            escalon = 0f;
            if (++tiro >= Arma.Espec.Cargador) tiro = -1;
        }

        public override HechoDeArena Hecho() => new HechoGranizo();
    }

    sealed class HechoGranizo : HechoDeArena
    {
        const float CaraDelMuro = -1.8f;
        readonly Soldier[] fila = new Soldier[4];
        float detras = -1f;
        public override string Texto => "Con un muro a la espalda y cuatro enemigos en fila: se corre, y una sola andanada de 4 cohetes los dana a los cuatro";
        public override float Segundos => 15f;
        public override void Montar(Arena a)
        {
            a.Muro(0f, -2f, 14f, 2.5f, 0.4f);
            for (int i = 0; i < 4; i++) fila[i] = a.Enemigo(4f, 18f + i * 2f, 900);
        }
        public override void Paso(Arena a, float dt)
        {
            if (detras < 0f && a.Conducta.Arma.Proyectiles > 0) detras = a.Sujeto.transform.position.z - (a.Origen.z + CaraDelMuro);
        }
        public override bool Cumplido(Arena a)
        {
            foreach (var e in fila) if (a.DanoA(e) < 40) return false;
            return a.Obras("andanada") == 1 && a.Conducta.Arma.Proyectiles == 4 && detras >= 4f;
        }
        public override string Detalle(Arena a) => $"dano={a.DanoA(fila[0])}/{a.DanoA(fila[1])}/{a.DanoA(fila[2])}/{a.DanoA(fila[3])} cohetes={a.Conducta.Arma.Proyectiles} espacio={detras:0.0}m";
    }
}
