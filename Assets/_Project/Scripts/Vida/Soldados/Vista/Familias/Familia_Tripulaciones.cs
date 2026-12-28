using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Tripulaciones: gente sin su vehiculo (o con el). Cada tipo se reconoce por el pedazo de maquina que lleva encima.
    [FamiliaVida("tripulaciones", "soldados")]
    public sealed class FamiliaTripulaciones : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (f.Id)
            {
                case "tripulaciones-01": Tanquista(e); break;
                case "tripulaciones-02": Piloto(e); break;
                case "tripulaciones-03": Artillero(e); break;
                case "tripulaciones-04": Motociclista(e); break;
                case "tripulaciones-05": Botero(e); break;
                case "tripulaciones-06": Bulto(e); break;
            }
        }

        // Anillo ancho de eslabones cruzado al torso, periscopio en L y casco acolchado de orejas grandes.
        static void Tanquista(Equipo e)
        {
            const int n = 18;
            var inclinado = Quaternion.Euler(0f, 0f, 24f);
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n, r = a * Mathf.Deg2Rad;
                // Anillo por fuera del torso (el tanquista es ancho): los tramos de arriba y abajo adelantan, los de los lados no.
                var p = inclinado * V(Mathf.Cos(r) * 0.31f, Mathf.Sin(r) * 0.25f, 0f) + V(0f, -0.03f, 0f);
                p.z = Mathf.Lerp(0.19f, 0.07f, Mathf.Pow(Mathf.Abs(Mathf.Cos(r)), 3f));
                e.Caja(Hueso.Pecho, 0.095f, 0.055f, 0.065f, p, i % 2 == 0 ? Tinta.GrisOscuro : Tinta.Metal, V(0f, 0f, 24f + a + 90f));
            }
            e.Barra(Hueso.Pecho, V(-0.16f, 0f, -0.11f), V(-0.16f, 0.5f, -0.11f), 0.028f, Tinta.OlivaOscuro);
            e.Barra(Hueso.Pecho, V(-0.16f, 0.5f, -0.12f), V(-0.16f, 0.5f, 0.06f), 0.028f, Tinta.OlivaOscuro);
            e.Caja(Hueso.Pecho, 0.085f, 0.085f, 0.045f, V(-0.16f, 0.5f, 0.07f), Tinta.Negro);
            e.Caja(Hueso.Cabeza, 0.15f, 0.07f, 0.17f, V(0f, 0.1f, 0f), Tinta.Cuero, default, 0.03f);
            e.Caja(Hueso.Cabeza, 0.06f, 0.11f, 0.1f, V(0.11f, 0.04f, 0f), Tinta.Negro, default, 0.025f);
            e.Caja(Hueso.Cabeza, 0.06f, 0.11f, 0.1f, V(-0.11f, 0.04f, 0f), Tinta.Negro, default, 0.025f);
            e.Caja(Hueso.ManoD, 0.05f, 0.07f, 0.17f, V(0f, 0.01f, 0.05f), Tinta.Negro);
            e.Cilindro(Hueso.ManoD, 0.018f, 0.12f, V(0f, 0.02f, 0.18f), Tinta.Metal, V(90f, 0f, 0f));
            e.Caja(Hueso.ManoD, 0.03f, 0.12f, 0.035f, V(0f, -0.07f, 0.07f), Tinta.GrisOscuro);
            e.Prop(2);   // tramo de oruga entre las manos
            for (int i = 0; i < 6; i++) e.Caja(Hueso.ManoI, 0.06f, 0.09f, 0.045f, V(0.02f + i * 0.062f, -0.02f - (i == 0 || i == 5 ? 0f : 0.025f), 0.03f), Tinta.GrisOscuro);
            e.SinProp();
        }

        // Balsa redonda colgando detras de la cadera al piso, casco esferico con visera y mascarilla con tubo.
        static void Piloto(Equipo e)
        {
            const int n = 14;
            const float radio = 0.27f, cy = -0.22f;
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, b = (i + 1) * Mathf.PI * 2f / n;
                e.Barra(Hueso.Cadera, V(Mathf.Cos(a) * radio, cy + Mathf.Sin(a) * radio, -0.17f), V(Mathf.Cos(b) * radio, cy + Mathf.Sin(b) * radio, -0.17f), 0.052f, i % 2 == 0 ? Tinta.Amarillo : Tinta.Naranja);
            }
            e.Cilindro(Hueso.Cadera, radio * 0.9f, 0.015f, V(0f, cy, -0.17f), Tinta.Lona, V(90f, 0f, 0f), 12);
            e.Barra(Hueso.Pecho, V(-0.1f, 0.08f, 0.09f), V(-0.06f, -0.22f, -0.14f), 0.014f, Tinta.Cuero);
            e.Esfera(Hueso.Cabeza, 0.135f, V(0f, 0.065f, -0.01f), Tinta.Blanco);
            e.Caja(Hueso.Cabeza, 0.2f, 0.055f, 0.05f, V(0f, 0.075f, 0.11f), Tinta.Negro, V(-10f, 0f, 0f), 0.015f);
            e.Caja(Hueso.Cabeza, 0.09f, 0.075f, 0.07f, V(0f, -0.005f, 0.115f), Tinta.GrisOscuro, default, 0.02f);
            e.Barra(Hueso.Cabeza, V(0f, -0.03f, 0.13f), V(0.09f, -0.2f, 0.11f), 0.022f, Tinta.Goma);
            e.Caja(Hueso.ManoD, 0.04f, 0.09f, 0.05f, V(0f, -0.01f, 0.02f), Tinta.Negro);
            e.Cilindro(Hueso.ManoD, 0.034f, 0.14f, V(0f, 0.04f, 0.09f), Tinta.Naranja, V(90f, 0f, 0f));
        }

        // Poste de pivote delante con la ametralladora, canaleta de cinta curva, cabo al arnes y casco con microfono.
        static void Artillero(Equipo e)
        {
            e.Prop(1);
            e.Cilindro(Hueso.Piso, 0.028f, 0.6f, V(0f, 0.3f, 0.32f), Tinta.GrisOscuro);
            e.Cilindro(Hueso.Piso, 0.13f, 0.03f, V(0f, 0.015f, 0.32f), Tinta.Metal, default, 10);
            e.Caja(Hueso.Piso, 0.09f, 0.1f, 0.24f, V(0f, 0.64f, 0.34f), Tinta.Negro);
            e.Cilindro(Hueso.Piso, 0.022f, 0.36f, V(0f, 0.65f, 0.62f), Tinta.Metal, V(90f, 0f, 0f));
            e.Cilindro(Hueso.Piso, 0.038f, 0.14f, V(0f, 0.65f, 0.54f), Tinta.GrisOscuro, V(90f, 0f, 0f));
            e.Barra(Hueso.Piso, V(-0.07f, 0.62f, 0.23f), V(0.07f, 0.62f, 0.23f), 0.016f, Tinta.Negro);
            // canaleta: cajon al costado y tres tramos en curva hasta la recamara
            e.Caja(Hueso.Piso, 0.14f, 0.13f, 0.13f, V(-0.22f, 0.4f, 0.32f), Tinta.OlivaOscuro);
            e.Barra(Hueso.Piso, V(-0.2f, 0.47f, 0.32f), V(-0.19f, 0.57f, 0.33f), 0.026f, Tinta.Laton);
            e.Barra(Hueso.Piso, V(-0.19f, 0.57f, 0.33f), V(-0.13f, 0.66f, 0.34f), 0.026f, Tinta.Laton);
            e.Barra(Hueso.Piso, V(-0.13f, 0.66f, 0.34f), V(-0.04f, 0.68f, 0.34f), 0.026f, Tinta.Laton);
            e.SinProp();
            e.Barra(Hueso.Cadera, V(0f, 0.02f, 0.08f), V(0f, -0.03f, 0.3f), 0.01f, Tinta.Amarillo);
            e.Caja(Hueso.Cadera, 0.22f, 0.07f, 0.16f, V(0f, 0f, 0f), Tinta.Cuero);
            e.Caja(Hueso.Cabeza, 0.17f, 0.08f, 0.19f, V(0f, 0.095f, -0.005f), Tinta.Oliva, default, 0.035f);
            e.Barra(Hueso.Cabeza, V(0.095f, 0.05f, 0f), V(0.02f, -0.01f, 0.12f), 0.008f, Tinta.Negro);
            e.Esfera(Hueso.Cabeza, 0.022f, V(0.015f, -0.012f, 0.125f), Tinta.Negro);
        }

        // Moto de 1,8 m (cuelga de la cadera: se inclina y derrapa con el jinete), casco integral y bufanda al viento.
        static void Motociclista(Equipo e)
        {
            const float piso = -0.52f;   // del hueso de la cadera al suelo
            for (int s = -1; s <= 1; s += 2)
            {
                float z = s * 0.37f;
                e.Cilindro(Hueso.Cadera, 0.165f, 0.07f, V(0f, piso + 0.168f, z), Tinta.Goma, V(0f, 0f, 90f), 12);
                e.Cilindro(Hueso.Cadera, 0.07f, 0.09f, V(0f, piso + 0.168f, z), Tinta.Metal, V(0f, 0f, 90f), 10);
                e.Caja(Hueso.Cadera, 0.085f, 0.03f, 0.22f, V(0f, piso + 0.355f, z), Tinta.Rojo);
            }
            e.Caja(Hueso.Cadera, 0.1f, 0.13f, 0.34f, V(0f, piso + 0.23f, 0.02f), Tinta.GrisOscuro);
            e.Caja(Hueso.Cadera, 0.11f, 0.11f, 0.2f, V(0f, piso + 0.4f, 0.17f), Tinta.Rojo, default, 0.035f);
            e.Caja(Hueso.Cadera, 0.085f, 0.055f, 0.34f, V(0f, piso + 0.41f, -0.11f), Tinta.Negro, default, 0.02f);
            e.Barra(Hueso.Cadera, V(0f, piso + 0.17f, 0.37f), V(0f, piso + 0.6f, 0.24f), 0.024f, Tinta.Metal);
            e.Barra(Hueso.Cadera, V(-0.17f, piso + 0.62f, 0.22f), V(0.17f, piso + 0.62f, 0.22f), 0.017f, Tinta.Metal);
            e.Cilindro(Hueso.Cadera, 0.065f, 0.07f, V(0f, piso + 0.52f, 0.3f), Tinta.Amarillo, V(90f, 0f, 0f), 10, true);
            e.Cilindro(Hueso.Cadera, 0.033f, 0.4f, V(0.085f, piso + 0.17f, -0.24f), Tinta.Metal, V(90f, 0f, 0f));
            e.Esfera(Hueso.Cabeza, 0.125f, V(0f, 0.055f, 0.005f), Tinta.Rojo);
            e.Caja(Hueso.Cabeza, 0.17f, 0.05f, 0.04f, V(0f, 0.065f, 0.11f), Tinta.Celeste);
            e.Cilindro(Hueso.Pecho, 0.075f, 0.055f, V(0f, 0.13f, 0.01f), Tinta.Blanco);
            e.Barra(Hueso.Pecho, V(0.03f, 0.13f, -0.06f), V(0.07f, 0.16f, -0.32f), 0.025f, Tinta.Blanco);
            e.Barra(Hueso.Pecho, V(0.07f, 0.16f, -0.32f), V(0.02f, 0.1f, -0.55f), 0.02f, Tinta.Blanco);
            e.Caja(Hueso.ManoD, 0.045f, 0.06f, 0.15f, V(0f, 0.01f, 0.05f), Tinta.Negro);
            e.Caja(Hueso.ManoD, 0.028f, 0.1f, 0.03f, V(0f, -0.055f, 0.06f), Tinta.GrisOscuro);
        }

        // Casco de bote visto desde adentro: quilla arriba, tablas en pendiente y puntas. (cx, cy, cz) = centro de las bordas.
        static void Casco(Equipo e, Hueso h, Vector3 c, Vector3 giro)
        {
            var q = Quaternion.Euler(giro);
            void Tabla(float x, float y, float z, Vector3 pos, Tinta t, Vector3 g) => e.Caja(h, x, y, z, c + q * pos, t, (q * Quaternion.Euler(g)).eulerAngles);
            Tabla(0.2f, 0.035f, 1.0f, V(0f, 0.19f, 0f), Tinta.Azul, default);
            Tabla(0.035f, 0.03f, 1.2f, V(0f, 0.22f, 0f), Tinta.Madera, default);
            for (int s = -1; s <= 1; s += 2)
            {
                Tabla(0.19f, 0.03f, 1.05f, V(s * 0.17f, 0.13f, 0f), Tinta.Azul, V(0f, 0f, -s * 38f));
                Tabla(0.035f, 0.05f, 1.05f, V(s * 0.25f, 0.045f, 0f), Tinta.Madera, default);
                for (int z = -1; z <= 1; z += 2)
                {
                    Tabla(0.035f, 0.05f, 0.38f, V(s * 0.125f, 0.05f, z * 0.67f), Tinta.Madera, V(0f, -s * z * 42f, 0f));
                    Tabla(0.14f, 0.03f, 0.36f, V(s * 0.075f, 0.13f, z * 0.62f), Tinta.Azul, V(z * 8f, -s * z * 24f, -s * 34f));
                }
            }
        }

        // Bote invertido de 2,5 m sobre la cabeza y hombros, remo atravesado.
        static void Botero(Equipo e)
        {
            e.Prop(3);
            Casco(e, Hueso.Pecho, V(0f, 0.24f, 0.02f), default);
            e.Barra(Hueso.Pecho, V(-0.55f, 0.2f, -0.1f), V(0.45f, 0.2f, -0.1f), 0.017f, Tinta.Madera);
            e.Caja(Hueso.Pecho, 0.22f, 0.025f, 0.09f, V(0.55f, 0.2f, -0.1f), Tinta.Madera);
            e.SinProp();
            e.Caja(Hueso.Pecho, 0.24f, 0.13f, 0.08f, V(0f, -0.02f, 0.09f), Tinta.Naranja, default, 0.03f);
            e.Cono(Hueso.Cabeza, 0.14f, 0.07f, 0.055f, V(0f, 0.11f, 0f), Tinta.Blanco);
            e.Prop(4);   // el bote apoyado de canto en el piso y el remo de puntal
            Casco(e, Hueso.Piso, V(-0.48f, 0.27f, 0.05f), V(0f, 0f, 82f));
            e.Barra(Hueso.Piso, V(0.1f, 0f, 0.32f), V(-0.4f, 0.5f, 0.2f), 0.017f, Tinta.Madera);
            e.SinProp();
        }

        // Contenedor de 80 cm a la espalda sobre dos patines hasta las pantorrillas, paracaidas enrollado y cintas.
        static void Bulto(Equipo e)
        {
            e.Prop(1);
            e.Caja(Hueso.Pecho, 0.44f, 0.42f, 0.36f, V(0f, 0.02f, -0.3f), Tinta.Caqui, default, 0.03f);
            e.Caja(Hueso.Pecho, 0.46f, 0.05f, 0.38f, V(0f, 0.02f, -0.3f), Tinta.OlivaOscuro);
            e.Caja(Hueso.Pecho, 0.05f, 0.44f, 0.38f, V(0f, 0.02f, -0.3f), Tinta.OlivaOscuro);
            e.Cilindro(Hueso.Pecho, 0.095f, 0.4f, V(0f, 0.31f, -0.3f), Tinta.Naranja, V(0f, 0f, 90f), 10);
            e.Barra(Hueso.Pecho, V(0.16f, 0.3f, -0.4f), V(0.24f, -0.15f, -0.5f), 0.012f, Tinta.Blanco);
            e.Barra(Hueso.Pecho, V(-0.14f, 0.3f, -0.4f), V(-0.27f, -0.22f, -0.47f), 0.012f, Tinta.Blanco);
            e.SinProp();
            for (int s = -1; s <= 1; s += 2)
            {
                e.Barra(Hueso.Pecho, V(s * 0.17f, -0.1f, -0.2f), V(s * 0.19f, -0.56f, -0.2f), 0.024f, Tinta.Metal);
                e.Barra(Hueso.Pecho, V(s * 0.19f, -0.56f, -0.2f), V(s * 0.19f, -0.6f, -0.34f), 0.024f, Tinta.Metal);
                e.Barra(Hueso.Pecho, V(s * 0.09f, 0.14f, 0.02f), V(s * 0.08f, -0.12f, 0.11f), 0.018f, Tinta.Cuero);
            }
            e.Caja(Hueso.Pecho, 0.2f, 0.035f, 0.025f, V(0f, 0.01f, 0.115f), Tinta.Cuero);
            e.Caja(Hueso.Cabeza, 0.16f, 0.07f, 0.18f, V(0f, 0.095f, 0f), Tinta.Oliva, default, 0.03f);
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            switch (f.Id)
            {
                case "tripulaciones-01": p.manoD.Poner(0.15f, -0.2f, 0.11f); p.manoI.Poner(-0.17f, 0.05f, 0.03f); break;
                case "tripulaciones-02": p.manoD.Poner(0.15f, -0.13f, 0.15f); p.manoI.Poner(-0.08f, -0.09f, 0.1f); break;
                case "tripulaciones-03": p.manoD.Poner(0.07f, -0.09f, 0.21f); p.manoI.Poner(-0.07f, -0.09f, 0.21f); p.mostrar |= 1u << 1; break;
                case "tripulaciones-04": p.manoD.Poner(0.13f, -0.13f, 0.17f); p.manoI.Poner(-0.14f, -0.15f, 0.17f); break;
                case "tripulaciones-05": p.manoD.Poner(0.2f, 0.19f, 0.07f); p.manoI.Poner(-0.2f, 0.19f, 0.07f); p.mostrar |= 1u << 3; break;
                case "tripulaciones-06": p.manoD.Poner(0.07f, -0.02f, 0.14f); p.manoI.Poner(-0.07f, -0.02f, 0.14f); p.torsoX += 14f; p.mostrar |= 1u << 1; break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "tripulaciones-01": return 3.4f; case "tripulaciones-02": return 2.6f; case "tripulaciones-03": return 2.0f;
                case "tripulaciones-04": return 2.2f; case "tripulaciones-05": return 3.2f; default: return 2.8f;
            }
        }

        static Vector3 Entre(Vector3 a, Vector3 b, float k) => Vector3.Lerp(a, b, k);
        static void Mano(ref PoseSoldado.Mano m, Vector3 v) => m.Poner(v.x, v.y, v.z);

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "tripulaciones-01": Colgar(u, ref p); break;
                case "tripulaciones-02": Bengala(u, ref p); break;
                case "tripulaciones-03": Pivotar(u, ref p); break;
                case "tripulaciones-04": Derrapar(u, ref p); break;
                case "tripulaciones-05": Volcar(u, ref p); break;
                case "tripulaciones-06": Catapultar(u, ref p); break;
            }
        }

        // Alza el tramo desde las rodillas, lo lleva en pendulo, lo engancha a dos golpes y mira por el periscopio.
        static void Colgar(float u, ref PoseSoldado p)
        {
            float baja = PoseSoldado.Tramo(u, 0f, 0.14f) - PoseSoldado.Tramo(u, 0.18f, 0.34f);
            float alza = PoseSoldado.Tramo(u, 0.18f, 0.34f) - PoseSoldado.Tramo(u, 0.66f, 0.74f);
            float pendulo = u > 0.3f && u < 0.54f ? PoseSoldado.Onda((u - 0.3f) / 0.24f, 1f) : 0f;
            float golpes = u > 0.54f && u < 0.66f ? PoseSoldado.Onda01((u - 0.54f) / 0.12f, 2f) : 0f;
            float mira = PoseSoldado.Tramo(u, 0.72f, 0.8f) - PoseSoldado.Tramo(u, 0.94f, 1f);
            var reposoD = V(0.15f, -0.2f, 0.11f); var reposoI = V(-0.17f, 0.05f, 0.03f);
            var d = Entre(reposoD, V(0.12f, -0.34f, 0.17f), baja); d = Entre(d, V(0.1f + 0.16f * pendulo, -0.02f, 0.24f + 0.07f * golpes), alza);
            var i = Entre(reposoI, V(-0.12f, -0.34f, 0.17f), baja); i = Entre(i, V(-0.14f + 0.16f * pendulo, -0.02f, 0.24f + 0.07f * golpes), alza);
            i = Entre(i, V(-0.13f, 0.14f, 0.09f), mira);
            Mano(ref p.manoD, d); Mano(ref p.manoI, i);
            p.caida = 0.17f * baja;
            p.pieD.Poner(0.14f, 0f, -0.05f); p.pieI.Poner(-0.14f, 0f, 0.08f);
            p.torsoX = 34f * baja - 8f * alza + 6f * golpes + 14f * mira;
            p.torsoZ = -13f * pendulo;
            p.torsoY = 55f * mira * PoseSoldado.Onda(Mathf.InverseLerp(0.74f, 0.98f, u), 1f);
            p.cabezaX = 18f * baja + 20f * mira;
            if (u > 0.08f && u < 0.64f) p.mostrar |= 1u << 2;
        }

        // Brazo al cenit, retroceso, sigue la luz con la vista y agita los dos brazos en tijera saltando dos veces.
        static void Bengala(float u, ref PoseSoldado p)
        {
            float sube = PoseSoldado.Tramo(u, 0f, 0.2f);
            float retro = PoseSoldado.Tramo(u, 0.26f, 0.31f) - PoseSoldado.Tramo(u, 0.34f, 0.46f);
            float agita = PoseSoldado.Tramo(u, 0.46f, 0.54f) - PoseSoldado.Tramo(u, 0.9f, 1f);
            var reposoD = V(0.15f, -0.13f, 0.15f); var reposoI = V(-0.08f, -0.09f, 0.1f);
            var d = Entre(reposoD, V(0.09f, 0.36f, 0.03f), sube);
            d = Entre(d, V(0.17f, 0.17f, 0.11f), retro);
            float k = Mathf.InverseLerp(0.48f, 0.92f, u);
            float tijera = PoseSoldado.Onda(k, 3f);
            d = Entre(d, V(0.07f + 0.19f * tijera, 0.3f - 0.05f * tijera, 0.04f), agita);
            var i = Entre(reposoI, V(-0.07f - 0.19f * tijera, 0.3f - 0.05f * tijera, 0.04f), agita);
            Mano(ref p.manoD, d); Mano(ref p.manoI, i);
            float salto = k > 0f && k < 1f ? Mathf.Abs(Mathf.Sin(k * Mathf.PI * 2f)) * agita : 0f;
            p.caida = -0.07f * salto;
            p.pieD.Poner(0.09f + 0.05f * salto, 0.085f * salto, -0.02f); p.pieI.Poner(-0.09f - 0.05f * salto, 0.085f * salto, 0.02f);
            p.cabezaX = -30f * (PoseSoldado.Tramo(u, 0.14f, 0.3f) - PoseSoldado.Tramo(u, 0.86f, 1f));
            p.torsoX = -10f * retro - 5f * agita;
        }

        // Colgado hacia atras del arnes, camina en arco cruzando los pies y tira de la palanca de carga hacia la cadera.
        static void Pivotar(float u, ref PoseSoldado p)
        {
            float arco = PoseSoldado.Onda(u, 1f);
            float tiron = PoseSoldado.Tramo(u, 0.55f, 0.66f) - PoseSoldado.Tramo(u, 0.7f, 0.85f);
            p.mostrar |= 1u << 1;
            p.lado = 0.14f * arco; p.avance = -0.04f; p.caida = 0.05f;
            float paso = PoseSoldado.Onda(u, 2f);
            p.pieD.Poner(0.08f + 0.14f * arco - 0.09f * paso, 0.055f * Mathf.Max(0f, PoseSoldado.Onda(u + 0.125f, 2f)), -0.08f + 0.07f * paso);
            p.pieI.Poner(-0.08f + 0.14f * arco + 0.09f * paso, 0.055f * Mathf.Max(0f, -PoseSoldado.Onda(u + 0.125f, 2f)), -0.08f - 0.07f * paso);
            p.torsoX = -15f; p.torsoY = -30f * arco; p.cabezaY = 25f * arco + 20f * tiron; p.cabezaX = 8f; p.torsoZ = 9f * arco;
            var d = Entre(V(0.08f - 0.1f * arco, -0.08f, 0.22f), V(0.16f, -0.24f, 0.01f), tiron);
            Mano(ref p.manoD, d); Mano(ref p.manoI, V(-0.07f - 0.1f * arco, -0.08f, 0.22f));
        }

        // Sentado: pies en los estribos, manubrio con la izquierda.
        static void Montado(ref PoseSoldado p, float k)
        {
            p.pieD.Poner(0.12f, 0.12f, 0.1f, k); p.pieI.Poner(-0.12f, 0.12f, 0.1f, k);
        }

        // Acelera, derrapa tumbado con la pierna interior al piso, levanta la rueda delantera y cae.
        static void Derrapar(float u, ref PoseSoldado p)
        {
            float acel = PoseSoldado.Tramo(u, 0f, 0.1f) - PoseSoldado.Tramo(u, 0.2f, 0.28f);
            float derrape = PoseSoldado.Tramo(u, 0.2f, 0.34f) - PoseSoldado.Tramo(u, 0.48f, 0.6f);
            float rueda = PoseSoldado.Tramo(u, 0.6f, 0.72f) - PoseSoldado.Tramo(u, 0.82f, 0.9f);
            float cae = u > 0.88f ? Mathf.Sin((u - 0.88f) / 0.12f * Mathf.PI) : 0f;
            Montado(ref p, 1f);
            p.rolido = -30f * derrape; p.cabeceo = -24f * rueda; p.caida = -0.13f * rueda + 0.05f * cae;
            p.pieI.Poner(-0.12f - 0.24f * derrape, 0.12f * (1f - derrape) + 0.16f * rueda, 0.1f + 0.04f * derrape);
            p.pieD.Poner(0.12f - 0.2f * derrape, 0.12f + 0.05f * derrape + 0.16f * rueda, 0.1f);
            p.torsoX = 24f * acel - 20f * rueda + 18f * cae; p.torsoZ = -14f * derrape; p.cabezaY = 30f * derrape; p.cabezaX = -10f * acel;
            float giroDeMuneca = acel * PoseSoldado.Onda(u, 10f);
            var d = V(0.13f, -0.13f + 0.03f * giroDeMuneca, 0.17f);
            Mano(ref p.manoD, Entre(d, V(0.24f, 0.12f, 0.06f), derrape));
            Mano(ref p.manoI, V(-0.14f, -0.15f, 0.17f));
        }

        // Rueda el bote de la cabeza a un costado, se mete en cuclillas, alza la borda con el remo y asoma.
        static void Volcar(float u, ref PoseSoldado p)
        {
            float rueda = PoseSoldado.Tramo(u, 0.02f, 0.34f) - PoseSoldado.Tramo(u, 0.9f, 1f);
            float mete = PoseSoldado.Tramo(u, 0.38f, 0.52f) - PoseSoldado.Tramo(u, 0.86f, 0.96f);
            float puntal = PoseSoldado.Tramo(u, 0.52f, 0.64f) - PoseSoldado.Tramo(u, 0.84f, 0.92f);
            float asoma = PoseSoldado.Tramo(u, 0.66f, 0.74f) - PoseSoldado.Tramo(u, 0.8f, 0.88f);
            var d = Entre(V(0.2f, 0.19f, 0.07f), V(-0.12f, -0.2f, 0.18f), rueda);
            var i = Entre(V(-0.2f, 0.19f, 0.07f), V(-0.34f, 0.02f, 0.08f), rueda);
            d = Entre(d, V(0.12f, 0.2f, 0.14f), puntal); i = Entre(i, V(-0.16f, -0.16f, 0.14f), puntal);
            Mano(ref p.manoD, d); Mano(ref p.manoI, i);
            p.torsoZ = 34f * (rueda - mete); p.torsoY = -28f * (rueda - mete);
            p.torsoX = 22f * mete - 16f * asoma;
            p.caida = 0.23f * mete - 0.06f * asoma;
            p.lado = -0.07f * mete;
            p.pieD.Poner(0.15f, 0f, -0.12f * mete); p.pieI.Poner(-0.14f - 0.03f * mete, 0f, 0.1f * mete);
            p.cabezaY = 40f * asoma; p.cabezaX = -18f * asoma + 14f * (mete - asoma);
            p.mostrar |= u < 0.34f || u > 0.93f ? 1u << 3 : 1u << 4;
        }

        // De espaldas al destino: flexiona, catapulta por encima de la cabeza con salto, pulgar arriba y molinete.
        static void Catapultar(float u, ref PoseSoldado p)
        {
            float flexiona = PoseSoldado.Tramo(u, 0f, 0.22f) - PoseSoldado.Tramo(u, 0.3f, 0.42f);
            float empuja = PoseSoldado.Tramo(u, 0.3f, 0.44f) - PoseSoldado.Tramo(u, 0.56f, 0.64f);
            float salto = u > 0.36f && u < 0.56f ? Mathf.Sin((u - 0.36f) / 0.2f * Mathf.PI) : 0f;
            float molinete = PoseSoldado.Tramo(u, 0.6f, 0.68f) - PoseSoldado.Tramo(u, 0.92f, 1f);
            var reposoD = V(0.07f, -0.02f, 0.14f); var reposoI = V(-0.07f, -0.02f, 0.14f);
            var d = Entre(reposoD, V(0.14f, -0.24f, 0.12f), flexiona); d = Entre(d, V(0.11f, 0.3f, -0.18f), empuja);
            var i = Entre(reposoI, V(-0.14f, -0.24f, 0.12f), flexiona); i = Entre(i, V(-0.11f, 0.3f, -0.18f), empuja);
            float vuelta = Mathf.InverseLerp(0.62f, 0.94f, u) * Mathf.PI * 4f;
            d = Entre(d, V(0.2f + 0.13f * Mathf.Sin(vuelta), 0.13f + 0.13f * Mathf.Cos(vuelta), 0.17f), molinete);
            i = Entre(i, V(-0.13f, 0.02f, 0.2f), molinete);
            Mano(ref p.manoD, d); Mano(ref p.manoI, i);
            p.caida = 0.18f * flexiona - 0.11f * salto;
            p.pieD.Poner(0.12f, 0.12f * salto, -0.03f - 0.06f * salto); p.pieI.Poner(-0.12f, 0.12f * salto, 0.03f - 0.06f * salto);
            p.torsoX = 14f * (1f - empuja) + 26f * flexiona - 30f * empuja;
            p.cabezaX = -24f * empuja; p.cabezaY = 35f * molinete;
            if (u < 0.42f || u > 0.96f) p.mostrar |= 1u << 1;
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 6f)) * Mathf.Clamp01((DuracionAtaque(f) - t) * 4f) : 0f;
            switch (f.Id)
            {
                case "tripulaciones-01":   // subfusil a la cadera, agazapado, la izquierda no suelta el periscopio
                    p.pieD.Poner(0.14f, 0f, -0.1f, subir); p.pieI.Poner(-0.13f, 0f, 0.1f, subir); p.caida = 0.07f * subir;
                    p.manoD.Poner(0.11f, -0.17f, 0.2f - 0.04f * golpe, subir); p.manoI.Poner(-0.17f, 0.05f, 0.03f);
                    p.torsoX += 10f * subir - 5f * golpe;
                    break;
                case "tripulaciones-02":   // pistola a una mano, de perfil
                    p.manoD.Poner(0.08f, 0.04f + 0.04f * golpe, 0.3f, subir); p.manoI.Poner(-0.08f, -0.09f, 0.1f);
                    p.torsoY += -28f * subir; p.cabezaY += 24f * subir; p.torsoX -= 6f * golpe;
                    break;
                case "tripulaciones-03":
                    p.mostrar |= 1u << 1;
                    p.pieD.Poner(0.13f, 0f, -0.14f, subir); p.pieI.Poner(-0.13f, 0f, 0.04f, subir); p.caida = 0.05f * subir;
                    p.manoD.Poner(0.06f, -0.08f, 0.22f - 0.02f * golpe); p.manoI.Poner(-0.06f, -0.08f, 0.22f - 0.02f * golpe);
                    p.torsoX += -9f * subir + 3f * golpe; p.torsoZ += 2f * golpe;
                    break;
                case "tripulaciones-04":   // montado: manubrio con la izquierda, subfusil extendido con la derecha
                    Montado(ref p, 1f);
                    p.torsoX += 8f;
                    p.manoI.Poner(-0.13f, -0.16f, 0.18f);
                    p.manoD.Poner(Mathf.Lerp(0.13f, 0.15f, subir), Mathf.Lerp(-0.13f, 0.02f, subir), Mathf.Lerp(0.17f, 0.27f, subir) - 0.03f * golpe);
                    break;
                case "tripulaciones-05":   // en cuclillas bajo el casco, apuntalando con el remo y tirando un remazo
                    p.caida = 0.2f * subir; p.pieD.Poner(0.15f, 0f, -0.1f, subir); p.pieI.Poner(-0.15f, 0f, 0.1f, subir);
                    p.manoI.Poner(-0.14f, 0.24f, 0.08f, subir); p.manoD.Poner(0.12f, -0.1f, 0.14f + 0.16f * golpe, subir);
                    p.torsoX += 16f * subir + 10f * golpe; p.cabezaX += -12f * subir;
                    break;
                default:
                    Encarar(ref p, subir, golpe);
                    break;
            }
        }
    }
}
