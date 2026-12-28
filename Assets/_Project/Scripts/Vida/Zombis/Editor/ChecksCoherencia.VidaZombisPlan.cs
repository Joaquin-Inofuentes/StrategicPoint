using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using SP.Vida;
using SP.Vida.Plaga;
using UnityEngine;

namespace SP.EditorTools
{
    // Las pruebas del PLAN_FASE_VIDA §5 que faltaban (A11-15): instancia, reserva, costo y el resultado de la prueba en Play.
    public static partial class ChecksCoherencia
    {
        [Coherencia("VIDA-ZOM-INST crear cada tipo: una capsula, apoyado en su pivote y devolver sin huerfanos")]
        static List<string> VzInstancia()
        {
            var mal = new List<string>();
            var raiz = new GameObject("vz-inst");
            try
            {
                var fabrica = FabricaZombi.Actual;
                foreach (var f in VzFichas)
                {
                    var go = fabrica.Crear(f.Id, Vector3.zero, Quaternion.identity, raiz.transform);
                    if (go == null) { mal.Add(f.Id + ": no se crea"); continue; }
                    var colisiones = go.GetComponentsInChildren<Collider>();
                    if (colisiones.Length < 1 || colisiones.Length > 3) mal.Add($"{f.Id}: {colisiones.Length} colisiones");
                    float abajo = go.GetComponentsInChildren<MeshRenderer>().Min(r => r.bounds.min.y);
                    if (abajo < -0.15f || abajo > 0.15f) mal.Add($"{f.Id}: el pie queda a {abajo:0.00} m del pivote");
                    fabrica.Devolver(go);
                    if (go.activeSelf) mal.Add(f.Id + ": devuelto sigue activo");
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(raiz); }
            return mal;
        }

        [Coherencia("VIDA-ZOM-POOL 200 ciclos crear y devolver sin crecer")]
        static List<string> VzReserva()
        {
            var mal = new List<string>();
            var raiz = new GameObject("vz-pool");
            try
            {
                var fabrica = FabricaZombi.Actual;
                var id = VzFichas[0].Id;
                for (int i = 0; i < 200; i++) fabrica.Devolver(fabrica.Crear(id, Vector3.zero, Quaternion.identity, raiz.transform));
                if (raiz.transform.childCount != 1) mal.Add($"200 ciclos dejaron {raiz.transform.childCount} cuerpos (va 1)");
            }
            finally { UnityEngine.Object.DestroyImmediate(raiz); }
            return mal;
        }

        [Coherencia("VIDA-ZOM-COSTO armar <= 3 ms y posar <= 0,03 ms (mediana)")]
        static List<string> VzCosto()
        {
            var mal = new List<string>();
            var armar = new List<double>(); var posar = new List<double>();
            var reloj = new Stopwatch();
            foreach (var f in VzFichas)
            {
                reloj.Restart();
                var c = VzArmar(f, out var raiz);
                armar.Add(reloj.Elapsed.TotalMilliseconds);
                reloj.Restart();
                for (int i = 0; i < 100; i++) c.Posar(Clips.Caminar, i * 0.033f, i * 0.05f);
                posar.Add(reloj.Elapsed.TotalMilliseconds / 100.0);
                UnityEngine.Object.DestroyImmediate(raiz);
            }
            armar.Sort(); posar.Sort();
            double a = armar[armar.Count / 2], p = posar[posar.Count / 2];
            if (a > 3.0) mal.Add($"armar: mediana {a:0.00} ms");
            if (p > 0.03) mal.Add($"posar: mediana {p:0.000} ms");
            return mal;
        }

        // play.tsv lo escribe GrabadorVidaZombis en Play (VidaZombisPlay.Correr): aca se exige que sea el de las fichas de hoy.
        [Coherencia("VIDA-ZOM-PLAY la prueba en Play cubre los 60 con sus nombres de hoy y pasan")]
        static List<string> VzEnPlay()
        {
            var mal = new List<string>();
            var filas = File.ReadAllLines(VzDocs + "play.tsv").Skip(1).Select(l => l.Split('\t')).ToDictionary(c => c[0]);
            foreach (var f in VzFichas)
            {
                if (!filas.TryGetValue(f.Id, out var c)) { mal.Add(f.Id + ": sin fila"); continue; }
                if (c[2] != f.Nombre) mal.Add($"{f.Id}: la fila es de '{c[2]}', la ficha dice '{f.Nombre}'");
                if (c[4] != "SI") mal.Add($"{f.Id}: {c[c.Length - 1]}");
            }
            return mal;
        }

        // Medicion de lo que el plan pide mas estrecho que VIDA-ZOM-MALLAS: queda escrita en plan_medido.tsv.
        //   -executeMethod SP.EditorTools.ChecksCoherencia.MedirPlanDeZombis
        public static void MedirPlanDeZombis()
        {
            var t = new StringBuilder("id\ttriangulos\tmateriales\n");
            int fueraTris = 0, fueraMats = 0;
            foreach (var f in VzFichas)
            {
                VzArmar(f, out var raiz);
                int tris = VzTriangulos(raiz), mats = raiz.GetComponentsInChildren<MeshRenderer>().Select(r => r.sharedMaterial).Distinct().Count();
                if (tris < 1200 || tris > 3500) fueraTris++;
                if (mats > 3) fueraMats++;
                t.Append($"{f.Id}\t{tris}\t{mats}\n");
                UnityEngine.Object.DestroyImmediate(raiz);
            }
            t.Append($"# fuera de 1200-3500 triangulos: {fueraTris} de {VzFichas.Count}; con mas de 3 materiales: {fueraMats} de {VzFichas.Count}\n");
            File.WriteAllText(VzDocs + "plan_medido.tsv", t.ToString());
            UnityEditor.EditorApplication.Exit(0);
        }
    }
}
