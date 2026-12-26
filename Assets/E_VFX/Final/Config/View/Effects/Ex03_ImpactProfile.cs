// VFXFinal · A6 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Respuesta de un material a una bala (EX-03, efecto 26): nube, fragmentos, chispas y agujero. Uno por
    /// <see cref="SurfaceKind"/> en <see cref="Ex03_ImpactosBalaViewConfig.Profiles"/> (índice = valor del enum). Colores
    /// en rango (sin bloom: <= 1,2) y tamaños pensados para leerse a 5-7 m de cámara.
    /// </summary>
    [Serializable]
    public struct Ex03_ImpactProfile
    {
        [Tooltip("Superficie a la que corresponde (sólo para leer la tabla en el Inspector).")]
        public SurfaceKind Surface;

        [Header("Nube")]
        public Color CloudColor;
        [Min(0)] public int CloudCount;
        [Tooltip("Tamaño mínimo y máximo de cada bocanada (m).")]
        public Vector2 CloudSize;
        [Min(0f)] public float CloudSpeed;

        [Header("Fragmentos (astillas, esquirlas, terrones, gotas)")]
        public Color FragmentColor;
        [Min(0)] public int FragmentCount;
        public Vector2 FragmentSize;
        [Min(0f)] public float FragmentSpeed;
        [Tooltip("Escala de cada fragmento (y = a lo largo de la velocidad: astillas largas > 1).")]
        public Vector3 FragmentScale;

        [Header("Chispas y apertura")]
        [Tooltip("Chispas 0..1 (multiplica SparkCountMax de la config).")]
        [Range(0f, 1f)] public float Sparks01;
        [Tooltip("Apertura del cono alrededor de la normal (grados).")]
        [Range(0f, 170f)] public float SpreadDegrees;

        [Header("Agujero")]
        public bool LeavesHole;
        [Tooltip("Lado del quad del agujero (m): núcleo oscuro, borde astillado y grietas.")]
        [Min(0f)] public float HoleSize;
        [Range(0f, 1f)] public float Cracks01;
        [Tooltip("Color del borde astillado (el material de abajo que queda a la vista).")]
        public Color HoleRimColor;

        /// <summary>true si el perfil no dibuja nada (Flesh: lo hace PS-04).</summary>
        public bool IsEmpty => CloudCount <= 0 && FragmentCount <= 0 && Sparks01 <= 0f && !LeavesHole;

        /// <summary>Tabla por defecto, en el orden del enum <see cref="SurfaceKind"/>.</summary>
        public static Ex03_ImpactProfile[] DefaultTable()
        {
            Array kinds = Enum.GetValues(typeof(SurfaceKind));
            var table = new Ex03_ImpactProfile[kinds.Length];
            for (int i = 0; i < table.Length; i++)
            {
                table[i] = DefaultFor((SurfaceKind)i);
            }

            return table;
        }

        /// <summary>Perfil por defecto de una superficie (anexo A2, ficha 26).</summary>
        public static Ex03_ImpactProfile DefaultFor(SurfaceKind surface)
        {
            switch (surface)
            {
                case SurfaceKind.Dirt:
                    // Terrones y polvareda. Ola 5: polvareda más chica y menos opaca (en el héroe tapaba el panel entero y
                    // sus agujeros: "una nube beige enorme", REV-B §26); agujero de 24 cm.
                    return Make(surface, new Color(0.42f, 0.33f, 0.23f, 0.7f), 18, new Vector2(0.18f, 0.32f), 1.6f,
                        new Color(0.3f, 0.22f, 0.14f, 1f), 14, new Vector2(0.06f, 0.11f), 3.2f, Vector3.one,
                        0f, 60f, true, 0.24f, 0f, new Color(0.24f, 0.18f, 0.11f, 1f));
                case SurfaceKind.Grass:
                    return Make(surface, new Color(0.42f, 0.4f, 0.26f, 0.6f), 12, new Vector2(0.18f, 0.3f), 1.4f,
                        new Color(0.28f, 0.45f, 0.14f, 1f), 16, new Vector2(0.05f, 0.09f), 3f, new Vector3(0.5f, 1.4f, 1f),
                        0f, 60f, true, 0.22f, 0f, new Color(0.26f, 0.2f, 0.12f, 1f));
                case SurfaceKind.Wood:
                    // Astillas marrones, poco polvo, sin chispas.
                    return Make(surface, new Color(0.62f, 0.5f, 0.35f, 0.5f), 6, new Vector2(0.14f, 0.22f), 1.2f,
                        new Color(0.58f, 0.39f, 0.2f, 1f), 18, new Vector2(0.09f, 0.15f), 4f, new Vector3(0.35f, 1.7f, 1f),
                        0f, 55f, true, 0.26f, 0.25f, new Color(0.8f, 0.64f, 0.42f, 1f));
                case SurfaceKind.Concrete:
                    // Mucha nube gris, esquirlas, pocas chispas, agujero con grietas.
                    return Make(surface, new Color(0.64f, 0.64f, 0.62f, 0.85f), 28, new Vector2(0.22f, 0.4f), 1.9f,
                        new Color(0.5f, 0.5f, 0.48f, 1f), 16, new Vector2(0.05f, 0.09f), 4.5f, new Vector3(1f, 0.8f, 1f),
                        0.15f, 60f, true, 0.3f, 1f, new Color(0.8f, 0.8f, 0.78f, 1f));
                case SurfaceKind.Metal:
                    // Muchas chispas, casi sin nube.
                    return Make(surface, new Color(0.52f, 0.52f, 0.54f, 0.35f), 3, new Vector2(0.12f, 0.18f), 1f,
                        new Color(0.35f, 0.35f, 0.37f, 1f), 4, new Vector2(0.04f, 0.07f), 4f, new Vector3(1f, 0.6f, 1f),
                        1f, 70f, true, 0.2f, 0f, new Color(0.78f, 0.78f, 0.82f, 1f));
                case SurfaceKind.Glass:
                    // Esquirlas blancas.
                    return Make(surface, new Color(0.86f, 0.9f, 0.95f, 0.3f), 4, new Vector2(0.12f, 0.2f), 1f,
                        new Color(0.9f, 0.95f, 1f, 0.9f), 22, new Vector2(0.05f, 0.1f), 3.6f, new Vector3(0.6f, 1.3f, 1f),
                        0f, 60f, true, 0.26f, 1f, new Color(0.95f, 0.97f, 1f, 1f));
                case SurfaceKind.Water:
                    // Columna de gotas, sin agujero. Ola 5: era "una bola blanca" (REV-B §26): 12 bocanadas claras al 55 %
                    // que la escala de la nube (x3,2) inflaba hasta casi un metro. Ahora casi todo son gotas: 40 rayas
                    // azuladas estiradas a lo largo de la velocidad (0,4 x 2,4), en un cono de 14°, y un rocío tenue.
                    return Make(surface, new Color(0.8f, 0.88f, 0.95f, 0.28f), 5, new Vector2(0.1f, 0.16f), 1f,
                        new Color(0.82f, 0.9f, 0.98f, 0.95f), 40, new Vector2(0.07f, 0.12f), 4.8f, new Vector3(0.4f, 2.4f, 1f),
                        0f, 14f, false, 0f, 0f, Color.white);
                case SurfaceKind.Snow:
                    return Make(surface, new Color(0.92f, 0.94f, 0.98f, 0.75f), 20, new Vector2(0.2f, 0.36f), 1.6f,
                        new Color(0.95f, 0.96f, 1f, 1f), 10, new Vector2(0.06f, 0.1f), 2.8f, Vector3.one,
                        0f, 60f, true, 0.24f, 0f, new Color(0.78f, 0.84f, 0.92f, 1f));
                default:
                    // Flesh (y cualquier valor nuevo): nada; la sangre es de PS-04.
                    return Make(surface, Color.clear, 0, Vector2.zero, 0f, Color.clear, 0, Vector2.zero, 0f, Vector3.one,
                        0f, 0f, false, 0f, 0f, Color.clear);
            }
        }

        private static Ex03_ImpactProfile Make(SurfaceKind surface, Color cloudColor, int cloudCount, Vector2 cloudSize, float cloudSpeed,
            Color fragmentColor, int fragmentCount, Vector2 fragmentSize, float fragmentSpeed, Vector3 fragmentScale,
            float sparks01, float spreadDegrees, bool leavesHole, float holeSize, float cracks01, Color holeRim)
        {
            return new Ex03_ImpactProfile
            {
                Surface = surface,
                CloudColor = cloudColor,
                CloudCount = cloudCount,
                CloudSize = cloudSize,
                CloudSpeed = cloudSpeed,
                FragmentColor = fragmentColor,
                FragmentCount = fragmentCount,
                FragmentSize = fragmentSize,
                FragmentSpeed = fragmentSpeed,
                FragmentScale = fragmentScale,
                Sparks01 = sparks01,
                SpreadDegrees = spreadDegrees,
                LeavesHole = leavesHole,
                HoleSize = holeSize,
                Cracks01 = cracks01,
                HoleRimColor = holeRim,
            };
        }
    }
}
