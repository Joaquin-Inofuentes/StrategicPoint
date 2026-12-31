using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Presentation;

namespace SP.EditorTools
{
    // Interiores (sub35): una foto de ANTES (todo dibujado) y otra de DESPUES (lo que decide el sistema con el soldado ahi) por cada lugar techado del
    // inventario, con la camara arriba como en el juego y un muneco naranja donde estaria el soldado.
    //   XVFB=1 ... -executeMethod SP.EditorTools.CapturasDeInteriores.Sacar -salida <carpeta> [-escenas a,b] [-porescena 4]
    public static class CapturasDeInteriores
    {
        const int Ancho = 640, Alto = 360;

        public static void Sacar()
        {
            var args = System.Environment.GetCommandLineArgs();
            string salida = args[System.Array.IndexOf(args, "-salida") + 1];
            int i = System.Array.IndexOf(args, "-escenas");
            var filtro = i >= 0 ? args[i + 1].Split(',') : null;
            i = System.Array.IndexOf(args, "-porescena");
            int porEscena = i >= 0 ? int.Parse(args[i + 1]) : 4;
            Directory.CreateDirectory(salida);
            var destino = new RenderTexture(Ancho, Alto, 24) { hideFlags = HideFlags.HideAndDontSave };   // sobreviven al cambio de escena
            var img = new Texture2D(Ancho, Alto, TextureFormat.RGB24, false) { hideFlags = HideFlags.HideAndDontSave };
            var indice = new System.Text.StringBuilder("archivo\tescena\tpieza\tresultado\tpies\tpiezas sin dibujar\n");
            foreach (var ruta in InventarioDeInteriores.EscenasDeLaBuild())
            {
                if (filtro != null && !filtro.Any(f => ruta.Contains(f))) continue;
                var lugares = InventarioDeInteriores.Revisar(ruta);   // deja la lista; se vuelve a abrir para fotografiar
                if (lugares.Count == 0) continue;
                InventarioDeInteriores.Abrir(ruta);
                var logica = new Interiores();
                logica.Indexar(Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude));
                var camara = new GameObject("CamaraDeInteriores").AddComponent<Camera>();
                camara.fieldOfView = 60f; camara.targetTexture = destino; camara.farClipPlane = 400f;
                var luz = new GameObject("LuzDeFoto").AddComponent<Light>();
                luz.type = LightType.Directional; luz.intensity = 0.9f; luz.shadows = LightShadows.None; luz.transform.rotation = Quaternion.Euler(60f, 20f, 0f);
                var muneco = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                Object.DestroyImmediate(muneco.GetComponent<Collider>());
                muneco.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mat.SetColor("_BaseColor", new Color(1f, 0.45f, 0f));
                muneco.GetComponent<MeshRenderer>().sharedMaterial = mat;

                // Uno por tipo de pieza; primero los registrados (las casas), despues los mas grandes.
                var elegidos = lugares.Where(l => !string.IsNullOrEmpty(l.Como)).GroupBy(l => l.Grupo + "/" + new string(l.Nombre.Where(c => !char.IsDigit(c)).ToArray()))
                    .Select(g => g.OrderByDescending(l => l.Ancho * l.Largo).First())
                    .OrderBy(l => l.Como.StartsWith("registrado") ? 0 : 1).ThenByDescending(l => l.Ancho * l.Largo).Take(porEscena).ToList();
                // En Sal Negra, todas las casas registradas (el pedido nombra una).
                if (ruta.Contains("Zombi")) elegidos = lugares.Where(l => l.Como == "registrado" && l.Nombre.StartsWith("Techo")).Concat(elegidos.Where(l => l.Como != "registrado")).Take(porEscena + 4).ToList();
                int n = 0;
                foreach (var l in elegidos)
                {
                    n++;
                    // La camara va por encima de todo lo que haya sobre el lugar (en un edificio de varias plantas, por encima de la azotea), como la vista tactica.
                    float tope = Physics.Raycast(l.Pies + Vector3.up * 80f, Vector3.down, out var h, 80f, ~0, QueryTriggerInteraction.Ignore) ? h.point.y - l.Pies.y : 0f;
                    var cam = l.Pies + new Vector3(0f, Mathf.Max(l.Altura + 9f, tope + 8f), -6f);
                    camara.transform.SetPositionAndRotation(cam, Quaternion.LookRotation(l.Pies + Vector3.up * 0.9f - cam));
                    muneco.transform.position = l.Pies + Vector3.up * 0.9f;
                    string nombre = $"{l.Escena}_{n:00}_{Limpio(l.Nombre)}";
                    Foto(camara, destino, img, Path.Combine(salida, nombre + "_antes.jpg"));
                    logica.Sondear(l.Pies, true, cam, true, false, n * 100f);
                    int ocultas = OcultacionDeRenders.Ocultos;
                    Foto(camara, destino, img, Path.Combine(salida, nombre + "_despues.jpg"));
                    logica.Sondear(Vector3.zero, false, cam, true, false, n * 100f + 50f);
                    indice.Append(nombre).Append('\t').Append(l.Escena).Append('\t').Append(l.Grupo + "/" + l.Nombre).Append('\t').Append(l.Como).Append('\t')
                        .Append($"({l.Pies.x:0.0}, {l.Pies.y:0.0}, {l.Pies.z:0.0})").Append('\t').Append(ocultas).Append('\n');
                }
                logica.Vaciar(); InventarioDeInteriores.Cerrar();
            }
            File.WriteAllText(Path.Combine(salida, "indice.tsv"), indice.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        static string Limpio(string s) => new string(s.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());

        static void Foto(Camera camara, RenderTexture destino, Texture2D img, string archivo)
        {
            RenderPipeline.SubmitRenderRequest(camara, new RenderPipeline.StandardRequest { destination = destino });
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, Ancho, Alto), 0, 0);
            RenderTexture.active = null;
            File.WriteAllBytes(archivo, img.EncodeToJPG(80));
        }
    }
}
