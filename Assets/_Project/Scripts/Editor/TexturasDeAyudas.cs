using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Los frames de las ayudas contextuales (Resources/Ayudas/<id>/frame_NN.png) se leen como Texture2D y se convierten en Sprite en
    // ejecucion (AyudasContextuales). Se importan sin compresion, sin mipmaps y filtradas: son dibujos planos que se ven chicos.
    public class TexturasDeAyudas : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').Contains("/Resources/Ayudas/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.alphaIsTransparency = true;
            ti.npotScale = TextureImporterNPOTScale.None;
        }
    }
}
