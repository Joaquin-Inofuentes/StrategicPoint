using UnityEngine;
using SP.Combat;
using SP.Efectos;
using SP.Mensajeria;

namespace SP.Presentation
{
    public enum FormaDeTrazadora { Barra, Aguja, Gota, Punteada, Cometa, Bloque }
    public enum FormaDeFogonazo { Lengua, Estrella, Abanico, Lanza, Disco, Trifido }
    public enum FormaDeImpacto { Chispas, Astillas, Nube, Penacho, Mata, Columna, Salpicon }
    public enum TipoDeExplosion { Canon, Granada, Cohete, Demolicion, Barril }

    public struct EstiloDeTrazadora
    {
        public FormaDeTrazadora Forma;
        public Color Color, ColorDeHalo;
        public float Grosor, Largo;      // multiplos de la escala de reposo del proyectil
        public float Halo;               // metros; 0 = sin halo
        public string SpriteDeHalo;
    }

    public struct EstiloDeFogonazo
    {
        public FormaDeFogonazo Forma;
        public Color Color;
        public float Tamano, Segundos;
        public int Chispas;
    }

    public struct EstiloDeImpacto
    {
        public FormaDeImpacto Forma;
        public string Sprite;
        public Color Color;
        public float TamanoInicial, TamanoFinal, Segundos, Subida, Dispersion;
        public int Piezas;
    }

    public struct EstiloDeExplosion
    {
        public Color Fuego, Llama, Humo, Tierra;
        public float EscalaDeFuego, SegundosDeFuego, SubidaDeHumo, SegundosDeHumo, AbanicoDeHumo, VelocidadDeTierra, AlturaDeTierra, SegundosDeTierra;
        public int Humos, Terrones, Chispas;
        public string SpriteDeTierra;
        public bool Destello, Anillo;
    }

    // Variantes de los efectos de combate: cambian forma, color y duracion (no solo el tamano) segun el arma, el bando,
    // la superficie y el tipo de explosivo. Son tablas puras: el dibujo lo hacen Projectile, CubeFxReactor y SpriteFx.
    // El bando se lee siempre igual: el jugador en colores frios, el enemigo en calidos.
    public static class EstiloDeFuego
    {
        static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        public static EstiloDeTrazadora Trazadora(WeaponKind arma, TeamId bando)
        {
            bool enemigo = bando == TeamId.Enemy;
            var e = new EstiloDeTrazadora { Grosor = 1f, Largo = 1f, SpriteDeHalo = "flare_01" };
            switch (arma)
            {
                case WeaponKind.Pistol: e.Forma = FormaDeTrazadora.Gota; e.Grosor = 0.8f; e.Largo = 0.35f; e.Color = enemigo ? C(1f, 0.55f, 0.2f) : C(0.72f, 0.9f, 1f); break;
                case WeaponKind.Smg: e.Forma = FormaDeTrazadora.Punteada; e.Grosor = 0.75f; e.Largo = 0.7f; e.Color = enemigo ? C(1f, 0.72f, 0.08f) : C(0.15f, 1f, 0.7f); break;
                case WeaponKind.Heavy: e.Forma = FormaDeTrazadora.Cometa; e.Grosor = 1.6f; e.Largo = 1.5f; e.Halo = 0.7f; e.Color = enemigo ? C(0.95f, 0.04f, 0.18f) : C(0.15f, 0.45f, 1f); break;
                case WeaponKind.Rocket: e.Forma = FormaDeTrazadora.Bloque; e.Grosor = 2.4f; e.Largo = 0.9f; e.Halo = 1.8f; e.SpriteDeHalo = "smoke_02"; e.Color = enemigo ? C(1f, 0.3f, 0.02f) : C(0.55f, 0.75f, 0.45f); break;
                case WeaponKind.Shotgun: e.Forma = FormaDeTrazadora.Gota; e.Grosor = 0.6f; e.Largo = 0.2f; e.Color = enemigo ? C(1f, 0.82f, 0.45f) : C(0.85f, 1f, 0.95f); break;
                case WeaponKind.Sniper: e.Forma = FormaDeTrazadora.Aguja; e.Grosor = 0.45f; e.Largo = 3f; e.Halo = 0.9f; e.SpriteDeHalo = "star_01"; e.Color = enemigo ? C(1f, 0.25f, 0.75f) : C(0.82f, 0.72f, 1f); break;
                case WeaponKind.Minigun: e.Forma = FormaDeTrazadora.Aguja; e.Grosor = 0.9f; e.Largo = 2.2f; e.Halo = 0.45f; e.SpriteDeHalo = "spark_01"; e.Color = enemigo ? C(1f, 0.92f, 0.15f) : C(0.45f, 0.35f, 1f); break;
                default: e.Forma = FormaDeTrazadora.Barra; e.Color = enemigo ? Projectile.ColorDeTrazadoraEnemiga : Projectile.ColorDeTrazadoraAliada; break;
            }
            e.ColorDeHalo = new Color(e.Color.r, e.Color.g, e.Color.b, 0.9f);
            return e;
        }

        public static EstiloDeFogonazo Fogonazo(WeaponKind arma, TeamId bando)
        {
            var e = new EstiloDeFogonazo { Forma = FormaDeFogonazo.Lengua, Tamano = 0.45f, Segundos = 0.08f, Color = C(1f, 0.82f, 0.4f) };
            switch (arma)
            {
                case WeaponKind.Pistol: e.Forma = FormaDeFogonazo.Disco; e.Tamano = 0.28f; e.Segundos = 0.05f; e.Color = C(1f, 0.93f, 0.7f); break;
                case WeaponKind.Smg: e.Forma = FormaDeFogonazo.Estrella; e.Tamano = 0.4f; e.Segundos = 0.05f; e.Color = C(1f, 0.72f, 0.2f); e.Chispas = 1; break;
                case WeaponKind.Heavy: e.Forma = FormaDeFogonazo.Trifido; e.Tamano = 0.8f; e.Segundos = 0.12f; e.Color = C(1f, 0.55f, 0.15f); e.Chispas = 3; break;
                case WeaponKind.Rocket: e.Forma = FormaDeFogonazo.Abanico; e.Tamano = 1.1f; e.Segundos = 0.28f; e.Color = C(1f, 0.45f, 0.1f); e.Chispas = 4; break;
                case WeaponKind.Shotgun: e.Forma = FormaDeFogonazo.Abanico; e.Tamano = 0.75f; e.Segundos = 0.1f; e.Color = C(1f, 0.65f, 0.3f); e.Chispas = 6; break;
                case WeaponKind.Sniper: e.Forma = FormaDeFogonazo.Lanza; e.Tamano = 0.9f; e.Segundos = 0.16f; e.Color = C(0.95f, 0.95f, 1f); e.Chispas = 2; break;
                case WeaponKind.Minigun: e.Forma = FormaDeFogonazo.Trifido; e.Tamano = 0.65f; e.Segundos = 0.04f; e.Color = C(1f, 0.9f, 0.35f); e.Chispas = 2; break;
            }
            // El enemigo tira mas rojo; el jugador, mas blanco azulado. La forma la pone el arma.
            e.Color = Color.Lerp(e.Color, bando == TeamId.Enemy ? C(1f, 0.25f, 0.08f) : C(0.75f, 0.9f, 1f), 0.35f);
            return e;
        }

        // Calibre: cuanto pega el arma sobre la superficie.
        public static float Calibre(WeaponKind arma) =>
            arma == WeaponKind.Heavy || arma == WeaponKind.Sniper ? 1.7f : arma == WeaponKind.Minigun ? 1.25f
            : arma == WeaponKind.Pistol || arma == WeaponKind.Shotgun ? 0.6f : arma == WeaponKind.Smg ? 0.8f : 1f;

        public static EstiloDeImpacto Impacto(SuperficieDeCampo superficie, WeaponKind arma = WeaponKind.Rifle)
        {
            EstiloDeImpacto e;
            switch (superficie)
            {
                case SuperficieDeCampo.Metal: e = I(FormaDeImpacto.Chispas, "spark_01", C(1f, 0.85f, 0.35f), 0.35f, 0.06f, 0.18f, 0f, 7f, 5); break;
                case SuperficieDeCampo.Madera: e = I(FormaDeImpacto.Astillas, "scratch_01", C(0.62f, 0.42f, 0.2f), 0.22f, 0.3f, 0.45f, 0.4f, 3.5f, 4); break;
                case SuperficieDeCampo.Hormigon: e = I(FormaDeImpacto.Nube, "smoke_01", C(0.72f, 0.72f, 0.7f, 0.75f), 0.25f, 1f, 0.9f, 0.35f, 0.6f, 2); break;
                case SuperficieDeCampo.Asfalto: e = I(FormaDeImpacto.Nube, "smoke_04", C(0.3f, 0.3f, 0.32f, 0.8f), 0.2f, 0.7f, 0.65f, 0.3f, 1.2f, 3); break;
                case SuperficieDeCampo.Pasto: e = I(FormaDeImpacto.Mata, "dirt_02", C(0.36f, 0.55f, 0.18f), 0.25f, 0.55f, 0.55f, 1.6f, 2.2f, 3); break;
                case SuperficieDeCampo.Barro: e = I(FormaDeImpacto.Salpicon, "dirt_03", C(0.27f, 0.19f, 0.11f), 0.3f, 0.6f, 0.5f, 2.2f, 1.6f, 3); break;
                case SuperficieDeCampo.Agua: e = I(FormaDeImpacto.Columna, "smoke_02", C(0.85f, 0.93f, 1f, 0.85f), 0.15f, 0.9f, 0.6f, 4f, 0.3f, 3); break;
                case SuperficieDeCampo.Arena: e = I(FormaDeImpacto.Penacho, "dirt_01", C(0.82f, 0.7f, 0.45f), 0.25f, 0.9f, 0.8f, 1.8f, 0.8f, 3); break;
                default: e = I(FormaDeImpacto.Penacho, "dirt_01", C(0.52f, 0.38f, 0.24f), 0.25f, 0.85f, 0.7f, 2.4f, 0.7f, 3); break;
            }
            float k = Calibre(arma);
            e.TamanoInicial *= k; e.TamanoFinal *= k; e.Segundos *= Mathf.Lerp(1f, k, 0.5f);
            return e;
        }

        static EstiloDeImpacto I(FormaDeImpacto forma, string sprite, Color color, float t0, float t1, float seg, float subida, float disp, int piezas) =>
            new EstiloDeImpacto { Forma = forma, Sprite = sprite, Color = color, TamanoInicial = t0, TamanoFinal = t1, Segundos = seg, Subida = subida, Dispersion = disp, Piezas = piezas };

        public static EstiloDeExplosion Explosion(TipoDeExplosion tipo, SuperficieDeCampo superficie, TeamId? bando)
        {
            var e = new EstiloDeExplosion
            {
                Fuego = C(1f, 0.55f, 0.12f), Llama = C(1f, 0.85f, 0.35f), Humo = C(0.33f, 0.31f, 0.29f, 0.75f), Tierra = C(0.45f, 0.36f, 0.27f, 0.9f),
                EscalaDeFuego = 1f, SegundosDeFuego = 0.55f, SubidaDeHumo = 1.2f, SegundosDeHumo = 1.8f, AbanicoDeHumo = 0.35f,
                VelocidadDeTierra = 5f, AlturaDeTierra = 0.8f, SegundosDeTierra = 0.9f, Humos = 3, Terrones = 4, Chispas = 6, SpriteDeTierra = "dirt_01"
            };
            switch (tipo)
            {
                case TipoDeExplosion.Granada:   // seca: poco fuego, esquirlas en abanico rasante y humo claro que se va rapido
                    e.EscalaDeFuego = 0.55f; e.SegundosDeFuego = 0.22f; e.Humo = C(0.6f, 0.58f, 0.54f, 0.65f); e.SegundosDeHumo = 1f; e.AbanicoDeHumo = 0.8f; e.SubidaDeHumo = 0.4f;
                    e.Chispas = 14; e.Terrones = 7; e.AlturaDeTierra = 0.25f; e.VelocidadDeTierra = 8f; e.Destello = true; e.Anillo = true; break;
                case TipoDeExplosion.Cohete:    // fogonazo de estrella y estela de humo gris
                    e.Fuego = C(1f, 0.38f, 0.05f); e.Llama = C(1f, 0.95f, 0.75f); e.SegundosDeFuego = 0.35f; e.Humos = 4; e.SubidaDeHumo = 2.4f; e.Humo = C(0.48f, 0.48f, 0.5f, 0.7f);
                    e.Chispas = 10; e.Destello = true; break;
                case TipoDeExplosion.Demolicion:   // larga: columna alta y oscura con mucho escombro
                    e.EscalaDeFuego = 1.25f; e.SegundosDeFuego = 0.9f; e.Humos = 5; e.SubidaDeHumo = 3f; e.SegundosDeHumo = 3.6f; e.Humo = C(0.22f, 0.2f, 0.19f, 0.85f);
                    e.Terrones = 10; e.AlturaDeTierra = 1.6f; e.SegundosDeTierra = 1.6f; break;
                case TipoDeExplosion.Barril:    // combustible: bola de fuego que sube y humo negro
                    e.Fuego = C(1f, 0.42f, 0.02f); e.Llama = C(1f, 0.7f, 0.1f); e.EscalaDeFuego = 1.4f; e.SegundosDeFuego = 1.3f; e.Humo = C(0.09f, 0.08f, 0.08f, 0.85f);
                    e.SubidaDeHumo = 2.6f; e.SegundosDeHumo = 3f; e.Terrones = 2; e.Chispas = 9; break;
                default:                        // canon: tierra alta
                    e.Terrones = 6; e.AlturaDeTierra = 1.4f; e.VelocidadDeTierra = 6f; break;
            }
            switch (superficie)
            {
                case SuperficieDeCampo.Pasto: e.Tierra = C(0.3f, 0.42f, 0.16f, 0.95f); e.SpriteDeTierra = "dirt_02"; break;
                case SuperficieDeCampo.Barro: e.Tierra = C(0.24f, 0.17f, 0.1f, 1f); e.SpriteDeTierra = "dirt_03"; e.AlturaDeTierra *= 0.7f; e.SegundosDeTierra *= 0.8f; break;
                case SuperficieDeCampo.Hormigon: case SuperficieDeCampo.Asfalto: e.Tierra = C(0.6f, 0.6f, 0.58f, 0.9f); e.SpriteDeTierra = "smoke_04"; e.SegundosDeTierra *= 1.4f; break;
                case SuperficieDeCampo.Metal: e.Tierra = C(0.3f, 0.3f, 0.33f, 0.9f); e.SpriteDeTierra = "scratch_01"; e.Chispas += 8; break;
                case SuperficieDeCampo.Madera: e.Tierra = C(0.55f, 0.37f, 0.18f, 1f); e.SpriteDeTierra = "scratch_01"; e.Terrones += 3; break;
                case SuperficieDeCampo.Agua: e.Tierra = C(0.85f, 0.93f, 1f, 0.9f); e.SpriteDeTierra = "smoke_02"; e.AlturaDeTierra = 2.5f; e.EscalaDeFuego *= 0.4f; e.Humo = C(0.8f, 0.85f, 0.9f, 0.6f); break;
            }
            if (bando == TeamId.Enemy) e.Fuego = Color.Lerp(e.Fuego, C(1f, 0.12f, 0.03f), 0.35f);
            else if (bando == TeamId.Player) e.Fuego = Color.Lerp(e.Fuego, C(1f, 0.9f, 0.35f), 0.35f);
            return e;
        }

        // Sobre que pego algo (para elegir el estilo). Sin director de efectos (tutorial de pruebas, checks) es tierra.
        public static SuperficieDeCampo SuperficieEn(Vector3 punto, Collider collider)
        {
            var d = DirectorDeEfectos.Actual;
            if (d == null || d.Contexto == null) return SuperficieDeCampo.Tierra;
            return collider != null ? d.Contexto.SuperficieDe(collider, punto, out _) : d.Contexto.SuperficieEn(punto);
        }

        // ---- Dibujo (solo en juego) ----

        static int cuadroDeImpacto, impactosEnElCuadro;
        public static void DibujarImpacto(Vector3 punto, Vector3 normal, SuperficieDeCampo superficie, WeaponKind arma)
        {
            if (!Application.isPlaying) return;
            if (Time.frameCount != cuadroDeImpacto) { cuadroDeImpacto = Time.frameCount; impactosEnElCuadro = 0; }
            if (impactosEnElCuadro++ >= 4) return;
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null && (cam.transform.position - punto).sqrMagnitude > 90f * 90f) return;
            var e = Impacto(superficie, arma);
            for (int i = 0; i < e.Piezas; i++)
            {
                var dir = (normal + Random.insideUnitSphere * 0.8f).normalized;
                var vel = dir * e.Dispersion + Vector3.up * e.Subida * (e.Forma == FormaDeImpacto.Columna ? i + 1 : 1) * 0.6f;
                Dibuja.Sprites.Lanzar(e.Sprite, punto + normal * 0.08f, e.Color, e.TamanoInicial, e.TamanoFinal, e.Segundos, Random.Range(-60f, 60f), vel, 2.5f, 2);
            }
        }

        static int cuadroDeFogonazo, fogonazosEnElCuadro;
        public static void DibujarFogonazo(Vector3 pos, Vector3 dir, in EstiloDeFogonazo e)
        {
            if (!Application.isPlaying) return;
            if (Time.frameCount != cuadroDeFogonazo) { cuadroDeFogonazo = Time.frameCount; fogonazosEnElCuadro = 0; }
            if (fogonazosEnElCuadro++ >= 5) return;
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null && (cam.transform.position - pos).sqrMagnitude > 110f * 110f) return;
            dir = dir.sqrMagnitude < 0.0001f ? Vector3.forward : dir.normalized;
            var lado = Vector3.Cross(Vector3.up, dir).normalized;
            float t = e.Tamano;
            switch (e.Forma)
            {
                case FormaDeFogonazo.Disco: Destello("flare_01", pos + dir * 0.1f, e.Color, t, 2.4f * t, e.Segundos); break;
                case FormaDeFogonazo.Estrella: Destello("star_01", pos + dir * 0.15f, e.Color, t, 2.6f * t, e.Segundos); break;
                case FormaDeFogonazo.Lanza:
                    for (int i = 0; i < 3; i++) Destello("muzzle_01", pos + dir * (0.25f + 0.45f * i) * t, e.Color, (1.6f - 0.4f * i) * t, (2.6f - 0.6f * i) * t, e.Segundos);
                    break;
                case FormaDeFogonazo.Trifido:
                    Destello("muzzle_01", pos + dir * 0.3f * t, e.Color, t, 3f * t, e.Segundos);
                    Destello("muzzle_01", pos + lado * 0.3f * t, e.Color, 0.6f * t, 1.6f * t, e.Segundos * 0.8f);
                    Destello("muzzle_01", pos - lado * 0.3f * t, e.Color, 0.6f * t, 1.6f * t, e.Segundos * 0.8f);
                    break;
                case FormaDeFogonazo.Abanico:
                    for (int i = -1; i <= 1; i++) Destello("fire_02", pos + (dir + lado * 0.55f * i) * 0.45f * t, e.Color, 0.8f * t, 2f * t, e.Segundos);
                    break;
                default: Destello("muzzle_01", pos + dir * 0.3f * t, e.Color, 0.9f * t, 3f * t, e.Segundos); break;
            }
            for (int i = 0; i < e.Chispas; i++)
                Dibuja.Sprites.Lanzar("spark_01", pos, e.Color, 0.35f * t, 0.06f, 0.2f + e.Segundos, 0f, (dir * 2f + Random.insideUnitSphere).normalized * Random.Range(7f, 15f) * t, 3f, 6);
        }

        static void Destello(string sprite, Vector3 pos, Color color, float t0, float t1, float seg) =>
            Dibuja.Sprites.Lanzar(sprite, pos, color, t0, t1, seg, 0f, default, 0f, 7);
    }
}
