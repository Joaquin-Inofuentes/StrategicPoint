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

        [Coherencia("COH-MOBA-01 datos: 6 heroes o mas con 4 habilidades propias y compras validas")]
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
            return f;
        }

        [Coherencia("COH-MOBA-02 mapa: 3 carriles libres, caminos sin atravesar muros y torres espejadas")]
        static List<string> MobaMapa()
        {
            var f = new List<string>();
            for (int c = 0; c < 3; c++)
            {
                for (float d = 4f; d < MapaMoba.Largo(c) - 4f; d += 1f)
                    if (!MapaMoba.Libre(MapaMoba.PuntoDeCarril(c, Bando.Aurora, d), 2f)) { f.Add($"carril {c} tapado a los {d} m"); break; }
                for (int n = 0; n < 3; n++)
                {
                    var a = MapaMoba.PosicionDeTorre(c, n, Bando.Aurora);
                    var b = MapaMoba.PosicionDeTorre(c, n, Bando.Ceniza);
                    var espejo = new UnityEngine.Vector2(150f - a.y, 150f - a.x);
                    if ((espejo - b).magnitude > 0.5f) f.Add($"torre {c}/{n} no espejada: {a} {b}");
                }
            }
            foreach (var destino in MapaMoba.Campamentos.Concat(MapaMoba.Colosos).Concat(MapaMoba.Bases))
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
            var s = new SimMoba(3, new[] { 0, 1, 2, 3, 4 }, new[] { 5, 6, 7, 0, 1 }, Dificultad.Normal, Dificultad.Normal);
            var h = s.Heroes[0];
            h.Oro = 5000f;
            float antes = h.Ataque;
            if (!s.Comprar(h, 1) || h.Ataque <= antes) f.Add("comprar en base no sumo ataque");
            h.Pos = new UnityEngine.Vector2(75f, 75f);
            if (s.Comprar(h, 0)) f.Add("compro lejos de la base");
            s.Experiencia(h, 100000);
            if (h.NivelDeHeroe != DatosMoba.NivelMaximo || h.Rangos[3] != 3 || h.Rangos.Sum() != DatosMoba.NivelMaximo) f.Add($"niveles: {h.NivelDeHeroe}, rangos {string.Join(",", h.Rangos)}");
            var interior = s.Unidades.First(u => u.Tipo == TipoDeUnidad.Torre && u.Bando == Bando.Ceniza && u.Carril == 1 && u.Nivel == 1);
            float v = interior.Vida;
            s.Danar(h, interior, 500f, true);
            if (interior.Vida != v || s.Vulnerable(s.Nucleos[1])) f.Add("se puede pegar a una estructura protegida");
            foreach (var t in s.Unidades.Where(u => u.Tipo == TipoDeUnidad.Torre && u.Bando == Bando.Ceniza && u.Carril == 1).ToList())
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

        [Coherencia("COH-MOBA-08 equilibrio: en 30 partidas con equipos distintos cada bando gana 35-65 % y dificil le gana a normal en 14 de 20 o mas")]
        static List<string> MobaEquilibrio()
        {
            var f = new List<string>();
            int aurora = 0;
            for (int semilla = 1; semilla <= 30; semilla++) if (PartidaMoba(semilla, Dificultad.Normal, Dificultad.Normal).Ganador == Bando.Aurora) aurora++;
            int dificil = 0;
            for (int semilla = 1; semilla <= 10; semilla++)
            {
                if (PartidaMoba(semilla, Dificultad.Dificil, Dificultad.Normal).Ganador == Bando.Aurora) dificil++;
                if (PartidaMoba(semilla, Dificultad.Normal, Dificultad.Dificil).Ganador == Bando.Ceniza) dificil++;
            }
            UnityEngine.Debug.Log($"[Moba] equilibrio: Aurora {aurora}/30, dificil contra normal {dificil}/20");
            if (aurora < 11 || aurora > 19) f.Add($"Aurora gano {aurora} de 30");
            if (dificil < 14) f.Add($"dificil gano solo {dificil} de 20 contra normal");
            return f;
        }

        [Coherencia("COH-MOBA-09 el jugador elige que habilidad sube y la niebla oculta a quien esta lejos")]
        static List<string> MobaEleccionYNiebla()
        {
            var f = new List<string>();
            var s = new SimMoba(3, new[] { 0, 1, 2, 3, 4 }, new[] { 5, 6, 7, 0, 1 }, Dificultad.Normal, Dificultad.Normal);
            var yo = s.Heroes[1];
            yo.Bot.Activo = false; yo.ElijeSusRangos = true;
            s.Experiencia(yo, yo.ParaSubir);
            if (SimMoba.PuntosLibres(yo) != 1) f.Add("al subir no queda un punto libre");
            if (s.SubirRango(yo, 3)) f.Add("la definitiva se pudo tomar en nivel 2");
            if (s.SubirRango(yo, 0)) f.Add("Q paso a rango 2 en nivel 2");
            if (!s.SubirRango(yo, 1) || yo.Rangos[1] != 1 || SimMoba.PuntosLibres(yo) != 0) f.Add("no se pudo elegir W en nivel 2");
            s.Experiencia(yo, 100000);
            s.RepartirPuntos(yo);
            if (SimMoba.PuntosLibres(yo) != 0 || yo.Rangos[3] != 3) f.Add("repartir deja puntos sin usar: " + string.Join(",", yo.Rangos));
            var rival = s.Heroes[5];
            if (s.Visible(rival, Bando.Aurora)) f.Add("se ve al rival en su base desde la otra punta");
            rival.Pos = yo.Pos + new UnityEngine.Vector2(5f, 0f);
            if (!s.Visible(rival, Bando.Aurora)) f.Add("no se ve al rival que esta al lado");
            if (!s.Visible(s.Nucleos[1], Bando.Aurora)) f.Add("las estructuras deben conocerse siempre");
            return f;
        }

        [Coherencia("COH-MOBA-06 escena en la build y boton en el menu")]
        static string MobaEscena()
            => !EditorBuildSettings.scenes.Any(x => x.enabled && x.path == BuilderMoba.Ruta) ? "SC_Moba no esta en la build" : null;
    }
}
