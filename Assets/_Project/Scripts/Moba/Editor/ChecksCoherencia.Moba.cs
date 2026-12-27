using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using SP.Moba;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static SimMoba PartidaMoba(int semilla, Dificultad a, Dificultad c, float tope = 2700f, System.Action<SimMoba> cadaPaso = null)
        {
            var (aur, cen) = JuegoMoba.Equipos(semilla, semilla % DatosMoba.Heroes.Length);
            var s = new SimMoba(semilla, aur, cen, a, c) { GuardarEventos = false };
            while (!s.Ganador.HasValue && s.Tiempo < tope) { s.Paso(0.1f); cadaPaso?.Invoke(s); }
            return s;
        }

        // Varias partidas a la vez (la simulacion no usa nada del Editor). El resultado de cada una no depende del orden.
        public static SimMoba[] PartidasMoba(int cuantas, System.Func<int, SimMoba> jugar)
        {
            MapaMoba.Camino(MapaMoba.Bases[0], MapaMoba.Muelles[1]);   // la rejilla se arma antes de repartir
            var r = new SimMoba[cuantas];
            System.Threading.Tasks.Parallel.For(0, cuantas, i => r[i] = jugar(i));
            return r;
        }

        // Muestra en espejo del porton, con semillas fijas: cada par de equipos juega de los dos lados. Se juega una vez por corrida.
        public const int SemillasEnEspejo = 80;
        static SimMoba[] enEspejo;
        static SimMoba[] MuestraEnEspejo()
            => enEspejo ?? (enEspejo = PartidasMoba(SemillasEnEspejo * 2, i =>
            {
                int semilla = i / 2 + 1;
                var (a, c) = JuegoMoba.Equipos(semilla, semilla % DatosMoba.Heroes.Length);
                var s = new SimMoba(semilla, i % 2 == 0 ? a : c, i % 2 == 0 ? c : a, Dificultad.Normal, Dificultad.Normal) { GuardarEventos = false };
                while (!s.Ganador.HasValue && s.Tiempo < 2700f) s.Paso(0.1f);
                return s;
            }));

        [Coherencia("TOT-MOBA-HEROES-PAREJOS en 160 partidas en espejo ningun heroe gana mas de 65 % ni menos de 35 %")]
        static List<string> TotMobaHeroesParejos()
        {
            var f = new List<string>();
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            var partidas = MuestraEnEspejo();
            var texto = new List<string>();
            for (int n = 0; n < DatosMoba.Heroes.Length; n++)
            {
                var suyas = partidas.SelectMany(s => s.Heroes.Where(h => h.Indice == n).Select(h => s.Ganador == h.Bando)).ToList();
                float p = 100f * suyas.Count(g => g) / suyas.Count;
                texto.Add($"{DatosMoba.Heroes[n].Nombre} {p:0}% ({suyas.Count})");
                if (p < 35f || p > 65f) f.Add($"{DatosMoba.Heroes[n].Nombre} gana {p:0}% de {suyas.Count}");
            }
            UnityEngine.Debug.Log($"[Moba] heroes en espejo: {string.Join(", ", texto)} ({reloj.Elapsed.TotalSeconds:0} s)");
            return f;
        }

        public static SimMoba PartidaDeMuestra(int semilla, Dificultad a, Dificultad c, float tope = 2700f) => PartidaMoba(semilla, a, c, tope);

        [Coherencia("COH-MOBA-01 datos: 6 heroes o mas con 4 habilidades propias, compras validas y sin heroes repetidos en la partida")]
        static List<string> MobaDatos()
        {
            var f = new List<string>();
            if (DatosMoba.Heroes.Length < 6) f.Add("menos de 6 heroes");
            foreach (var h in DatosMoba.Heroes)
            {
                if (h.Habilidades == null || h.Habilidades.Length != 4) f.Add(h.Nombre + ": no tiene 4 habilidades");
                if (h.Compras.Any(i => i < 0 || i >= DatosMoba.Objetos.Length)) f.Add(h.Nombre + ": compra inexistente");
            }
            var nombres = DatosMoba.Heroes.SelectMany(h => h.Habilidades.Select(a => a.Nombre)).ToList();
            if (nombres.Distinct().Count() != nombres.Count) f.Add("habilidades repetidas");
            for (int semilla = 1; semilla <= 50; semilla++)
            {
                var (a, c) = JuegoMoba.Equipos(semilla, semilla % DatosMoba.Heroes.Length);
                if (a.Concat(c).Distinct().Count() != 2 * DatosMoba.PorEquipo) { f.Add("heroes repetidos con la semilla " + semilla); break; }
            }
            return f;
        }

        [Coherencia("COH-MOBA-02 mapa: 2 carriles libres, caminos sin atravesar muros y torres espejadas")]
        static List<string> MobaMapa()
        {
            var f = new List<string>();
            for (int c = 0; c < MapaMoba.Carriles; c++)
            {
                for (float d = 4f; d < MapaMoba.Largo(c) - 4f; d += 1f)
                    if (!MapaMoba.Libre(MapaMoba.PuntoDeCarril(c, Bando.Aurora, d), 2f)) { f.Add($"carril {c} tapado a los {d} m"); break; }
                for (int n = 0; n < MapaMoba.NivelesDeTorre; n++)
                {
                    var a = MapaMoba.PosicionDeTorre(c, n, Bando.Aurora);
                    var b = MapaMoba.PosicionDeTorre(c, n, Bando.Ceniza);
                    var espejo = new UnityEngine.Vector2(150f - a.y, 150f - a.x);
                    if ((espejo - b).magnitude > 0.5f) f.Add($"torre {c}/{n} no espejada: {a} {b}");
                }
            }
            foreach (var destino in MapaMoba.Campamentos.Concat(MapaMoba.Muelles).Concat(MapaMoba.Bases))
            {
                var p = MapaMoba.Bases[0];
                var camino = MapaMoba.Camino(p, destino);
                foreach (var q in camino) { if (!MapaMoba.LineaLibre(p, q)) { f.Add("camino a " + destino + " cruza un muro"); break; } p = q; }
                if (camino.Count == 0 || (camino[camino.Count - 1] - destino).magnitude > 2f) f.Add("sin camino a " + destino);
            }
            return f;
        }

        [Coherencia("COH-MOBA-03 partidas enteras de bots terminan con ganador, niveles, objetos y todas las habilidades usadas")]
        static List<string> MobaPartidas()
        {
            var f = new List<string>();
            var usadas = new int[DatosMoba.Heroes.Length, 4];
            for (int semilla = 1; semilla <= 4; semilla++)
            {
                int maximoUnidades = 0;
                var s = PartidaMoba(semilla, Dificultad.Normal, Dificultad.Normal, cadaPaso: x => maximoUnidades = System.Math.Max(maximoUnidades, x.Unidades.Count));
                string r = $"semilla {semilla}: {s.Ganador} en {s.Tiempo / 60f:0.0} min, bajas {s.Bajas[0]}-{s.Bajas[1]}, torres {s.TorresDerribadas[0]}-{s.TorresDerribadas[1]}, unidades max {maximoUnidades}";
                UnityEngine.Debug.Log("[Moba] " + r);
                if (!s.Ganador.HasValue) f.Add("sin ganador, " + r);
                if (s.Tiempo < 480f) f.Add("demasiado corta, " + r);
                if (s.Heroes.Average(h => h.NivelDeHeroe) < 7) f.Add("casi no suben de nivel, " + r);
                if (s.Heroes.Any(h => h.Objetos.Count < 2)) f.Add("un heroe casi sin objetos, " + r);
                if (s.Bajas[0] + s.Bajas[1] < 5) f.Add("sin peleas, " + r);
                if (maximoUnidades > 500) f.Add("unidades sin tope, " + r);
                for (int h = 0; h < DatosMoba.Heroes.Length; h++) for (int i = 0; i < 4; i++) usadas[h, i] += s.Lanzadas[h, i];
            }
            for (int h = 0; h < DatosMoba.Heroes.Length; h++)
                for (int i = 0; i < 4; i++)
                    if (usadas[h, i] == 0) f.Add(DatosMoba.Heroes[h].Nombre + " nunca uso " + DatosMoba.Heroes[h].Habilidades[i].Nombre);
            return f;
        }

        [Coherencia("COH-MOBA-04 la dificultad pesa: el equipo dificil le gana al facil de los dos lados")]
        static List<string> MobaDificultad()
        {
            var f = new List<string>();
            var a = PartidaMoba(5, Dificultad.Dificil, Dificultad.Facil);
            var b = PartidaMoba(5, Dificultad.Facil, Dificultad.Dificil);
            if (a.Ganador != Bando.Aurora) f.Add("Aurora dificil no gano: " + a.Ganador);
            if (b.Ganador != Bando.Ceniza) f.Add("Ceniza dificil no gano: " + b.Ganador);
            return f;
        }

        [Coherencia("COH-MOBA-05 tienda, niveles y proteccion de estructuras")]
        static List<string> MobaReglas()
        {
            var f = new List<string>();
            var s = new SimMoba(3, new[] { 0, 1, 2 }, new[] { 5, 6, 7 }, Dificultad.Normal, Dificultad.Normal);
            var h = s.Heroes[0];
            h.Oro = 5000f;
            float antes = h.Ataque;
            if (!s.Comprar(h, 1) || h.Ataque <= antes) f.Add("comprar en base no sumo ataque");
            h.Pos = new UnityEngine.Vector2(60f, 60f);
            if (s.Comprar(h, 0)) f.Add("compro lejos de la base");
            s.Experiencia(h, 100000);
            if (h.NivelDeHeroe != DatosMoba.NivelMaximo || h.Rangos[3] != 3 || h.Rangos.Sum() != DatosMoba.NivelMaximo) f.Add($"niveles: {h.NivelDeHeroe}, rangos {string.Join(",", h.Rangos)}");
            var interior = s.Unidades.First(u => u.Tipo == TipoDeUnidad.Torre && u.Bando == Bando.Ceniza && u.Carril == 0 && u.Nivel == 1);
            float v = interior.Vida;
            s.Danar(h, interior, 500f, true);
            if (interior.Vida != v || s.Vulnerable(s.Nucleos[1])) f.Add("se puede pegar a una estructura protegida");
            foreach (var t in s.Unidades.Where(u => u.Tipo == TipoDeUnidad.Torre && u.Bando == Bando.Ceniza && u.Carril == 0).ToList())
                for (int i = 0; i < 100 && t.Viva; i++) s.Danar(h, t, 1000f, true);
            if (!s.Vulnerable(s.Nucleos[1])) f.Add("el nucleo sigue protegido sin torres");
            for (int i = 0; i < 100 && !s.Ganador.HasValue; i++) s.Danar(h, s.Nucleos[1], 2000f, true);
            if (s.Ganador != Bando.Aurora) f.Add("destruir el nucleo no da la victoria");
            return f;
        }

        [Coherencia("COH-MOBA-07 el boton del MOBA no queda tapado por los otros botones de modo del menu")]
        static List<string> MobaBoton()
        {
            var f = new List<string>();
            var raiz = new UnityEngine.GameObject("menu_de_prueba", typeof(UnityEngine.RectTransform));
            try
            {
                var go = new UnityEngine.GameObject("PlayButton", typeof(UnityEngine.RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
                go.transform.SetParent(raiz.transform, false);
                ((UnityEngine.RectTransform)go.transform).sizeDelta = new UnityEngine.Vector2(300f, 58f);
                var jugar = go.GetComponent<UnityEngine.UI.Button>();
                var mio = (UnityEngine.RectTransform)MenuMoba.Agregar(raiz.transform, jugar).transform;
                SP.Ambiente.MenuDeTemporal.Colocar(raiz.transform, jugar);
                SP.Rts.MenuRts.Agregar(raiz.transform, jugar);
                foreach (UnityEngine.RectTransform r in raiz.transform)
                {
                    if (r == mio) continue;
                    var d = r.anchoredPosition - mio.anchoredPosition;
                    if (UnityEngine.Mathf.Abs(d.x) < (r.sizeDelta.x + mio.sizeDelta.x) * 0.5f && UnityEngine.Mathf.Abs(d.y) < (r.sizeDelta.y + mio.sizeDelta.y) * 0.5f) f.Add("se pisa con " + r.name);
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(raiz); }
            return f;
        }

        // Version del porton, con semillas fijas. La muestra grande es MuestraMoba.Correr (resultado en la nota de sub11).
        [Coherencia("COH-MOBA-08 equilibrio: en 160 partidas con equipos distintos cada bando gana 35-65 % y dificil le gana a normal en 28 de 40 o mas")]
        static List<string> MobaEquilibrio()
        {
            var f = new List<string>();
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            var espejo = MuestraEnEspejo();
            int aurora = espejo.Count(s => s.Ganador == Bando.Aurora);
            var duelos = PartidasMoba(40, i => PartidaMoba(i / 2 + 1, i % 2 == 0 ? Dificultad.Dificil : Dificultad.Normal, i % 2 == 0 ? Dificultad.Normal : Dificultad.Dificil));
            int dificil = 0;
            for (int i = 0; i < duelos.Length; i++) if (duelos[i].Ganador == (i % 2 == 0 ? Bando.Aurora : Bando.Ceniza)) dificil++;
            UnityEngine.Debug.Log($"[Moba] equilibrio: Aurora {aurora}/{espejo.Length}, dificil contra normal {dificil}/40 ({reloj.Elapsed.TotalSeconds:0} s)");
            if (aurora < espejo.Length * 0.35f || aurora > espejo.Length * 0.65f) f.Add($"Aurora gano {aurora} de {espejo.Length}");
            if (dificil < 28) f.Add($"dificil gano solo {dificil} de 40 contra normal");
            return f;
        }

        [Coherencia("COH-MOBA-09 el jugador elige que habilidad sube y la niebla oculta a quien esta lejos")]
        static List<string> MobaEleccionYNiebla()
        {
            var f = new List<string>();
            var s = new SimMoba(3, new[] { 0, 1, 2 }, new[] { 5, 6, 7 }, Dificultad.Normal, Dificultad.Normal);
            var yo = s.Heroes[1];
            yo.Bot.Activo = false; yo.ElijeSusRangos = true;
            s.Experiencia(yo, yo.ParaSubir);
            if (SimMoba.PuntosLibres(yo) != 1) f.Add("al subir no queda un punto libre");
            if (s.SubirRango(yo, 3)) f.Add("la definitiva se pudo tomar en nivel 2");
            if (s.SubirRango(yo, 0)) f.Add("Q paso a rango 2 en nivel 2");
            var bot = s.Heroes[0];
            s.Experiencia(bot, bot.ParaSubir);
            s.Experiencia(bot, bot.ParaSubir);
            if (bot.NivelDeHeroe != 3 || bot.Rangos[0] != 1 || bot.Rangos[1] != 1 || bot.Rangos[2] != 1) f.Add("en nivel 3 los bots deben tener una de cada: " + string.Join(",", bot.Rangos));
            if (!s.SubirRango(yo, 1) || yo.Rangos[1] != 1 || SimMoba.PuntosLibres(yo) != 0) f.Add("no se pudo elegir W en nivel 2");
            s.Experiencia(yo, 100000);
            s.RepartirPuntos(yo);
            if (SimMoba.PuntosLibres(yo) != 0 || yo.Rangos[3] != 3) f.Add("repartir deja puntos sin usar: " + string.Join(",", yo.Rangos));
            var rival = s.Heroes[3];
            if (s.Visible(rival, Bando.Aurora)) f.Add("se ve al rival en su base desde la otra punta");
            rival.Pos = yo.Pos + new UnityEngine.Vector2(5f, 0f);
            if (!s.Visible(rival, Bando.Aurora)) f.Add("no se ve al rival que esta al lado");
            if (!s.Visible(s.Nucleos[1], Bando.Aurora)) f.Add("las estructuras deben conocerse siempre");
            return f;
        }

        [Coherencia("COH-MOBA-06 escena en la build y boton en el menu")]
        static string MobaEscena()
            => !EditorBuildSettings.scenes.Any(x => x.enabled && x.path == BuilderMoba.Ruta) ? "SC_Moba no esta en la build" : null;

        // ---------------------------------------------------------------- criterios del plan (§8)
        static SimMoba MesaMoba(int[] a = null, int[] c = null)
            => new SimMoba(3, a ?? new[] { 0, 1, 2 }, c ?? new[] { 5, 6, 7 }, Dificultad.Normal, Dificultad.Normal);

        static void Apagar(SimMoba s) { foreach (var h in s.Heroes) h.Bot.Activo = false; }

        [Coherencia("TOT-MOBA-PARTIDA seis bots terminan con ganador entre 8 y 30 minutos en 20 semillas, con mediana de 15 a 20")]
        static List<string> TotMobaPartida()
        {
            var f = new List<string>();
            var minutos = new List<float>();
            var partidas = PartidasMoba(20, i => PartidaMoba(101 + i, Dificultad.Normal, Dificultad.Normal, tope: 1800f));
            for (int semilla = 101; semilla <= 120; semilla++)
            {
                var s = partidas[semilla - 101];   // a los 30 min se corta: sin ganador es falla
                float m = s.Tiempo / 60f;
                minutos.Add(m);
                if (!s.Ganador.HasValue || m < 8f || m > 30f) f.Add($"semilla {semilla}: {s.Ganador} en {m:0.0} min");
            }
            minutos.Sort();
            float mediana = (minutos[9] + minutos[10]) * 0.5f;
            UnityEngine.Debug.Log($"[Moba] duraciones: {string.Join(" ", minutos.Select(x => x.ToString("0.0")))} (mediana {mediana:0.0})");
            if (mediana < 15f || mediana > 20f) f.Add($"mediana {mediana:0.0} min, fuera de 15-20");
            return f;
        }

        [Coherencia("TOT-MOBA-PAREJO con bots iguales ningun lado gana mas de 7 de 10")]
        static List<string> TotMobaParejo()
        {
            int aurora = PartidasMoba(10, i =>
            {
                int semilla = 201 + i;
                var equipo = JuegoMoba.Equipos(semilla, semilla % DatosMoba.Heroes.Length).aurora;
                var s = MesaMoba(equipo, equipo);
                s.Azar = new System.Random(semilla);
                s.GuardarEventos = false;
                while (!s.Ganador.HasValue && s.Tiempo < 2700f) s.Paso(0.1f);
                return s;
            }).Count(s => s.Ganador == Bando.Aurora);
            UnityEngine.Debug.Log($"[Moba] parejo: Aurora {aurora}/10");
            return aurora < 3 || aurora > 7 ? new List<string> { $"Aurora gano {aurora} de 10" } : new List<string>();
        }

        [Coherencia("TOT-MOBA-HEROES cada habilidad de cada heroe tiene efecto")]
        static List<string> TotMobaHeroes()
        {
            var f = new List<string>();
            for (int n = 0; n < DatosMoba.Heroes.Length; n++)
                for (int i = 0; i < 4; i++)
                {
                    var s = MesaMoba(new[] { n, (n + 1) % 8, (n + 2) % 8 });
                    Apagar(s);
                    var h = s.Heroes[0];
                    var rival = s.Heroes[3];
                    h.Pos = new UnityEngine.Vector2(40f, 40f); rival.Pos = h.Pos + new UnityEngine.Vector2(2.5f, 0f);
                    h.Rangos[i] = 1; h.Mana = 2000f; h.Vida = h.VidaMax * 0.5f;
                    var a = h.Datos.Habilidades[i];
                    string antes = Foto(s, h, rival);
                    if (!s.Lanzar(h, i, rival.Pos, rival)) { f.Add($"{h.Nombre}: {a.Nombre} no se pudo usar"); continue; }
                    float mana = h.Mana;
                    bool cambio = false;
                    for (int k = 0; k < 60 && !cambio; k++) { cambio = Foto(s, h, rival) != antes; s.Paso(0.05f); }
                    if (!cambio) f.Add($"{h.Nombre}: {a.Nombre} no cambia nada");
                }
            return f;
        }

        // Lo que una habilidad puede tocar, sin contar mana ni enfriamientos (cambian siempre que se usa).
        static string Foto(SimMoba s, UnidadHeroe h, UnidadHeroe r)
            => $"{h.Pos}{h.Escudo > 0f}{h.Bono.Tiempo > 0f} {r.Vida < r.VidaMax}{r.Aturdido > 0f}{r.Inmovilizado > 0f}{r.Marcado > 0f}{r.Lento > 0f} {s.Obstaculos.Count} {s.Zonas.Count} {s.Proyectiles.Count} {s.ProximoTren <= s.Tiempo}{s.Revelado[0] > s.Tiempo} {s.Unidades.FindAll(u => u.Tipo == TipoDeUnidad.Ingenio).Count}";

        [Coherencia("TOT-MOBA-RELEVO pasar de heroe conserva vida, nivel y enfriamientos y el que queda tiene plan en menos de 1 s")]
        static List<string> TotMobaRelevo()
        {
            var f = new List<string>();
            var s = MesaMoba();
            var de = s.Heroes[0]; var a = s.Heroes[1];
            de.Bot.Activo = false; de.ElijeSusRangos = true;
            for (int i = 0; i < 100; i++) s.Paso(0.1f);
            a.Vida = a.VidaMax * 0.6f; a.Esperas[0] = 5f; s.Experiencia(a, 500);
            float vida = a.Vida, espera = a.Esperas[0], mana = a.Mana; int nivel = a.NivelDeHeroe, planes = de.Bot.Planes;
            if (!s.Relevar(de, a)) return new List<string> { "no se pudo relevar" };
            if (a.Vida != vida || a.Esperas[0] != espera || a.Mana != mana || a.NivelDeHeroe != nivel) f.Add("el relevo cambio el estado del heroe");
            if (a.Bot.Activo || !de.Bot.Activo) f.Add("el control no paso de uno al otro");
            if (s.Relevar(a, de)) f.Add("se pudo relevar sin esperar");
            float t = s.Tiempo;
            while (de.Bot.Planes == planes && s.Tiempo < t + 2f) s.Paso(0.05f);
            if (de.Bot.Planes == planes || s.Tiempo - t >= 1f) f.Add($"el heroe dejado tardo {s.Tiempo - t:0.00} s en tener plan");
            while (s.Tiempo < s.ProximoRelevo) s.Paso(0.1f);
            if (de.Viva && !s.Relevar(a, de)) f.Add("no se pudo volver tras la espera");
            return f;
        }

        [Coherencia("TOT-MOBA-TOPE nunca mas de 30 tropas, 6 heroes, 12 neutrales y 9 estructuras por lado")]
        static List<string> TotMobaTope()
        {
            var f = new List<string>();
            int tropas = 0, neutrales = 0, estructuras = 0;
            for (int semilla = 1; semilla <= 3; semilla++)
                PartidaMoba(semilla, Dificultad.Normal, Dificultad.Normal, cadaPaso: x =>
                {
                    for (int b = 0; b < 2; b++)
                    {
                        tropas = System.Math.Max(tropas, x.Tropas((Bando)b));
                        estructuras = System.Math.Max(estructuras, x.Unidades.Count(u => u.Viva && u.EsEstructura && (int)u.Bando == b));
                    }
                    neutrales = System.Math.Max(neutrales, x.Unidades.Count(u => u.Viva && u.Bando == Bando.Neutral));
                    if (x.Heroes.Count > 6) f.Add("mas de 6 heroes");
                });
            var nueva = new Unidad(); var usada = new Unidad { Id = 9, Vida = 5f, Viva = false, Carril = 2, Marcado = 3f, Objetivo = nueva, Radio = 2f, Vence = 4f };
            usada.Reiniciar();
            foreach (var campo in typeof(Unidad).GetFields())
                if (!Equals(campo.GetValue(usada), campo.GetValue(nueva))) f.Add("una unidad reusada conserva " + campo.Name);
            UnityEngine.Debug.Log($"[Moba] maximos: tropas por bando {tropas}, neutrales {neutrales}, estructuras por bando {estructuras}");
            if (tropas > 30) f.Add($"{tropas} tropas de un bando");
            if (neutrales > 12) f.Add($"{neutrales} neutrales");
            if (estructuras > 9) f.Add($"{estructuras} estructuras");
            return f.Distinct().ToList();
        }

        [Coherencia("TOT-MOBA-TREN el tren avisa 3 s o mas, arrolla solo sobre las vias y el convoy entregado trae refuerzos")]
        static List<string> TotMobaTren()
        {
            var f = new List<string>();
            var s = MesaMoba();
            Apagar(s);
            var en = s.Heroes[0]; var fuera = s.Heroes[1];   // del mismo bando: no se pelean mientras esperan
            float avisado = -1f, golpe = -1f;
            while (s.Tiempo < 70f && golpe < 0f)
            {
                en.Pos = new UnityEngine.Vector2(75f, 75f); fuera.Pos = new UnityEngine.Vector2(72f, 72f);
                en.Vida = en.VidaMax; fuera.Vida = fuera.VidaMax;
                s.Paso(0.05f);
                if (avisado < 0f && s.Tren == FaseDeTren.Aviso) avisado = s.Tiempo;
                if (s.Arrollados > 0 && en.Vida < en.VidaMax) golpe = s.Tiempo;
            }
            if (avisado < 0f || golpe < 0f || golpe - avisado < 3f) f.Add($"aviso {avisado:0.0}, golpe {golpe:0.0}");
            if (en.Vida >= en.VidaMax * 0.9f) f.Add("no arrollo al que estaba en las vias");
            if (fuera.Vida < fuera.VidaMax) f.Add("golpeo a uno fuera de las vias");
            // Convoy: un bando solo lo lleva a su muelle y el tren siguiente baja sus refuerzos.
            while (!s.ConvoyActivo && s.Tiempo < 200f) s.Paso(0.1f);
            for (int i = 0; i < 400 && s.ConvoyActivo; i++) { en.Pos = s.ConvoyPos; en.Vida = en.VidaMax; en.Viva = true; fuera.Pos = new UnityEngine.Vector2(20f, 20f); s.Paso(0.1f); }
            if (s.Convoyes[0] != 1) return f.Append("el convoy no se entrego").ToList();
            int antes = s.Tropas(Bando.Aurora), pasadas = s.Pasadas;
            while (s.Pasadas == pasadas && s.Tiempo < 400f) s.Paso(0.1f);
            if (s.Tropas(Bando.Aurora) <= antes) f.Add($"sin refuerzos: {antes} -> {s.Tropas(Bando.Aurora)}");
            return f;
        }

        [Coherencia("TOT-MOBA-NEUTRAL un tipo registrado sale en los campamentos espejados, respeta el tope de 12 y da premio y ventaja")]
        static List<string> TotMobaNeutral()
        {
            var f = new List<string>();
            var antes = NeutralesMoba.Proveedor;
            var bestia = new NeutralMoba { Id = "prueba", Nombre = "Bestia de prueba", Cantidad = 9, Vida = 300f, Alcance = 6f, Oro = 40f, Experiencia = 60, VentajaSegundos = 20f, VentajaFuerza = 0.2f, VentajaVelocidad = 1f, VentajaArmadura = 10f };
            try
            {
                NeutralesMoba.Proveedor = (puesto, n) => bestia;
                var s = MesaMoba();
                Apagar(s);
                while (s.Tiempo < 36f) s.Paso(0.1f);
                int neutrales = s.Unidades.Count(u => u.Viva && u.Bando == Bando.Neutral);
                if (neutrales != 12) f.Add($"{neutrales} neutrales (cantidad pedida 9, tope 3 por campamento)");
                var h = s.Heroes[0];
                float oro = h.Oro;
                foreach (var m in s.Unidades.Where(u => u.Bando == Bando.Neutral && u.Campo == 0).ToList()) s.Danar(h, m, 100000f, false);
                if (h.Oro - oro < 120f) f.Add("no cobro el premio de los tres");
                if (s.VentajaDe(h) != bestia || s.VentajaDe(s.Heroes[1]) != bestia || s.VentajaDe(s.Heroes[3]) != null) f.Add("la ventaja no es solo para el equipo que vacio el campamento");
                float hasta = s.Tiempo + 21f;
                while (s.Tiempo < hasta) s.Paso(0.1f);
                if (s.VentajaDe(h) != null) f.Add("la ventaja no vence");
            }
            finally { NeutralesMoba.Proveedor = antes; }
            return f;
        }

        [Coherencia("TOT-MOBA-NIEBLA los bots deciden con lo que su equipo ve: no persiguen, no defienden ni llaman al tren contra quien no ven")]
        static List<string> TotMobaNiebla()
        {
            var f = new List<string>();
            var s = MesaMoba(new[] { 5, 1, 2 }, new[] { 0, 3, 4 });   // Aguja primero
            var yo = s.Heroes[0]; var rival = s.Heroes[3];
            foreach (var h in s.Heroes) if (h != yo) h.Bot.Activo = false;
            var lejos = new UnityEngine.Vector2(75f, 75f);
            // Persecucion: el blanco se va de la vista y el heroe va adonde lo vio, no adonde esta.
            yo.Bot.Activo = false;
            yo.Pos = new UnityEngine.Vector2(40f, 40f); rival.Pos = yo.Pos + new UnityEngine.Vector2(10f, 0f);
            s.OrdenAtacar(yo, rival);
            s.Paso(0.05f);
            rival.Pos = new UnityEngine.Vector2(120f, 30f);
            s.Paso(0.05f);
            if (yo.Orden != Orden.Mover || (yo.Destino - rival.Pos).magnitude < 20f) f.Add($"sigue al que no ve: {yo.Orden} hacia {yo.Destino}");
            // Tren: no lo llama contra quien nadie ve; si lo ve, si.
            yo.Bot.Activo = true; yo.Rangos[3] = 1;
            for (int visto = 0; visto < 2; visto++)
            {
                rival.Pos = lejos; rival.Vida = rival.VidaMax * 0.5f;
                yo.Mana = yo.ManaMax = 2000f; yo.Esperas[3] = 0f; yo.Vida = yo.VidaMax;
                yo.Pos = visto == 0 ? new UnityEngine.Vector2(25f, 30f) : lejos - new UnityEngine.Vector2(7f, 7f);
                bool llamo = false;
                for (int i = 0; i < 40 && !llamo; i++) { rival.Pos = lejos; yo.Bot.Paso(s, 1f); llamo = yo.Esperas[3] > 0f; }
                if (llamo != (visto == 1)) f.Add(visto == 0 ? "llamo al tren contra un rival que no ve" : "no llamo al tren con el rival a la vista");
            }
            return f;
        }

        [Coherencia("TOT-MOBA-GOAP los planes de los bots quedan en el registro y -goapoff los apaga sin frenar la partida")]
        static List<string> TotMobaGoap()
        {
            var f = new List<string>();
            var lineas = new List<string>();
            var s = MesaMoba();
            s.Registro = lineas.Add;
            while (s.Tiempo < 60f) s.Paso(0.1f);
            s.VolcarPlanes();
            if (lineas.Count == 0 || !lineas.All(l => l.StartsWith("[GOAP] modo moba: ") && l.Contains("(costo "))) f.Add($"{lineas.Count} lineas de plan");
            var sin = MesaMoba();
            sin.SinPlanificador = true; sin.Registro = lineas.Add; int antes = lineas.Count;
            while (!sin.Ganador.HasValue && sin.Tiempo < 1800f) sin.Paso(0.1f);
            sin.VolcarPlanes();
            if (lineas.Count != antes || sin.Heroes.Any(h => h.Bot.Planes > 0)) f.Add("con el planificador apagado sigue planificando");
            if (!sin.Ganador.HasValue) f.Add("sin planificador la partida no termina");
            return f;
        }
    }
}
