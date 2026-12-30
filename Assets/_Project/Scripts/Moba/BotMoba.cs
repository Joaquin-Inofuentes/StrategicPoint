using SP.Ai.Goap;
using UnityEngine;

namespace SP.Moba
{
    // Cerebro de un heroe: lee hechos de la partida, elige la meta mas urgente, arma el plan con el planificador GOAP del juego
    // y ejecuta su primera accion. Tambien es el del heroe de la persona, pero entonces queda apagado (Activo = false).
    public sealed class BotMoba
    {
        public bool Activo = true;
        public readonly int Puesto;        // 0 norte, 1 sur, 2 libre (patio, convoy y el carril que haga falta)
        public int Carril;
        public string Estado = "empujar";
        public int Planes { get; private set; }
        public float UltimoPlan { get; private set; } = -99f;
        readonly UnidadHeroe yo;
        readonly Dificultad dif;
        readonly Planificador plan = new Planificador(128);
        float proximo;
        bool retirandose;
        readonly float[] vacioHasta = new float[SimMoba.Campos];   // campamentos que se vieron vacios

        // Hechos
        const ulong Herido = 1, EnBase = 2, TorreEncima = 4, Superado = 8, BaseAmenazada = 16, Ventaja = 32, HayConvoy = 64, HayChatarra = 128, TorreATiro = 256;
        // Metas
        const ulong Sano = 1UL << 20, Aparte = 1UL << 21, BaseSegura = 1UL << 22, RivalFuera = 1UL << 23, ConvoyNuestro = 1UL << 24, Chatarra = 1UL << 25, Carriles = 1UL << 26;

        static readonly AccionGoap[] acciones =
        {
            new AccionGoap("volver", 1f).Requiere(Herido).Requiere(EnBase, false).Produce(EnBase),
            new AccionGoap("curar", 1f).Requiere(EnBase).Produce(Sano),
            new AccionGoap("salir de torre", 1f).Requiere(TorreEncima).Produce(Aparte),
            new AccionGoap("replegarse", 1f).Requiere(Superado).Produce(Aparte),
            new AccionGoap("defender", 1f).Requiere(BaseAmenazada).Produce(BaseSegura),
            new AccionGoap("pelear", 1f).Requiere(Ventaja).Produce(RivalFuera),
            new AccionGoap("escoltar", 1f).Requiere(HayConvoy).Produce(ConvoyNuestro),
            new AccionGoap("chatarra", 1f).Requiere(HayChatarra).Produce(Chatarra),
            new AccionGoap("asediar", 1f).Requiere(TorreATiro).Produce(Carriles),
            new AccionGoap("empujar", 3f).Produce(Carriles),
        };

        public BotMoba(UnidadHeroe h, int puesto, Dificultad d)
        {
            yo = h; Puesto = puesto; dif = d;
            Carril = puesto == 1 ? 1 : 0;
        }

        float Reaccion => dif == Dificultad.Facil ? 0.75f : dif == Dificultad.Normal ? 0.35f : 0.15f;
        float Retirada => dif == Dificultad.Facil ? 0.18f : dif == Dificultad.Normal ? 0.27f : 0.33f;

        // El bot retoma un heroe que la persona dejo: piensa en el proximo paso.
        public void Tomar() { Activo = true; retirandose = false; proximo = 0f; }

        public void Muerto(SimMoba s) { retirandose = false; if (Activo) Comprar(s); }

        void Comprar(SimMoba s)
        {
            var lista = yo.Datos.Compras;
            while (yo.Objetos.Count < DatosMoba.Casillas && s.Comprar(yo, lista[Mathf.Min(yo.Objetos.Count, lista.Length - 1)])) { }
        }

        public void Paso(SimMoba s, float dt)
        {
            if (!Activo) return;
            proximo -= dt;
            if (proximo > 0f) return;
            proximo = Reaccion * (0.8f + 0.4f * (float)s.Azar.NextDouble());
            if (s.Palancas != null && yo.Bando == Bando.Ceniza) proximo /= s.Palancas.Agresividad;
            Pensar(s);
        }

        void Pensar(SimMoba s)
        {
            if (yo.Regresando > 0f)
            {
                if (s.MasCercano(yo.Pos, 10f, yo, (m, q, x) => x.Bando != q.Bando && x is UnidadHeroe && m.Visible(x, q.Bando)) == null) return;
                yo.Regresando = 0f;
            }
            bool enBase = s.EnLaFuente(yo, yo.Bando);
            if (enBase) Comprar(s);
            Vector2 casa = MapaMoba.Bases[(int)yo.Bando];
            var enemigo = s.MasCercano(yo.Pos, 15f, yo, (m, q, x) => x.Bando != q.Bando && x is UnidadHeroe && m.Visible(x, q.Bando)) as UnidadHeroe;

            if (yo.Fraccion < Retirada) retirandose = true;
            if (enBase && yo.Fraccion > 0.9f) retirandose = false;
            if (yo.Fraccion > 0.7f && retirandose && !enBase && enemigo == null) retirandose = false;
            if (!retirandose && enBase && yo.Fraccion < 0.8f) retirandose = true;

            // Torre enemiga: solo se entra con tropa que aguante los tiros.
            var torre = s.MasCercano(yo.Pos, 14f, yo, (_, q, x) => x.EsEstructura && x.Bando != q.Bando);
            bool cubierto = torre == null || TropaBajo(s, torre) >= 1;

            ulong hechos = 0;
            if (retirandose || (!enBase && enemigo == null && yo.Oro > 1600f && yo.Objetos.Count < DatosMoba.Casillas && s.Tiempo - yo.UltimoDano > 5f && yo.Fraccion < 0.65f)) hechos |= Herido;
            if (enBase) hechos |= EnBase;
            if (dif != Dificultad.Facil && torre != null && torre.Tipo == TipoDeUnidad.Torre && SimMoba.Distancia(torre, yo) < torre.Alcance + 1.5f && (!cubierto || (torre.Objetivo == yo && yo.Fraccion < 0.8f))) hechos |= TorreEncima;
            if (enemigo != null)
            {
                float mios = Fuerza(s, yo.Bando, enemigo.Pos), suyos = Fuerza(s, (Bando)(1 - (int)yo.Bando), enemigo.Pos);   // del rival, solo lo visible
                bool bajoSuTorre = torre != null && torre.Tipo == TipoDeUnidad.Torre && Vector2.Distance(enemigo.Pos, torre.Pos) < torre.Alcance;
                bool vale = (mios >= suyos * (dif == Dificultad.Facil ? 0.7f : 0.9f) || enemigo.Fraccion < 0.3f) && (!bajoSuTorre || (cubierto && enemigo.Fraccion < 0.35f));
                float d = SimMoba.Distancia(yo, enemigo);
                if (vale && d < yo.Alcance + 7f) hechos |= Ventaja;
                else if (suyos > mios * 1.4f && d < 9f) hechos |= Superado;
            }
            var invasor = s.MasCercano(s.Nucleos[(int)yo.Bando].Pos, 26f, yo, (m, q, x) => x.Bando != q.Bando && x.Bando != Bando.Neutral && m.Visible(x, q.Bando));
            if (invasor != null && Vector2.Distance(yo.Pos, casa) < 90f) hechos |= BaseAmenazada;
            if (s.ConvoyActivo && yo.Fraccion > 0.5f && (Puesto == 2 || Vector2.Distance(yo.Pos, s.ConvoyPos) < 45f)) hechos |= HayConvoy;
            int campo = Puesto == 2 && s.Tiempo < 600f && yo.Fraccion > 0.45f ? CampoCercano(s) : -1;
            if (campo >= 0) hechos |= HayChatarra;
            if (torre != null && cubierto && s.Vulnerable(torre) && SimMoba.Distancia(yo, torre) < yo.Alcance + 6f) hechos |= TorreATiro;

            // La meta mas urgente; con el convoy en juego, escoltar pesa mas que pelear lejos de el.
            ulong meta = (hechos & Herido) != 0 ? Sano
                : (hechos & (TorreEncima | Superado)) != 0 ? Aparte
                : (hechos & BaseAmenazada) != 0 ? BaseSegura
                : (hechos & Ventaja) != 0 ? RivalFuera
                : (hechos & HayConvoy) != 0 ? ConvoyNuestro
                : (hechos & HayChatarra) != 0 ? Chatarra
                : Carriles;
            Estado = s.SinPlanificador ? PorPrioridad(hechos, meta) : Planear(s, hechos, meta);
            UltimoPlan = s.Tiempo;
            Hacer(s, enemigo, invasor, torre, cubierto, campo, enBase, casa);
        }

        string Planear(SimMoba s, ulong hechos, ulong meta)
        {
            plan.Empezar(hechos, new MetaGoap("meta", meta, meta), acciones);
            plan.Avanzar(64);
            Planes++;
            if (plan.Estado != Busqueda.Exito || plan.LargoDelPlan == 0) return "empujar";
            var primera = acciones[plan.AccionDelPlan(0)].Nombre;
            // Meta, acciones y costo cada vez que el plan cambia. Se anota sin armar texto (no pide memoria en combate);
            // las lineas se escriben al terminar o pausar la partida (SimMoba.VolcarPlanes).
            if (s.Registro != null && (meta != metaAnotada || primera != accionAnotada))
            {
                metaAnotada = meta; accionAnotada = primera;
                ulong pasos = 0;
                for (int i = Mathf.Min(plan.LargoDelPlan, 8) - 1; i >= 0; i--) pasos = pasos << 8 | (ulong)(plan.AccionDelPlan(i) + 1);
                s.Anotar(yo, meta, pasos, plan.CostoDelPlan);
            }
            return primera;
        }

        // Sin GOAP (-goapoff): la primera accion que corresponde a la meta, sin buscar.
        static string PorPrioridad(ulong hechos, ulong meta)
        {
            if (meta == Sano) return (hechos & EnBase) != 0 ? "curar" : "volver";
            foreach (var a in acciones) if (a.Aplicable(hechos) && (a.EfValor & meta) != 0) return a.Nombre;
            return "empujar";
        }

        public static string TextoDePlan(Bando bando, string heroe, ulong meta, ulong pasos, float costo, float tiempo)
        {
            var texto = "";
            for (; pasos != 0; pasos >>= 8) texto += (texto.Length == 0 ? "" : ">") + acciones[(int)(pasos & 255) - 1].Nombre;
            return $"[GOAP] modo moba: {DatosMoba.NombresDeBando[(int)bando]} {heroe} {NombreDeMeta(meta)} = {texto} (costo {costo.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)}) t={(int)tiempo / 60:00}:{(int)tiempo % 60:00}";
        }

        static string NombreDeMeta(ulong m)
            => m == Sano ? "Sobrevivir" : m == Aparte ? "Apartarse" : m == BaseSegura ? "DefenderBase" : m == RivalFuera ? "Pelear"
                : m == ConvoyNuestro ? "Convoy" : m == Chatarra ? "Campamento" : "EmpujarCarril";

        ulong metaAnotada;
        string accionAnotada;

        void Hacer(SimMoba s, UnidadHeroe enemigo, Unidad invasor, Unidad torre, bool cubierto, int campo, bool enBase, Vector2 casa)
        {
            switch (Estado)
            {
                case "volver":
                    Habilidades(s, enemigo, true);
                    if (enemigo == null && Vector2.Distance(yo.Pos, casa) > 35f && s.Tiempo - yo.UltimoDano > 4f) s.OrdenRegresar(yo);
                    else s.OrdenMover(yo, casa);
                    break;
                case "curar":
                    s.OrdenMover(yo, casa + new Vector2(yo.Bando == Bando.Aurora ? 3 : -3, 0));
                    break;
                case "salir de torre":
                    s.OrdenMover(yo, yo.Pos + (yo.Pos - torre.Pos).normalized * 6f);
                    break;
                case "replegarse":
                    Habilidades(s, enemigo, true);
                    s.OrdenMover(yo, yo.Pos + (casa - yo.Pos).normalized * 8f);
                    break;
                case "defender":
                    Habilidades(s, invasor as UnidadHeroe, false, invasor);
                    s.OrdenAvanzar(yo, invasor.Pos);
                    break;
                case "pelear":
                {
                    var blanco = dif == Dificultad.Facil ? enemigo : MasDebil(s, yo.Alcance + 5f) ?? enemigo;
                    Habilidades(s, blanco, false);
                    // Los de distancia se alejan entre tiro y tiro de los que pegan de cerca.
                    if (dif == Dificultad.Dificil && yo.Datos.Distancia && !blanco.Datos.Distancia && SimMoba.Distancia(yo, blanco) < 5f && yo.ProximoAtaque > 0.25f)
                        s.OrdenMover(yo, yo.Pos + (yo.Pos - blanco.Pos).normalized * 4f);
                    else s.OrdenAtacar(yo, blanco);
                    break;
                }
                case "escoltar":
                    Habilidades(s, enemigo, false);
                    s.OrdenAvanzar(yo, s.ConvoyPos + MapaMoba.FueraDeLaVia(casa) * 4f);
                    break;
                case "chatarra":
                {
                    var m = s.Monstruo(campo);
                    if (m == null || !s.Visible(m, yo.Bando)) s.OrdenMover(yo, MapaMoba.Campamentos[campo]);   // a mirar
                    else if (SimMoba.Distancia(yo, m) < yo.Alcance + 3f) { Habilidades(s, null, false, m); s.OrdenAtacar(yo, m); }
                    else s.OrdenMover(yo, m.Pos);
                    break;
                }
                case "asediar":
                    Habilidades(s, enemigo, false);
                    s.OrdenAtacar(yo, torre);
                    break;
                default:
                    Empujar(s);
                    break;
            }
        }

        int CampoCercano(SimMoba s)
        {
            int mejor = -1;
            float d = float.MaxValue;
            for (int i = 0; i < SimMoba.Campos; i++)
            {
                if ((i < 2) != (yo.Bando == Bando.Aurora)) continue;
                var centro = MapaMoba.Campamentos[i];
                if (s.Visible(centro, yo.Bando)) vacioHasta[i] = s.HayMonstruo(i) ? 0f : s.Tiempo + 30f;
                if (s.Tiempo < vacioHasta[i]) continue;
                float e = Vector2.Distance(yo.Pos, centro);
                if (e < d) { d = e; mejor = i; }
            }
            return mejor;
        }

        void Empujar(SimMoba s)
        {
            // El puesto libre, y todos cuando la partida avanza, van al carril mas roto.
            int carril = Carril;
            if (s.Tiempo > 600f || Puesto == 2)
            {
                int mejor = 99;
                for (int c = 0; c < MapaMoba.Carriles; c++)
                {
                    int quedan = 0;
                    for (int t = 0; t < MapaMoba.NivelesDeTorre; t++) if (s.HayTorre((Bando)(1 - (int)yo.Bando), c, t)) quedan++;
                    int puntaje = quedan * 4 + (c == Carril ? 0 : 1);
                    if (puntaje < mejor) { mejor = puntaje; carril = c; }
                }
            }
            // Rematar tropa; el que mejor juega espera al golpe justo.
            var tropa = s.MasCercano(yo.Pos, yo.Alcance + 6f, (yo, tope: yo.Ataque * (dif == Dificultad.Facil ? 0.8f : 1.1f)), (m, q, x) => x.Bando != q.yo.Bando && x.Tipo == TipoDeUnidad.Tropa && x.Vida < q.tope && m.Visible(x, q.yo.Bando));
            if (tropa != null && (dif != Dificultad.Facil || s.Azar.NextDouble() < 0.4)) { s.OrdenAtacar(yo, tropa); return; }

            // Frente: la tropa propia mas adelantada del carril.
            float frente = 0f;
            bool hay = false;
            foreach (var u in s.Unidades)
                if (u.Viva && u.Tipo == TipoDeUnidad.Tropa && u.Bando == yo.Bando && u.Carril == carril)
                {
                    float a = MapaMoba.Avance(carril, yo.Bando, u.Pos);
                    if (a > frente) { frente = a; hay = true; }
                }
            if (!hay) frente = 40f;
            Vector2 puesto = MapaMoba.PuntoDeCarril(carril, yo.Bando, frente - (yo.Datos.Distancia ? 4f : 1f));
            var cerca = s.MasCercano(yo.Pos, yo.Alcance + 4f, yo, (m, q, x) => x.Bando != q.Bando && x.Tipo == TipoDeUnidad.Tropa && m.Visible(x, q.Bando));
            if (cerca != null && Vector2.Distance(yo.Pos, puesto) < 12f)
            {
                if (yo.Mana > yo.ManaMax * 0.55f) Habilidades(s, null, false, cerca);
                s.OrdenAtacar(yo, cerca);
                return;
            }
            s.OrdenAvanzar(yo, puesto);
        }

        static int TropaBajo(SimMoba s, Unidad torre)
        {
            int n = 0;
            foreach (var u in s.Unidades) if (u.Viva && u.Tipo == TipoDeUnidad.Tropa && u.Bando != torre.Bando && (u.Pos - torre.Pos).sqrMagnitude < 121f) n++;
            return n;
        }

        float Fuerza(SimMoba s, Bando b, Vector2 p)
        {
            float f = 0f;
            foreach (var h in s.Heroes) if (h.Viva && h.Bando == b && (h.Pos - p).sqrMagnitude < 196f && s.Visible(h, yo.Bando)) f += h.Fraccion * (1f + h.NivelDeHeroe * 0.12f + h.Objetos.Count * 0.15f);
            foreach (var u in s.Unidades)
            {
                if (!u.Viva || u.Bando != b) continue;
                // La distancia primero: mirar la niebla es lo caro y solo hace falta para los que estan cerca.
                if (u.Tipo == TipoDeUnidad.Tropa && (u.Pos - p).sqrMagnitude < 64f && s.Visible(u, yo.Bando)) f += 0.08f;
                if (u.Tipo == TipoDeUnidad.Torre && (u.Pos - p).sqrMagnitude < 121f) f += 1.2f;   // las estructuras se conocen
            }
            return f;
        }

        UnidadHeroe MasDebil(SimMoba s, float radio)
        {
            UnidadHeroe mejor = null;
            foreach (var h in s.Heroes)
                if (h.Viva && h.Bando != yo.Bando && SimMoba.Distancia(yo, h) < radio && s.Visible(h, yo.Bando) && (mejor == null || h.Vida < mejor.Vida)) mejor = h;
            return mejor;
        }

        // Llamar al tren conviene si hay mas rivales que propios cerca de las vias.
        bool ConvieneElTren(SimMoba s)
        {
            int suyos = 0, mios = 0;
            foreach (var h in s.Heroes)
                if (h.Viva && MapaMoba.DistanciaAVia(h.Pos) < 6f && s.Visible(h, yo.Bando)) { if (h.Bando == yo.Bando) mios++; else suyos++; }
            return suyos > 0 && suyos >= mios;
        }

        // blanco: heroe enemigo (o null); otro: tropa o chatarrero cuando se farmea.
        void Habilidades(SimMoba s, UnidadHeroe blanco, bool huyendo, Unidad otro = null)
        {
            if (s.Azar.NextDouble() > (dif == Dificultad.Facil ? 0.3f : dif == Dificultad.Normal ? 0.7f : 1f)) return;
            Unidad u = (Unidad)blanco ?? otro;
            Vector2 casa = MapaMoba.Bases[(int)yo.Bando];
            for (int i = 3; i >= 0; i--)
            {
                if (!s.Lista(yo, i)) continue;
                var a = yo.Datos.Habilidades[i];
                if (a.Forma == FormaDeHabilidad.LlamarTren) { if (ConvieneElTren(s) && s.Lanzar(yo, i, yo.Pos)) return; continue; }
                if (i == 3 && blanco == null) continue;
                switch (a.Forma)
                {
                    case FormaDeHabilidad.CurarAliado:
                        if (s.Lanzar(yo, i, yo.Pos)) return;
                        break;
                    case FormaDeHabilidad.Revelar:
                        if (blanco != null && s.Lanzar(yo, i, yo.Pos)) return;
                        break;
                    case FormaDeHabilidad.Mejora:
                    {
                        if (a.Quieto > 0f && (huyendo || blanco == null || SimMoba.Distancia(yo, blanco) > yo.Alcance + a.AlcanceExtra)) break;
                        if (a.Curacion > 0f)
                        {
                            foreach (var h in s.Heroes)
                                if (h.Viva && h.Bando == yo.Bando && h.Fraccion < 0.55f && Vector2.Distance(h.Pos, yo.Pos) < a.Radio) { s.Lanzar(yo, i, yo.Pos); return; }
                        }
                        else if (blanco != null && SimMoba.Distancia(yo, blanco) < 10f) { s.Lanzar(yo, i, yo.Pos); return; }
                        break;
                    }
                    case FormaDeHabilidad.Salto:
                        if (huyendo) { if (s.Lanzar(yo, i, yo.Pos + (casa - yo.Pos).normalized * a.Alcance)) return; }
                        else if (blanco != null && SimMoba.Distancia(yo, blanco) < a.Alcance + 1f && (!yo.Datos.Distancia || blanco.Fraccion < 0.35f))
                        {
                            if (s.Lanzar(yo, i, Apuntar(s, blanco, 40f))) return;
                        }
                        break;
                    case FormaDeHabilidad.Barrera:
                        if (blanco != null && SimMoba.Distancia(yo, blanco) < a.Alcance && s.Lanzar(yo, i, Vector2.Lerp(yo.Pos, blanco.Pos, huyendo ? 0.5f : 1.1f))) return;
                        break;
                    case FormaDeHabilidad.Canje:
                    {
                        // Cambiar de lugar solo conviene si arrastra al rival bajo la torre propia o si escapando deja atras al que estorba.
                        if (blanco == null || Vector2.Distance(yo.Pos, blanco.Pos) > a.Alcance) break;
                        bool bajoLaMia = s.MasCercano(yo.Pos, 10f, yo, (_, q, x) => x.Tipo == TipoDeUnidad.Torre && x.Bando == q.Bando) != null;
                        bool estorba = huyendo && Vector2.Distance(blanco.Pos, casa) < Vector2.Distance(yo.Pos, casa);
                        if ((bajoLaMia || estorba) && s.Lanzar(yo, i, blanco.Pos, blanco)) return;
                        break;
                    }
                    case FormaDeHabilidad.Senuelo:
                        if (u != null && Vector2.Distance(yo.Pos, u.Pos) < 11f && s.Lanzar(yo, i, Vector2.Lerp(yo.Pos, u.Pos, 0.7f))) return;
                        break;
                    default:
                    {
                        if (u == null || !u.Viva || u.EsEstructura) break;
                        float d = Vector2.Distance(yo.Pos, u.Pos);
                        float alcance = a.Forma == FormaDeHabilidad.ZonaPropia ? a.Radio * 0.85f : a.Forma == FormaDeHabilidad.Torreta ? 12f : a.Alcance;
                        if (d > alcance) break;
                        float vel = a.Forma == FormaDeHabilidad.Proyectil ? 22f : 100f;
                        if (s.Lanzar(yo, i, Apuntar(s, u, vel), u)) return;
                        break;
                    }
                }
            }
        }

        Vector2 Apuntar(SimMoba s, Unidad u, float velocidad)
        {
            Vector2 p = u.Pos;
            if (u is UnidadHeroe h && h.Orden != Orden.Nada && dif != Dificultad.Facil && SimMoba.Distancia(yo, u) > 4f)
                p += h.Mira * h.Velocidad * (Vector2.Distance(yo.Pos, u.Pos) / velocidad) * (dif == Dificultad.Dificil ? 1f : 0.5f);
            float error = dif == Dificultad.Facil ? 2.8f : dif == Dificultad.Normal ? 1.1f : 0.25f;
            if (s.Palancas != null && yo.Bando == Bando.Ceniza) error /= s.Palancas.Punteria;
            return p + new Vector2((float)s.Azar.NextDouble() - 0.5f, (float)s.Azar.NextDouble() - 0.5f) * (2f * error);
        }
    }
}
