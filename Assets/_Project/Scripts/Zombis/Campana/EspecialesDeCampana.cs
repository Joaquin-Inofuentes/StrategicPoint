using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Enemigos;

namespace SP.Zombis
{
    // Zancudo: patas largas y brazos de garra. Se agazapa (aviso), salta por arriba de todo y deja clavado a uno en el piso; se lo saca
    // de encima con un empujon o pegandole entre varios. Si falla el salto queda un momento expuesto.
    public sealed partial class InfectadoZancudo : Infectado
    {
        public const int Vida = 130, DanoParaSoltar = 40, DanoPorZarpazo = 5;
        public const float SegundosDeAviso = 0.9f, SegundosDeSalto = 0.75f, Recarga = 7f, Minimo = 3.5f, Maximo = 14f, Altura = 2.6f;

        public SupervivienteZombi Presa { get; private set; }
        public Action<InfectadoZancudo> AlClavar;
        public int Saltos { get; private set; }
        public bool Saltando => vuelo > 0f;
        float recarga, agazapado, vuelo, zarpa;
        int vidaAlClavar, zafadas;
        Vector3 desde, hasta;
        SupervivienteZombi mira;

        public override int VidaInicial => Vida;
        public override float Rapidez => 3.4f;

        protected override void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("zancudo_piel", new Color(0.66f, 0.62f, 0.52f), 0.3f);
            var ropa = KitDeEnemigo.Material("zancudo_ropa", new Color(0.33f, 0.27f, 0.12f), 0.1f);
            var garra = KitDeEnemigo.Material("zancudo_garra", new Color(0.92f, 0.55f, 0.20f), 0.8f, 0f, new Color(0.5f, 0.2f, 0.02f));
            cuerpo = new CuerpoBipedo(modelo, piel, garra, ropa, piel, 0.09f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, 0.32f, ropa, piel);
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                // Rodillas puntiagudas y garras largas: la silueta se reconoce de lejos.
                KitDeEnemigo.Pieza(cuerpo.Patas[i].Rodilla, "Espolon", MallaProcedural.TroncoDeCono(0.05f, 0.004f, 0.34f, 5), garra, new Vector3(0f, 0.06f, 0.16f), new Vector3(65f, 0f, 0f));
                for (int d = -1; d <= 1; d++)
                    KitDeEnemigo.Pieza(cuerpo.Brazos[i].Pie, "Garra", MallaProcedural.TroncoDeCono(0.022f, 0.002f, 0.26f, 4), garra, new Vector3(d * 0.04f, -0.14f, 0.03f), new Vector3(180f, 0f, d * 12f));
                KitDeEnemigo.Pieza(cuerpo.Torso, "Omoplato", MallaProcedural.TroncoDeCono(0.06f, 0.004f, 0.3f, 5), garra, new Vector3(0.09f * lado, 0.55f, -0.13f), new Vector3(-55f, 0f, -20f * lado));
            }
            cuerpo.Torso.localRotation = Quaternion.Euler(38f, 0f, 0f);
            modelo.localScale = new Vector3(1f, 1.12f, 1f);
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            Soltar(); recarga = 1.5f; agazapado = vuelo = 0f; Saltos = 0; mira = null;
        }

        public override void Retirar() { Soltar(); base.Retirar(); }

        public override void Empujar(Vector3 quien)
        {
            Soltar(); agazapado = 0f;
            if (vuelo <= 0f) base.Empujar(quien);
        }

        public void Soltar()
        {
            if (Presa != null) { Presa.Soltado(this); Presa = null; recarga = Recarga; }
        }

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive)
            {
                Soltar(); vuelo = 0f;
                if (NavMesh.SamplePosition(transform.position, out var piso, 4f, NavMesh.AllAreas)) transform.position = piso.position;
                base.Paso(dt, objetivos);
                return;
            }
            recarga -= dt;
            if (Presa != null)
            {
                if (!Presa.EnPie || Presa.Zafadas != zafadas || Salud.Current <= vidaAlClavar - DanoParaSoltar) { Soltar(); return; }
                zarpa += dt;
                if (zarpa >= 0.8f) { zarpa = 0f; Presa.Salud.TakeDamage(Mathf.RoundToInt(DanoPorZarpazo * Fuerza), Id); }
                return;
            }
            if (vuelo > 0f)
            {
                vuelo += dt;
                float k = Mathf.Clamp01((vuelo - 0.0001f) / SegundosDeSalto);
                transform.position = Vector3.Lerp(desde, hasta, k) + Vector3.up * (Altura * 4f * k * (1f - k));
                if (k < 1f) return;
                vuelo = 0f; recarga = Recarga;
                Vector3 d = mira.transform.position - transform.position; d.y = 0f;
                if (!mira.EnPie || !mira.Agarrable || d.magnitude > 1.5f) { recarga = 3f; return; }
                Presa = mira; vidaAlClavar = Salud.Current; zarpa = 0.4f; zafadas = mira.Zafadas;   // si se suelta forcejeando, la deja
                Presa.Agarrado(this);
                AlClavar?.Invoke(this);
                return;
            }
            var o = Cercano(objetivos);
            if (o == null) return;
            Vector3 hacia = o.transform.position - transform.position; hacia.y = 0f;
            float dist = hacia.magnitude;
            if (recarga <= 0f && dist >= Minimo && dist <= Maximo && o.EnPie && o.Agarrable
                && Vision.Libre(transform.position + Vector3.up * 1.6f, o.transform.position + Vector3.up * 0.5f))
            {
                agazapado += dt;
                transform.rotation = Quaternion.LookRotation(hacia.normalized);
                if (agazapado < SegundosDeAviso) return;
                agazapado = 0f;
                if (!NavMesh.SamplePosition(o.transform.position, out var piso, 2f, NavMesh.AllAreas)) { recarga = 2f; return; }
                mira = o; desde = transform.position; hasta = piso.position; vuelo = 0.0001f; Saltos++;
                return;
            }
            agazapado = 0f;
            if (dist < Alcance) base.Paso(dt, objetivos);
            else Mover(Rumbo(o.transform.position, dt), hacia, dist, dt);
        }

        protected override void Update()
        {
            base.Update();
            if (cuerpo == null || !Salud.IsAlive) return;
            float k = agazapado / SegundosDeAviso;
            modelo.localPosition = new Vector3(0f, -0.3f * k, 0f);
            float torso = Presa != null ? 70f : vuelo > 0f ? 55f : 38f;
            cuerpo.Torso.localRotation = Quaternion.Euler(torso, 0f, 0f);
            if (Presa != null || vuelo > 0f)
                for (int i = 0; i < 2; i++) cuerpo.Brazos[i].Pose(Presa != null ? -70f + Mathf.Sin(Reloj * 14f + i * 3.1f) * 35f : -120f, -15f);
        }
    }

    // Odre: hinchado de salmuera, lento. Al morir (o al llegar encima) revienta: ciega a los que estan cerca y atrae a la horda.
    public sealed partial class InfectadoOdre : Infectado
    {
        public const int Vida = 90, DanoDelEstallido = 10;
        public const float RadioDelEstallido = 4.5f, SegundosCegado = 6f, SegundosDeHinchazon = 1.1f;

        public Action<InfectadoOdre> AlReventar;
        public bool Reventado { get; private set; }
        float hinchazon;
        Transform panza, charco;
        Renderer bolsa;

        public override int VidaInicial => Vida;
        public override float Rapidez => 1.9f;

        protected override void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("odre_piel", new Color(0.50f, 0.62f, 0.50f), 0.5f);
            var ropa = KitDeEnemigo.Material("odre_ropa", new Color(0.22f, 0.18f, 0.28f), 0.1f);
            var salmuera = KitDeEnemigo.Material("odre_salmuera", new Color(0.75f, 0.92f, 0.78f), 0.9f, 0f, new Color(0.14f, 0.36f, 0.2f));
            cuerpo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, piel, piel, 0.19f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, 0.6f, ropa, piel, 0.3f);
            panza = KitDeEnemigo.Nodo(cuerpo.Torso, "Panza", new Vector3(0f, 0.24f, 0.08f));
            bolsa = KitDeEnemigo.Pieza(panza, "Bolsa", MallaProcedural.Capsula(0.36f, 0.76f, 12, 3), salmuera, Vector3.zero);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.26f;
                KitDeEnemigo.Pieza(panza, "Ampolla", MallaProcedural.Capsula(0.09f, 0.19f, 8, 2), salmuera, new Vector3(Mathf.Sin(a) * 0.3f, Mathf.Cos(a * 1.7f) * 0.2f, Mathf.Cos(a) * 0.3f));
            }
            charco = KitDeEnemigo.Nodo(transform, "Charco", new Vector3(0f, 0.03f, 0f));
            KitDeEnemigo.Pieza(charco, "Salpicadura", MallaProcedural.TroncoDeCono(1.8f, 1.3f, 0.03f, 13), salmuera, Vector3.zero);
            charco.gameObject.SetActive(false);
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            Reventado = false; hinchazon = 0f;
            modelo.gameObject.SetActive(true); charco.gameObject.SetActive(false);
        }

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive)
            {
                if (!Reventado)
                {
                    Reventado = true;
                    modelo.gameObject.SetActive(false); charco.gameObject.SetActive(true);
                    AlReventar?.Invoke(this);
                }
                base.Paso(dt, objetivos);
                return;
            }
            var o = Cercano(objetivos);
            if (o == null) return;
            Vector3 hacia = o.transform.position - transform.position; hacia.y = 0f;
            float d = hacia.magnitude;
            if (hinchazon > 0f || d < 1.8f)
            {
                hinchazon += dt;
                if (hinchazon >= SegundosDeHinchazon) Salud.TakeDamage(999, Id);
                return;
            }
            Mover(Rumbo(o.transform.position, dt), hacia, d, dt);
        }

        public override void Empujar(Vector3 desde) { hinchazon = 0f; base.Empujar(desde); }

        protected override void Update()
        {
            base.Update();
            if (panza == null) return;
            panza.localScale = Vector3.one * (1f + Mathf.Sin(Reloj * 3f) * 0.05f + hinchazon / SegundosDeHinchazon * 0.45f);
            if (Salud.IsAlive) KitDeEnemigo.Iluminar(bolsa, new Color(0.3f, 0.9f, 0.4f), 0.15f + hinchazon * 2.5f);
        }
    }
}
