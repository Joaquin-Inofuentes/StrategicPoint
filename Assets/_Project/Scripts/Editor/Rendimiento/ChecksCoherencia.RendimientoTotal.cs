using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SP.EditorTools
{
    // TOT-REN-*: presupuesto del plan §13 contra la ULTIMA medicion (MedirEscenas, sin dibujar, 600 cuadros).
    // La medicion necesita Play y no cabe dentro de una comprobacion: primero se corre
    //   XVFB=1 unity_cola.sh rend -executeMethod SP.EditorTools.MedirEscenas.Correr     (deja Logs/rendimiento/resumen.tsv)
    // y despues -coh TOT-REN. Sin medicion, fallan: no se da por bueno lo que no se midio.
    public static partial class ChecksCoherencia
    {
        const double PresupuestoP95 = 16.0;
        const double HolguraDeCarga = 1.2;
        static readonly string[] EscenasDeHoy =
            { "tutorial", "gameplay", "operacion", "nivel3", "nivel4", "nivel5", "dominio", "bruma" };

        sealed class Medida { public double P95, GcMedia, GcNuevos, Recarga; public string Error; }

        static Dictionary<string, Medida> LeerMedicion()
        {
            var r = new Dictionary<string, Medida>();
            string ruta = Path.Combine("Logs/rendimiento", MedirEscenas.Resumen);
            if (!File.Exists(ruta)) return r;
            var filas = File.ReadAllLines(ruta).Select(l => l.Split('\t')).ToList();
            if (filas.Count == 0) return r;
            var col = filas[0].ToList();
            double N(string[] f, string nombre) => double.Parse(f[col.IndexOf(nombre)], CultureInfo.InvariantCulture);
            foreach (var f in filas.Skip(1))
            {
                if (f.Length < col.Count) { r[f[0]] = new Medida { Error = f.Length > 1 ? f[1] : "fila incompleta" }; continue; }
                r[f[0]] = new Medida { P95 = N(f, "ms_p95"), GcMedia = N(f, "gc_media"), GcNuevos = N(f, "gc_nuevos"), Recarga = N(f, "recarga_ms") };
            }
            return r;
        }

        static string RevisarEscena(string escena, bool sistemaNuevo)
        {
            if (!LeerMedicion().TryGetValue(escena, out var m)) return "sin medicion (correr MedirEscenas antes)";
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
