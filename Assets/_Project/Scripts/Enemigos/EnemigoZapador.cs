using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;

namespace SP.Enemigos
{
    // ZAPADOR: minas y cargas (plan 7.E). Traje antiexplosivos con cuello alto y visor, mochila de cargas y pala. Planta minas en la ruta de la
    // escuadra (entre el y su blanco) y lanza cargas por lo bajo a coberturas y vehiculos. Las minas quedan puestas aunque el muera.
    public sealed class EnemigoZapador : EnemigoDeCampo
    {
        public const string Prefijo = "Zapador";
        public const int Vida = 150, TopeSimultaneo = 3, MinasPorZapador = 4;
        public const int DanoDeCarga = 40, DanoDeCargaAVehiculo = 120;
        public const float RadioDeCarga = 3.6f, RangoDeVision = 45f, AlcanceDeCarga = 20f, AlcanceContraVehiculo = 26f,
            EsperaDeCarga = 5f, EsperaDeMina = 7f, VueloDeCarga = 1f, MechaDeCarga = 0.5f;
        public static Color Acento => KitDeEnemigo.AcentoRojo;
        public override int VidaBase => Vida;
        public override SP.Presentation.IconoDeEnemigo Icono => SP.Presentation.IconoDeEnemigo.Mina;
        public static EnemigoZapador Aplicar(Soldier s) => KitDeEnemigo.Convertir<EnemigoZapador>(s, Prefijo, TopeSimultaneo);

        public enum Estado { Reposo, Acercarse, IrAPlantar, Plantando, Lanzando, Retroceso }
        public Estado EstadoActual { get; private set; } = Estado.Reposo;
        public int MinasPuestas { get; private set; }
        public int CargasLanzadas { get; private set; }
        public int CargasEnVuelo => cargas.Count;

        sealed class Carga { public Transform T; public Renderer Luz; public Vector3 Desde, Hasta; public float Edad; public int Dueno; }
        readonly List<Carga> cargas = new List<Carga>();

        CuerpoBipedo cuerpo;
        Transform pala, cargaEnMano;
        Renderer visor, luzDeMochila;
        Resorte golpe;
        float esperaMina = 1f, esperaCarga = 4f, tiempoEnEstado, agachado, lanzado;
        Vector3 sitio, objetivoDeCarga;

        protected override Vector3 TamanoDeColision => new Vector3(0.85f, 1.8f, 0.75f);
        protected override Transform CabezaDelModelo => cuerpo != null ? cuerpo.Cabeza : null;
        protected override float SegundosDeMuerte => 2.2f;

        // -------------------------------------------------------------- modelo
        protected override void ConstruirModelo(Transform raiz)
        {
            var traje = KitDeEnemigo.Material("zapador_traje", new Color(0.37f, 0.40f, 0.25f), 0.15f);
            var placa = KitDeEnemigo.Material("zapador_placa", new Color(0.30f, 0.32f, 0.25f), 0.35f, 0.3f);
            var luz = KitDeEnemigo.Luz(Acento);
            cuerpo = new CuerpoBipedo(raiz, traje, KitDeEnemigo.Caucho, traje, KitDeEnemigo.Caucho, 0.21f);
            var t = cuerpo.Torso; var c = cuerpo.Cabeza;
            KitDeEnemigo.Pieza(cuerpo.Cadera, "Cinturon", MallaProcedural.Caja(new Vector3(0.46f, 0.14f, 0.3f), 0.03f), placa, new Vector3(0f, 0.03f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cadera, "Faldon", MallaProcedural.Cuna(new Vector3(0.26f, 0.26f, 0.1f)), placa, new Vector3(0f, -0.12f, 0.15f));
            KitDeEnemigo.Pieza(t, "Chaleco", MallaProcedural.Caja(new Vector3(0.54f, 0.56f, 0.36f), 0.09f), traje, new Vector3(0f, 0.33f, 0f));
            KitDeEnemigo.Pieza(t, "Peto", MallaProcedural.Cuna(new Vector3(0.4f, 0.36f, 0.12f)), placa, new Vector3(0f, 0.32f, 0.21f));
            var pintura = KitDeEnemigo.Material("zapador_amarillo", new Color(0.86f, 0.72f, 0.10f), 0.2f);
            KitDeEnemigo.Pieza(t, "Franja", MallaProcedural.Caja(new Vector3(0.36f, 0.07f, 0.02f)), pintura, new Vector3(0f, 0.21f, 0.285f));
            for (int i = -2; i <= 2; i++)
                KitDeEnemigo.Pieza(t, "FranjaNegra", MallaProcedural.Caja(new Vector3(0.028f, 0.075f, 0.022f)), KitDeEnemigo.Caucho, new Vector3(0.072f * i, 0.21f, 0.287f), new Vector3(0f, 0f, -35f));
            KitDeEnemigo.Pieza(t, "CuelloAlto", MallaProcedural.TroncoDeCono(0.24f, 0.19f, 0.19f, 10), placa, new Vector3(0f, 0.65f, -0.02f));
            for (int i = -1; i <= 1; i += 2)
                KitDeEnemigo.Pieza(t, "Hombrera", MallaProcedural.Cupula(0.15f, 8, 2), placa, new Vector3(0.34f * i, 0.54f, 0f), new Vector3(0f, 0f, -25f * i));
            // Mochila de cargas: caja grande, tres cilindros asomados y un piloto.
            KitDeEnemigo.Pieza(t, "Mochila", MallaProcedural.Caja(new Vector3(0.54f, 0.6f, 0.28f), 0.05f), KitDeEnemigo.Oliva, new Vector3(0f, 0.34f, -0.31f));
            for (int i = -1; i <= 1; i++)
            {
                KitDeEnemigo.Pieza(t, "CargaGuardada", MallaProcedural.Cilindro(0.065f, 0.24f, 8), KitDeEnemigo.Acero, new Vector3(0.13f * i, 0.68f, -0.32f));
                KitDeEnemigo.Pieza(t, "Espoleta", MallaProcedural.Anillo(0.05f, 0.02f, 8), luz, new Vector3(0.13f * i, 0.81f, -0.32f));
            }
            luzDeMochila = KitDeEnemigo.Pieza(t, "Piloto", MallaProcedural.Capsula(0.035f, 0.09f, 8), luz, new Vector3(0.2f, 0.5f, -0.44f));
            // Casco con visor.
            KitDeEnemigo.Pieza(c, "Casco", MallaProcedural.Cupula(0.19f, 10, 3), placa, new Vector3(0f, 0.08f, 0f));
            KitDeEnemigo.Pieza(c, "Careta", MallaProcedural.Caja(new Vector3(0.3f, 0.2f, 0.26f), 0.06f), traje, new Vector3(0f, 0f, 0.01f));
            visor = KitDeEnemigo.Pieza(c, "Visor", MallaProcedural.Caja(new Vector3(0.24f, 0.07f, 0.03f), 0.01f), luz, new Vector3(0f, 0.04f, 0.15f));
            // Pala en la mano derecha y carga que se prepara en la izquierda.
            pala = KitDeEnemigo.Nodo(cuerpo.Brazos[1].Pie, "Pala", Vector3.zero, new Vector3(-20f, 0f, 0f));
            pala.localScale = Vector3.one * 1.35f;
            KitDeEnemigo.Pieza(pala, "Mango", MallaProcedural.Cilindro(0.022f, 0.7f, 6), KitDeEnemigo.Acero, new Vector3(0f, -0.2f, 0f));
            KitDeEnemigo.Pieza(pala, "Hoja", MallaProcedural.Cuna(new Vector3(0.18f, 0.26f, 0.03f)), KitDeEnemigo.Metal, new Vector3(0f, -0.66f, 0f), new Vector3(180f, 0f, 0f));
            cargaEnMano = KitDeEnemigo.Nodo(cuerpo.Brazos[0].Pie, "CargaEnMano", new Vector3(0f, -0.08f, 0f));
            ArmarCarga(cargaEnMano);
            cargaEnMano.gameObject.SetActive(false);
            SP.Tropa.PielDeSoldado.Vestir(SP.Tropa.NodosDePose.De(cuerpo), SP.Tropa.ClaseDeTropa.Asalto, SP.Tropa.HornoDeSoldados.Uniforme(new Color(0.74f, 0.78f, 0.45f)),
                "Chaleco", "Careta", "Cinturon", "CuelloAlto");
        }

        static Renderer ArmarCarga(Transform t)
        {
            KitDeEnemigo.Pieza(t, "Paquete", MallaProcedural.Caja(new Vector3(0.22f, 0.16f, 0.16f), 0.025f), KitDeEnemigo.Oliva, Vector3.zero);
            KitDeEnemigo.Pieza(t, "Cinta", MallaProcedural.Caja(new Vector3(0.05f, 0.17f, 0.17f)), KitDeEnemigo.Caucho, Vector3.zero);
            return KitDeEnemigo.Pieza(t, "Mecha", MallaProcedural.Capsula(0.03f, 0.08f, 6), KitDeEnemigo.Luz(KitDeEnemigo.AcentoAmarillo), new Vector3(0.07f, 0.11f, 0f));
        }

        // -------------------------------------------------------------- IA
        void Pasar(Estado e) { EstadoActual = e; tiempoEnEstado = 0f; }

        Vehicle VehiculoCercano()
        {
            Vehicle mejor = null; float md = AlcanceContraVehiculo * AlcanceContraVehiculo;
            foreach (var v in Vehicle.Todos)
            {
                if (v == null || v.IsDestroyed || v.Bando != TeamId.Player) continue;
                float d = (v.transform.position - transform.position).sqrMagnitude;
                if (d < md) { md = d; mejor = v; }
            }
            return mejor;
        }

        float Plano(Vector3 p) { var d = p - transform.position; d.y = 0f; return d.magnitude; }

        protected override void Pensar(float dt)
        {
            TickCargas(dt);
            tiempoEnEstado += dt;
            esperaMina -= dt; esperaCarga -= dt;
            Blanco = KitDeEnemigo.BuscarBlanco(transform.position, RangoDeVision);
            var vehiculo = VehiculoCercano();

            switch (EstadoActual)
            {
                case Estado.Plantando:
                    if (Disparar(1.1f)) { Plantar(); Pasar(Estado.Reposo); }
                    else if (!Avisando) Pasar(Estado.Reposo);
                    return;
                case Estado.Lanzando:
                    Mirar(objetivoDeCarga - transform.position, dt, 420f);
                    if (Disparar(0.9f)) { Lanzar(); Pasar(Estado.Reposo); }
                    else if (!Avisando) Pasar(Estado.Reposo);
                    return;
            }

            if (Blanco == null && vehiculo == null) { Pasar(Estado.Reposo); return; }
            Vector3 meta = vehiculo != null ? vehiculo.transform.position : Blanco.transform.position;
            float dist = Plano(meta);

            if (EstadoActual == Estado.IrAPlantar)
            {
                Avanzar(sitio, 4.2f, dt);
                // Llego, o no puede avanzar mas: planta donde esta.
                if (Plano(sitio) < 0.7f || tiempoEnEstado > 2.5f) { Pasar(Estado.Plantando); Avisar(SfxKind.MinaArmada); }
                return;
            }

            float alcance = vehiculo != null ? AlcanceContraVehiculo : AlcanceDeCarga;
            if (esperaCarga <= 0f && dist <= alcance && dist > 4f)
            {
                objetivoDeCarga = meta;
                Pasar(Estado.Lanzando); Avisar(SfxKind.MinaPitido);
            }
            else if (esperaMina <= 0f && dist > 7f && dist < 35f && MinasPuestas < MinasPorZapador && MinaDeZapador.Vigentes < MinaDeZapador.Maximo)
            {
                // Sobre la ruta: a unos metros hacia el blanco, alternando de lado para sembrar un frente.
                var hacia = (meta - transform.position); hacia.y = 0f; hacia.Normalize();
                var lado = Vector3.Cross(Vector3.up, hacia) * (MinasPuestas % 2 == 0 ? 1.6f : -1.6f);
                sitio = transform.position + hacia * Mathf.Min(6f, dist - 6f) + lado;
                Pasar(Estado.IrAPlantar);
            }
            else if (dist < 7f)
            {
                Pasar(Estado.Retroceso);
                Avanzar(transform.position - (meta - transform.position), 3.8f, dt);
            }
            else if (dist > alcance)
            {
                Pasar(Estado.Acercarse);
                Avanzar(meta, 3.8f, dt);
            }
            else
            {
                Pasar(Estado.Reposo);
                Mirar(meta - transform.position, dt, 240f);
            }
        }

        void Plantar()
        {
            esperaMina = EsperaDeMina;
            var suelo = transform.position + transform.forward * 0.5f;
            suelo.y = transform.position.y - SoldierMotor.PivoteSobrePiso;
            if (MinaDeZapador.Crear(suelo, Soldado.Id) != null) MinasPuestas++;
        }

        void Lanzar()
        {
            esperaCarga = EsperaDeCarga;
            var vehiculo = VehiculoCercano();
            if (vehiculo != null) objetivoDeCarga = vehiculo.transform.position;
            var hasta = objetivoDeCarga;
            hasta.y = objetivoDeCarga.y - (vehiculo != null ? 0f : SoldierMotor.PivoteSobrePiso);
            var t = new GameObject("CargaDeZapador").transform;
            var luz = ArmarCarga(t);
            t.localScale = Vector3.one * 1.4f;
            var desde = transform.position + transform.forward * 0.5f;
            t.position = desde;
            cargas.Add(new Carga { T = t, Luz = luz, Desde = desde, Hasta = hasta, Dueno = Soldado.Id });
            CargasLanzadas++;
        }

        void TickCargas(float dt)
        {
            for (int i = cargas.Count - 1; i >= 0; i--)
            {
                var c = cargas[i];
                if (c.T == null) { cargas.RemoveAt(i); continue; }
                c.Edad += dt;
                float k = Mathf.Clamp01(c.Edad / VueloDeCarga);
                c.T.position = Vector3.Lerp(c.Desde, c.Hasta, k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 2.2f + 0.12f);
                if (k < 1f) c.T.Rotate(360f * dt, 200f * dt, 0f, Space.Self);
                KitDeEnemigo.Iluminar(c.Luz, Acento, Mathf.Repeat(c.Edad * (k < 1f ? 6f : 14f), 1f) < 0.5f ? 6f : 0.3f);
                if (c.Edad < VueloDeCarga + MechaDeCarga) continue;
                cargas.RemoveAt(i);
                Destruir(c.T);
                Explosiones.Estallar(c.Hasta, RadioDeCarga, DanoDeCarga, DanoDeCargaAVehiculo, c.Dueno);
                if (Application.isPlaying) Projectile.DestruirObstaculosEnRadio(c.Hasta + Vector3.up * 0.3f, 2f, c.Dueno);   // rompe la cobertura
            }
        }

        static void Destruir(Transform t)
        {
            if (t == null) return;
            if (Application.isPlaying) Destroy(t.gameObject);
            else DestroyImmediate(t.gameObject);
        }

        // -------------------------------------------------------------- animacion
        protected override void AlRecibirImpacto(int dano) => golpe.Impulso(Mathf.Clamp(dano * 6f, 80f, 260f));

        protected override void Animar(float dt)
        {
            bool planta = EstadoActual == Estado.Plantando, lanza = EstadoActual == Estado.Lanzando;
            agachado = Mathf.MoveTowards(agachado, planta ? 1f : lanza ? 0.45f : 0f, 3f * dt);
            cuerpo.Caminar(transform.position, agachado, Reloj, dt);
            cuerpo.BalancearBrazos(Reloj);
            float sacudon = golpe.Tick(dt);
            float torso = 16f + 10f * cuerpo.Marcha + 26f * agachado - sacudon;   // trote encorvado
            float giro = Mathf.Sin(cuerpo.Fase * Mathf.PI * 2f) * 7f * cuerpo.Marcha + Mathf.Sin(Reloj * 0.6f) * 6f * (1f - cuerpo.Marcha);

            lanzado = Mathf.MoveTowards(lanzado, 0f, 2.5f * dt);
            if (planta)
            {
                // Cava: la pala sube y baja mientras la otra mano apoya la mina.
                float pico = Mathf.Sin(Reloj * 13f);
                cuerpo.Brazos[1].Pose(-48f - 26f * pico, -30f + 16f * pico);
                cuerpo.Brazos[0].Pose(-62f, -14f);
                giro = 0f;
            }
            else if (lanza)
            {
                float k = Mathf.Clamp01((Reloj - InicioDelAviso) / 0.9f);
                cuerpo.Brazos[0].Pose(Mathf.Lerp(-10f, 75f, k), -20f);   // toma impulso por lo bajo
                cuerpo.Brazos[1].Pose(-35f * k, -30f);
                giro = -28f * k;
                torso += 12f * k;
            }
            else if (lanzado > 0f)
            {
                cuerpo.Brazos[0].Pose(-95f * lanzado, -8f);
                giro = 22f * lanzado;
            }
            if (cargaEnMano.gameObject.activeSelf != lanza) { if (!lanza) lanzado = 1f; cargaEnMano.gameObject.SetActive(lanza); }
            pala.gameObject.SetActive(!lanza);

            cuerpo.Torso.localRotation = Quaternion.Euler(torso, giro, 0f);
            cuerpo.Cabeza.localRotation = Quaternion.Euler(-torso * 0.75f, -giro * 0.6f, 0f);

            float aviso = Avisando ? (Mathf.Repeat(Reloj * 8f, 1f) < 0.5f ? 7f : 1f) : 2.2f;
            KitDeEnemigo.Iluminar(visor, ColorDeAviso(Acento), aviso);
            KitDeEnemigo.Iluminar(luzDeMochila, ColorDeAviso(Acento), Reloj % 1f < 0.2f ? 5f : 0.6f);
        }

        protected override void AlMorir() { if (cargaEnMano != null) cargaEnMano.gameObject.SetActive(false); }

        // Muerte rodando: una vuelta y cuarto sobre el costado, encogido, y queda tendido de lado.
        protected override void AnimarMuerte(float dt)
        {
            TickCargas(dt);   // las que ya estaban en el aire estallan igual
            float k = Mathf.Clamp01(TiempoMuerto / 1.1f);
            float suave = 1f - (1f - k) * (1f - k);
            float encogido = Mathf.Sin(k * Mathf.PI);
            var centro = new Vector3(suave * 1.3f, Mathf.Lerp(0.9f, 0.25f, suave) + encogido * 0.15f, 0f);
            // gira alrededor del centro del cuerpo, no de los pies
            var rot = Quaternion.AngleAxis(-450f * suave, Vector3.forward);
            Modelo.localRotation = rot;
            Modelo.localPosition = new Vector3(0f, -SoldierMotor.PivoteSobrePiso, 0f) + centro - rot * new Vector3(0f, 0.9f, 0f);
            for (int i = 0; i < 2; i++)
            {
                cuerpo.Patas[i].Pose(-70f * encogido - 8f, 100f * encogido + 10f);
                cuerpo.Brazos[i].Pose(-80f * encogido + 20f * i, -90f * encogido - 15f);
            }
            cuerpo.Torso.localRotation = Quaternion.Euler(45f * encogido, 0f, 0f);
            KitDeEnemigo.Iluminar(visor, ColorDeAviso(Acento), Mathf.Lerp(3f, 0f, k));
            KitDeEnemigo.Iluminar(luzDeMochila, ColorDeAviso(Acento), Mathf.Lerp(3f, 0f, k));
        }

        protected override void AlLiberar()
        {
            foreach (var c in cargas) Destruir(c.T);
            cargas.Clear();
        }
    }
}
