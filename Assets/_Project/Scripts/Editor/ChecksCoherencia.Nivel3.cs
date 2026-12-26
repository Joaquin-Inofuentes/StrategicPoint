using System.Collections.Generic;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Niveles;
using SP.Presentation;

namespace SP.EditorTools
{
    // COH-NIV-G de N3 PUENTE CORTADO (P4.10). Abren SC_Nivel3 (generarla antes con J2) y no la guardan.
    public static partial class ChecksCoherencia
    {
        static Nivel3_PuenteCortado AbrirN3(List<string> f)
        {
            string ruta = KitDePlano.Dir + Plano_Nivel3.Escena + ".unity";
            if (!File.Exists(ruta)) { f.Add("SC_Nivel3 no esta generada"); return null; }
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            foreach (var go in escena.GetRootGameObjects())
            {
                var d = go.GetComponentInChildren<Nivel3_PuenteCortado>(true);
                if (d != null) { Physics.SyncTransforms(); return d; }
            }
            f.Add("SC_Nivel3 sin Nivel3_PuenteCortado (es el plano provisorio?)");
            return null;
        }

        // (1) Camino de NavMesh del inicio a cada objetivo, con la barricada todavia en pie (paso lateral).
        [Coherencia("COH-NIV-N3-01")]
        public static List<string> Camino_N3()
        {
            var f = new List<string>();
            var d = AbrirN3(f);
            if (d == null) return f;
            var inicio = d.Marcador("M_Inicio");
            foreach (var n in new[] { "M_Obj_1", "M_Obj_2", "M_Obj_3", "M_Obj_4", "M_Carga_1", "M_Carga_2", "M_Carga_3", "M_Extraccion" })
            {
                var m = d.Marcador(n);
                if (inicio == null || m == null) { f.Add("falta M_Inicio o " + n); continue; }
                var camino = new NavMeshPath();
                if (!NavMesh.SamplePosition(m.position, out var fin, 2.5f, NavMesh.AllAreas)
                    || !NavMesh.CalculatePath(inicio.position, fin.position, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete)
                    f.Add("sin camino a " + n);
            }
            return f;
        }

        // (2) Ningun puesto de aparicion a menos de 25 m y a la vista del jugador en el momento en que se usa.
        [Coherencia("COH-NIV-N3-02")]
        public static List<string> Apariciones_N3()
        {
            var f = new List<string>();
            var d = AbrirN3(f);
            if (d == null) return f;
            var casos = new[] {
                ("M_Inicio", "camino"), ("M_Inicio", "dron"), ("M_Obj_1", "barricada"), ("M_Obj_2", "rio"), ("M_Carga_3", "norte"), ("M_Obj_4", "norte") };
            foreach (var (desde, zona) in casos)
            {
                var j = d.Marcador(desde);
                var puestos = d.Serie("M_Aparicion_" + zona + "_");
                if (j == null || puestos.Count == 0) { f.Add($"faltan marcadores de {zona}"); continue; }
                foreach (var p in puestos)
                    if (Nivel3_PuenteCortado.Expuesto(p.position, j.position)) f.Add($"{p.name} expuesto desde {desde}");
            }
            return f;
        }

        // (3) Sin caras solapadas entre piezas del nivel ni colliders solidos sin dibujo.
        [Coherencia("COH-NIV-N3-03")]
        public static List<string> Solapes_N3()
        {
            var f = new List<string>();
            var d = AbrirN3(f);
            if (d == null) return f;
            const string raiz = "Nivel_Nivel3";
            foreach (var s in DetectorDeSolapes.Escanear(new Bounds(Vector3.zero, new Vector3(100f, 20f, 230f)), 400))
                if (s.a.StartsWith(raiz + "/") && s.b.StartsWith(raiz + "/")) f.Add("solape " + s);
            foreach (var c in d.transform.root.GetComponentsInChildren<Collider>(false))
            {
                if (c.isTrigger || c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                var r = c.GetComponentInChildren<MeshRenderer>();
                if (r == null || !r.enabled) f.Add("collider sin dibujo: " + c.name);
            }
            return f;
        }

        // (4) En el corredor de avance siempre hay cobertura a 12 m o menos.
        [Coherencia("COH-NIV-N3-04")]
        public static List<string> Cobertura_N3()
        {
            var f = new List<string>();
            var d = AbrirN3(f);
            if (d == null) return f;
            var coberturas = new List<Bounds>();
            foreach (var c in d.transform.root.GetComponentsInChildren<Collider>(false))
            {
                string n = c.name;
                if (n.StartsWith("Cobertura") || n.StartsWith("Camion_") || n.StartsWith("Puente_Pilar") || n.StartsWith("Puente_Parapeto") || n.StartsWith("Barricada") || n.StartsWith("Muro_Barricada"))
                    coberturas.Add(c.bounds);
            }
            for (float z = -90f; z <= 60f; z += 3f)
            {
                var p = new Vector3(0f, 0.5f, z);
                float mejor = float.MaxValue;
                foreach (var b in coberturas) mejor = Mathf.Min(mejor, Vector3.Distance(p, b.ClosestPoint(p)));
                if (mejor > 12f) f.Add($"sin cobertura a 12 m en z={z:0}");
            }
            return f;
        }

        // (5) Victoria recorriendo las 4 fases y derrota por el reloj de las cargas.
        [Coherencia("COH-NIV-N3-05")]
        public static List<string> Fases_N3()
        {
            var f = new List<string>();
            var d = AbrirN3(f);
            if (d == null) return f;
            d.Jugador = () => null;
            d.Usando = () => false;
            d.Iniciar();
            var claves = new List<string> { d.Clave };
            while (!d.Terminado && claves.Count <= 8) { d.ForzarSiguiente(); claves.Add(d.Clave); }
            string esperado = "N3/avanzar,N3/barricada,N3/cargas,N3/asegurar,N3/victoria";
            if (string.Join(",", claves) != esperado) f.Add("recorrido " + string.Join(",", claves));
            if (!d.Victoria) f.Add("ForzarSiguiente no llego a la victoria");
            if (d.CargasDesactivadas != Nivel3_PuenteCortado.Cargas) f.Add($"cargas desactivadas {d.CargasDesactivadas}");
            if (d.barricada == null || !d.barricada.IsCollapsed) f.Add("la barricada no cayo");

            d = AbrirN3(f);
            d.Jugador = () => null;
            d.Usando = () => false;
            d.Iniciar();
            d.ForzarSiguiente(); d.ForzarSiguiente();
            for (float t = 0f; t <= Nivel3_PuenteCortado.SegundosParaDesactivar + 1f && !d.Terminado; t += 0.5f) d.Tick(0.5f);
            if (!d.Terminado || d.Victoria || !d.PuenteVolado) f.Add($"sin derrota por las cargas (terminado={d.Terminado}, motivo={d.MotivoDeDerrota})");
            SP.Mision.EstadoDePartida.Reiniciar();
            GuiaDeNivel.Reiniciar();
            return f;
        }
    }
}
