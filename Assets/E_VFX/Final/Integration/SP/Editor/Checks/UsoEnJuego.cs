// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Lo que pide <c>Seeds/Shared/uso_en_juego.json</c> (WP-10; lo completa WP-25): por efecto, en qué tramos aparece,
    /// en cuáles es obligatorio en su check de misión y cuántas veces como mínimo. Sin dependencias de Unity.
    /// </summary>
    public sealed class UsoEnJuego
    {
        /// <summary>Ruta relativa a la carpeta del proyecto (la que contiene <c>Assets</c>).</summary>
        public const string RutaRelativa = "Assets/E_VFX/Final/Seeds/Shared/uso_en_juego.json";

        private readonly Dictionary<int, UsoEnJuegoEfecto> _porNumero = new Dictionary<int, UsoEnJuegoEfecto>();

        private UsoEnJuego()
        {
        }

        /// <summary>Efectos leídos, por número.</summary>
        public IReadOnlyDictionary<int, UsoEnJuegoEfecto> PorNumero => _porNumero;

        /// <summary>Lee el texto del JSON. Lanza <see cref="FormatException"/> si no tiene la forma esperada.</summary>
        public static UsoEnJuego Leer(string json)
        {
            var raiz = VfxMiniJson.Parse(json) as Dictionary<string, object>;
            if (raiz == null || !raiz.TryGetValue("effects", out object e) || !(e is List<object> lista))
            {
                throw new FormatException("uso_en_juego.json: falta la lista \"effects\".");
            }

            var uso = new UsoEnJuego();
            foreach (object item in lista)
            {
                if (!(item is Dictionary<string, object> d))
                {
                    throw new FormatException("uso_en_juego.json: un efecto no es un objeto.");
                }

                var efecto = new UsoEnJuegoEfecto(
                    (int)Numero(d, "number"),
                    Texto(d, "code"),
                    Texto(d, "priority"),
                    Tramos(d, "segments"),
                    Tramos(d, "requiredIn"),
                    (int)Numero(d, "minFires"));
                if (uso._porNumero.ContainsKey(efecto.Numero))
                {
                    throw new FormatException("uso_en_juego.json: el efecto " + efecto.Numero + " está repetido.");
                }

                uso._porNumero.Add(efecto.Numero, efecto);
            }

            return uso;
        }

        /// <summary>El efecto con ese número, o null.</summary>
        public UsoEnJuegoEfecto Buscar(int numero) => _porNumero.TryGetValue(numero, out UsoEnJuegoEfecto e) ? e : null;

        /// <summary>Convierte "Bosque", "Ruta" o "Ciudad" (sin distinguir mayúsculas).</summary>
        public static bool TryTramo(string nombre, out VfxTramo tramo)
        {
            foreach (VfxTramo t in new[] { VfxTramo.Bosque, VfxTramo.Ruta, VfxTramo.Ciudad })
            {
                if (string.Equals(nombre, t.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    tramo = t;
                    return true;
                }
            }

            tramo = VfxTramo.Ninguno;
            return false;
        }

        private static double Numero(Dictionary<string, object> d, string clave)
        {
            if (d.TryGetValue(clave, out object v) && v is double n)
            {
                return n;
            }

            throw new FormatException("uso_en_juego.json: falta el número \"" + clave + "\".");
        }

        private static string Texto(Dictionary<string, object> d, string clave)
        {
            if (d.TryGetValue(clave, out object v) && v is string s)
            {
                return s;
            }

            throw new FormatException("uso_en_juego.json: falta el texto \"" + clave + "\".");
        }

        private static VfxTramo[] Tramos(Dictionary<string, object> d, string clave)
        {
            if (!d.TryGetValue(clave, out object v) || !(v is List<object> lista))
            {
                throw new FormatException("uso_en_juego.json: falta la lista \"" + clave + "\".");
            }

            var tramos = new List<VfxTramo>();
            foreach (object item in lista)
            {
                if (!(item is string s) || !TryTramo(s, out VfxTramo t))
                {
                    throw new FormatException("uso_en_juego.json: tramo desconocido en \"" + clave + "\": " + item);
                }

                tramos.Add(t);
            }

            return tramos.ToArray();
        }
    }
}
