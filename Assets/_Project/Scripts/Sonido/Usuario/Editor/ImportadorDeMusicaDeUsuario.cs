using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Fase 4 (H): las voces y los temas del usuario entran comprimidos (Vorbis 0,45) y en memoria comprimida: WebGL no tiene streaming.
    public sealed class ImportadorDeMusicaDeUsuario : AssetPostprocessor
    {
        // Sonidos cortos de Zombis, no voces: el juego los nivela leyendo sus muestras y comprimidos en memoria no se puede (error de consola).
        static readonly string[] Cortos = { "gemido", "grito", "impacto", "muerte", "salto" };

        public override uint GetVersion() => 1;   // subirlo reimporta el audio con las reglas nuevas

        void OnPreprocessAudio()
        {
            var ruta = assetPath.Replace('\\', '/');
            bool corto = System.Array.Exists(Cortos, c => ruta.Contains("/Resources/Audio/Zombis/" + c + "/"));
            bool voz = ruta.Contains("/Resources/Audio/Voces/") || ruta.Contains("/Resources/Audio/Historia/")
                || ruta.Contains("/Resources/Audio/Cine/") || ruta.Contains("/Resources/Audio/Zombis/");
            if (!voz && !ruta.Contains("/Resources/Audio/Usuario/")) return;
            var imp = (AudioImporter)assetImporter;
            var s = imp.defaultSampleSettings;
            s.loadType = corto ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.CompressedInMemory;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = voz ? 0.3f : 0.45f;
            // La musica se decodifica entera (solo asi el navegador empalma el lazo sin hueco) y recien cuando va a sonar.
            if (!voz) { s.loadType = AudioClipLoadType.DecompressOnLoad; s.preloadAudioData = false; }
            imp.defaultSampleSettings = s;
            imp.loadInBackground = true;   // en web se decodifican sin frenar el cuadro; la vista espera a que esten
        }
    }
}
