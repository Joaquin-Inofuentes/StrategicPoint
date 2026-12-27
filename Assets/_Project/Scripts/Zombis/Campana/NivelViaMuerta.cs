using TMPro;
using UnityEngine;

namespace SP.Zombis
{
    // Capitulo 4, "Via muerta": playa ferroviaria de cargas. Llevar la bateria a la locomotora entre dos, armar los cambios de via desde la
    // cabina con un companero en tierra y aguantar mientras el motor toma temperatura. El grupo sale en el furgon de cola.
    public sealed partial class NivelViaMuerta : NivelDeLaLinea
    {
        public const float SegundosDeArranque = 55f;

        [Header("Via muerta")]
        public Transform Bateria, BocaDeLaLocomotora, Autorizar, ZonaDeLaLocomotora, Tren;
        public Transform[] Palancas, Postes, Agujas, Emboscadas;
        public Renderer[] Faroles;              // luz de cada poste de senales
        public TMP_Text[] Tableros;             // texto pintado junto a cada poste
        public TMP_Text Cabina;
        public Light FaroDeLaLocomotora;

        public PuzleCargarDeADos Carga { get; private set; }
        public PuzleCambioDeVia Vias { get; private set; }
        public PuzleZona Arranque { get; private set; }

        public override int Capitulo => 4;
        public override string TituloDelCapitulo => "CAPITULO 4 · VÍA MUERTA";
        public override Toma[] Intro => HistoriaDeLaLinea.IntroDeLaVia;
        public override Toma[] Final => HistoriaDeLaLinea.FinalDeLaVia;
        public override Vector3[] SitiosDelFinal => new[] { new Vector3(-1f, 1.05f, 91.6f), new Vector3(0.8f, 1.05f, 91.2f), new Vector3(-1.6f, 1.05f, 93.4f), new Vector3(1.6f, 1.05f, 93.2f) };
        protected override Bounds ZonaDeNavegacion => new Bounds(new Vector3(0f, 0f, 52f), new Vector3(80f, 12f, 130f));
        protected override string TextoDelRefugioFinal => "¡El tren sale! Suban todos al furgón de cola y cierren la puerta";
        protected override float TamanoDeHordas => 1.7f;

        protected override void ArmarEtapas(System.Random azar)
        {
            Carga = new PuzleCargarDeADos(Bateria, BocaDeLaLocomotora, "la batería") { AlAvisar = t => { Avisar(t); Sonar("arma"); } };
            Vias = new PuzleCambioDeVia(Palancas, Postes, Autorizar, azar);
            Vias.AlCambiar = k => { PintarVia(k); Sonar("clic"); };
            Vias.AlVer = (k, s) => { PintarVia(k); Avisar($"{s.Nombre}: el cambio {k + 1} va en {PuzleCambioDeVia.Nombre(Vias.Solucion[k])}"); Sonar("clic"); };
            Vias.Autorizar.AlFallar = () => { Sonar("chispa"); Avisar("¡Bocinazo! Los cambios no coinciden con los postes"); Director.Horda(8); };
            Arranque = new PuzleZona(ZonaDeLaLocomotora, 10f, SegundosDeArranque);
            for (int i = 0; i < Palancas.Length; i++) PintarVia(i);

            Sumar(FaseDelNivel.Fusibles, Carga, "Lleven la batería del taller a la locomotora, entre dos", () => CrearCostra(Emboscadas[0].position),
                () => { if (FaroDeLaLocomotora != null) FaroDeLaLocomotora.enabled = true; Sonar("energia"); Avisar("La locomotora tiene corriente. Ahora, los cambios"); });
            Sumar(FaseDelNivel.Tablero, Vias, "Armen la vía: palancas en la cabina, la posición se lee en cada poste", () => { CrearCostra(Emboscadas[1].position); Director.Horda(5); },
                () => Avisar("Vía armada"));
            Sumar(FaseDelNivel.Alarma, Arranque, "¡El motor hace un ruido infernal! Defiendan la locomotora hasta partir",
                () => { Sonar("energia"); CrearCostra(Emboscadas[2].position); CrearOdre(Emboscadas[3].position); },
                () => Avisar("La locomotora esta lista: al furgon de cola"));
        }

        void PintarVia(int k)
        {
            var color = !Vias.Visto[k] ? new Color(0.9f, 0.7f, 0.2f) : Vias.Puesta[k] == Vias.Solucion[k] ? new Color(0.25f, 1f, 0.35f) : new Color(1f, 0.2f, 0.12f);
            var bloque = new MaterialPropertyBlock();
            bloque.SetColor("_BaseColor", color); bloque.SetColor("_EmissionColor", color * 1.8f);
            if (Faroles[k] != null) Faroles[k].SetPropertyBlock(bloque);
            Escribir(Tableros[k], $"CAMBIO {k + 1}\n{PuzleCambioDeVia.Nombre(Vias.Solucion[k])}");
            if (Agujas[k] != null) Agujas[k].localRotation = Quaternion.Euler(0f, Vias.Puesta[k] ? 7f : 0f, 0f);
            var t = "PUESTO DE MANIOBRAS";
            for (int i = 0; i < Palancas.Length; i++) t += $"\nCAMBIO {i + 1}: {PuzleCambioDeVia.Nombre(Vias.Puesta[i])}";
            Escribir(Cabina, t);
        }

        protected override void RestaurarEscenario()
        {
            if (FaroDeLaLocomotora != null) FaroDeLaLocomotora.enabled = PuntoDeControl >= 1;
            if (PuntoDeControl >= 1) Bateria.position = BocaDeLaLocomotora.position + Vector3.up * 0.55f;
            if (Tren != null) Tren.localPosition = Vector3.zero;
        }

        public override void CrearEspecialAlAzar(System.Random azar, Vector3 donde)
        {
            int n = azar.Next(20);
            if (n < 7) CrearCostra(donde); else if (n < 11) CrearZancudo(donde); else if (n < 14) CrearOdre(donde); else if (n < 17) CrearAnzuelo(donde); else CrearCampanero(donde);
        }

        public override Vector3 LugarEnElRefugio(int k) => CentroDelRefugio + new Vector3(-1.8f + 1.2f * k, 0f, 1f);

        public override void AnimarCinematica(bool final, int toma, float k)
        {
            var sitios = SitiosDelFinal;
            if (final)
            {
                // En las ultimas tomas el tren arranca: se mueven la formacion y los que van arriba.
                float viaje = toma < 2 ? 0f : toma == 2 ? k * k * 4f : 4f + k * 22f;
                if (Tren != null) Tren.localPosition = new Vector3(0f, 0f, viaje);
                for (int i = 0; i < 4; i++) Actor(i, sitios[i] + new Vector3(0f, 0f, viaje), 180f + (i - 1.5f) * 20f);
                return;
            }
            for (int i = 0; i < 4; i++)
                if (toma < 3) Caminar(i, Salidas[i].position + new Vector3(0f, 0f, 8f), Salidas[i].position + new Vector3(0f, 0f, 17f), (toma + k) / 3f);
            if (toma == 2)
            {
                var c = Figurante<InfectadoCostra>("FigCostra", new Vector3(9f, 0f, 36f));
                c.transform.position = Vector3.Lerp(new Vector3(10f, 0f, 37f), new Vector3(2f, 0f, 29f), k);
                c.transform.rotation = Quaternion.Euler(0f, 225f, 0f);
            }
        }

        public override void FinDeCinematica(bool final)
        {
            base.FinDeCinematica(final);
            if (!final && Tren != null) Tren.localPosition = Vector3.zero;
        }
    }
}
