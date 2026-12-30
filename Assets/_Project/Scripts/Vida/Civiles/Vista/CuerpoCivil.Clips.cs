using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;

namespace SP.Vida.Gente
{
    public sealed partial class CuerpoCivil
    {
        public const string Tirado = "tirado", Manos = "manos", Congelado = "congelado", Socorrer = "socorrer", Esconder = "esconder", Gritar = "gritar", Filmar = "filmar", Agachado = "agachado";
        public const float DuracionAtacar = 1.2f, DuracionDano = 0.6f, DuracionMorir = 1.6f;

        // Cuanto sobresale la ropa bajo el cuerpo acostado.
        float Holgura
        {
            get
            {
                foreach (var p in Ficha.Prendas) if (p == "falda_larga" || p == "vestido" || p == "abrigo_largo" || p == "capa") return AnchoCadera * 0.6f;
                return 0f;
            }
        }

        List<string> clips;
        public IReadOnlyList<string> Clips
        {
            get { return clips ?? (clips = new List<string>(SP.Vida.Clips.Base) { Ficha.ClipPropio, Tirado, Manos, Congelado, Socorrer, Esconder, Gritar, Filmar, Agachado }); }
        }

        public float Duracion(string clip) => clip == SP.Vida.Clips.Atacar ? DuracionAtacar : clip == SP.Vida.Clips.Dano ? DuracionDano : clip == SP.Vida.Clips.Morir ? DuracionMorir : 0f;

        // Largo del paso (m): el pie apoyado recorre esta distancia hacia atras mientras el cuerpo la avanza.
        public float Zancada(string clip)
        {
            float l = LPierna - AltoPie;
            float k = Ficha.Edad == "anciano" ? 0.55f : Ficha.Edad == "mayor" ? 0.7f : 1f;
            if (clip == SP.Vida.Clips.Correr) return l * 1.0f * Mathf.Lerp(1f, k, 0.6f);
            if (clip == Agachado) return l * 0.55f;
            return l * 0.75f * k;
        }

        // Parte del ciclo con el pie apoyado. Al correr es menor que medio ciclo: hay fase de vuelo.
        public float Apoyo(string clip) => clip == SP.Vida.Clips.Correr ? 0.35f : 0.5f;

        void Marcha(Pose p, string clip, float metros, float elevar, float bajarExtra, float rebote, float margen = 0.05f)
        {
            float z = Zancada(clip), l = LPierna - AltoPie, apoyo = Apoyo(clip);
            float fase = Fase(clip, metros);
            // La cadera baja lo justo para que el pie llegue al suelo en los extremos del paso.
            float minimo = 1f - Mathf.Sqrt(Mathf.Max(0f, l * l - z * z * 0.25f)) / l + margen;
            p.bajar = Mathf.Max(minimo, bajarExtra) + rebote * Mathf.Abs(Mathf.Sin(fase * Mathf.PI * 2f));
            var i = Pisada(fase, z, elevar * H, apoyo);
            var d = Pisada(fase + 0.5f, z, elevar * H, apoyo);
            p.pieI = new Vector3(0f, i.y / H, i.x / H);
            p.pieD = new Vector3(0f, d.y / H, d.x / H);
        }

        // Apoyado: el pie va hacia atras a la velocidad del cuerpo. En el aire: arranca y llega suave, altura en seno cuadrado.
        static Vector2 Pisada(float fase, float zancada, float altura, float apoyo)
        {
            float f = Mathf.Repeat(fase, 1f);
            if (f < apoyo) return new Vector2(Mathf.Lerp(0.5f, -0.5f, f / apoyo) * zancada, 0f);
            float k = (f - apoyo) / (1f - apoyo), s = Mathf.Sin(k * Mathf.PI);
            return new Vector2(Mathf.Lerp(-0.5f, 0.5f, k * k * (3f - 2f * k)) * zancada, s * s * altura);
        }

        // Ciclo 0..1 segun lo caminado: en el apoyo se avanza exactamente la zancada.
        public float Fase(string clip, float metros) => Mathf.Repeat(metros * Apoyo(clip) / Zancada(clip), 1f);

        public void Posar(string clip, float t, float metros)
        {
            var p = pose; p.Reiniciar();
            bool telefono = clip == Filmar;
            if (clip == Ficha.ClipPropio)
            {
                p.objeto = false;
                Familia?.Rutina(this, p, t);
            }
            else switch (clip)
            {
                case SP.Vida.Clips.Quieto:
                    {
                        float a = t * Mathf.PI * 0.5f;   // periodo 4 s
                        p.cabezaY = 16f * Mathf.Sin(a); p.girar = 8f * Mathf.Sin(a + 0.6f); p.ladear = 3f * Mathf.Sin(a * 0.5f);
                        p.inclinar = 2f * Mathf.Sin(a * 2f); p.cabezaX = 4f * Mathf.Sin(a * 2f + 1f);
                        p.adelanteI = 6f * Mathf.Sin(a); p.adelanteD = -6f * Mathf.Sin(a);
                        p.codoI = p.codoD = 10f + 5f * Mathf.Sin(a * 2f);
                        break;
                    }
                case SP.Vida.Clips.Caminar:
                    {
                        Marcha(p, clip, metros, 0.05f, 0f, 0.008f);
                        float s = Mathf.Sin(Fase(clip, metros) * Mathf.PI * 2f);
                        p.adelanteI = 24f * s; p.adelanteD = -24f * s; p.codoI = 14f + 10f * Mathf.Max(0f, s); p.codoD = 14f + 10f * Mathf.Max(0f, -s);
                        p.girar = 6f * s; p.inclinar = 4f; p.cabezaY = -5f * s;
                        break;
                    }
                case SP.Vida.Clips.Correr:
                    {
                        Marcha(p, clip, metros, 0.065f, 0.15f, 0.015f, 0.12f);
                        float s = Mathf.Sin(Fase(clip, metros) * Mathf.PI * 2f);
                        p.adelanteI = 42f * s; p.adelanteD = -42f * s; p.codoI = p.codoD = 82f;
                        p.girar = 9f * s; p.inclinar = 16f; p.cabezaX = -8f;
                        break;
                    }
                case Agachado:
                    {
                        Marcha(p, clip, metros, 0.04f, 0.38f, 0.01f);
                        float s = Mathf.Sin(Fase(clip, metros) * Mathf.PI * 2f);
                        p.inclinar = 32f; p.cabezaX = -22f; p.girar = 7f * s;
                        p.adelanteI = 30f + 14f * s; p.adelanteD = 30f - 14f * s; p.codoI = p.codoD = 55f;
                        break;
                    }
                case SP.Vida.Clips.Atacar:
                    {
                        // anticipacion 0..0.45, golpe 0.45..0.65, recuperacion 0.65..1.2
                        float carga = Pose.Rampa(t, 0f, 0.42f) - Pose.Rampa(t, 0.42f, 0.78f);
                        float golpe = Pose.Rampa(t, 0.42f, 0.78f) - Pose.Rampa(t, 0.8f, DuracionAtacar);
                        p.girar = 24f * carga - 26f * golpe; p.inclinar = -8f * carga + 20f * golpe;
                        p.adelanteD = -30f * carga + 75f * golpe; p.codoD = 8f + 52f * carga + 5f * golpe; p.abrirD = 6f + 26f * carga;
                        p.adelanteI = 35f * carga + 20f * golpe; p.codoI = 8f + 45f * (carga + golpe);
                        p.bajar = 0.1f * (carga + golpe); p.pieI.z = 0.09f * golpe; p.pieD.z = -0.05f * carga;
                        if (Ficha.Porte != "mano") Soltar(p, Pose.Rampa(t, 0f, 0.4f) - Pose.Rampa(t, 0.8f, DuracionAtacar));
                        break;
                    }
                case SP.Vida.Clips.Dano:
                    {
                        var r = new Resorte(); r.Impulso(330f); float v = t <= 0f ? 0f : r.Tick(t, 160f, 14f);
                        p.inclinar = -v * 1.2f; p.cabezaX = -v; p.abrirI = 6f + v * 1.6f; p.abrirD = 6f + v * 1.6f;
                        p.adelanteI = v * 1.4f; p.adelanteD = v * 1.1f; p.codoI = p.codoD = 8f + Mathf.Abs(v) * 2f; p.bajar = Mathf.Abs(v) * 0.0012f;
                        break;
                    }
                case SP.Vida.Clips.Morir:
                    {
                        int modo = Ficha.Semilla % 3;   // 0 de espaldas, 1 de frente, 2 de costado
                        float aflojar = Pose.Rampa(t, 0f, 0.5f), k = Mathf.Clamp01((t - 0.3f) / 1.0f); k *= k;
                        float grosor = Mathf.Max(ProfTorso * 0.6f, Holgura) / H + (System.Array.IndexOf(Ficha.Prendas, "mochila") >= 0 ? 0.1f : 0f);
                        p.recto = k;
                        if (modo == 2) { p.cuerpoZ = 88f * k; p.cuerpoY = AnchoHombros * 0.55f / H * k; }
                        else { p.cuerpoX = (modo == 1 ? 88f : -88f) * k; p.cuerpoY = grosor * k; }
                        p.bajar = 0.2f * aflojar * (1f - k);
                        p.cabezaX = 25f * aflojar * (1f - k) + (modo == 1 ? -22f : -6f) * k; p.cabezaY = 30f * k;
                        p.codoI = p.codoD = 8f + 25f * aflojar * (1f - k);
                        if (modo == 1) { p.adelanteI = 40f * aflojar + 122f * k; p.adelanteD = 55f * aflojar + 105f * k; p.abrirI = 6f + 14f * k; p.abrirD = 6f + 20f * k; }
                        else if (modo == 0) { p.adelanteI = 50f * aflojar * (1f - k); p.adelanteD = 70f * aflojar * (1f - k); p.abrirI = 6f + 50f * k; p.abrirD = 6f + 30f * k; }
                        else { p.adelanteI = 30f * aflojar; p.adelanteD = 60f * aflojar; p.abrirI = p.abrirD = 8f; }
                        Soltar(p, Pose.Rampa(t, 0.15f, 0.8f));
                        break;
                    }
                case Tirado:
                    {
                        float k = Pose.Rampa(t, 0f, 0.7f), tiembla = Mathf.Sin(t * 9f);
                        p.recto = k; p.cuerpoX = 88f * k; p.cuerpoY = Mathf.Max(ProfTorso * 0.62f, Holgura) / H * k; p.cuerpoAvance = -0.42f * k;
                        p.bajar = 0.4f * (Pose.Rampa(t, 0f, 0.35f) - Pose.Rampa(t, 0.35f, 0.7f));
                        p.adelanteI = p.adelanteD = 162f * k; p.abrirI = p.abrirD = 8f + 24f * k + 3f * tiembla * k; p.codoI = p.codoD = 8f;
                        p.cabezaX = -30f * k + 6f * tiembla * k; p.cabezaY = 12f * Mathf.Sin(t * 1.9f) * k;
                        Soltar(p, Pose.Rampa(t, 0f, 0.45f));
                        break;
                    }
                case Manos:
                    {
                        float k = Pose.Rampa(t, 0f, 0.4f), v = Mathf.Sin(t * 5f);
                        p.adelanteI = p.adelanteD = 20f * k; p.abrirI = p.abrirD = 6f + 140f * k + 6f * v * k; p.codoI = p.codoD = 8f + 40f * k + 6f * v * k;
                        p.inclinar = -5f * k; p.cabezaX = 8f * Mathf.Sin(t * 1.7f); p.cabezaY = 14f * Mathf.Sin(t * 1.1f); p.bajar = 0.05f * k;
                        Soltar(p, k);
                        break;
                    }
                case Congelado:
                    {
                        float k = Pose.Rampa(t, 0f, 0.15f), tiembla = Mathf.Sin(t * 14f);
                        p.bajar = 0.14f * k; p.inclinar = -9f * k + tiembla; p.cabezaX = -6f + 4f * Mathf.Sin(t * 11f); p.cabezaY = 9f * Mathf.Sin(t * 1.6f);
                        p.adelanteI = p.adelanteD = (22f + 4f * tiembla) * k; p.abrirI = p.abrirD = 6f + 26f * k + 3f * tiembla; p.codoI = p.codoD = 8f + 55f * k;
                        break;
                    }
                case Socorrer:
                    {
                        float k = Pose.Rampa(t, 0f, 0.65f), c = Pose.Vaiven(t, 0.7f);
                        p.Arrodillado(); p.bajar *= k; p.pieI *= k; p.pieD *= k;
                        p.inclinar = (30f + 14f * c) * k; p.cabezaX = 25f * k - 6f * c;
                        p.adelanteI = p.adelanteD = (62f + 10f * c) * k; p.abrirI = p.abrirD = 6f - 9f * k; p.codoI = p.codoD = 8f + 14f * k - 6f * c;
                        Soltar(p, k);
                        break;
                    }
                case Esconder:
                    {
                        float k = Pose.Rampa(t, 0f, 0.5f), asoma = Pose.Rampa(Mathf.Sin(t * 1.5f), 0.4f, 1f);
                        p.bajar = (0.6f - 0.1f * asoma) * k; p.inclinar = (38f - 20f * asoma) * k; p.pieI.z = 0.1f * k; p.pieD.z = -0.05f * k;
                        p.cabezaY = 35f * asoma * Mathf.Sin(t * 3f); p.cabezaX = -18f * k;
                        float cima = (LPierna - p.bajar * (LPierna - AltoPie) + LTorso * Mathf.Cos(p.inclinar * Mathf.Deg2Rad) + LCuello + HCabeza * 0.85f) / H;
                        float adelante = LTorso * Mathf.Sin(p.inclinar * Mathf.Deg2Rad) / H;
                        p.ManoI(-0.07f, cima, adelante); p.ManoD(0.07f, cima + 0.012f * Mathf.Sin(t * 8f), adelante);
                        p.poloI = new Vector3(-1f, 0f, 0.2f); p.poloD = new Vector3(1f, 0f, 0.2f);
                        Soltar(p, k);
                        break;
                    }
                case Gritar:
                    {
                        float k = Pose.Rampa(t, 0f, 0.5f), v = Mathf.Sin(t * 7f);
                        if (Ficha.Porte != "mano") Soltar(p, k);
                        p.abrirD = 6f + (128f + 20f * v) * k; p.adelanteD = 15f * k; p.codoD = 8f + (30f + 24f * v) * k;
                        float boca = (AltoHombro + LCuello + HCabeza * 0.35f) / H;
                        p.ManoI(-0.06f, boca, 0.1f); p.poloI = new Vector3(-1f, -0.6f, 0f);
                        p.inclinar = -4f * k + 6f * Mathf.Sin(t * 3.5f) * k; p.cabezaX = -10f * k; p.cabezaY = 25f * Mathf.Sin(t * 1.3f) * k;
                        p.bajar = 0.03f + 0.03f * Mathf.Abs(v);
                        break;
                    }
                case Filmar:
                    {
                        float k = Pose.Rampa(t, 0f, 0.6f), s = Mathf.Sin(t * 1.4f);
                        p.adelanteI = p.adelanteD = 62f * k; p.codoI = p.codoD = 8f + 92f * k; p.abrirI = p.abrirD = 6f - 14f * k;
                        p.girar = 16f * s * k; p.cabezaY = 8f * s; p.inclinar = 4f * Mathf.Sin(t * 2.3f); p.bajar = 0.08f * k; p.pieI.z = 0.05f * k;
                        Soltar(p, k);
                        break;
                    }
                default: throw new System.ArgumentException("clip desconocido: " + clip);
            }
            var puesto = Nodo(Hueso.Puesto).gameObject;
            if (puesto.activeSelf != p.puesto) puesto.SetActive(p.puesto);
            var tel = Nodo(Hueso.Telefono).gameObject;
            if (tel.activeSelf != telefono) tel.SetActive(telefono);
            Aplicar(p);
        }
    }
}
