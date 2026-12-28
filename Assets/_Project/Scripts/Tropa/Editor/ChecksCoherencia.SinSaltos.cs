using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Core;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Un soldado que arranca dentro de un dibujo enorme no sale despedido del mapa, y ningun dibujo deja su colisionador vivo hasta el fin del cuadro.
        [Coherencia("UNI-SIN-SALTOS-01")]
        static List<string> UniSinSaltos()
        {
            var f = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var dibujo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            dibujo.transform.localScale = new Vector3(2.8f, 0.2f, 156f);     // el del minimapa de PASO DEL RIO
            var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            cuerpo.transform.position = new Vector3(-2.2f, 0.8f, -68f);
            Physics.SyncTransforms();
            var paso = Deslizador.Resolver(cuerpo.transform, cuerpo.GetComponent<Collider>(), Vector3.back * 0.08f, 0.35f);
            if (paso.magnitude > 0.2f) f.Add($"pidio 0,08 m y se movio {paso.magnitude:0.0} m");
            // Lo de siempre sigue: metido un poco en una pared, sale.
            Object.DestroyImmediate(dibujo);
            var pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pared.transform.localScale = new Vector3(6f, 3f, 1f); pared.transform.position = new Vector3(-2.2f, 0.8f, -67.2f);
            Physics.SyncTransforms();
            paso = Deslizador.Resolver(cuerpo.transform, cuerpo.GetComponent<Collider>(), Vector3.back * 0.01f, 0.35f);
            if (paso.z > -0.1f) f.Add($"metido en una pared ya no sale: {paso}");
            var malo = new Regex(@"(?<!\w)(Object\.)?Destroy\((col|\w+\.GetComponent<\w*Collider>\(\))\)");
            foreach (var ruta in Directory.GetFiles("Assets/_Project/Scripts", "*.cs", SearchOption.AllDirectories).Where(r => !r.Replace('\\', '/').Contains("/Editor/") && !r.EndsWith("Decorado.cs")))
                if (malo.IsMatch(File.ReadAllText(ruta))) f.Add(Path.GetFileName(ruta) + ": usar Decorado.SinColision");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return f;
        }
    }
}
