using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Ingenieros: cada uno se reconoce por la herramienta que carga y por como trabaja con ella.
    [FamiliaVida("ingenieros", "soldados")]
    public sealed class FamiliaIngenieros : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector4 K(float u, float x, float y, float z) => new Vector4(u, x, y, z);
        static Vector2 E(float u, float v) => new Vector2(u, v);

        // Pista de claves (u, valor) con transicion suave entre dos claves seguidas.
        static float Pista(float u, Vector2[] k)
        {
            for (int i = 1; i < k.Length; i++)
                if (u <= k[i].x) return Mathf.Lerp(k[i - 1].y, k[i].y, PoseSoldado.Tramo(u, k[i - 1].x, k[i].x));
            return k[k.Length - 1].y;
        }

        static Vector3 Pista(float u, Vector4[] k)
        {
            int i = 1;
            while (i < k.Length - 1 && u > k[i].x) i++;
            var a = k[i - 1]; var b = k[i];
            float s = PoseSoldado.Tramo(u, a.x, b.x);
            return new Vector3(Mathf.Lerp(a.y, b.y, s), Mathf.Lerp(a.z, b.z, s), Mathf.Lerp(a.w, b.w, s));
        }

        static void Mano(ref PoseSoldado.Mano m, Vector3 v) => m.Poner(v.x, v.y, v.z);
        static void Pie(ref PoseSoldado.Pie p, Vector3 v) => p.Poner(v.x, Mathf.Max(0f, v.y), v.z);
        static bool Entre(float u, float a, float b) => u >= a && u < b;
        static uint Bit(int n) => 1u << n;

        // ------------------------------------------------------------------------------------------------ equipo
        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "ingenieros-01": Minador(e); break;
                case "ingenieros-02": Desminador(e); break;
                case "ingenieros-03": Demoliciones(e); break;
                case "ingenieros-04": Constructor(e); break;
                case "ingenieros-05": Mecanico(e); break;
                case "ingenieros-06": Lanzallamas(e); break;
            }
            e.SinProp();
        }

        // Columna de seis discos de mina en un bastidor que pasa la cabeza, mina a la cadera y palita.
        static void Minador(Equipo e)
        {
            e.Barra(Hueso.Pecho, V(-0.05f, -0.33f, -0.12f), V(-0.05f, 0.5f, -0.14f), 0.012f, Tinta.Madera);
            e.Barra(Hueso.Pecho, V(0.05f, -0.33f, -0.12f), V(0.05f, 0.5f, -0.14f), 0.012f, Tinta.Madera);
            for (int i = 0; i < 6; i++)
            {
                float y = -0.27f + i * 0.14f;
                e.Cilindro(Hueso.Pecho, 0.069f, 0.055f, V(0f, y, -0.175f), (i & 1) == 0 ? Tinta.Oliva : Tinta.OlivaOscuro, V(90f, 0f, 0f), 10);
                e.Cilindro(Hueso.Pecho, 0.022f, 0.025f, V(0f, y, -0.21f), Tinta.Amarillo, V(90f, 0f, 0f), 6);
            }
            e.Caja(Hueso.Cabeza, 0.18f, 0.045f, 0.2f, V(0f, 0.095f, 0f), Tinta.Marron, default, 0.02f);
            e.Caja(Hueso.PiernaD, 0.08f, 0.07f, 0.05f, V(0f, 0f, 0.055f), Tinta.Cuero);
            e.Caja(Hueso.PiernaI, 0.08f, 0.07f, 0.05f, V(0f, 0f, 0.055f), Tinta.Cuero);
            // palita en la izquierda
            e.Barra(Hueso.ManoI, V(0f, 0.04f, -0.02f), V(0f, -0.04f, 0.11f), 0.012f, Tinta.Madera);
            e.Caja(Hueso.ManoI, 0.07f, 0.018f, 0.1f, V(0f, -0.065f, 0.15f), Tinta.Metal, V(30f, 0f, 0f));
            e.Prop(1);   // mina plana en la mano derecha
            e.Cilindro(Hueso.ManoD, 0.078f, 0.038f, V(0.02f, -0.01f, 0.03f), Tinta.Oliva, V(0f, 0f, 78f), 10);
            e.Cilindro(Hueso.ManoD, 0.025f, 0.03f, V(0.045f, -0.005f, 0.03f), Tinta.Amarillo, V(0f, 0f, 78f), 6);
            e.Prop(2);   // mina apoyada en el piso
            e.Cilindro(Hueso.Piso, 0.085f, 0.035f, V(0f, 0.018f, 0.3f), Tinta.Oliva, default, 10);
            e.Cilindro(Hueso.Piso, 0.025f, 0.025f, V(0f, 0.047f, 0.3f), Tinta.Amarillo, default, 6);
        }

        // Pertiga con plato anular a ras del piso, delantal blindado hasta los tobillos y visor curvo ancho.
        static void Desminador(Equipo e)
        {
            e.Caja(Hueso.Pecho, 0.25f, 0.24f, 0.05f, V(0f, -0.04f, 0.1f), Tinta.Amarillo, default, 0.02f);
            e.Caja(Hueso.Cadera, 0.27f, 0.13f, 0.04f, V(0f, -0.01f, 0.1f), Tinta.Amarillo);
            for (int s = -1; s <= 1; s += 2)
            {
                e.Caja(s > 0 ? Hueso.MusloD : Hueso.MusloI, 0.125f, 0.2f, 0.035f, V(-s * 0.005f, -0.12f, 0.075f), Tinta.Desierto);
                e.Caja(s > 0 ? Hueso.PiernaD : Hueso.PiernaI, 0.115f, 0.175f, 0.035f, V(0f, -0.095f, 0.062f), Tinta.Desierto);
            }
            e.Caja(Hueso.Cabeza, 0.13f, 0.15f, 0.014f, V(0f, 0.025f, 0.125f), Tinta.Celeste);
            e.Caja(Hueso.Cabeza, 0.07f, 0.15f, 0.014f, V(0.092f, 0.025f, 0.092f), Tinta.Celeste, V(0f, 52f, 0f));
            e.Caja(Hueso.Cabeza, 0.07f, 0.15f, 0.014f, V(-0.092f, 0.025f, 0.092f), Tinta.Celeste, V(0f, -52f, 0f));
            e.Caja(Hueso.Cabeza, 0.23f, 0.04f, 0.2f, V(0f, 0.11f, 0.02f), Tinta.Desierto, default, 0.018f);
            e.Prop(1);   // detector en las manos: sigue al torso, asi barre con el
            e.Barra(Hueso.Pecho, V(0.045f, -0.03f, 0.11f), V(0f, -0.555f, 0.5f), 0.014f, Tinta.Metal);
            e.Caja(Hueso.Pecho, 0.055f, 0.08f, 0.06f, V(0.04f, -0.08f, 0.17f), Tinta.Negro);
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 0.2f, b = (i + 1) * Mathf.PI * 0.2f;
                e.Barra(Hueso.Pecho, V(Mathf.Cos(a) * 0.115f, -0.555f, 0.55f + Mathf.Sin(a) * 0.115f), V(Mathf.Cos(b) * 0.115f, -0.555f, 0.55f + Mathf.Sin(b) * 0.115f), 0.015f, Tinta.Negro);
            }
            e.Barra(Hueso.Pecho, V(-0.115f, -0.555f, 0.55f), V(0.115f, -0.555f, 0.55f), 0.007f, Tinta.Negro);
            e.Prop(2);   // detector apoyado en el piso mientras pincha
            e.Barra(Hueso.Piso, V(-0.22f, 0.02f, 0.0f), V(-0.27f, 0.02f, 0.38f), 0.014f, Tinta.Metal);
            for (int i = 0; i < 10; i++)
            {
                float a = i * Mathf.PI * 0.2f, b = (i + 1) * Mathf.PI * 0.2f;
                e.Barra(Hueso.Piso, V(-0.28f + Mathf.Cos(a) * 0.11f, 0.018f, 0.47f + Mathf.Sin(a) * 0.11f), V(-0.28f + Mathf.Cos(b) * 0.11f, 0.018f, 0.47f + Mathf.Sin(b) * 0.11f), 0.015f, Tinta.Negro);
            }
            e.Prop(3);   // varilla de pinchar
            e.Barra(Hueso.ManoD, V(0f, 0.01f, -0.02f), V(0f, -0.13f, 0.21f), 0.008f, Tinta.Metal);
            e.Cilindro(Hueso.ManoD, 0.018f, 0.06f, V(0f, 0f, 0f), Tinta.Rojo, V(120f, 0f, 0f));
        }

        // Carrete grande plano contra la espalda y caja detonadora con embolo en T delante del pecho.
        static void Demoliciones(Equipo e)
        {
            e.Cilindro(Hueso.Pecho, 0.22f, 0.03f, V(0f, -0.02f, -0.15f), Tinta.Naranja, V(90f, 0f, 0f), 14);
            e.Cilindro(Hueso.Pecho, 0.17f, 0.065f, V(0f, -0.02f, -0.17f), Tinta.Negro, V(90f, 0f, 0f), 14);
            e.Cilindro(Hueso.Pecho, 0.22f, 0.02f, V(0f, -0.02f, -0.21f), Tinta.Naranja, V(90f, 0f, 0f), 14);
            e.Cilindro(Hueso.Pecho, 0.05f, 0.05f, V(0f, -0.02f, -0.235f), Tinta.Metal, V(90f, 0f, 0f), 8);
            e.Barra(Hueso.Pecho, V(-0.17f, -0.02f, -0.225f), V(0.17f, -0.02f, -0.225f), 0.012f, Tinta.Metal);
            e.Barra(Hueso.Pecho, V(0f, -0.19f, -0.225f), V(0f, 0.15f, -0.225f), 0.012f, Tinta.Metal);
            for (int i = -1; i <= 1; i++) e.Caja(Hueso.Cadera, 0.055f, 0.09f, 0.05f, V(i * 0.07f, -0.01f, 0.11f), Tinta.Rojo);
            e.Cilindro(Hueso.Cabeza, 0.085f, 0.035f, V(0f, 0.105f, 0f), Tinta.Rojo);
            e.Caja(Hueso.Cabeza, 0.14f, 0.035f, 0.02f, V(0f, 0.075f, 0.1f), Tinta.Negro);
            e.Prop(1);   // detonador delante del pecho
            e.Caja(Hueso.Pecho, 0.15f, 0.13f, 0.1f, V(0f, -0.13f, 0.17f), Tinta.Madera);
            e.Barra(Hueso.Pecho, V(0f, -0.07f, 0.17f), V(0f, 0.03f, 0.17f), 0.012f, Tinta.Metal);
            e.Caja(Hueso.Pecho, 0.13f, 0.028f, 0.028f, V(0f, 0.035f, 0.17f), Tinta.Negro);
            e.Prop(2);   // detonador en el piso
            e.Caja(Hueso.Piso, 0.15f, 0.14f, 0.11f, V(0f, 0.07f, 0.34f), Tinta.Madera);
            e.Barra(Hueso.Piso, V(0f, 0.13f, 0.34f), V(0f, 0.19f, 0.34f), 0.012f, Tinta.Metal);
            e.Prop(3);   // manija en T tirando del embolo
            e.Caja(Hueso.ManoD, 0.14f, 0.028f, 0.028f, V(-0.05f, -0.01f, 0.03f), Tinta.Negro);
            e.Barra(Hueso.ManoD, V(-0.05f, -0.01f, 0.03f), V(-0.05f, -0.13f, 0.05f), 0.011f, Tinta.Metal);
            e.Prop(4);   // manivela
            e.Barra(Hueso.ManoD, V(0f, 0f, 0f), V(-0.05f, 0f, 0.06f), 0.012f, Tinta.Metal);
            e.Cilindro(Hueso.ManoD, 0.02f, 0.06f, V(0f, 0f, 0f), Tinta.Rojo);
        }

        // Yugo de sacos de arena: dos pilas de tres sobre los hombros, y pala ancha cuadrada.
        static void Constructor(Equipo e)
        {
            e.Caja(Hueso.Pecho, 0.64f, 0.035f, 0.06f, V(0f, 0.07f, -0.05f), Tinta.Madera);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 3; i++)
                    e.Caja(Hueso.Pecho, 0.24f - i * 0.012f, 0.098f, 0.2f, V(s * (0.29f - i * 0.006f), 0.135f + i * 0.104f, -0.02f),
                        (i & 1) == 0 ? Tinta.Desierto : Tinta.Caqui, V(0f, s * (i * 9f - 6f), s * 4f), 0.035f);
            e.Caja(Hueso.Cabeza, 0.17f, 0.06f, 0.18f, V(0f, 0.095f, -0.01f), Tinta.Marron, default, 0.025f);
            e.Caja(Hueso.Cadera, 0.3f, 0.07f, 0.2f, V(0f, 0.02f, 0f), Tinta.Cuero);
            e.Prop(4);   // pala colgada a la espalda, hoja abajo
            e.Barra(Hueso.Pecho, V(0.06f, 0.1f, -0.13f), V(-0.11f, -0.3f, -0.15f), 0.016f, Tinta.Madera);
            e.Caja(Hueso.Pecho, 0.19f, 0.2f, 0.022f, V(-0.15f, -0.4f, -0.155f), Tinta.Metal, V(0f, 0f, -23f));
            e.Prop(1);
            e.Caja(Hueso.Piso, 0.21f, 0.08f, 0.15f, V(-0.27f, 0.042f, 0.24f), Tinta.Desierto, V(0f, 18f, 0f), 0.033f);
            e.Prop(2);
            e.Caja(Hueso.Piso, 0.21f, 0.08f, 0.15f, V(0.27f, 0.042f, 0.24f), Tinta.Caqui, V(0f, -15f, 0f), 0.033f);
            e.Prop(3);   // pala en las manos: se alisa con el dorso
            e.Barra(Hueso.ManoD, V(0.02f, 0.02f, -0.06f), V(-0.02f, -0.04f, 0.14f), 0.015f, Tinta.Madera);
            e.Caja(Hueso.ManoD, 0.17f, 0.022f, 0.15f, V(-0.02f, -0.05f, 0.2f), Tinta.Metal);
        }

        // Llave inglesa enorme al hombro, caja de herramientas colgando y careta de soldar.
        static void Mecanico(Equipo e)
        {
            e.Caja(Hueso.PiernaD, 0.085f, 0.075f, 0.05f, V(0f, 0f, 0.055f), Tinta.Azul);
            e.Caja(Hueso.PiernaI, 0.085f, 0.075f, 0.05f, V(0f, 0f, 0.055f), Tinta.Azul);
            e.Caja(Hueso.Pecho, 0.2f, 0.2f, 0.04f, V(0f, -0.08f, 0.1f), Tinta.Azul);
            e.Cilindro(Hueso.Cabeza, 0.1f, 0.05f, V(0f, 0.085f, -0.01f), Tinta.Azul);
            e.Prop(1);   // llave al hombro
            e.Barra(Hueso.Pecho, V(0.13f, -0.09f, 0.18f), V(0.17f, 0.28f, -0.17f), 0.026f, Tinta.Metal);
            e.Caja(Hueso.Pecho, 0.07f, 0.16f, 0.07f, V(0.175f, 0.33f, -0.22f), Tinta.Metal, V(-47f, 0f, 0f));
            e.Caja(Hueso.Pecho, 0.06f, 0.05f, 0.13f, V(0.175f, 0.43f, -0.21f), Tinta.Metal, V(-47f, 0f, 0f));
            e.Caja(Hueso.Pecho, 0.06f, 0.05f, 0.13f, V(0.175f, 0.33f, -0.32f), Tinta.Metal, V(-47f, 0f, 0f));
            e.Prop(2);   // caja de herramientas colgando de la izquierda
            e.Caja(Hueso.ManoI, 0.11f, 0.1f, 0.22f, V(-0.01f, -0.12f, 0.02f), Tinta.Rojo);
            e.Barra(Hueso.ManoI, V(-0.01f, -0.005f, -0.04f), V(-0.01f, -0.005f, 0.08f), 0.011f, Tinta.Metal);
            e.Barra(Hueso.ManoI, V(-0.01f, -0.005f, -0.04f), V(-0.01f, -0.08f, -0.05f), 0.009f, Tinta.Metal);
            e.Barra(Hueso.ManoI, V(-0.01f, -0.005f, 0.08f), V(-0.01f, -0.08f, 0.09f), 0.009f, Tinta.Metal);
            e.Prop(3);   // careta levantada como visera alta
            e.Caja(Hueso.Cabeza, 0.18f, 0.15f, 0.022f, V(0f, 0.16f, 0.085f), Tinta.GrisOscuro, V(-38f, 0f, 0f), 0.01f);
            e.Caja(Hueso.Cabeza, 0.09f, 0.04f, 0.012f, V(0f, 0.17f, 0.11f), Tinta.Negro, V(-38f, 0f, 0f));
            e.Prop(4);   // careta baja
            e.Caja(Hueso.Cabeza, 0.18f, 0.17f, 0.022f, V(0f, 0.015f, 0.13f), Tinta.GrisOscuro, default, 0.01f);
            e.Caja(Hueso.Cabeza, 0.09f, 0.04f, 0.012f, V(0f, 0.035f, 0.146f), Tinta.Negro);
            e.Prop(5);   // llave en las manos
            e.Barra(Hueso.ManoD, V(0f, 0f, -0.08f), V(0f, 0f, 0.22f), 0.022f, Tinta.Metal);
            e.Caja(Hueso.ManoD, 0.13f, 0.035f, 0.05f, V(0f, 0f, 0.23f), Tinta.Metal);
            e.Caja(Hueso.ManoD, 0.035f, 0.035f, 0.08f, V(0.047f, 0f, 0.28f), Tinta.Metal);
            e.Caja(Hueso.ManoD, 0.035f, 0.035f, 0.08f, V(-0.047f, 0f, 0.28f), Tinta.Metal);
            e.Prop(6);   // caja apoyada en el piso
            e.Caja(Hueso.Piso, 0.22f, 0.1f, 0.11f, V(-0.3f, 0.05f, 0.18f), Tinta.Rojo);
            e.Prop(7);   // pistola
            e.Caja(Hueso.ManoD, 0.03f, 0.05f, 0.11f, V(0f, 0.01f, 0.05f), Tinta.Negro);
        }

        // Tres tanques esfericos en triangulo, manguera en lazo, lanza larga con piloto y capucha cilindrica.
        static void Lanzallamas(Equipo e)
        {
            e.Esfera(Hueso.Pecho, 0.125f, V(-0.14f, -0.09f, -0.2f), Tinta.Rojo);
            e.Esfera(Hueso.Pecho, 0.125f, V(0.14f, -0.09f, -0.2f), Tinta.Rojo);
            e.Esfera(Hueso.Pecho, 0.125f, V(0f, 0.13f, -0.2f), Tinta.Naranja);
            e.Cilindro(Hueso.Pecho, 0.03f, 0.07f, V(0f, 0.27f, -0.2f), Tinta.Laton);
            e.Cilindro(Hueso.Pecho, 0.05f, 0.012f, V(0f, 0.31f, -0.2f), Tinta.Laton);
            e.Barra(Hueso.Pecho, V(0.14f, -0.18f, -0.2f), V(0.27f, -0.3f, -0.08f), 0.028f, Tinta.Goma);
            e.Barra(Hueso.Pecho, V(0.27f, -0.3f, -0.08f), V(0.25f, -0.27f, 0.08f), 0.028f, Tinta.Goma);
            e.Barra(Hueso.Pecho, V(0.25f, -0.27f, 0.08f), V(0.13f, -0.2f, 0.09f), 0.028f, Tinta.Goma);
            e.Cilindro(Hueso.Cabeza, 0.108f, 0.21f, V(0f, 0.035f, 0f), Tinta.Lona, default, 10);
            e.Caja(Hueso.Cabeza, 0.12f, 0.045f, 0.02f, V(0f, 0.04f, 0.108f), Tinta.Negro);
            e.Caja(Hueso.Pecho, 0.23f, 0.09f, 0.04f, V(0f, 0.07f, 0.1f), Tinta.Lona);
            e.Cilindro(Hueso.ManoD, 0.024f, 0.52f, V(0f, 0.01f, 0.2f), Tinta.Metal, V(90f, 0f, 0f));
            e.Cilindro(Hueso.ManoD, 0.04f, 0.09f, V(0f, 0.01f, 0.43f), Tinta.GrisOscuro, V(90f, 0f, 0f));
            e.Caja(Hueso.ManoD, 0.035f, 0.08f, 0.05f, V(0f, -0.035f, 0.01f), Tinta.Negro);
            e.Esfera(Hueso.ManoD, 0.018f, V(0f, 0.062f, 0.47f), Tinta.Amarillo, true);
            e.Prop(1);   // chorro de fuego
            e.Cono(Hueso.ManoD, 0.025f, 0.1f, 0.27f, V(0f, 0.01f, 0.61f), Tinta.Naranja, V(90f, 0f, 0f), 8, true);
            e.Cono(Hueso.ManoD, 0.1f, 0f, 0.17f, V(0f, 0.01f, 0.83f), Tinta.Rojo, V(90f, 0f, 0f), 8, true);
            e.Cono(Hueso.ManoD, 0.018f, 0.05f, 0.2f, V(0f, 0.05f, 0.58f), Tinta.Amarillo, V(90f, 0f, 0f), 6, true);
        }

        // ------------------------------------------------------------------------------------------------ porte
        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "ingenieros-01": Mano(ref p.manoD, mina0D); Mano(ref p.manoI, mina0I); p.torsoX += 2f; p.cabezaX += -14f; p.mostrar |= Bit(1); break;
                case "ingenieros-02": Mano(ref p.manoD, detD); Mano(ref p.manoI, detI); p.cabezaX += -5f; p.mostrar |= Bit(1); break;
                case "ingenieros-03": Mano(ref p.manoD, demoD); Mano(ref p.manoI, demoI); p.mostrar |= Bit(1); break;
                case "ingenieros-04": Mano(ref p.manoD, sacoD); Mano(ref p.manoI, sacoI); p.torsoX += 3f; p.mostrar |= Bit(4); break;
                case "ingenieros-05": Mano(ref p.manoD, mecaD); Mano(ref p.manoI, mecaI); p.mostrar |= Bit(1) | Bit(2) | Bit(3); break;
                case "ingenieros-06": Mano(ref p.manoD, lanzaD); Mano(ref p.manoI, lanzaI); p.torsoY += 20f; p.cabezaY += -14f; break;
            }
        }

        static readonly Vector3 mina0D = V(0.17f, -0.22f, 0.05f), mina0I = V(-0.15f, -0.2f, 0.1f);
        static readonly Vector3 detD = V(0.07f, -0.11f, 0.17f), detI = V(0.0f, -0.23f, 0.25f);
        static readonly Vector3 demoD = V(0.05f, 0.03f, 0.18f), demoI = V(-0.09f, -0.15f, 0.16f);
        static readonly Vector3 sacoD = V(0.28f, 0.17f, 0.08f), sacoI = V(-0.28f, 0.17f, 0.08f);
        static readonly Vector3 mecaD = V(0.14f, -0.07f, 0.18f), mecaI = V(-0.19f, -0.27f, 0.02f);
        static readonly Vector3 lanzaD = V(0.13f, -0.2f, 0.06f), lanzaI = V(0.0f, -0.18f, 0.25f);

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "ingenieros-01": return 2.8f; case "ingenieros-02": return 2.0f; case "ingenieros-03": return 3.2f;
                case "ingenieros-04": return 2.4f; case "ingenieros-05": return 2.2f; default: return 2.6f;
            }
        }

        // ------------------------------------------------------------------------------------------------ claves
        static readonly Vector3 planoD = V(0.075f, 0f, 0f), planoI = V(-0.075f, 0f, 0f);

        // SOL-19: paso atras en cuclillas, tres golpes de pala, mina por encima del hombro, la apoya, barre y retrocede.
        static readonly Vector2[] siembraBajo = { E(0f, 0f), E(0.11f, 1f), E(0.78f, 1f), E(0.92f, 0f), E(1f, 0f) };
        static readonly Vector4[] siembraPieD = { K(0f, 0.075f, 0f, 0f), K(0.05f, 0.085f, 0.07f, -0.09f), K(0.11f, 0.09f, 0f, -0.18f), K(0.78f, 0.09f, 0f, -0.18f), K(0.84f, 0.085f, 0.07f, -0.09f), K(0.9f, 0.075f, 0f, 0f), K(1f, 0.075f, 0f, 0f) };
        static readonly Vector4[] siembraPieI = { K(0f, -0.075f, 0f, 0f), K(0.11f, -0.1f, 0f, 0.09f), K(0.86f, -0.1f, 0f, 0.09f), K(0.93f, -0.09f, 0.07f, 0.04f), K(0.99f, -0.075f, 0f, 0f), K(1f, -0.075f, 0f, 0f) };
        static readonly Vector4[] siembraManoI =
        {
            K(0f, -0.15f, -0.2f, 0.1f), K(0.11f, -0.1f, -0.22f, 0.24f), K(0.16f, -0.07f, -0.44f, 0.28f), K(0.21f, -0.12f, -0.22f, 0.22f), K(0.26f, -0.07f, -0.44f, 0.28f),
            K(0.31f, -0.12f, -0.22f, 0.22f), K(0.36f, -0.07f, -0.44f, 0.28f), K(0.43f, -0.11f, -0.3f, 0.2f), K(0.52f, -0.06f, -0.08f, 0.22f), K(0.62f, -0.07f, -0.41f, 0.3f),
            K(0.67f, -0.2f, -0.43f, 0.27f), K(0.72f, 0.04f, -0.43f, 0.31f), K(0.77f, -0.18f, -0.43f, 0.27f), K(0.92f, -0.15f, -0.2f, 0.1f), K(1f, -0.15f, -0.2f, 0.1f)
        };
        static readonly Vector4[] siembraManoD =
        {
            K(0f, 0.17f, -0.22f, 0.05f), K(0.34f, 0.17f, -0.2f, 0.1f), K(0.45f, 0.15f, 0.22f, -0.11f), K(0.53f, 0.1f, 0.13f, 0.15f), K(0.62f, 0.06f, -0.41f, 0.3f),
            K(0.67f, 0.2f, -0.43f, 0.27f), K(0.72f, -0.04f, -0.43f, 0.31f), K(0.77f, 0.18f, -0.43f, 0.27f), K(0.92f, 0.17f, -0.22f, 0.05f), K(1f, 0.17f, -0.22f, 0.05f)
        };

        // SOL-20: barre 120 grados en dos arcos avanzando talon-punta, se arrodilla, pincha dos veces y levanta la mano.
        static readonly Vector2[] barreBajo = { E(0f, 0f), E(0.5f, 0f), E(0.61f, 1f), E(0.88f, 1f), E(0.99f, 0f), E(1f, 0f) };
        static readonly Vector4[] barrePieD = { K(0f, 0.02f, 0f, -0.07f), K(0.12f, 0.02f, 0.035f, 0.01f), K(0.25f, 0.015f, 0f, 0.1f), K(0.5f, 0.015f, 0f, 0.1f), K(0.6f, 0.085f, 0f, 0.14f), K(0.88f, 0.085f, 0f, 0.14f), K(0.94f, 0.05f, 0.05f, 0.04f), K(1f, 0.02f, 0f, -0.07f) };
        static readonly Vector4[] barrePieI = { K(0f, -0.02f, 0f, 0.08f), K(0.25f, -0.02f, 0f, 0.08f), K(0.37f, -0.02f, 0.035f, 0f), K(0.5f, -0.015f, 0f, -0.08f), K(0.6f, -0.08f, 0f, -0.2f), K(0.88f, -0.08f, 0f, -0.2f), K(0.94f, -0.05f, 0.05f, -0.06f), K(1f, -0.02f, 0f, 0.08f) };
        static readonly Vector4[] barreManoD =
        {
            K(0f, 0.07f, -0.11f, 0.17f), K(0.5f, 0.07f, -0.11f, 0.17f), K(0.61f, 0.11f, -0.22f, 0.18f), K(0.66f, 0.08f, -0.37f, 0.28f), K(0.7f, 0.11f, -0.25f, 0.19f),
            K(0.74f, 0.08f, -0.37f, 0.28f), K(0.8f, 0.11f, -0.25f, 0.19f), K(0.91f, 0.11f, -0.25f, 0.19f), K(0.99f, 0.07f, -0.11f, 0.17f), K(1f, 0.07f, -0.11f, 0.17f)
        };
        static readonly Vector4[] barreManoI =
        {
            K(0f, 0f, -0.23f, 0.25f), K(0.5f, 0f, -0.23f, 0.25f), K(0.61f, -0.1f, -0.3f, 0.15f), K(0.77f, -0.1f, -0.3f, 0.15f), K(0.84f, -0.19f, 0.27f, 0.12f),
            K(0.9f, -0.19f, 0.27f, 0.12f), K(0.98f, 0f, -0.23f, 0.25f), K(1f, 0f, -0.23f, 0.25f)
        };

        // SOL-21: desenrolla caminando atras, apoya la caja, sube el embolo hasta la frente, lo hunde y se tapa.
        static readonly Vector2[] demoCaida = { E(0f, 0f), E(0.3f, 0f), E(0.42f, 0.2f), E(0.51f, 0.12f), E(0.62f, 0f), E(0.7f, 0.24f), E(0.9f, 0.22f), E(1f, 0f) };
        static readonly Vector2[] demoTorso = { E(0f, 0f), E(0.33f, 0f), E(0.42f, 32f), E(0.5f, 24f), E(0.62f, -12f), E(0.7f, 36f), E(0.8f, 28f), E(0.9f, 28f), E(1f, 0f) };
        static readonly Vector2[] demoCabeza = { E(0f, 0f), E(0.5f, 6f), E(0.62f, -14f), E(0.7f, 10f), E(0.8f, 28f), E(0.9f, 28f), E(1f, 0f) };
        static readonly Vector2[] demoManivela = { E(0f, 0f), E(0.06f, 1f), E(0.3f, 1f), E(0.37f, 0f), E(1f, 0f) };
        static readonly Vector4[] demoManoD =
        {
            K(0f, 0.05f, 0.03f, 0.18f), K(0.34f, 0.05f, 0.03f, 0.18f), K(0.42f, 0.07f, -0.36f, 0.27f), K(0.51f, 0.05f, -0.3f, 0.26f), K(0.62f, 0.06f, 0.23f, 0.15f), K(0.65f, 0.06f, 0.24f, 0.15f),
            K(0.7f, 0.06f, -0.39f, 0.27f), K(0.74f, 0.06f, -0.39f, 0.27f), K(0.81f, 0.1f, 0.21f, 0.01f), K(0.9f, 0.1f, 0.21f, 0.01f), K(1f, 0.05f, 0.03f, 0.18f)
        };
        static readonly Vector4[] demoManoI =
        {
            K(0f, -0.09f, -0.15f, 0.16f), K(0.34f, -0.09f, -0.15f, 0.16f), K(0.42f, -0.07f, -0.36f, 0.27f), K(0.51f, -0.05f, -0.3f, 0.26f), K(0.62f, -0.06f, 0.23f, 0.15f), K(0.65f, -0.06f, 0.24f, 0.15f),
            K(0.7f, -0.06f, -0.39f, 0.27f), K(0.74f, -0.06f, -0.39f, 0.27f), K(0.81f, -0.1f, 0.21f, 0.01f), K(0.9f, -0.1f, 0.21f, 0.01f), K(1f, -0.09f, -0.15f, 0.16f)
        };
        static readonly Vector4[] demoPieD = { K(0f, 0.075f, 0f, 0f), K(0.07f, 0.08f, 0.06f, -0.05f), K(0.14f, 0.08f, 0f, -0.1f), K(0.3f, 0.08f, 0f, -0.1f), K(0.42f, 0.1f, 0f, -0.18f), K(0.9f, 0.1f, 0f, -0.18f), K(0.95f, 0.085f, 0.06f, -0.09f), K(1f, 0.075f, 0f, 0f) };
        static readonly Vector4[] demoPieI = { K(0f, -0.075f, 0f, 0f), K(0.14f, -0.075f, 0f, 0f), K(0.21f, -0.08f, 0.06f, -0.06f), K(0.28f, -0.085f, 0f, -0.11f), K(0.33f, -0.095f, 0.05f, -0.02f), K(0.4f, -0.11f, 0f, 0.07f), K(0.9f, -0.11f, 0f, 0.07f), K(0.96f, -0.09f, 0.06f, 0.03f), K(1f, -0.075f, 0f, 0f) };

        // SOL-22: baja un saco a cada lado, los pisa alternando y alisa con el dorso de la pala.
        static readonly Vector4[] sacoManoI =
        {
            K(0f, -0.28f, 0.17f, 0.08f), K(0.07f, -0.29f, 0.16f, 0.12f), K(0.18f, -0.28f, -0.38f, 0.23f), K(0.28f, -0.24f, -0.02f, 0.14f), K(0.4f, -0.28f, 0.17f, 0.08f), K(0.62f, -0.28f, 0.17f, 0.08f),
            K(0.69f, -0.1f, -0.33f, 0.24f), K(0.74f, 0.07f, -0.36f, 0.27f), K(0.81f, -0.22f, -0.36f, 0.27f), K(0.88f, 0.05f, -0.36f, 0.27f), K(1f, -0.28f, 0.17f, 0.08f)
        };
        static readonly Vector4[] sacoManoD =
        {
            K(0f, 0.28f, 0.17f, 0.08f), K(0.18f, 0.28f, 0.17f, 0.08f), K(0.25f, 0.29f, 0.16f, 0.12f), K(0.36f, 0.28f, -0.38f, 0.23f), K(0.46f, 0.24f, -0.02f, 0.14f), K(0.56f, 0.28f, 0.17f, 0.08f), K(0.62f, 0.28f, 0.17f, 0.08f),
            K(0.69f, 0.06f, -0.3f, 0.22f), K(0.74f, 0.21f, -0.36f, 0.25f), K(0.81f, -0.09f, -0.36f, 0.25f), K(0.88f, 0.19f, -0.36f, 0.25f), K(1f, 0.28f, 0.17f, 0.08f)
        };
        static readonly Vector2[] sacoCaida = { E(0f, 0f), E(0.18f, 0.16f), E(0.27f, 0.04f), E(0.36f, 0.16f), E(0.46f, 0.02f), E(0.63f, 0.02f), E(0.72f, 0.17f), E(0.88f, 0.17f), E(1f, 0f) };
        static readonly Vector2[] sacoTorso = { E(0f, 0f), E(0.18f, 30f), E(0.27f, 8f), E(0.36f, 30f), E(0.47f, 2f), E(0.64f, 6f), E(0.72f, 26f), E(0.88f, 26f), E(1f, 0f) };
        static readonly Vector2[] sacoLado = { E(0f, 0f), E(0.18f, -15f), E(0.27f, 0f), E(0.36f, 15f), E(0.47f, 0f), E(1f, 0f) };
        static readonly Vector4[] sacoPieI = { K(0f, -0.1f, 0f, 0f), K(0.4f, -0.1f, 0f, 0f), K(0.45f, -0.18f, 0.16f, 0.17f), K(0.5f, -0.2f, 0f, 0.2f), K(0.55f, -0.18f, 0.08f, 0.13f), K(0.6f, -0.1f, 0f, 0f), K(1f, -0.1f, 0f, 0f) };
        static readonly Vector4[] sacoPieD = { K(0f, 0.1f, 0f, 0f), K(0.5f, 0.1f, 0f, 0f), K(0.55f, 0.18f, 0.16f, 0.17f), K(0.6f, 0.2f, 0f, 0.2f), K(0.65f, 0.18f, 0.08f, 0.13f), K(0.7f, 0.1f, 0f, 0f), K(1f, 0.1f, 0f, 0f) };

        // SOL-23: rodilla en tierra, tres vueltas de llave en el plano frontal, dos golpes de puno y careta.
        static readonly Vector2[] mecaBajo = { E(0f, 0f), E(0.11f, 1f), E(0.89f, 1f), E(1f, 0f) };
        static readonly Vector2[] mecaVuelta = { E(0f, 0f), E(0.09f, 0f), E(0.15f, 1f), E(0.57f, 1f), E(0.63f, 0f), E(1f, 0f) };
        static readonly Vector4[] mecaManoD =
        {
            K(0f, 0.14f, -0.07f, 0.18f), K(0.11f, 0.03f, -0.07f, 0.28f), K(0.6f, 0.03f, -0.07f, 0.28f), K(0.65f, 0.1f, -0.06f, 0.13f), K(0.69f, 0.06f, -0.08f, 0.35f), K(0.73f, 0.1f, -0.06f, 0.16f),
            K(0.77f, 0.06f, -0.08f, 0.35f), K(0.82f, 0.12f, -0.14f, 0.2f), K(0.9f, 0.12f, -0.14f, 0.2f), K(1f, 0.14f, -0.07f, 0.18f)
        };
        static readonly Vector4[] mecaManoI =
        {
            K(0f, -0.19f, -0.27f, 0.02f), K(0.11f, -0.04f, -0.1f, 0.25f), K(0.6f, -0.04f, -0.1f, 0.25f), K(0.66f, -0.11f, -0.11f, 0.24f), K(0.82f, -0.11f, -0.11f, 0.24f),
            K(0.86f, -0.08f, 0.14f, 0.15f), K(0.93f, -0.08f, 0.16f, 0.14f), K(1f, -0.19f, -0.27f, 0.02f)
        };
        static readonly Vector2[] mecaCabeza = { E(0f, 0f), E(0.11f, 10f), E(0.8f, 10f), E(0.85f, 34f), E(0.89f, 8f), E(0.95f, -18f), E(1f, 0f) };

        // SOL-24: tres latigazos de la lanza de arriba de la cabeza hacia el piso y golpe a la valvula de la espalda.
        static readonly Vector4[] brasaManoD =
        {
            K(0f, 0.13f, -0.2f, 0.06f), K(0.12f, 0.11f, 0.25f, 0.06f), K(0.22f, 0.1f, -0.17f, 0.23f), K(0.33f, 0.11f, 0.25f, 0.06f), K(0.43f, 0.1f, -0.17f, 0.23f),
            K(0.54f, 0.11f, 0.25f, 0.06f), K(0.64f, 0.1f, -0.17f, 0.23f), K(0.76f, 0.13f, -0.2f, 0.08f), K(1f, 0.13f, -0.2f, 0.06f)
        };
        static readonly Vector4[] brasaManoI =
        {
            K(0f, 0f, -0.18f, 0.25f), K(0.12f, -0.01f, 0.29f, 0.19f), K(0.22f, -0.01f, -0.19f, 0.36f), K(0.33f, -0.01f, 0.29f, 0.19f), K(0.43f, -0.01f, -0.19f, 0.36f),
            K(0.54f, -0.01f, 0.29f, 0.19f), K(0.64f, -0.01f, -0.19f, 0.36f), K(0.72f, -0.18f, -0.08f, 0.14f), K(0.79f, -0.19f, 0.18f, -0.06f), K(0.84f, -0.06f, 0.27f, -0.18f),
            K(0.88f, -0.14f, 0.24f, -0.11f), K(0.92f, -0.06f, 0.27f, -0.18f), K(1f, 0f, -0.18f, 0.25f)
        };
        static readonly Vector2[] brasaTorso = { E(0f, 0f), E(0.12f, -20f), E(0.22f, 30f), E(0.27f, 8f), E(0.33f, -20f), E(0.43f, 30f), E(0.48f, 8f), E(0.54f, -20f), E(0.64f, 30f), E(0.74f, -8f), E(1f, 0f) };
        static readonly Vector2[] brasaCaida = { E(0f, 0.02f), E(0.12f, 0f), E(0.22f, 0.11f), E(0.33f, 0f), E(0.43f, 0.11f), E(0.54f, 0f), E(0.64f, 0.11f), E(0.8f, 0.02f), E(1f, 0.02f) };
        static readonly Vector2[] brasaGuardia = { E(0f, 0f), E(0.09f, 1f), E(0.9f, 1f), E(1f, 0f) };

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "ingenieros-01":
                {
                    float s = Pista(u, siembraBajo);
                    p.caida = 0.21f * s; p.torsoX += 16f * s; p.cabezaX += -14f - 30f * s;
                    Pie(ref p.pieD, Pista(u, siembraPieD)); Pie(ref p.pieI, Pista(u, siembraPieI));
                    Mano(ref p.manoD, Pista(u, siembraManoD)); Mano(ref p.manoI, Pista(u, siembraManoI));
                    p.mostrar |= Entre(u, 0.63f, 0.92f) ? Bit(2) : Bit(1);
                    break;
                }
                case "ingenieros-02":
                {
                    float s = Pista(u, barreBajo);
                    p.torsoY += u < 0.5f ? 60f * PoseSoldado.Onda(u, 2f) : 0f;
                    p.caida = 0.2f * s; p.torsoX += 20f * s; p.cabezaX += 14f * s - 5f;
                    Pie(ref p.pieD, Pista(u, barrePieD)); Pie(ref p.pieI, Pista(u, barrePieI));
                    Mano(ref p.manoD, Pista(u, barreManoD)); Mano(ref p.manoI, Pista(u, barreManoI));
                    p.mostrar |= Entre(u, 0.54f, 0.95f) ? Bit(2) | Bit(3) : Bit(1);
                    break;
                }
                case "ingenieros-03":
                {
                    p.caida = Pista(u, demoCaida); p.torsoX += Pista(u, demoTorso); p.cabezaX += Pista(u, demoCabeza);
                    var d = Pista(u, demoManoD);
                    float gira = Pista(u, demoManivela);
                    if (gira > 0f)
                    {
                        // Manivela del carrete: dos vueltas con la mano a la espalda.
                        float a = u / 0.17f * Mathf.PI * 2f;
                        d = Vector3.Lerp(d, V(0.17f, -0.11f + 0.08f * Mathf.Sin(a), -0.15f + 0.08f * Mathf.Cos(a)), gira);
                        p.torsoY += 10f * gira;
                    }
                    Mano(ref p.manoD, d); Mano(ref p.manoI, Pista(u, demoManoI));
                    Pie(ref p.pieD, Pista(u, demoPieD)); Pie(ref p.pieI, Pista(u, demoPieI));
                    if (u < 0.38f) p.mostrar |= Bit(1) | Bit(4);
                    else if (u >= 0.92f) p.mostrar |= Bit(1);
                    else p.mostrar |= Entre(u, 0.51f, 0.74f) ? Bit(2) | Bit(3) : Bit(2);
                    break;
                }
                case "ingenieros-04":
                {
                    p.caida = Pista(u, sacoCaida); p.torsoX += Pista(u, sacoTorso); p.torsoZ += Pista(u, sacoLado);
                    Mano(ref p.manoD, Pista(u, sacoManoD)); Mano(ref p.manoI, Pista(u, sacoManoI));
                    Pie(ref p.pieD, Pista(u, sacoPieD)); Pie(ref p.pieI, Pista(u, sacoPieI));
                    p.cabezaX += 12f * PoseSoldado.Tramo(u, 0.66f, 0.74f) - 12f * PoseSoldado.Tramo(u, 0.9f, 1f);
                    if (Entre(u, 0.18f, 0.95f)) p.mostrar |= Bit(1);
                    if (Entre(u, 0.36f, 0.95f)) p.mostrar |= Bit(2);
                    p.mostrar |= Entre(u, 0.65f, 0.93f) ? Bit(3) : Bit(4);
                    break;
                }
                case "ingenieros-05":
                {
                    float s = Pista(u, mecaBajo), gira = Pista(u, mecaVuelta);
                    p.caida = 0.2f * s; p.torsoX += 8f * s; p.cabezaX += Pista(u, mecaCabeza);
                    // Rodilla derecha en tierra, pie izquierdo adelante.
                    float paso = Mathf.Sin(s * Mathf.PI) * 0.05f;
                    Pie(ref p.pieD, Vector3.Lerp(planoD, V(0.09f, 0f, -0.2f), s) + V(0f, paso, 0f));
                    Pie(ref p.pieI, Vector3.Lerp(planoI, V(-0.1f, 0f, 0.13f), s) + V(0f, paso, 0f));
                    var d = Pista(u, mecaManoD); var i = Pista(u, mecaManoI);
                    if (gira > 0f)
                    {
                        float a = (u - 0.12f) / 0.16f * Mathf.PI * 2f;
                        var circulo = V(Mathf.Sin(a), Mathf.Cos(a), 0f) * (0.13f * gira);
                        d += circulo; i += circulo; p.torsoZ += 9f * gira * Mathf.Sin(a);
                    }
                    Mano(ref p.manoD, d); Mano(ref p.manoI, i);
                    p.mostrar |= Entre(u, 0.09f, 0.92f) ? Bit(5) | Bit(6) : Bit(1) | Bit(2);
                    p.mostrar |= Entre(u, 0.84f, 0.94f) ? Bit(4) : Bit(3);
                    break;
                }
                case "ingenieros-06":
                {
                    float g = Pista(u, brasaGuardia);
                    Pie(ref p.pieD, Vector3.Lerp(planoD, V(0.11f, 0f, -0.15f), g)); Pie(ref p.pieI, Vector3.Lerp(planoI, V(-0.09f, 0f, 0.18f), g));
                    p.caida = Pista(u, brasaCaida); p.torsoX += Pista(u, brasaTorso); p.torsoY += 20f - 8f * g; p.cabezaY += -12f;
                    Mano(ref p.manoD, Pista(u, brasaManoD)); Mano(ref p.manoI, Pista(u, brasaManoI));
                    if (Entre(u, 0.16f, 0.29f) || Entre(u, 0.37f, 0.5f) || Entre(u, 0.58f, 0.72f)) p.mostrar |= Bit(1);
                    break;
                }
            }
        }

        // ------------------------------------------------------------------------------------------------ ataque
        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float aviso = Mathf.Max(0.1f, f.Aviso);
            float subir = PoseSoldado.Suave(t / aviso);
            switch (f.Id)
            {
                case "ingenieros-03":   // tira del embolo hasta la frente y lo hunde de golpe con todo el peso
                {
                    float alza = PoseSoldado.Tramo(t, 0f, aviso * 0.7f), hunde = PoseSoldado.Tramo(t, aviso * 0.8f, aviso);
                    var d = Vector3.Lerp(Vector3.Lerp(demoD, V(0.06f, 0.23f, 0.15f), alza), V(0.06f, -0.39f, 0.27f), hunde);
                    var i = Vector3.Lerp(Vector3.Lerp(demoI, V(-0.06f, 0.23f, 0.15f), alza), V(-0.06f, -0.39f, 0.27f), hunde);
                    Mano(ref p.manoD, d); Mano(ref p.manoI, i);
                    p.caida = 0.24f * hunde; p.torsoX += -12f * alza + 48f * hunde; p.cabezaX += -14f * alza + 24f * hunde;
                    Pie(ref p.pieD, Vector3.Lerp(planoD, V(0.1f, 0f, -0.18f), subir)); Pie(ref p.pieI, Vector3.Lerp(planoI, V(-0.11f, 0f, 0.07f), subir));
                    p.mostrar |= Bit(2) | Bit(3);
                    break;
                }
                case "ingenieros-05":   // pistola a una mano, la otra sigue con la caja
                {
                    float golpe = t > aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - aviso, 5f)) : 0f;
                    Mano(ref p.manoD, Vector3.Lerp(mecaD, V(0.07f, 0.07f, 0.33f - 0.05f * golpe), subir));
                    Mano(ref p.manoI, mecaI);
                    p.torsoY += -16f * subir; p.cabezaY += 12f * subir; p.torsoX += -5f * golpe;
                    p.mostrar |= Bit(2) | Bit(3) | Bit(7);
                    break;
                }
                case "ingenieros-06":   // se planta y empuja la lanza contra el retroceso
                {
                    float tiembla = t > aviso ? PoseSoldado.Onda(t - aviso, 7f) : 0f;
                    Mano(ref p.manoD, Vector3.Lerp(lanzaD, V(0.11f, -0.13f, 0.09f + 0.012f * tiembla), subir));
                    Mano(ref p.manoI, Vector3.Lerp(lanzaI, V(-0.01f, -0.14f, 0.3f + 0.012f * tiembla), subir));
                    Pie(ref p.pieD, Vector3.Lerp(planoD, V(0.11f, 0f, -0.16f), subir)); Pie(ref p.pieI, Vector3.Lerp(planoI, V(-0.09f, 0f, 0.18f), subir));
                    p.caida = 0.06f * subir; p.torsoX += 14f * subir + 2.5f * tiembla; p.torsoY += 20f - 8f * subir; p.cabezaY += -12f;
                    if (t > aviso) p.mostrar |= Bit(1);
                    break;
                }
                default:
                    Porte(f, t, 0f, ref p);
                    base.Atacar(f, t, ref p);
                    break;
            }
        }
    }
}
