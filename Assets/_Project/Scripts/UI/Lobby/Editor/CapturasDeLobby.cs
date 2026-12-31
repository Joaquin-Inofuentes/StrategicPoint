using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Red;
using SP.Red.Lobby;
using SP.UI.Inicio;
using SP.UI.Lobby;

namespace SP.EditorTools
{
    // Fotos del lobby (entrada, codigo, creador, espera y carteles) en varias pantallas, sin Play.
    //   XVFB=1 Tools/Linux/unity_cola.sh lobbycap -executeMethod SP.EditorTools.CapturasDeLobby.Correr -salida <carpeta> -quit
    public static class CapturasDeLobby
    {
        static readonly (int w, int h)[] Pantallas = { (1280, 720), (390, 844), (844, 390), (768, 1024) };

        public static void Correr()
        {
            var a = Environment.GetCommandLineArgs(); int i0 = Array.IndexOf(a, "-salida");
            string salida = i0 >= 0 ? a[i0 + 1] : "Logs/lobby";
            Directory.CreateDirectory(salida);
            var servicio = Salas.Servicio;
            try { foreach (var (w, h) in Pantallas) Una(salida, w, h); Debug.Log("[CapturasDeLobby] listo"); }
            catch (Exception e) { Debug.LogError("[CapturasDeLobby] " + e); EditorApplication.Exit(1); }
            finally { Sesion.Reiniciar(); Salas.Servicio = servicio; EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); }
        }

        static void Una(string salida, int w, int h)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Camara", typeof(Camera)).GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            var go = new GameObject("Lienzo", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = cam; canvas.planeDistance = 1f;
            var s = go.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = PiezasDeMenu.Referencia; s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var red = new RedSimulada(4) { Latencia = 0.05f }; Salas.Servicio = red;
            var m = PantallaDeLobby.Abrir(go.transform);
            void Foto(string n)
            {
                var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 }; cam.targetTexture = rt;
                for (int i = 0; i < 3; i++) { Canvas.ForceUpdateCanvases(); m.Disponer(((RectTransform)go.transform).rect.size); Canvas.ForceUpdateCanvases(); cam.Render(); }
                RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null;
                File.WriteAllBytes($"{salida}/{n}_{w}x{h}.png", t.EncodeToPNG());
                cam.targetTexture = null; UnityEngine.Object.DestroyImmediate(t); rt.Release();
            }
            void Pasar(float seg, SesionEnRed otra = null) { for (float t = 0; t < seg; t += 1f / 30f) { otra?.Paso(1f / 30f); m.Paso(1f / 30f); } }
            Foto("entrada");
            m.BotonUnirse.onClick.Invoke(); m.GetComponentInChildren<InputField>().text = "K7PQX"; Foto("codigo"); m.UnPasoAtras();
            m.Crear(); m.ElegirPartida(CampanaEnRed.PrimeraSupervivencia); Pasar(1.5f); m.SumarPrueba(); Pasar(1f);
            m.Filas[0].Invitar.onClick.Invoke(); Pasar(1f);
            Foto("creador"); m.UnPasoAtras();
            var otra = new SesionEnRed(red.Crear(), new SesionEnRed.Ficha { Id = "otro", Nombre = "PUMA 11" }); otra.Elegir(CampanaEnRed.PrimerModo);
            m.Unirse(otra.Codigo); Pasar(1f, otra);
            m.Boxeo.Mudo = true; for (int i = 0; i < 7; i++) { m.Boxeo.Pegar(SP.UI.Carga.Golpe.Punio); m.Boxeo.Modelo.Avanzar(0.12f); }
            Foto("espera");
            UnityEngine.Object.DestroyImmediate(m.gameObject); Sesion.Reiniciar();

            // Carteles sobre la pantalla de inicio (el fondo del menu).
            Estilo.Fondo(go.transform, "fondo", 0);
            var presencia = new RedDePresenciaSimulada(); var abrir = Canales.Abrir; Canales.Abrir = () => presencia.Conectar();
            Salas.Servicio = new SalasLocales(47699);
            var reloj = new RelojDePrueba();
            var n = new NucleoDeLobby(reloj, new IdentidadDeCliente { ClientId = "yo", Nombre = "YO" }); n.Lobby.AllowInvites = true;
            var avisos = AvisosDeInvitacion.Crear(null, n);
            // Su propio lienzo, dibujado por la camara de la foto.
            var suyo = avisos.GetComponent<Canvas>(); suyo.renderMode = RenderMode.ScreenSpaceCamera; suyo.worldCamera = cam; suyo.planeDistance = 0.9f;
            n.Lobby.IrAlMenu();
            var otros = new List<ControladorDeLobby>(); var partidas = new[] { 101, CampanaEnRed.PrimerDuelo, 3 }; var nombres = new[] { "PUMA 11", "CARPINCHO 27", "HALCÓN 42" };
            for (int i = 0; i < 3; i++)
            {
                var c = new ControladorDeLobby(reloj, () => presencia.Conectar(), new IdentidadDeCliente { ClientId = "c" + i, Nombre = nombres[i] });
                c.IrAlMenu(); c.EntrarASala(new RoomState { RoomId = "s" + i, Codigo = "ABCDE", SoyDuenio = true, Partida = partidas[i], Personas = new List<Miembro> { new Miembro { ClientId = "c" + i } } });
                otros.Add(c);
            }
            var tam = ((RectTransform)go.transform).rect.size;
            void Pasar2(float seg) { for (float t = 0; t < seg; t += 0.05f) { reloj.Ahora += 0.05; presencia.Avanzar(0.05); n.Lobby.Paso(0.05f); foreach (var c in otros) c.Paso(0.05f); avisos.Pintar(0.05f, tam); } }
            Pasar2(1f); foreach (var c in otros) { c.Invitar("yo"); Pasar2(3f); }
            { var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 }; cam.targetTexture = rt; for (int i = 0; i < 3; i++) { Canvas.ForceUpdateCanvases(); if (i == 0) Pasar2(1f); tam = ((RectTransform)go.transform).rect.size; avisos.Pintar(0f, tam); Canvas.ForceUpdateCanvases(); cam.Render(); } RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null; File.WriteAllBytes($"{salida}/carteles_{w}x{h}.png", t.EncodeToPNG()); cam.targetTexture = null; }
            Canales.Abrir = abrir;
        }
    }
}
