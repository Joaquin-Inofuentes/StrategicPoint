// VFXFinal · WP-18 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Umbrales de los checks de misión, juntos en un solo lugar. Los que salen del plan citan el anexo; los que son una
    /// decisión de WP-18 lo dicen. El Integrador los ajusta acá si la primera corrida en Unity muestra que alguno no mide
    /// lo que debe (y lo anota en su informe).
    /// </summary>
    public static class VfxCriterios
    {
        // ---- tiempos (segundos reales)

        /// <summary>Humo de la integración encendida (anexo F SP, 4.4: "arrancar la Operación; 30 s").</summary>
        public const float SegundosDeHumo = 30f;

        /// <summary>Combate provocado de G2 (anexo F SP, 8: "60 s de combate provocado").</summary>
        public const float SegundosDeCombateG2 = 60f;

        /// <summary>Combate provocado por objetivo en el recorrido completo (anexo F SP, 4.4, Bug857a).</summary>
        public const float SegundosDeCombatePorObjetivo = 20f;

        /// <summary>Espera tranquila al final, antes de medir la limpieza (WP-18).</summary>
        public const float SegundosDeCola = 6f;

        /// <summary>Asentamiento después de cada salto de objetivo (WP-18).</summary>
        public const float SegundosDeAsiento = 1.5f;

        /// <summary>Tope para que la subida al helicóptero termine en Victoria (Bug406u usa 40 s; WP-18 da 50).</summary>
        public const float SegundosHastaVictoria = 50f;

        /// <summary>Gracia de coherencia tras un cambio de tramo: los cues de cierre caen ahí (WP-18).</summary>
        public const float GraciaDeTramo = 3f;

        // ---- limpieza (anexo F SP, 4.3, punto 2)

        /// <summary>Vistas alquiladas de más, al final de la cola, respecto de la línea de base del check (WP-18).</summary>
        public const int ToleranciaDeVistasAlquiladas = 6;

        /// <summary>G4 (PED-G3-14): cues que NO son cierre que pueden pasar con todos los efectos apagados. Los cierres pasan
        /// a propósito y crecen con la actividad (T-05: 0 arranques y 66 cierres), así que se cuentan aparte.</summary>
        public const int ArranquesToleradosConTodoApagado = 0;

        /// <summary>G4 (PED-G3-14, K1): ventana máxima del estrés; 200 impactos a 177-200 en 10 s dependen del ritmo de
        /// cuadros del Editor. Se piden los mismos 200.</summary>
        public const float SegundosDeEstresMaximo = 20f;

        // ---- materiales (anexo F SP, 4.4, Bug850a)

        /// <summary>Renderers con material VFXF_ en G2 (alcanza con la tabla de prueba).</summary>
        public const int MaterialesIntercambiadosG2 = 1;

        /// <summary>Renderers de vegetación con material de viento en Cuarteles, desde G3.</summary>
        public const int MaterialesIntercambiadosG3 = 1000;

        // ---- cupos del perfil Alto (anexo F SP, 6.2): el Editor corre con el perfil del juego; se toma el más alto

        public const int CupoDeParticulas = 15000;

        public const int CupoDeCalcomanias = 64;

        // ---- estrés (anexo F SP, 4.4, Bug881a)

        public const int ExplosionesDeEstres = 30;

        public const int ImpactosDeEstres = 200;

        public const int BajasDeEstres = 20;

        public const float SegundosDeEstres = 10f;

        /// <summary>Basura media por cuadro (bytes) que 881a puede tener de más contra 881b (efectos apagados). Informativo.</summary>
        public const long BasuraPorCuadroTolerada = 1024;
    }
}
