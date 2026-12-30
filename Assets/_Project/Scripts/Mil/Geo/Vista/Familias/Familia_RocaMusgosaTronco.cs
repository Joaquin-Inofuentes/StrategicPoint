using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Rocas con raíces, musgo y vegetación. E: tipo (arbol|tocon|caido|helechos|grieta|arco|enredadera|arbusto|pino|seco)
    [FamiliaMil("roca_musgosa_tronco", "rocas")]
    public sealed class Familia_RocaMusgosaTronco : IFamiliaGeo
    {
        const string Madera = "corteza", Musgo = "musgo", Verde = "hoja";

        // Roca apoyada con su casquete de musgo.
        static void Peña(ConstructorGeo c, string mat, Vector3 b, Vector3 radios, int clave, bool conMusgo = true)
        {
            c.Roca(mat, b + Vector3.up * radios.y * 0.5f, radios, clave, 0.24f, new Vector3(0f, clave * 47f, 0f), 0.5f, 2);
            if (conMusgo)
                using (c.Detalle())
                    c.Roca(Musgo, b + Vector3.up * radios.y * 1.22f, new Vector3(radios.x * 0.66f, radios.y * 0.34f, radios.z * 0.66f), clave + 50, 0.34f, default, 0.5f, 1);
        }

        static void Helecho(ConstructorGeo c, Vector3 p, float largo, int clave)
        {
            var r = c.Azar(clave);
            c.Esfera(Musgo, p, Vector3.one * largo * 0.16f, default, 8);
            for (int i = 0; i < 6; i++)
                c.Hoja(Verde, p, largo * r.Azar(0.75f, 1.1f), largo * 0.34f, largo * 0.45f, new Vector3(r.Azar(-55f, -30f), i * 60f + r.Azar(-15f, 15f), 0f), 4);
        }

        static void Mata(ConstructorGeo c, Vector3 p, float radio, int clave) =>
            c.Roca(Verde, p, new Vector3(radio, radio * 0.75f, radio), clave, 0.45f, new Vector3(0f, clave * 31f, 0f), 0.7f, 1);

        // Raíz que baja desde el pie del tronco siguiendo la forma de la piedra.
        static void Raiz(ConstructorGeo c, Vector3 origen, float yaw, float rx, float rz, float grosor)
        {
            var d = G.Eje(Vector3.up, yaw) * Vector3.forward;
            var lado = new Vector3(d.z, 0f, -d.x);
            c.Tubo(Madera, new[] {
                origen,
                new Vector3(d.x * rx * 0.55f, origen.y * 0.96f, d.z * rz * 0.55f) + lado * rx * 0.08f,
                new Vector3(d.x * rx * 0.98f, origen.y * 0.6f, d.z * rz * 0.98f) - lado * rx * 0.06f,
                new Vector3(d.x * rx * 1.08f, origen.y * 0.22f, d.z * rz * 1.08f),
                new Vector3(d.x * rx * 1.35f, 0.02f, d.z * rz * 1.35f) }, grosor, 7, grosor * 0.3f);
        }

        static void Arbol(ConstructorGeo c, Vector3 b, float alto, float grosor, int clave)
        {
            var copa = b + new Vector3(alto * 0.12f, alto, 0f);
            c.Tubo(Madera, new[] { b, b + new Vector3(-alto * 0.04f, alto * 0.35f, 0f), b + new Vector3(alto * 0.07f, alto * 0.7f, 0f), copa }, grosor, 8, grosor * 0.45f);
            c.Tubo(Madera, new[] { b + new Vector3(-alto * 0.02f, alto * 0.45f, 0f), b + new Vector3(-alto * 0.3f, alto * 0.78f, alto * 0.08f) }, grosor * 0.5f, 6, grosor * 0.25f);
            Mata(c, copa, alto * 0.34f, clave);
            Mata(c, b + new Vector3(-alto * 0.3f, alto * 0.8f, alto * 0.08f), alto * 0.23f, clave + 1);
            Mata(c, copa + new Vector3(alto * 0.2f, -alto * 0.14f, -alto * 0.1f), alto * 0.2f, clave + 2);
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "arbol"), piedra = c.Mat("m1", "piedra");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var r = c.Azar(7);

            switch (tipo)
            {
                case "arbol": // árbol que abraza la piedra con sus raíces
                {
                    var radios = new Vector3(a * 0.66f, h * 0.27f, z * 0.66f);
                    Peña(c, piedra, Vector3.zero, radios, 1);
                    var pie = new Vector3(0f, radios.y * 1.45f, 0f);
                    for (int i = 0; i < 6; i++) Raiz(c, pie, i * 60f + 15f, radios.x, radios.z, a * 0.07f);
                    Arbol(c, pie, h * 0.48f, a * 0.14f, 10);
                    c.ColisionCaja(new Vector3(0f, h * 0.2f, 0f), new Vector3(a * 1.2f, h * 0.4f, z * 1.2f));
                    c.ColisionCapsula(new Vector3(0f, h * 0.6f, 0f), a * 0.16f, h * 0.5f);
                    break;
                }
                case "tocon":
                {
                    var radios = new Vector3(a * 0.62f, h * 0.45f, z * 0.62f);
                    Peña(c, piedra, Vector3.zero, radios, 2, false);
                    var pie = new Vector3(0f, radios.y * 1.4f, 0f);
                    for (int i = 0; i < 5; i++) Raiz(c, pie, i * 72f, radios.x, radios.z, a * 0.09f);
                    c.Tronco(Madera, new Vector3(0f, (pie.y + h) * 0.5f, 0f), a * 0.3f, a * 0.24f, h - pie.y + 0.1f, default, 10);
                    c.Cilindro(piedra, new Vector3(0f, h + 0.05f, 0f), a * 0.21f, 0.03f, default, 10);
                    using (c.Detalle()) c.Roca(Musgo, new Vector3(a * 0.2f, pie.y, z * 0.2f), new Vector3(a * 0.34f, h * 0.1f, z * 0.34f), 9, 0.35f, default, 0.5f, 1);
                    Helecho(c, new Vector3(a * 0.8f, 0.05f, -z * 0.3f), a * 0.4f, 12);
                    break;
                }
                case "caido":
                    Peña(c, piedra, new Vector3(-a * 0.62f, 0f, 0f), new Vector3(a * 0.3f, h * 0.6f, z * 0.6f), 3);
                    Peña(c, piedra, new Vector3(a * 0.55f, 0f, -z * 0.15f), new Vector3(a * 0.2f, h * 0.34f, z * 0.45f), 4);
                    c.Tubo(Madera, new[] { new Vector3(-a, h * 0.95f, z * 0.1f), new Vector3(-a * 0.6f, h * 0.86f, 0f), new Vector3(a * 0.2f, h * 0.58f, -z * 0.05f), new Vector3(a, h * 0.16f, z * 0.1f) }, h * 0.17f, 10, h * 0.12f);
                    c.Tubo(Madera, new[] { new Vector3(-a * 0.15f, h * 0.7f, 0f), new Vector3(0f, h * 1.05f, z * 0.45f), new Vector3(a * 0.05f, h * 1.2f, z * 0.8f) }, h * 0.07f, 7, h * 0.03f);
                    using (c.Detalle()) c.Tubo(Musgo, new[] { new Vector3(-a * 0.5f, h * 0.91f, 0f), new Vector3(-a * 0.1f, h * 0.775f, -z * 0.02f), new Vector3(a * 0.2f, h * 0.67f, -z * 0.04f), new Vector3(a * 0.45f, h * 0.53f, -z * 0.02f) }, h * 0.11f, 7, h * 0.07f);
                    Helecho(c, new Vector3(a * 0.05f, 0.05f, z * 0.55f), a * 0.24f, 12);
                    break;
                case "helechos":
                    Peña(c, piedra, Vector3.zero, new Vector3(a * 0.72f, h * 0.68f, z * 0.66f), 5);
                    for (int i = 0; i < 6; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 60f) * Vector3.forward;
                        Helecho(c, new Vector3(d.x * a * 0.74f, 0.06f, d.z * z * 0.74f), a * r.Azar(0.28f, 0.42f), 20 + i);
                    }
                    break;
                case "grieta": // roca partida en dos con árbol en el medio
                    Peña(c, piedra, new Vector3(-a * 0.52f, 0f, 0f), new Vector3(a * 0.46f, h * 0.42f, z), 6);
                    Peña(c, piedra, new Vector3(a * 0.55f, 0f, 0f), new Vector3(a * 0.42f, h * 0.3f, z * 0.85f), 7);
                    Arbol(c, Vector3.zero, h * 0.78f, a * 0.11f, 14);
                    for (int i = 0; i < 3; i++) Raiz(c, new Vector3(0f, h * 0.2f, 0f), i * 120f + 10f, a * 0.3f, z * 0.8f, a * 0.06f);
                    c.ColisionCaja(new Vector3(-a * 0.52f, h * 0.22f, 0f), new Vector3(a * 0.8f, h * 0.44f, z * 1.6f));
                    c.ColisionCaja(new Vector3(a * 0.55f, h * 0.16f, 0f), new Vector3(a * 0.7f, h * 0.32f, z * 1.4f));
                    c.ColisionCapsula(new Vector3(0f, h * 0.4f, 0f), a * 0.12f, h * 0.8f);
                    break;
                case "arco": // raíces gruesas que tienden un puente entre dos piedras
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Peña(c, piedra, new Vector3(s * a * 0.72f, 0f, 0f), new Vector3(a * 0.28f, h * 0.34f, z * 0.8f), s + 9);
                        c.ColisionCaja(new Vector3(s * a * 0.72f, h * 0.25f, 0f), new Vector3(a * 0.5f, h * 0.5f, z * 1.4f));
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        float zz = (i - 1) * z * 0.4f, alto = h * (i == 1 ? 0.95f : 0.74f);
                        c.Tubo(Madera, new[] { new Vector3(-a * 0.96f, 0.03f, zz * 2f), new Vector3(-a * 0.66f, alto * 0.66f, zz), new Vector3(-a * 0.3f, alto * 0.94f, -zz * 0.4f), new Vector3(a * 0.1f, alto, zz * 0.5f),
                            new Vector3(a * 0.45f, alto * 0.88f, -zz * 0.3f), new Vector3(a * 0.7f, alto * 0.6f, zz), new Vector3(a * 0.95f, 0.03f, zz * 1.8f) }, h * 0.07f, 8, h * 0.05f);
                    }
                    Mata(c, new Vector3(-a * 0.3f, h * 0.96f, 0f), h * 0.18f, 15);
                    Mata(c, new Vector3(a * 0.18f, h * 1.02f, 0f), h * 0.13f, 16);
                    using (c.Detalle())
                        for (int i = 0; i < 5; i++)
                            c.Hoja(Verde, new Vector3(-a * 0.35f + i * a * 0.17f, h * 0.94f, z * 0.1f), h * 0.3f, h * 0.1f, h * 0.34f, new Vector3(0f, i * 25f - 40f, 0f), 4);
                    break;
                case "enredadera": // paredón vertical cubierto de enredaderas
                    c.Roca(piedra, new Vector3(0f, h * 0.44f, -z * 0.1f), new Vector3(a, h * 0.56f, z * 0.75f), 8, 0.16f, default, 0.2f, 2);
                    Peña(c, piedra, new Vector3(a * 0.7f, 0f, z * 0.4f), new Vector3(a * 0.28f, h * 0.18f, z * 0.55f), 9);
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -a * 0.66f + i * a * 0.42f, top = h * r.Azar(0.72f, 0.95f);
                        var camino = new[] { new Vector3(x, 0.02f, z * 0.82f), new Vector3(x + a * 0.14f, top * 0.35f, z * 0.72f), new Vector3(x - a * 0.08f, top * 0.68f, z * 0.64f), new Vector3(x + a * 0.06f, top, z * 0.4f) };
                        c.Tubo(Madera, camino, a * 0.035f, 6, a * 0.015f);
                        for (int j = 1; j < 4; j++) Mata(c, camino[j], a * r.Azar(0.1f, 0.16f), 30 + i * 4 + j);
                    }
                    using (c.Detalle()) c.Roca(Musgo, new Vector3(0f, h * 0.91f, -z * 0.2f), new Vector3(a * 0.7f, h * 0.12f, z * 0.45f), 40, 0.3f, default, 0.5f, 1);
                    break;
                case "arbusto": // montón de piedras con arbustos entre ellas
                    Peña(c, piedra, new Vector3(-a * 0.45f, 0f, 0f), new Vector3(a * 0.45f, h * 0.45f, z * 0.6f), 10);
                    Peña(c, piedra, new Vector3(a * 0.5f, 0f, -z * 0.25f), new Vector3(a * 0.38f, h * 0.3f, z * 0.5f), 11);
                    Peña(c, piedra, new Vector3(a * 0.15f, 0f, z * 0.55f), new Vector3(a * 0.25f, h * 0.2f, z * 0.35f), 12);
                    for (int i = 0; i < 5; i++)
                    {
                        var p = new Vector3(a * (-0.05f + 0.17f * (i % 3)), h * 0.18f, z * (i * 0.16f - 0.35f));
                        c.Tubo(Madera, new[] { new Vector3(a * 0.05f, 0f, 0f), p, p + new Vector3((i - 2) * a * 0.1f, h * (0.22f + 0.07f * i), 0f) }, a * 0.035f, 6, a * 0.02f);
                        Mata(c, p + new Vector3((i - 2) * a * 0.1f, h * (0.28f + 0.07f * i), 0f), a * 0.22f, 20 + i);
                    }
                    break;
                case "pino":
                    Peña(c, piedra, Vector3.zero, new Vector3(a * 0.9f, h * 0.18f, z * 0.9f), 13);
                    c.Tronco(Madera, new Vector3(0f, h * 0.4f, 0f), a * 0.13f, a * 0.06f, h * 0.55f, default, 8);
                    for (int i = 0; i < 4; i++)
                        c.Revolucion(Verde, new Vector3(0f, h * (0.38f + 0.14f * i), 0f), new[] { new Vector2(0.01f, h * 0.03f), new Vector2(a * (0.72f - 0.13f * i), 0f), new Vector2(a * (0.26f - 0.04f * i), h * 0.13f), new Vector2(0f, h * 0.2f) }, new Vector3(0f, i * 23f, 0f), 9);
                    for (int i = 0; i < 3; i++) Raiz(c, new Vector3(0f, h * 0.24f, 0f), i * 120f + 40f, a * 0.8f, z * 0.8f, a * 0.06f);
                    c.ColisionCaja(new Vector3(0f, h * 0.12f, 0f), new Vector3(a * 1.6f, h * 0.24f, z * 1.6f));
                    c.ColisionCapsula(new Vector3(0f, h * 0.55f, 0f), a * 0.2f, h * 0.7f);
                    break;
                default: // seco: tronco hueco quebrado junto a una peña
                    Peña(c, piedra, new Vector3(a * 0.45f, 0f, 0f), new Vector3(a * 0.55f, h * 0.24f, z * 0.85f), 14);
                    c.Tronco(Madera, new Vector3(-a * 0.35f, h * 0.36f, 0f), a * 0.3f, a * 0.22f, h * 0.72f, default, 10);
                    for (int i = 0; i < 5; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 72f) * Vector3.forward;
                        var p = new Vector3(-a * 0.35f, h * 0.68f, 0f) + d * a * 0.17f;
                        c.Tubo(Madera, new[] { p, p + d * a * 0.05f + Vector3.up * h * (i == 1 ? 0.32f : r.Azar(0.06f, 0.18f)) }, a * 0.08f, 6, a * 0.01f);
                        c.Tubo(Madera, new[] { new Vector3(-a * 0.35f, h * 0.14f, 0f) + d * a * 0.2f, new Vector3(-a * 0.35f, 0.03f, 0f) + d * a * 0.6f }, a * 0.1f, 6, a * 0.03f);
                    }
                    c.Tubo(Madera, new[] { new Vector3(-a * 0.3f, h * 0.45f, 0f), new Vector3(a * 0.35f, h * 0.66f, z * 0.2f), new Vector3(a * 0.7f, h * 0.84f, z * 0.3f) }, a * 0.09f, 6, a * 0.025f);
                    Helecho(c, new Vector3(a * 0.1f, 0.05f, z * 0.8f), a * 0.34f, 17);
                    break;
            }
        }
    }
}
