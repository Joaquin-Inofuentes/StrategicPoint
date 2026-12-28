using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SP.EditorTools
{
    // TOT-REN-*: presupuesto del plan §13 contra la medicion versionada (Docs/FASE_TOTAL/rendimiento_medicion.tsv).
    // La medicion necesita Play y no cabe dentro de una comprobacion; se regenera con MedirEscenas y "-versionar <commit>"
    // (comandos en Docs/FASE_TOTAL/rendimiento.md). La primera linea del archivo dice sobre que commit se midio.
    // TOT-REN-COMPLETA falla si una escena de la build no esta en la medicion.
    public static partial class ChecksCoherencia
    {
        const double PresupuestoP95 = 16.0;
        const double HolguraDeCarga = 1.2;
        static readonly string[] EscenasDeHoy =
            { "tutorial", "gameplay", "operacion", "nivel3", "nivel4", "nivel5", "dominio", "bruma" };

        sealed class FilaDeRendimiento { public double P50, P95, Max, GcMedia, GcNuevos, Recarga; public string Error; }

        static Dictionary<string, FilaDeRendimiento> LeerMedicion()
        {
            var r = new Dictionary<string, FilaDeRendimiento>();
            string ruta = MedirEscenas.Versionada;
            if (!File.Exists(ruta)) return r;
            var filas = File.ReadAllLines(ruta).Where(l => !l.StartsWith("#")).Select(l => l.Split('\t')).ToList();
            if (filas.Count == 0) return r;
            var col = filas[0].ToList();
            double N(string[] f, string nombre) => double.Parse(f[col.IndexOf(nombre)], CultureInfo.InvariantCulture);
            foreach (var f in filas.Skip(1))
            {
                if (f.Length < col.Count) { r[f[0]] = new FilaDeRendimiento { Error = f.Length > 1 ? f[1] : "fila incompleta" }; continue; }
                r[f[0]] = new FilaDeRendimiento { P50 = N(f, "ms_p50"), P95 = N(f, "ms_p95"), Max = N(f, "ms_max"), GcMedia = N(f, "gc_media"), GcNuevos = N(f, "gc_nuevos"), Recarga = N(f, "recarga_ms") };
            }
            return r;
        }

        static string RevisarEscena(string escena, bool sistemaNuevo)
        {
            if (!LeerMedicion().TryGetValue(escena, out var m)) return "no esta en " + MedirEscenas.Versionada;
            if (m.Error != null) return m.Error;
            var fallas = new List<string>();
            if (m.P95 < 0 || m.P95 > PresupuestoP95) fallas.Add(string.Format(CultureInfo.InvariantCulture, "p95 {0:0.00} ms (tope {1:0} ms)", m.P95, PresupuestoP95));
            if (sistemaNuevo && m.GcNuevos > 0)
                fallas.Add(string.Format(CultureInfo.InvariantCulture, "sistemas nuevos piden {0:0} B por cuadro (tope 0; cuadro entero {1:0} B)", m.GcNuevos, m.GcMedia));
            return string.Join("; ", fallas);
        }

        [Coherencia("TOT-REN-TUTORIAL")] public static string Ren_Tutorial() => RevisarEscena("tutorial", false);
        [Coherencia("TOT-REN-GAMEPLAY")] public static string Ren_Gameplay() => RevisarEscena("gameplay", false);
        [Coherencia("TOT-REN-OPERACION")] public static string Ren_Operacion() => RevisarEscena("operacion", false);
        [Coherencia("TOT-REN-NIVEL3")] public static string Ren_Nivel3() => RevisarEscena("nivel3", false);
        [Coherencia("TOT-REN-NIVEL4")] public static string Ren_Nivel4() => RevisarEscena("nivel4", false);
        [Coherencia("TOT-REN-NIVEL5")] public static string Ren_Nivel5() => RevisarEscena("nivel5", false);
        [Coherencia("TOT-REN-DOMINIO")] public static string Ren_Dominio() => RevisarEscena("dominio", false);
        [Coherencia("TOT-REN-BRUMA")] public static string Ren_Bruma() => RevisarEscena("bruma", false);
        [Coherencia("TOT-REN-ZOMBI-N1")] public static string Ren_ZombiN1() => RevisarEscena("zombi_n1", false);
        [Coherencia("TOT-REN-ZOMBI-N2")] public static string Ren_ZombiN2() => RevisarEscena("zombi_n2", false);
        [Coherencia("TOT-REN-ZOMBI-N3")] public static string Ren_ZombiN3() => RevisarEscena("zombi_n3", false);
        [Coherencia("TOT-REN-ZOMBI-N4")] public static string Ren_ZombiN4() => RevisarEscena("zombi_n4", false);
        [Coherencia("TOT-REN-ZOMBI-N5")] public static string Ren_ZombiN5() => RevisarEscena("zombi_n5", false);
        [Coherencia("TOT-REN-ZOMBI-N6")] public static string Ren_ZombiN6() => RevisarEscena("zombi_n6", false);
        [Coherencia("TOT-REN-ZOMBI-N7")] public static string Ren_ZombiN7() => RevisarEscena("zombi_n7", false);
        [Coherencia("TOT-REN-OLAS-ESTACION")] public static string Ren_OlasEstacion() => RevisarEscena("olas_estacion", false);
        [Coherencia("TOT-REN-OLAS-PLAYA")] public static string Ren_OlasPlaya() => RevisarEscena("olas_playa", false);
        [Coherencia("TOT-REN-OLAS-REPRESA")] public static string Ren_OlasRepresa() => RevisarEscena("olas_represa", false);
        [Coherencia("TOT-REN-MOBA")] public static string Ren_Moba() => RevisarEscena("moba", true);
        [Coherencia("TOT-REN-RTS")] public static string Ren_Rts() => RevisarEscena("rts", true);
        [Coherencia("TOT-REN-BANDERA-RIO")] public static string Ren_BanderaRio() => RevisarEscena("bandera_rio", true);
        [Coherencia("TOT-REN-BANDERA-CANTERA")] public static string Ren_BanderaCantera() => RevisarEscena("bandera_cantera", true);
        [Coherencia("TOT-REN-SEC-MOTO")] public static string Ren_SecMoto() => RevisarEscena("secuencia_moto", true);
        [Coherencia("TOT-REN-SEC-LANCHA")] public static string Ren_SecLancha() => RevisarEscena("secuencia_lancha", true);
        [Coherencia("TOT-REN-SEC-ARTILLERO")] public static string Ren_SecArtillero() => RevisarEscena("secuencia_artillero", true);
        [Coherencia("TOT-REN-AMB-VIAS")] public static string Ren_AmbVias() => RevisarEscena("ambiente_vias", true);
        [Coherencia("TOT-REN-AMB-TEMPORAL")] public static string Ren_AmbTemporal() => RevisarEscena("ambiente_temporal", true);
        [Coherencia("TOT-REN-BESTIARIO")] public static string Ren_Bestiario() => RevisarEscena("bestiario", true);

        [Coherencia("TOT-REN-MOBA-TARDE")] public static string Ren_MobaTarde() => RevisarEscena("moba_tarde", true);
        [Coherencia("TOT-REN-HORDA")] public static string Ren_Horda() => RevisarEscena("horda", true);
        [Coherencia("TOT-REN-OLAS-BESTIARIO")] public static string Ren_OlasBestiario() => RevisarEscena("olas_bestiario", true);
        [Coherencia("TOT-REN-MENU")] public static string Ren_Menu() => RevisarEscena("menu", false);
        [Coherencia("TOT-REN-PRUEBA")] public static string Ren_Prueba() => RevisarEscena("prueba", false);
        [Coherencia("TOT-REN-GALERIA-VFX")] public static string Ren_GaleriaVfx() => RevisarEscena("galeria_vfx", true);
        [Coherencia("TOT-REN-OPERACION-CUARTELES")] public static string Ren_Cuarteles() => RevisarEscena("operacion_cuarteles", false);
        [Coherencia("TOT-REN-OPERACION-RUTA")] public static string Ren_Ruta() => RevisarEscena("operacion_ruta", false);
        [Coherencia("TOT-REN-OPERACION-CIUDAD")] public static string Ren_Ciudad() => RevisarEscena("operacion_ciudad", false);

        // Picos de la primera rotura: tres bloques se rompen y se pide el rehorneo del NavMesh en un cuadro fijo. Medido en esta
        // maquina de 4 nucleos: peor cuadro 115-283 ms con el rehorneo en todos los hilos y 26-58 ms con uno. Tope: 100 ms.
        const double TopeDelPeorCuadro = 100.0;

        static string RevisarPico(int nivel)
        {
            string escena = "derrumbe_nivel" + nivel;
            if (!LeerMedicion().TryGetValue(escena, out var m)) return "no esta en " + MedirEscenas.Versionada;
            if (m.Error != null) return m.Error;
            return m.Max <= TopeDelPeorCuadro && m.P95 <= PresupuestoP95 ? ""
                : string.Format(CultureInfo.InvariantCulture, "peor cuadro {0:0} ms (tope {1:0}), p95 {2:0.00} ms (tope {3:0})", m.Max, TopeDelPeorCuadro, m.P95, PresupuestoP95);
        }

        [Coherencia("TOT-REN-PICO-N3")] public static string Ren_PicoN3() => RevisarPico(3);
        [Coherencia("TOT-REN-PICO-N4")] public static string Ren_PicoN4() => RevisarPico(4);
        [Coherencia("TOT-REN-PICO-N5")] public static string Ren_PicoN5() => RevisarPico(5);
        [Coherencia("TOT-REN-PICO-HILOS")]
        public static string Ren_PicoHilos() => SP.Core.NavMeshViva.HilosDeHorneado == 1 ? "" : "el rehorneo del NavMesh vuelve a usar " + SP.Core.NavMeshViva.HilosDeHorneado + " hilos";

        // Ninguna escena de la build queda sin medir. SC_Loading es la unica exceptuada: solo carga la que sigue.
        [Coherencia("TOT-REN-COMPLETA")]
        public static List<string> Ren_Completa()
        {
            var m = LeerMedicion();
            var fallas = new List<string>();
            foreach (var e in UnityEditor.EditorBuildSettings.scenes.Where(x => x.enabled && !x.path.EndsWith("/SC_Loading.unity")))
            {
                var escenario = Escenario.Todos.FirstOrDefault(x => x.Ruta == e.path);
                if (escenario == null) fallas.Add("sin escenario de medicion: " + e.path);
                else if (!m.TryGetValue(escenario.Nombre, out var fila) || fila.Error != null) fallas.Add("sin medir: " + escenario.Nombre);
            }
            return fallas;
        }

        // Plan §13: ninguna escena nueva carga mas de 20 % por encima de la mas lenta de hoy.
        [Coherencia("TOT-REN-CARGA")]
        public static List<string> Ren_Carga()
        {
            var fallas = new List<string>();
            var m = LeerMedicion();
            var viejas = EscenasDeHoy.Where(e => m.ContainsKey(e) && m[e].Error == null).ToList();
            if (viejas.Count < EscenasDeHoy.Length) { fallas.Add("faltan escenas de hoy en la medicion"); return fallas; }
            double tope = viejas.Max(e => m[e].Recarga) * HolguraDeCarga;
            foreach (var kv in m)
                if (kv.Value.Error == null && !EscenasDeHoy.Contains(kv.Key) && kv.Value.Recarga > tope)
                    fallas.Add(string.Format(CultureInfo.InvariantCulture, "{0} carga en {1:0} ms (tope {2:0} ms)", kv.Key, kv.Value.Recarga, tope));
            return fallas;
        }
    }
}
