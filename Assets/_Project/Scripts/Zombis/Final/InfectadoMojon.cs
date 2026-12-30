using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Enemigos;

namespace SP.Zombis
{
    // El Mojon: el sereno de la estacion de bombeo, cubierto de costra hasta el doble de su tamano, con un mojon de hormigon soldado al
    // hombro. Seco casi no siente las balas; el agua dulce le ablanda la costra y deja a la vista el nucleo. Pisoton y embestida avisados.
    public sealed partial class InfectadoMojon : Infectado
    {
        public const int Vida = 4200, DanoDelPisoton = 24, DanoDeLaEmbestida = 30;
        public const float RadioDelPisoton = 3.6f, SegundosDeAviso = 1.2f, SegundosDeEmbestida = 1.1f, VelocidadDeEmbestida = 11f;
        public const float EntrePisotones = 2.6f, EntreEmbestidas = 9f, FraccionEnSeco = 0.16f;

        public enum Gesto { Andar, Pisoton, Aviso, Embestida }

        public Gesto Accion { get; private set; }
        public float Mojado { get; private set; }
        public int Embestidas { get; private set; }
        public int Pisotones { get; private set; }
        public Action<InfectadoMojon> AlPisotear, AlEmbestir;

        float enGesto, recargaDeGolpe, recargaDeCarga;
        Vector3 rumboDeCarga;
        readonly HashSet<SupervivienteZombi> embestidos = new HashSet<SupervivienteZombi>();
        Renderer nucleo;
        readonly List<Renderer> costras = new List<Renderer>();
        Transform vapor;
        Material sal, barro;

        public override int VidaInicial => Vida;
        public override float Rapidez => (Mojado > 0f ? 1.4f : 2.3f) * (Salud != null && Salud.Current < Vida * 0.35f ? 1.3f : 1f);

        protected override void ArmarModelo(int indice)
        {
            var col = GetComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 1.6f, 0f); col.height = 3.2f; col.radius = 0.85f;
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("mojon_piel", new Color(0.42f, 0.45f, 0.40f), 0.25f);
            var ropa = KitDeEnemigo.Material("mojon_ropa", new Color(0.18f, 0.17f, 0.15f), 0.1f);
            sal = KitDeEnemigo.Material("mojon_sal", new Color(0.90f, 0.88f, 0.84f), 0.7f);
            barro = KitDeEnemigo.Material("mojon_sal_mojada", new Color(0.36f, 0.42f, 0.46f), 0.95f);
            var hormigon = KitDeEnemigo.Material("mojon_hormigon", new Color(0.62f, 0.60f, 0.55f), 0.1f);
            var rojo = KitDeEnemigo.Material("mojon_franja", new Color(0.70f, 0.12f, 0.08f), 0.3f);
            var luz = KitDeEnemigo.Material("mojon_nucleo", new Color(0.15f, 0.5f, 0.55f), 0.9f, 0f, new Color(0.1f, 0.4f, 0.5f));
            var cuerpoNuevo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, piel, piel, 0.22f);
            cuerpo = cuerpoNuevo;
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, 0.72f, ropa, piel, 0.18f);
            var cristal = MallaProcedural.TroncoDeCono(0.11f, 0.004f, 0.5f, 5);
            var placa = MallaProcedural.Capsula(0.17f, 0.42f, 7, 1);
            for (int i = 0; i < 14; i++)
            {
                float a = i * 2.39f, y = 0.2f + (i % 5) * 0.11f;
                var dir = new Vector3(Mathf.Sin(a) * 0.36f, 0f, -Mathf.Abs(Mathf.Cos(a)) * 0.24f - 0.02f);
                costras.Add(KitDeEnemigo.Pieza(cuerpo.Torso, "Costra", i % 3 == 0 ? placa : cristal, sal, new Vector3(dir.x, y, dir.z), new Vector3(-55f - (i % 3) * 15f, 0f, -Mathf.Sin(a) * 40f)));
            }
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                costras.Add(KitDeEnemigo.Pieza(cuerpo.Brazos[i].Rodilla, "Maza", MallaProcedural.Capsula(0.17f, 0.46f, 8, 2), sal, new Vector3(0f, -0.28f, 0f)));
                costras.Add(KitDeEnemigo.Pieza(cuerpo.Torso, "Hombrera", MallaProcedural.Capsula(0.2f, 0.46f, 8, 2), sal, new Vector3(0.38f * lado, 0.56f, 0f), new Vector3(0f, 0f, 90f - 25f * lado)));
                costras.Add(KitDeEnemigo.Pieza(cuerpo.Patas[i].Cadera, "Greba", MallaProcedural.TroncoDeCono(0.19f, 0.13f, 0.4f, 7), sal, new Vector3(0f, -0.24f, 0f)));
            }
            // el mojon de la ruta, con sus franjas, soldado al hombro
            var poste = KitDeEnemigo.Nodo(cuerpo.Torso, "Mojon", new Vector3(0.34f, 0.74f, -0.12f), new Vector3(-14f, 20f, -22f));
            KitDeEnemigo.Pieza(poste, "Poste", MallaProcedural.TroncoDeCono(0.15f, 0.12f, 0.78f, 6), hormigon, Vector3.zero);
            KitDeEnemigo.Pieza(poste, "Punta", MallaProcedural.TroncoDeCono(0.12f, 0.02f, 0.14f, 6), hormigon, new Vector3(0f, 0.46f, 0f));
            for (int i = 0; i < 2; i++) KitDeEnemigo.Pieza(poste, "Franja", MallaProcedural.TroncoDeCono(0.155f, 0.15f, 0.09f, 6), rojo, new Vector3(0f, 0.08f + i * 0.2f, 0f));
            nucleo = KitDeEnemigo.Pieza(cuerpo.Torso, "Nucleo", MallaProcedural.Capsula(0.13f, 0.34f, 10, 3), luz, new Vector3(0f, 0.34f, 0.25f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Gorra", MallaProcedural.TroncoDeCono(0.16f, 0.12f, 0.09f, 8), ropa, new Vector3(0f, 0.2f, 0f));
            for (int i = 0; i < 2; i++) KitDeEnemigo.Pieza(cuerpo.Cabeza, "Ojo", MallaProcedural.Capsula(0.022f, 0.05f, 6, 1), luz, new Vector3(i == 0 ? -0.05f : 0.05f, 0.07f, 0.12f));
            vapor = KitDeEnemigo.Nodo(cuerpo.Torso, "Vapor", new Vector3(0f, 0.55f, 0f));
            var nube = KitDeEnemigo.Material("vapor", new Color(0.75f, 0.8f, 0.85f), 0f, 0f, new Color(0.18f, 0.2f, 0.22f));
            for (int i = 0; i < 9; i++) KitDeEnemigo.Pieza(vapor, "Bocanada", MallaProcedural.Capsula(0.07f, 0.16f, 6, 2), nube, Vector3.zero);
            vapor.gameObject.SetActive(false);
            modelo.localScale = Vector3.one * 1.85f;
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            Accion = Gesto.Andar; enGesto = 0f; recargaDeGolpe = 1f; recargaDeCarga = 5f; Mojado = 0f; Embestidas = Pisotones = 0;
            Vestir(false);
            Salud.FiltroDeDano = (cuanto, quien, cabeza) => Mojado > 0f ? cuanto : Mathf.Max(1, Mathf.RoundToInt(cuanto * FraccionEnSeco));
        }

        public void Mojar(float segundos)
        {
            if (!Salud.IsAlive) return;
            if (Mojado <= 0f) Vestir(true);
            Mojado = Mathf.Max(Mojado, segundos);
            if (Accion == Gesto.Aviso || Accion == Gesto.Embestida) { Accion = Gesto.Andar; recargaDeCarga = EntreEmbestidas; }
        }

        void Vestir(bool mojado)
        {
            foreach (var r in costras) r.sharedMaterial = mojado ? barro : sal;
            if (vapor != null) vapor.gameObject.SetActive(mojado);
        }

        // Pesa demasiado para correrlo de un empujon.
        public override void Empujar(Vector3 desde) => Alerta = true;

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive) { Mojado = 0f; base.Paso(dt, objetivos); return; }
            if (Mojado > 0f) { Mojado -= dt; if (Mojado <= 0f) Vestir(false); }
            recargaDeGolpe -= dt; recargaDeCarga -= dt;
            var o = Cercano(objetivos);
            if (o == null) return;
            Vector3 hacia = o.transform.position - transform.position; hacia.y = 0f;
            float d = hacia.magnitude;
            switch (Accion)
            {
                case Gesto.Pisoton:
                    enGesto += dt;
                    if (enGesto < SegundosDeAviso) return;
                    foreach (var s in objetivos)
                    {
                        Vector3 v = s.transform.position - transform.position; v.y = 0f;
                        if (s.EnPie && v.magnitude <= RadioDelPisoton) s.Salud.TakeDamage(DanoDelPisoton, Id);
                    }
                    Pisotones++; Accion = Gesto.Andar; recargaDeGolpe = EntrePisotones;
                    AlPisotear?.Invoke(this);
                    return;
                case Gesto.Aviso:
                    enGesto += dt;
                    if (d > 0.1f) { rumboDeCarga = hacia / d; transform.rotation = Quaternion.LookRotation(rumboDeCarga); }
                    if (enGesto < SegundosDeAviso) return;
                    Accion = Gesto.Embestida; enGesto = 0f; embestidos.Clear(); Embestidas++;
                    AlEmbestir?.Invoke(this);
                    return;
                case Gesto.Embestida:
                    enGesto += dt;
                    Vector3 meta = transform.position + rumboDeCarga * (VelocidadDeEmbestida * dt);
                    bool pared = !NavMesh.SamplePosition(meta, out var h, 0.6f, NavMesh.AllAreas);
                    if (!pared) transform.position = h.position;
                    foreach (var s in objetivos)
                    {
                        Vector3 v = s.transform.position - transform.position; v.y = 0f;
                        if (!s.EnPie || v.magnitude > 1.9f || !embestidos.Add(s)) continue;
                        s.Salud.TakeDamage(DanoDeLaEmbestida, Id);
                        s.Arrastrar(rumboDeCarga * 2.2f);
                    }
                    if (pared || enGesto >= SegundosDeEmbestida) { Accion = Gesto.Andar; recargaDeCarga = EntreEmbestidas; recargaDeGolpe = 1.2f; }
                    return;
            }
            if (d < RadioDelPisoton - 0.8f && recargaDeGolpe <= 0f) { Accion = Gesto.Pisoton; enGesto = 0f; return; }
            if (Mojado <= 0f && recargaDeCarga <= 0f && d > 7f && d < 16f && Vision.Libre(transform.position + Vector3.up * 2f, o.transform.position + Vector3.up * 0.5f))
            { Accion = Gesto.Aviso; enGesto = 0f; return; }
            if (d > 1.6f) Mover(Rumbo(o.transform.position, dt), hacia, d, dt);
        }

        protected override void Update()
        {
            if (cuerpo == null) return;
            float dt = Time.deltaTime;
            Animar(dt);
        }

        float reloj, caida;

        // Publico para las cinematicas: caminar pesado, brazos en alto antes del pisoton, agachado antes de embestir, temblor y vapor mojado.
        public void Animar(float dt)
        {
            reloj += dt;
            var escala = 1.85f;
            if (Salud != null && !Salud.IsAlive)
            {
                caida = Mathf.MoveTowards(caida, 1f, dt / 1.2f);
                float rodillas = Mathf.Clamp01(caida * 2f), cae = Mathf.Clamp01(caida * 2f - 1f);
                cuerpo.Caminar(transform.position, rodillas, reloj, dt);
                modelo.localRotation = Quaternion.Euler(78f * cae * cae, 0f, 8f * cae);
                modelo.localPosition = new Vector3(0f, -0.15f * rodillas, 0f);
                modelo.localScale = Vector3.one * escala;
                return;
            }
            caida = 0f;
            float k = Mathf.Clamp01(enGesto / SegundosDeAviso);
            cuerpo.Caminar(transform.position, Accion == Gesto.Aviso ? 0.6f * k : 0f, reloj, dt);
            float balanceo = Mathf.Sin(cuerpo.Fase * Mathf.PI * 2f) * 6f * cuerpo.Marcha;
            float temblor = Mojado > 0f ? Mathf.Sin(reloj * 31f) * 2.5f : 0f;
            modelo.localRotation = Quaternion.Euler(0f, temblor, balanceo);
            modelo.localPosition = Vector3.zero;
            float torso = Accion == Gesto.Embestida ? 48f : Accion == Gesto.Aviso ? 14f + 30f * k : Accion == Gesto.Pisoton ? -24f * k : 14f + (Mojado > 0f ? 14f : 0f);
            cuerpo.Torso.localRotation = Quaternion.Euler(torso, temblor * 2f, 0f);
            for (int i = 0; i < 2; i++)
            {
                float brazo = Accion == Gesto.Pisoton ? -175f * k : Accion == Gesto.Embestida ? 55f : Accion == Gesto.Aviso ? 40f * k
                    : -12f + Mathf.Sin((cuerpo.Fase + i * 0.5f) * Mathf.PI * 2f) * 28f * cuerpo.Marcha + Mathf.Sin(reloj * 1.3f + i) * 4f;
                cuerpo.Brazos[i].Pose(brazo, -18f);
            }
            KitDeEnemigo.Iluminar(nucleo, new Color(0.2f, 0.9f, 1f), Mojado > 0f ? 3f + Mathf.PingPong(reloj * 8f, 2f) : 0.2f);
            if (vapor == null || !vapor.gameObject.activeSelf) return;
            for (int i = 0; i < vapor.childCount; i++)
            {
                float f = Mathf.Repeat(reloj * 0.8f + i * 0.111f, 1f), a = i * 2.4f;
                var b = vapor.GetChild(i);
                b.localPosition = new Vector3(Mathf.Sin(a) * (0.3f + f * 0.25f), f * 0.8f - 0.2f, Mathf.Cos(a) * (0.3f + f * 0.25f));
                b.localScale = Vector3.one * Mathf.Sin(f * Mathf.PI) * 0.9f;
            }
        }
    }
}
