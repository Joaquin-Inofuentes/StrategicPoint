using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace SP.EditorTools
{
    // Una escena binaria danada (git convirtiendo fines de linea) se "abre" vacia y sin excepcion: hay que mirar que traiga objetos.
    public static partial class ChecksCoherencia
    {
        [Coherencia("TOT-INT-ESCENAS")]
        public static List<string> TotIntEscenas_LasDeLaBuildCargan()
        {
            var fallas = new List<string>();
            foreach (var e in EditorBuildSettings.scenes)
            {
                if (!e.enabled) continue;
                if (!File.Exists(e.path)) { fallas.Add("no existe " + e.path); continue; }
                long declarado = 0, real = new FileInfo(e.path).Length;
                var cabecera = new byte[32];
                using (var f = File.OpenRead(e.path)) f.Read(cabecera, 0, cabecera.Length);
                // Serializado binario (formato 22+): los 8 primeros bytes en cero y el tamano del archivo en 24..31, big endian.
                if (System.BitConverter.ToInt64(cabecera, 0) == 0)
                    for (int i = 24; i < 32; i++) declarado = declarado * 256 + cabecera[i];
                if (declarado != 0 && declarado != real) { fallas.Add($"{e.path} truncada: declara {declarado} bytes y tiene {real}"); continue; }
                if (EditorSceneManager.OpenScene(e.path, OpenSceneMode.Single).rootCount == 0) fallas.Add(e.path + " carga sin objetos");
            }
            return fallas;
        }
    }
}
