using System.Collections.Generic;
using UnityEngine;
using SP.Combat;
using SP.Enemigos;

namespace SP.Ambiente
{
    public enum FaseDelHeli { Patrulla, Fijando, Rafaga, Cayendo, Destruido }

    // Helicoptero artillado, enemigo o aliado. Orbita Ancla, barre con su reflector y, al encontrar un blanco del otro bando, lo
    // marca en el piso (aviso) antes de disparar la rafaga sobre la marca: moverse o ponerse bajo techo salva. Se puede derribar.
    [RequireComponent(typeof(Health))]
    public sealed class HelicopteroDeAtaque : Peligro, IConBando
    {
        public const int PrimerId = 3000000;
        static int creados;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarIds() => creados = 0;

        public Bando Equipo = Bando.Enemigo;
        public Vector3 Ancla;
        public float RadioDeOrbita = 18f, Altura = 16f, VelocidadAngular = 14f, Alcance = 45f, RadioDelReflector = 4.5f;
        public int VidaMaxima = 600, DanoPorTiro = 6, TirosPorRafaga = 12;
        public float SegundosParaFijar = 3f,   // R10: la marca se ve y suena 3 s antes del primer tiro
         EntreTiros = 0.09f, EntreRafagas = 3.5f, Dispersion = 1.6f;
        public bool Blindado;                 // con el escudo puesto no recibe dano
        public bool Aterrizando;              // baja sobre Ancla y no dispara
        public Bando Bando => Equipo;
        public FaseDelHeli Fase { get; private set; }
        public Health Salud { get; private set; }
        public Health Blanco { get; private set; }
        public Vector3 Marca { get; private set; }
        public int TirosHechos { get; private set; }
        public int Aciertos { get; private set; }
        public bool Derribado => Fase == FaseDelHeli.Cayendo || Fase == FaseDelHeli.Destruido;

        Transform cuerpo, rotor, rotorCola;
        Light reflector;
        Transform haz;
        Material matHaz;
        LineRenderer aro;
        readonly LineRenderer[] trazos = new LineRenderer[5];
        readonly float[] hasta = new float[5];
        ParticleSystem humo;
        float angulo, reloj, proximo, total, caida, frenada;
        public const float SegundosDeCaida = 3.2f;   // R10: el que esta debajo tiene ese tiempo para salir
        int quedan, trazo;
        System.Random azar = new System.Random(5);
        AudioSource motor;

        protected override void Armar()
        {
            Salud = GetComponent<Health>();
            Salud.Initialize(PrimerId + creados++ % 1000, VidaMaxima);
            Salud.FiltroDeDano = (d, a, c) => Blindado ? 0 : d;
            cuerpo = KitDeEnemigo.Nodo(transform, "Cuerpo", Vector3.zero);
            bool aliado = Equipo == Bando.Aliado;
            var chapa = aliado ? KitDeAmbiente.Solido("heli_aliado", new Color(0.22f, 0.34f, 0.26f), 0.45f, 0.4f) : KitDeAmbiente.Solido("heli_enemigo", new Color(0.16f, 0.16f, 0.18f), 0.5f, 0.5f);
            var acento = aliado ? KitDeAmbiente.Solido("heli_azul", new Color(0.1f, 0.6f, 1f), 0.6f, 0f, new Color(0.1f, 0.8f, 2f)) : KitDeAmbiente.Solido("heli_rojo", new Color(0.9f, 0.1f, 0.05f), 0.6f, 0f, new Color(2.2f, 0.15f, 0.05f));
            var vidrio = KitDeAmbiente.Solido("vidrio", new Color(0.1f, 0.15f, 0.2f), 0.9f, 0.6f, new Color(0.5f, 0.45f, 0.25f));
            var gris = KitDeAmbiente.Solido("chasis", new Color(0.12f, 0.12f, 0.13f), 0.3f, 0.4f);
            KitDeEnemigo.Pieza(cuerpo, "Fuselaje", MallaProcedural.Capsula(0.95f, 3.6f, 14, 4), chapa, new Vector3(0f, 0f, 0.2f), new Vector3(90f, 0f, 0f));
            KitDeEnemigo.Pieza(cuerpo, "Carlinga", MallaProcedural.Capsula(0.62f, 1.7f, 12, 3), vidrio, new Vector3(0f, 0.25f, 1.55f), new Vector3(100f, 0f, 0f));
            KitDeAmbiente.Caja(cuerpo, "Cola", new Vector3(0f, 0.2f, -3.2f), new Vector3(0.35f, 0.45f, 3.4f), chapa, false);
            KitDeAmbiente.Caja(cuerpo, "Aleta", new Vector3(0f, 0.8f, -4.7f), new Vector3(0.1f, 1.3f, 0.6f), chapa, false, new Vector3(-20f, 0f, 0f));
            KitDeAmbiente.Caja(cuerpo, "Alas", new Vector3(0f, -0.25f, 0f), new Vector3(3.8f, 0.12f, 0.6f), chapa, false);
            for (int s = -1; s <= 1; s += 2)
            {
                KitDeEnemigo.Pieza(cuerpo, "Coheteras", MallaProcedural.Cilindro(0.25f, 1.1f, 10), gris, new Vector3(1.7f * s, -0.5f, -0.5f), new Vector3(90f, 0f, 0f));
                KitDeAmbiente.Caja(cuerpo, "Patin", new Vector3(0.8f * s, -1.35f, 0.2f), new Vector3(0.1f, 0.1f, 2.8f), gris, false);
                KitDeAmbiente.Caja(cuerpo, "Pata", new Vector3(0.7f * s, -1.05f, 0.2f), new Vector3(0.08f, 0.6f, 0.08f), gris, false, new Vector3(0f, 0f, 20f * s));
                KitDeEnemigo.Pieza(cuerpo, "Luz", MallaProcedural.Cupula(0.13f), acento, new Vector3(1.95f * s, -0.15f, 0f));
            }
            KitDeAmbiente.Caja(cuerpo, "Franja", new Vector3(0f, 0.1f, -2.2f), new Vector3(0.4f, 0.48f, 0.35f), acento, false);
            rotor = KitDeEnemigo.Nodo(cuerpo, "Rotor", new Vector3(0f, 1.25f, 0f));
            KitDeAmbiente.Caja(rotor, "Pala1", Vector3.zero, new Vector3(9f, 0.05f, 0.28f), gris, false);
            KitDeAmbiente.Caja(rotor, "Pala2", Vector3.zero, new Vector3(0.28f, 0.05f, 9f), gris, false);
            KitDeAmbiente.Caja(cuerpo, "Mastil", new Vector3(0f, 1f, 0f), new Vector3(0.18f, 0.5f, 0.18f), gris, false);
            rotorCola = KitDeEnemigo.Nodo(cuerpo, "RotorCola", new Vector3(0.28f, 0.6f, -4.7f));
            KitDeAmbiente.Caja(rotorCola, "Pala", Vector3.zero, new Vector3(0.04f, 1.6f, 0.14f), gris, false);

            var golpe = gameObject.AddComponent<BoxCollider>();
            golpe.center = new Vector3(0f, 0f, -0.6f); golpe.size = new Vector3(3f, 2.4f, 7f);

            reflector = new GameObject("Reflector").AddComponent<Light>();
            reflector.transform.SetParent(transform, false);
            reflector.type = LightType.Spot; reflector.intensity = 260f; reflector.range = 60f; reflector.shadows = LightShadows.Hard;
            reflector.spotAngle = 2f * Mathf.Atan(RadioDelReflector / Altura) * Mathf.Rad2Deg; reflector.innerSpotAngle = reflector.spotAngle * 0.7f;
            matHaz = KitDeAmbiente.Sombreado("Haz", new Color(1f, 0.95f, 0.75f, 0.16f));
            haz = KitDeEnemigo.Pieza(transform, "HazVisible", MallasDeAmbiente.Embudo(1f, h => 0.03f + h * 0.97f, 20, 4), matHaz, Vector3.zero).transform;

            var go = new GameObject("Marca"); go.transform.SetParent(transform, false);
            aro = go.AddComponent<LineRenderer>();
            aro.sharedMaterial = KitDeAmbiente.Solido("marca", Color.black, 0f, 0f, aliado ? new Color(0.1f, 1f, 2f) : new Color(3f, 0.1f, 0.05f));
            aro.useWorldSpace = true; aro.loop = true; aro.positionCount = 32; aro.widthMultiplier = 0.16f; aro.enabled = false;
            var mt = KitDeAmbiente.Solido("trazo_heli", Color.black, 0f, 0f, aliado ? new Color(0.5f, 2.5f, 3f) : new Color(3.5f, 1.2f, 0.2f));
            for (int i = 0; i < trazos.Length; i++)
            {
                var t = new GameObject("Trazo"); t.transform.SetParent(transform, false);
                trazos[i] = t.AddComponent<LineRenderer>();
                trazos[i].sharedMaterial = mt; trazos[i].widthMultiplier = 0.07f; trazos[i].positionCount = 2; trazos[i].enabled = false;
            }
            humo = KitDeAmbiente.Particulas(transform, "Humo", new Color(0.12f, 0.11f, 0.1f, 0.8f), 120, 0f, 2.2f, 1.4f, 0.6f);
            motor = KitDeAmbiente.Fuente(transform, "rotor", true, 110f);
            angulo = 200f;
            transform.position = Ancla + Orbita() + Vector3.up * Altura;
            Marca = Ancla;
        }

        Vector3 Orbita() => Quaternion.Euler(0f, angulo, 0f) * Vector3.forward * RadioDeOrbita;

        public override string Aviso(Vector3 p)
        {
            if (Fase == FaseDelHeli.Cayendo) { var c = p - transform.position; c.y = 0f; return c.magnitude < 8f ? "¡CAE EL HELICOPTERO! CORRE" : null; }
            if (Fase != FaseDelHeli.Fijando && Fase != FaseDelHeli.Rafaga) return null;
            var d = p - Marca; d.y = 0f;
            return d.magnitude < 5f ? "¡EL HELICOPTERO TE MARCA! MOVETE" : null;
        }

        public override Vector3 VientoEn(Vector3 p)
        {
            var d = p - transform.position;
            float h = -d.y; d.y = 0f;
            return h > 0f && h < 12f && d.magnitude < 5f ? d.normalized * 3f : Vector3.zero;   // lavado del rotor
        }

        bool Rival(Health h)
        {
            var b = Afectables.BandoDe(h);
            return h != Salud && b != Bando.Neutral && b != Equipo;
        }

        public Health BuscarBlanco()
        {
            Health mejor = null; float md = float.MaxValue;
            foreach (var h in Afectables.EnRadio(new Vector3(transform.position.x, Ancla.y, transform.position.z), Alcance, alcanzados))
            {
                if (!Rival(h) || h.GetComponent<HelicopteroDeAtaque>() != null) continue;
                float d = (h.transform.position - transform.position).sqrMagnitude;
                if (d < md && Afectables.Despejado(transform.position + Vector3.down * 1.6f, Afectables.CentroDe(h), transform)) { md = d; mejor = h; }
            }
            return mejor;
        }

        protected override void Avanzar(float dt)
        {
            total += dt; reloj += dt;
            rotor.Rotate(0f, (Fase == FaseDelHeli.Destruido ? 0f : 1500f) * dt, 0f, Space.Self);
            rotorCola.Rotate((Fase == FaseDelHeli.Destruido ? 0f : 2000f) * dt, 0f, 0f, Space.Self);
            for (int i = 0; i < trazos.Length; i++) if (trazos[i].enabled && (hasta[i] -= dt) <= 0f) trazos[i].enabled = false;

            if (!Salud.IsAlive && !Derribado) { Fase = FaseDelHeli.Cayendo; reloj = 0f; Apagar(); KitDeAmbiente.SonarEn("explosion", transform.position); KitDeAmbiente.Estallido(transform.position, new Color(1f, 0.55f, 0.1f, 0.75f), 60, 11f, 0.7f, 0.8f); }
            var em = humo.emission;
            em.rateOverTime = Derribado ? 40f : Salud.Current < VidaMaxima / 2 ? 14f : 0f;
            if (Fase == FaseDelHeli.Destruido) return;
            if (Fase == FaseDelHeli.Cayendo)
            {
                if (caida == 0f) frenada = 2f * Mathf.Max(0f, transform.position.y - Ancla.y - 1.2f) / (SegundosDeCaida * SegundosDeCaida);
                caida += frenada * dt;
                transform.position += new Vector3(0f, -caida * dt, 0f);
                cuerpo.Rotate(25f * dt, 280f * dt, 10f * dt, Space.Self);
                if (transform.position.y <= Ancla.y + 1.2f)
                {
                    transform.position = new Vector3(transform.position.x, Ancla.y + 1.2f, transform.position.z);
                    Fase = FaseDelHeli.Destruido; motor.Stop();
                    KitDeAmbiente.SonarEn("explosion", transform.position);
                    KitDeAmbiente.Estallido(transform.position, new Color(1f, 0.6f, 0.1f, 0.75f), 110, 14f, 1.1f, 1.1f);
                    Sacudida.Sumar(transform.position, 1f, 60f);
                    foreach (var h in Afectables.EnRadio(transform.position, 6f, alcanzados)) if (h != Salud) Danar(h, 45);
                }
                return;
            }

            angulo += VelocidadAngular * dt * (Fase == FaseDelHeli.Patrulla ? 1f : 0.3f);
            var meta = Aterrizando ? Ancla + Vector3.up * 1.6f : Ancla + Orbita() + Vector3.up * (Altura + Mathf.Sin(total * 0.9f) * 0.6f);
            transform.position = Vector3.MoveTowards(transform.position, meta, (Aterrizando ? 8f : 14f) * dt);

            if (Aterrizando) { Fase = FaseDelHeli.Patrulla; aro.enabled = false; Orientar(Ancla + Vector3.forward * 20f, dt); Alumbrar(Ancla, false); return; }

            if (Blanco != null && (!Blanco.IsAlive || !Blanco.gameObject.activeInHierarchy)) { Blanco = null; if (Fase != FaseDelHeli.Rafaga) Fase = FaseDelHeli.Patrulla; }
            switch (Fase)
            {
                case FaseDelHeli.Patrulla:
                {
                    var barrido = Ancla + new Vector3(Mathf.Sin(total * 0.45f) * 14f, 0f, Mathf.Sin(total * 0.73f) * 18f);
                    Marca = Vector3.MoveTowards(Marca, barrido, 9f * dt);
                    if (reloj >= EntreRafagas)
                    {
                        Blanco = BuscarBlanco();
                        if (Blanco != null) { Fase = FaseDelHeli.Fijando; reloj = 0f; SP.Sonido.SonidosDeAmbiente.Helicoptero(Blanco.transform.position); }
                        else reloj = EntreRafagas - 0.4f;
                    }
                    break;
                }
                case FaseDelHeli.Fijando:
                    Marca = Vector3.MoveTowards(Marca, PisoDe(Blanco), 12f * dt);
                    if (reloj >= SegundosParaFijar) { Fase = FaseDelHeli.Rafaga; reloj = 0f; quedan = TirosPorRafaga; proximo = 0f; }
                    break;
                case FaseDelHeli.Rafaga:
                    if (Blanco != null) Marca = Vector3.MoveTowards(Marca, PisoDe(Blanco), 2.2f * dt);   // la marca es mas lenta que una persona
                    proximo -= dt;
                    while (proximo <= 0f && quedan > 0) { Disparar(); quedan--; proximo += EntreTiros; }
                    if (quedan <= 0 && proximo <= 0f) { Fase = FaseDelHeli.Patrulla; reloj = 0f; Blanco = null; }
                    break;
            }
            Orientar(Marca, dt);
            Alumbrar(Marca, Fase != FaseDelHeli.Patrulla);
        }

        Vector3 PisoDe(Health h)
        {
            if (h == null) return Marca;
            var c = h.GetComponent<Collider>();
            return c != null ? new Vector3(c.bounds.center.x, c.bounds.min.y, c.bounds.center.z) : h.transform.position;
        }

        void Orientar(Vector3 hacia, float dt)
        {
            var d = hacia - transform.position; d.y = 0f;
            if (d.sqrMagnitude < 0.5f) return;
            cuerpo.rotation = Quaternion.Slerp(cuerpo.rotation, Quaternion.LookRotation(d) * Quaternion.Euler(9f, 0f, 0f), dt * 3f);
            GetComponent<BoxCollider>().center = transform.InverseTransformDirection(cuerpo.forward * -0.6f);
        }

        void Alumbrar(Vector3 punto, bool fijo)
        {
            var origen = transform.position + cuerpo.forward * 1.6f + Vector3.down * 1.1f;
            var d = punto - origen;
            reflector.transform.SetPositionAndRotation(origen, Quaternion.LookRotation(d));
            haz.SetPositionAndRotation(origen, Quaternion.FromToRotation(Vector3.up, d));
            haz.localScale = new Vector3(RadioDelReflector * 0.85f, d.magnitude, RadioDelReflector * 0.85f);
            var rojo = fijo && Equipo == Bando.Enemigo;
            reflector.color = rojo ? new Color(1f, 0.35f, 0.25f) : new Color(1f, 0.95f, 0.8f);
            matHaz.SetColor("_Color", rojo ? new Color(1f, 0.25f, 0.15f, 0.2f) : new Color(1f, 0.95f, 0.75f, 0.13f));
            aro.enabled = fijo;
            if (!fijo) return;
            float r = Fase == FaseDelHeli.Fijando ? Mathf.Lerp(5f, Dispersion, reloj / SegundosParaFijar) : Dispersion;
            for (int i = 0; i < 32; i++)
            {
                float a = i / 32f * Mathf.PI * 2f + total * 2f;
                aro.SetPosition(i, punto + new Vector3(Mathf.Cos(a) * r, 0.25f, Mathf.Sin(a) * r));
            }
        }

        void Disparar()
        {
            TirosHechos++;
            float a = (float)azar.NextDouble() * Mathf.PI * 2f, r = Mathf.Sqrt((float)azar.NextDouble()) * Dispersion;
            var origen = transform.position + cuerpo.forward * 1.8f + Vector3.down * 0.9f;
            var punto = Marca + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            var d = punto - origen;
            // El techo o la pared frenan el tiro.
            if (Physics.Raycast(origen, d.normalized, out var tope, d.magnitude, ~0, QueryTriggerInteraction.Ignore) && tope.collider.GetComponentInParent<Health>() == null) punto = tope.point;
            trazos[trazo].SetPosition(0, origen); trazos[trazo].SetPosition(1, punto); trazos[trazo].enabled = true; hasta[trazo] = 0.07f;
            trazo = (trazo + 1) % trazos.Length;
            KitDeAmbiente.SonarEn("disparo", origen, 0.8f);
            KitDeAmbiente.Estallido(punto + Vector3.up * 0.2f, new Color(1f, 0.75f, 0.35f, 0.9f), 8, 4f, 0.22f, 0.35f);
            foreach (var h in Afectables.EnCaja(punto + Vector3.up * 0.9f, new Vector3(0.55f, 0.9f, 0.55f), Quaternion.identity, alcanzados))
                if (h != Salud) { Danar(h, DanoPorTiro, Equipo == Bando.Enemigo ? -3 : SinAtacante); Aciertos++; }   // en la franja marcada no distingue bandos
        }

        void Apagar()
        {
            reflector.enabled = false; haz.gameObject.SetActive(false); aro.enabled = false; Blanco = null;
            foreach (var t in trazos) t.enabled = false;
        }
    }
}
