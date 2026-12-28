using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SP.Core;
using SP.Mil.Fx.Controlador;
using SP.Mil.Fx.Modelo;
using SP.Mil.Juego;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // TOT-MILJ: los catalogos Mil dentro del juego (-coh TOT-MILJ).
    public static partial class ChecksCoherencia
    {
        const string EscenasMil = "Assets/_Project/Scenes/";
        const int MinimoDeVestido = 25;

        static string RutaDeEscena(string nombre) =>
            EscenasMil + (nombre.StartsWith("SC_Bandera") ? "Estandarte/" : nombre.StartsWith("SC_Zombi") ? "Zombis/" : "") + nombre + ".unity";

        // Las pruebas no tocan las preferencias de quien las corre.
        static T ConPreferenciasMil<T>(Func<T> prueba)
        {
            var claves = new[] { ContenidoMil.ClaveEfectos, ContenidoMil.ClaveDecorado };
            var previas = claves.ToDictionary(c => c, c => PlayerPrefs.HasKey(c) ? PlayerPrefs.GetInt(c) : (int?)null);
            bool enganchado = EnganchesMil.Activo;
            try
            {
                foreach (var c in claves) PlayerPrefs.DeleteKey(c);
                return prueba();
            }
            finally
            {
                foreach (var p in previas) if (p.Value.HasValue) PlayerPrefs.SetInt(p.Key, p.Value.Value); else PlayerPrefs.DeleteKey(p.Key);
                PlayerPrefs.Save();
                EnganchesMil.Activar(enganchado);
            }
        }

        [Coherencia("TOT-MILJ-OPCION")]
        public static List<string> TotMilj_Opcion() => ConPreferenciasMil(() =>
        {
            var f = new List<string>();
            if (!ContenidoMil.Efectos || !ContenidoMil.Decorado) f.Add("no vienen encendidos de fabrica");
            if (ContenidoMil.DeArgumento(new[] { "-vfxmil" }, "-vfxmil") != true || ContenidoMil.DeArgumento(new[] { "-vfxmil", "no" }, "-vfxmil") != false
                || ContenidoMil.DeArgumento(new[] { "-nographics" }, "-vfxmil") != null) f.Add("los argumentos se leen mal");
            var panel = new GameObject("Ajustes", typeof(RectTransform));
            try
            {
                SP.UI.PanelAjustesExtra.Preparar(panel);
                foreach (var (nombre, leer) in new (string, Func<bool>)[] { (SP.UI.PanelAjustesExtra.BotonEfectosMil, () => ContenidoMil.Efectos), (SP.UI.PanelAjustesExtra.BotonDecoradoMil, () => ContenidoMil.Decorado) })
                {
                    var b = BuscarHijo.Ruta(panel.transform, nombre)?.GetComponent<Button>();
                    if (b == null) { f.Add("falta el boton " + nombre); continue; }
                    b.onClick.Invoke();
                    if (leer()) f.Add(nombre + " no apaga");
                    if (nombre == SP.UI.PanelAjustesExtra.BotonEfectosMil && (EnganchesMil.Activo || SP.Vfx.Vfx.Sustituto != null)) f.Add("apagado y el enganche sigue puesto");
                    b.onClick.Invoke();
                    if (!leer()) f.Add(nombre + " no vuelve a encender");
                    if (nombre == SP.UI.PanelAjustesExtra.BotonEfectosMil && (!EnganchesMil.Activo || SP.Vfx.Vfx.Sustituto == null)) f.Add("encendido y sin enganche");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(panel); }
            return f;
        });

        [Coherencia("TOT-MILJ-POLIGONO")]
        public static List<string> TotMilj_Poligono()
        {
            var f = new List<string>();
            var escena = EditorSceneManager.OpenScene(EscenasMil + PoligonoDePiezas.Escena + ".unity", OpenSceneMode.Single);
            var raiz = PoligonoDePiezas.Armar(escena, Vector3.zero);
            int pedidas = PoligonoDePiezas.Estaciones.Sum(e => e.cuantas);
            if (raiz.transform.childCount != pedidas) f.Add($"hay {raiz.transform.childCount} piezas de {pedidas}");
            foreach (Transform t in raiz.transform)
                if (t.GetComponent<SP.Interaction.IInteractable>() == null && t.GetComponent<SP.Mil.Piezas.Controlador.VehiculoMil>() == null) f.Add(t.name + " no tiene comportamiento");
            foreach (var v in raiz.GetComponentsInChildren<SP.Mil.Piezas.Controlador.VehiculoMil>()) SP.Vehicles.Vehicle.Todos.Remove(v.Vehiculo);
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return f;
        }

        [Coherencia("TOT-MILJ-VARIANTE")]
        public static List<string> TotMilj_Variante()
        {
            var f = new List<string>();
            var catalogo = CatalogoMil();
            var usadas = new HashSet<string>();
            foreach (var receta in VestidoDeNivel.Recetas)
                foreach (var par in EnganchesMil.Tabla)
                {
                    var id = VarianteDeEfecto.Elegir(receta.Escena, par.Key, par.Value);
                    if (id == null) continue;   // fuera a proposito: queda la receta del juego
                    if (catalogo.Buscar(id) == null) f.Add(par.Key + ": no existe " + id);
                    else if (catalogo.Buscar(id).Familia != catalogo.Buscar(par.Value).Familia) f.Add(par.Key + ": " + id + " es de otra familia");
                    usadas.Add(id);
                }
            if (usadas.Count < EnganchesMil.Tabla.Count * 3) f.Add($"solo se usan {usadas.Count} efectos distintos en {VestidoDeNivel.Recetas.Length} niveles");
            if (VarianteDeEfecto.Huella("SC_Nivel3|impacto:Metal") != VarianteDeEfecto.Huella("SC_Nivel3|impacto:Metal")) f.Add("la huella no es estable");
            Debug.Log($"[Coherencia] TOT-MILJ-VARIANTE {usadas.Count} efectos del catalogo en juego entre los {VestidoDeNivel.Recetas.Length} niveles");
            return f.Take(20).ToList();
        }

        static string FotoDeMalla()
        {
            var m = NavMesh.CalculateTriangulation();
            var suma = Vector3.zero;
            foreach (var v in m.vertices) suma += v;
            return m.vertices.Length + "/" + m.indices.Length + "/" + suma.ToString("F2");
        }

        static string FotoDeVestido(GameObject raiz) => string.Join(";", raiz.GetComponentsInChildren<Transform>(true)
            .Where(t => t.parent == raiz.transform || (t.parent != null && t.parent.name == VestidoDeNivel.RaizDeMecanismos)).Select(t => t.name + "@" + t.position.ToString("F2")));

        // Las arenas de olas se arman y hornean al empezar: se miran armadas, como en juego.
        public static void EnNivelArmado(string nombre, Action<UnityEngine.SceneManagement.Scene> usar)
        {
            if (!nombre.StartsWith("SC_ZombiOlas_")) { usar(EditorSceneManager.OpenScene(RutaDeEscena(nombre), OpenSceneMode.Single)); return; }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);   // sin la malla del nivel anterior
            ConArena(nombre.Substring("SC_ZombiOlas_".Length), a => { usar(UnityEngine.SceneManagement.SceneManager.GetActiveScene()); return null; });
        }

        static void RevisarVestido(VestidoDeNivel.Receta receta, UnityEngine.SceneManagement.Scene escena, List<string> f, StringBuilder resumen)
        {
                string malla = FotoDeMalla();
            int colisionadores = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length;
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            VestidoDeNivel.Espia = 0;
            var raiz = VestidoDeNivel.Vestir(escena, receta);
            long ms = reloj.ElapsedMilliseconds;
            if (raiz == null) { f.Add(receta.Escena + ": no se vistio"); return; }
            int puestos = VestidoDeNivel.Puestos, mallas = raiz.GetComponentsInChildren<Renderer>().Length;
            long triangulos = raiz.GetComponentsInChildren<MeshFilter>().Where(m => m.sharedMesh != null && (m.name == "LOD0" || !m.name.StartsWith("LOD")))
                .Sum(m => (long)m.sharedMesh.triangles.Length / 3);
            resumen.Append($" {receta.Escena}: {puestos} objetos, {triangulos} triangulos, {ms} ms, descartes sin piso {VestidoDeNivel.Descartes[0]} / caminable {VestidoDeNivel.Descartes[1]} / no entra {VestidoDeNivel.Descartes[2]}, zona {VestidoDeNivel.ZonaCaminable.size.ToString("F0")};\n");
            if (puestos < MinimoDeVestido) f.Add($"{receta.Escena}: solo {puestos} objetos (minimo {MinimoDeVestido})");
            if (FotoDeMalla() != malla) f.Add(receta.Escena + ": cambia el NavMesh");
            if (raiz.GetComponentsInChildren<Collider>(true).Length > 0 || UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length != colisionadores)
                f.Add(receta.Escena + ": el decorado deja colisionadores");
            foreach (var t in VestidoDeNivel.Objetos(raiz))
            {
                if (!VestidoDeNivel.Caja(t.gameObject, out var b) || b.size.y <= VestidoDeNivel.AltoDeDetalle) continue;
                float margen = VestidoDeNivel.Margen(b.size.y), y = t.position.y;
                foreach (var p in new[] { b.center, b.min, b.max, new Vector3(b.min.x, 0f, b.max.z), new Vector3(b.max.x, 0f, b.min.z) })
                    if (VestidoDeNivel.CercaDelNavMesh(new Vector3(p.x, y, p.z), margen * 0.9f)) { f.Add($"{receta.Escena}: {t.name} pisa el margen de lo caminable"); break; }
            }
            // Los mecanismos se mueven sin ganar colisionadores.
            foreach (var m in raiz.GetComponentsInChildren<MecanismoDeVista>())
            {
                for (int i = 0; i < 40; i++) m.Paso(0.1f);
                if (m.GetComponentsInChildren<Collider>().Length > 0) f.Add(receta.Escena + ": " + m.name + " gana un colisionador al moverse");
            }
            string antes = FotoDeVestido(raiz);
            UnityEngine.Object.DestroyImmediate(raiz);
            var otra = VestidoDeNivel.Vestir(escena, receta);
            if (FotoDeVestido(otra) != antes) f.Add(receta.Escena + ": dos vestidos distintos del mismo nivel");
            UnityEngine.Object.DestroyImmediate(otra);
        }

        [Coherencia("TOT-MILJ-VESTIDO")]
        public static List<string> TotMilj_Vestido()
        {
            var f = new List<string>();
            var resumen = new StringBuilder();
            foreach (var receta in VestidoDeNivel.Recetas)
            {
                // Las arenas de olas se arman y hornean al empezar: se prueban armadas, como en juego.
                EnNivelArmado(receta.Escena, escena => RevisarVestido(receta, escena, f, resumen));
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Debug.Log("[Coherencia] TOT-MILJ-VESTIDO" + resumen);
            return f.Take(30).ToList();
        }

        // Partida automatica de campaña (como TOT-VFX-APAGADO) con o sin el vestido puesto antes de jugar.
        static string CampanaMil(string nombre, bool vestir, Action<float> efectos, out int puestos)
        {
            var escena = EditorSceneManager.OpenScene(RutaDeEscena(nombre), OpenSceneMode.Single);
            SP.Red.Sesion.Reiniciar(); ActorRegistry.Clear();
            var lista = new List<SP.Actors.Soldier>();
            foreach (var raiz in escena.GetRootGameObjects()) lista.AddRange(raiz.GetComponentsInChildren<SP.Actors.Soldier>(true));
            foreach (var s in lista) ActorRegistry.Register(s);
            puestos = 0;
            try
            {
                if (vestir) { VestidoDeNivel.Vestir(escena); puestos = VestidoDeNivel.Puestos; }
                var enemigo = lista.Find(s => s.Team == SP.Combat.TeamId.Enemy);
                int k = 0;
                foreach (var s in lista)
                    if (s.Team == SP.Combat.TeamId.Player && enemigo != null) s.transform.position = enemigo.transform.position + new Vector3(-3f + 2f * k++, 0f, -12f);
                for (int i = 0; i < 400; i++) { PasoDeSoldados(0.1f); FxMil.Tick(0.1f); efectos(0.1f); }
                return FotoDeSoldados(lista);
            }
            finally
            {
                FxMil.QuitarTodos();
                foreach (var p in SP.Combat.Projectile.ActiveInstances.ToArray()) UnityEngine.Object.DestroyImmediate(p.gameObject);
                ActorRegistry.Clear(); SP.Red.Sesion.Reiniciar();
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Coherencia("TOT-MILJ-PARTIDAS")]
        public static List<string> TotMilj_Partidas() => ConPreferenciasMil(() =>
        {
            var f = new List<string>();
            var resumen = new StringBuilder();
            var modos = new List<(string, Func<bool, Action<float>, string>)>();
            foreach (var n in new[] { "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5" })
                modos.Add((n, (con, fx) => CampanaMil(n, con, fx, out _)));
            modos.Add(("MOBA", (con, fx) => ModoMoba(fx)));
            modos.Add(("RTS", (con, fx) => ModoRts(fx)));
            modos.Add(("olas", (con, fx) => ModoOlas(fx)));
            foreach (var (nombre, modo) in modos)
            {
                EnganchesMil.Activar(false);
                string sin = CorrerModo(fx => modo(false, fx), false, out _);
                EnganchesMil.Activar(true);
                int lanzados = 0;
                string con = CorrerModo(fx => modo(true, dt => { fx(dt); FxMil.Tick(dt); lanzados = Mathf.Max(lanzados, FxMil.Activos); }), false, out int pedidos);
                EnganchesMil.Activar(false);
                resumen.Append($" {nombre}: {pedidos} pedidos, hasta {lanzados} efectos del catalogo a la vez;");
                if (con != sin)
                {
                    bool repite = CorrerModo(fx => modo(false, fx), false, out _) == sin;
                    f.Add(repite ? nombre + ": el resultado cambia con los catalogos encendidos" : nombre + ": la partida no se repite ni con los catalogos apagados (no se puede comparar)");
                }
            }
            Debug.Log("[Coherencia] TOT-MILJ-PARTIDAS" + resumen);
            return f;
        });
    }
}
