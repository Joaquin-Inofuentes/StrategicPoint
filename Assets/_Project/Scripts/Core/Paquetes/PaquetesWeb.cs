using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace SP.Core
{
    // Version web: el arranque trae solo el menu. Los niveles, las voces, la musica y las ayudas son archivos aparte:
    //  - los "de fondo" (sonidos) empiezan a bajar apenas esta el menu, de a uno;
    //  - los de un nivel, en su pantalla de carga (LoadingScreenController espera a Lista).
    // RecursosCache los busca aca cuando Resources no los tiene. Fuera de la web no hay indice y todo esto no hace nada.
    public static class PaquetesWeb
    {
        sealed class Bajada { public UnityWebRequest pedido; public AssetBundle paquete; public bool lista, pedida; public float avance; }

        const float EsperaEntreIntentos = 2f;
        static readonly Dictionary<string, Bajada> bajadas = new Dictionary<string, Bajada>();
        static IndiceDePaquetes indice;
        static bool leido;
        static Anfitrion anfitrion;
        sealed class Anfitrion : MonoBehaviour { }

        public static bool Activo => indice != null;
        public static bool SinRed { get; private set; }   // el ultimo intento fallo; se sigue reintentando
        static string Carpeta => Application.streamingAssetsPath + "/paquetes/";

#if UNITY_WEBGL && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            if (anfitrion != null) return;
            var go = new GameObject("PaquetesWeb") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(go);
            anfitrion = go.AddComponent<Anfitrion>();
            anfitrion.StartCoroutine(Fondo());
        }
#else
        static void Arrancar() { leido = true; }
#endif

        static IEnumerator Fondo()
        {
            while (!leido)
            {
                using (var p = UnityWebRequest.Get(Carpeta + "indice.json"))
                {
                    yield return p.SendWebRequest();
                    if (p.result == UnityWebRequest.Result.Success) { indice = JsonUtility.FromJson<IndiceDePaquetes>(p.downloadHandler.text); leido = true; }
                    else if (p.responseCode == 404) leido = true;   // build armado sin paquetes: esta todo en el arranque
                    else SinRed = true;
                }
                if (!leido) yield return new WaitForSecondsRealtime(EsperaEntreIntentos);
            }
            if (indice == null) yield break;
            foreach (var p in indice.paquetes) if (p.deFondo) yield return Bajar(p);
        }

        static IEnumerator Bajar(IndiceDePaquetes.Paquete p)
        {
            if (!bajadas.TryGetValue(p.nombre, out var b)) bajadas[p.nombre] = b = new Bajada();
            if (b.pedida) { while (!b.lista && b.pedida) yield return null; yield break; }
            b.pedida = true;
            while (b.paquete == null)
            {
                using (b.pedido = UnityWebRequestAssetBundle.GetAssetBundle(Carpeta + p.archivo))
                {
                    var op = b.pedido.SendWebRequest();
                    while (!op.isDone) { b.avance = b.pedido.downloadProgress; yield return null; }
                    if (b.pedido.result == UnityWebRequest.Result.Success) b.paquete = DownloadHandlerAssetBundle.GetContent(b.pedido);
                    else Debug.LogWarning("[PaquetesWeb] " + p.nombre + ": " + b.pedido.error);
                }
                b.pedido = null;
                SinRed = b.paquete == null;
                if (b.paquete == null) yield return new WaitForSecondsRealtime(EsperaEntreIntentos);
            }
            b.avance = 1f; b.lista = true;
            if (p.nombre == "comun") RecursosCache.Precargar();   // al arrancar no estaba
            GameLog.Line("Paquete listo: " + p.nombre + " (" + p.bytes / 1024 + " KB)");
        }

        // Pide lo que el nivel necesita y suelta lo de los otros niveles. Se puede llamar en cada cuadro.
        public static bool Lista(string escena)
        {
            bajado = 1f;
            if (!leido) { bajado = 0f; if (anfitrion == null) Arrancar(); return leido; }
            var n = indice?.De(escena);
            if (n == null) return true;
            long total = 0; double llego = 0; bool todo = true;
            foreach (var nombre in n.paquetes)
            {
                var p = indice.Por(nombre);
                if (!bajadas.TryGetValue(nombre, out var b) || !b.pedida) { anfitrion.StartCoroutine(Bajar(p)); b = bajadas[nombre]; }
                total += p.bytes; llego += p.bytes * (double)b.avance; todo &= b.lista;
            }
            bajado = total > 0 ? (float)(llego / total) : 1f;
            if (todo) SoltarOtros(n);
            return todo;
        }

        const float ParteDeLaBajada = 0.7f;   // cuanto de la barra de carga es bajar; el resto es armar la escena
        static float bajado;

        // Avance de la pantalla de carga. armado: 0 a 1, o negativo si la escena todavia no empezo.
        public static float Avance(float armado) => !Activo ? Mathf.Max(0f, armado) : armado < 0f ? bajado * ParteDeLaBajada : Mathf.Lerp(ParteDeLaBajada, 1f, armado);

        static void SoltarOtros(IndiceDePaquetes.Nivel actual)
        {
            foreach (var n in indice.niveles)
                foreach (var nombre in n.paquetes)
                {
                    if (actual.paquetes.Contains(nombre) || indice.Por(nombre).deFondo) continue;
                    if (!bajadas.TryGetValue(nombre, out var b) || !b.lista) continue;
                    b.paquete.Unload(false);
                    bajadas.Remove(nombre);
                }
        }

        public static T Buscar<T>(string ruta) where T : UnityEngine.Object
        {
            var b = Abierto(ruta);
            return b != null ? b.LoadAsset<T>(ruta) : null;
        }

        public static T[] BuscarTodos<T>(string carpeta) where T : UnityEngine.Object
        {
            var b = Abierto(carpeta + "/");
            if (b == null) return Array.Empty<T>();
            var r = new List<T>();
            string raiz = carpeta.ToLowerInvariant() + "/";
            foreach (var nombre in b.GetAllAssetNames())
                if (nombre.StartsWith(raiz, StringComparison.Ordinal)) { var o = b.LoadAsset<T>(nombre); if (o != null) r.Add(o); }
            return r.ToArray();
        }

        static AssetBundle Abierto(string ruta)
        {
            var p = indice?.DelRecurso(ruta);
            return p != null && bajadas.TryGetValue(p.nombre, out var b) && b.lista ? b.paquete : null;
        }

        // El recurso existe pero su archivo todavia esta bajando: el que pregunta no tiene que recordar el "no hay".
        public static bool EnCamino(string ruta) => Application.platform == RuntimePlatform.WebGLPlayer && (!leido || (indice?.DelRecurso(ruta) != null && Abierto(ruta) == null));
    }
}
