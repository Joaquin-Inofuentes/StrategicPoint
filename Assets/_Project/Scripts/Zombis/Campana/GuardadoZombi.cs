using System;
using System.IO;
using UnityEngine;

namespace SP.Zombis
{
    // Guardado de la campana zombi (partida_zombi.json), aparte del de la campana militar. Se guarda por refugio: al entrar a un capitulo
    // (con lo que se traia) y al cerrar el refugio final (queda apuntando al capitulo siguiente con lo que quedo).
    public static class GuardadoZombi
    {
        [Serializable]
        public sealed class Partida
        {
            public int capitulo = 1;
            public bool campanaCompleta;
            public bool[] botiquin = new bool[4];
            public int[] reserva = new int[4];
        }

        public const string Archivo = "partida_zombi.json";
        public static string RutaDePrueba;   // las comprobaciones y la partida automatica no tocan la partida real
        // La proxima carga de un capitulo restaura el inventario guardado (Continuar, Siguiente o Reiniciar).
        public static bool Continuando;

        public static string Ruta => RutaDePrueba ?? Path.Combine(Application.persistentDataPath, Archivo);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { RutaDePrueba = null; Continuando = false; }

        public static Partida Leer()
        {
            try
            {
                if (!File.Exists(Ruta)) return null;
                var p = JsonUtility.FromJson<Partida>(File.ReadAllText(Ruta));
                return p != null && p.capitulo >= 1 && p.capitulo <= ModoZombi.CantidadDeCapitulos && p.botiquin?.Length == 4 && p.reserva?.Length == 4 ? p : null;
            }
            catch (Exception e) { Debug.LogWarning("[Zombis] partida ilegible: " + e.Message); return null; }
        }

        static void Escribir(Partida p)
        {
            try
            {
                // Escritura atomica: nunca queda un archivo a medias.
                string temporal = Ruta + ".tmp";
                File.WriteAllText(temporal, JsonUtility.ToJson(p));
                if (File.Exists(Ruta)) File.Replace(temporal, Ruta, null);
                else File.Move(temporal, Ruta);
            }
            catch (Exception e) { Debug.LogWarning("[Zombis] no se pudo guardar: " + e.Message); }
        }

        static Partida Foto(NivelZombi n, int capitulo)
        {
            var p = new Partida { capitulo = capitulo };
            for (int i = 0; i < 4; i++) { p.botiquin[i] = n.Supervivientes[i].Botiquines > 0; p.reserva[i] = n.Supervivientes[i].Reserva; }
            return p;
        }

        public static void AlEmpezar(NivelZombi n)
        {
            var p = Continuando ? Leer() : null;
            Continuando = false;
            if (p != null && p.capitulo == n.Capitulo)
                for (int i = 0; i < 4; i++) n.Supervivientes[i].Restaurar(p.botiquin[i], p.reserva[i]);
            Escribir(Foto(n, n.Capitulo));
        }

        public static void GuardarFin(NivelZombi n)
        {
            bool ultimo = n.Capitulo >= ModoZombi.CantidadDeCapitulos;
            var p = Foto(n, ultimo ? n.Capitulo : n.Capitulo + 1);
            p.campanaCompleta = ultimo;
            Escribir(p);
        }
    }
}
