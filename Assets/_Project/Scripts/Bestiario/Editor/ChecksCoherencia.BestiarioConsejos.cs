using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Bestiario;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Prueba de los consejos en el Poligono real, con la entrada de un jugador simulada (ComandoDeJugador): 10 tipos al azar, 30 s cada
        // uno, solo disparando contra siguiendo el consejo. No es una prueba de aceptacion: informa y saca capturas.
        // XVFB=1 ... -executeMethod SP.EditorTools.ChecksCoherencia.PruebaDeConsejos -salida <dir>
        public static void PruebaDeConsejos()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            string salida = i >= 0 ? args[i + 1] : "Logs/consejos";
            Directory.CreateDirectory(salida);
            var azar = new System.Random(77);
            var bolsa = new List<FichaDeEnemigo>(CatalogoDeEnemigos.Todos);
            for (int k = 0; k < 10; k++)
            {
                var f = bolsa[azar.Next(bolsa.Count)]; bolsa.Remove(f);
                int sin = EnElPoligono(f, false, null), con = EnElPoligono(f, true, Path.Combine(salida, $"consejo{k}.png"));
                Debug.Log($"[Consejo] {f.Nombre}: solo disparando {sin} de daño, siguiendo el consejo {con} | {f.Counter}");
            }
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        static int EnElPoligono(FichaDeEnemigo f, bool sigue, string captura)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            int dano = 0;
            BestiarioPoligono.Ficha = f;
            try
            {
                ConArena("Estacion", a =>
                {
                    var yo = a.Supervivientes[0];
                    var propios = new List<InfectadoDeBestiario>();
                    var que = Tactica.Nada; float lejos = 0f, cerca = float.MaxValue;
                    if (sigue)
                        foreach (var m in f.Maniobras)
                        {
                            que |= m.Que;
                            if ((m.Que & Tactica.Lejos) != 0) lejos = Mathf.Max(lejos, m.Metros);
                            if ((m.Que & Tactica.Cerca) != 0) cerca = Mathf.Min(cerca, m.Metros);
                        }
                    float t = 0f, empujon = 0f;
                    int paso = 0; bool foto = false;
                    var centro = Vector3.MoveTowards(a.Entradas[0].position, Vector3.zero, 13f);
                    yo.Teletransportar(centro + Vector3.up);
                    for (; t < 30f; t += 0.05f)
                    {
                        for (int j = 1; j < 4; j++) { a.Supervivientes[j].Salud.Invulnerable = true; a.Supervivientes[j].Teletransportar(new Vector3(200f + j * 3f, 1f, 200f)); }
                        propios.Clear(); propios.AddRange(a.Especiales.OfType<InfectadoDeBestiario>());
                        var blanco = Blanco(yo, propios, que, (int)(t * 3f));
                        var c = new ComandoDeJugador();
                        if (blanco != null)
                        {
                            var v = blanco.transform.position + Vector3.up * blanco.AlturaDeBlanco - (yo.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos);
                            c.Rumbo = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
                            c.Elevacion = Mathf.Atan2(v.y, new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg;
                            c.Disparar = (que & Tactica.SinPausa) != 0 || t % 6.5f < 4f;
                            if ((que & Tactica.EsperarCerca) != 0 && v.magnitude > 10f) c.Disparar = false;
                            if ((que & Tactica.Espaciado) != 0 && t % 0.65f > 0.1f) c.Disparar = false;
                        }
                        var meta = centro + Ronda[paso % Ronda.Length] * 0.5f - yo.transform.position; meta.y = 0f;
                        if (meta.magnitude < 0.5f) paso++;
                        var jugada = sigue ? Respuesta(f, yo, blanco, propios, que, lejos, cerca) : Vector3.zero;
                        var dir = jugada.sqrMagnitude > 0.01f ? Vector3.ClampMagnitude(jugada, 1f) : meta.normalized;
                        var local = Quaternion.Euler(0f, -c.Rumbo, 0f) * dir;
                        c.Mover = new Vector2(local.x, local.z);
                        empujon -= 0.05f;
                        if ((que & Tactica.Empujar) != 0 && empujon <= 0f && blanco != null && Vector3.Distance(blanco.transform.position, yo.transform.position) < 2f) { c.Empujar = true; empujon = 0.8f; }
                        if (yo.Reserva < 60) yo.DarMunicion();
                        Sesion.Actual.EnviarComando(0, c);
                        a.Paso(0.05f);
                        if ((que & Tactica.Companero) != 0 && yo.AgarradoPor != null) yo.AgarradoPor.Salud.TakeDamage(3, -1);
                        int falta = yo.Salud.MaxHealth - yo.Salud.Current;
                        if (falta > 0) { dano += falta; if (yo.Salud.IsAlive) yo.Salud.Heal(falta); }
                        if (captura != null && !foto && t >= 4f && blanco != null) { Fotografiar(yo, blanco, f, captura); foto = true; }
                    }
                    return null;
                });
            }
            finally { BestiarioPoligono.Ficha = null; CampoDePeligros.Limpiar(); ReservaDeBestias.Vaciar(); }
            return dano;
        }

        static void Fotografiar(SupervivienteZombi yo, Infectado blanco, FichaDeEnemigo f, string ruta)
        {
            var camara = new GameObject("CamaraDeConsejo").AddComponent<Camera>();
            var atras = (yo.transform.position - blanco.transform.position); atras.y = 0f;
            camara.transform.position = yo.transform.position + atras.normalized * 3f + Vector3.up * 3f;
            camara.transform.LookAt(blanco.transform.position + Vector3.up);
            camara.fieldOfView = 60f;
            var toma = new RenderTexture(640, 360, 24);
            camara.targetTexture = toma;
            var cartel = BestiarioPoligono.Cartel(camara.transform);
            var lienzo = cartel.GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceCamera; lienzo.worldCamera = camara; lienzo.planeDistance = 0.5f;
            Canvas.ForceUpdateCanvases();
            camara.Render();
            var antes = RenderTexture.active; RenderTexture.active = toma;
            var img = new Texture2D(640, 360, TextureFormat.RGB24, false);
            img.ReadPixels(new Rect(0, 0, 640, 360), 0, 0); img.Apply();
            RenderTexture.active = antes;
            File.WriteAllBytes(ruta, img.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(cartel);
            UnityEngine.Object.DestroyImmediate(camara.gameObject);
        }
    }
}
