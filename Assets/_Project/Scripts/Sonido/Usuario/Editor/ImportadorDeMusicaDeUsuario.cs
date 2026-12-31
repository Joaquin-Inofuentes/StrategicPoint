using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Fase 4 (H): las voces y los temas del usuario entran comprimidos (Vorbis 0,45) y en memoria comprimida: WebGL no tiene streaming.
    public sealed class ImportadorDeMusicaDeUsuario : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            var ruta = assetPath.Replace('\\', '/');
            bool voz = ruta.Contains("/Resources/Audio/Voces/") || ruta.Contains("/Resources/Audio/Historia/")
                || ruta.Contains("/Resources/Audio/Cine/") || ruta.Contains("/Resources/Audio/Zombis/");
            if (!voz && !ruta.Contains("/Resources/Audio/Usuario/")) return;
            var imp = (AudioImporter)assetImporter;
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.CompressedInMemory;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = voz ? 0.3f : 0.45f;
            imp.defaultSampleSettings = s;
            imp.loadInBackground = true;   // en web se decodifican sin frenar el cuadro; la vista espera a que esten
        }
    }
}
