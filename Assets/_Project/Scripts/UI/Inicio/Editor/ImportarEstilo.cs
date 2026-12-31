using UnityEditor;

namespace SP.EditorTools
{
    // El arte del menu (Tools/Arte/estilo_menu.py) se importa sin reescalar a potencia de dos ni mipmaps: si no, los marcos se deforman.
    public sealed class ImportarEstilo : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/_Project/Resources/UI/Estilo/")) return;
            var i = (TextureImporter)assetImporter;
            i.npotScale = TextureImporterNPOTScale.None;
            i.mipmapEnabled = false;
            i.wrapMode = UnityEngine.TextureWrapMode.Clamp;
            i.alphaIsTransparency = true;
            i.maxTextureSize = 2048;
            i.textureCompression = assetPath.EndsWith(".jpg") ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        }
    }
}
