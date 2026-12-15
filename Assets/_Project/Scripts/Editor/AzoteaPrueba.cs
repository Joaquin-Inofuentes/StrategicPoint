using System.Collections;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using SP.Actors;
using SP.Operacion;

namespace SP.EditorTools
{
    // D2 (2026-12-15): prueba en Play de que nadie cae al vacio desde la azotea de la mansion.
    // Con el editor en Play (SC_Operacion): AzoteaPrueba.Iniciar(); sondear .Estado hasta "listo"; el informe queda en Temp/azotea_result.txt.
    // Cada caso teletransporta un soldado a 0,8 m del parapeto sobre la azotea y lo empuja hacia afuera con camina / sprint + salto continuo /
    // pasos largos (empujon de explosion); mide la Y minima y cuanto sale de la huella.
    public static class AzoteaPrueba
    {
        public static string Estado { get; private set; } = "";
        public static string Informe { get; private set; } = "";
        public static int Caidas { get; private set; }
        static IEnumerator rutina;

        static string filtro = "";
        public static string Iniciar(string soloLados = "")
        {
            if (!Application.isPlaying) return "ERROR: no esta en Play";
            Estado = "corriendo"; Informe = ""; Caidas = 0; filtro = soloLados ?? "";
            rutina = Correr();
            EditorApplication.update -= Paso; EditorApplication.update += Paso;
            return "iniciado";
        }

        static void Paso()
        {
            if (rutina == null) { EditorApplication.update -= Paso; return; }
            try { if (!rutina.MoveNext()) { rutina = null; EditorApplication.update -= Paso; Estado = "listo"; } }
            catch (System.Exception e) { Informe += "EXCEPCION " + e + "\n"; rutina = null; EditorApplication.update -= Paso; Estado = "listo"; }
        }

        static SoldierMotor Buscar(bool jugador)
        {
            foreach (var s in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude))
            {
                var m = s.GetComponent<SoldierMotor>(); if (m == null || !s.Health.IsAlive) continue;
                bool pos = s.Brain != null && s.Brain.IsPossessedByPlayer;
                if (pos == jugador) return m;
            }
            return null;
        }

        static IEnumerator Correr()
        {
            Application.runInBackground = true;
            SP.Core.ModoDios.Poner(true);   // la caida mataria al soldado: asi se ve el Y minimo sin que desaparezca
            var sb = new StringBuilder();
            sb.AppendLine("| Lado | Modo | Quien | Y inicial | Y minima | Salida maxima de la huella (m) | Resultado |\n|---|---|---|---|---|---|---|");
            float y0 = MansionGeometria.CentroDeLaAzotea.y;
            float cx = (MansionGeometria.X0 + MansionGeometria.X1) * 0.5f, cz = (MansionGeometria.Z0 + MansionGeometria.Z1) * 0.5f;
            const float entra = 1.4f;
            var lados = new (string n, Vector3 p, Vector3 d)[]
            {
                ("Sur",     new Vector3(cx, y0, MansionGeometria.Z0 + entra), new Vector3(0, 0, -1)),
                ("Norte",   new Vector3(cx, y0, MansionGeometria.Z1 - entra), new Vector3(0, 0, 1)),
                ("Oeste",   new Vector3(MansionGeometria.X0 + entra, y0, cz), new Vector3(-1, 0, 0)),
                ("Este",    new Vector3(MansionGeometria.X1 - entra, y0, cz), new Vector3(1, 0, 0)),
                ("Esq. SO", new Vector3(MansionGeometria.X0 + entra, y0, MansionGeometria.Z0 + entra), new Vector3(-1, 0, -1).normalized),
                ("Esq. NE", new Vector3(MansionGeometria.X1 - entra, y0, MansionGeometria.Z1 - entra), new Vector3(1, 0, 1).normalized),
            };
            string[] modos = { "caminar", "sprint+salto", "empujon (pasos largos)" };
            foreach (bool jugador in new[] { true, false })
            {
                var m = Buscar(jugador);
                if (m == null) { sb.AppendLine($"| - | - | {(jugador ? "jugador" : "IA")} | - | - | - | SIN SOLDADO |"); continue; }
                foreach (var lado in lados)
                {
                    if (filtro != "" && !filtro.Contains(lado.n)) continue;
                    foreach (var modo in modos)
                    {
                        if (!jugador && modo != "caminar" && modo != "empujon (pasos largos)") continue;   // la IA no salta por si sola
                        m.ResetMotionState();
                        m.transform.position = lado.p + Vector3.up * 0.8f;
                        m.transform.rotation = Quaternion.LookRotation(lado.d);
                        Physics.SyncTransforms();
                        yield return null;
                        float yIni = m.transform.position.y, yMin = yIni, salida = 0f; string traza = ""; Vector3 previo = m.transform.position;
                        for (int f = 0; f < 150; f++)
                        {
                            m.transform.rotation = Quaternion.LookRotation(lado.d);
                            m.SetRunning(modo == "sprint+salto");
                            if (modo == "sprint+salto" && f % 2 == 0) m.Jump();
                            float dt = modo.StartsWith("empujon") ? 0.25f : Mathf.Max(Time.deltaTime, 0.016f);
                            m.Move(lado.d, dt);
                            var p = m.transform.position;
                            yMin = Mathf.Min(yMin, p.y);
                            float sx = Mathf.Max(MansionGeometria.X0 - p.x, p.x - MansionGeometria.X1, 0f), sz = Mathf.Max(MansionGeometria.Z0 - p.z, p.z - MansionGeometria.Z1, 0f);
                            salida = Mathf.Max(salida, Mathf.Max(sx, sz));
                            if (traza == "" && (p.y < yIni - 1.0f || salida > 0.3f)) traza = $" 1a salida f={f} de {previo.x:F1},{previo.y:F1},{previo.z:F1} a {p.x:F1},{p.y:F1},{p.z:F1} salto={m.IsJumping} trepa={m.Vaulting}";
                            previo = p;
                            yield return null;
                        }
                        bool cae = yMin < yIni - 1.0f || salida > 0.3f;
                        if (cae) Caidas++;
                        sb.AppendLine($"| {lado.n} | {modo} | {(jugador ? "jugador" : "IA")} | {yIni:F2} | {yMin:F2} | {salida:F2} | {(cae ? "CAE" + traza : "contenido")} |");
                    }
                }
            }
            sb.AppendLine($"\nCaidas detectadas: {Caidas}");
            Informe = sb.ToString();
            File.WriteAllText(Path.Combine(Application.dataPath, "..", "Temp", "azotea_result.txt"), Informe);
        }
    }
}
