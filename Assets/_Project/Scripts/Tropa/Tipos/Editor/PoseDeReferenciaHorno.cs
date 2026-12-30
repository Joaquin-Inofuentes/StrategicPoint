using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using SP.Actors;

namespace SP.Tropa.Tipos
{
    // Escribe Resources/Tropa/pose_de_referencia.txt desde el prefab parado (estado DePie de AC_Soldado):
    //   unity_cola.sh pose -nographics -executeMethod SP.Tropa.Tipos.PoseDeReferenciaHorno.Escribir
    public static class PoseDeReferenciaHorno
    {
        const string Archivo = "Assets/_Project/Resources/" + PoseDeReferencia.Recurso + ".txt";

        public static void Escribir()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Archivo));
            File.WriteAllText(Archivo, Medir(SP.EditorTools.BancoDeTipos.Aliado));
            AssetDatabase.ImportAsset(Archivo);
            EditorApplication.Exit(0);
        }

        // Primera linea, el alto; despues, por hueso, la matriz 3x3 que lleva una direccion del cuerpo al hueso.
        public static string Medir(string prefab)
        {
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(prefab), Vector3.zero, Quaternion.identity);
            try
            {
                var anim = go.GetComponentInChildren<Animator>(true);
                anim.Rebind(); anim.SetFloat("Velocidad", 0f); anim.Play("DePie", 0, 0f); anim.Update(0f);
                var cabeza = EquipoDeTropa.HuesoDe(anim, Hueso.Cabeza);
                float tobillo = Mathf.Min(anim.GetBoneTransform(HumanBodyBones.LeftFoot).position.y, anim.GetBoneTransform(HumanBodyBones.RightFoot).position.y);
                float alto = cabeza.position.y + 0.14f * cabeza.lossyScale.y - (tobillo - 0.075f);
                var sb = new StringBuilder(N(alto) + "\n");
                foreach (Hueso h in System.Enum.GetValues(typeof(Hueso)))
                {
                    var m = EquipoDeTropa.HuesoDe(anim, h).worldToLocalMatrix * go.transform.localToWorldMatrix;
                    for (int k = 0; k < 9; k++) sb.Append(k > 0 ? " " : "").Append(N(m[k / 3, k % 3]));
                    sb.Append('\n');
                }
                return sb.ToString();
            }
            finally { Object.DestroyImmediate(go); }
        }
        static string N(float x) => x.ToString("0.#####", CultureInfo.InvariantCulture);
    }
}
