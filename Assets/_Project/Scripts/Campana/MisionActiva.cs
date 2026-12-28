using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Estandarte;

namespace SP.Campana
{
    // La mision elegida en el menu (o por el anfitrion de una sala) y que se termino. Con una mision activa, los mapas compartidos con Dominio
    // y Bandera arrancan como mision en vez de como partida.
    public static class MisionActiva
    {
        public const string Argumento = "-mision", ClaveDeHecha = "sp_libreta_";
        public const int IdDeProgresoBase = 1000;   // ProgresoDeNiveles: 1000 + numero de mision

        public static MisionDeActo Actual { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Actual = null;
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            if (i >= 0 && i + 1 < args.Length) Actual = Libreta.Por(args[i + 1]);
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
            SP.Presentation.GameOutcomeController.OfrecerSiguiente = OfrecerSiguiente;
        }

        // En red la que sigue la elige el anfitrion desde la sala: todos tienen que cambiar juntos.
        public static (string, Action)? OfrecerSiguiente()
        {
            var sigue = Libreta.Siguiente(Actual);
            if (sigue == null || SP.Red.CampanaEnRed.SoyInvitado) return null;   // en red la elige el anfitrion y los demas lo siguen
            return ("SIGUIENTE: " + sigue.Titulo, () => Jugar(sigue));
        }

        public static void Elegir(MisionDeActo m) { Actual = m; if (m != null) SP.Horda.HordaActiva.Elegir(null); }
        public static void Soltar() => Actual = null;
        public static void Jugar(MisionDeActo m) { Elegir(m); SceneLoader.Cargar(m.Mapa); }

        public static bool Hecha(MisionDeActo m) => m != null && ProgresoDeNiveles.EstaCompleto(IdDeProgresoBase + m.Numero);
        // Se abre en orden; cada acto se puede empezar por su primera mision cuando se termino la primera campana del anterior.
        public static bool Abierta(MisionDeActo m)
        {
            if (m == null) return false;
            if (m.Numero == 0 || Hecha(m) || Hecha(Libreta.Por(m.Numero - 1))) return true;
            var acto = m.Campana.Acto;
            if (acto.Campanas[0].Misiones[0] != m) return false;
            var previa = Libreta.Actos[acto.Numero - 2].Campanas[0].Misiones;
            return Hecha(previa[previa.Length - 1]);
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (modo != LoadSceneMode.Single) return;
            if (escena.name == "SC_MainMenu") { Soltar(); return; }
            if (Actual != null && escena.name == Actual.Mapa) Montar(escena, Actual);
        }

        // Apaga la partida que trae el mapa (puestos o bandera) y devuelve su director, de donde salen los prefabs, y sus lugares.
        public static DominioDirector ApagarPartida(Scene escena, out LugaresDeMapa lugares)
        {
            lugares = null;
            DominioDirector viejo = null;
            foreach (var raiz in escena.GetRootGameObjects()) if (viejo == null) viejo = raiz.GetComponentInChildren<DominioDirector>(true);
            if (viejo == null) { Debug.LogError("[Campana] " + escena.name + " no tiene de donde tomar los lugares"); return null; }
            lugares = LugaresDeMapa.De(viejo);
            viejo.enabled = false;
            if (viejo.banderas != null) foreach (var b in viejo.banderas) if (b != null) b.gameObject.SetActive(false);
            return viejo;
        }

        // Cambia el director de la partida por el de la mision sobre la misma escena: toma sus prefabs y sus lugares, y lo apaga antes de su Start.
        public static DirectorDeMision Montar(Scene escena, MisionDeActo m)
        {
            var viejo = ApagarPartida(escena, out var lugares);
            if (viejo == null) return null;
            var go = new GameObject("DirectorDeMision");
            SceneManager.MoveGameObjectToScene(go, escena);
            go.SetActive(false);   // OnEnable y Start corren ya configurado
            var d = go.AddComponent<DirectorDeMision>();
            d.Configurar(m, lugares, viejo.prefabAliado, viejo.prefabEnemigo, viejo.raizEnemigos);
            go.AddComponent<AmbienteDeMision>().Configurar(m.Paisaje, m.Clima);
            go.AddComponent<PobladorDeMision>().Configurar(m, lugares);
            go.SetActive(true);
            GameLog.Line($"[Campana] {m.Id} {m.Titulo} en {m.Mapa} ({m.Clima})");
            return d;
        }
    }

    // Traduce los lugares con nombre de una mision a puntos del mapa.
    public sealed class LugaresDeMapa
    {
        readonly Vector3[] puntos = new Vector3[7];
        public Vector3 En(Lugar l) => puntos[(int)l];

        public LugaresDeMapa(Vector3 baseAliada, Vector3 cerca, Vector3 oeste, Vector3 centro, Vector3 este, Vector3 lejos, Vector3 frente)
        {
            puntos[0] = baseAliada; puntos[1] = cerca; puntos[2] = oeste; puntos[3] = centro; puntos[4] = este; puntos[5] = lejos; puntos[6] = frente;
        }

        public static LugaresDeMapa De(DominioDirector d)
        {
            var propia = d.cuartelAliado.transform.position; var ajena = d.cuartelEnemigo.transform.position;
            if (d is BanderaDirector b)
            {
                Vector3 a = b.baseAliada.position, e = b.baseEnemiga.position, medio = (a + e) * 0.5f, lado = Vector3.Cross(Vector3.up, (e - a).normalized) * b.carril;
                return new LugaresDeMapa(propia, a, medio - lado, medio, medio + lado, e, ajena);
            }
            Vector3 P(int i) => d.banderas[i].Posicion;
            return new LugaresDeMapa(propia, P(ReglasDeDominio.BanderaA), P(ReglasDeDominio.BanderaB), P(ReglasDeDominio.BanderaC), P(ReglasDeDominio.BanderaD), P(ReglasDeDominio.BanderaE), ajena);
        }
    }
}
