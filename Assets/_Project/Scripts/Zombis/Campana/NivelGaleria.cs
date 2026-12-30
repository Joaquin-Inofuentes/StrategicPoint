using TMPro;
using UnityEngine;

namespace SP.Zombis
{
    // Capitulo 5, "Galeria 9": la mina a oscuras. Ventilar (compuertas segun el tablero del capataz), juntar las grabaciones de Nico entre
    // Faroleros, subir en el montacargas por turnos y correr antes de que se derrumbe la galeria alta.
    public sealed partial class NivelGaleria : NivelDeLaLinea
    {
        public const float SegundosDeCarrera = 45f;

        [Header("Galeria 9")]
        public Transform[] Compuertas, Grabaciones, PuestosDeFarolero, Emboscadas, Escombros;
        public Transform Ventilador, AspasDelVentilador, Jaula, TornoAbajo, TornoArriba, Llegada, Meta;
        public TMP_Text Plano;

        public PuzleValvulas Ventilacion { get; private set; }
        public PuzleRecoger Registro { get; private set; }
        public PuzleMontacargas Montacargas { get; private set; }
        public PuzleCarrera Carrera { get; private set; }
        bool ventilando;

        public override int Capitulo => 5;
        public override string TituloDelCapitulo => "CAPITULO 5 · GALERIA 9";
        public override Toma[] Intro => HistoriaDeLaLinea.IntroDeLaGaleria;
        public override Toma[] Final => HistoriaDeLaLinea.FinalDeLaGaleria;
        public override Vector3[] SitiosDelFinal => new[] { new Vector3(-1.2f, 5.05f, 103f), new Vector3(0.9f, 5.05f, 102.6f), new Vector3(-2.8f, 5.05f, 104f), new Vector3(2.6f, 5.05f, 103.8f) };
        protected override Bounds ZonaDeNavegacion => new Bounds(new Vector3(0f, 2f, 56f), new Vector3(50f, 16f, 130f));
        protected override string TextoDelRefugioFinal => "¡La boca de la mina! Metanse todos en la sala del cabrestante y bajen la persiana";
        protected override float TamanoDeHordas => 1.6f;
        protected override float FuerzaDeInfectados => 1.7f;

        protected override void ArmarEtapas(System.Random azar)
        {
            Ventilacion = new PuzleValvulas(Compuertas, Ventilador, azar);
            var texto = "VENTILACION - GALERIA 9";
            for (int i = 0; i < Compuertas.Length; i++) texto += $"\nCOMPUERTA {i + 1}: {PuzleValvulas.Posiciones[Ventilacion.Solucion[i]]}";
            Escribir(Plano, texto);
            Ventilacion.AlGirar = k => { Compuertas[k].localRotation = Quaternion.Euler(0f, Compuertas[k].localEulerAngles.y, -90f * Ventilacion.Puesta[k]); Sonar("clic"); };
            Ventilacion.Bomba.AlFallar = () => { Sonar("chispa"); Avisar("El aire no circula: mira el tablero del capataz"); Director.Horda(6); };
            Registro = new PuzleRecoger(Grabaciones, "una grabación de Nico");
            Registro.AlTomar = k => { Sonar("clic"); Avisar(HistoriaDeLaLinea.Grabaciones[k]); };
            Montacargas = new PuzleMontacargas(Jaula, TornoAbajo, TornoArriba, Llegada);
            Montacargas.AlViajar = n => { Sonar("puerta"); Avisar("El montacargas subio a " + n); };
            Carrera = new PuzleCarrera(Meta, SegundosDeCarrera);
            Carrera.AlDerrumbar = () => Sonar("revienta");
            Carrera.AlAvanzar = Derrumbar;

            Sumar(FaseDelNivel.Fusibles, Ventilacion, "Ventilen la galería: compuertas según el tablero y enciendan el ventilador", () => CrearOdre(Emboscadas[0].position),
                () => { ventilando = true; Sonar("energia"); Avisar("Hay aire. Las grabaciones estan mas adentro: apaguen las luces cerca de los Faroleros"); });
            Sumar(FaseDelNivel.Tablero, Registro, "Junten las grabaciones de Nico sin alumbrar a los Faroleros (F apaga la linterna)", Faroleros);
            // El torno hace ruido: mientras se sube llegan olas.
            Sumar(FaseDelNivel.Alarma, Montacargas, "Suban en el montacargas por turnos: uno mueve el torno", () => CrearCostra(Emboscadas[2].position),
                () => { Horda.RetirarTodos(); RetirarEspeciales(); Avisar("Todos arriba. ¡El techo cruje!"); });
            Sumar(FaseDelNivel.Alarma, Carrera, "¡Derrumbe! Corran hasta la boca de la mina",
                () => { Sonar("revienta"); CrearCostra(Emboscadas[1].position); CrearZancudo(Emboscadas[3].position); },
                () => Avisar("La boca de la mina esta abierta: adentro"));
        }

        void Faroleros()
        {
            foreach (var p in PuestosDeFarolero) CrearFarolero(p.position, p.eulerAngles.y);
        }

        // Caen bloques a lo largo de la galeria alta a medida que pasa el tiempo.
        void Derrumbar(float k)
        {
            for (int i = 0; i < Escombros.Length; i++)
            {
                float cae = Mathf.Clamp01((k - i / (float)Escombros.Length) * Escombros.Length * 0.7f);
                var p = Escombros[i].localPosition;
                Escombros[i].localPosition = new Vector3(p.x, Mathf.Lerp(5f, 0f, cae * cae), p.z);
                Escombros[i].gameObject.SetActive(cae > 0f);
            }
        }

        protected override void RestaurarEscenario()
        {
            ventilando = PuntoDeControl >= 1;
            Derrumbar(0f);
        }

        void Update()
        {
            if (ventilando && AspasDelVentilador != null) AspasDelVentilador.Rotate(0f, 0f, 300f * Time.deltaTime, Space.Self);
        }

        public override void CrearEspecialAlAzar(System.Random azar, Vector3 donde)
        {
            int n = azar.Next(20);
            if (n < 6) CrearCostra(donde); else if (n < 11) CrearZancudo(donde); else if (n < 16) CrearOdre(donde); else CrearAnzuelo(donde);
        }

        public override Vector3 LugarEnElRefugio(int k) => CentroDelRefugio + new Vector3(-2.4f + 1.6f * k, 0f, 1f);

        public override void AnimarCinematica(bool final, int toma, float k)
        {
            var sitios = SitiosDelFinal;
            if (final)
            {
                for (int i = 0; i < 4; i++) Actor(i, sitios[i], (i - 1.5f) * -16f);
                var nico = Figurante<Infectado>("FigNico", new Vector3(0f, 4f, 106.2f));
                nico.Alerta = false;
                nico.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                return;
            }
            for (int i = 0; i < 4; i++)
                if (toma < 3) Caminar(i, Salidas[i].position + new Vector3(0f, 0f, 7f), Salidas[i].position + new Vector3(0f, 0f, 13f), (toma + k) / 3f);
            if (toma == 2)
            {
                var f = Figurante<InfectadoFarolero>("FigFarolero", new Vector3(1.5f, 0f, 44f));
                f.transform.rotation = Quaternion.Euler(0f, 190f, 0f);
                if (k > 0.55f) f.Enfurecer();
            }
        }
    }
}
