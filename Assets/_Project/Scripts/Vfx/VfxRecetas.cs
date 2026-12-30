using SP.Efectos;
using UnityEngine;

namespace SP.Vfx
{
    // La composicion de cada efecto sobre las capas del nucleo. Sin estado propio: todo dato entra por parametro.
    static class VfxRecetas
    {
        static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);
        static Color A(Color c, float a) { c.a = a; return c; }

        static readonly Color Chispa = C(1f, 0.75f, 0.35f), Fuego = C(1f, 0.5f, 0.12f, 0.9f), FuegoClaro = C(1f, 0.8f, 0.3f, 0.9f),
            Humo = C(0.2f, 0.2f, 0.22f, 0.55f), Agua = C(0.7f, 0.84f, 0.92f, 0.8f), Nieve = C(0.95f, 0.97f, 1f, 0.9f), Toxico = C(0.45f, 0.75f, 0.2f, 0.7f),
            Electrico = C(0.45f, 0.75f, 1f), Hielo = C(0.65f, 0.9f, 1f, 0.9f), Sangre = C(0.45f, 0.03f, 0.03f, 0.9f), Vida = C(0.4f, 0.95f, 0.45f);

        // ---------- impactos ----------

        public static void Impacto(VfxNucleo n, SuperficieVfx s, Vector3 p, Vector3 normal, float e)
        {
            switch (s)
            {
                case SuperficieVfx.Metal:
                    Chorro(n, Capa.Chispa, p, normal, 14, 4f, 11f, 0.9f, 0.04f * e, 0.35f, Chispa);
                    n.Emitir(Capa.Brillo, p, Vector3.zero, 0.5f * e, 0.08f, C(1f, 0.85f, 0.55f, 0.7f));
                    break;
                case SuperficieVfx.Concreto:
                    Chorro(n, Capa.Esquirla, p, normal, 9, 2f, 5f, 0.8f, 0.09f * e, 0.6f, C(0.62f, 0.6f, 0.56f));
                    Chorro(n, Capa.Polvo, p, normal, 5, 0.4f, 1.6f, 0.6f, 0.35f * e, 0.8f, C(0.68f, 0.66f, 0.62f, 0.6f));
                    Chorro(n, Capa.Chispa, p, normal, 3, 3f, 6f, 0.8f, 0.025f * e, 0.2f, Chispa);
                    break;
                case SuperficieVfx.Madera:
                    Chorro(n, Capa.Esquirla, p, normal, 12, 2f, 6f, 0.9f, 0.13f * e, 0.7f, C(0.55f, 0.36f, 0.18f));
                    Chorro(n, Capa.Polvo, p, normal, 3, 0.3f, 1f, 0.5f, 0.25f * e, 0.6f, C(0.55f, 0.42f, 0.28f, 0.5f));
                    break;
                case SuperficieVfx.Vidrio:
                    Chorro(n, Capa.Esquirla, p, normal, 14, 2f, 6f, 1f, 0.08f * e, 0.7f, C(0.75f, 0.92f, 0.95f, 0.75f));
                    Chorro(n, Capa.Estrella, p, normal, 4, 1f, 3f, 1f, 0.18f * e, 0.3f, C(0.8f, 0.95f, 1f, 0.8f));
                    break;
                case SuperficieVfx.Arena:
                    Chorro(n, Capa.Gota, p, Vector3.up, 16, 1.5f, 4.5f, 0.5f, 0.05f * e, 0.5f, C(0.82f, 0.68f, 0.42f));
                    Chorro(n, Capa.Polvo, p, normal, 6, 0.4f, 1.4f, 0.8f, 0.4f * e, 0.9f, C(0.8f, 0.68f, 0.45f, 0.55f));
                    break;
                case SuperficieVfx.Nieve:
                    Chorro(n, Capa.Copo, p, normal, 12, 1f, 3.5f, 0.9f, 0.1f * e, 0.8f, Nieve);
                    Chorro(n, Capa.Polvo, p, normal, 5, 0.3f, 1.2f, 0.8f, 0.4f * e, 0.8f, A(Nieve, 0.6f));
                    break;
                case SuperficieVfx.Agua:
                    Chorro(n, Capa.Gota, p, Vector3.up, 18, 2f, 6f, 0.35f, 0.06f * e, 0.55f, Agua);
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.1f * e, 1.1f * e, 0.8f, A(Agua, 0.6f));
                    break;
                case SuperficieVfx.Carne:
                    // Corto y discreto: informa el golpe sin ser truculento.
                    Chorro(n, Capa.Gota, p, normal, 9, 1f, 3.5f, 0.8f, 0.045f * e, 0.4f, Sangre);
                    n.Emitir(Capa.Polvo, p, normal * 0.5f, 0.3f * e, 0.35f, C(0.4f, 0.05f, 0.05f, 0.5f));
                    break;
                case SuperficieVfx.Vegetacion:
                    Chorro(n, Capa.Hoja, p, normal, 10, 1f, 3.5f, 1f, 0.16f * e, 1.1f, C(0.35f, 0.55f, 0.18f));
                    break;
                case SuperficieVfx.Energia:
                    Chorro(n, Capa.Chispa, p, normal, 12, 3f, 8f, 1f, 0.04f * e, 0.3f, Electrico);
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.1f * e, 0.8f * e, 0.25f, A(Electrico, 0.7f));
                    n.Emitir(Capa.Brillo, p, Vector3.zero, 0.7f * e, 0.12f, A(Electrico, 0.6f));
                    break;
                default:
                    Chorro(n, Capa.Esquirla, p, normal, 7, 2f, 5f, 0.6f, 0.09f * e, 0.6f, C(0.36f, 0.26f, 0.16f));
                    Chorro(n, Capa.Polvo, p, normal, 6, 0.5f, 2f, 0.5f, 0.4f * e, 0.9f, C(0.5f, 0.4f, 0.28f, 0.6f));
                    break;
            }
        }

        static void Chorro(VfxNucleo n, Capa capa, Vector3 p, Vector3 normal, int cuantas, float v0, float v1, float abanico, float tamano, float vida, Color color)
        {
            for (int i = 0; i < cuantas; i++)
            {
                var dir = (normal + n.EnEsfera() * abanico).normalized;
                n.Emitir(capa, p + dir * 0.03f, dir * n.Entre(v0, v1), tamano * n.Entre(0.7f, 1.3f), vida * n.Entre(0.6f, 1.2f), color);
            }
        }

        public static void Caida(VfxNucleo n, Vector3 p, float e)
        {
            Corona(n, Capa.Polvo, p, 0.55f * e, 7, 1.1f, 0.35f, 0.42f * e, 0.9f, C(0.62f, 0.54f, 0.42f, 0.55f));   // bajo y en aro: que se vea quien cae
            Chorro(n, Capa.Esquirla, p + Vector3.up * 0.3f, Vector3.up, 4, 1f, 2.5f, 1f, 0.07f * e, 0.6f, C(0.3f, 0.24f, 0.18f));
        }

        public static void Humareda(VfxNucleo n, Vector3 p, bool fuego)
        {
            for (int i = 0; i < 3; i++) n.Emitir(Capa.Humo, p + n.EnEsfera() * 0.6f, Vector3.up * n.Entre(0.8f, 1.6f), n.Entre(0.6f, 1.1f), n.Entre(1.2f, 2f), Humo);
            if (fuego) for (int i = 0; i < 4; i++) n.Emitir(Capa.Fuego, p + n.EnEsfera() * 0.5f, Vector3.up * n.Entre(0.5f, 1.4f), n.Entre(0.4f, 0.8f), n.Entre(0.3f, 0.6f), Color.Lerp(Fuego, FuegoClaro, n.Entre(0f, 1f)));
        }

        // ---------- explosiones ----------

        public static void Explosion(VfxNucleo n, ExplosionVfx tipo, Vector3 p, float e)
        {
            var centro = p + Vector3.up * (0.95f * e);
            var sobre = p + Vector3.up * (0.75f * e);   // nubes grandes: despegadas del piso para que no se corten
            switch (tipo)
            {
                case ExplosionVfx.Chica: Bola(n, centro, e * 0.6f, 8, 6); Restos(n, p, e, 10, C(0.3f, 0.24f, 0.18f)); break;
                case ExplosionVfx.Media: Bola(n, centro, e, 16, 12); Restos(n, p, e, 20, C(0.3f, 0.24f, 0.18f)); n.Figurar(Forma.Anillo, p, Vector3.forward, 0.5f, 4.5f * e, 0.4f, C(1f, 0.85f, 0.6f, 0.35f)); break;
                case ExplosionVfx.Grande:
                    Bola(n, centro, e * 1.6f, 30, 24); Restos(n, p, e * 1.4f, 34, C(0.28f, 0.22f, 0.17f));
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 1f, 8f * e, 0.55f, C(1f, 0.85f, 0.6f, 0.35f));
                    for (int i = 0; i < 14; i++) n.Emitir(Capa.Humo, p + Vector3.up * ((1f + i * 0.25f) * e), Vector3.up * n.Entre(0.6f, 1.6f) + n.EnEsfera() * 0.3f, e * n.Entre(0.9f, 1.5f), n.Entre(1.8f, 3f), Humo);
                    break;
                case ExplosionVfx.Vehiculo:
                    Bola(n, centro, e * 1.4f, 26, 22); Restos(n, p, e * 1.3f, 24, C(0.12f, 0.12f, 0.13f));
                    Chorro(n, Capa.Chispa, centro, Vector3.up, 40, 6f, 15f, 1f, 0.07f * e, 0.9f, Chispa);
                    for (int i = 0; i < 6; i++) n.Trazar(centro, centro + (Vector3.up * n.Entre(0.5f, 1.5f) + n.EnEsfera()) * 2.2f * e, C(1f, 0.6f, 0.2f, 0.8f), 0.12f * e, 0.25f);
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 1f, 6f * e, 0.5f, C(1f, 0.7f, 0.4f, 0.4f));
                    break;
                case ExplosionVfx.Agua:
                    Chorro(n, Capa.Gota, p, Vector3.up, 80, 4f, 13f, 0.3f, 0.14f * e, 1.2f, Agua);
                    Chorro(n, Capa.Polvo, sobre, Vector3.up, 16, 1f, 5f, 0.4f, 1.1f * e, 1.1f, A(Agua, 0.55f));
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.5f, 5f * e, 1.3f, A(Agua, 0.7f));
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.2f, 3f * e, 1.6f, A(Agua, 0.5f));
                    break;
                case ExplosionVfx.Arena:
                    Chorro(n, Capa.Polvo, sobre, Vector3.up, 24, 1.5f, 6f, 0.8f, 1.2f * e, 1.8f, C(0.8f, 0.66f, 0.42f, 0.7f));
                    Chorro(n, Capa.Gota, p, Vector3.up, 50, 3f, 9f, 0.7f, 0.08f * e, 1f, C(0.82f, 0.68f, 0.42f));
                    n.Emitir(Capa.Fuego, centro, Vector3.up, 1.4f * e, 0.35f, Fuego);
                    break;
                case ExplosionVfx.Nieve:
                    Chorro(n, Capa.Polvo, sobre, Vector3.up, 20, 1f, 5f, 0.9f, 1.1f * e, 1.6f, A(Nieve, 0.75f));
                    Chorro(n, Capa.Copo, p, Vector3.up, 45, 2f, 8f, 0.8f, 0.16f * e, 1.5f, Nieve);
                    n.Emitir(Capa.Fuego, centro, Vector3.up, 1.1f * e, 0.3f, Fuego);
                    break;
                case ExplosionVfx.Electrica:
                    for (int i = 0; i < 9; i++) { var d = n.EnEsfera(); d.y = Mathf.Abs(d.y) * 0.6f; n.Trazar(centro, centro + d.normalized * 3f * e, Electrico, 0.09f, 0.35f, 0.35f * e); }
                    Chorro(n, Capa.Chispa, centro, Vector3.up, 26, 4f, 10f, 1.2f, 0.05f * e, 0.5f, Electrico);
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.3f, 4f * e, 0.35f, A(Electrico, 0.8f));
                    n.Emitir(Capa.Brillo, centro, Vector3.zero, 2f * e, 0.15f, A(Electrico, 0.6f));
                    n.Alumbrar(centro, Electrico, 3f, 9f * e, 0.3f);
                    break;
                case ExplosionVfx.Toxica:
                    Chorro(n, Capa.Humo, sobre, Vector3.up, 20, 0.5f, 2.5f, 1.4f, 1.1f * e, 2.2f, A(Toxico, 0.55f));
                    Chorro(n, Capa.Burbuja, p, Vector3.up, 20, 1f, 4f, 0.9f, 0.18f * e, 1.2f, C(0.65f, 0.95f, 0.3f, 0.9f));
                    n.Figurar(Forma.Disco, p, Vector3.forward, 0.4f, 2.6f * e, 2f, A(Toxico, 0.45f));
                    break;
                case ExplosionVfx.Hielo:
                    Chorro(n, Capa.Esquirla, centro, Vector3.up, 34, 3f, 9f, 1.2f, 0.18f * e, 0.9f, Hielo);
                    Chorro(n, Capa.Copo, centro, Vector3.up, 24, 1f, 4f, 1.2f, 0.2f * e, 1.2f, Nieve);
                    n.Figurar(Forma.Disco, p, Vector3.forward, 0.3f, 3f * e, 2.2f, A(Hielo, 0.5f));
                    break;
            }
        }

        static void Bola(VfxNucleo n, Vector3 c, float e, int fuego, int humo)
        {
            for (int i = 0; i < fuego; i++)
            {
                var d = n.EnEsfera(); d.y = Mathf.Abs(d.y);
                n.Emitir(Capa.Fuego, c + d * (0.4f * e), d * n.Entre(1f, 3.5f) * e, e * n.Entre(0.6f, 1.3f), n.Entre(0.25f, 0.55f), Color.Lerp(Fuego, FuegoClaro, n.Entre(0f, 1f)));
            }
            for (int i = 0; i < humo; i++)
            {
                var d = n.EnEsfera(); d.y = Mathf.Abs(d.y);
                n.Emitir(Capa.Humo, c + d * (0.8f * e), d * n.Entre(0.4f, 2f) * e + Vector3.up * 0.6f, e * n.Entre(0.7f, 1.3f), n.Entre(1.2f, 2.4f), A(Humo, n.Entre(0.35f, 0.6f)));
            }
            // Fogonazo corto y con tope: informa sin cegar.
            n.Emitir(Capa.Brillo, c, Vector3.zero, Mathf.Min(2.2f * e, 3.5f), 0.1f, C(1f, 0.8f, 0.45f, 0.55f));
            n.Alumbrar(c, FuegoClaro, 3.5f, 7f * e, 0.3f);
        }

        static void Restos(VfxNucleo n, Vector3 p, float e, int cuantos, Color color)
        {
            Chorro(n, Capa.Esquirla, p + Vector3.up * 0.2f, Vector3.up, cuantos, 4f, 10f * Mathf.Sqrt(e), 0.9f, 0.16f * e, 1.1f, color);
            Chorro(n, Capa.Chispa, p + Vector3.up * 0.3f, Vector3.up, cuantos / 2, 5f, 11f, 1.1f, 0.05f, 0.6f, Chispa);
            for (int i = 0; i < cuantos / 2; i++)
            {
                var d = n.EnEsfera(); d.y = 0f;
                n.Emitir(Capa.Polvo, p + d * (0.6f * e) + Vector3.up * (0.75f * e), d.normalized * n.Entre(1.5f, 3.5f) * e + Vector3.up * 0.5f, 0.9f * e, n.Entre(0.7f, 1.3f), C(0.52f, 0.43f, 0.32f, 0.5f));
            }
        }

        // ---------- habilidades ----------

        public static void Habilidad(VfxNucleo n, HabilidadVfx h, Vector3 p, float radio, Color color)
        {
            switch (h)
            {
                case HabilidadVfx.OndaDeChoque:
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.3f, radio, 0.5f, A(color, 0.85f));
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.1f, radio * 0.65f, 0.65f, A(color, 0.5f));
                    Corona(n, Capa.Polvo, p, radio * 0.3f, 24, radio * 2f, 0.2f, 0.7f, 0.7f, C(0.55f, 0.48f, 0.38f, 0.55f));
                    break;
                case HabilidadVfx.CuracionEnArea:
                    n.Figurar(Forma.Disco, p, Vector3.forward, radio * 0.7f, radio, 1.4f, A(Vida, 0.35f));
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.2f, radio, 0.8f, A(Vida, 0.9f));
                    for (int i = 0; i < 24; i++)
                    {
                        var d = n.EnEsfera(); d.y = 0f;
                        n.Emitir(Capa.Cruz, p + d * radio * 0.85f + Vector3.up * n.Entre(0.1f, 0.6f), Vector3.up * n.Entre(0.8f, 1.8f), n.Entre(0.18f, 0.32f), n.Entre(0.9f, 1.4f), Vida);
                    }
                    break;
                case HabilidadVfx.Teletransporte:
                    n.Figurar(Forma.Anillo, p, Vector3.forward, radio, 0.1f, 0.5f, A(color, 0.9f));
                    for (int i = 0; i < 36; i++)
                    {
                        float a = i / 36f * Mathf.PI * 6f;
                        var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radio * 0.45f;
                        n.Emitir(Capa.Estrella, p + d + Vector3.up * (i * 0.07f), new Vector3(-d.z, 1.6f, d.x), 0.28f, 0.45f + i * 0.015f, color);
                    }
                    n.Trazar(p, p + Vector3.up * 5f, A(color, 0.7f), 0.5f, 0.35f);
                    n.Alumbrar(p, color, 2.5f, 6f, 0.4f);
                    break;
                case HabilidadVfx.SubirDeNivel:
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.2f, radio, 0.9f, A(color, 0.9f));
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i / 8f * Mathf.PI * 2f;
                        var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radio * 0.5f;
                        n.Trazar(p + d, p + d + Vector3.up * n.Entre(2f, 3f), A(color, 0.7f), 0.07f, 0.8f);
                        n.Emitir(Capa.Estrella, p + d, Vector3.up * 2.4f, 0.4f, 1f, color);
                    }
                    n.Escribir(p + Vector3.up * 2.4f, "NIVEL +1", color, 1.4f, 1.6f);
                    break;
                case HabilidadVfx.Invocacion:
                    n.Figurar(Forma.Disco, p, Vector3.forward, 0.2f, radio, 1.6f, A(color, 0.45f), 60f, 4f, true);
                    n.Figurar(Forma.Anillo, p, Vector3.forward, radio * 1.4f, radio * 0.5f, 1.2f, A(color, 0.8f));
                    Corona(n, Capa.Humo, p, radio * 0.7f, 16, -0.6f, 1.2f, 0.9f, 1.4f, A(color * 0.4f, 0.55f));
                    Corona(n, Capa.Estrella, p, radio * 0.9f, 20, -0.8f, 2.2f, 0.25f, 1f, color);
                    break;
                case HabilidadVfx.GolpeSuelo:
                    n.Figurar(Forma.Disco, p, Vector3.forward, 0.3f, radio, 0.6f, A(color, 0.4f));
                    Corona(n, Capa.Esquirla, p, radio * 0.5f, 30, 2f, 4.5f, 0.2f, 0.8f, C(0.42f, 0.32f, 0.22f));
                    Corona(n, Capa.Polvo, p, radio * 0.6f, 20, 1.5f, 0.5f, 1f, 1.1f, C(0.55f, 0.46f, 0.34f, 0.6f));
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i / 7f * Mathf.PI * 2f + n.Entre(-0.3f, 0.3f);
                        n.Trazar(p + Vector3.up * 0.08f, p + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radio + Vector3.up * 0.08f, A(color, 0.8f), 0.12f, 0.7f, 0f);
                    }
                    break;
                case HabilidadVfx.ExplosionArcana:
                    n.Figurar(Forma.Cupula, p, Vector3.forward, 0.3f, radio, 0.45f, A(color, 0.55f));
                    n.Figurar(Forma.Anillo, p, Vector3.forward, 0.3f, radio * 1.1f, 0.5f, A(color, 0.9f));
                    for (int i = 0; i < 40; i++) { var d = n.EnEsfera(); d.y = Mathf.Abs(d.y); n.Emitir(Capa.Estrella, p + Vector3.up * 0.5f, d * radio * 2f, n.Entre(0.15f, 0.4f), n.Entre(0.3f, 0.6f), color); }
                    n.Alumbrar(p, color, 3f, radio * 2f, 0.35f);
                    break;
                case HabilidadVfx.Grito:
                    for (int i = 0; i < 3; i++) n.Figurar(Forma.Anillo, p + Vector3.up * (0.3f + i * 0.45f), Vector3.forward, 0.2f, radio * (1f - i * 0.2f), 0.4f + i * 0.15f, A(color, 0.6f));
                    break;
                case HabilidadVfx.CapturaDePunto:
                    n.Figurar(Forma.Anillo, p, Vector3.forward, radio, radio, 1.5f, A(color, 0.9f), 60f, 4f, true);
                    n.Figurar(Forma.Disco, p, Vector3.forward, 0.2f, radio, 1.5f, A(color, 0.3f));
                    Corona(n, Capa.Estrella, p, radio, 32, 0f, 2.2f, 0.25f, 1.2f, color);
                    break;
                case HabilidadVfx.DisparoDeTorre:
                    n.Emitir(Capa.Brillo, p, Vector3.zero, 1.2f, 0.12f, A(color, 0.6f));
                    Chorro(n, Capa.Chispa, p, Vector3.up, 8, 2f, 5f, 1.3f, 0.05f, 0.25f, color);
                    n.Alumbrar(p, color, 2f, 5f, 0.15f);
                    break;
            }
        }

        static void Corona(VfxNucleo n, Capa capa, Vector3 p, float radio, int cuantas, float hacia, float arriba, float tamano, float vida, Color color)
        {
            for (int i = 0; i < cuantas; i++)
            {
                float a = (i + n.Entre(0f, 0.7f)) / cuantas * Mathf.PI * 2f;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                float alto = capa == Capa.Polvo || capa == Capa.Humo ? 0.15f + tamano * 0.8f : 0.15f;
                n.Emitir(capa, p + d * radio + Vector3.up * alto, d * hacia + Vector3.up * arriba * n.Entre(0.6f, 1.4f), tamano * n.Entre(0.7f, 1.3f), vida * n.Entre(0.7f, 1.2f), color);
            }
        }

        // ---------- estados ----------

        public static float RitmoDe(EstadoVfx e)
        {
            switch (e)
            {
                case EstadoVfx.Quemado: return 26f;
                case EstadoVfx.Congelado: return 14f;
                case EstadoVfx.Envenenado: return 12f;
                case EstadoVfx.Aturdido: return 14f;
                case EstadoVfx.Electrificado: return 9f;
                case EstadoVfx.Curando: return 7f;
                case EstadoVfx.Sangrando: return 8f;
                case EstadoVfx.Lentificado: return 10f;
                case EstadoVfx.Escudo: return 1.5f;
                case EstadoVfx.Invulnerable: return 3f;
                case EstadoVfx.Marcado: return 1.2f;
                case EstadoVfx.Silenciado: return 6f;
                default: return 14f;
            }
        }

        // p es la base de la unidad (pies); alto su altura. n veces por segundo segun RitmoDe.
        public static void Estado(VfxNucleo n, EstadoVfx estado, Vector3 p, float alto, float e, float fase, int cuantas, Transform sigue)
        {
            if (cuantas <= 0 || !n.EnRango(p)) return;
            float r = 0.35f * e;
            for (int i = 0; i < cuantas; i++)
            {
                var d = n.EnEsfera(); d.y = 0f; d *= r;
                var cuerpo = p + d + Vector3.up * n.Entre(0.1f, alto * 0.85f);
                switch (estado)
                {
                    case EstadoVfx.Quemado:
                        n.Emitir(i % 5 == 4 ? Capa.Humo : Capa.Fuego, cuerpo, Vector3.up * n.Entre(0.6f, 1.4f), n.Entre(0.16f, 0.34f) * e, n.Entre(0.3f, 0.6f), i % 5 == 4 ? A(Humo, 0.4f) : Color.Lerp(Fuego, FuegoClaro, n.Entre(0f, 1f)));
                        break;
                    case EstadoVfx.Congelado: n.Emitir(Capa.Copo, cuerpo + d * 0.6f, Vector3.down * 0.25f, n.Entre(0.1f, 0.2f) * e, 0.9f, Hielo); break;
                    case EstadoVfx.Envenenado: n.Emitir(Capa.Burbuja, cuerpo, Vector3.up * n.Entre(0.3f, 0.9f), n.Entre(0.1f, 0.22f) * e, 0.9f, C(0.6f, 0.95f, 0.25f, 0.95f)); break;
                    case EstadoVfx.Aturdido:
                    {
                        // Tres estrellas girando sobre la cabeza.
                        float a = fase * 4f + (i % 3) * 2.094f;
                        n.Emitir(Capa.Estrella, p + new Vector3(Mathf.Cos(a) * r, alto + 0.25f, Mathf.Sin(a) * r), Vector3.zero, 0.28f * e, 0.18f, C(1f, 0.9f, 0.3f));
                        break;
                    }
                    case EstadoVfx.Electrificado:
                        n.Trazar(cuerpo, p + n.EnEsfera() * r * 1.4f + Vector3.up * n.Entre(0.2f, alto), Electrico, 0.035f, 0.14f, 0.12f);
                        n.Emitir(Capa.Chispa, cuerpo, n.EnEsfera() * 3f, 0.03f, 0.2f, Electrico);
                        break;
                    case EstadoVfx.Curando: n.Emitir(Capa.Cruz, cuerpo + d, Vector3.up * 0.9f, n.Entre(0.14f, 0.24f) * e, 0.8f, Vida); break;
                    case EstadoVfx.Escudo: n.Figurar(Forma.Cupula, p, Vector3.forward, alto * 0.75f, alto * 0.75f, 0.9f, C(0.35f, 0.75f, 1f, 0.4f), 60f, 4f, false, sigue); break;
                    case EstadoVfx.Invulnerable: n.Figurar(Forma.Cupula, p, Vector3.forward, alto * 0.7f, alto * 0.75f, 0.5f, C(1f, 0.85f, 0.35f, 0.45f), 60f, 4f, true, sigue); break;
                    case EstadoVfx.Potenciado: n.Emitir(Capa.Chispa, p + d.normalized * r * 1.3f + Vector3.up * 0.1f, Vector3.up * n.Entre(2f, 3.5f), 0.04f * e, 0.5f, C(1f, 0.8f, 0.2f)); break;
                    case EstadoVfx.Sangrando: n.Emitir(Capa.Gota, cuerpo, Vector3.down * 0.3f, 0.045f * e, 0.5f, Sangre); break;
                    case EstadoVfx.Lentificado: n.Emitir(Capa.Polvo, p + d * 1.4f + Vector3.up * 0.15f, Vector3.zero, 0.35f * e, 0.8f, C(0.35f, 0.55f, 0.85f, 0.5f)); break;
                    case EstadoVfx.Marcado:
                        n.Figurar(Forma.Anillo, p, Vector3.forward, r * 4f, r * 1.8f, 0.8f, C(1f, 0.25f, 0.2f, 0.85f), 60f, 4f, false, sigue);
                        n.Emitir(Capa.Estrella, p + Vector3.up * (alto + 0.4f), Vector3.zero, 0.35f * e, 0.7f, C(1f, 0.25f, 0.2f));
                        break;
                    case EstadoVfx.Enfurecido: n.Emitir(Capa.Fuego, cuerpo + d * 0.7f, Vector3.up * 1.2f, 0.16f * e, 0.35f, C(0.85f, 0.1f, 0.08f, 0.75f)); break;
                    case EstadoVfx.Silenciado:
                    {
                        float a = fase * 3f + i * 3.14f;
                        n.Emitir(Capa.Burbuja, p + new Vector3(Mathf.Cos(a) * r * 0.6f, alto + 0.2f, Mathf.Sin(a) * r * 0.6f), Vector3.zero, 0.2f * e, 0.35f, C(0.75f, 0.45f, 0.95f, 0.95f));
                        break;
                    }
                }
            }
        }

        // ---------- estelas ----------

        public static void Estela(VfxNucleo n, EstelaVfx t, Vector3 p, Vector3 vel, float e)
        {
            var ruido = n.EnEsfera() * 0.25f;
            var lado = Vector3.Cross(Vector3.up, vel).normalized;
            switch (t)
            {
                case EstelaVfx.Cohete:
                    n.Emitir(Capa.Fuego, p, ruido, 0.3f * e, 0.14f, FuegoClaro);
                    n.Emitir(Capa.Humo, p, ruido + Vector3.up * 0.2f, 0.35f * e, 1.1f, C(0.6f, 0.58f, 0.55f, 0.45f));
                    break;
                case EstelaVfx.Humo: n.Emitir(Capa.Humo, p, ruido + Vector3.up * 0.5f, 0.5f * e, 1.6f, Humo); break;
                case EstelaVfx.Fuego:
                    n.Emitir(Capa.Fuego, p + ruido * 0.5f, Vector3.up * 0.6f, 0.45f * e, 0.35f, Fuego);
                    if (n.Entre(0f, 1f) < 0.25f) n.Emitir(Capa.Chispa, p, n.EnEsfera() * 2f, 0.04f, 0.4f, Chispa);
                    break;
                case EstelaVfx.Polvo: n.Emitir(Capa.Polvo, p + lado * n.Entre(-0.8f, 0.8f) * e, ruido + Vector3.up * 0.3f, 0.7f * e, 1.3f, C(0.58f, 0.49f, 0.36f, 0.45f)); break;
                case EstelaVfx.Nieve:
                    n.Emitir(Capa.Polvo, p + lado * n.Entre(-0.8f, 0.8f) * e, ruido + Vector3.up * 0.5f, 0.6f * e, 1.1f, A(Nieve, 0.55f));
                    n.Emitir(Capa.Copo, p, ruido * 4f + Vector3.up, 0.1f, 0.8f, Nieve);
                    break;
                case EstelaVfx.Agua:
                    // Estela de lancha: dos abanicos de espuma a los costados.
                    float s = n.Entre(0f, 1f) < 0.5f ? -1f : 1f;
                    n.Emitir(Capa.Gota, p + lado * s * 0.8f * e, lado * s * n.Entre(1f, 3f) + Vector3.up * n.Entre(1f, 2.5f), 0.08f * e, 0.6f, Agua);
                    n.Emitir(Capa.Polvo, p + lado * s * 0.6f * e, lado * s * 0.8f, 0.5f * e, 1.2f, C(0.85f, 0.92f, 0.95f, 0.4f));
                    break;
                case EstelaVfx.Chispas: n.Emitir(Capa.Chispa, p, n.EnEsfera() * 3f + Vector3.up, 0.05f * e, 0.45f, Chispa); break;
                case EstelaVfx.Energia:
                    n.Emitir(Capa.Brillo, p, Vector3.zero, 0.4f * e, 0.25f, A(Electrico, 0.55f));
                    n.Emitir(Capa.Estrella, p + ruido, ruido, 0.18f * e, 0.4f, Electrico);
                    break;
                case EstelaVfx.Toxica: n.Emitir(Capa.Humo, p, ruido, 0.4f * e, 1f, A(Toxico, 0.4f)); break;
            }
        }

        // ---------- ambiente ----------

        public static float RitmoDe(AmbienteVfx t, Vector3 tamano)
        {
            float area = Mathf.Min(tamano.x * tamano.z, 1600f) / 100f;   // por cada 100 m2
            switch (t)
            {
                case AmbienteVfx.Lluvia: return 220f * area;
                case AmbienteVfx.Nieve: return 110f * area;
                case AmbienteVfx.Arena: return 100f * area;
                case AmbienteVfx.Luciernagas: return 14f * area;
                case AmbienteVfx.NieblaBaja: return 12f * area;
                case AmbienteVfx.Burbujas: return 10f * area;
                default: return 40f * area;
            }
        }

        public static void Ambiente(VfxNucleo n, AmbienteVfx t, Vector3 c, Vector3 tam)
        {
            var p = c + new Vector3(n.Entre(-0.5f, 0.5f) * tam.x, n.Entre(-0.5f, 0.5f) * tam.y, n.Entre(-0.5f, 0.5f) * tam.z);
            var piso = new Vector3(p.x, c.y - tam.y * 0.5f, p.z);
            var techo = new Vector3(p.x, c.y + tam.y * 0.5f, p.z);
            switch (t)
            {
                case AmbienteVfx.Nieve: n.Emitir(Capa.Copo, p, new Vector3(n.Entre(-0.4f, 0.4f), -n.Entre(0.6f, 1.3f), n.Entre(-0.4f, 0.4f)), n.Entre(0.08f, 0.16f), 4f, Nieve); break;
                case AmbienteVfx.Lluvia: n.Emitir(Capa.Gota, techo, new Vector3(0.5f, -n.Entre(11f, 14f), 0f), 0.04f, Mathf.Max(0.2f, tam.y / 13f), C(0.65f, 0.75f, 0.85f, 0.45f)); break;
                case AmbienteVfx.Ceniza: n.Emitir(Capa.Copo, p, new Vector3(n.Entre(-0.5f, 0.5f), -n.Entre(0.1f, 0.4f), n.Entre(-0.5f, 0.5f)), n.Entre(0.07f, 0.13f), 5f, C(0.5f, 0.48f, 0.46f, 0.85f)); break;
                case AmbienteVfx.Hojas: n.Emitir(Capa.Hoja, p, new Vector3(n.Entre(0.4f, 1.6f), -n.Entre(0.2f, 0.6f), n.Entre(-0.5f, 0.5f)), n.Entre(0.2f, 0.34f), 4f, Color.Lerp(C(0.75f, 0.45f, 0.12f), C(0.4f, 0.55f, 0.18f), n.Entre(0f, 1f))); break;
                case AmbienteVfx.Luciernagas: n.Emitir(Capa.Brillo, p, n.EnEsfera() * 0.4f, n.Entre(0.13f, 0.22f), n.Entre(1.5f, 3f), C(0.85f, 1f, 0.35f, 0.7f)); break;
                case AmbienteVfx.PolvoEnSuspension: n.Emitir(Capa.Copo, p, n.EnEsfera() * 0.15f, n.Entre(0.05f, 0.09f), 4f, C(0.85f, 0.78f, 0.62f, 0.6f)); break;
                case AmbienteVfx.Brasas: n.Emitir(Capa.Chispa, piso, new Vector3(n.Entre(-0.5f, 0.5f), n.Entre(1.5f, 3f), n.Entre(-0.5f, 0.5f)), 0.035f, n.Entre(1f, 2f), Color.Lerp(Fuego, FuegoClaro, n.Entre(0f, 1f))); break;
                case AmbienteVfx.NieblaBaja: n.Emitir(Capa.Polvo, piso + Vector3.up * 0.3f, new Vector3(n.Entre(-0.3f, 0.3f), 0f, n.Entre(-0.3f, 0.3f)), n.Entre(1.2f, 2.2f), 6f, C(0.7f, 0.74f, 0.78f, 0.2f)); break;
                case AmbienteVfx.Burbujas: n.Emitir(Capa.Burbuja, piso, Vector3.up * n.Entre(0.2f, 0.6f), n.Entre(0.06f, 0.16f), 2.5f, C(0.75f, 0.9f, 1f, 0.8f)); break;
                case AmbienteVfx.Arena: n.Emitir(Capa.Gota, p, new Vector3(n.Entre(5f, 8f), -n.Entre(0f, 0.6f), n.Entre(-0.5f, 0.5f)), 0.03f, 1.2f, C(0.85f, 0.72f, 0.48f, 0.55f)); break;
                case AmbienteVfx.Polen: n.Emitir(Capa.Copo, p, n.EnEsfera() * 0.25f + Vector3.up * 0.1f, n.Entre(0.04f, 0.07f), 4f, C(1f, 0.92f, 0.5f, 0.8f)); break;
            }
        }
    }
}
