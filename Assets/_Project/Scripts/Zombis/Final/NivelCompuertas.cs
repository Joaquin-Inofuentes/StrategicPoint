using System.Collections.Generic;
using UnityEngine;

namespace SP.Zombis
{
    // Capitulo 7, "Compuertas": la represa de Vera. Recuperar los volantes, relevarse entre bomba, traba y mando, aguantar el asedio mientras
    // suben las compuertas y escapar en el camion de Tano. Cierra con el epilogo, que cambia segun cuantos llegaron.
    public sealed partial class NivelCompuertas : NivelDeCierre
    {
        public const float SegundosDeAsedio = 55f, AltoDeCompuerta = 5.5f;

        [Header("Represa")]
        public Transform[] Volantes, Compuertas, Cascadas, BarrasDeTraba;
        public Light Sol;
        public Transform BombaDeMano, RuedaDeTraba, PalancaDeMando, ZonaDelMando, Aguja, Camion, Crecida, Rampa;
        public PuertaZombi RejaDelMando;

        public PuzleRecoger Herramientas { get; private set; }
        public PuzleRelevo Relevo { get; private set; }
        public PuzleZona Asedio { get; private set; }
        float apertura, reloj;
        bool segundaOleada, amanecio;

        public override int Capitulo => 7;
        public override string TituloDelCapitulo => "CAPITULO 7 · COMPUERTAS";
        public override Toma[] Intro => HistoriaDelFinal.IntroDeCompuertas;
        public override Toma[] Final
        {
            get
            {
                var vivo = new bool[4];
                int vivos = 0;
                for (int i = 0; i < 4; i++) { vivo[i] = i >= Supervivientes.Count || Supervivientes[i].Vivo; if (vivo[i]) vivos++; }
                var todo = new List<Toma>(HistoriaDelFinal.FinalDeCompuertas);
                todo.AddRange(HistoriaDelFinal.Epilogo(vivos, vivo));
                return todo.ToArray();
            }
        }
        public override Vector3[] SitiosDelFinal => new[] { new Vector3(-1.1f, 1.95f, 32.4f), new Vector3(1.1f, 1.95f, 32.4f), new Vector3(-1.1f, 1.95f, 34.2f), new Vector3(1.1f, 1.95f, 34.2f) };
        protected override Bounds ZonaDeNavegacion => new Bounds(new Vector3(0f, 2f, 42f), new Vector3(90f, 18f, 110f));
        protected override string TextoDelRefugioFinal => "¡Al camión de Tano! Suban todos y arranquen";
        public override Vector3 LugarEnElRefugio(int k) => CentroDelRefugio + new Vector3(k % 2 == 0 ? -0.9f : 0.9f, 0f, k < 2 ? -0.8f : 1f);

        protected override void ArmarEtapas(System.Random azar)
        {
            Herramientas = new PuzleRecoger(Volantes, "un volante de maniobra");
            Herramientas.AlTomar = k => { Sonar("arma"); Avisar($"Volante {Herramientas.Juntadas}/3"); };
            Relevo = new PuzleRelevo(BombaDeMano, RuedaDeTraba, PalancaDeMando);
            Relevo.AlPresion = p => { if (Aguja != null) Aguja.localRotation = Quaternion.Euler(0f, 0f, 120f - 240f * p); };
            Relevo.AlTraba = t =>
            {
                if (BarrasDeTraba != null)
                    foreach (var b in BarrasDeTraba) b.localScale = new Vector3(1f - 0.92f * t, 1f, 1f);
            };
            Relevo.Mando.AlFallar = () => { Sonar("chispa"); Avisar("Sin presión el mando no responde"); };
            Asedio = new PuzleZona(ZonaDelMando, 10f, SegundosDeAsedio);
            Asedio.AlAvanzar = Abriendo;
            segundaOleada = false;

            Sumar(FaseDelNivel.Fusibles, Herramientas, "Recuperá los tres volantes de maniobra: pañol, camión volcado y taller",
                () => CrearZancudo(Emboscadas[0].position),
                () => { Abrir(RejaDelMando, true); Avisar("VERA: Con eso alcanza. Bomba de presión a la izquierda, traba a la derecha"); });
            Sumar(FaseDelNivel.Tablero, Relevo, "Relevo: bombeen presión, giren la traba y bajen el mando",
                () => { CrearOdre(Emboscadas[1].position); Director.Horda(6); },
                () => { Sonar("energia"); Avisar("¡Las compuertas empiezan a subir!"); });
            Sumar(FaseDelNivel.Alarma, Asedio, "¡Asedio! Aguanten en el mando mientras suben las compuertas",
                () => { Sonar("sirena"); CrearZancudo(Emboscadas[2].position); CrearOdre(Emboscadas[3].position); },
                () => Avisar("¡Abiertas! El agua viene: ¡al camión!"));
            VestirPosturas();
            Abriendo(0f);
        }

        void Abriendo(float k)
        {
            apertura = k;
            if (Compuertas != null)
                for (int i = 0; i < Compuertas.Length; i++)
                {
                    var p = Compuertas[i].localPosition;
                    Compuertas[i].localPosition = new Vector3(p.x, k * AltoDeCompuerta, p.z);
                    Cascadas[i].gameObject.SetActive(k > 0.02f);
                    Cascadas[i].localScale = new Vector3(1f, Mathf.Max(0.02f, k), 1f);
                }
            if (Crecida != null) Crecida.localPosition = new Vector3(0f, -0.4f + 0.55f * k, Crecida.localPosition.z);
            if (k > 0.5f && !segundaOleada && Preparado && SP.Red.Sesion.TengoAutoridad)
            {
                segundaOleada = true;
                CrearZancudo(Emboscadas[1].position);
                Avisar("VERA: ¡Falta la mitad! ¡No se muevan de ahí!");
            }
        }

        protected override void RestaurarEscenario()
        {
            if (PuntoDeControl < 1) Abrir(RejaDelMando, false);
            if (PuntoDeControl < Etapas.Count) { segundaOleada = false; Abriendo(0f); }
        }

        protected override int Trabajo(SupervivienteZombi s)
        {
            if (Relevo == null || Actual == null || Actual.Puzle != Relevo) return 0;
            float p = Relevo.Progreso(s.Jugador);
            if (p <= 0f) return 0;
            return Vector3.Distance(s.transform.position, BombaDeMano.position) < Vector3.Distance(s.transform.position, RuedaDeTraba.position) ? 2 : 3;
        }

        public override float Progreso(int jugador) => Actual != null && Actual.Puzle == Relevo && Relevo.Progreso(jugador) > 0f ? Relevo.Progreso(jugador) : base.Progreso(jugador);

        public override string FotoSugerida(JuegoZombi juego, float enFase)
        {
            var e = Actual;
            if (e != null && e.Puzle == Relevo) return Relevo.Traba > 0.4f && Relevo.Girando ? "4_relevo" : null;
            if (e != null && e.Puzle == Asedio) return Asedio.Avance > 30f ? "5_asedio" : null;
            if (Fase == FaseDelNivel.Refugiarse)
                return EnElRefugio(juego.Yo.transform.position) && enFase > 1f && Encuadrar(juego, new Vector3(0f, 2f, 33f), 9f, 2.5f, 35f) ? "7_refugio_final" : null;
            return base.FotoSugerida(juego, enFase);
        }

        void Update()
        {
            if (!Preparado) return;
            reloj += Time.deltaTime;
            // Espuma de las cascadas.
            if (apertura <= 0.02f || Cascadas == null) return;
            foreach (var c in Cascadas)
                for (int i = 0; i < c.childCount; i++)
                {
                    var g = c.GetChild(i);
                    if (g.name != "Espuma") continue;
                    var p = g.localPosition;
                    float f = Mathf.Repeat(reloj * 1.4f + i * 0.137f, 1f);
                    g.localPosition = new Vector3(p.x, 6f * (1f - f * f), -0.6f - 2.4f * f);
                }
        }

        // ------------------------------------------------------------ cinematicas
        const float Paso = 1f / 30f;

        public override void AnimarCinematica(bool final, int toma, float k)
        {
            if (!final) { Llegada(toma, k); return; }
            int tomasDelFinal = HistoriaDelFinal.FinalDeCompuertas.Length;
            if (toma >= tomasDelFinal) { EnLaCresta(toma - tomasDelFinal, k); return; }

            Abriendo(1f);
            // El camion arranca con todos arriba y el agua lo corre por la quebrada.
            float viaje = toma == 0 ? 0f : Mathf.Clamp01((toma - 1 + k) / 2f);
            Vector3 avance = new Vector3(0f, 0f, -18f * viaje);
            if (Camion != null) Camion.localPosition = avance;
            if (Rampa != null) Rampa.gameObject.SetActive(viaje <= 0f);
            var sitios = SitiosDelFinal;
            for (int i = 0; i < 4; i++) Actor(i, sitios[i] + avance, 0f);
            if (Crecida != null)
            {
                float sube = Mathf.Clamp01((toma + k) / 3f);
                Crecida.localPosition = new Vector3(0f, Mathf.Lerp(0.15f, 0.75f, sube), Mathf.Lerp(0f, -18f, sube));
            }
        }

        // Intro: el grupo entra por la quebrada, Vera sale a recibirlos y Lanz se escapa con la valija.
        void Llegada(int toma, float k)
        {
            for (int i = 0; i < 4; i++)
            {
                var salida = Salidas[i].position;
                if (toma == 0) Caminar(i, salida + new Vector3(0f, 0f, 9f), salida + new Vector3(0f, 0f, 18f), k);
                else
                {
                    var sitio = new Vector3(-2.2f + 1.5f * i, 1.05f, 46.5f - (i % 2) * 0.9f);
                    Actor(i, toma == 1 ? Vector3.Lerp(sitio + new Vector3(0f, 0f, -5f), sitio, Mathf.Clamp01(k * 1.6f)) : sitio, toma == 1 && k < 0.62f ? (float?)null : 0f);
                }
            }
            if (toma >= 1)
            {
                var desde = new Vector3(0f, 0f, 58f); var hasta = new Vector3(0f, 0f, 50.5f);
                float a = toma == 1 ? Mathf.Clamp01(k * 1.5f) : 1f;
                Vera.Poner(toma == 4 ? Vector3.Lerp(hasta, new Vector3(-6f, 0f, 56f), k) : Vector3.Lerp(desde, hasta, a), toma == 4 ? 310f : 180f, toma == 1 ? Mathf.Clamp01(k * 3f - 1.5f) : toma == 4 ? 0.7f : 0f, Paso);
            }
            if (toma == 2) Lanz.Poner(Vector3.Lerp(new Vector3(12f, 0f, 78f), new Vector3(23f, 0f, 81f), k), 75f, k < 0.5f ? 1f : 0f, Paso);
        }

        // Epilogo: amanece sobre la laguna y el grupo mira desde la cresta de la represa.
        void EnLaCresta(int toma, float k)
        {
            if (!amanecio) Amanecer();
            if (Camion != null) Camion.localPosition = new Vector3(0f, 0f, -18f);
            if (Rampa != null) Rampa.gameObject.SetActive(false);
            if (Crecida != null) Crecida.localPosition = new Vector3(0f, 1.1f, 0f);
            for (int i = 0; i < 4; i++)
            {
                var s = Supervivientes[i];
                s.GetComponent<CuerpoDeSuperviviente>().Mostrar(s.Vivo);
                Actor(i, new Vector3(-3.6f + 1.9f * i + (i > 1 ? 1.2f : 0f), 17.55f, 89.2f), toma >= 3 ? 0f : 180f + (i - 1.5f) * 18f);
            }
            Vera.Poner(new Vector3(0.2f, 16.5f, 88.6f), toma >= 3 ? 0f : 180f, toma == 0 ? 1f : 0f, Paso);
        }

        void Amanecer()
        {
            amanecio = true;
            if (!Application.isPlaying) return;
            var cielo = new Color(0.62f, 0.45f, 0.36f);
            RenderSettings.fogColor = cielo;
            RenderSettings.fogStartDistance = 40f; RenderSettings.fogEndDistance = 210f;
            RenderSettings.ambientLight = new Color(0.62f, 0.52f, 0.48f);
            var camara = GetComponent<JuegoZombi>().Camara;
            if (camara != null) camara.backgroundColor = cielo;
            if (Sol != null) { Sol.color = new Color(1f, 0.78f, 0.55f); Sol.intensity = 1.3f; Sol.transform.rotation = Quaternion.Euler(22f, -35f, 0f); }
        }
    }
}
