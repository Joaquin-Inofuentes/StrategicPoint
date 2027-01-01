using SP.Mensajeria;
using UnityEngine;
using SP.Enemigos;

namespace SP.Ambiente
{
    // Tornado: recorre sus puntos, arrastra en espiral a todo lo que tiene vida dentro del radio, levanta y dana en el nucleo y
    // desvia las balas cercanas. El embudo, el polvo y los escombros que orbitan son propios.
    public sealed class Tornado : Peligro
    {
        public Vector3[] Recorrido = new Vector3[0];
        public float Velocidad = 3.5f, Radio = 15f, Nucleo = 3.5f, Arrastre = 5.5f, Giro = 6f, Alto = 34f;
        public int DanoPorGolpe = 9;
        public float EntreGolpes = 0.5f;
        public int Escombros = 36;
        public float SegundosDeAviso = 3f;          // nadie recibe dano antes de llevar este tiempo dentro del radio (R10)
        public int Golpes { get; private set; }
        public float ArrastreAcumulado { get; private set; }

        Transform visual;
        Transform[] piezas;
        float[] fase, altura;
        int siguiente, paso;
        readonly System.Collections.Generic.Dictionary<SP.Combat.Health, Vector3> tramos = new System.Collections.Generic.Dictionary<SP.Combat.Health, Vector3>();
        float golpe, reloj;
        AudioSource voz;
        Light baliza;
        readonly System.Collections.Generic.Dictionary<SP.Combat.Health, (float desde, float visto)> dentroDesde = new System.Collections.Generic.Dictionary<SP.Combat.Health, (float, float)>();
        bool oyenteDentro;

        protected override void Armar()
        {
            visual = KitDeEnemigo.Nodo(transform, "Embudo", Vector3.zero);
            float[] escala = { 0.55f, 1f, 1.45f };
            var colores = new[] { new Color(0.20f, 0.18f, 0.17f, 0.95f), new Color(0.42f, 0.38f, 0.33f, 0.85f), new Color(0.62f, 0.58f, 0.50f, 0.45f) };
            for (int i = 0; i < 3; i++)
            {
                float k = escala[i];
                var mat = KitDeAmbiente.Sombreado("Embudo", colores[i]);
                mat.SetFloat("_Giro", 1.1f - i * 0.3f); mat.SetFloat("_Ondeo", 1.6f);
                KitDeEnemigo.Pieza(visual, "Capa" + i, MallasDeAmbiente.Embudo(Alto, h => (1.2f + 7.5f * h * h + 1.4f * Mathf.Exp(-h * 14f)) * k), mat, Vector3.zero);
            }
            var polvo = KitDeAmbiente.Particulas(visual, "Polvo", new Color(0.55f, 0.48f, 0.38f, 0.55f), 160, 70f, 1.8f, 2.6f);
            var sh = polvo.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = Nucleo * 1.4f; sh.rotation = new Vector3(90f, 0f, 0f);
            var v = polvo.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.Local;
            v.orbitalY = 3f; v.y = 1.5f; v.x = 0f; v.z = 0f; v.orbitalX = 0f; v.orbitalZ = 0f; v.radial = -0.5f;

            piezas = new Transform[Escombros]; fase = new float[Escombros]; altura = new float[Escombros];
            var azar = new System.Random(7);
            var mats = new[] { KitDeAmbiente.Solido("madera", new Color(0.35f, 0.24f, 0.14f)), KitDeAmbiente.Solido("chapa", new Color(0.45f, 0.47f, 0.5f), 0.5f, 0.5f), KitDeAmbiente.Solido("teja", new Color(0.45f, 0.16f, 0.1f)) };
            var mallas = new[] { MallaProcedural.Caja(new Vector3(1.3f, 0.12f, 0.22f)), MallaProcedural.Caja(new Vector3(0.9f, 0.05f, 0.7f)), MallaProcedural.Caja(new Vector3(0.35f, 0.3f, 0.4f)) };
            for (int i = 0; i < Escombros; i++)
            {
                piezas[i] = KitDeEnemigo.Pieza(visual, "Escombro", mallas[i % 3], mats[i % 3], Vector3.zero).transform;
                fase[i] = (float)azar.NextDouble() * Mathf.PI * 2f; altura[i] = (float)azar.NextDouble();
            }
            voz = KitDeAmbiente.Fuente(visual, "tornado", true, 90f);
            baliza = new GameObject("BalizaDeAviso").AddComponent<Light>();
            baliza.transform.SetParent(transform, false); baliza.transform.localPosition = Vector3.up * 2f;
            baliza.type = LightType.Point; baliza.color = new Color(1f, 0.15f, 0.05f); baliza.range = Radio * 1.2f;
            SP.Vfx.VfxModos.Tornado(transform, Radio);
        }

        // Al disiparse (pasadas) nadie se lleva el tiempo acumulado al cruce siguiente.
        protected override void OnDisable()
        {
            base.OnDisable();
            dentroDesde.Clear(); tramos.Clear(); oyenteDentro = false;
        }

        public float DistanciaA(Vector3 p) { var d = p - transform.position; d.y = 0f; return d.magnitude; }

        public override string Aviso(Vector3 p) => Resguardo.Dentro(p) ? null : DistanciaA(p) < Radio * 1.6f ? (DistanciaA(p) < Radio ? "¡EL TORNADO TE ARRASTRA! ALEJATE" : "TORNADO CERCA") : null;

        // Aire: remolino hacia adentro, mas fuerte cerca del nucleo.
        public override Vector3 VientoEn(Vector3 p)
        {
            var d = transform.position - p; d.y = 0f;
            float r = d.magnitude;
            if (r >= Radio || r < 0.01f || p.y > transform.position.y + Alto || Resguardo.Dentro(p)) return Vector3.zero;
            float f = 1f - r / Radio;
            var adentro = d / r;
            return Vector3.Cross(Vector3.up, adentro) * (Giro * 2f * f) + adentro * (Arrastre * f);
        }

        protected override void Avanzar(float dt)
        {
            reloj += dt;
            if (Recorrido.Length > 0)
            {
                var meta = Recorrido[siguiente % Recorrido.Length];
                transform.position = Vector3.MoveTowards(transform.position, meta, Velocidad * dt);
                if ((transform.position - meta).sqrMagnitude < 0.05f) siguiente++;
            }
            for (int i = 0; i < piezas.Length; i++)
            {
                float h = Mathf.Repeat(altura[i] + reloj * 0.06f, 1f);
                float ang = fase[i] + reloj * (4.5f - h * 2.5f), r = 2f + 9f * h * h + (i % 4) * 0.7f;
                piezas[i].localPosition = new Vector3(Mathf.Cos(ang) * r, 0.6f + h * Alto * 0.6f, Mathf.Sin(ang) * r);
                piezas[i].localRotation = Quaternion.Euler(reloj * 190f + i * 37f, ang * Mathf.Rad2Deg, i * 53f);
            }
            golpe -= dt;
            bool pega = golpe <= 0f;
            if (pega) golpe = EntreGolpes;
            baliza.intensity = Mathf.Repeat(reloj * 2f, 1f) < 0.5f ? 30f : 4f;
            bool oye = DistanciaA(Sacudida.Oyente) < Radio;
            if (oye && !oyenteDentro) KitDeAmbiente.SonarEn("alerta", Sacudida.Oyente, 0.8f);
            oyenteDentro = oye;
            paso++;
            var cerca = Afectables.EnRadio(transform.position, Radio, alcanzados);
            int tandas = Afectables.Tandas(cerca.Count);
            foreach (var h in cerca)
            {
                if (Resguardo.Dentro(h.transform.position)) { dentroDesde.Remove(h); tramos.Remove(h); continue; }
                // Solo cuenta el tiempo seguido: quien salio del radio (no estaba en el paso anterior) vuelve a tener sus 3 s de aviso.
                float desde = dentroDesde.TryGetValue(h, out var rato) && reloj - rato.visto <= dt * 1.5f ? rato.desde : reloj - dt;
                dentroDesde[h] = (desde, reloj);
                float r = DistanciaA(h.transform.position);
                float f = Mathf.Clamp01(1f - r / Radio);
                // La atraccion crece hacia el centro pero en el borde se escapa corriendo (5 m/s).
                // VientoEn solo cuando hace falta: en una multitud, en el turno de cada cuerpo.
                var d = Vector3.zero;
                bool controlado = h.TryGetComponent<CharacterController>(out _);
                if (tandas <= 1 || controlado || Afectables.LeToca(h, paso, tandas))
                {
                    d = VientoEn(h.transform.position) * (0.35f + 0.65f * f);
                    if (r < Nucleo && controlado) d.y = 3f;
                }
                ArrastreAcumulado += Afectables.Arrastrar(h, d * dt, paso, tandas, tramos);
                if (pega && r < Nucleo && reloj - desde >= SegundosDeAviso) { Danar(h, DanoPorGolpe); Golpes++; }
            }
            Sacudida.Sumar(transform.position, 0.45f, Radio * 2f);
            Suena.Ambiente.Tornado(transform.position, Radio);
        }
    }
}
