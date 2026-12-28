using System.Collections.Generic;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Las 32 claves de material compartidas de la sesión (guerra nocturna: tonos apagados, pocos acentos).
    public static class PaletaGeo
    {
        public readonly struct Tono
        {
            public readonly Color Color; public readonly float Suavidad, Metalico, Emision;
            public Tono(float r, float g, float b, float suavidad = 0.2f, float metalico = 0f, float emision = 0f)
            { Color = new Color(r, g, b); Suavidad = suavidad; Metalico = metalico; Emision = emision; }
        }

        public static readonly IReadOnlyDictionary<string, Tono> Tonos = new Dictionary<string, Tono>
        {
            { "hormigon", new Tono(0.46f, 0.45f, 0.42f) }, { "hormigon_oscuro", new Tono(0.29f, 0.29f, 0.29f) },
            { "ladrillo", new Tono(0.45f, 0.24f, 0.18f) }, { "yeso", new Tono(0.62f, 0.58f, 0.50f) },
            { "piedra", new Tono(0.40f, 0.39f, 0.37f) }, { "piedra_oscura", new Tono(0.23f, 0.23f, 0.24f) },
            { "tierra", new Tono(0.45f, 0.36f, 0.25f, 0.1f) }, { "arena", new Tono(0.60f, 0.51f, 0.35f, 0.1f) },
            { "barro", new Tono(0.22f, 0.16f, 0.10f, 0.45f) }, { "asfalto", new Tono(0.13f, 0.13f, 0.14f, 0.25f) },
            { "madera", new Tono(0.42f, 0.29f, 0.17f) }, { "madera_oscura", new Tono(0.24f, 0.16f, 0.10f) },
            { "acero", new Tono(0.31f, 0.33f, 0.36f, 0.45f, 0.5f) }, { "acero_oscuro", new Tono(0.17f, 0.18f, 0.20f, 0.4f, 0.5f) },
            { "metal_claro", new Tono(0.55f, 0.57f, 0.60f, 0.6f, 0.7f) }, { "oxido", new Tono(0.40f, 0.21f, 0.10f, 0.15f, 0.2f) },
            { "pintura_verde", new Tono(0.25f, 0.30f, 0.17f, 0.3f) }, { "pintura_azul", new Tono(0.16f, 0.27f, 0.38f, 0.3f) },
            { "pintura_roja", new Tono(0.52f, 0.14f, 0.11f, 0.3f) }, { "pintura_amarilla", new Tono(0.78f, 0.60f, 0.12f, 0.3f) },
            { "pintura_blanca", new Tono(0.76f, 0.76f, 0.72f, 0.3f) }, { "lona", new Tono(0.34f, 0.33f, 0.22f, 0.08f) },
            { "goma", new Tono(0.06f, 0.06f, 0.07f, 0.15f) }, { "vidrio", new Tono(0.14f, 0.22f, 0.27f, 0.85f, 0.3f) },
            { "hoja", new Tono(0.17f, 0.30f, 0.13f, 0.1f) }, { "hoja_seca", new Tono(0.42f, 0.34f, 0.14f, 0.1f) },
            { "corteza", new Tono(0.27f, 0.20f, 0.14f, 0.05f) }, { "musgo", new Tono(0.23f, 0.33f, 0.16f, 0.05f) },
            { "agua", new Tono(0.12f, 0.22f, 0.28f, 0.92f, 0.1f) }, { "luz_ambar", new Tono(0.95f, 0.68f, 0.20f, 0.8f, 0f, 2.2f) },
            { "luz_cian", new Tono(0.25f, 0.75f, 0.82f, 0.8f, 0f, 2.2f) }, { "luz_roja", new Tono(0.85f, 0.22f, 0.18f, 0.8f, 0f, 2.2f) },
        };
    }
}
