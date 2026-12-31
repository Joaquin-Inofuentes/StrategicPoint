using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis
{
    // Campanero: alto y flaco, cabeza de campana. Delata su zumbido. Al ver a alguien toma aire (aviso) y su grito llama una horda:
    // matarlo antes lo evita.
    public sealed class InfectadoCampanero : Infectado
    {
        public const int Vida = 110;
        public const float SegundosDeAviso = 2.5f, Recarga = 25f, DistanciaDeGrito = 18f;

        public Action<InfectadoCampanero> AlGritar;
        public float TomandoAire { get; private set; }
        public int Gritos { get; private set; }
        float recarga;
        Renderer campana;

        public override int VidaInicial => Vida;
        public override float Rapidez => 2.2f;
        public override byte DatoDeRed => (byte)Mathf.CeilToInt(Mathf.Clamp01(TomandoAire / SegundosDeAviso) * 255f - 0.001f);   // sin el margen, releer un byte daba byte+1

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            TomandoAire = dato / 255f * SegundosDeAviso;
        }

        protected override void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("campanero_piel", new Color(0.62f, 0.60f, 0.55f), 0.2f);
            var ropa = KitDeEnemigo.Material("campanero_ropa", new Color(0.30f, 0.12f, 0.10f), 0.1f);
            var sal = KitDeEnemigo.Material("salado_sal", new Color(0.92f, 0.90f, 0.86f), 0.75f);
            var bronce = KitDeEnemigo.Material("campanero_bronce", new Color(0.62f, 0.47f, 0.20f), 0.7f, 0.8f, new Color(0.25f, 0.14f, 0.02f));
            cuerpo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, piel, piel, 0.11f);
            KitDeEnemigo.Pieza(cuerpo.Torso, "Pecho", MallaProcedural.Caja(new Vector3(0.34f, 0.7f, 0.2f), 0.05f), ropa, new Vector3(0f, 0.36f, 0f));
            campana = KitDeEnemigo.Pieza(cuerpo.Cabeza, "Campana", MallaProcedural.TroncoDeCono(0.3f, 0.11f, 0.42f, 10), bronce, new Vector3(0f, -0.06f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Badajo", MallaProcedural.Caja(new Vector3(0.09f, 0.14f, 0.09f), 0.04f), sal, new Vector3(0f, -0.12f, 0.05f));
            for (int i = 0; i < 3; i++)
                KitDeEnemigo.Pieza(cuerpo.Torso, "Cristal" + i, MallaProcedural.TroncoDeCono(0.06f, 0.004f, 0.3f, 5), sal, new Vector3(-0.12f + 0.12f * i, 0.62f, -0.1f), new Vector3(-45f, 0f, 20f - 20f * i));
            modelo.localScale = new Vector3(0.95f, 1.18f, 0.95f);
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            Alerta = false; TomandoAire = 0f; recarga = 0f; Gritos = 0;
        }

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive) { TomandoAire = 0f; base.Paso(dt, objetivos); return; }
            recarga -= dt;
            var o = Cercano(objetivos);
            if (o == null) return;
            Vector3 ojos = transform.position + Vector3.up * 1.9f;
            float d = Vector3.Distance(o.transform.position, transform.position);
            if (TomandoAire > 0f)
            {
                TomandoAire += dt;
                if (TomandoAire >= SegundosDeAviso)
                {
                    TomandoAire = 0f; recarga = Recarga; Gritos++;
                    AlGritar?.Invoke(this);
                }
                return;
            }
            if (recarga <= 0f && d <= DistanciaDeGrito && Vision.Libre(ojos, o.transform.position + Vector3.up * 0.5f)) { TomandoAire = 0.0001f; Alerta = true; return; }
            if (Alerta && d > 2f) Mover(Rumbo(o.transform.position, dt), o.transform.position - transform.position, d, dt);
        }

        protected override void Update()
        {
            base.Update();
            if (cuerpo == null || !Salud.IsAlive) return;
            float k = TomandoAire / SegundosDeAviso;
            cuerpo.Torso.localRotation = Quaternion.Euler(-28f * k, 0f, 0f);
            KitDeEnemigo.Iluminar(campana, new Color(1f, 0.5f, 0.1f), 0.1f + 3f * k + (k > 0f ? Mathf.PingPong(Reloj * 6f, 1f) : 0f));
        }
    }

    // Anzuelo: guarda un cable de cristal en el brazo. Desde lejos lo lanza, arrastra a uno y lo lastima; un compañero lo libera pegandole.
    public sealed class InfectadoAnzuelo : Infectado
    {
        public const int Vida = 160, DanoParaSoltar = 30;
        public const float SegundosDeAviso = 1.1f, Recarga = 9f, Minimo = 3f, Maximo = 18f, VelocidadDeArrastre = 2.6f;

        public SupervivienteZombi Presa { get; private set; }
        public Action<InfectadoAnzuelo> AlLanzar;
        public int Capturas { get; private set; }
        float recarga, apuntando, mordida;
        int vidaAlAgarrar, zafadas;
        LineRenderer cable;
        Transform punta;

        public override int VidaInicial => Vida;
        public override float Rapidez => 2.8f;
        public override byte DatoDeRed => (byte)((Presa != null ? Presa.Jugador + 1 : 0) | (apuntando > 0f ? 8 : 0));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            int k = dato & 7;
            Presa = k > 0 && k <= equipo.Count ? equipo[k - 1] : null;
            apuntando = (dato & 8) != 0 ? SegundosDeAviso * 0.5f : 0f;
        }

        protected override void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("anzuelo_piel", new Color(0.50f, 0.52f, 0.58f), 0.3f);
            var ropa = KitDeEnemigo.Material("anzuelo_ropa", new Color(0.16f, 0.24f, 0.20f), 0.1f);
            var sal = KitDeEnemigo.Material("anzuelo_cristal", new Color(0.55f, 0.85f, 0.95f), 0.9f, 0f, new Color(0.15f, 0.5f, 0.7f));
            cuerpo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, ropa, piel, 0.14f);
            KitDeEnemigo.Pieza(cuerpo.Torso, "Pecho", MallaProcedural.Caja(new Vector3(0.46f, 0.6f, 0.28f), 0.07f), ropa, new Vector3(0f, 0.32f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Cara", MallaProcedural.Caja(new Vector3(0.2f, 0.22f, 0.2f), 0.06f), piel, new Vector3(0f, 0.04f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Torso, "Carrete", MallaProcedural.TroncoDeCono(0.18f, 0.18f, 0.16f, 8), sal, new Vector3(0.36f, 0.45f, -0.08f), new Vector3(0f, 0f, 90f));
            punta = KitDeEnemigo.Nodo(cuerpo.Torso, "Punta", new Vector3(0.34f, 0.3f, 0.45f));
            KitDeEnemigo.Pieza(punta, "Gancho", MallaProcedural.TroncoDeCono(0.09f, 0.005f, 0.35f, 4), sal, Vector3.zero, new Vector3(90f, 0f, 0f));
            cable = punta.gameObject.AddComponent<LineRenderer>();
            cable.sharedMaterial = sal; cable.widthMultiplier = 0.06f; cable.positionCount = 2; cable.enabled = false;
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            Soltar(); recarga = 1.5f; apuntando = 0f; Capturas = 0;
        }

        public override void Retirar() { Soltar(); base.Retirar(); }

        public override void Empujar(Vector3 desde) { Soltar(); base.Empujar(desde); }

        public void Soltar()
        {
            if (Presa != null) { Presa.Soltado(this); Presa = null; recarga = Recarga; }
            if (cable != null) cable.enabled = false;
        }

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive) { Soltar(); base.Paso(dt, objetivos); return; }
            recarga -= dt;
            if (Presa != null)
            {
                if (!Presa.EnPie || Presa.Zafadas != zafadas || Salud.Current <= vidaAlAgarrar - DanoParaSoltar) { Soltar(); return; }
                Vector3 d = transform.position - Presa.transform.position; d.y = 0f;
                if (d.magnitude > 1.6f) Presa.Arrastrar(d.normalized * (VelocidadDeArrastre * dt));
                mordida += dt;
                if (mordida >= 1f) { mordida = 0f; Presa.Salud.TakeDamage(7, Id); }
                if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(-d.normalized);
                return;
            }
            var o = Cercano(objetivos);
            if (o == null) return;
            Vector3 hacia = o.transform.position - transform.position; hacia.y = 0f;
            float dist = hacia.magnitude;
            bool aTiro = dist >= Minimo && dist <= Maximo && recarga <= 0f && o.Agarrable && Vision.Libre(transform.position + Vector3.up * 1.4f, o.transform.position + Vector3.up * 0.4f);
            if (aTiro)
            {
                apuntando += dt;
                transform.rotation = Quaternion.LookRotation(hacia.normalized);
                if (apuntando < SegundosDeAviso) return;
                apuntando = 0f; mordida = 0f; Presa = o; Capturas++;
                vidaAlAgarrar = Salud.Current; zafadas = o.Zafadas;   // si la presa se suelta forcejeando, la cuenta cambia y el cable la deja
                o.Agarrado(this);
                AlLanzar?.Invoke(this);
                return;
            }
            apuntando = 0f;
            if (dist < Alcance) { base.Paso(dt, objetivos); return; }   // acorralado: pega como un comun
            if (dist > Minimo + 1f) Mover(Rumbo(o.transform.position, dt), hacia, dist, dt);
        }

        protected override void Update()
        {
            base.Update();
            if (cable == null || cuerpo == null) return;
            cable.enabled = Presa != null && Salud.IsAlive;
            if (cable.enabled) { cable.SetPosition(0, punta.position); cable.SetPosition(1, Presa.transform.position + Vector3.up * 0.2f); }
            if (Salud.IsAlive) cuerpo.Brazos[1].Pose(apuntando > 0f || Presa != null ? -90f : -25f, -10f);
        }
    }
}
