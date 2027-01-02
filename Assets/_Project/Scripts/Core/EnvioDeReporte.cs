using System;
using System.Text;
using System.Threading.Tasks;
#if UNITY_WEBGL && !UNITY_EDITOR
using UnityEngine.Networking;
#else
using System.Net.Http;
#endif

namespace SP.Core
{
    // El POST de un reporte a la planilla y la respuesta en texto.
    public static class EnvioDeReporte
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // HttpClient no existe en el navegador: al confirmar un reporte colgaba la pagina para siempre.
        // Va como text/plain porque con application/json el navegador pregunta antes (preflight) y Apps Script no contesta eso;
        // el script lee el cuerpo igual.
        public static Task<string> Enviar(string url, string cuerpo)
        {
            var fin = new TaskCompletionSource<string>();
            var pedido = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
            {
                uploadHandler = new UploadHandlerRaw(new UTF8Encoding(false).GetBytes(cuerpo)) { contentType = "text/plain;charset=utf-8" },
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = 240,
            };
            pedido.SendWebRequest().completed += _ =>
            {
                bool ok = pedido.result == UnityWebRequest.Result.Success;
                string dato = ok ? pedido.downloadHandler.text : pedido.error;
                pedido.Dispose();
                if (ok) fin.TrySetResult(dato); else fin.TrySetException(new Exception(dato));
            };
            return fin.Task;
        }
#else
        static HttpClient http;
        // Un solo cliente para todo el juego; AllowAutoRedirect sigue el 302 con el que responde Apps Script.
        static HttpClient Http => http ??= new HttpClient(new HttpClientHandler { AllowAutoRedirect = true }) { Timeout = TimeSpan.FromMinutes(4) };

        // ConfigureAwait(false): la red no toca el hilo del juego.
        public static async Task<string> Enviar(string url, string cuerpo)
        {
            using (var contenido = new StringContent(cuerpo, new UTF8Encoding(false), "application/json"))
            using (var resp = await Http.PostAsync(url, contenido).ConfigureAwait(false))
                return await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
#endif
    }
}
