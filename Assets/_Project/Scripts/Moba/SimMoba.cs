using System.Collections.Generic;
using UnityEngine;

namespace SP.Moba
{
    // La partida entera sin escena, fisica ni reloj de Unity: se le da un paso de tiempo y emite eventos que la vista dibuja.
    // Con la misma semilla y los mismos pasos, sale igual.
    public sealed partial class SimMoba
    {
        public const float PrimeraOleada = 8f, EntreOleadas = 30f, Derrumbe = 1500f;
        public const int TropasPorBando = 30;
        public readonly List<Unidad> Unidades = new List<Unidad>(256);
        public readonly List<UnidadHeroe> Heroes = new List<UnidadHeroe>(10);
        public readonly List<Proyectil> Proyectiles = new List<Proyectil>(128);
        public readonly List<Zona> Zonas = new List<Zona>(32);
        public readonly List<Evento> Eventos = new List<Evento>(128);
        public bool GuardarEventos = true;
        public float Tiempo;
        public Bando? Ganador;
        public readonly int[] Bajas = new int[2], TorresDerribadas = new int[2];
        public readonly Dificultad[] Dificultades = new Dificultad[2];
        public readonly Unidad[] Nucleos = new Unidad[2];
        public System.Random Azar;
        public SP.Adaptativa.IPalancasDeRival Palancas;   // null = sin dificultad adaptativa; el jugador es del bando Aurora
        public System.Action<string> Registro;   // lineas del plan de cada bot (null: no se anota nada)
        struct Anotacion { public Bando Bando; public string Heroe; public ulong Meta, Pasos; public float Costo, Tiempo; }
        readonly Anotacion[] planes = new Anotacion[8192];
        int anotados;
        public bool RegistroAlInstante;          // -goaplog: una linea en el momento (para cruzar con un video)

        internal void Anotar(UnidadHeroe h, ulong meta, ulong pasos, float costo)
        {
            planes[anotados % planes.Length] = new Anotacion { Bando = h.Bando, Heroe = h.Nombre, Meta = meta, Pasos = pasos, Costo = costo, Tiempo = Tiempo };
            anotados++;
            if (RegistroAlInstante) VolcarPlanes();
        }

        int volcados;
        // Escribe los planes anotados desde la ultima vez.
        public void VolcarPlanes()
        {
            if (Registro == null) return;
            for (volcados = Mathf.Max(volcados, anotados - planes.Length); volcados < anotados; volcados++)
            {
                var a = planes[volcados % planes.Length];
                Registro(BotMoba.TextoDePlan(a.Bando, a.Heroe, a.Meta, a.Pasos, a.Costo, a.Tiempo));
            }
        }
        public bool SinPlanificador;             // -goapoff: los bots eligen por prioridad fija, sin GOAP

        float proximaOleada = PrimeraOleada;
        int oleada, ids;
        public const int Campos = 4;
        readonly float[] reaparicionDeCampo = new float[Campos];
        public const int MaximoPorCampo = 3;
        readonly List<Unidad>[] deCampo = { new List<Unidad>(), new List<Unidad>(), new List<Unidad>(), new List<Unidad>() };
        readonly int[] apariciones = new int[Campos];
        public int Relevos { get; private set; }

        // heroes[b]: indices de DatosMoba.Heroes del bando b (hasta 5).
        public SimMoba(int semilla, int[] aurora, int[] ceniza, Dificultad difAurora, Dificultad difCeniza)
        {
            Azar = new System.Random(semilla);
            Reservar();
            PrepararFrases();
            Dificultades[0] = difAurora; Dificultades[1] = difCeniza;
            for (int b = 0; b < 2; b++)
            {
                var bando = (Bando)b;
                var n = Nueva(new Unidad(), bando, TipoDeUnidad.Nucleo, MapaMoba.Bases[b] + (b == 0 ? new Vector2(1, 1) : new Vector2(-1, -1)), 11000f);
                n.Radio = 3.2f; n.Armadura = 20f;
                Nucleos[b] = n;
                for (int c = 0; c < MapaMoba.Carriles; c++)
                    for (int t = 0; t < MapaMoba.NivelesDeTorre; t++)
                    {
                        var u = Nueva(new Unidad(), bando, TipoDeUnidad.Torre, MapaMoba.PosicionDeTorre(c, t, bando), 5700f + 800f * t);
                        u.Carril = c; u.Nivel = t; u.Radio = 1.7f; u.Ataque = 150f + 20f * t; u.Alcance = 11f; u.Periodo = 1.1f; u.Armadura = 30f;
                    }
                var lista = b == 0 ? aurora : ceniza;
                for (int i = 0; i < lista.Length; i++) NuevoHeroe(bando, lista[i], i, Dificultades[b]);
            }
        }

        public UnidadHeroe NuevoHeroe(Bando bando, int indice, int puesto, Dificultad dif)
        {
            var h = new UnidadHeroe { Indice = indice };
            var d = DatosMoba.Heroes[indice];
            Nueva(h, bando, TipoDeUnidad.Heroe, Aparicion(bando, puesto), d.Vida);
            h.Rangos[0] = 1;
            Recalcular(h);
            h.Vida = h.VidaMax; h.Mana = h.ManaMax;
            h.Bot = new BotMoba(h, puesto, dif);
            Heroes.Add(h);
            return h;
        }

        static Vector2 Aparicion(Bando b, int puesto)
        {
            float a = puesto * 1.25f;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            return MapaMoba.Bases[(int)b] + (b == Bando.Aurora ? d : new Vector2(-d.y, -d.x)) * 6.5f;
        }

        Unidad Nueva(Unidad u, Bando bando, TipoDeUnidad tipo, Vector2 pos, float vida)
        {
            u.Id = ++ids; u.Bando = bando; u.Tipo = tipo; u.Pos = pos; u.Vida = u.VidaMax = vida;
            Unidades.Add(u);
            return u;
        }

        public void Recalcular(UnidadHeroe h)
        {
            var d = h.Datos;
            int n = h.NivelDeHeroe - 1;
            float vidaAntes = h.VidaMax, manaAntes = h.ManaMax;
            float vida = d.Vida + d.VidaPorNivel * n, mana = d.Mana + 28f * n, ataque = d.Ataque + d.AtaquePorNivel * n;
            float poder = 6f * n, armadura = d.Armadura + 2.6f * n, velocidad = d.Velocidad, cadencia = 0.025f * n, robo = 0f, recarga = 0f, regen = 3f + 0.2f * n;
            foreach (int i in h.Objetos)
            {
                var o = DatosMoba.Objetos[i];
                vida += o.Vida; mana += o.Mana; ataque += o.Ataque; poder += o.Poder; armadura += o.Armadura; velocidad += o.Velocidad;
                cadencia += o.Cadencia; robo += o.Robo; recarga += o.Recarga; regen += o.RegenMana;
            }
            h.VidaMax = vida; h.ManaMax = mana; h.Ataque = ataque; h.Poder = poder; h.Armadura = armadura; h.Velocidad = velocidad;
            h.Alcance = d.Alcance; h.Periodo = d.Periodo / (1f + cadencia); h.Robo = robo; h.Recarga = Mathf.Min(0.4f, recarga); h.RegenMana = regen;
            if (h.Viva) { h.Vida += Mathf.Max(0f, vida - vidaAntes); h.Mana += Mathf.Max(0f, mana - manaAntes); }
        }

        public void Emitir(TipoDeEvento tipo, Vector2 a, Color color = default, float radio = 0f, Vector2 b = default, string texto = null, Unidad u = null)
        {
            if (GuardarEventos) Eventos.Add(new Evento { Tipo = tipo, A = a, B = b, Color = color, Radio = radio, Texto = texto, Unidad = u });
        }

        public void Anunciar(string texto, Bando b) => Emitir(TipoDeEvento.Anuncio, default, DatosMoba.ColoresDeBando[(int)b], texto: texto);

        // ------------------------------------------------------------ paso
        public void Paso(float dt)
        {
            if (Ganador.HasValue || dt <= 0f) return;
            Tiempo += dt;
            Oleadas();
            Campamentos(dt);
            Cruce(dt);
            int cuantas = Unidades.Count;
            // El orden se sortea en cada paso: ningun bando pega siempre primero.
            bool alReves = Azar.Next(2) == 0;
            for (int i = 0; i < cuantas && !Ganador.HasValue; i++)
            {
                var u = Unidades[alReves ? cuantas - 1 - i : i];
                if (u is UnidadHeroe h) { PasoDeHeroe(h, dt); continue; }
                if (!u.Viva) continue;
                Estados(u, dt);
                if (!u.Viva || u.Aturdido > 0f) continue;
                switch (u.Tipo)
                {
                    case TipoDeUnidad.Tropa: PasoDeTropa(u, dt); break;
                    case TipoDeUnidad.Torre: PasoDeTorre(u); break;
                    case TipoDeUnidad.Monstruo: PasoDeMonstruo(u, dt); break;
                    case TipoDeUnidad.Ingenio: PasoDeIngenio(u); break;
                }
            }
            Separar();
            PasoDeProyectiles(dt);
            PasoDeZonas(dt);
            if (Tiempo > Derrumbe) DesgastarEstructuras(dt);
            Retirar();
        }

        void Estados(Unidad u, float dt)
        {
            u.ProximoAtaque -= dt; u.Aturdido -= dt; u.Inmovilizado -= dt; u.Lento -= dt; u.Marcado -= dt;
            if (u.EscudoTiempo > 0f) { u.EscudoTiempo -= dt; if (u.EscudoTiempo <= 0f) u.Escudo = 0f; }
            if (u.QuemaTiempo > 0f) { u.QuemaTiempo -= dt; Danar(u.Quemador, u, u.QuemaPorSegundo * dt, false); }
        }

        void Oleadas()
        {
            if (Tiempo < proximaOleada) return;
            proximaOleada += EntreOleadas;
            oleada++;
            float crece = 1f + Tiempo / 60f * 0.055f;
            int primero = Azar.Next(2);
            for (int k = 0; k < 2; k++)
                for (int c = 0; c < MapaMoba.Carriles; c++)
                {
                    int b = k ^ primero;
                    var bando = (Bando)b;
                    bool arrasado = !HayTorre((Bando)(1 - b), c, 1);   // sin torre interior enfrente, la oleada trae un ariete extra
                    int n = 6 + (oleada % 3 == 0 ? 1 : 0) + (arrasado ? 1 : 0);
                    var ruta = MapaMoba.Ruta(c, bando);
                    Vector2 dir = (ruta[1] - ruta[0]).normalized;
                    for (int i = 0; i < n; i++)
                    {
                        int clase = i < 3 ? 0 : i < 6 ? 1 : 2;
                        NuevaTropa(bando, c, clase, ruta[0] + dir * (7f - i * 0.9f) + new Vector2(-dir.y, dir.x) * ((i % 3 - 1) * (b == 0 ? 1.3f : -1.3f)), ruta, 1, crece);
                    }
                }
            if (oleada == 1) Anunciar("Salen las tropas", Bando.Neutral);
        }

        public int Tropas(Bando b)
        {
            int n = 0;
            foreach (var u in Unidades) if (u.Viva && u.Tipo == TipoDeUnidad.Tropa && u.Bando == b) n++;
            return n;
        }

        void NuevaTropa(Bando bando, int carril, int clase, Vector2 pos, Vector2[] ruta, int punto, float crece)
        {
            if (Tropas(bando) >= TropasPorBando) return;
            float vida = (clase == 0 ? 430f : clase == 1 ? 270f : 900f) * crece;
            var u = Nueva(UnidadLibre(), bando, TipoDeUnidad.Tropa, pos, vida);
            u.Clase = clase; u.Carril = carril; u.Ruta = ruta; u.Punto = punto; u.Velocidad = 4.4f;
            u.Ataque = (clase == 0 ? 15f : clase == 1 ? 23f : 48f) * crece;
            u.Alcance = clase == 0 ? 1.6f : clase == 1 ? 7f : 9f; u.Periodo = clase == 2 ? 2f : 1.25f;
            u.Radio = clase == 2 ? 1.1f : 0.55f; u.Armadura = clase == 0 ? 12f : clase == 2 ? 30f : 0f;
            u.ProximoAtaque = (float)Azar.NextDouble() * 0.5f;
        }

        // Campamentos espejados: 0 con 3 y 1 con 2.
        public static int PuestoDeCampo(int campo) => campo == 0 || campo == 3 ? 0 : 1;

        void Campamentos(float dt)
        {
            for (int i = 0; i < Campos; i++)
            {
                var vivos = deCampo[i];
                if (HayMonstruo(i)) continue;
                if (vivos.Count > 0) { reaparicionDeCampo[i] = Tiempo + vivos[0].Neutral.Reaparicion; vivos.Clear(); }
                if (Tiempo < 35f || Tiempo < reaparicionDeCampo[i]) continue;
                var n = NeutralesMoba.Para(PuestoDeCampo(i), apariciones[i]++);
                float crece = 1f + Tiempo / 60f * 0.05f;
                int cuantos = Mathf.Clamp(n.Cantidad, 1, MaximoPorCampo);
                for (int k = 0; k < cuantos; k++)
                {
                    Vector2 p = MapaMoba.Campamentos[i] + (cuantos == 1 ? Vector2.zero : new Vector2(Mathf.Cos(k * 2.0944f), Mathf.Sin(k * 2.0944f)) * (n.Radio + 0.6f));
                    var m = Nueva(UnidadLibre(), Bando.Neutral, TipoDeUnidad.Monstruo, p, n.Vida * crece);
                    m.Neutral = n; m.Campo = i; m.Guarida = p; m.Radio = n.Radio; m.Velocidad = n.Velocidad;
                    m.Ataque = n.Dano * crece; m.Alcance = n.Alcance; m.Periodo = n.Periodo; m.Armadura = n.Armadura;
                    vivos.Add(m);
                }
            }
        }

        public bool HayMonstruo(int i) => Monstruo(i) != null;
        public Unidad Monstruo(int i)
        {
            foreach (var m in deCampo[i]) if (m.Viva) return m;
            return null;
        }

        // Cayo un neutral: premio para quien lo remato y, si era el ultimo del campamento, ventaja para su equipo.
        void Premiar(Unidad o, Unidad origen, UnidadHeroe asesino)
        {
            var n = o.Neutral;
            if (n == null || origen == null) return;
            Bando b = origen.Bando;
            if (asesino != null) Cobrar(asesino, n.Oro);
            Repartir(b, o.Pos, n.Experiencia, asesino, 0f);
            if (n.VentajaSegundos <= 0f || HayMonstruo(o.Campo)) return;
            foreach (var h in Heroes) if (h.Bando == b) { h.Ventaja = n; h.VentajaHasta = Tiempo + n.VentajaSegundos; }
            Anunciar(Frase(DatosMoba.NombresDeBando[(int)b], " gano la ventaja de ", n.Nombre), b);
        }

        public NeutralMoba VentajaDe(UnidadHeroe h) => h.Ventaja != null && Tiempo < h.VentajaHasta ? h.Ventaja : null;

        // ------------------------------------------------------------ consultas
        public bool HayTorre(Bando b, int carril, int nivel)
        {
            foreach (var u in Unidades) if (u.Tipo == TipoDeUnidad.Torre && u.Viva && u.Bando == b && u.Carril == carril && u.Nivel == nivel) return true;
            return false;
        }

        public bool Vulnerable(Unidad u)
        {
            if (u.Tipo == TipoDeUnidad.Torre) return u.Nivel == 0 || !HayTorre(u.Bando, u.Carril, u.Nivel - 1);
            if (u.Tipo == TipoDeUnidad.Nucleo) return !HayTorre(u.Bando, 0, 1) || !HayTorre(u.Bando, 1, 1);
            return true;
        }

        public static bool Enemigos(Unidad a, Unidad b) => a.Bando != b.Bando;

        public Unidad MasCercano(Vector2 p, float radio, System.Predicate<Unidad> vale)
        {
            Unidad mejor = null;
            float d = radio * radio;
            for (int i = 0; i < Unidades.Count; i++)
            {
                var u = Unidades[i];
                if (!u.Viva) continue;
                float e = (u.Pos - p).sqrMagnitude;
                if (e < d && vale(u)) { d = e; mejor = u; }
            }
            return mejor;
        }

        // sub06: la misma busqueda con lo que el filtro necesita como argumento; con un lambda sin capturas no pide memoria
        // (las capturas de "x => Enemigos(u, x)" eran 14 KB por cuadro).
        public Unidad MasCercano<T>(Vector2 p, float radio, T quien, System.Func<SimMoba, T, Unidad, bool> vale)
        {
            Unidad mejor = null;
            float d = radio * radio;
            for (int i = 0; i < Unidades.Count; i++)
            {
                var u = Unidades[i];
                if (!u.Viva) continue;
                float e = (u.Pos - p).sqrMagnitude;
                if (e < d && vale(this, quien, u)) { d = e; mejor = u; }
            }
            return mejor;
        }

        public static float Distancia(Unidad a, Unidad b) => Vector2.Distance(a.Pos, b.Pos) - b.Radio;

        // ------------------------------------------------------------ movimiento
        float VelocidadActual(Unidad u)
        {
            float v = u.Velocidad;
            if (u is UnidadHeroe h && h.Bono.Tiempo > 0f) v += h.Bono.Velocidad;
            if (u is UnidadHeroe con) v += VentajaDe(con)?.VentajaVelocidad ?? 0f;
            if (u.Lento > 0f) v *= 1f - u.LentoFuerza;
            return v;
        }

        void Mover(Unidad u, Vector2 hacia, float dt)
        {
            if (u.Inmovilizado > 0f || u.Aturdido > 0f) return;
            Vector2 d = hacia - u.Pos;
            float l = d.magnitude;
            bool cuida = TrenCerca && CuidaLaVia(u);
            float margen = MapaMoba.MedioAnchoDeVia + u.Radio + 0.8f;
            // Ya esta sobre las vias: salir por el lado mas cercano antes que cualquier otra cosa.
            if (cuida && MapaMoba.DistanciaAVia(u.Pos) < margen) { d = MapaMoba.FueraDeLaVia(u.Pos); l = 1f; cuida = false; u.Mira = d; u.Pos = MapaMoba.Sacar(u.Pos + d * VelocidadActual(u) * dt, u.Radio); return; }
            if (l < 0.05f) return;
            u.Mira = d / l;
            var nueva = MapaMoba.Sacar(u.Pos + u.Mira * Mathf.Min(l, VelocidadActual(u) * dt), u.Radio);
            if (cuida && MapaMoba.DistanciaAVia(nueva) < margen) return;   // espera a que pase
            u.Pos = nueva;
        }

        void Separar()
        {
            Cortar();
            int n = Unidades.Count;
            for (int i = 0; i < n; i++)
            {
                var a = Unidades[i];
                if (!a.Viva || a.EsEstructura) continue;
                for (int j = 0; j < n; j++)
                {
                    if (i == j) continue;
                    var b = Unidades[j];
                    if (!b.Viva) continue;
                    float min = a.Radio + b.Radio;
                    float dx = a.Pos.x - b.Pos.x, dy = a.Pos.y - b.Pos.y, d2 = dx * dx + dy * dy;
                    if (d2 >= min * min) continue;
                    float d = Mathf.Sqrt(d2);
                    Vector2 dir = d < 0.01f ? new Vector2(Mathf.Cos(a.Id), Mathf.Sin(a.Id)) : new Vector2(dx / d, dy / d);
                    // Contra una estructura sale del todo y un poco de costado (hacia donde ya iba), para rodearla sin preferir una mano.
                    if (b.EsEstructura)
                    {
                        var costado = new Vector2(-dir.y, dir.x);
                        a.Pos += dir * (min - d) + costado * (Vector2.Dot(costado, a.Mira) < 0f ? -0.08f : 0.08f);
                    }
                    else a.Pos += dir * ((min - d) * 0.25f);
                }
            }
        }

        // ------------------------------------------------------------ ataques
        void Atacar(Unidad a, Unidad o)
        {
            if (a.ProximoAtaque > 0f) return;
            float periodo = a.Periodo, dano = a.Ataque;
            var h = a as UnidadHeroe;
            if (h != null)
            {
                if (h.Bono.Tiempo > 0f) { periodo /= 1f + h.Bono.Cadencia; dano *= 1f + h.Bono.Fuerza; }
                dano *= 1f + (VentajaDe(h)?.VentajaFuerza ?? 0f);
                h.Regresando = 0f;
                if (o is UnidadHeroe) h.AgredioAHeroe = Tiempo;
            }
            if (a.Tipo == TipoDeUnidad.Torre)
            {
                if (a.Objetivo == o && o is UnidadHeroe) a.Rampa = Mathf.Min(a.Rampa + 0.3f, 1.2f); else a.Rampa = 0f;
                a.Objetivo = o;
                dano *= 1f + a.Rampa;
                if (o.Tipo == TipoDeUnidad.Tropa) dano = o.VidaMax * (o.Clase == 2 ? 0.2f : o.Clase == 0 ? 0.4f : 0.6f);
            }
            a.ProximoAtaque = periodo;
            a.Mira = (o.Pos - a.Pos).normalized;
            if (a.Alcance > 4f && a.Ataque > 0f)
            {
                var bala = Disparar(); bala.Pos = a.Pos; bala.Sigue = o; bala.Origen = a; bala.Bando = a.Bando; bala.Dano = dano; bala.Velocidad = a.EsEstructura ? 26f : 24f; bala.Radio = 0.3f;
                Emitir(TipoDeEvento.Disparo, a.Pos, u: a);
            }
            else
            {
                Emitir(TipoDeEvento.Golpe, o.Pos, DatosMoba.ColoresDeBando[(int)a.Bando], 0.5f, a.Pos, u: a);
                Danar(a, o, dano, true);
            }
        }

        public void Danar(Unidad origen, Unidad o, float dano, bool basico)
        {
            if (o == null || !o.Viva || dano <= 0f || Ganador.HasValue || !Vulnerable(o)) return;
            var h = origen as UnidadHeroe;
            if (h == null && origen != null && origen.Dueno != null) h = origen.Dueno;
            if (h != null) dano *= Dificultades[(int)h.Bando] == Dificultad.Facil ? 0.85f : Dificultades[(int)h.Bando] == Dificultad.Dificil ? 1.13f : 1f;
            if (Palancas != null && o is UnidadHeroe && o.Bando == Bando.Aurora && origen != null && origen.Bando == Bando.Ceniza) dano *= Palancas.Dano;
            if (o.EsEstructura)
            {
                // Asedio: sin tropa propia cerca, un heroe solo casi no rasca la torre.
                if (origen is UnidadHeroe && !TropaCerca(origen.Bando, o.Pos, 13f)) dano *= 0.3f;
                if (h != null) h.DanoAEstructuras += dano;
                if (Tiempo > 1200f) dano *= 1f + (Tiempo - 1200f) / 500f;
            }
            if (o.Marcado > 0f) dano *= 1.15f;
            float armadura = o.Armadura + (o is UnidadHeroe b && b.Bono.Tiempo > 0f ? b.Bono.Armadura : 0f);
            if (o is UnidadHeroe aventajado) armadura += VentajaDe(aventajado)?.VentajaArmadura ?? 0f;
            dano *= 100f / (100f + armadura);
            if (o.Escudo > 0f) { float c = Mathf.Min(o.Escudo, dano); o.Escudo -= c; dano -= c; }
            var victima = o as UnidadHeroe;
            if (victima != null)
            {
                victima.UltimoDano = Tiempo; victima.Regresando = 0f;
                if (h != null) { victima.Agresores[h] = Tiempo; h.AgredioAHeroe = Tiempo; h.DanoAHeroes += Mathf.Min(dano, victima.Vida); }
            }
            if (basico && h == origen && h != null && !o.EsEstructura) h.Vida = Mathf.Min(h.VidaMax, h.Vida + dano * h.Robo);
            if (o.Tipo == TipoDeUnidad.Monstruo && origen != null && origen.Viva) o.Objetivo = origen;
            o.Vida -= dano;
            if (o.Vida <= 0f) Matar(o, origen);
        }

        bool TropaCerca(Bando b, Vector2 p, float radio)
        {
            foreach (var u in Unidades) if (u.Viva && u.Tipo == TipoDeUnidad.Tropa && u.Bando == b && (u.Pos - p).sqrMagnitude < radio * radio) return true;
            return false;
        }

        void Matar(Unidad o, Unidad origen)
        {
            o.Viva = false; o.Vida = 0f;
            var asesino = origen as UnidadHeroe ?? origen?.Dueno;
            Emitir(TipoDeEvento.Muerte, o.Pos, DatosMoba.ColoresDeBando[(int)o.Bando], o.Radio, u: o);
            switch (o.Tipo)
            {
                case TipoDeUnidad.Heroe: MorirHeroe((UnidadHeroe)o, asesino); break;
                case TipoDeUnidad.Tropa:
                {
                    Bando b = (Bando)(1 - (int)o.Bando);
                    if (asesino != null) { asesino.Ultimos++; Cobrar(asesino, o.Clase == 2 ? 60f : o.Clase == 0 ? 24f : 18f); }
                    Repartir(b, o.Pos, o.Clase == 2 ? 80 : o.Clase == 0 ? 42 : 32, asesino, 9f);
                    break;
                }
                case TipoDeUnidad.Monstruo:
                    Premiar(o, origen, asesino);
                    break;
                case TipoDeUnidad.Torre:
                {
                    int b = 1 - (int)o.Bando;
                    TorresDerribadas[b]++;
                    foreach (var h in Heroes) if ((int)h.Bando == b) { Cobrar(h, 160f); Experiencia(h, 100); }
                    Anunciar(Frase(DatosMoba.NombresDeBando[b], " derribo una torre del carril ", MapaMoba.NombresDeCarril[o.Carril]), (Bando)b);
                    break;
                }
                case TipoDeUnidad.Nucleo:
                    Ganador = (Bando)(1 - (int)o.Bando);
                    Anunciar(Frase("Nucleo destruido: gana ", DatosMoba.NombresDeBando[(int)Ganador.Value]), Ganador.Value);
                    break;
            }
        }

        void MorirHeroe(UnidadHeroe v, UnidadHeroe asesino)
        {
            v.Muertes++;
            v.Reaparece = 7f + v.NivelDeHeroe * 2f + Mathf.Min(20f, Tiempo / 90f);
                if (Palancas != null && v.Bando == Bando.Aurora) v.Reaparece /= Palancas.Ayuda;
            v.Camino = null; v.Orden = Orden.Nada; v.Objetivo = null; v.Regresando = 0f;
            if (asesino == null)
            {
                float ultimo = 10f;
                foreach (var a in v.Agresores) if (Tiempo - a.Value < ultimo) { ultimo = Tiempo - a.Value; asesino = a.Key; }
            }
            if (asesino != null && asesino.Bando != v.Bando)
            {
                asesino.Bajas++; asesino.Racha++;
                Bajas[(int)asesino.Bando]++;
                Cobrar(asesino, 260f + Mathf.Min(v.Racha, 6) * 60f);
                Experiencia(asesino, 100 + 25 * v.NivelDeHeroe);
                foreach (var a in v.Agresores)
                    if (a.Key != asesino && a.Key.Bando == asesino.Bando && Tiempo - a.Value < 10f) { a.Key.Asistencias++; Cobrar(a.Key, 110f); Experiencia(a.Key, 70 + 10 * v.NivelDeHeroe); }
                Anunciar(Frase(asesino.Nombre, " abatio a ", v.Nombre), asesino.Bando);
            }
            else
            {
                Bajas[1 - (int)v.Bando]++;
                Anunciar(Frase(v.Nombre, " cayo"), (Bando)(1 - (int)v.Bando));
            }
            v.Racha = 0; v.Agresores.Clear();
        }

        void Cobrar(UnidadHeroe h, float oro)
        {
            var d = Dificultades[(int)h.Bando];
            if (h.Bot != null && d != Dificultad.Normal) oro *= d == Dificultad.Facil ? 0.75f : 1.25f;
            h.Oro += oro; h.OroTotal += oro;
        }

        void Repartir(Bando b, Vector2 p, int xp, UnidadHeroe asesino, float oroCercano)
        {
            int n = 0;
            foreach (var h in Heroes) if (h.Bando == b && h.Viva && (h == asesino || (h.Pos - p).sqrMagnitude < 17f * 17f)) n++;
            if (n == 0) return;
            foreach (var h in Heroes)
                if (h.Bando == b && h.Viva && (h == asesino || (h.Pos - p).sqrMagnitude < 17f * 17f))
                {
                    Experiencia(h, Mathf.RoundToInt(xp * (n == 1 ? 1f : 1.3f / n)));
                    if (h != asesino) Cobrar(h, oroCercano);
                }
        }

        // Orden en que suben las habilidades normales (nivel 2 en adelante); la definitiva entra en 5, 9 y 13.
        static readonly int[] ordenDeRangos = { 0, 2, 1, 0, 0, 2, 1, 0, 2, 1, 2, 1 };

        public static int NivelQueDesbloquea(int habilidad)
        {
            if (habilidad == 3) return 5;
            if (habilidad == 0) return 1;
            for (int n = 2, usados = 1; n <= DatosMoba.NivelMaximo; n++)
                if (n != 5 && n != 9 && n != 13 && usados < ordenDeRangos.Length && ordenDeRangos[usados++] == habilidad) return n;
            return DatosMoba.NivelMaximo;
        }

        public static int PuntosLibres(UnidadHeroe h) => h.NivelDeHeroe - h.Rangos[0] - h.Rangos[1] - h.Rangos[2] - h.Rangos[3];

        // Una habilidad normal no pasa de la mitad del nivel (hacia arriba) ni de 4; la definitiva se abre en 5, 9 y 13.
        public static bool PuedeSubir(UnidadHeroe h, int i)
        {
            if (PuntosLibres(h) <= 0) return false;
            int n = h.NivelDeHeroe;
            int tope = i == 3 ? (n >= 13 ? 3 : n >= 9 ? 2 : n >= 5 ? 1 : 0) : Mathf.Min(4, (n + 1) / 2);
            return h.Rangos[i] < tope;
        }

        public bool SubirRango(UnidadHeroe h, int i)
        {
            if (!PuedeSubir(h, i)) return false;
            h.Rangos[i]++;
            return true;
        }

        // Lo que conviene cuando no elige nadie: la definitiva apenas se puede y, si no, el orden Q, E, W.
        readonly int[] metaDeRangos = new int[3];
        public int RangoSugerido(UnidadHeroe h)
        {
            if (PuedeSubir(h, 3)) return 3;
            var meta = metaDeRangos;   // el primer lugar del orden es la Q con la que ya se empieza
            meta[0] = meta[1] = meta[2] = 0;
            foreach (int i in ordenDeRangos)
                if (++meta[i] > h.Rangos[i] && PuedeSubir(h, i)) return i;
            for (int i = 0; i < 3; i++) if (PuedeSubir(h, i)) return i;
            return -1;
        }

        public void RepartirPuntos(UnidadHeroe h)
        {
            for (int i = RangoSugerido(h); i >= 0 && SubirRango(h, i); i = RangoSugerido(h)) { }
        }

        // ------------------------------------------------------------ vision (la misma niebla vale para la persona y para los bots)
        public static float Vision(Unidad u)
            => u.Tipo == TipoDeUnidad.Heroe ? 18f : u.Tipo == TipoDeUnidad.Nucleo ? 22f : u.Tipo == TipoDeUnidad.Torre ? 16f : 12f;

        public bool Visible(Vector2 p, Bando b)
        {
            foreach (var a in Unidades)
                if (a.Viva && a.Bando == b) { float r = Vision(a); if ((a.Pos - p).sqrMagnitude <= r * r) return true; }
            return false;
        }

        // Las estructuras se conocen siempre; lo demas del otro lado, solo si alguien propio lo tiene cerca.
        public bool Visible(Unidad u, Bando b) => u.Bando == b || u.EsEstructura || (u is UnidadHeroe && Revelado[(int)b] > Tiempo) || Visible(u.Pos, b);

        public void Experiencia(UnidadHeroe h, int xp)
        {
            if (h.NivelDeHeroe >= DatosMoba.NivelMaximo) return;
            h.Experiencia += xp;
            while (h.NivelDeHeroe < DatosMoba.NivelMaximo && h.Experiencia >= h.ParaSubir)
            {
                h.Experiencia -= h.ParaSubir;
                h.NivelDeHeroe++;
                if (!h.ElijeSusRangos || h.Bot.Activo) RepartirPuntos(h);
                Recalcular(h);
                Emitir(TipoDeEvento.SubeNivel, h.Pos, DatosMoba.ColoresDeBando[(int)h.Bando], u: h);
            }
        }

        // ------------------------------------------------------------ IA de no heroes
        void PasoDeTropa(Unidad u, float dt)
        {
            var o = u.Objetivo;
            if (o == null || !o.Viva || !Vulnerable(o) || Distancia(u, o) > 11f) o = null;
            // Se revisa el blanco cada tanto, escalonado.
            if (o == null || (o.EsEstructura && (u.Id + (int)(Tiempo * 4f)) % 3 == 0))
            {
                var n = MasCercano(u.Pos, 9f, u, (s, q, x) => Enemigos(q, x) && x.Tipo != TipoDeUnidad.Monstruo && (x.Tipo == TipoDeUnidad.Tropa || x.Tipo == TipoDeUnidad.Ingenio))
                    ?? MasCercano(u.Pos, 10f, u, (s, q, x) => Enemigos(q, x) && x.EsEstructura && s.Vulnerable(x))
                    ?? MasCercano(u.Pos, 8f, u, (s, q, x) => Enemigos(q, x) && x is UnidadHeroe);
                if (n != null) o = n;
            }
            u.Objetivo = o;
            if (o != null)
            {
                if (Distancia(u, o) <= u.Alcance + u.Radio) Atacar(u, o);
                else Mover(u, o.Pos, dt);
                return;
            }
            if ((u.Ruta[u.Punto] - u.Pos).sqrMagnitude < 25f && u.Punto < u.Ruta.Length - 1) u.Punto++;
            // Vuelve suave al carril antes de seguir.
            Vector2 a = u.Ruta[u.Punto - 1], b = u.Ruta[u.Punto], ab = (b - a).normalized;
            Vector2 enLinea = a + ab * (Vector2.Dot(u.Pos - a, ab) + 4f);
            Mover(u, (enLinea - u.Pos).sqrMagnitude > 1f && Vector2.Distance(u.Pos, b) > 5f ? enLinea : b, dt);
        }

        void PasoDeTorre(Unidad t)
        {
            if (t.ProximoAtaque > 0f) return;
            float r = t.Alcance;
            // Primero quien esta pegando a un heroe propio debajo de la torre.
            var o = MasCercano(t.Pos, r, t, (s, q, x) => x is UnidadHeroe e && e.Bando != q.Bando && s.Tiempo - e.AgredioAHeroe < 1.5f);
            if (o == null && t.Objetivo != null && t.Objetivo.Viva && t.Objetivo.Tipo == TipoDeUnidad.Tropa && Distancia(t, t.Objetivo) <= r) o = t.Objetivo;
            if (o == null) o = MasCercano(t.Pos, r, t, (s, q, x) => Enemigos(q, x) && (x.Tipo == TipoDeUnidad.Tropa || x.Tipo == TipoDeUnidad.Ingenio));
            if (o == null) o = MasCercano(t.Pos, r, t, (s, q, x) => Enemigos(q, x) && x is UnidadHeroe);
            if (o != null) Atacar(t, o);
            else { t.Objetivo = null; t.Rampa = 0f; }
        }

        void PasoDeMonstruo(Unidad m, float dt)
        {
            var o = m.Objetivo;
            if (o != null && (!o.Viva || (o.Pos - m.Guarida).sqrMagnitude > 13f * 13f)) o = m.Objetivo = null;
            if (o == null)
            {
                if ((m.Pos - m.Guarida).sqrMagnitude > 1f) Mover(m, m.Guarida, dt);
                m.Vida = Mathf.Min(m.VidaMax, m.Vida + m.VidaMax * 0.12f * dt);
                return;
            }
            if (Distancia(m, o) <= m.Alcance + m.Radio) Atacar(m, o);
            else Mover(m, o.Pos, dt);
        }

        void PasoDeIngenio(Unidad u)
        {
            if (Tiempo >= u.Vence) { u.Viva = false; Emitir(TipoDeEvento.Muerte, u.Pos, DatosMoba.ColoresDeBando[(int)u.Bando], 0.6f, u: u); return; }
            if (u.ProximoAtaque > 0f) return;
            var o = MasCercano(u.Pos, u.Alcance, u, (s, q, x) => Enemigos(q, x) && !x.EsEstructura && x.Tipo != TipoDeUnidad.Monstruo);
            if (o != null) Atacar(u, o);
        }

        void DesgastarEstructuras(float dt)
        {
            bool alReves = Azar.Next(2) == 0;   // si los dos nucleos caen juntos, decide el sorteo y no el orden
            for (int k = 0; k < Unidades.Count; k++)
            {
                var u = Unidades[alReves ? Unidades.Count - 1 - k : k];
                if (!u.Viva || !u.EsEstructura || !Vulnerable(u) || Ganador.HasValue) continue;
                u.Vida -= u.VidaMax * 0.004f * dt;
                if (u.Vida <= 0f) Matar(u, null);
            }
        }

        // ------------------------------------------------------------ heroes
        void PasoDeHeroe(UnidadHeroe h, float dt)
        {
            for (int i = 0; i < 4; i++) h.Esperas[i] -= dt;
            if (Tiempo > PrimeraOleada) Cobrar(h, 2.4f * dt);
            if (!h.Viva)
            {
                h.Reaparece -= dt;
                h.Bot.Muerto(this);
                if (h.Reaparece <= 0f)
                {
                    h.Viva = true; h.Vida = h.VidaMax; h.Mana = h.ManaMax; h.Pos = Aparicion(h.Bando, h.Bot.Puesto);
                    h.Aturdido = h.Inmovilizado = h.Lento = h.QuemaTiempo = h.Escudo = h.Marcado = 0f; h.Bono.Tiempo = 0f;
                }
                return;
            }
            Estados(h, dt);
            if (!h.Viva) return;
            h.Bono.Tiempo -= dt;
            h.Vida = Mathf.Min(h.VidaMax, h.Vida + (2.5f + h.NivelDeHeroe * 0.4f) * dt);
            h.Mana = Mathf.Min(h.ManaMax, h.Mana + h.RegenMana * dt);
            if (EnLaFuente(h, h.Bando)) { h.Vida = Mathf.Min(h.VidaMax, h.Vida + h.VidaMax * 0.14f * dt); h.Mana = Mathf.Min(h.ManaMax, h.Mana + h.ManaMax * 0.14f * dt); }
            if (EnLaFuente(h, (Bando)(1 - (int)h.Bando))) { h.Vida -= 450f * dt; if (h.Vida <= 0f) { Matar(h, null); return; } }
            h.Bot.Paso(this, dt);
            if (h.Aturdido > 0f) return;
            if (h.Regresando > 0f)
            {
                h.Regresando -= dt;
                if (h.Regresando <= 0f) { Emitir(TipoDeEvento.Salto, h.Pos, h.Datos.Color, b: MapaMoba.Bases[(int)h.Bando]); h.Pos = Aparicion(h.Bando, h.Bot.Puesto); h.Orden = Orden.Nada; }
                return;
            }
            switch (h.Orden)
            {
                case Orden.Mover:
                    if (!Caminar(h, h.Destino, dt)) h.Orden = Orden.Nada;
                    break;
                case Orden.Atacar:
                {
                    var o = h.Objetivo;
                    if (o == null || !o.Viva) { h.Orden = Orden.Nada; h.Objetivo = null; break; }
                    // Se perdio en la niebla: ir adonde se lo vio por ultima vez.
                    if (!Visible(o, h.Bando)) { h.Orden = Orden.Mover; h.Objetivo = null; break; }
                    h.Destino = o.Pos;
                    if (Distancia(h, o) <= AlcanceDe(h) + h.Radio && (h.Alcance > 4f || MapaMoba.LineaLibre(h.Pos, o.Pos))) { if (Vulnerable(o)) Atacar(h, o); }
                    else Caminar(h, o.Pos, dt);
                    break;
                }
                case Orden.Avanzar:
                case Orden.Nada:
                {
                    // Quieto o en marcha de ataque: pega a lo que tenga a tiro.
                    var o = MasCercano(h.Pos, AlcanceDe(h) + (h.Orden == Orden.Avanzar ? 3f : 0.5f), h, (s, q, x) => Enemigos(q, x) && s.Vulnerable(x) && x.Tipo != TipoDeUnidad.Monstruo);
                    if (o != null)
                    {
                        if (Distancia(h, o) <= AlcanceDe(h) + h.Radio) Atacar(h, o);
                        else Caminar(h, o.Pos, dt);
                    }
                    else if (h.Orden == Orden.Avanzar && !Caminar(h, h.Destino, dt)) h.Orden = Orden.Nada;
                    break;
                }
            }
        }

        public bool EnLaFuente(Unidad u, Bando b) => (u.Pos - MapaMoba.Bases[(int)b]).sqrMagnitude < 10f * 10f;

        bool Caminar(UnidadHeroe h, Vector2 destino, float dt)
        {
            if ((destino - h.Pos).sqrMagnitude < 0.3f) return false;
            if (h.Camino == null || h.Camino.Count == 0 || (h.Camino[h.Camino.Count - 1] - destino).sqrMagnitude > 9f && Tiempo - h.CaminoHecho > 0.25f || Tiempo - h.CaminoHecho > 1.5f)
            {
                h.Camino = MapaMoba.Camino(h.Pos, destino, h.Pasos);
                h.CaminoHecho = Tiempo;
            }
            while (h.Camino.Count > 1 && (h.Camino[0] - h.Pos).sqrMagnitude < 1f) h.Camino.RemoveAt(0);
            Mover(h, h.Camino.Count > 1 ? h.Camino[0] : destino == h.Camino[0] || (h.Camino[0] - destino).sqrMagnitude < 9f ? destino : h.Camino[0], dt);
            return true;
        }

        // ------------------------------------------------------------ ordenes (jugador y bots)
        public void OrdenMover(UnidadHeroe h, Vector2 p) { h.Orden = Orden.Mover; h.Destino = p; h.Objetivo = null; h.Regresando = 0f; }
        public void OrdenAvanzar(UnidadHeroe h, Vector2 p) { h.Orden = Orden.Avanzar; h.Destino = p; h.Objetivo = null; h.Regresando = 0f; }
        public void OrdenAtacar(UnidadHeroe h, Unidad o) { h.Orden = Orden.Atacar; h.Objetivo = o; h.Regresando = 0f; }
        public void OrdenRegresar(UnidadHeroe h) { if (h.Viva && h.Regresando <= 0f) { h.Regresando = 5f; h.Orden = Orden.Nada; } }

        public bool PuedeComprar(UnidadHeroe h) => !h.Viva || EnLaFuente(h, h.Bando);

        public bool Comprar(UnidadHeroe h, int objeto)
        {
            var o = DatosMoba.Objetos[objeto];
            if (!PuedeComprar(h) || h.Objetos.Count >= DatosMoba.Casillas || h.Oro < o.Precio) return false;
            h.Oro -= o.Precio;
            h.Objetos.Add(objeto);
            Recalcular(h);
            return true;
        }

    }
}
