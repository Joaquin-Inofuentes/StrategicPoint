using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using SP.Actors;
using SP.Combat;
using SP.Niveles;

namespace SP.EditorTools
{
    // Genera las escenas de los niveles nuevos (idempotente). CLI:
    //   -batchmode -quit -executeMethod SP.EditorTools.NivelesNuevosBuilder.GenerarDesdeCli [-nivel 3|4|5|dominio]
    // Sin -nivel genera las cuatro. La base es SC_Gameplay (se abre y se guarda con otro nombre; no se modifica).
    public static class NivelesNuevosBuilder
    {
        public static readonly string[] Escenas = { "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio" };

        [MenuItem("Strategic Point/Nivel/Generar niveles nuevos (3, 4, 5 y Dominio)")]
        public static void GenerarTodos() { foreach (var e in Escenas) Debug.Log(Generar(e)); }

        // Las escenas entran al build recien cuando existen (una ruta sin archivo romperia el build y el verificador).
        static void RegistrarEnBuild(string escena)
        {
            string ruta = KitDePlano.Dir + escena + ".unity";
            if (!System.IO.File.Exists(ruta)) return;
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (lista.Exists(x => x.path == ruta)) return;
            lista.Add(new EditorBuildSettingsScene(ruta, true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        public static string Generar(string escena)
        {
            var resumen = Armar(escena);                       // plano: geometria, unidades, NavMesh y guardado
            SuavizadoDeNivel.Curvar(escena);                    // muros en arco, coberturas giradas, borde de roca, rio
            resumen += " " + VestidorDeNivel.Vestir(escena);   // P4.7: arte y luz, sin colliders (el NavMesh no cambia)
            resumen += " " + SuavizadoDeNivel.Modelar(escena);  // Unity Terrain, bordes naturales y NavMesh final
            RegistrarEnBuild(escena);
            return resumen;
        }

        static string Armar(string escena)
        {
            switch (escena)
            {
                case "SC_Nivel3": return Plano_Nivel3.Generar();
                case "SC_Nivel4": return Plano_Nivel4.Generar();
                case "SC_Nivel5": return Plano_Nivel5.Generar();
                case "SC_Dominio": return Plano_Dominio.Generar();
                default: throw new System.ArgumentException("Nivel desconocido: " + escena);
            }
        }

        public static void GenerarDesdeCli()
        {
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-nivel");
            string pedido = i >= 0 && i + 1 < args.Length ? args[i + 1].ToLowerInvariant() : null;
            int codigo = 0;
            try
            {
                var lista = pedido == null ? Escenas : new[] { pedido == "dominio" ? "SC_Dominio" : "SC_Nivel" + pedido };
                foreach (var e in lista)
                {
                    Debug.Log("[NivelesNuevos] " + Generar(e));
                    var fallas = Comprobar(e);
                    fallas.AddRange(VestidorDeNivel.Comprobar(e));
                    foreach (var f in fallas) Debug.LogError($"[NivelesNuevos] {e}: {f}");
                    if (fallas.Count > 0) codigo = 1;
                }
            }
            catch (System.Exception ex) { Debug.LogException(ex); codigo = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(codigo);
        }

        // Toda losa de rampa tiene que poder caminarse: marcada (la altura la pone RampaCaminable) y sin frenar el cuerpo.
        public static void ComprobarRampas(UnityEngine.SceneManagement.Scene escena, List<string> fallas)
        {
            foreach (var go in escena.GetRootGameObjects())
                foreach (var c in go.GetComponentsInChildren<BoxCollider>(true))
                    if (c.name.EndsWith("_Losa") && (c.GetComponent<SP.Operacion.RampaCaminable>() == null || SP.Core.NavService.BlocksMovement(c)))
                        fallas.Add(c.name + " no se puede caminar (es una pared para el motor)");
        }

        // COH-NIV-00: la escena guardada carga con escuadra, camara, NavMesh, director y camino del inicio a la extraccion.
        public static List<string> Comprobar(string escena)
        {
            var fallas = new List<string>();
            var s = EditorSceneManager.OpenScene(KitDePlano.Dir + escena + ".unity", OpenSceneMode.Single);
            ComprobarRampas(s, fallas);
            int escuadra = 0; bool camara = false, navmesh = false; DirectorDeNivelBase director = null;
            foreach (var go in s.GetRootGameObjects())
            {
                foreach (var x in go.GetComponentsInChildren<Soldier>(true)) if (x.Team == TeamId.Player) escuadra++;
                camara |= go.GetComponentInChildren<Camera>(true) != null;
                foreach (var n in go.GetComponentsInChildren<NavMeshSurface>(true)) navmesh |= n.navMeshData != null;
                if (director == null) director = go.GetComponentInChildren<DirectorDeNivelBase>(true);
            }
            if (escuadra < 3) fallas.Add($"escuadra incompleta ({escuadra})");
            if (!camara) fallas.Add("sin camara");
            if (!navmesh) fallas.Add("sin NavMesh horneado");
            if (director == null) { fallas.Add("sin director (GuiaDeNivel)"); return fallas; }
            if (director.prefabEnemigo == null) fallas.Add("director sin prefab de enemigo");
            if (director.zonaFinal == null) fallas.Add("director sin zona final");
            Transform inicio = director.Marcador("M_Inicio"), fin = director.Marcador("M_Extraccion");
            if (inicio == null || fin == null) { fallas.Add("faltan M_Inicio o M_Extraccion"); return fallas; }
            var camino = new NavMeshPath();
            if (!NavMesh.CalculatePath(inicio.position, fin.position, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete)
                fallas.Add("sin camino de NavMesh entre M_Inicio y M_Extraccion");
            return fallas;
        }
    }
}
