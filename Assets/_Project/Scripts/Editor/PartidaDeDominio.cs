using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;

namespace SP.EditorTools
{
    // Juega DOMINIO entero en modo Play (PilotoDeDominio contra el comandante) para medir la dificultad sin build:
    //   XVFB=1 ... -executeMethod SP.EditorTools.PartidaDeDominio.Correr -pilotodominio      (sin -quit)
    // Con "-fotos carpeta" (y grafico) saca la tienda en sus cuatro secciones y al primer caido, y corta a los 180 s.
    // Deja en el log el marcador cada 30 s de juego y el resultado.
    public static class PartidaDeDominio
    {
        const string Clave = "sp_partida_dominio";
        static float proximoInforme, limite;
        static bool sembrada;

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-escena");
            int d = Array.IndexOf(args, "-dificultad");   // facil | normal | dificil (por defecto, NORMAL)
            var pedida = d >= 0 ? args[d + 1].ToLowerInvariant() : "normal";
            SessionState.SetInt(Clave + "_antes", PlayerPrefs.GetInt(AjustesDePartida.ClaveDeDificultad, -1));
            AjustesDePartida.Dificultad = pedida == "facil" ? NivelDificultad.Facil : pedida == "dificil" ? NivelDificultad.Dificil : NivelDificultad.Medio;
            Debug.Log($"[Partida] dificultad={AjustesDePartida.Dificultad} meta={AjustesDePartida.Meta} minutos={AjustesDePartida.Minutos}");
            EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{(i >= 0 ? args[i + 1] : "SC_Dominio")}.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (limite == 0f) limite = (float)EditorApplication.timeSinceStartup + 1500f;
            var d = EditorApplication.isPlaying ? DominioDirector.Activo : null;
            if (d != null && d.Tablero != null)
            {
                Application.runInBackground = true;
                Time.captureDeltaTime = 0.05f;   // paso fijo: el resultado no depende de la velocidad de la maquina
                var m = d.Tablero;
                if (m.Transcurrido >= proximoInforme) { proximoInforme += 30f; Informar(d, "[Partida]"); }
                if (!sembrada) { sembrada = true; UnityEngine.Random.InitState((int)DateTime.Now.Ticks); }
                if (Fotografiar(d, m.Transcurrido)) { Informar(d, "[Partida] FIN de las fotos"); Salir(0); return; }
                if (m.Fase == FaseDePartida.Terminada) { Informar(d, $"[Partida] FIN gana {m.Ganador} por {m.Motivo}"); Salir(0); return; }
            }
            if (EditorApplication.timeSinceStartup > limite) { Debug.Log("[Partida] sin terminar"); Salir(2); }
        }

        static int toma;
        static float proximaToma = 12f;

        static bool Fotografiar(DominioDirector d, float t)
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-fotos");
            var cam = CamaraPrincipal.Actual;
            if (i < 0 || cam == null || t < proximaToma) return false;
            void Tomar(string nombre) { System.IO.Directory.CreateDirectory(args[i + 1]); Foto.Sacar(System.IO.Path.Combine(args[i + 1], "dominio_" + nombre + ".jpg"), cam, cam.cullingMask); }
            var hud = UnityEngine.Object.FindAnyObjectByType<DominioHud>();
            int secciones = OfertaDeReclutamiento.Secciones.Length;
            if (hud != null && toma <= secciones)
            {
                if (toma == 0) { hud.AbrirTienda(true); hud.ElegirSeccion(OfertaDeReclutamiento.Secciones[0], 0); }
                else
                {
                    Tomar("tienda_" + hud.Selector.Seccion);
                    if (toma == secciones) hud.AbrirTienda(false); else hud.ElegirSeccion(OfertaDeReclutamiento.Secciones[toma], 0);
                }
                toma++; proximaToma = t + 1f;
                return false;
            }
            // El caido mas cercano a la camara, a los pocos segundos de caer.
            Soldier caido = null; float cerca = 45f;
            foreach (var s in ActorRegistry.All)
            {
                if (!SP.Player.Reanimacion.EstaCaido(s)) continue;
                float dist = Vector3.Distance(s.transform.position, cam.transform.position);
                if (dist < cerca) { cerca = dist; caido = s; }
            }
            proximaToma = t + 1f;
            if (caido != null && toma < secciones + 5)
            {
                var (p, r) = (cam.transform.position, cam.transform.rotation);
                cam.transform.position = caido.transform.position + new Vector3(2.5f, 2.6f, -3.5f);
                cam.transform.LookAt(caido.transform.position);
                Tomar($"caido_{toma - secciones}_{caido.Team}_{caido.RestoDeCaida:0}s");
                cam.transform.SetPositionAndRotation(p, r);
                toma++; proximaToma = t + 3f;
            }
            return t > 180f;
        }

        static void Informar(DominioDirector d, string que)
        {
            var m = d.Tablero;
            int a = 0, e = 0;
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive) { if (s.Team == TeamId.Player) a++; else e++; }
            var duenos = "";
            foreach (var b in m.Banderas) duenos += b.Dueno == null ? "-" : b.Dueno == TeamId.Player ? "J" : "E";
            Debug.Log($"{que} t={m.Transcurrido:0}s banderas={duenos} puntos={m.Puntos(TeamId.Player)}-{m.Puntos(TeamId.Enemy)} tropa={a}-{e} " +
                      $"creditos={d.Economia.Creditos(TeamId.Player)}-{d.Economia.Creditos(TeamId.Enemy)} contraofensivas={d.Contraofensivas} reagrupa={d.Reagrupamientos}");
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            int antes = SessionState.GetInt(Clave + "_antes", -1);
            if (antes < 0) PlayerPrefs.DeleteKey(AjustesDePartida.ClaveDeDificultad); else PlayerPrefs.SetInt(AjustesDePartida.ClaveDeDificultad, antes);
            PlayerPrefs.Save();
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
