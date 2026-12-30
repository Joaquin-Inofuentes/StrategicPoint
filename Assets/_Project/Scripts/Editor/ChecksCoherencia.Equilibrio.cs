using System.Collections.Generic;
using UnityEngine;
using SP.Combat;
using SP.Dominio;

namespace SP.EditorTools
{
    // COH-DOM-22..25: equilibrio de los dos mapas de Dominio sobre sus escenas generadas, y el puesto avanzado.
    public static partial class ChecksCoherencia
    {
        static readonly int[] banderaEspejo = { 4, 3, 2, 1, 0 };   // A-E, B-D, C

        [Coherencia("COH-DOM-22")]
        static void DomMismoViajeParaLosDos()
        {
            var fallas = new List<string>();
            foreach (var escena in MedidasDeDominio.Escenas)
            {
                var m = MedidasDeDominio.Abrir(escena);
                for (int i = 0; i < m.Banderas.Length; i++)
                {
                    float a = MedidasDeDominio.Recorrido(m.Cuarteles[0], m.Banderas[i]);
                    float r = MedidasDeDominio.Recorrido(m.Cuarteles[1], m.Banderas[banderaEspejo[i]]);
                    if (a < 0f || r < 0f || Mathf.Abs(a - r) > 0.05f * a + 4f)
                        fallas.Add($"{escena}: aliado a {ReglasDeDominio.Letra(i)} {a:0} m, rival a {ReglasDeDominio.Letra(banderaEspejo[i])} {r:0} m");
                }
            }
            DomExigir(fallas.Count == 0, string.Join("; ", fallas));
        }

        [Coherencia("COH-DOM-23")]
        static void DomCoberturaEnCadaBandera()
        {
            var fallas = new List<string>();
            foreach (var escena in MedidasDeDominio.Escenas)
            {
                var m = MedidasDeDominio.Abrir(escena);
                for (int i = 0; i < m.Banderas.Length; i++)
                {
                    int n = MedidasDeDominio.Coberturas(m.Banderas[i], ReglasDeDominio.RadioDeCaptura);
                    if (n < 2) fallas.Add($"{escena}: {ReglasDeDominio.Letra(i)} tiene {n} coberturas dentro del radio");
                }
            }
            DomExigir(fallas.Count == 0, string.Join("; ", fallas));
        }

        // Desde ningun punto de una bandera se ve una entrega que este a menos de 60 m (sin hostigar la salida).
        [Coherencia("COH-DOM-24")]
        static void DomSalidaProtegida()
        {
            var fallas = new List<string>();
            foreach (var escena in MedidasDeDominio.Escenas)
            {
                var m = MedidasDeDominio.Abrir(escena);
                foreach (var c in new[] { m.Director.cuartelAliado, m.Director.cuartelEnemigo })
                    foreach (var e in c.entregas)
                        for (int i = 0; i < m.Banderas.Length; i++)
                            for (int k = 0; k < 9; k++)
                            {
                                var p = m.Banderas[i] + (k == 8 ? Vector3.zero : Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 6f);
                                if (Vector3.Distance(p, e.position) < 60f && MedidasDeDominio.SeVen(p, e.position))
                                { fallas.Add($"{escena}: {e.name} se ve desde {ReglasDeDominio.Letra(i)}"); k = 9; }
                            }
            }
            DomExigir(fallas.Count == 0, string.Join("; ", fallas));
        }

        // Puesto avanzado: un recluta mandado lejos llega a la bandera propia tranquila; con rival cerca, al cuartel.
        [Coherencia("COH-DOM-25")]
        static void DomPuestoAvanzado()
        {
            var d = DomEscenario();
            try
            {
                var cuartel = d.cuartelAliado.transform.position;
                var lejos = new Vector3(0f, 0f, 90f);
                var avanzada = d.BanderaDe(ReglasDeDominio.BanderaE);
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaE, TeamId.Player);
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Enemy);
                var u = d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero, lejos);
                DomExigir(Vector3.Distance(u.Soldado.transform.position, avanzada.Posicion) < 10f, "no llega a la bandera adelantada");
                u = d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero, Vector3.zero);
                DomExigir(Vector3.Distance(u.Soldado.transform.position, cuartel) < 15f, "un destino cercano no sale del cuartel");
                DomSoldado(d, TeamId.Enemy, avanzada.Posicion + Vector3.right * 12f);
                u = d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero, lejos);
                DomExigir(Vector3.Distance(u.Soldado.transform.position, avanzada.Posicion) > 20f, "aparece en una bandera amenazada");
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaA, null);
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaB, TeamId.Player);
                u = d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero, new Vector3(-90f, 0f, 90f));
                DomExigir(Vector3.Distance(u.Soldado.transform.position, cuartel) < 15f, "el que va ganando tambien usa el puesto avanzado");
            }
            finally { d.Liberar(); }
        }
    }
}
