using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Bestiario;

namespace SP.EditorTools
{
    // JUEZ INDEPENDIENTE del conteo del bestiario (A13-01, sub26). Quien ajusta fichas o mecanicas NO mira esta arena.
    // El criterio, el combate, el bot y los umbrales son los de ChecksCoherencia.BestiarioTotal: aca solo cambia la arena
    // (sorteada una vez: distancias, lado, semilla, columna y barricada) y queda fijada en un commit anterior a medir.
    // Su medicion (juez.txt, 110 de 112) queda como referencia: el conteo oficial y TOT-BES-JUEZ salen del segundo juez (BestiarioJuez2.cs).
    //   -executeMethod SP.EditorTools.ChecksCoherencia.MedirJuez -medido <commit> -fijado <commit> -salida juez.txt
    public static partial class ChecksCoherencia
    {
        static readonly Juego Juez = new Juego { Distancias = new[] { 6.5f, 8.5f, 17.5f }, Lado = -1f, Semilla = 5613, Pilar = new Vector2(2.5f, 2.5f), Barrera = new Vector2(-0.5f, 7f) };

        const string CarpetaDelJuez = "Docs/FASE_TOTAL/sub/sub26_datos/";

        static string ArenaDelJuez() => string.Format(CultureInfo.InvariantCulture, "dist={0} lado={1} semilla={2} pilar={3}/{4} barrera={5}/{6}",
            string.Join("/", Juez.Distancias.Select(d => d.ToString(CultureInfo.InvariantCulture))), Juez.Lado, Juez.Semilla, Juez.Pilar.x, Juez.Pilar.y, Juez.Barrera.x, Juez.Barrera.y);

        public static void MedirJuez()
        {
            var args = Environment.GetCommandLineArgs();
            string Arg(string n) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            string medido = Arg("-medido"), fijado = Arg("-fijado"), salida = Arg("-salida");
            int codigo = 1;
            try
            {
                if (medido == null || fijado == null || salida == null) throw new ArgumentException("faltan -medido, -fijado o -salida");
                if (File.Exists(CarpetaDelJuez + salida)) throw new InvalidOperationException("ya hay una medicion en " + salida + ": se mide una sola vez");
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GuardaDeEstado.Antes();
                var texto = ContarComoJuez(medido, fijado);
                var estado = GuardaDeEstado.Despues(out var restos);
                if (estado != null || restos.Length > 0) Debug.Log($"[Juez] estado: {estado} {restos}");
                Directory.CreateDirectory(CarpetaDelJuez);
                File.WriteAllText(CarpetaDelJuez + salida, texto);
                Debug.Log("[Juez] medicion\n" + texto);
                codigo = 0;
            }
            catch (Exception e) { Debug.LogException(e); }
            if (Application.isBatchMode) EditorApplication.Exit(codigo);
        }

        // Mismas cuatro pruebas que Medicion(), con D2 y D3 en la arena del juez.
        static string ContarComoJuez(string medido, string fijado)
        {
            var t = CatalogoDeEnemigos.Todos;
            var siluetas = SiluetasEnMascara.Todas();
            var voces = new HashSet<string>();
            var cuerpo = new StringBuilder();
            var fallan = new int[4];
            int distintos = 0, directos = t.Count(f => f.FuegoDirecto);
            var responde = t.Select(f => Responder(f, Juez)).ToArray();
            foreach (var f in t)
            {
                var casi = t.FirstOrDefault(o => o != f && Difieren(o, f) < 2);
                var igual = t.FirstOrDefault(o => o != f && SiluetasEnMascara.SeConfunden(siluetas[f.Indice], siluetas[o.Indice]));
                bool voz = voces.Add(f.Silueta + " " + Voces.Altura(f));
                var m = new[]
                {
                    casi != null ? "casi igual a " + casi.Id : null,
                    RasgoEn(f, Juez),
                    f.FuegoDirecto ? null : SinRespuesta(responde[f.Indice]),
                    igual != null ? "se confunde con " + igual.Id : !voz || t.Count(o => o.Nombre == f.Nombre) > 1 ? "nombre o voz repetidos" : null
                };
                var motivos = new List<string>();
                for (int c = 0; c < 4; c++) if (m[c] != null) { motivos.Add($"D{c + 1} {m[c]}"); fallan[c]++; }
                if (motivos.Count == 0) distintos++;
                else cuerpo.Append("variante ").Append(f.Id).Append(": ").Append(string.Join("; ", motivos)).Append('\n');
            }
            return "# Lo escribe MedirJuez (sub26). No editar a mano.\n" + $"medido={medido}\nfijado={fijado}\narena={ArenaDelJuez()}\n"
                + $"distintos={distintos}\ntotal={t.Count}\nfuego_directo={directos}\n# fallan D1={fallan[0]} D2={fallan[1]} D3={fallan[2]} D4={fallan[3]}\n" + cuerpo;
        }
    }
}
