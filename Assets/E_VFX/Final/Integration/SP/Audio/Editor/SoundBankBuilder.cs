// VFXFinal · WP-15 · contrato v2-SP
#if UNITY_EDITOR
using System.IO;
using DaVinci.VFXFinal.Audio;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Audio.Editor
{
    /// <summary>
    /// Arma los dos bancos de sonido (juego y showcase) desde <see cref="SoundBankPlan"/> y los clips de
    /// <c>Assets/E_VFX/Final/Audio/</c>. Crea o actualiza en el lugar (conserva el GUID):
    /// <c>Data/Game/Audio/SoundBank_SP_Game.asset</c> y <c>SoundBank_SP_Showcase.asset</c>.
    /// Desde la consola: <c>-executeMethod DaVinci.VFXFinal.Integration.SP.Audio.Editor.SoundBankBuilder.BuildAll</c>.
    /// </summary>
    public static class SoundBankBuilder
    {
        public const string AudioFolder = "Assets/E_VFX/Final/Audio";
        public const string DataFolder = "Assets/E_VFX/Final/Data/Game/Audio";
        public const string GameAssetName = "SoundBank_SP_Game.asset";
        public const string ShowcaseAssetName = "SoundBank_SP_Showcase.asset";

        [MenuItem("VFXFinal/Audio/Construir bancos de sonido")]
        public static void BuildAll()
        {
            int missing = Build(SoundBankProfile.Game, GameAssetName) + Build(SoundBankProfile.Showcase, ShowcaseAssetName);
            AssetDatabase.SaveAssets();
            if (missing > 0)
            {
                Debug.LogError("[VFXF] SoundBankBuilder: faltan " + missing + " clips (ver los avisos anteriores).");
            }
            else
            {
                Debug.Log("[VFXF] SoundBankBuilder: bancos del juego y del showcase listos en " + DataFolder);
            }
        }

        /// <summary>Arma un banco; devuelve cuántos clips del plan no se encontraron.</summary>
        public static int Build(SoundBankProfile profile, string assetName)
        {
            int missing = 0;
            SoundRule[] rules = SoundBankPlan.CreateRules(profile, name =>
            {
                AudioClip clip = Load(name);
                if (clip == null)
                {
                    Debug.LogWarning("[VFXF] SoundBankBuilder: no existe el clip " + name + " en " + AudioFolder);
                    missing++;
                }

                return clip;
            }, clip => clip.length);

            EnsureFolder(DataFolder);
            string path = DataFolder + "/" + assetName;
            var bank = AssetDatabase.LoadAssetAtPath<SoundBankAsset>(path);
            if (bank == null)
            {
                bank = ScriptableObject.CreateInstance<SoundBankAsset>();
                bank.name = Path.GetFileNameWithoutExtension(assetName);
                bank.Set(rules, SoundBankPlan.DefaultMaxTotalVoices, SoundBankPlan.DefaultMaxLoops);
                AssetDatabase.CreateAsset(bank, path);
            }
            else
            {
                bank.Set(rules, SoundBankPlan.DefaultMaxTotalVoices, SoundBankPlan.DefaultMaxLoops);
                EditorUtility.SetDirty(bank);
            }

            return missing;
        }

        private static AudioClip Load(string name)
        {
            AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/" + name + ".wav");
            return clip != null ? clip : AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/" + name + ".ogg");
        }

        private static void EnsureFolder(string folder)
        {
            string[] parts = folder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }

                current = next;
            }
        }
    }
}
#endif
