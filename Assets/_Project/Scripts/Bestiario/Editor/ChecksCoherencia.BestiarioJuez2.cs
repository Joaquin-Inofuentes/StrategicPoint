using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Bestiario;

namespace SP.EditorTools
{
    // SEGUNDO JUEZ del conteo del bestiario (sub28, A14-01). Se mide UNA vez con el catalogo ya congelado: no decide el conteo oficial
    // ni toca conteo.txt. Criterios D1-D4, bot, combate y umbrales: los de ChecksCoherencia.BestiarioTotal; aca solo cambia la arena.
    // Arena sorteada de forma reproducible (random.Random de Python con el commit medido como semilla; distancias sin las 18 de las
    // arenas fijas anteriores): el procedimiento esta en Docs/FASE_TOTAL/sub/sub28.md.
    //   -executeMethod SP.EditorTools.ChecksCoherencia.MedirSegundoJuez -medido <commit> -fijado <commit>
    //   -executeMethod SP.EditorTools.ChecksCoherencia.HumoSegundoJuez -tipos a,b,c   (usa la arena de SELECCION: no mira la del juez)
    public static partial class ChecksCoherencia
    {
        static readonly Juego Juez2 = new Juego { Distancias = new[] { 7f, 13f, 16.5f }, Lado = -1f, Semilla = 4918, Pilar = new Vector2(2.5f, 5f), Barrera = new Vector2(-1f, 7.5f) };

        const string SalidaDelJuez2 = "Docs/FASE_TOTAL/sub/sub28_datos/juez2.txt";

        public static void HumoSegundoJuez()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-tipos");
            var ids = i >= 0 && i + 1 < args.Length ? args[i + 1].Split(',') : new string[0];
            CorrerJuez2(() =>
            {
                if (ids.Length < 1 || ids.Length > 4) throw new ArgumentException("-tipos: de 1 a 4 fichas");
                Debug.Log("[Juez2] humo\n" + ContarComoSegundoJuez(Seleccion, ids.Select(id => CatalogoDeEnemigos.Por(id) ?? throw new ArgumentException(id)).ToList()));
            });
        }

        public static void MedirSegundoJuez()
        {
            var args = Environment.GetCommandLineArgs();
            string Arg(string n) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            string medido = Arg("-medido"), fijado = Arg("-fijado");
            CorrerJuez2(() =>
            {
                if (medido == null || fijado == null) throw new ArgumentException("faltan -medido o -fijado");
                if (File.Exists(SalidaDelJuez2)) throw new InvalidOperationException("ya hay una medicion en " + SalidaDelJuez2 + ": se mide una sola vez");
                foreach (var j in Robustos().Append(Validacion).Append(Juez))
                    if (j.Distancias.SequenceEqual(Juez2.Distancias)) throw new InvalidOperationException("la arena repite las distancias de una ya usada");
                string huella = HuellaDelCatalogo();
                var texto = ContarComoSegundoJuez(Juez2, CatalogoDeEnemigos.Todos);
                if (huella != HuellaDelCatalogo()) throw new InvalidOperationException("el catalogo cambio durante la medicion");
                var a = Juez2;
                string arena = string.Format(CultureInfo.InvariantCulture, "dist={0} lado={1} semilla={2} pilar={3}/{4} barrera={5}/{6}",
                    string.Join("/", a.Distancias.Select(d => d.ToString(CultureInfo.InvariantCulture))), a.Lado, a.Semilla, a.Pilar.x, a.Pilar.y, a.Barrera.x, a.Barrera.y);
                Directory.CreateDirectory(Path.GetDirectoryName(SalidaDelJuez2));
                File.WriteAllText(SalidaDelJuez2, "# Lo escribe MedirSegundoJuez (sub28). No editar a mano.\n"
                    + $"medido={medido}\nfijado={fijado}\narena={arena}\ncatalogo_sha256={huella}\n" + texto);
                Debug.Log("[Juez2] medicion\n" + texto);
            });
        }

        static string HuellaDelCatalogo()
        {
            using (var h = SHA256.Create())
                return BitConverter.ToString(h.ComputeHash(File.ReadAllBytes("Assets/_Project/Resources/Bestiario/enemigos.txt"))).Replace("-", "").ToLowerInvariant();
        }

        static void CorrerJuez2(Action que)
        {
            int codigo = 1;
            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                GuardaDeEstado.Antes();
                que();
                var estado = GuardaDeEstado.Despues(out var restos);
                if (estado != null || restos.Length > 0) Debug.Log($"[Juez2] estado: {estado} {restos}");
                codigo = 0;
            }
            catch (Exception e) { Debug.LogException(e); }
            if (Application.isBatchMode) EditorApplication.Exit(codigo);
        }

        // Las mismas cuatro pruebas que Medicion(), con D2 y D3 en la arena pedida. D1 y D4 se comparan contra el catalogo entero.
        static string ContarComoSegundoJuez(Juego arena, IReadOnlyList<FichaDeEnemigo> medidos)
        {
            var t = CatalogoDeEnemigos.Todos;
            var siluetas = SiluetasEnMascara.Todas();
            var voces = new HashSet<string>();
            var vozPropia = t.Select(f => voces.Add(f.Silueta + " " + Voces.Altura(f))).ToArray();
            var cuerpo = new StringBuilder();
            var fallan = new int[4];
            int distintos = 0;
            var responde = medidos.Select(f => Responder(f, arena)).ToArray();
            for (int k = 0; k < medidos.Count; k++)
            {
                var f = medidos[k];
                var casi = t.FirstOrDefault(o => o != f && Difieren(o, f) < 2);
                var igual = t.FirstOrDefault(o => o != f && SiluetasEnMascara.SeConfunden(siluetas[f.Indice], siluetas[o.Indice]));
                var m = new[]
                {
                    casi != null ? "casi igual a " + casi.Id : null,
                    RasgoEn(f, arena),
                    f.FuegoDirecto ? null : SinRespuesta(responde[k]),
                    igual != null ? "se confunde con " + igual.Id : !vozPropia[f.Indice] || t.Count(o => o.Nombre == f.Nombre) > 1 ? "nombre o voz repetidos" : null
                };
                var motivos = new List<string>();
                for (int c = 0; c < 4; c++) if (m[c] != null) { motivos.Add($"D{c + 1} {m[c]}"); fallan[c]++; }
                if (motivos.Count == 0) distintos++;
                else cuerpo.Append("variante ").Append(f.Id).Append(": ").Append(string.Join("; ", motivos)).Append('\n');
            }
            int directos = t.Count(f => f.FuegoDirecto);
            return $"distintos={distintos}\ntotal={medidos.Count}\nfuego_directo={directos}\n# fallan D1={fallan[0]} D2={fallan[1]} D3={fallan[2]} D4={fallan[3]}\n" + cuerpo;
        }
    }
}
