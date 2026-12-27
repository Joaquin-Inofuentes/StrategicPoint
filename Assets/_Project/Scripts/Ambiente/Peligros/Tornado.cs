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
        public int Golpes { get; private set; }
        public float ArrastreAcumulado { get; private set; }

        Transform visual;
        Transform[] piezas;
        float[] fase, altura;
        int siguiente;
        float golpe, reloj;
        AudioSource voz;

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
            SP.Vfx.VfxModos.Tornado(transform, Radio);
        }

        public float DistanciaA(Vector3 p) { var d = p - transform.position; d.y = 0f; return d.magnitude; }

        public override string Aviso(Vector3 p) => DistanciaA(p) < Radio * 1.6f ? (DistanciaA(p) < Radio ? "¡EL TORNADO TE ARRASTRA! ALEJATE" : "TORNADO CERCA") : null;

        // Aire: remolino hacia adentro, mas fuerte cerca del nucleo.
        public override Vector3 VientoEn(Vector3 p)
        {
            var d = transform.position - p; d.y = 0f;
            float r = d.magnitude;
            if (r >= Radio || r < 0.01f || p.y > transform.position.y + Alto) return Vector3.zero;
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
            foreach (var h in Afectables.EnRadio(transform.position, Radio, alcanzados))
            {
                float r = DistanciaA(h.transform.position);
                float f = Mathf.Clamp01(1f - r / Radio);
                // La atraccion crece hacia el centro pero en el borde se escapa corriendo (5 m/s).
                var d = VientoEn(h.transform.position) * (0.35f + 0.65f * f);
                if (r < Nucleo && h.TryGetComponent<CharacterController>(out _)) d.y = 3f;
                if (Afectables.Mover(h, d * dt)) ArrastreAcumulado += d.magnitude * dt;
                if (pega && r < Nucleo) { Danar(h, DanoPorGolpe); Golpes++; }
            }
            Sacudida.Sumar(transform.position, 0.45f, Radio * 2f);
            SP.Sonido.SonidosDeAmbiente.Tornado(transform.position, Radio);
        }
    }
}
