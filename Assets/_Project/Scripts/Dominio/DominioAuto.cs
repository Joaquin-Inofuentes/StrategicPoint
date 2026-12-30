using System;
using System.IO;
using UnityEngine;
using SP.Combat;

namespace SP.Dominio
{
    // Solo con "-dominioauto <carpeta>": el piloto contra el comandante rival, a paso fijo y sin mirar, hasta que la partida termina. Deja una
    // fila de datos y cierra el ejecutable (Tools/Linux/espejos_rts.py --dominio). "-dominiosemilla n", "-dominiodificultad 0..2".
    public sealed class DominioAuto : MonoBehaviour
    {
        public const string Argumento = "-dominioauto";
        const float Dt = 0.05f;
        string carpeta;
        int semilla, dificultad;
        bool escrita;

        public static bool Pedido(string[] args) => Array.IndexOf(args, Argumento) >= 0;

        static int Numero(string[] a, string n, int pordefecto)
        {
            int i = Array.IndexOf(a, n);
            return i >= 0 && i + 1 < a.Length ? int.Parse(a[i + 1]) : pordefecto;
        }

        // Antes de que la escena arranque: la dificultad la lee DominioDirector al encenderse.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Elegir()
        {
            var a = Environment.GetCommandLineArgs();
            if (!Pedido(a)) return;
            UnityEngine.Random.InitState(Numero(a, "-dominiosemilla", 1));
            if (Array.IndexOf(a, "-dominiodificultad") >= 0) AjustesDePartida.Dificultad = (SP.Core.NivelDificultad)Numero(a, "-dominiodificultad", 1);
        }

        void Start()
        {
            var a = Environment.GetCommandLineArgs();
            carpeta = a[Array.IndexOf(a, Argumento) + 1];
            semilla = Numero(a, "-dominiosemilla", 1);
            dificultad = (int)AjustesDePartida.Dificultad;
            Time.captureDeltaTime = Dt;
            Application.runInBackground = true;
        }

        void Update()
        {
            foreach (var cam in Camera.allCameras) cam.cullingMask = 0;   // sin dispositivo grafico, dibujar estelas cierra el programa
            var d = DominioDirector.Activo;
            if (escrita || d == null || d.Tablero == null || d.Tablero.Fase != FaseDePartida.Terminada) return;
            escrita = true;
            var p = GetComponent<PilotoDeDominio>();
            File.WriteAllText(Path.Combine(carpeta, "auto_dominio.txt"),
                $"FILA\t{gameObject.scene.name}\t{semilla}\t{dificultad}\t{(d.Tablero.Ganador == TeamId.Player ? "azul" : "rojo")}\t{Time.timeSinceLevelLoad:0}\t{d.Tablero.Puntos(TeamId.Player)}\t{d.Tablero.Puntos(TeamId.Enemy)}\t{(p != null ? p.Compras : 0)}\t{(p != null ? p.BanderasTomadas : 0)}\t{d.Contraofensivas}\n");
            Application.Quit(0);
        }
    }
}
