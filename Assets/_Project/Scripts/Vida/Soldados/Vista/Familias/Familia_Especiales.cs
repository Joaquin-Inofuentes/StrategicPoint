using System;
using UnityEngine;
using SP.Vida;

namespace SP.Vida.Tropa
{
    // Especiales: cada uno se reconoce por un objeto que nadie mas carga (paves curvo, perro, traje, pertiga, gorro de piel, lampara).
    // Los bits de prop 3, 4 y 5 del guia son el perro que lleva atado (el controlador los oculta cuando lo suelta).
    [FamiliaVida("especiales", "soldados")]
    public sealed class FamiliaEspeciales : FamiliaDeVista
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float T(float u, float a, float b) => PoseSoldado.Tramo(u, a, b);

        // Donde quedan las manos al llevar el equipo (desde el centro del pecho, en H). El equipo de mano se modela en esta pose.
        static readonly Vector3[] ManoDer = { V(0.17f, -0.2f, 0.02f), V(0.14f, -0.15f, 0.17f), V(0.19f, -0.16f, 0.2f), V(0.14f, -0.12f, 0.05f), V(0.17f, -0.19f, 0.05f), V(0.12f, -0.22f, -0.11f) };
        static readonly Vector3[] ManoIzq = { V(-0.05f, -0.12f, 0.22f), V(-0.12f, -0.06f, 0.2f), V(-0.19f, -0.16f, 0.2f), V(0.02f, -0.11f, 0.22f), V(-0.15f, -0.27f, 0.01f), V(-0.12f, -0.23f, -0.11f) };

        static readonly Vector3 PistolaD = V(0.08f, 0.04f, 0.34f), PistolaI = V(-0.05f, 0.0f, 0.18f);
        static readonly Vector3 FusilD = V(0.08f, 0.03f, 0.16f), FusilI = V(0.02f, 0.05f, 0.3f);
        const int Avances = 7, AvanceDePorte = 2, PrimeraPertiga = 8;
        const float PasoDePertiga = 0.075f;

        // La pertiga que corresponde a donde esta la mano.
        static uint Pertiga(in PoseSoldado q) => 1u << (PrimeraPertiga + Mathf.Clamp(AvanceDePorte + Mathf.RoundToInt((q.manoD.pos.z - ManoDer[3].z) / PasoDePertiga), 0, Avances - 1));

        static int Indice(FichaDeSoldado f) => Mathf.Clamp(f.Id[f.Id.Length - 1] - '1', 0, 5);

        // Arma el equipo de las manos con los brazos ya en la pose en que se llevan: las medidas quedan en el espacio del soldado.
        static void EnPose(Equipo e, int i, Action armar) => EnPose(e, ManoDer[i], ManoIzq[i], 0f, armar);

        static void EnPose(Equipo e, Vector3 manoD, Vector3 manoI, float torsoY, Action armar)
        {
            var raiz = e.HuesoDe(Hueso.Piso);
            Transform bd = e.HuesoDe(Hueso.BrazoD), ad = e.HuesoDe(Hueso.AnteD), md = e.HuesoDe(Hueso.ManoD);
            Transform bi = e.HuesoDe(Hueso.BrazoI), ai = e.HuesoDe(Hueso.AnteI), mi = e.HuesoDe(Hueso.ManoI);
            Quaternion q0 = bd.localRotation, q1 = ad.localRotation, q2 = bi.localRotation, q3 = ai.localRotation;
            var pecho = (bd.position + bi.position) * 0.5f;
            var marco = raiz.rotation * Quaternion.Euler(0f, torsoY, 0f);
            RigHumano.Ik(bd, ad, md, pecho + marco * (manoD * e.H), marco * V(0.9f, -0.6f, -0.3f), 1f);
            RigHumano.Ik(bi, ai, mi, pecho + marco * (manoI * e.H), marco * V(-0.9f, -0.6f, -0.3f), 1f);
            armar();
            bd.localRotation = q0; ad.localRotation = q1; bi.localRotation = q2; ai.localRotation = q3;
        }

        // Posicion respecto del hueso del pecho de un punto dado como las manos (desde el medio de los hombros, en H).
        static Vector3 EnElPecho(Equipo e, Vector3 mano)
        {
            var medio = (e.HuesoDe(Hueso.BrazoD).position + e.HuesoDe(Hueso.BrazoI).position) * 0.5f - e.HuesoDe(Hueso.Pecho).position;
            return Quaternion.Inverse(e.HuesoDe(Hueso.Piso).rotation) * medio / e.H + mano;
        }

        public override void Equipar(FichaDeSoldado f, Equipo e)
        {
            e.OcultaArmaDelJuego = true;
            switch (Indice(f))
            {
                case 0: EquiparPaves(e); break;
                case 1: EquiparGuia(e); break;
                case 2: EquiparNbq(e); break;
                case 3: EquiparGarrocha(e); break;
                case 4: EquiparGuardia(e); break;
                default: EquiparFarol(e); break;
            }
        }

        const float RadioDelPaves = 0.55f, MedioArco = 40f;

        // Una sola pieza curva (media cana con los bordes hacia atras), armada con duelas solapadas.
        static void Curva(Equipo e, Hueso h, float alto, float y, float z)
        {
            const int duelas = 7;
            float paso = MedioArco * 2f / duelas, ancho = RadioDelPaves * paso * Mathf.Deg2Rad * 1.08f;
            for (int k = 0; k < duelas; k++)
            {
                float ang = -MedioArco + paso * (k + 0.5f), sen = Mathf.Sin(ang * Mathf.Deg2Rad), cos = Mathf.Cos(ang * Mathf.Deg2Rad);
                var c = V(sen * RadioDelPaves, y, z - (1f - cos) * RadioDelPaves);
                var giro = V(0f, ang, 0f);
                e.Caja(h, ancho, alto, 0.03f, c, Tinta.Gris, giro);
                e.Caja(h, ancho, 0.03f, 0.042f, c + V(0f, alto * 0.5f, 0f), Tinta.Metal, giro);
                e.Caja(h, ancho, 0.03f, 0.042f, c - V(0f, alto * 0.5f, 0f), Tinta.Metal, giro);
                if (k == duelas / 2) e.Caja(h, ancho * 1.6f, 0.035f, 0.045f, c + V(0f, alto * 0.34f, 0f), Tinta.Negro, giro);
            }
        }

        static void EquiparPaves(Equipo e)
        {
            e.Prop(1);   // paves embrazado, de la coronilla a los tobillos, con el puntal plegado detras
            Curva(e, Hueso.Pecho, 0.9f, -0.17f, 0.27f);
            e.Cono(Hueso.Pecho, 0.07f, 0.02f, 0.06f, V(0f, -0.14f, 0.3f), Tinta.Laton, V(90f, 0f, 0f));
            e.Barra(Hueso.Pecho, V(0f, -0.02f, 0.23f), V(0f, -0.55f, 0.23f), 0.018f, Tinta.Madera);
            e.SinProp();
            e.Prop(2);   // paves apoyado en el piso
            Curva(e, Hueso.Piso, 0.9f, 0.46f, 0.33f);
            e.Cono(Hueso.Piso, 0.07f, 0.02f, 0.06f, V(0f, 0.49f, 0.36f), Tinta.Laton, V(90f, 0f, 0f));
            e.SinProp();
            e.Prop(3);   // puntal todavia plegado
            e.Barra(Hueso.Piso, V(0f, 0.6f, 0.29f), V(0f, 0.1f, 0.29f), 0.018f, Tinta.Madera);
            e.SinProp();
            e.Prop(4);   // puntal clavado: traba el paves contra el piso por detras
            e.Barra(Hueso.Piso, V(0f, 0.55f, 0.3f), V(0f, 0.015f, -0.04f), 0.022f, Tinta.Madera);
            e.Cono(Hueso.Piso, 0.05f, 0.015f, 0.05f, V(0f, 0.025f, -0.04f), Tinta.Metal);
            e.SinProp();
            EnPose(e, 0, () =>
            {   // maza corta
                e.Cilindro(Hueso.ManoD, 0.018f, 0.3f, V(0f, 0.03f, -0.08f), Tinta.Madera, V(55f, 0f, 0f));
                e.Cilindro(Hueso.ManoD, 0.055f, 0.1f, V(0f, 0.12f, -0.21f), Tinta.Metal, V(55f, 0f, 0f), 6);
            });
            e.Torno(Hueso.Cabeza, 8, V(0f, 0.07f, 0f), Tinta.GrisOscuro, Vector3.zero, new Vector2(0.095f, -0.04f), new Vector2(0.09f, 0.04f), new Vector2(0f, 0.075f));
        }

        static void Perro(Equipo e)
        {
            const float x = 0.3f;
            e.Prop(3);   // pastor de 60 cm de alzada, adelantado al costado derecho
            e.Caja(Hueso.Piso, 0.14f, 0.15f, 0.36f, V(x, 0.25f, 0.5f), Tinta.Marron, default, 0.04f);
            e.Caja(Hueso.Piso, 0.145f, 0.07f, 0.24f, V(x, 0.31f, 0.47f), Tinta.Negro, default, 0.02f);
            e.Caja(Hueso.Piso, 0.08f, 0.15f, 0.09f, V(x, 0.34f, 0.69f), Tinta.Marron, V(35f, 0f, 0f), 0.02f);
            e.Caja(Hueso.Piso, 0.11f, 0.1f, 0.12f, V(x, 0.42f, 0.75f), Tinta.Marron, default, 0.025f);
            e.Caja(Hueso.Piso, 0.055f, 0.045f, 0.09f, V(x, 0.4f, 0.84f), Tinta.Negro);
            for (int s = -1; s <= 1; s += 2) e.Cono(Hueso.Piso, 0.028f, 0f, 0.08f, V(x + s * 0.038f, 0.5f, 0.73f), Tinta.Negro, default, 6);
            e.Barra(Hueso.Piso, V(x, 0.29f, 0.32f), V(x, 0.14f, 0.16f), 0.025f, Tinta.Marron);
            e.Cilindro(Hueso.Piso, 0.055f, 0.03f, V(x, 0.36f, 0.68f), Tinta.Rojo, V(35f, 0f, 0f));
            // correa tensa del collar a la mano derecha
            e.Barra(Hueso.Piso, V(x, 0.37f, 0.67f), V(0.16f, 0.53f, 0.19f), 0.008f, Tinta.Cuero);
            e.SinProp();
            for (int fase = 0; fase < 2; fase++)
            {
                e.Prop(4 + fase);
                for (int i = 0; i < 4; i++)
                {
                    float px = x + (i % 2 == 0 ? 0.05f : -0.05f), pz = i < 2 ? 0.63f : 0.37f;
                    bool par = i == 0 || i == 3;
                    float paso = (par == (fase == 0)) ? 0.06f : -0.04f;
                    e.Barra(Hueso.Piso, V(px, 0.21f, pz), V(px, 0.012f, pz + paso), 0.022f, Tinta.Marron);
                }
                e.SinProp();
            }
        }

        static void EquiparGuia(Equipo e)
        {
            Perro(e);
            // manga de mordida: un cilindro muy grueso en el antebrazo izquierdo
            e.Cilindro(Hueso.AnteI, 0.07f, 0.19f, V(-0.004f, -0.07f, 0f), Tinta.Caqui, default, 10);
            e.Cilindro(Hueso.AnteI, 0.075f, 0.03f, V(-0.004f, -0.03f, 0f), Tinta.Cuero, default, 10);
            e.Cilindro(Hueso.AnteI, 0.075f, 0.03f, V(-0.004f, -0.12f, 0f), Tinta.Cuero, default, 10);
            e.Caja(Hueso.Cadera, 0.05f, 0.13f, 0.08f, V(0.15f, -0.06f, 0.01f), Tinta.Cuero);
            e.Caja(Hueso.Cadera, 0.035f, 0.05f, 0.05f, V(0.15f, 0.025f, -0.01f), Tinta.Negro);
            e.Caja(Hueso.Cabeza, 0.16f, 0.05f, 0.17f, V(0f, 0.095f, -0.01f), Tinta.Marron, default, 0.02f);
            e.Caja(Hueso.Cabeza, 0.12f, 0.015f, 0.09f, V(0f, 0.08f, 0.11f), Tinta.Marron);
            EnPose(e, 1, () => e.Cilindro(Hueso.ManoD, 0.03f, 0.05f, V(0f, 0f, 0f), Tinta.Cuero, V(0f, 0f, 90f)));
            e.Prop(6);
            var culata = EnElPecho(e, PistolaD);
            var tiro = Quaternion.Euler(0f, -14f, 0f);
            e.Caja(Hueso.Pecho, 0.03f, 0.04f, 0.14f, culata + tiro * V(0f, 0.025f, 0.08f), Tinta.Negro, V(0f, -14f, 0f));
            e.Caja(Hueso.Pecho, 0.028f, 0.07f, 0.035f, culata + tiro * V(0f, -0.01f, 0.03f), Tinta.Negro, V(0f, -14f, 0f));
            e.SinProp();
        }

        static void EquiparNbq(Equipo e)
        {
            // traje inflado: globos en torso, cadera, piernas y brazos
            e.Torno(Hueso.Pecho, 10, V(0f, -0.05f, 0f), Tinta.Amarillo, Vector3.zero,
                new Vector2(0.12f, -0.17f), new Vector2(0.215f, -0.08f), new Vector2(0.23f, 0.02f), new Vector2(0.17f, 0.12f), new Vector2(0.05f, 0.16f));
            e.Esfera(Hueso.Cadera, 0.175f, V(0f, 0f, 0f), Tinta.Amarillo);
            foreach (var h in new[] { Hueso.MusloD, Hueso.MusloI })
                e.Torno(h, 8, V(0f, -0.13f, 0f), Tinta.Amarillo, Vector3.zero, new Vector2(0.075f, -0.12f), new Vector2(0.12f, -0.02f), new Vector2(0.08f, 0.11f));
            foreach (var h in new[] { Hueso.PiernaD, Hueso.PiernaI })
                e.Torno(h, 8, V(0f, -0.11f, 0f), Tinta.Amarillo, Vector3.zero, new Vector2(0.065f, -0.11f), new Vector2(0.105f, -0.03f), new Vector2(0.07f, 0.1f));
            foreach (var h in new[] { Hueso.BrazoD, Hueso.BrazoI })
                e.Esfera(h, 0.09f, V(0f, -0.07f, 0f), Tinta.Amarillo);
            foreach (var h in new[] { Hueso.AnteD, Hueso.AnteI })
                e.Esfera(h, 0.07f, V(0f, -0.06f, 0f), Tinta.Amarillo);
            // capucha, mascara con trompa y filtro
            e.Esfera(Hueso.Cabeza, 0.12f, V(0f, 0.06f, -0.01f), Tinta.Amarillo);
            e.Caja(Hueso.Cabeza, 0.13f, 0.055f, 0.03f, V(0f, 0.075f, 0.105f), Tinta.Celeste);
            e.Cono(Hueso.Cabeza, 0.05f, 0.028f, 0.09f, V(0f, 0.01f, 0.14f), Tinta.Negro, V(115f, 0f, 0f));
            e.Cilindro(Hueso.Cabeza, 0.05f, 0.06f, V(0f, -0.03f, 0.2f), Tinta.Verde, V(115f, 0f, 0f), 10);
            // tanque de solucion a la espalda
            e.Cilindro(Hueso.Pecho, 0.085f, 0.3f, V(0f, -0.02f, -0.27f), Tinta.Blanco, default, 10);
            e.Barra(Hueso.Pecho, V(0.06f, -0.15f, -0.27f), V(0.22f, -0.2f, 0.06f), 0.014f, Tinta.Goma);
            EnPose(e, 2, () =>
            {   // barra rociadora de 1,5 m, horizontal, con picos
                e.Cilindro(Hueso.ManoD, 0.018f, 0.84f, V(-0.19f, 0f, 0.02f), Tinta.Metal, V(0f, 0f, 90f));
                for (int i = 0; i < 6; i++) e.Cono(Hueso.ManoD, 0.012f, 0.028f, 0.06f, V(-0.57f + i * 0.152f, -0.005f, 0.055f), Tinta.Naranja, V(100f, 0f, 0f), 6);
            });
        }

        static void EquiparGarrocha(Equipo e)
        {
            var mano = EnElPecho(e, ManoDer[3]);
            var alza = Quaternion.Euler(-13f, 0f, 0f);
            var acostado = V(77f, 0f, 0f);
            for (int k = 0; k < Avances; k++)
            {   // pertiga de 2,4 m bajo la axila, carga hueca en la punta y contrapeso en la cola
                var m = mano + V(-0.01f, 0.01f, (k - AvanceDePorte) * PasoDePertiga);
                e.Prop(PrimeraPertiga + k);
                e.Cilindro(Hueso.Pecho, 0.017f, 1.3f, m + alza * V(0f, 0f, 0.18f), Tinta.Madera, acostado, 6);
                e.Cono(Hueso.Pecho, 0.03f, 0.115f, 0.2f, m + alza * V(0f, 0f, 0.92f), Tinta.OlivaOscuro, acostado, 8);
                e.Cilindro(Hueso.Pecho, 0.115f, 0.03f, m + alza * V(0f, 0f, 1.035f), Tinta.Laton, acostado, 8);
                e.Cilindro(Hueso.Pecho, 0.1f, 0.045f, m + alza * V(0f, 0f, -0.47f), Tinta.GrisOscuro, acostado, 8);
                e.SinProp();
            }
            foreach (var h in new[] { Hueso.PiernaD, Hueso.PiernaI })
                e.Caja(h, 0.1f, 0.11f, 0.06f, V(0f, -0.005f, 0.045f), Tinta.Negro, default, 0.025f);
            e.Torno(Hueso.Cabeza, 8, V(0f, 0.065f, 0f), Tinta.Verde, Vector3.zero, new Vector2(0.09f, -0.03f), new Vector2(0.085f, 0.04f), new Vector2(0f, 0.07f));
            e.Caja(Hueso.Pecho, 0.2f, 0.14f, 0.08f, V(0f, -0.05f, -0.12f), Tinta.Lona);
        }

        static void EquiparGuardia(Equipo e)
        {
            // gorro de piel de 50 cm y charreteras salientes
            e.Cilindro(Hueso.Cabeza, 0.095f, 0.26f, V(0f, 0.21f, 0f), Tinta.Negro, default, 10);
            e.Esfera(Hueso.Cabeza, 0.095f, V(0f, 0.34f, 0f), Tinta.Negro);
            e.Caja(Hueso.Cabeza, 0.03f, 0.1f, 0.03f, V(0.1f, 0.27f, 0.02f), Tinta.Rojo);
            for (int s = -1; s <= 1; s += 2)
            {
                var h = s > 0 ? Hueso.BrazoD : Hueso.BrazoI;
                e.Caja(h, 0.15f, 0.035f, 0.11f, V(s * 0.045f, 0.035f, 0f), Tinta.Laton, V(0f, 0f, s * -10f), 0.012f);
                e.Caja(h, 0.04f, 0.07f, 0.1f, V(s * 0.115f, -0.005f, 0f), Tinta.Rojo);
            }
            e.Caja(Hueso.Pecho, 0.035f, 0.34f, 0.02f, V(0f, -0.08f, 0.115f), Tinta.Blanco, V(0f, 0f, 38f));
            e.Caja(Hueso.Cadera, 0.3f, 0.12f, 0.19f, V(0f, -0.02f, 0f), Tinta.Rojo, default, 0.03f);
            e.Prop(2);
            var fusil = EnElPecho(e, FusilD);
            var linea = Quaternion.Euler(0f, -20f, 0f);
            var g = V(0f, -20f, 0f);
            e.Caja(Hueso.Pecho, 0.04f, 0.07f, 0.2f, fusil + linea * V(0f, 0.01f, -0.07f), Tinta.Madera, g, 0.012f);
            e.Caja(Hueso.Pecho, 0.035f, 0.045f, 0.34f, fusil + linea * V(0f, 0.035f, 0.18f), Tinta.Madera, g);
            e.Cilindro(Hueso.Pecho, 0.013f, 0.3f, fusil + linea * V(0f, 0.04f, 0.48f), Tinta.Metal, V(90f, -20f, 0f));
            e.Cono(Hueso.Pecho, 0.018f, 0f, 0.22f, fusil + linea * V(0f, 0.04f, 0.74f), Tinta.Blanco, V(90f, -20f, 0f), 6);
            e.SinProp();
            e.Prop(1);
            EnPose(e, 4, () =>
            {   // fusil de gala vertical al costado, con bayoneta
                e.Caja(Hueso.ManoD, 0.04f, 0.2f, 0.07f, V(0.02f, -0.11f, 0.02f), Tinta.Madera, default, 0.012f);
                e.Caja(Hueso.ManoD, 0.035f, 0.34f, 0.045f, V(0.02f, 0.16f, 0.02f), Tinta.Madera);
                e.Cilindro(Hueso.ManoD, 0.013f, 0.3f, V(0.02f, 0.46f, 0.02f), Tinta.Metal);
                e.Cono(Hueso.ManoD, 0.018f, 0f, 0.22f, V(0.02f, 0.72f, 0.02f), Tinta.Blanco, default, 6);
            });
            e.SinProp();
        }

        static void EquiparFarol(Equipo e)
        {
            // silla plegable atada a la espalda
            for (int s = -1; s <= 1; s += 2)
            {
                e.Barra(Hueso.Pecho, V(s * 0.14f, 0.16f, -0.14f), V(s * 0.14f, -0.36f, -0.24f), 0.015f, Tinta.Metal);
                e.Barra(Hueso.Pecho, V(s * 0.14f, -0.36f, -0.14f), V(s * 0.14f, 0.02f, -0.23f), 0.015f, Tinta.Metal);
            }
            e.Caja(Hueso.Pecho, 0.31f, 0.11f, 0.025f, V(0f, 0.11f, -0.155f), Tinta.Madera);
            e.Caja(Hueso.Pecho, 0.3f, 0.2f, 0.03f, V(0f, -0.14f, -0.2f), Tinta.Madera, V(12f, 0f, 0f));
            // chaleco cenido
            e.Caja(Hueso.Pecho, 0.24f, 0.2f, 0.2f, V(0f, -0.05f, 0f), Tinta.Violeta, default, 0.05f);
            e.Barra(Hueso.Pecho, V(-0.09f, 0.0f, -0.14f), V(-0.12f, 0.34f, -0.1f), 0.014f, Tinta.GrisOscuro);
            e.Prop(1);   // lampara en alto, sobre el hombro
            e.Barra(Hueso.Pecho, V(-0.12f, 0.34f, -0.1f), V(-0.17f, 0.44f, 0.12f), 0.012f, Tinta.GrisOscuro);
            Pantalla(e, V(-0.17f, 0.4f, 0.19f), 60f);
            e.SinProp();
            e.Prop(2);   // lampara bajada a la altura de la cara
            e.Barra(Hueso.Pecho, V(-0.12f, 0.34f, -0.1f), V(-0.2f, 0.17f, 0.2f), 0.012f, Tinta.GrisOscuro);
            Pantalla(e, V(-0.18f, 0.14f, 0.3f), 95f);
            e.SinProp();
            EnPose(e, 5, () =>
            {   // porra colgando
                e.Cilindro(Hueso.ManoD, 0.022f, 0.27f, V(0.02f, -0.13f, 0f), Tinta.Negro);
                e.Cilindro(Hueso.ManoD, 0.03f, 0.04f, V(0.02f, -0.27f, 0f), Tinta.Negro);
            });
            e.Caja(Hueso.Cabeza, 0.15f, 0.03f, 0.03f, V(0f, 0.065f, 0.095f), Tinta.Negro);
        }

        static void Pantalla(Equipo e, Vector3 pos, float inclinacion)
        {
            var giro = V(-inclinacion, 0f, 0f);    // la boca mira hacia adelante y abajo
            var eje = Quaternion.Euler(giro) * Vector3.up;
            e.Cono(Hueso.Pecho, 0.14f, 0.045f, 0.13f, pos, Tinta.OlivaOscuro, giro, 10);
            e.Cilindro(Hueso.Pecho, 0.09f, 0.012f, pos - eje * 0.07f, Tinta.Amarillo, giro, 10, true);
        }

        // ------------------------------------------------------------------ poses
        static PoseSoldado Parado(Vector3 manoD, Vector3 manoI, float apertura = 0.085f)
        {
            var q = default(PoseSoldado);
            q.manoD.Poner(manoD.x, manoD.y, manoD.z); q.manoI.Poner(manoI.x, manoI.y, manoI.z);
            q.pieD.Poner(apertura, 0f, 0f); q.pieI.Poner(-apertura, 0f, 0f);
            return q;
        }

        static PoseSoldado Llevando(int i, float apertura = 0.085f) => Parado(ManoDer[i], ManoIzq[i], apertura);

        static void Fase(ref PoseSoldado q, in PoseSoldado destino, float u, float a, float b) => q = PoseSoldado.Mezcla(q, destino, T(u, a, b));

        static Vector3 Arco(Vector3 a, Vector3 b, float u, float desde, float hasta, float alto)
        {
            float k = T(u, desde, hasta);
            var r = Vector3.Lerp(a, b, k);
            r.y += alto * Mathf.Sin(k * Mathf.PI);
            return r;
        }

        // Si la mano pasa cerca del hombro el codo no tiene para donde ir y salta: en ese caso la pasa por delante.
        static void Despegar(ref PoseSoldado.Mano m, float lado)
        {
            float dx = m.pos.x - 0.11f * lado, dy = m.pos.y - 0.02f;
            float piso = Mathf.LerpUnclamped(0.18f, -0.14f, Mathf.Sqrt(dx * dx + dy * dy) / 0.28f);
            m.pos.z = Mathf.Max(m.pos.z, piso);
        }

        // Suma la pose del clip a la que ya traia el encorvado del tipo.
        static void Volcar(ref PoseSoldado p, in PoseSoldado q)
        {
            float tx = p.torsoX, ty = p.torsoY;
            p = q;
            p.torsoX += tx; p.torsoY += ty;
            Despegar(ref p.manoD, 1f); Despegar(ref p.manoI, -1f);
        }

        public override void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p)
        {
            int i = Indice(f);
            var d = ManoDer[i]; var iz = ManoIzq[i];
            p.manoD.Poner(d.x, d.y, d.z); p.manoI.Poner(iz.x, iz.y, iz.z);
            switch (i)
            {
                case 0: p.mostrar |= 1u << 1; break;
                case 1: p.mostrar |= 1u << 3; p.mostrar |= Mathf.Repeat(metros, 0.7f) < 0.35f ? 1u << 4 : 1u << 5; break;
                case 2: p.cabezaX += 6f; break;
                case 3: p.cabezaX += -8f; p.cabezaY += 6f; p.mostrar |= Pertiga(p); break;
                case 4: p.mostrar |= 1u << 1; break;
                case 5: p.mostrar |= 1u << 1; p.cabezaX += -6f; break;
            }
        }

        public override float DuracionPropio(FichaDeSoldado f)
        {
            switch (Indice(f)) { case 0: return 2.4f; case 1: return 2.6f; case 2: return 3.0f; case 3: return 2.0f; case 4: return 3.2f; default: return 4.0f; }
        }

        public override void Propio(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float u = Mathf.Repeat(t / DuracionPropio(f), 1f);
            switch (Indice(f))
            {
                case 0: ClipPaves(u, ref p); break;
                case 1: ClipCorrea(u, ref p); break;
                case 2: ClipBarra(u, ref p); break;
                case 3: ClipEstocada(u, ref p); break;
                case 4: ClipPresentar(u, ref p); break;
                default: ClipFoco(u, ref p); break;
            }
        }

        // Levanta el paves, lo clava flexionando, baja el puntal de un pisoton, asoma la cabeza y golpea dos veces el borde.
        static void ClipPaves(float u, ref PoseSoldado p)
        {
            var inicio = Llevando(0);
            var q = inicio;
            var alza = Parado(V(0.14f, 0.06f, 0.23f), V(-0.14f, 0.06f, 0.23f)); alza.torsoX = -9f; alza.cabezaX = -8f;
            Fase(ref q, alza, u, 0.03f, 0.18f);
            var clava = Parado(V(0.14f, -0.2f, 0.25f), V(-0.14f, -0.2f, 0.25f)); clava.caida = 0.17f; clava.torsoX = 24f;
            clava.pieD.Poner(0.12f, 0f, -0.06f); clava.pieI.Poner(-0.12f, 0f, 0.1f);
            Fase(ref q, clava, u, 0.2f, 0.33f);
            // la izquierda sostiene el borde de arriba; la rodilla derecha sube y pisa el puntal hasta trabarlo
            var levanta = clava; levanta.manoI.Poner(-0.08f, 0.04f, 0.26f); levanta.manoD.Poner(0.24f, -0.06f, 0.12f);
            levanta.caida = 0.04f; levanta.torsoX = 4f; levanta.cabezaX = 20f; levanta.pieD.Poner(0.08f, 0.2f, 0.06f);
            Fase(ref q, levanta, u, 0.35f, 0.45f);
            var pisa = levanta; pisa.pieD.Poner(0.06f, 0f, -0.02f); pisa.caida = 0.1f; pisa.torsoX = 14f;
            Fase(ref q, pisa, u, 0.46f, 0.52f);
            var asoma = clava; asoma.manoD.Poner(0.18f, 0.24f, 0.14f); asoma.manoI.Poner(-0.14f, -0.02f, 0.26f);
            asoma.caida = 0.01f; asoma.torsoX = -5f; asoma.cabezaX = -16f;
            Fase(ref q, asoma, u, 0.54f, 0.64f);
            var golpe = asoma; golpe.manoD.Poner(0.05f, 0.06f, 0.3f); golpe.torsoX = 9f; golpe.cabezaX = 4f;
            float k = T(u, 0.63f, 0.69f) - T(u, 0.7f, 0.76f) + T(u, 0.76f, 0.82f) - T(u, 0.82f, 0.88f);
            q = PoseSoldado.Mezcla(q, golpe, k);
            Fase(ref q, inicio, u, 0.87f, 0.99f);
            q.mostrar = u > 0.27f && u < 0.9f ? 1u << 2 | (u < 0.49f ? 1u << 3 : 1u << 4) : 1u << 1;
            Volcar(ref p, q);
        }

        // El perro tira: tres zancadas a la rastra con el cuerpo echado atras, clava talones, suelta, silba y revolea la correa.
        static void ClipCorrea(float u, ref PoseSoldado p)
        {
            var inicio = Llevando(1);
            var q = inicio;
            var tiron = Parado(V(0.12f, -0.08f, 0.3f), V(-0.11f, -0.04f, 0.23f));
            tiron.torsoX = -17f; tiron.avance = 0.02f; tiron.cabezaX = 6f;
            Fase(ref q, tiron, u, 0f, 0.06f);
            var pieD = Arco(V(0.085f, 0f, 0f), V(0.09f, 0f, 0.16f), u, 0.04f, 0.11f, 0.08f);
            var pieI = Arco(V(-0.085f, 0f, 0f), V(-0.09f, 0f, 0.25f), u, 0.14f, 0.21f, 0.08f);
            pieD = Arco(pieD, V(0.1f, 0f, 0.34f), u, 0.24f, 0.31f, 0.08f);
            float arrastre = 0.07f * T(u, 0.05f, 0.11f) + 0.07f * T(u, 0.15f, 0.21f) + 0.07f * T(u, 0.25f, 0.31f);
            var talones = tiron; talones.torsoX = -26f; talones.caida = 0.09f; talones.manoD.Poner(0.12f, -0.14f, 0.28f);
            Fase(ref q, talones, u, 0.32f, 0.38f);
            var suelta = Parado(V(0.08f, -0.16f, 0.22f), V(0.02f, -0.15f, 0.23f)); suelta.torsoX = 20f; suelta.cabezaX = 18f; suelta.caida = 0.07f;
            Fase(ref q, suelta, u, 0.42f, 0.5f);
            var silba = Parado(V(0.18f, -0.04f, 0.18f), V(-0.03f, 0.12f, 0.24f)); silba.torsoX = -6f; silba.cabezaX = -10f;
            Fase(ref q, silba, u, 0.52f, 0.59f);
            var revolea = Parado(V(0.14f, 0.34f, 0.08f), V(-0.1f, -0.12f, 0.24f)); revolea.torsoX = -4f;
            Fase(ref q, revolea, u, 0.66f, 0.73f);
            float giro = T(u, 0.68f, 0.74f) - T(u, 0.83f, 0.88f);
            float a = (u - 0.68f) * 13f * Mathf.PI * 2f * DuracionCorrea / 2.6f;
            q.manoD.pos += V(Mathf.Cos(a) * 0.13f, 0f, Mathf.Sin(a) * 0.13f) * giro;
            q.torsoY += 10f * Mathf.Sin(a) * giro;
            Fase(ref q, inicio, u, 0.86f, 0.99f);
            // vuelve a su sitio de a dos pasos
            arrastre *= 1f - T(u, 0.86f, 0.98f);
            pieD = Arco(pieD, V(0.085f, 0f, 0f), u, 0.86f, 0.92f, 0.07f);
            pieI = Arco(pieI, V(-0.085f, 0f, 0f), u, 0.91f, 0.98f, 0.07f);
            q.pieD.Poner(pieD.x, pieD.y, pieD.z); q.pieI.Poner(pieI.x, pieI.y, pieI.z);
            q.avance += arrastre;
            q.mostrar = 1u << 3 | (Mathf.Repeat(u * 9f, 1f) < 0.5f ? 1u << 4 : 1u << 5);
            Volcar(ref p, q);
        }
        const float DuracionCorrea = 0.4f;

        // Paso de astronauta balanceandose; la barra sube de las rodillas a sobre la cabeza, baja en cortina y palmea el filtro.
        static void ClipBarra(float u, ref PoseSoldado p)
        {
            var inicio = Llevando(2, 0.14f);
            var q = inicio;
            var abajo = Parado(V(0.2f, -0.3f, 0.2f), V(-0.2f, -0.3f, 0.2f), 0.14f); abajo.torsoX = 30f; abajo.caida = 0.09f; abajo.cabezaX = 10f;
            Fase(ref q, abajo, u, 0.02f, 0.16f);
            var arriba = Parado(V(0.15f, 0.33f, 0.16f), V(-0.15f, 0.33f, 0.16f), 0.14f); arriba.torsoX = -12f; arriba.cabezaX = -18f;
            var pecho = Parado(V(0.16f, 0.02f, 0.31f), V(-0.16f, 0.02f, 0.31f), 0.14f);
            Fase(ref q, pecho, u, 0.18f, 0.31f);
            Fase(ref q, arriba, u, 0.29f, 0.44f);
            var cortina = Parado(V(0.2f, -0.06f, 0.32f), V(-0.2f, -0.06f, 0.32f), 0.14f); cortina.torsoX = 12f;
            Fase(ref q, cortina, u, 0.45f, 0.62f);
            var palma = Parado(V(0.2f, -0.2f, 0.18f), V(-0.02f, 0.11f, 0.22f), 0.14f); palma.cabezaX = 14f; palma.torsoY = -10f;
            Fase(ref q, palma, u, 0.65f, 0.72f);
            float golpe = T(u, 0.73f, 0.76f) - T(u, 0.77f, 0.8f) + T(u, 0.81f, 0.84f) - T(u, 0.85f, 0.88f);
            q.manoI.pos += V(-0.07f, 0f, 0.08f) * golpe;
            q.torsoX -= 14f * (T(u, 0.77f, 0.84f) - T(u, 0.86f, 0.93f));
            var baja = Parado(V(0.19f, -0.17f, 0.23f), V(-0.09f, -0.06f, 0.29f), 0.14f);
            Fase(ref q, baja, u, 0.86f, 0.93f);
            Fase(ref q, inicio, u, 0.92f, 0.995f);
            float vaiven = Mathf.Sin(u * Mathf.PI * 4f);
            q.lado += 0.055f * vaiven; q.torsoZ += 9f * vaiven;
            q.pieD.pos.y = 0.07f * Mathf.Max(0f, -vaiven); q.pieI.pos.y = 0.07f * Mathf.Max(0f, vaiven);
            q.pieD.pos.z = 0.05f * Mathf.Max(0f, -vaiven); q.pieI.pos.z = 0.05f * Mathf.Max(0f, vaiven);
            Volcar(ref p, q);
        }

        // Agazapado retrasa la lanza, explota en tres pasos largos, estocada a fondo y rebote hacia atras.
        static void ClipEstocada(float u, ref PoseSoldado p)
        {
            var inicio = Llevando(3);
            var q = inicio;
            var agazapa = Parado(V(0.14f, -0.12f, 0.02f), V(0.03f, -0.11f, 0.2f)); agazapa.caida = 0.17f; agazapa.torsoX = 12f; agazapa.torsoY = 18f; agazapa.cabezaY = -12f;
            Fase(ref q, agazapa, u, 0f, 0.14f);
            var atras = agazapa; atras.manoD.Poner(0.17f, -0.12f, -0.09f); atras.manoI.Poner(0.08f, -0.11f, 0.1f); atras.torsoY = 40f; atras.avance = -0.07f; atras.cabezaY = -30f;
            Fase(ref q, atras, u, 0.16f, 0.36f);
            var fondo = Parado(V(0.11f, -0.11f, 0.33f), V(0.0f, -0.11f, 0.42f)); fondo.caida = 0.15f; fondo.torsoX = 17f; fondo.torsoY = -12f; fondo.avance = 0.2f;
            Fase(ref q, fondo, u, 0.5f, 0.6f);
            var rebote = Parado(V(0.15f, -0.13f, -0.03f), V(0.03f, -0.12f, 0.16f)); rebote.torsoX = -14f; rebote.avance = -0.1f; rebote.caida = 0.06f; rebote.cabezaX = -8f;
            Fase(ref q, rebote, u, 0.66f, 0.78f);
            Fase(ref q, inicio, u, 0.82f, 0.99f);
            // I adelante, D pasa, I de nuevo (la zancada larga), y vuelven de a uno
            var pieI = Arco(V(-0.085f, 0f, 0f), V(-0.1f, 0f, 0.14f), u, 0.04f, 0.14f, 0.04f);
            var pieD = Arco(V(0.085f, 0f, 0f), V(0.1f, 0f, -0.2f), u, 0.14f, 0.24f, 0.04f);
            pieI = Arco(pieI, V(-0.09f, 0f, 0.24f), u, 0.37f, 0.43f, 0.07f);
            pieD = Arco(pieD, V(0.09f, 0f, 0.16f), u, 0.43f, 0.5f, 0.09f);
            pieI = Arco(pieI, V(-0.1f, 0f, 0.46f), u, 0.5f, 0.59f, 0.1f);
            pieI = Arco(pieI, V(-0.085f, 0f, -0.02f), u, 0.67f, 0.78f, 0.09f);
            pieD = Arco(pieD, V(0.09f, 0f, -0.14f), u, 0.72f, 0.82f, 0.06f);
            pieI = Arco(pieI, V(-0.085f, 0f, 0f), u, 0.86f, 0.93f, 0.02f);
            pieD = Arco(pieD, V(0.085f, 0f, 0f), u, 0.9f, 0.98f, 0.04f);
            q.pieD.Poner(pieD.x, pieD.y, pieD.z); q.pieI.Poner(pieI.x, pieI.y, pieI.z);
            q.mostrar = Pertiga(q);
            Volcar(ref p, q);
        }

        // Ceremonial: fusil al centro, golpe de tacon con la rodilla a la cadera, al otro hombro y media vuelta.
        static void ClipPresentar(float u, ref PoseSoldado p)
        {
            var inicio = Llevando(4);
            var q = inicio;
            var centro = Parado(V(0.02f, -0.08f, 0.22f), V(-0.04f, 0.03f, 0.25f));
            var paso = Parado(V(0.1f, -0.14f, 0.2f), V(-0.07f, -0.14f, 0.26f));
            Fase(ref q, paso, u, 0.02f, 0.09f);
            Fase(ref q, centro, u, 0.08f, 0.17f);
            var otro = Parado(V(-0.09f, -0.13f, 0.19f), V(-0.14f, 0.02f, 0.25f));
            Fase(ref q, otro, u, 0.44f, 0.52f);
            var alto = Parado(V(0.15f, 0.1f, 0.17f), V(-0.16f, -0.25f, 0.06f));
            var bajando = Parado(V(0.08f, -0.03f, 0.22f), V(-0.09f, -0.13f, 0.25f));
            Fase(ref q, bajando, u, 0.7f, 0.77f);
            Fase(ref q, alto, u, 0.75f, 0.84f);
            Fase(ref q, inicio, u, 0.87f, 0.96f);
            float rodilla = T(u, 0.2f, 0.28f) - T(u, 0.33f, 0.36f);
            q.pieD.Poner(0.085f, 0.25f * rodilla, 0.13f * rodilla);
            float tacon = T(u, 0.36f, 0.38f) - T(u, 0.39f, 0.44f);
            q.caida += 0.025f * tacon;
            float vuelta = 180f * (T(u, 0.54f, 0.68f) - T(u, 0.8f, 0.93f));
            float pasos = T(u, 0.54f, 0.58f) - T(u, 0.64f, 0.68f) + T(u, 0.8f, 0.84f) - T(u, 0.89f, 0.93f);
            q.giro += vuelta;
            var r = Quaternion.Euler(0f, vuelta, 0f);
            var d = r * V(q.pieD.pos.x, 0f, q.pieD.pos.z); var i = r * V(q.pieI.pos.x, 0f, q.pieI.pos.z);
            q.pieD.Poner(d.x, q.pieD.pos.y + 0.05f * pasos, d.z); q.pieI.Poner(i.x, 0.02f * pasos, i.z);
            q.mostrar = 1u << 1;
            float encorvado = p.torsoX;
            Volcar(ref p, q);
            // Con el cuerpo girado, la inclinacion propia del tipo gira con el.
            p.torsoX = q.torsoX + encorvado * Mathf.Cos(vuelta * Mathf.Deg2Rad);
        }

        // Baja la lampara a la cara, rodea en semicirculo con las manos atras, se inclina, golpea la palma y se frota el menton.
        static void ClipFoco(float u, ref PoseSoldado p)
        {
            var inicio = Llevando(5);
            var q = inicio;
            var adelante1 = Parado(V(0.12f, -0.22f, -0.11f), V(-0.09f, -0.02f, 0.27f));
            Fase(ref q, adelante1, u, 0f, 0.07f);
            var alza = Parado(V(0.12f, -0.22f, -0.11f), V(-0.12f, 0.31f, 0.2f)); alza.cabezaX = -22f; alza.torsoX = -10f;
            Fase(ref q, alza, u, 0.05f, 0.11f);
            var baja = Parado(V(0.12f, -0.22f, -0.11f), V(-0.12f, 0.1f, 0.27f)); baja.torsoX = 6f;
            Fase(ref q, baja, u, 0.12f, 0.18f);
            var recoge = inicio; recoge.manoI.Poner(-0.12f, -0.12f, 0.2f);
            Fase(ref q, recoge, u, 0.19f, 0.24f);
            var ronda = inicio; ronda.torsoX = 12f; ronda.cabezaY = -40f;
            Fase(ref q, ronda, u, 0.23f, 0.3f);
            var sobre = Parado(V(0.12f, -0.2f, -0.1f), V(-0.12f, -0.2f, -0.1f)); sobre.torsoX = 38f; sobre.cabezaX = -12f; sobre.caida = 0.06f;
            Fase(ref q, sobre, u, 0.55f, 0.61f);
            var palma = Parado(V(0.1f, 0.06f, 0.2f), V(-0.01f, -0.09f, 0.24f)); palma.torsoX = 10f; palma.cabezaX = 10f;
            Fase(ref q, palma, u, 0.63f, 0.68f);
            float golpe = T(u, 0.68f, 0.72f) - T(u, 0.72f, 0.76f) + T(u, 0.76f, 0.8f) - T(u, 0.8f, 0.84f);
            q.manoD.pos = Vector3.Lerp(q.manoD.pos, V(0.01f, -0.09f, 0.25f), golpe);
            var menton = Parado(V(0.03f, 0.08f, 0.2f), V(-0.09f, -0.16f, 0.14f)); menton.torsoX = -8f; menton.cabezaX = -5f;
            Fase(ref q, menton, u, 0.83f, 0.89f);
            q.manoD.pos.x += 0.04f * Mathf.Sin((u - 0.86f) * 90f) * (T(u, 0.85f, 0.87f) - T(u, 0.9f, 0.92f));
            Fase(ref q, inicio, u, 0.91f, 0.995f);
            // medio circulo hacia un lado, pegando pasos, y el mismo camino de vuelta durante el interrogatorio
            var d = V(0.085f, 0f, 0f); var i = V(-0.085f, 0f, 0f);
            d = Arco(d, V(0.2f, 0f, 0.07f), u, 0.22f, 0.3f, 0.06f); i = Arco(i, V(0.06f, 0f, 0.13f), u, 0.3f, 0.38f, 0.06f);
            d = Arco(d, V(0.2f, 0f, 0.24f), u, 0.38f, 0.46f, 0.06f); i = Arco(i, V(0.02f, 0f, 0.26f), u, 0.46f, 0.54f, 0.06f);
            float lado = 0.07f * T(u, 0.22f, 0.3f) + 0.03f * T(u, 0.3f, 0.38f) + 0.02f * T(u, 0.38f, 0.46f);
            float adelante = 0.035f * T(u, 0.22f, 0.3f) + 0.065f * T(u, 0.3f, 0.38f) + 0.055f * T(u, 0.38f, 0.46f) + 0.09f * T(u, 0.46f, 0.54f);
            float vuelve = T(u, 0.86f, 0.98f);
            d = Arco(d, V(0.085f, 0f, 0f), u, 0.86f, 0.92f, 0.07f); i = Arco(i, V(-0.085f, 0f, 0f), u, 0.92f, 0.98f, 0.07f);
            q.pieD.Poner(d.x, d.y, d.z); q.pieI.Poner(i.x, i.y, i.z);
            q.lado += lado * (1f - vuelve); q.avance += adelante * (1f - vuelve);
            q.mostrar = u > 0.13f && u < 0.95f ? 1u << 2 : 1u << 1;
            Volcar(ref p, q);
        }

        public override float DuracionAtaque(FichaDeSoldado f) => f.Aviso + 0.6f;

        public override void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            int i = Indice(f);
            float dur = DuracionAtaque(f);
            float sube = T(t, 0f, f.Aviso * 0.8f) - T(t, dur - 0.4f, dur);
            float golpe = T(t, f.Aviso - 0.2f, f.Aviso) - T(t, f.Aviso + 0.15f, dur - 0.1f);
            var inicio = Llevando(i, i == 2 ? 0.14f : 0.085f);
            var q = inicio;
            var a = inicio; var b = inicio;
            switch (i)
            {
                case 0:   // maza: arma el brazo atras y la descarga por el costado del paves
                    a.manoD.Poner(0.24f, 0.2f, -0.06f); a.torsoY = 30f; a.pieD.Poner(0.11f, 0f, -0.14f);
                    b = a; b.manoD.Poner(0.2f, -0.06f, 0.3f); b.torsoY = -25f; b.torsoX = 14f;
                    break;
                case 1:   // pistola a una mano, la manga cubre
                    a.manoD.Poner(PistolaD.x, PistolaD.y, PistolaD.z); a.manoI.Poner(PistolaI.x, PistolaI.y, PistolaI.z); a.torsoY = 14f;
                    a.pieD.Poner(0.09f, 0f, -0.1f); a.pieI.Poner(-0.09f, 0f, 0.1f);
                    b = a; b.manoD.Poner(0.08f, 0.08f, 0.31f); b.torsoX = -5f;
                    break;
                case 2:   // rocia de frente sacudiendo la barra
                    a.manoD.Poner(0.2f, -0.05f, 0.28f); a.manoI.Poner(-0.2f, -0.05f, 0.28f); a.torsoX = 6f; a.caida = 0.04f;
                    b = a; b.torsoY = 16f * Mathf.Sin(t * 16f);
                    break;
                case 3:   // estocada corta: retrasa y clava
                    a.manoD.Poner(0.16f, -0.12f, -0.09f); a.manoI.Poner(0.06f, -0.11f, 0.12f); a.torsoY = 35f; a.caida = 0.1f;
                    a.pieD.Poner(0.1f, 0f, -0.18f); a.pieI.Poner(-0.1f, 0f, 0.14f);
                    b = a; b.manoD.Poner(0.11f, -0.11f, 0.3f); b.manoI.Poner(0.0f, -0.11f, 0.4f); b.torsoY = -10f; b.torsoX = 15f; b.avance = 0.16f;
                    b.pieI.Poner(-0.1f, 0f, 0.32f);
                    break;
                case 4:   // fusil a la cara, erguido
                    a.manoD.Poner(FusilD.x, FusilD.y, FusilD.z); a.manoI.Poner(FusilI.x, FusilI.y, FusilI.z); a.torsoY = 20f; a.cabezaY = -15f;
                    a.pieD.Poner(0.09f, 0f, -0.1f); a.pieI.Poner(-0.09f, 0f, 0.09f);
                    b = a; b.manoD.Poner(0.08f, 0.05f, 0.13f); b.manoI.Poner(0.02f, 0.08f, 0.27f); b.torsoX = -6f;
                    break;
                default:   // apunta el foco a la cara del otro
                    a.manoI.Poner(-0.12f, 0.11f, 0.26f); a.torsoX = 8f;
                    b = a; b.manoI.Poner(-0.1f, 0.08f, 0.32f); b.torsoX = 18f; b.manoD.Poner(0.14f, -0.02f, 0.22f); b.pieI.Poner(-0.09f, 0f, 0.14f);
                    break;
            }
            if (i == 5)
            {   // la mano de atras sale y vuelve por delante del cuerpo
                float via = T(t, 0f, f.Aviso * 0.35f) - T(t, dur - 0.2f, dur);
                var paso = inicio; paso.manoI.Poner(-0.09f, -0.09f, 0.25f);
                q = PoseSoldado.Mezcla(q, paso, via);
                sube = T(t, f.Aviso * 0.3f, f.Aviso * 0.9f) - T(t, dur - 0.45f, dur - 0.15f);
            }
            q = PoseSoldado.Mezcla(q, a, sube);
            q = PoseSoldado.Mezcla(q, b, golpe);
            if (i == 0) q.mostrar = 1u << 1;
            else if (i == 1) q.mostrar = 1u << 3 | 1u << 4 | (sube > 0.6f ? 1u << 6 : 0u);
            else if (i == 3) q.mostrar = Pertiga(q);
            else if (i == 4) q.mostrar = sube > 0.55f ? 1u << 2 : 1u << 1;
            else if (i == 5) q.mostrar = sube > 0.5f ? 1u << 2 : 1u << 1;
            Volcar(ref p, q);
        }
    }
}
