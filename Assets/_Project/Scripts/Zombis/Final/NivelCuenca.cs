using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis
{
    // Capitulo 6, "La cuenca": el salar en plena tormenta. Alinear la cadena de antenas para recuperar a Vera, llevar una bateria entre dos
    // hasta la caja de la radio y vencer a El Mojon en la estacion de bombeo mojandole la costra con los hidrantes.
    public sealed partial class NivelCuenca : NivelDeCierre
    {
        [Header("Cuenca")]
        public Transform[] Mandos, Platos, Haces, Hidrantes, Chorros;
        public Renderer[] Lamparas;
        public Transform Faro, Bateria, CajaDeRadio, PuntoDelMojon;
        public PuertaZombi PortonDeEstacion;

        public PuzleAntenas Antenas { get; private set; }
        public PuzleCargarDeADos Carga { get; private set; }
        public PuzleJefe Jefatura { get; private set; }
        public InfectadoMojon Mojon { get; private set; }
        readonly float[] rumbos = new float[3];
        float reloj;

        public override int Capitulo => 6;
        public override string TituloDelCapitulo => "CAPITULO 6 · LA CUENCA";
        public override Toma[] Intro => HistoriaDelFinal.IntroDeLaCuenca;
        public override Toma[] Final => HistoriaDelFinal.FinalDeLaCuenca;
        public override Vector3[] SitiosDelFinal => new[] { new Vector3(-1.2f, 1.05f, 127f), new Vector3(0.8f, 1.05f, 126.5f), new Vector3(-2.9f, 1.05f, 127.6f), new Vector3(2.6f, 1.05f, 127.4f) };
        protected override Bounds ZonaDeNavegacion => new Bounds(new Vector3(0f, 0f, 66f), new Vector3(90f, 14f, 160f));
        protected override string TextoDelRefugioFinal => "Entren a la sala de bombas y bajen la persiana";

        protected override void ArmarEtapas(System.Random azar)
        {
            Antenas = new PuzleAntenas(Mandos, Faro.position, azar);
            Antenas.AlGirar = k => { if (Application.isPlaying) Sonar("clic"); else Orientar(true); PintarAntenas(); };
            Carga = new PuzleCargarDeADos(Bateria, CajaDeRadio, "la batería");
            Carga.AlAvisar = m => { Sonar("arma"); Avisar(m); };
            Jefatura = new PuzleJefe(Hidrantes, () => Mojon);
            Jefatura.AlAbrir = k => { Sonar("revienta"); Avisar("¡Hidrante abierto!"); };
            Jefatura.AlChorro = Regar;

            Sumar(FaseDelNivel.Fusibles, Antenas, "Recuperá a Vera: cada plato mira a la siguiente antena y el último a la luz verde",
                () => CrearZancudo(Emboscadas[0].position),
                () => { Sonar("energia"); Avisar("VERA: ¡Los tengo! La radio de la estación está sin batería"); });
            Sumar(FaseDelNivel.Tablero, Carga, "Lleven la batería entre dos hasta la caja de la radio",
                () => { CrearOdre(Emboscadas[1].position); Director.Horda(5); },
                () => { Abrir(PortonDeEstacion, true); Sonar("energia"); Avisar("Las bombas arrancan... y algo se despierta adentro"); });
            Sumar(FaseDelNivel.Tablero, Jefatura, "EL MOJÓN: abran un hidrante cuando lo tengan cerca y disparen mientras está mojado", Despertar,
                () => Avisar("El Mojón cayó. ¡A la sala de bombas!"));
            VestirPosturas();
            PintarAntenas();
            Orientar(true);
        }

        void Despertar()
        {
            Mojon = Infectado.Crear<InfectadoMojon>(transform, 950, "Mojon");
            Mojon.AlPisotear = m => Sonar("caida");
            Mojon.AlEmbestir = m => { Sonar("grito"); Avisar("¡Embiste! ¡Salgan del medio!"); };
            Mojon.Aparecer(PuntoDelMojon.position);
            Mojon.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Especiales.Add(Mojon);
            Sonar("sirena");
        }

        protected override void RestaurarEscenario()
        {
            if (PuntoDeControl < 2) Abrir(PortonDeEstacion, false);
            PintarAntenas();
        }

        protected override int Trabajo(SupervivienteZombi s) => Carga != null && Carga.Lleva(s) ? 1 : 0;

        void PintarAntenas()
        {
            if (Antenas == null) return;
            bool cadena = true;
            for (int i = 2; i >= 0; i--)
            {
                bool bien = Antenas.Puesta[i] == Antenas.Solucion[i];
                cadena &= bien;
                var color = cadena ? new Color(0.2f, 1f, 0.35f) : bien ? new Color(1f, 0.75f, 0.1f) : new Color(1f, 0.15f, 0.1f);
                KitDeEnemigo.Iluminar(Lamparas[i], color, 2.5f);
                foreach (var r in Haces[i].GetComponentsInChildren<Renderer>(true)) KitDeEnemigo.Iluminar(r, color, cadena ? 2f : 0.5f);
            }
        }

        void Orientar(bool ya)
        {
            if (Antenas == null) return;
            for (int i = 0; i < 3; i++)
            {
                float meta = Antenas.Puesta[i] * 45f;
                rumbos[i] = ya ? meta : Mathf.MoveTowardsAngle(rumbos[i], meta, 160f * Time.deltaTime);
                Platos[i].rotation = Quaternion.Euler(0f, rumbos[i], 0f);
                // el haz llega hasta la siguiente antena (o la represa) cuando esta bien puesto
                Vector3 meta3 = i < 2 ? Mandos[i + 1].position : Faro.position;
                Vector3 d = meta3 - Platos[i].position; d.y = 0f;
                float largo = Antenas.Puesta[i] == Antenas.Solucion[i] ? d.magnitude : 7f;
                Haces[i].position = Platos[i].position;
                Haces[i].rotation = Platos[i].rotation;
                Haces[i].localScale = new Vector3(1f, 1f, largo);
            }
        }

        // Chorro de agua dulce: hacia el jefe si esta a tiro, si no hacia adelante; las gotas recorren el arco.
        void Regar(int k, float resta)
        {
            var c = Chorros[k];
            c.gameObject.SetActive(resta > 0f);
            if (resta <= 0f) return;
            Vector3 desde = Hidrantes[k].position;
            Vector3 hasta = desde + Hidrantes[k].forward * -7f;
            if (Mojon != null && Mojon.Salud.IsAlive && Vector3.Distance(Mojon.transform.position, desde) < PuzleJefe.AlcanceDelChorro) hasta = Mojon.transform.position + Vector3.up * 2f;
            float t = SegundosDeAgua;
            for (int i = 0; i < c.childCount; i++)
            {
                float f = Mathf.Repeat(t * 1.6f + i / (float)c.childCount, 1f);
                var g = c.GetChild(i);
                g.position = Vector3.Lerp(desde, hasta, f) + Vector3.up * (Mathf.Sin(f * Mathf.PI) * 2.2f) + new Vector3(Mathf.Sin(i * 7.1f), Mathf.Sin(i * 3.3f), Mathf.Cos(i * 5.7f)) * (0.25f * f);
                g.rotation = Quaternion.LookRotation(hasta - desde);
            }
        }

        float SegundosDeAgua => Application.isPlaying ? Time.time : 0f;

        void Update()
        {
            if (!Preparado || Antenas == null) return;
            reloj += Time.deltaTime;
            Orientar(false);
            if (Faro != null) Faro.localScale = Vector3.one * (1f + Mathf.PingPong(reloj * 1.3f, 0.6f));
        }

        public override string FotoSugerida(JuegoZombi juego, float enFase)
        {
            var e = Actual;
            if (e != null && e.Puzle == Jefatura)
            {
                if (Mojon == null || !Mojon.Salud.IsAlive || TiempoEnLaEtapa < 2f || Cegado(0) > 0f) return null;
                // de frente al jefe, un poco de costado, para que se vean la costra y el nucleo
                // (el muro de la estacion esta en z 84: la camara no lo cruza, o el porton tapa al jefe)
                bool enElPatio = Mojon.transform.position.z > 84f;
                if (!Encuadrar(juego, Mojon.transform.position + Vector3.up * 2f, 8f, 1.2f, Mojon.transform.eulerAngles.y + 25f,
                        desde => (desde.z > 85.5f) == enElPatio && Mathf.Abs(desde.z - 84f) > 1.5f && Mathf.Abs(desde.x) < 22f)) return null;
                return Mojon.Mojado > 0f ? "5_mojon_mojado" : "5_mojon_seco";
            }
            if (e != null && e.Puzle == Carga) return Carga.Portadores == 2 && TiempoEnLaEtapa > 6f && Encuadrar(juego, Bateria.position + Vector3.up * 0.4f, 5.5f, 2.2f, 200f) ? "4_bateria" : null;
            return base.FotoSugerida(juego, enFase);
        }

        public override void AnimarCinematica(bool final, int toma, float k)
        {
            if (final)
            {
                var sitios = SitiosDelFinal;
                float avance = toma > 0 ? 1f : Mathf.Clamp01(k * 1.3f);
                for (int i = 0; i < 4; i++)
                    Actor(i, Vector3.Lerp(sitios[i] + new Vector3(0f, 0f, -3f), sitios[i], avance), avance < 1f ? (float?)null : 180f + (i - 1.5f) * 16f);
                if (toma == 2) Actor(1, sitios[1] + new Vector3(0f, 0f, -1.1f * Mathf.Clamp01(k * 2f)), 180f);   // Tano da el paso
                return;
            }
            // El grupo avanza contra el viento; en la tercera toma Vera se oye y en la ultima El Mojon camina en su estacion.
            for (int i = 0; i < 4; i++)
            {
                var salida = Salidas[i].position;
                if (toma < 4) Caminar(i, salida + new Vector3(0f, 0f, 6.5f), salida + new Vector3(0f, 0f, 11f), (toma + k) / 4f);
            }
            if (toma == 4)
            {
                var m = Figurante<InfectadoMojon>("FigMojon", PuntoDelMojon.position);
                m.transform.SetPositionAndRotation(Vector3.Lerp(new Vector3(-7f, 0f, 108f), new Vector3(1f, 0f, 104f), k), Quaternion.Euler(0f, k < 0.7f ? 118f : 180f, 0f));
            }
        }
    }
}
