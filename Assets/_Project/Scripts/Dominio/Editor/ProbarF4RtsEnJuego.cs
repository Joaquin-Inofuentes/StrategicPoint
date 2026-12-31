using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SP.Actors;
using SP.Core;
using SP.Dominio;
using SP.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Fase 4 (F) jugando de verdad en Captura de puestos: la tropa sale sola, [Q] sobre una la hace seguir y repetirla la
    // suelta, una orden de ir se sostiene y llegan refuerzos. Informe Logs/f4rts.tsv y capturas Logs/f4rts/.
    //   XVFB=1 Tools/Linux/unity_cola.sh f4rts -executeMethod SP.EditorTools.ProbarF4RtsEnJuego.Correr -f4rts
    public static class ProbarF4RtsEnJuego
    {
        static int ultimoCuadro = -1, fallas;
        static IEnumerator<int> pasos;
        static readonly StringBuilder informe = new StringBuilder();

        public static void Correr()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Dominio.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-f4rts") >= 0) EditorApplication.update += Avanzar;
        }

        static void Avanzar()
        {
            if (!EditorApplication.isPlaying || Time.frameCount < 3) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            try
            {
                if (pasos == null) pasos = Recorrido();
                if (!pasos.MoveNext()) Terminar();
            }
            catch (Exception e) { Ver(false, "excepcion " + e); Terminar(); }
        }

        static void Ver(bool bien, string que)
        {
            if (!bien) fallas++;
            informe.Append(bien ? "OK\t" : "FALLA\t").Append(que).Append('\n');
            Debug.Log("[F4RTS] " + (bien ? "OK " : "FALLA ") + que);
        }

        static void Terminar()
        {
            EditorApplication.update -= Avanzar;
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/f4rts.tsv", informe.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        // La camara del juego y los lienzos de pantalla, dibujados a 1280x720 (en lotes no hay pantalla que capturar).
        static IEnumerator<int> Foto(string ruta)
        {
            var camara = CamaraPrincipal.Actual;
            var textura = new RenderTexture(1280, 720, 24);
            var previa = camara.targetTexture;
            camara.targetTexture = textura;
            var cambiados = new List<Canvas>();
            foreach (var c in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
                if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay)
                { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = camara.nearClipPlane + 0.05f; cambiados.Add(c); }
            for (int i = 0; i < 8; i++) yield return 0;
            camara.Render();
            var activa = RenderTexture.active; RenderTexture.active = textura;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = activa;
            File.WriteAllBytes(ruta, tex.EncodeToJPG(85));
            camara.targetTexture = previa;
            foreach (var c in cambiados) c.renderMode = RenderMode.ScreenSpaceOverlay;
            UnityEngine.Object.Destroy(tex); textura.Release(); UnityEngine.Object.Destroy(textura);
        }

        static IEnumerator<int> Recorrido()
        {
            Time.captureDeltaTime = 0.05f;
            Directory.CreateDirectory("Logs/f4rts");
            for (int i = 0; i < 100; i++) yield return 0;
            var d = DominioDirector.Activo;
            var mando = d != null ? d.GetComponent<MandoDeDominio>() : null;
            var hud = d != null ? d.GetComponent<DominioHud>() : null;
            var drv = PlayerInputDriver.Activo;
            var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
            Ver(mando != null && mando.Autonomas && yo != null, "la partida arranca con la tropa autonoma");
            if (mando == null || yo == null) yield break;
            // Que el rival no corte la prueba.
            void Paz() { foreach (var s in ActorRegistry.All.ToList()) if (s != null && s.Team != yo.Team && s.gameObject.activeSelf) s.gameObject.SetActive(false); }
            Paz();
            yo.Health.EscalarMaximo(100000, 1f);

            List<Soldier> Tropa() => ActorRegistry.All.Where(s => s != null && s != yo && s.Team == yo.Team && s.Health.IsAlive && s.gameObject.activeInHierarchy && s.Role != SP.Combat.RoleType.Civilian).ToList();
            var tropa = Tropa();
            Ver(tropa.Count >= 2, "hay tropa propia (" + tropa.Count + ")");
            if (tropa.Count < 2) yield break;
            var antes = tropa.ToDictionary(s => s, s => s.transform.position);
            for (int i = 0; i < 160; i++) { if (i % 10 == 0) Paz(); yield return 0; }   // 8 s
            int solas = tropa.Count(s => mando.ConductaDe(s) == ConductaDeTropa.Sola && Vector3.Distance(antes[s], s.transform.position) > 5f);
            Ver(solas >= tropa.Count - 1, "sin orden se van solas a las banderas (" + solas + " de " + tropa.Count + " se movieron mas de 5 m)");

            var seguidor = tropa[0];
            Ver(PlayerInputDriver.ManteniendoQSobre != null && PlayerInputDriver.ManteniendoQSobre(seguidor), "[Q] sostenida sobre una unidad la toma");
            yield return 0;
            Ver(mando.ConductaDe(seguidor) == ConductaDeTropa.Sigue, "la unidad pasa a TE SIGUE");
            float lejos = Vector3.Distance(seguidor.transform.position, yo.transform.position);
            for (int i = 0; i < 200; i++) { if (i % 10 == 0) Paz(); yield return 0; }   // 10 s
            float cerca = Vector3.Distance(seguidor.transform.position, yo.transform.position);
            foreach (var s in Tropa())
                informe.Append("DATO\t").Append(s.name).Append(' ').Append(mando.ConductaDe(s)).Append(' ').Append(s.Brain.State).Append(" sigueA=").Append(s.Brain.FollowTarget != null ? s.Brain.FollowTarget.name : "-")
                    .Append(" libre=").Append(!OrderService.LoManejaElJugador(s)).Append(" d=").Append(Vector3.Distance(s.transform.position, yo.transform.position).ToString("0")).Append('\n');
            informe.Append("DATO\tyo=").Append(yo.name).Append(" manejado=").Append(OrderService.ManejadoAMano != null ? OrderService.ManejadoAMano.name : "-").Append('\n');
            Ver(cerca < lejos - 3f || cerca < 10f, $"camina hacia el jugador ({lejos:0} m -> {cerca:0} m)");
            // Para la foto: la seguidora y otra suelta, delante de la camara, asi se leen los dos rotulos.
            var camara = CamaraPrincipal.Actual;
            var frente = camara.transform.forward; frente.y = 0f; frente.Normalize();
            var costado = Vector3.Cross(Vector3.up, frente);
            void Delante(Soldier s, float lado)
            {
                var p = camara.transform.position + frente * 8f + costado * lado;
                if (UnityEngine.AI.NavMesh.SamplePosition(new Vector3(p.x, yo.transform.position.y, p.z), out var h, 6f, UnityEngine.AI.NavMesh.AllAreas))
                { var a = s.GetComponent<UnityEngine.AI.NavMeshAgent>(); if (a != null && a.enabled) a.Warp(h.position); s.transform.position = h.position + Vector3.up * (a != null ? a.baseOffset : 1f); }
            }
            Delante(seguidor, -2f); Delante(tropa[1], 2f);
            yield return 0;
            { var foto = Foto("Logs/f4rts/sigue.jpg"); while (foto.MoveNext()) yield return 0; }
            Ver(hud.TextoDeConductas.StartsWith("SIGUEN 1"), "la tira lo dice: " + hud.TextoDeConductas);

            PlayerInputDriver.ManteniendoQSobre(seguidor);
            yield return 0;
            Ver(mando.ConductaDe(seguidor) == ConductaDeTropa.Sola, "repetir [Q] la deja actuar sola");

            var punto = yo.transform.position + yo.transform.right * 8f;
            var mandada = tropa[1];
            bool dada = OrderService.IssueMoveOrder(mandada, punto);
            yield return 0;
            Ver(dada && mando.ConductaDe(mandada) == ConductaDeTropa.AlPunto, "la orden de ir a un punto queda puesta");
            for (int i = 0; i < 700; i++) { if (i % 10 == 0) Paz(); yield return 0; }   // 35 s
            float falta = Vector3.Distance(mandada.transform.position, punto);
            Ver(falta < 8f, $"llega y se queda en el punto (a {falta:0.0} m)");

            hud.CambiarPorRonda(2);
            int total = Tropa().Count, solosAntes = mando.RecibidasSolas;
            for (int i = 0; i < 500; i++) { if (i % 10 == 0) Paz(); yield return 0; }   // 25 s
            Ver(mando.RecibidasSolas > solosAntes || Tropa().Count > total, $"llegan refuerzos ({total} -> {Tropa().Count}, gratis {mando.RecibidasSolas})");
            { var foto = Foto("Logs/f4rts/tira.jpg"); while (foto.MoveNext()) yield return 0; }
        }
    }
}
