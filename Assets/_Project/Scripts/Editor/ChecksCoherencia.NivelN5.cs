using System.Collections.Generic;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Niveles;

namespace SP.EditorTools
{
    // COH-NIV-G de N5 LA ANTENA. Las de escena necesitan SC_Nivel5 generada (NivelesNuevosBuilder -nivel 5).
    public static partial class ChecksCoherencia
    {
        const string EscenaN5 = "SC_Nivel5";

        [Coherencia("COH-NIV-G-N5-REGLAS")]
        public static List<string> Niv5_Reglas()
        {
            var f = new List<string>();
            if (Nivel5_LaAntena.Avance(2f, true, false) != 2f) f.Add("la transmision no avanza a ritmo completo");
            if (Nivel5_LaAntena.Avance(2f, true, true) != 1f) f.Add("el oficial no la frena a la mitad");
            if (Nivel5_LaAntena.Avance(2f, false, false) != 0f) f.Add("avanza con la cima vacia");
            if (Nivel5_LaAntena.Ocupacion(19f, 1f, true, false) < Nivel5_LaAntena.SegundosParaPerderLaCima) f.Add("20 s de cima ocupada no pierden");
            if (Nivel5_LaAntena.Ocupacion(19f, 1f, true, true) != 0f) f.Add("un aliado en la cima no corta la cuenta");
            if (Nivel5_LaAntena.Ocupacion(19f, 1f, false, false) != 0f) f.Add("sin enemigos la cuenta sigue");
            return f;
        }

        static DirectorDeNivelBase AbrirN5(List<string> f)
        {
            if (!File.Exists(KitDePlano.Dir + EscenaN5 + ".unity")) { f.Add(EscenaN5 + " no esta generada"); return null; }
            var escena = EditorSceneManager.OpenScene(KitDePlano.Dir + EscenaN5 + ".unity", OpenSceneMode.Single);
            NavService.Invalidate(); ActorRegistry.Invalidate();
            foreach (var go in escena.GetRootGameObjects())
            {
                var d = go.GetComponentInChildren<DirectorDeNivelBase>(true);
                if (d != null) return d;
            }
            f.Add("sin director");
            return null;
        }

        [Coherencia("COH-NIV-G-N5-MAPA")]
        public static List<string> Niv5_Mapa()
        {
            var f = new List<string>();
            var d = AbrirN5(f);
            if (d == null) return f;
            var inicio = d.Marcador("M_Inicio");
            if (inicio == null) { f.Add("falta M_Inicio"); return f; }
            var camino = new NavMeshPath();
            var puntos = new List<string> { "M_Obj_1", "M_Mortero_1", "M_Mortero_2", "M_Antena", "M_Nido_1", "M_Nido_2" };
            foreach (var zona in new[] { "norte", "este", "oeste", "cima", "dron" })
                for (int i = 1; i <= 3; i++) puntos.Add("M_Aparicion_" + zona + "_" + i);
            puntos.Add("M_Aparicion_oficial_1");
            foreach (var nombre in puntos)
            {
                var m = d.Marcador(nombre);
                if (m == null) { f.Add("falta " + nombre); continue; }
                if (!NavMesh.SamplePosition(m.position, out var hit, 1.5f, NavMesh.AllAreas)) { f.Add(nombre + " fuera del NavMesh"); continue; }
                if (!NavMesh.CalculatePath(inicio.position, hit.position, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete)
                    f.Add("sin camino a " + nombre);
            }

            // Las rampas se suben caminando y el interior de las terrazas y los nidos no tiene NavMesh.
            NivelesNuevosBuilder.ComprobarRampas(EditorSceneManager.GetActiveScene(), f);
            foreach (var dentro in new[] { new Vector3(0f, 0f, 40f), new Vector3(0f, 3f, 40f), new Vector3(0f, 6f, 40f), new Vector3(-20f, 0f, -38f), new Vector3(20f, 0f, -18f) })
                if (NavMesh.SamplePosition(dentro, out _, 0.5f, NavMesh.AllAreas)) f.Add($"NavMesh dentro de un bloque macizo en {dentro}");

            // Cobertura cada 12 m o menos en el corredor de avance (hasta la antena).
            var coberturas = new List<Vector3>();
            foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                    if (t.name == "Cobertura" || t.name == "Erizo") coberturas.Add(t.position);
            var paradas = new[] { inicio.position, d.Marcador("M_Obj_1") != null ? d.Marcador("M_Obj_1").position : inicio.position, d.Marcador("M_Antena") != null ? d.Marcador("M_Antena").position : inicio.position };
            for (int t = 0; t + 1 < paradas.Length; t++)
            {
                if (!NavMesh.CalculatePath(paradas[t], paradas[t + 1], NavMesh.AllAreas, camino)) continue;
                var c = camino.corners;
                for (int i = 0; i + 1 < c.Length; i++)
                    for (float s = 0f; s < Vector3.Distance(c[i], c[i + 1]); s += 3f)
                    {
                        var p = Vector3.MoveTowards(c[i], c[i + 1], s);
                        float cerca = float.MaxValue;
                        foreach (var k in coberturas) cerca = Mathf.Min(cerca, new Vector2(k.x - p.x, k.z - p.z).magnitude);
                        if (cerca > 12f) f.Add($"sin cobertura a 12 m en {p}");
                        if (f.Count > 8) return f;
                    }
            }
            return f;
        }

        [Coherencia("COH-NIV-G-N5-FASES")]
        public static List<string> Niv5_Fases()
        {
            var f = new List<string>();
            var d = AbrirN5(f);
            if (d == null) return f;
            d.Iniciar();
            if (d.CantidadDeFases != 5) f.Add($"{d.CantidadDeFases} fases");
            var claves = new HashSet<string>();
            var inicio = d.Marcador("M_Inicio");
            foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var s in go.GetComponentsInChildren<Soldier>(true))
                    if (s.Team == TeamId.Enemy && inicio != null && Vector3.Distance(s.transform.position, inicio.position) < Nivel5_LaAntena.DistanciaDeAparicion)
                        f.Add(s.name + " aparece a menos de 25 m del inicio");
            for (int i = 0; i < 8 && !d.Terminado; i++)
            {
                claves.Add(d.Clave);
                d.ForzarSiguiente();
            }
            if (!d.Terminado || !d.Victoria) f.Add("ForzarSiguiente no llega a la victoria");
            if (claves.Count != 5) f.Add($"recorridas {claves.Count} fases de 5");

            var otra = AbrirN5(f);
            if (otra == null) return f;
            otra.Iniciar();
            otra.Perder("PRUEBA");
            if (!otra.Terminado || otra.Victoria) f.Add("la derrota no es alcanzable");
            return f;
        }
    }
}
