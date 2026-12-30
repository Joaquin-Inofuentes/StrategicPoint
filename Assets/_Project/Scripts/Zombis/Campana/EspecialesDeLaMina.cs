using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Enemigos;

namespace SP.Zombis
{
    // Costra: blindado de frente. Baja la cabeza (aviso), embiste en linea recta, se lleva puesto al primero y lo manda lejos del grupo.
    // El punto debil esta en la espalda: gira despacio, se lo flanquea.
    public sealed partial class InfectadoCostra : Infectado
    {
        public const int Vida = 340, DanoDeEmbestida = 18;
        public const float SegundosDeAviso = 1f, SegundosDeEmbestida = 1.3f, VelocidadDeEmbestida = 10f, SegundosAturdido = 2.2f, Recarga = 8f;
        public const float Minimo = 4f, Maximo = 16f, Empuje = 6f, SegundosDeEmpuje = 0.45f, FactorDeFrente = 0.35f, FactorDeEspalda = 2f, GiroPorSegundo = 100f;

        public Action<InfectadoCostra, SupervivienteZombi> AlArrollar;
        public int Embestidas { get; private set; }
        public bool Embistiendo => corriendo > 0f;
        public bool Aturdido => aturdido > 0f;

        float recarga, aviso, corriendo, aturdido, volando;
        Vector3 rumbo, haciaDonde;
        SupervivienteZombi lanzado;
        Renderer debil;

        public override int VidaInicial => Vida;
        public override float Rapidez => 2.3f;

        // Cuanto del dano entra segun desde donde viene el tiro.
        public override int Mitigar(int dano, Vector3 desde)
        {
            Vector3 d = desde - transform.position; d.y = 0f;
            bool espalda = Vector3.Dot(transform.forward, d.normalized) < -0.25f;
            return Mathf.Max(1, Mathf.RoundToInt(dano * (espalda ? FactorDeEspalda : FactorDeFrente)));
        }

        protected override void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("costra_piel", new Color(0.40f, 0.36f, 0.34f), 0.25f);
            var ropa = KitDeEnemigo.Material("costra_ropa", new Color(0.30f, 0.20f, 0.12f), 0.1f);
            var sal = KitDeEnemigo.Material("costra_placa", new Color(0.93f, 0.93f, 0.97f), 0.85f, 0f, new Color(0.08f, 0.09f, 0.13f));
            var rojo = KitDeEnemigo.Material("costra_debil", new Color(0.95f, 0.2f, 0.15f), 0.6f, 0f, new Color(1.6f, 0.2f, 0.1f));
            cuerpo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, piel, sal, 0.2f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, 0.7f, ropa, piel);
            // Placas de sal al frente y en los hombros; la espalda queda abierta.
            KitDeEnemigo.Pieza(cuerpo.Torso, "Peto", MallaProcedural.Cupula(0.42f, 9, 3), sal, new Vector3(0f, 0.33f, 0.1f), new Vector3(90f, 0f, 0f), new Vector3(1.05f, 0.7f, 1.15f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                KitDeEnemigo.Pieza(cuerpo.Torso, "Hombrera", MallaProcedural.Cupula(0.24f, 7, 2), sal, new Vector3(0.42f * lado, 0.55f, 0.02f), new Vector3(0f, 0f, -35f * lado));
                KitDeEnemigo.Pieza(cuerpo.Torso, "Pico", MallaProcedural.TroncoDeCono(0.09f, 0.004f, 0.4f, 5), sal, new Vector3(0.48f * lado, 0.72f, 0f), new Vector3(0f, 0f, -40f * lado));
                KitDeEnemigo.Pieza(cuerpo.Brazos[i].Pie, "Puno", MallaProcedural.Capsula(0.13f, 0.3f, 7, 2), sal, new Vector3(0f, -0.06f, 0.02f));
            }
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Casco", MallaProcedural.Cupula(0.19f, 8, 3), sal, new Vector3(0f, 0.08f, 0.02f), new Vector3(12f, 0f, 0f));
            debil = KitDeEnemigo.Pieza(cuerpo.Torso, "PuntoDebil", MallaProcedural.Capsula(0.14f, 0.36f, 10, 3), rojo, new Vector3(0f, 0.36f, -0.24f));
            cuerpo.Torso.localRotation = Quaternion.Euler(26f, 0f, 0f);
            modelo.localScale = Vector3.one * 1.18f;
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            recarga = 2f; aviso = corriendo = aturdido = volando = 0f; lanzado = null; Embestidas = 0;
        }

        public override void Empujar(Vector3 desde) { }   // no lo mueve un empujon

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            Volar(dt);
            if (!Salud.IsAlive) { corriendo = 0f; base.Paso(dt, objetivos); return; }
            recarga -= dt;
            if (aturdido > 0f) { aturdido -= dt; return; }
            if (corriendo > 0f) { Correr(dt, objetivos); return; }
            var o = Cercano(objetivos);
            if (o == null) return;
            Vector3 hacia = o.transform.position - transform.position; hacia.y = 0f;
            float d = hacia.magnitude;
            if (recarga <= 0f && d >= Minimo && d <= Maximo && o.EnPie && Vision.Libre(transform.position + Vector3.up * 1.4f, o.transform.position))
            {
                aviso += dt;
                Girar(hacia, GiroPorSegundo * 1.5f * dt);
                if (aviso < SegundosDeAviso) return;
                aviso = 0f; corriendo = 0.0001f; rumbo = hacia.normalized; Embestidas++;
                return;
            }
            aviso = 0f;
            var antes = transform.rotation;
            base.Paso(dt, objetivos);
            transform.rotation = Quaternion.RotateTowards(antes, transform.rotation, GiroPorSegundo * dt);
        }

        void Girar(Vector3 hacia, float grados)
        {
            if (hacia.sqrMagnitude > 0.001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(hacia.normalized), grados);
        }

        void Correr(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            corriendo += dt;
            transform.rotation = Quaternion.LookRotation(rumbo);
            Vector3 nueva = transform.position + rumbo * (VelocidadDeEmbestida * dt);
            bool choco = !NavMesh.SamplePosition(nueva, out var h, 0.5f, NavMesh.AllAreas) || Mathf.Abs(h.position.x - nueva.x) + Mathf.Abs(h.position.z - nueva.z) > 0.3f;
            if (!choco) transform.position = h.position;
            foreach (var s in objetivos)
            {
                Vector3 d = s.transform.position - transform.position; d.y = 0f;
                if (!s.EnPie || d.magnitude > 1.4f) continue;
                s.Salud.TakeDamage(Mathf.RoundToInt(DanoDeEmbestida * Mathf.Min(Fuerza, 1.4f)), Id);
                lanzado = s; volando = SegundosDeEmpuje; haciaDonde = rumbo;
                AlArrollar?.Invoke(this, s);
                Parar(0.6f);
                return;
            }
            if (choco || corriendo >= SegundosDeEmbestida) Parar(SegundosAturdido);
        }

        void Parar(float quieto) { corriendo = 0f; aturdido = quieto; recarga = Recarga; }

        // El arrollado sale despedido (el controlador respeta las paredes).
        void Volar(float dt)
        {
            if (volando <= 0f || lanzado == null) return;
            volando -= dt;
            lanzado.Arrastrar(haciaDonde * (Empuje / SegundosDeEmpuje * dt));
        }

        protected override void Update()
        {
            base.Update();
            if (cuerpo == null || !Salud.IsAlive) return;
            float torso = corriendo > 0f ? 58f : aviso > 0f ? Mathf.Lerp(26f, 52f, aviso / SegundosDeAviso) : aturdido > 0f ? 12f : 26f;
            cuerpo.Torso.localRotation = Quaternion.Euler(torso, 0f, aturdido > 0f ? Mathf.Sin(Reloj * 5f) * 7f : 0f);
            KitDeEnemigo.Iluminar(debil, new Color(1f, 0.15f, 0.08f), 1.4f + Mathf.Sin(Reloj * 4f) * 0.5f + (aturdido > 0f ? 1.2f : 0f));
        }
    }

    // Farolero: quieto en la oscuridad. Una linterna apuntandole (o un tiro) lo enfurece; con las luces apagadas se lo rodea.
    public sealed partial class InfectadoFarolero : Infectado
    {
        public const int Vida = 170;
        public const float AlcanceDeLuz = 13f, AnguloDeLuz = 26f, SegundosDeAguante = 1.3f, DistanciaDeRoce = 1.3f;

        public bool Enfurecido { get; private set; }
        public float Excitacion { get; private set; }
        public Action<InfectadoFarolero> AlEnfurecer;
        Renderer farol;
        Light brillo;

        public override int VidaInicial => Vida;
        public override float Rapidez => Enfurecido ? 4.6f : 0f;
        public override bool Ignorable => !Enfurecido;

        protected override void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("farolero_piel", new Color(0.72f, 0.74f, 0.78f), 0.4f);
            var ropa = KitDeEnemigo.Material("farolero_ropa", new Color(0.16f, 0.17f, 0.2f), 0.1f);
            var luz = KitDeEnemigo.Material("farolero_luz", new Color(0.85f, 0.75f, 0.35f), 0.7f, 0f, new Color(0.5f, 0.4f, 0.1f));
            cuerpo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, piel, piel, 0.085f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, 0.3f, ropa, piel);
            farol = KitDeEnemigo.Pieza(cuerpo.Torso, "Farol", MallaProcedural.Capsula(0.11f, 0.3f, 10, 3), luz, new Vector3(0f, 0.34f, 0.13f));
            for (int i = 0; i < 4; i++)
                KitDeEnemigo.Pieza(cuerpo.Torso, "Costilla", MallaProcedural.Anillo(0.14f, 0.018f, 10), piel, new Vector3(0f, 0.22f + 0.08f * i, 0.04f), new Vector3(18f, 0f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Cresta", MallaProcedural.TroncoDeCono(0.07f, 0.004f, 0.34f, 5), piel, new Vector3(0f, 0.28f, -0.03f), new Vector3(-18f, 0f, 0f));
            brillo = new GameObject("Brillo").AddComponent<Light>();
            brillo.transform.SetParent(cuerpo.Torso, false); brillo.transform.localPosition = new Vector3(0f, 0.34f, 0.35f);
            brillo.type = LightType.Point; brillo.range = 4.5f; brillo.intensity = 0.9f; brillo.color = new Color(1f, 0.8f, 0.35f);
            modelo.localScale = new Vector3(1f, 1.14f, 1f);
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            Enfurecido = false; Excitacion = 0f; Alerta = false;
        }

        public bool Alumbrado(SupervivienteZombi s)
        {
            if (!s.Vivo || !s.Linterna) return false;
            Vector3 d = transform.position - s.transform.position; d.y = 0f;
            if (d.magnitude > AlcanceDeLuz || Vector3.Angle(s.transform.forward, d) > AnguloDeLuz) return false;
            return Vision.Libre(s.transform.position + Vector3.up * 0.5f, transform.position + Vector3.up * 1.3f);
        }

        public void Enfurecer()
        {
            if (Enfurecido) return;
            Enfurecido = true; Alerta = true;
            AlEnfurecer?.Invoke(this);
        }

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive) { base.Paso(dt, objetivos); return; }
            if (!Enfurecido)
            {
                bool luz = false, roce = false;
                foreach (var s in objetivos)
                {
                    if (Alumbrado(s)) luz = true;
                    if (s.EnPie && (s.transform.position - transform.position - Vector3.up * 1.05f).sqrMagnitude < DistanciaDeRoce * DistanciaDeRoce) roce = true;
                }
                Excitacion = luz ? Excitacion + dt : Mathf.Max(0f, Excitacion - dt);
                if (Excitacion >= SegundosDeAguante || roce || Salud.Current < VidaInicial) Enfurecer();
                if (!Enfurecido) return;
            }
            base.Paso(dt, objetivos);
        }

        protected override void Update()
        {
            base.Update();
            if (cuerpo == null) return;
            bool vivo = Salud.IsAlive;
            float k = Enfurecido ? 1f : Excitacion / SegundosDeAguante;
            brillo.enabled = vivo;
            brillo.intensity = 0.7f + 2.2f * k; brillo.color = Color.Lerp(new Color(1f, 0.8f, 0.35f), new Color(1f, 0.2f, 0.1f), k);
            if (!vivo) return;
            KitDeEnemigo.Iluminar(farol, brillo.color, 0.5f + 3f * k + Mathf.Sin(Reloj * (2f + 8f * k)) * 0.2f);
            if (Enfurecido) return;
            cuerpo.Torso.localRotation = Quaternion.Euler(14f + Mathf.Sin(Reloj * 1.1f) * 4f, Mathf.Sin(Reloj * 0.6f) * 12f * (1f - k), 0f);
            for (int i = 0; i < 2; i++) cuerpo.Brazos[i].Pose(-8f - 50f * k, -6f);
        }
    }
}
