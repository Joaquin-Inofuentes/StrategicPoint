using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Asalto: los que avanzan. Cada tipo se reconoce por lo que sobresale: rollo y bayoneta, morrales y abanico de granadas,
    // ariete, horquilla de tiro, falda de cintas y cajon de cohetes.
    // Las armas van en el pecho (o el piso) y las manos se llevan a ellas: asi la orientacion no depende del antebrazo.
    [FamiliaVida("asalto", "soldados")]
    public sealed class FamiliaAsalto : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        const uint P1 = 1u << 1, P2 = 1u << 2, P3 = 1u << 3, P4 = 1u << 4;

        // ------------------------------------------------------------------ equipo
        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            // Las manos se miden desde el medio de los hombros: s() pasa esas coordenadas al hueso del pecho.
            var raiz = e.HuesoDe(Hueso.Piso);
            ApagarArmaDelJuego(raiz);
            var d = raiz.InverseTransformVector((e.HuesoDe(Hueso.BrazoD).position + e.HuesoDe(Hueso.BrazoI).position) * 0.5f - e.HuesoDe(Hueso.Pecho).position) / e.H;
            Vector3 S(float x, float y, float z) => d + V(x, y, z);

            switch (f.Id)
            {
                case "asalto-01":   // rollo de manta atravesado, fusil con bayoneta larga y pala de zapa al muslo
                    e.Cilindro(Hueso.Pecho, 0.062f, 0.6f, S(0f, 0.035f, -0.085f), Tinta.Lona, V(0f, 0f, 90f), 10);
                    e.Cilindro(Hueso.Pecho, 0.068f, 0.035f, S(-0.17f, 0.035f, -0.085f), Tinta.Cuero, V(0f, 0f, 90f), 10);
                    e.Cilindro(Hueso.Pecho, 0.068f, 0.035f, S(0.17f, 0.035f, -0.085f), Tinta.Cuero, V(0f, 0f, 90f), 10);
                    e.Esfera(Hueso.Cabeza, 0.092f, V(0f, 0.075f, -0.005f), Tinta.Oliva);
                    e.Barra(Hueso.MusloI, V(-0.085f, 0.02f, 0f), V(-0.1f, -0.2f, 0.01f), 0.016f, Tinta.Madera);
                    e.Caja(Hueso.MusloI, 0.03f, 0.11f, 0.09f, V(-0.105f, -0.24f, 0.01f), Tinta.Metal);
                    e.Prop(1);   // fusil cruzado sobre el pecho
                    Fusil(e, S(0.14f, -0.24f, 0.12f), S(-0.15f, 0.09f, 0.11f), S(-0.33f, 0.29f, 0.1f));
                    e.Prop(2);   // fusil encarado
                    Fusil(e, S(0.08f, -0.03f, 0.05f), S(0.03f, 0.0f, 0.45f), S(0.02f, 0.01f, 0.72f));
                    e.SinProp();
                    break;

                case "asalto-02":   // morrales esfericos (silueta de pera) y abanico de cinco granadas de palo tras la nuca
                    e.Esfera(Hueso.Cadera, 0.13f, V(-0.2f, -0.05f, -0.02f), Tinta.Caqui);
                    e.Esfera(Hueso.Cadera, 0.13f, V(0.2f, -0.05f, -0.02f), Tinta.Caqui);
                    e.Caja(Hueso.Cadera, 0.3f, 0.035f, 0.14f, V(0f, 0.02f, 0f), Tinta.Cuero);
                    for (int i = -2; i <= 2; i++)
                    {
                        var dir = Quaternion.Euler(0f, 0f, -i * 30f) * Vector3.up;
                        var a = S(0f, 0.02f, -0.13f);
                        e.Barra(Hueso.Pecho, a, a + dir * 0.3f, 0.012f, Tinta.Madera);
                        e.Cilindro(Hueso.Pecho, 0.035f, 0.085f, a + dir * 0.32f, Tinta.OlivaOscuro, V(0f, 0f, -i * 30f));
                    }
                    e.Cono(Hueso.Cabeza, 0.095f, 0.07f, 0.06f, V(0f, 0.1f, 0f), Tinta.Marron);
                    e.Prop(1);   // granada de palo en la derecha
                    e.Cilindro(Hueso.ManoD, 0.014f, 0.13f, V(0f, 0f, 0f), Tinta.Madera);
                    e.Cilindro(Hueso.ManoD, 0.032f, 0.075f, V(0f, 0.09f, 0f), Tinta.OlivaOscuro);
                    e.SinProp();
                    e.Prop(3);   // pistola en la izquierda
                    e.Caja(Hueso.ManoI, 0.03f, 0.035f, 0.11f, V(0f, -0.015f, 0.045f), Tinta.Negro);
                    e.SinProp();
                    break;

                case "asalto-03":   // ariete atravesado tras la cintura, palanca de una a la espalda, visera cuadrada y escopeta corta
                    e.Barra(Hueso.Pecho, S(0.02f, -0.3f, -0.13f), S(0.02f, 0.26f, -0.14f), 0.018f, Tinta.GrisOscuro);
                    e.Caja(Hueso.Pecho, 0.09f, 0.03f, 0.03f, S(0.06f, 0.27f, -0.14f), Tinta.GrisOscuro, V(0f, 0f, 25f));
                    e.Caja(Hueso.Cabeza, 0.19f, 0.13f, 0.02f, V(0f, 0.035f, 0.11f), Tinta.Celeste);
                    e.Caja(Hueso.Cabeza, 0.2f, 0.07f, 0.19f, V(0f, 0.11f, -0.005f), Tinta.GrisOscuro, default, 0.02f);
                    e.Caja(Hueso.BrazoD, 0.11f, 0.08f, 0.13f, V(0.035f, 0f, 0f), Tinta.Gris, default, 0.02f);
                    e.Caja(Hueso.BrazoI, 0.11f, 0.08f, 0.13f, V(-0.035f, 0f, 0f), Tinta.Gris, default, 0.02f);
                    e.Prop(1);   // ariete a la cintura
                    e.Cilindro(Hueso.Cadera, 0.062f, 0.72f, V(0f, 0.02f, -0.15f), Tinta.Gris, V(0f, 0f, 90f), 10);
                    e.Cilindro(Hueso.Cadera, 0.08f, 0.06f, V(0.38f, 0.02f, -0.15f), Tinta.Negro, V(0f, 0f, 90f), 10);
                    e.Cilindro(Hueso.Cadera, 0.08f, 0.06f, V(-0.38f, 0.02f, -0.15f), Tinta.Negro, V(0f, 0f, 90f), 10);
                    e.Prop(2);   // ariete en las manos, al costado derecho, apuntando adelante
                    e.Cilindro(Hueso.Pecho, 0.062f, 0.72f, S(0.11f, -0.27f, 0.14f), Tinta.Gris, V(90f, 0f, 0f), 10);
                    e.Cilindro(Hueso.Pecho, 0.08f, 0.06f, S(0.11f, -0.27f, 0.52f), Tinta.Negro, V(90f, 0f, 0f), 10);
                    e.SinProp();
                    e.Prop(3);   // escopeta corta a la cadera
                    e.Caja(Hueso.Pecho, 0.05f, 0.07f, 0.14f, S(0.11f, -0.27f, 0.1f), Tinta.Madera);
                    e.Cilindro(Hueso.Pecho, 0.028f, 0.2f, S(0.11f, -0.255f, 0.26f), Tinta.Negro, V(90f, 0f, 0f));
                    e.SinProp();
                    break;

                case "asalto-04":   // horquilla de tiro en V desde el piso, fusil largo con mira gruesa y capucha puntiaguda
                    e.Cono(Hueso.Cabeza, 0.105f, 0f, 0.2f, V(0f, 0.16f, -0.02f), Tinta.Verde, V(-14f, 0f, 0f));
                    e.Cilindro(Hueso.Cabeza, 0.1f, 0.05f, V(0f, 0.07f, -0.02f), Tinta.Verde);
                    e.Caja(Hueso.Pecho, 0.24f, 0.2f, 0.04f, S(0f, -0.08f, -0.11f), Tinta.Verde);
                    e.Caja(Hueso.Cadera, 0.08f, 0.09f, 0.06f, V(0.14f, -0.02f, 0.04f), Tinta.Cuero);
                    e.Prop(1); Horquilla(e, 0f);
                    e.Prop(2); Horquilla(e, 0.09f);
                    e.Prop(3); Horquilla(e, 0.2f);
                    e.SinProp();
                    e.Caja(Hueso.Pecho, 0.045f, 0.075f, 0.2f, S(0.075f, -0.14f, 0.1f), Tinta.Madera, V(0f, -16f, 0f));
                    e.Barra(Hueso.Pecho, S(0.05f, -0.13f, 0.18f), S(-0.08f, -0.11f, 0.56f), 0.016f, Tinta.Negro);
                    e.Barra(Hueso.Pecho, S(0.07f, -0.085f, 0.09f), S(0.02f, -0.075f, 0.24f), 0.033f, Tinta.GrisOscuro, 8);
                    break;

                case "asalto-05":   // cintas en grandes lazos hasta las rodillas, cajon cuadrado al costado y cano con manija
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Lazo(e, S(s * 0.11f, 0.02f, 0.06f), S(s * 0.25f, -0.3f, 0.09f), S(s * 0.3f, -0.55f, 0.04f), S(s * 0.13f, -0.56f, 0.09f), S(s * 0.05f, -0.3f, 0.12f));
                        Lazo(e, S(s * 0.11f, 0.02f, -0.07f), S(s * 0.22f, -0.3f, -0.15f), S(s * 0.24f, -0.54f, -0.14f), S(s * 0.06f, -0.5f, -0.13f), S(s * 0.03f, -0.28f, -0.12f));
                    }
                    e.Caja(Hueso.Cadera, 0.14f, 0.15f, 0.14f, V(-0.21f, 0.02f, 0.06f), Tinta.OlivaOscuro);
                    e.Caja(Hueso.Pecho, 0.07f, 0.09f, 0.22f, S(0.09f, -0.27f, 0.09f), Tinta.Negro);
                    e.Cilindro(Hueso.Pecho, 0.033f, 0.34f, S(0.07f, -0.26f, 0.34f), Tinta.Metal, V(90f, 0f, 0f));
                    e.Barra(Hueso.Pecho, S(0.07f, -0.23f, 0.21f), S(0f, -0.18f, 0.25f), 0.014f, Tinta.Negro);
                    e.Barra(Hueso.Pecho, S(0f, -0.18f, 0.25f), S(0f, -0.18f, 0.33f), 0.014f, Tinta.Negro);
                    e.Barra(Hueso.Pecho, S(0.11f, -0.26f, 0.02f), S(-0.1f, 0.02f, 0.07f), 0.012f, Tinta.Cuero);
                    e.Caja(Hueso.Cabeza, 0.16f, 0.05f, 0.17f, V(0f, 0.095f, 0f), Tinta.Marron, default, 0.02f);
                    break;

                case "asalto-06":   // cajon de cuatro bocas al hombro, deflectoras a la espalda y orejeras grandes
                    for (int s = -1; s <= 1; s += 2)
                    {
                        e.Caja(Hueso.Pecho, 0.14f, 0.36f, 0.025f, S(s * 0.13f, -0.14f, -0.18f), Tinta.Metal, V(14f, s * 28f, 0f));
                        e.Cilindro(Hueso.Cabeza, 0.066f, 0.05f, V(s * 0.1f, 0.03f, 0f), Tinta.Naranja, V(0f, 0f, 90f), 10);
                    }
                    e.Barra(Hueso.Cabeza, V(-0.1f, 0.06f, 0f), V(0f, 0.13f, 0f), 0.014f, Tinta.Negro);
                    e.Barra(Hueso.Cabeza, V(0.1f, 0.06f, 0f), V(0f, 0.13f, 0f), 0.014f, Tinta.Negro);
                    e.Prop(1);   // cajon al hombro
                    e.Caja(Hueso.Pecho, 0.22f, 0.22f, 0.46f, S(0.2f, 0.11f, 0.02f), Tinta.Rojo);
                    for (int i = 0; i < 4; i++) e.Cilindro(Hueso.Pecho, 0.045f, 0.03f, S(0.2f + (i % 2 == 0 ? -0.052f : 0.052f), 0.11f + (i < 2 ? -0.052f : 0.052f), 0.26f), Tinta.Negro, V(90f, 0f, 0f));
                    e.Caja(Hueso.Pecho, 0.035f, 0.09f, 0.045f, S(0.15f, -0.04f, 0.13f), Tinta.Negro);
                    e.Prop(2);   // cajon apoyado en el piso para cargarlo
                    e.Caja(Hueso.Piso, 0.22f, 0.22f, 0.46f, V(0.06f, 0.11f, 0.4f), Tinta.Rojo);
                    for (int i = 0; i < 4; i++) e.Cilindro(Hueso.Piso, 0.045f, 0.03f, V(0.06f + (i % 2 == 0 ? -0.052f : 0.052f), 0.11f + (i < 2 ? -0.052f : 0.052f), 0.17f), Tinta.Negro, V(90f, 0f, 0f));
                    e.SinProp();
                    break;
            }
        }

        // El arma del juego cuelga de "WeaponVisual" (el modelo real es un hijo): se apagan sus dibujos para que no
        // se vea ademas de la propia.
        static void ApagarArmaDelJuego(Transform raiz)
        {
            foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                if (t.name == "WeaponVisual")
                    foreach (var r in t.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
        }

        static void Fusil(Equipo e, Vector3 culata, Vector3 boca, Vector3 punta)
        {
            var medio = Vector3.Lerp(culata, boca, 0.45f);
            e.Barra(Hueso.Pecho, culata, medio, 0.028f, Tinta.Madera);
            e.Barra(Hueso.Pecho, medio, boca, 0.017f, Tinta.GrisOscuro);
            e.Barra(Hueso.Pecho, boca, punta, 0.011f, Tinta.Metal, 4);
        }

        static void Horquilla(Equipo e, float alza)
        {
            e.Barra(Hueso.Piso, V(-0.07f, alza, 0.3f), V(-0.07f, alza + 0.6f, 0.28f), 0.017f, Tinta.Madera);
            e.Barra(Hueso.Piso, V(-0.07f, alza + 0.6f, 0.28f), V(-0.135f, alza + 0.72f, 0.28f), 0.015f, Tinta.Madera);
            e.Barra(Hueso.Piso, V(-0.07f, alza + 0.6f, 0.28f), V(-0.005f, alza + 0.72f, 0.28f), 0.015f, Tinta.Madera);
        }

        static void Lazo(Equipo e, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 f)
        {
            e.Barra(Hueso.Pecho, a, b, 0.024f, Tinta.Laton, 4); e.Barra(Hueso.Pecho, b, c, 0.024f, Tinta.Laton, 4);
            e.Barra(Hueso.Pecho, c, d, 0.024f, Tinta.Laton, 4); e.Barra(Hueso.Pecho, d, f, 0.024f, Tinta.Laton, 4);
        }

        // ------------------------------------------------------------------ fotogramas clave
        static readonly Vector3 PieD0 = new Vector3(0.07f, 0f, 0f), PieI0 = new Vector3(-0.07f, 0f, 0f);

        static PoseSoldado Clave(Vector3 manoD, Vector3 manoI, Vector3 pieD, Vector3 pieI, uint mostrar, float caida = 0f,
            float tx = 0f, float ty = 0f, float tz = 0f, float cx = 0f, float cy = 0f, float avance = 0f)
        {
            var p = new PoseSoldado { mostrar = mostrar, caida = caida, torsoX = tx, torsoY = ty, torsoZ = tz, cabezaX = cx, cabezaY = cy, avance = avance };
            p.manoD.Poner(manoD.x, manoD.y, manoD.z); p.manoI.Poner(manoI.x, manoI.y, manoI.z);
            p.pieD.Poner(pieD.x, pieD.y, pieD.z); p.pieI.Poner(pieI.x, pieI.y, pieI.z);
            return p;
        }

        // Encadena las claves con arranque y frenado suaves; 'u' va de 0 al ultimo tiempo. Sin saltos por construccion.
        static void Seguir(float[] tiempos, PoseSoldado[] claves, float u, ref PoseSoldado p)
        {
            int i = 0;
            while (i < tiempos.Length - 2 && u >= tiempos[i + 1]) i++;
            var r = PoseSoldado.Mezcla(claves[i], claves[i + 1], PoseSoldado.Tramo(u, tiempos[i], tiempos[i + 1]));
            r.torsoX += p.torsoX;   // el encorvado del tipo ya venia puesto
            p = r;
        }

        // ---- como lleva cada uno lo suyo (manos, torso y props; los pies los pone la marcha)
        static PoseSoldado Reposo(string id)
        {
            switch (id)
            {
                case "asalto-01": return Clave(V(0.07f, -0.16f, 0.13f), V(-0.06f, -0.02f, 0.13f), PieD0, PieI0, P1);
                case "asalto-02": return Clave(V(0.15f, 0.07f, 0.04f), V(-0.1f, -0.03f, 0.31f), PieD0, PieI0, P1 | P3);
                case "asalto-03": return Clave(V(0.11f, -0.27f, 0.1f), V(-0.13f, -0.27f, -0.11f), PieD0, PieI0, P1 | P3, 0f, 5f);
                case "asalto-04": return Clave(V(0.08f, -0.14f, 0.11f), V(-0.07f, -0.15f, 0.26f), PieD0, PieI0, P1);
                case "asalto-05": return Clave(V(0.11f, -0.28f, 0.08f), V(-0.02f, -0.2f, 0.24f), PieD0, PieI0, 0u, 0f, 4f, -8f, 0f, 0f, 8f);
                default: return Clave(V(0.15f, -0.07f, 0.13f), V(0.08f, 0.2f, 0.14f), PieD0, PieI0, P1, 0f, 0f, 0f, -4f);
            }
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            var r = Reposo(f.Id);
            r.pieD = default; r.pieI = default;
            r.torsoX += p.torsoX;
            p = r;
        }

        // ------------------------------------------------------------------ animaciones propias
        static readonly Vector3 RodillaD = new Vector3(0.09f, 0f, -0.2f), RodillaI = new Vector3(-0.1f, 0f, 0.13f);

        // SOL-07: rodilla en tierra y apunta, senala adelante, apoya la mano en el piso y da dos zancadas agachado.
        static PoseSoldado Encarado01 => Clave(V(0.07f, -0.04f, 0.13f), V(0.0f, -0.02f, 0.28f), RodillaD, RodillaI, P2, 0.2f, 6f, 16f, 0f, 2f, -14f);
        static readonly float[] t01 = { 0f, 0.13f, 0.3f, 0.42f, 0.54f, 0.66f, 0.78f, 0.88f, 1f };
        static readonly PoseSoldado[] k01 =
        {
            Reposo("asalto-01"),
            Encarado01,
            Encarado01,
            Clave(V(0.1f, -0.18f, 0.12f), V(-0.1f, 0.1f, 0.34f), RodillaD, RodillaI, P1, 0.18f, 4f, -12f, 0f, -10f),
            Clave(V(0.11f, -0.2f, 0.1f), V(-0.1f, -0.3f, 0.32f), V(0.09f, 0f, -0.24f), V(-0.1f, 0f, 0.12f), P1, 0.24f, 50f, 0f, 0f, 24f),
            Clave(V(0.14f, -0.08f, 0.2f), V(-0.14f, -0.24f, -0.04f), V(0.08f, 0f, -0.2f), V(-0.07f, 0.1f, 0.24f), P1, 0.12f, 30f, -12f, 0f, -18f),
            Clave(V(0.1f, -0.26f, -0.02f), V(-0.1f, -0.1f, 0.24f), V(0.07f, 0.1f, 0.26f), V(-0.07f, 0f, -0.18f), P1, 0.13f, 40f, 12f, 0f, 6f),
            Clave(V(0.08f, -0.18f, 0.12f), V(-0.07f, -0.06f, 0.14f), V(0.08f, 0f, 0.14f), V(-0.09f, 0f, -0.13f), P1, 0.19f, 26f, 0f, 0f, 20f),
            Reposo("asalto-01"),
        };

        // SOL-08: tira del seguro, cuenta tres cabeceos, lleva la derecha hasta la rodilla, lanza y se cubre la nuca.
        static readonly float[] t02 = { 0f, 0.09f, 0.4f, 0.59f, 0.73f, 0.85f, 0.93f, 1f };
        static readonly PoseSoldado[] k02 =
        {
            Reposo("asalto-02"),
            Clave(V(0.03f, -0.27f, 0.13f), V(-0.03f, -0.27f, 0.13f), PieD0, PieI0, P1, 0f, 6f, 0f, 0f, 14f),
            Clave(V(0.05f, -0.16f, 0.15f), V(-0.04f, -0.2f, 0.14f), V(0.08f, 0f, -0.04f), V(-0.08f, 0f, 0.06f), P1, 0.02f, 4f, 0f, 0f, 6f),
            Clave(V(0.2f, -0.4f, -0.14f), V(-0.08f, 0.04f, 0.33f), V(0.09f, 0f, -0.2f), V(-0.08f, 0f, 0.08f), P1, 0.12f, 6f, 40f, -12f, -6f, -32f, -0.05f),
            Clave(V(0.12f, 0.34f, 0.04f), V(-0.14f, -0.16f, 0.16f), V(0.09f, 0f, -0.2f), V(-0.08f, 0.06f, 0.26f), P1, 0.04f, -8f, 8f, 0f, -14f, -6f, 0.04f),
            Clave(V(-0.02f, 0.02f, 0.33f), V(-0.17f, -0.22f, -0.08f), V(0.09f, 0.05f, -0.2f), V(-0.08f, 0f, 0.3f), 0u, 0.1f, 32f, -30f, 0f, 0f, 24f, 0.1f),
            Clave(V(0.07f, 0.13f, -0.05f), V(-0.07f, 0.13f, -0.05f), V(0.12f, 0f, -0.18f), V(-0.11f, 0f, 0.18f), 0u, 0.28f, 58f, 0f, 0f, 26f),
            Reposo("asalto-02"),
        };

        // SOL-09: toma el ariete al costado, dos vaivenes cada vez mas amplios, tercer golpe con todo el cuerpo y rebote.
        static PoseSoldado Ariete(float avance, float ty, float tx, float cx, float caida)
            => Clave(V(0.15f, -0.24f, 0.02f), V(0.07f, -0.24f, 0.24f), V(0.16f, 0f, -0.1f), V(-0.16f, 0f, 0.12f), P2, caida, tx, ty, 0f, cx, -ty * 0.6f, avance);
        static readonly float[] t03 = { 0f, 0.12f, 0.24f, 0.35f, 0.49f, 0.63f, 0.73f, 0.86f, 1f };
        static readonly PoseSoldado[] k03 =
        {
            Reposo("asalto-03"),
            Ariete(0f, 8f, 12f, 16f, 0.06f),
            Ariete(-0.06f, 20f, 6f, 20f, 0.07f),
            Ariete(0.06f, -6f, 16f, 18f, 0.07f),
            Ariete(-0.11f, 34f, 2f, 24f, 0.09f),
            Ariete(0.15f, -16f, 30f, 26f, 0.1f),
            Ariete(0.02f, 6f, 6f, 6f, 0.05f),
            Ariete(0.01f, 6f, 12f, 16f, 0.06f),
            Reposo("asalto-03"),
        };

        // Un golpe suelto (0,9 s): es lo que hace contra la pared. Empieza y termina igual para encadenar golpes.
        static readonly float[] a03t = { 0f, 0.32f, 0.6f, 0.76f, 1f };
        static readonly PoseSoldado[] a03k =
        {
            Ariete(0f, 8f, 12f, 16f, 0.06f), Ariete(-0.11f, 32f, 2f, 24f, 0.09f), Ariete(0.15f, -16f, 30f, 26f, 0.1f),
            Ariete(0.02f, 6f, 6f, 6f, 0.05f), Ariete(0f, 8f, 12f, 16f, 0.06f),
        };

        // SOL-10: levanta la horquilla y la clava, desliza el fusil, gira la perilla y apoya la cabeza en la culata.
        static readonly Vector3 CruzadaD = new Vector3(-0.05f, 0f, -0.19f), CruzadaI = new Vector3(-0.09f, 0f, 0.1f);
        static readonly float[] t04 = { 0f, 0.08f, 0.2f, 0.25f, 0.3f, 0.42f, 0.55f, 0.72f, 0.82f, 0.9f, 1f };
        static readonly PoseSoldado[] k04 =
        {
            Reposo("asalto-04"),
            Clave(V(0.09f, -0.2f, 0.08f), V(-0.07f, -0.04f, 0.26f), PieD0, PieI0, P2, 0f, -2f, 0f, 0f, -6f),
            Clave(V(0.09f, -0.22f, 0.08f), V(-0.07f, 0.16f, 0.24f), PieD0, PieI0, P3, 0f, -6f, 0f, 0f, -18f),
            Clave(V(0.09f, -0.2f, 0.08f), V(-0.07f, 0.02f, 0.26f), PieD0, PieI0, P2, 0f, 0f, 0f, 0f, -4f),
            Clave(V(0.09f, -0.16f, 0.09f), V(-0.07f, -0.2f, 0.27f), PieD0, PieI0, P1, 0.05f, 12f, 0f, 0f, 14f),
            Clave(V(0.11f, -0.08f, 0.2f), V(-0.07f, -0.15f, 0.26f), CruzadaD, CruzadaI, P1, 0.15f, 4f),
            Clave(V(0.04f, -0.02f, 0.16f), V(-0.07f, -0.15f, 0.26f), CruzadaD, CruzadaI, P1, 0.15f, 4f, 6f, 0f, 4f),
            Clave(V(0.04f, -0.02f, 0.16f), V(-0.07f, -0.15f, 0.26f), CruzadaD, CruzadaI, P1, 0.15f, 4f, 6f, 0f, 4f),
            Clave(V(0.08f, -0.13f, 0.11f), V(-0.07f, -0.15f, 0.26f), CruzadaD, CruzadaI, P1, 0.17f, 16f, 14f, 9f, 18f, -26f),
            Clave(V(0.08f, -0.13f, 0.11f), V(-0.07f, -0.15f, 0.26f), CruzadaD, CruzadaI, P1, 0.17f, 16f, 14f, 9f, 18f, -26f),
            Reposo("asalto-04"),
        };

        // SOL-12: mira atras, se afirma, cuatro sacudidas cada vez mayores, paso atras, baja el cajon y lo carga.
        static readonly Vector3 FirmeD = new Vector3(0.05f, 0f, -0.18f), FirmeI = new Vector3(-0.06f, 0f, 0.16f);
        static PoseSoldado Cajon(float tx, Vector3 pieD, float avance = 0f, float caida = 0.04f)
            => Clave(V(0.15f, -0.07f, 0.13f), V(0.08f, 0.2f, 0.14f), pieD, FirmeI, P1, caida, tx, 0f, -4f, -tx * 0.4f, 0f, avance);
        static readonly float[] t06 = { 0f, 0.08f, 0.13f, 0.2f, 0.25f, 0.29f, 0.34f, 0.38f, 0.43f, 0.47f, 0.52f, 0.58f, 0.7f, 0.79f, 0.86f, 1f };
        static readonly PoseSoldado[] k06 =
        {
            Reposo("asalto-06"),
            Clave(V(0.15f, -0.07f, 0.13f), V(0.08f, 0.2f, 0.14f), PieD0, PieI0, P1, 0f, 0f, 42f, -4f, -4f, 70f),
            Clave(V(0.15f, -0.07f, 0.13f), V(0.08f, 0.2f, 0.14f), PieD0, PieI0, P1, 0f, 0f, 42f, -4f, 6f, 70f),
            Cajon(4f, FirmeD),
            Cajon(-9f, FirmeD), Cajon(0f, FirmeD),
            Cajon(-15f, FirmeD, -0.02f), Cajon(-2f, FirmeD),
            Cajon(-22f, FirmeD, -0.04f), Cajon(-4f, FirmeD),
            Cajon(-30f, FirmeD, -0.06f),
            Cajon(-8f, new Vector3(0.07f, 0f, -0.32f), -0.1f, 0.07f),
            Clave(V(0.1f, -0.3f, 0.27f), V(-0.05f, -0.3f, 0.27f), RodillaD, RodillaI, P2, 0.24f, 34f, 0f, 0f, 16f),
            Clave(V(0.1f, -0.16f, 0.1f), V(-0.02f, -0.3f, 0.3f), RodillaD, RodillaI, P2, 0.24f, 30f, 22f, 0f, 16f),
            Clave(V(0.07f, -0.31f, 0.28f), V(-0.14f, -0.16f, 0.06f), RodillaD, RodillaI, P2, 0.24f, 38f, -18f, 0f, 20f),
            Reposo("asalto-06"),
        };

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "asalto-01": return 3.0f; case "asalto-02": return 2.6f; case "asalto-03": return 2.2f;
                case "asalto-04": return 3.2f; case "asalto-05": return 1.6f; default: return 3.4f;
            }
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (f.Id)
            {
                case "asalto-01": Seguir(t01, k01, u, ref p); break;
                case "asalto-02": Granada(u, ref p); break;
                case "asalto-03": Seguir(t03, k03, u, ref p); break;
                case "asalto-04":
                {
                    Seguir(t04, k04, u, ref p);
                    // Dos dedos girando la perilla de la mira.
                    float gira = PoseSoldado.Tramo(u, 0.55f, 0.58f) - PoseSoldado.Tramo(u, 0.69f, 0.72f);
                    float a = (u - 0.55f) * Mathf.PI * 2f * 18f;
                    p.manoD.pos += new Vector3(Mathf.Cos(a) - 1f, Mathf.Sin(a), 0f) * (0.022f * gira);
                    break;
                }
                case "asalto-05": Barrer(u, 38f, 0f, ref p); break;
                default: Seguir(t06, k06, u, ref p); break;
            }
        }

        // Los tres cabeceos de la cuenta se suman sobre las claves.
        static void Granada(float u, ref PoseSoldado p)
        {
            Seguir(t02, k02, u, ref p);
            if (u > 0.14f && u < 0.44f) p.cabezaX += 22f * PoseSoldado.Onda01(u - 0.14f, 10f);
        }

        // SOL-11: barre con todo el torso, pasos cortos arrastrados de pies anchos y rebote; la cabeza queda al frente.
        // Con dos pasos de 0,8 s el pie apoyado retrocede a la velocidad a la que camina (1,1 m/s).
        static void Barrer(float u, float barrido, float golpe, ref PoseSoldado p)
        {
            float encorvado = p.torsoX;
            var r = Reposo("asalto-05");
            float giro = barrido * Mathf.Sin(u * Mathf.PI * 2f);
            float rebote = Mathf.Sin(u * Mathf.PI * 2f * 13f);   // 8 Hz, vueltas enteras para que el ciclo cierre
            r.torsoY += giro; r.cabezaY = -r.torsoY;
            r.torsoX += encorvado + 6f - 3f * golpe;
            r.caida = 0.075f + 0.008f * rebote;
            r.manoD.pos.y += 0.008f * rebote; r.manoI.pos.y += 0.008f * rebote;
            r.manoD.pos.z -= 0.02f * golpe; r.manoI.pos.z -= 0.02f * golpe;
            Arrastre(ref r.pieD, Mathf.Repeat(u * 2f, 1f), 0.13f);
            Arrastre(ref r.pieI, Mathf.Repeat(u * 2f + 0.5f, 1f), -0.13f);
            p = r;
        }

        static void Arrastre(ref PoseSoldado.Pie pie, float fase, float x)
        {
            const float medio = 0.12f;
            if (fase < 0.5f) { pie.Poner(x, 0f, medio - fase * 4f * medio); return; }
            float s = (fase - 0.5f) * 2f;
            pie.Poner(x, 0.03f * Mathf.Sin(s * Mathf.PI), Mathf.Lerp(-medio, medio, PoseSoldado.Suave(s)));
        }

        // ------------------------------------------------------------------ ataques
        public override float DuracionAtaque(FichaDeSoldado f)
        {
            switch (f.Id)
            {
                case "asalto-01": case "asalto-04": case "asalto-06": return 30f;   // se queda encarado mientras tira
                case "asalto-02": return 2.35f;                   // cocinado y lanzamiento: la suelta a los 1,95 s
                case "asalto-03": return 0.9f;                    // un golpe de ariete
                default: return 1.6f;                             // la marcha
            }
        }

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / Mathf.Max(0.1f, f.Aviso));
            switch (f.Id)
            {
                case "asalto-01":   // rodilla en tierra, fusil a la cara, retroceso a cada tiro
                {
                    float golpe = t > f.Aviso ? PoseSoldado.Onda01(t - f.Aviso, 4f) : 0f;
                    var arriba = Encarado01;
                    arriba.manoD.pos.z -= 0.025f * golpe; arriba.manoI.pos.z -= 0.025f * golpe; arriba.torsoX -= 6f * golpe;
                    Hacia(Reposo("asalto-01"), arriba, subir, ref p);
                    break;
                }
                case "asalto-02": Granada(Mathf.Clamp01(t / DuracionAtaque(f)), ref p); break;
                case "asalto-03": Seguir(a03t, a03k, Mathf.Repeat(t / DuracionAtaque(f), 1f), ref p); break;
                case "asalto-04":   // semiarrodillado sobre la horquilla, un solo tiro y vuelve a la mira
                {
                    float k = t - f.Aviso;
                    float golpe = k > 0f ? Mathf.Exp(-5f * k) * Mathf.Sin(Mathf.Min(k * 14f, Mathf.PI)) : 0f;
                    var mira = k04[8];
                    mira.manoD.pos.z -= 0.05f * golpe; mira.torsoX -= 14f * golpe; mira.cabezaX -= 8f * golpe;
                    Hacia(Reposo("asalto-04"), mira, subir, ref p);
                    break;
                }
                case "asalto-05":
                {
                    float u = Mathf.Repeat(t / DuracionAtaque(f), 1f);
                    Barrer(u, 9f, PoseSoldado.Onda01(t, 7.5f), ref p);
                    break;
                }
                default:   // cajon al hombro: se afirma y aguanta cuatro culatazos seguidos
                {
                    float golpe = 0f;
                    for (int i = 0; i < 4; i++)
                    {
                        float k = t - f.Aviso - i * 0.22f;
                        if (k > 0f) golpe += (1f + i * 0.5f) * Mathf.Exp(-9f * k) * Mathf.Sin(Mathf.Min(k * 16f, Mathf.PI));
                    }
                    var firme = Cajon(2f - 12f * golpe, FirmeD, -0.02f * golpe, 0.06f);
                    Hacia(Reposo("asalto-06"), firme, subir, ref p);
                    break;
                }
            }
        }

        static void Hacia(PoseSoldado desde, PoseSoldado hasta, float k, ref PoseSoldado p)
        {
            var r = PoseSoldado.Mezcla(desde, hasta, k);
            r.torsoX += p.torsoX;
            p = r;
        }
    }
}
