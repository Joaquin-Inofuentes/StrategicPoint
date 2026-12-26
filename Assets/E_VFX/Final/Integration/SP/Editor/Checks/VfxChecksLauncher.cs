// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Arrancador de los checks de misión para el Editor con ventana (anexo H SP, 2.2: "un arrancador nuestro que corre
    /// la lista, escribe el resultado y cierra el Editor"). Lo lanza <c>tools\f2sp\correr_checks.ps1</c> a través de
    /// <c>unity_run_sp.ps1 -Modo Ventana</c>:
    /// <code>
    /// -executeMethod DaVinci.VFXFinal.Integration.SP.Checks.VfxChecksLauncher.Correr -vfxchecks g2 [-vfxchecks-minutos 90] [-vfxchecks-gate G3]
    /// </code>
    /// Corre <c>ChecksBugs065.CorrerLista(lista, aislar: true)</c> (cada check en un Play fresco), espera a que la pasada
    /// termine (sobrevive a las recargas de dominio por <c>SessionState</c>), escribe <c>Logs/vfx_checks/resultado.json</c>
    /// y cierra el Editor con el código de <see cref="VfxResultado.Codigo"/> (0 todo OK, 1 alguno falló, 2 cortada) o con
    /// 3 (rechazo: proyecto fuera de <c>D:\Temp\vfx\</c>, sin <c>Grabaciones/AUTO_OFF.txt</c>, lista mal formada o en la
    /// lista negra) o 4 (ya había una pasada corriendo). Nunca invoca <c>CorrerTodos</c>.
    /// </summary>
    public static class VfxChecksLauncher
    {
        public const string ArgumentoLista = "-vfxchecks";
        public const string ArgumentoMinutos = "-vfxchecks-minutos";
        public const string ArgumentoGate = "-vfxchecks-gate";
        public const string RaizPermitida = "D:/Temp/vfx/";
        public const string NombreDelResultado = "resultado.json";

        private const string K = "VFXF.Lanzador.";
        private const double MinutosPorDefecto = 90;

        /// <summary>Punto de entrada de <c>-executeMethod</c>: lee los argumentos, corre y cierra el Editor al terminar.</summary>
        public static void Correr()
        {
            string lista = Argumento(ArgumentoLista) ?? "g2";
            double minutos = MinutosPorDefecto;
            string textoMinutos = Argumento(ArgumentoMinutos);
            if (textoMinutos != null && (!double.TryParse(textoMinutos, NumberStyles.Float, CultureInfo.InvariantCulture, out minutos) || minutos <= 0))
            {
                minutos = MinutosPorDefecto;
            }

            string gate = Argumento(ArgumentoGate);
            SessionState.SetString(VfxModoDeCheck.ClaveGate, string.Equals(gate, "G3", StringComparison.OrdinalIgnoreCase) ? "G3" : "G2");
            Iniciar(lista, minutos, true);
        }

        /// <summary>Lo mismo desde código o desde la consola del Editor, sin cerrarlo al final.</summary>
        public static string CorrerSinCerrar(string lista, double minutos = MinutosPorDefecto) => Iniciar(lista, minutos, false);

        /// <summary>Estado del arrancador: "inactivo" o "corriendo (n checks)".</summary>
        public static string Estado => SessionState.GetBool(K + "activo", false)
            ? "corriendo (" + SessionState.GetString(K + "lista", string.Empty) + ")"
            : "inactivo";

        private static string Iniciar(string texto, double minutos, bool cerrar)
        {
            SessionState.SetBool(K + "cerrar", cerrar);
            SessionState.SetString(K + "inicio", DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture));
            SessionState.SetString(K + "lista", texto ?? string.Empty);

            string datos = Application.dataPath.Replace('\\', '/');
            if (!datos.StartsWith(RaizPermitida, StringComparison.OrdinalIgnoreCase))
            {
                return Rechazar(3, "el proyecto no está bajo " + RaizPermitida + " (" + datos + "): los checks sólo corren en la copia de trabajo");
            }

            if (!File.Exists(Path.Combine(VfxEscena.Proyecto, "Grabaciones", "AUTO_OFF.txt")))
            {
                return Rechazar(3, "falta Grabaciones/AUTO_OFF.txt (apaga GrabadorDePartida; LISTA_NEGRA_F2SP.md)");
            }

            List<string> checks = VfxListaDeChecks.Expandir(texto, out string motivo);
            if (checks == null)
            {
                return Rechazar(3, motivo);
            }

            if (global::SP.EditorTools.ChecksBugs065.Estado == "corriendo")
            {
                return Rechazar(4, "ya hay una pasada de ChecksBugs065 corriendo");
            }

            global::SP.Core.SubidaDeBug.Habilitada = false;   // lista negra: nunca subir filas a la planilla desde la copia
            LimpiarEvidencia(checks);
            string unidos = string.Join(",", checks);
            SessionState.SetString(K + "lista", unidos);
            SessionState.SetString(K + "limite", DateTime.UtcNow.AddMinutes(minutos).Ticks.ToString(CultureInfo.InvariantCulture));
            string r = global::SP.EditorTools.ChecksBugs065.CorrerLista(unidos, true);
            if (!r.StartsWith("EN CURSO", StringComparison.Ordinal))
            {
                return Rechazar(3, "ChecksBugs065.CorrerLista: " + r);
            }

            SessionState.SetBool(K + "activo", true);
            EditorApplication.update -= Vigilar;
            EditorApplication.update += Vigilar;
            Debug.Log("[VFXF checks] corriendo " + checks.Count + " checks: " + unidos);
            return r;
        }

        [InitializeOnLoadMethod]
        private static void Reenganchar()
        {
            if (SessionState.GetBool(K + "activo", false))
            {
                EditorApplication.update -= Vigilar;
                EditorApplication.update += Vigilar;
            }
        }

        private static void Vigilar()
        {
            if (!SessionState.GetBool(K + "activo", false))
            {
                EditorApplication.update -= Vigilar;
                return;
            }

            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            bool cortada = DateTime.UtcNow.Ticks > Ticks(K + "limite");
            string estado = global::SP.EditorTools.ChecksBugs065.Estado;
            if (!cortada)
            {
                if (estado == "corriendo")
                {
                    return;
                }

                if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    return;   // la pasada aislada deja el Editor fuera de Play: se espera a que salga
                }
            }

            EditorApplication.update -= Vigilar;
            SessionState.SetBool(K + "activo", false);
            Terminar(cortada ? "tiempo agotado: la pasada seguía en " + estado : string.Empty, cortada);
        }

        private static void Terminar(string motivo, bool cortada)
        {
            var pedidos = new List<string>(SessionState.GetString(K + "lista", string.Empty).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            List<VfxResultadoEntrada> entradas = VfxResultado.LeerInforme(global::SP.EditorTools.ChecksBugs065.Informe);
            int codigo = VfxResultado.Codigo(pedidos, entradas, cortada);
            Escribir(pedidos, entradas, codigo, motivo);
            Salir(codigo);
        }

        private static string Rechazar(int codigo, string motivo)
        {
            Debug.LogError("[VFXF checks] rechazado: " + motivo);
            var pedidos = new List<string>(SessionState.GetString(K + "lista", string.Empty).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
            Escribir(pedidos, new List<VfxResultadoEntrada>(), codigo, motivo);
            Salir(codigo);
            return "RECHAZADO (" + codigo + "): " + motivo;
        }

        private static void Escribir(List<string> pedidos, List<VfxResultadoEntrada> entradas, int codigo, string motivo)
        {
            try
            {
                Directory.CreateDirectory(VfxEscena.CarpetaDeEvidencia);
                var inicio = new DateTime(Math.Max(0L, Ticks(K + "inicio")), DateTimeKind.Utc);
                string json = VfxResultado.Json(VfxEscena.Proyecto, inicio, DateTime.UtcNow, pedidos, entradas, codigo, motivo,
                    HayEvidencia, Comparaciones());
                File.WriteAllText(Path.Combine(VfxEscena.CarpetaDeEvidencia, NombreDelResultado), json);
            }
            catch (Exception e)
            {
                Debug.LogError("[VFXF checks] no se pudo escribir " + NombreDelResultado + ": " + e.Message);
            }
        }

        private static void Salir(int codigo)
        {
            if (!SessionState.GetBool(K + "cerrar", false))
            {
                return;
            }

            SessionState.SetBool(K + "cerrar", false);
            EditorApplication.Exit(codigo);
        }

        private static bool HayEvidencia(string check) => File.Exists(Path.Combine(VfxEscena.CarpetaDeEvidencia, check + ".json"));

        /// <summary>881a contra 881b: basura media por cuadro con efectos encendidos y apagados (informativo).</summary>
        private static List<KeyValuePair<string, string>> Comparaciones()
        {
            var salida = new List<KeyValuePair<string, string>>();
            double? encendido = Medida("Bug881a", "basuraMediaPorCuadro");
            double? apagado = Medida("Bug881b", "basuraMediaPorCuadro");
            if (encendido.HasValue && apagado.HasValue)
            {
                double diferencia = encendido.Value - apagado.Value;
                salida.Add(new KeyValuePair<string, string>("basuraPorCuadro881aMenos881b",
                    diferencia.ToString("0", CultureInfo.InvariantCulture) + " bytes ("
                    + (diferencia <= VfxCriterios.BasuraPorCuadroTolerada ? "dentro" : "FUERA") + " de la tolerancia de "
                    + VfxCriterios.BasuraPorCuadroTolerada + "; el Editor es indicativo)"));
            }

            return salida;
        }

        private static double? Medida(string check, string nombre)
        {
            try
            {
                string ruta = Path.Combine(VfxEscena.CarpetaDeEvidencia, check + ".json");
                if (!File.Exists(ruta))
                {
                    return null;
                }

                var raiz = VfxMiniJson.Parse(File.ReadAllText(ruta)) as Dictionary<string, object>;
                if (raiz != null && raiz.TryGetValue("medidas", out object m) && m is Dictionary<string, object> medidas
                    && medidas.TryGetValue(nombre, out object v) && v is double d)
                {
                    return d;
                }
            }
            catch (Exception)
            {
                // evidencia rota: la comparación no se informa
            }

            return null;
        }

        private static void LimpiarEvidencia(List<string> checks)
        {
            try
            {
                string carpeta = VfxEscena.CarpetaDeEvidencia;
                Directory.CreateDirectory(carpeta);
                File.Delete(Path.Combine(carpeta, NombreDelResultado));
                foreach (string check in checks)
                {
                    File.Delete(Path.Combine(carpeta, check + ".json"));
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[VFXF checks] no se pudo limpiar la evidencia vieja: " + e.Message);
            }
        }

        private static long Ticks(string clave) =>
            long.TryParse(SessionState.GetString(clave, "0"), NumberStyles.Integer, CultureInfo.InvariantCulture, out long t) ? t : 0L;

        private static string Argumento(string nombre)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
