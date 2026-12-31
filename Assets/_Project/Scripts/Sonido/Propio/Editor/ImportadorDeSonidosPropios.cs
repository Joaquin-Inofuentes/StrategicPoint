using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // sub37: como se importan las variantes de Resources/Audio/Propio. Siempre descomprimidas al cargar, para que GetData funcione
    // (horneado de graves, distorsion y colas de entorno). Los golpes (disparo, explosion, impacto, paso, mecanico, cuchillo) van
    // en ADPCM: medido, Vorbis les inflaba el pico de 0,89 a 1,0 y les agrega pre-eco. Lo tonal, las voces y los lazos, en Vorbis 0,7.
    // La familia sale de indice.txt (si se cambia la familia de un sonido hay que reimportar su carpeta).
    public sealed class ImportadorDeSonidosPropios : AssetPostprocessor
    {
        public const string Carpeta = "/Resources/Audio/Propio/";
        public static readonly HashSet<string> Golpes = new HashSet<string> { "disparo", "explosion", "impacto", "paso", "mecanico", "cuchillo" };
        static Dictionary<string, string> familias;

        public static string FamiliaDe(string clave)
        {
            if (familias == null)
            {
                familias = new Dictionary<string, string>();
                const string indice = "Assets/_Project/Resources/Audio/Propio/indice.txt";
                if (File.Exists(indice))
                    foreach (var l in File.ReadAllLines(indice))
                    {
                        var p = l.Split('|');
                        if (p.Length >= 2 && l.Length > 0 && l[0] != '#') familias[p[0]] = p[1];
                    }
            }
            return familias.TryGetValue(clave, out var f) ? f : "";
        }

        public override uint GetVersion() => 2;   // subirlo reimporta el audio con las reglas nuevas

        void OnPreprocessAudio()
        {
            var ruta = assetPath.Replace('\\', '/');
            if (!ruta.Contains(Carpeta)) return;
            var imp = (AudioImporter)assetImporter;
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            bool golpe = Golpes.Contains(FamiliaDe(Path.GetFileNameWithoutExtension(ruta)));
            s.compressionFormat = golpe ? AudioCompressionFormat.ADPCM : AudioCompressionFormat.Vorbis;
            if (!golpe) s.quality = 0.7f;
            imp.defaultSampleSettings = s;
        }
    }
}
