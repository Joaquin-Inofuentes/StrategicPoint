using UnityEngine;
using SP.Enemigos;
using SP.Combat;

namespace SP.Ambiente
{
    public enum FaseDelHuracan { Calma, Aviso, Rafaga }

    // Huracan de zona: viento constante con rafagas anunciadas que empujan (a cubierto de una pared no), desvian balas, lluvia,
    // objetos volando que golpean, niebla y relampagos.
    public sealed class Huracan : Peligro
    {
        public Vector3 Direccion = Vector3.right;
        public float VientoBase = 3f, VientoDeRafaga = 16f;
        public float EmpujeBase = 0.6f, EmpujeDeRafaga = 4.2f;     // m/s sobre los cuerpos al descubierto
        public float SegundosDeCalma = 5f, SegundosDeAviso = 3f, SegundosDeRafaga = 3.5f;
        public Vector3 Centro, Tamano = new Vector3(200f, 30f, 200f);
        public float AlcanceDeAbrigo = 2.5f;
        public int DanoDeObjeto = 8;
        public int Objetos = 16;
        public bool Niebla = true, Lluvia = true;
        public System.Func<Vector3, bool> Abrigado;   // zonas techadas del nivel: ahi no hay viento ni golpes

        public FaseDelHuracan Fase { get; private set; }
        public float Intensidad { get; private set; }   // 0 calma .. 1 rafaga
        public int Impactos { get; private set; }
        public int Rafagas { get; private set; }

        float reloj, total, relampago, trueno = -1f, golpeados;
        ParticleSystem lluvia, hojas;
        Transform[] cosas;
        Vector3[] donde;
        float[] pegoHasta;
        Light destello;
        AudioSource voz;
        System.Random azar = new System.Random(11);

        public bool Contiene(Vector3 p)
        {
            var d = p - Centro;
            return Mathf.Abs(d.x) <= Tamano.x * 0.5f && Mathf.Abs(d.z) <= Tamano.z * 0.5f && Mathf.Abs(d.y) <= Tamano.y;
        }

        public float Fuerza => Mathf.Lerp(VientoBase, VientoDeRafaga, Intensidad);
        public bool Expuesto(Vector3 p) => Contiene(p) && (Abrigado == null || !Abrigado(p));
        public override Vector3 VientoEn(Vector3 p) => Expuesto(p) ? Direccion.normalized * Fuerza : Vector3.zero;

        public bool ACubierto(Health h)
        {
            var c = Afectables.CentroDe(h);
            return !Afectables.Despejado(c, c - Direccion.normalized * AlcanceDeAbrigo, h.transform);
        }

        public override string Aviso(Vector3 p)
        {
            if (!Expuesto(p)) return null;
            return Fase == FaseDelHuracan.Aviso ? "¡VIENE UNA RAFAGA! CUBRITE DETRAS DE UNA PARED" : Fase == FaseDelHuracan.Rafaga ? "RAFAGA" : null;
        }

        protected override void Armar()
        {
            var d = Direccion.normalized;
            lluvia = KitDeAmbiente.Particulas(transform, "Lluvia", new Color(0.7f, 0.78f, 0.9f, 0.5f), 900, 750f, 0.9f, 0.05f);
            var sh = lluvia.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(40f, 1f, 40f);
            var er = lluvia.emission; er.enabled = Lluvia;
            var v = lluvia.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World;
            v.x = d.x * 8f; v.y = -20f; v.z = d.z * 8f;
            var r = lluvia.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.045f; r.lengthScale = 1f;
            hojas = KitDeAmbiente.Particulas(transform, "Hojas", new Color(0.55f, 0.6f, 0.3f, 0.9f), 120, 30f, 2.5f, 0.18f);
            var sh2 = hojas.shape; sh2.shapeType = ParticleSystemShapeType.Box; sh2.scale = new Vector3(36f, 5f, 36f);
            var v2 = hojas.velocityOverLifetime; v2.enabled = true; v2.space = ParticleSystemSimulationSpace.World;
            v2.x = d.x * 13f; v2.y = 0f; v2.z = d.z * 13f;
            var nz = hojas.noise; nz.enabled = true; nz.strength = 1.5f; nz.frequency = 0.5f;

            cosas = new Transform[Objetos]; donde = new Vector3[Objetos]; pegoHasta = new float[Objetos];
            var mats = new[] { KitDeAmbiente.Solido("madera", new Color(0.35f, 0.24f, 0.14f)), KitDeAmbiente.Solido("chapa", new Color(0.45f, 0.47f, 0.5f), 0.5f, 0.5f), KitDeAmbiente.Solido("lona", new Color(0.1f, 0.3f, 0.55f)) };
            var mallas = new[] { MallaProcedural.Caja(new Vector3(1.4f, 0.14f, 0.24f)), MallaProcedural.Caja(new Vector3(1f, 0.05f, 0.8f)), MallaProcedural.Caja(new Vector3(0.7f, 0.04f, 0.5f)) };
            for (int i = 0; i < Objetos; i++)
            {
                cosas[i] = KitDeEnemigo.Pieza(transform, "Volando", mallas[i % 3], mats[i % 3], Vector3.zero).transform;
                donde[i] = Sortear(true);
                cosas[i].position = donde[i];
            }
            destello = new GameObject("Relampago").AddComponent<Light>();
            destello.transform.SetParent(transform, false);
            destello.type = LightType.Directional; destello.color = new Color(0.8f, 0.85f, 1f); destello.intensity = 0f; destello.shadows = LightShadows.None;
            destello.transform.rotation = Quaternion.Euler(60f, 40f, 0f);
            if (Niebla)
            {
                RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
                RenderSettings.fogColor = new Color(0.27f, 0.31f, 0.36f); RenderSettings.fogDensity = 0.017f;
            }
            voz = KitDeAmbiente.Fuente(transform, "viento", true, 500f);
            voz.spatialBlend = 0f;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (voz != null && Application.isPlaying) voz.Play();
        }

        Vector3 Sortear(bool cualquiera)
        {
            var d = Direccion.normalized;
            var lado = Vector3.Cross(Vector3.up, d);
            float a = (float)azar.NextDouble(), b = (float)azar.NextDouble(), c = (float)azar.NextDouble();
            float ancho = Mathf.Abs(Vector3.Dot(Tamano, new Vector3(Mathf.Abs(lado.x), 0f, Mathf.Abs(lado.z))));
            float largo = Mathf.Abs(Vector3.Dot(Tamano, new Vector3(Mathf.Abs(d.x), 0f, Mathf.Abs(d.z))));
            return new Vector3(Centro.x, 0.5f + c * 2.8f, Centro.z) + lado * ((a - 0.5f) * ancho) + d * (cualquiera ? (b - 0.5f) * largo : -largo * 0.5f - b * 8f);
        }

        protected override void Avanzar(float dt)
        {
            reloj += dt; total += dt;
            float dura = Fase == FaseDelHuracan.Calma ? SegundosDeCalma : Fase == FaseDelHuracan.Aviso ? SegundosDeAviso : SegundosDeRafaga;
            if (reloj >= dura)
            {
                reloj = 0f;
                Fase = (FaseDelHuracan)(((int)Fase + 1) % 3);
                if (Fase == FaseDelHuracan.Aviso) KitDeAmbiente.SonarEn("alerta", Camara(), 0.7f);
                if (Fase == FaseDelHuracan.Rafaga) Rafagas++;
            }
            Intensidad = Mathf.MoveTowards(Intensidad, Fase == FaseDelHuracan.Rafaga ? 1f : Fase == FaseDelHuracan.Aviso ? 0.25f : 0f, dt * 2.5f);
            voz.volume = (0.35f + 0.65f * Intensidad) * KitDeAmbiente.Volumen;

            var d = Direccion.normalized;
            var camara = Camara();
            SP.Vfx.VfxModos.Lluvia(camara, Centro.y, total);
            lluvia.transform.position = camara + Vector3.up * 12f - d * 7f;
            hojas.transform.position = camara - d * 8f;
            var em = hojas.emission; em.rateOverTime = 15f + 90f * Intensidad;

            float vel = 6f + Fuerza * 0.9f;
            for (int i = 0; i < cosas.Length; i++)
            {
                donde[i] += d * (vel * (0.7f + (i % 5) * 0.12f) * dt);
                donde[i].y = Mathf.Max(0.3f, donde[i].y + Mathf.Sin(total * 3f + i) * 2f * dt);
                if (!Contiene(donde[i]) && Vector3.Dot(donde[i] - Centro, d) > 0f) donde[i] = Sortear(false);
                cosas[i].position = donde[i];
                cosas[i].rotation = Quaternion.Euler(total * 260f + i * 40f, total * 150f + i * 71f, i * 23f);
                if (Intensidad > 0.5f && total > pegoHasta[i] && Contiene(donde[i]))
                    foreach (var h in Afectables.EnCaja(donde[i], new Vector3(0.45f, 0.45f, 0.45f), Quaternion.identity, alcanzados))
                    {
                        if (!Expuesto(h.transform.position)) continue;
                        Danar(h, DanoDeObjeto); Impactos++; pegoHasta[i] = total + 1.5f;
                        KitDeAmbiente.Estallido(donde[i], new Color(0.5f, 0.4f, 0.25f, 0.9f), 14, 4f, 0.15f, 0.5f);
                        break;
                    }
            }

            // Empuje sobre los cuerpos: se consulta alrededor de la camara y en el centro de la zona (lo lejano no se ve ni importa).
            float empuje = Mathf.Lerp(EmpujeBase, EmpujeDeRafaga, Intensidad);
            foreach (var h in Afectables.EnRadio(new Vector3(camara.x, Centro.y, camara.z), 45f, alcanzados))
                if (Expuesto(h.transform.position) && !ACubierto(h)) Afectables.Mover(h, d * (empuje * dt));

            relampago -= dt;
            if (relampago <= -7f - (float)azar.NextDouble() * 6f) { relampago = 0.35f; trueno = 0.9f; }
            destello.intensity = relampago > 0f ? (relampago > 0.22f || relampago < 0.1f ? 2.2f : 0.3f) : 0f;
            if (trueno >= 0f) { trueno -= dt; if (trueno < 0f) { KitDeAmbiente.SonarEn("trueno", camara, 1f); Sacudida.Sumar(camara, 0.25f, 10f); } }
        }

        Vector3 Camara()
        {
            var c = SP.Core.CamaraPrincipal.Actual;
            return c != null ? c.transform.position : Centro;
        }
    }
}
