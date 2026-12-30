using TMPro;
using UnityEngine;

namespace SP.Zombis
{
    // Capitulo 2, "Cordon": control militar abandonado en la ruta. Clave repartida en los partes del puesto, armero con dos llaves, dos
    // llaves giradas a la vez en garitas separadas y porton lento que hay que defender mientras sube.
    public sealed partial class NivelCordon : NivelDePuzles
    {
        public const float SegundosDelPorton = 45f;

        [Header("Cordon")]
        public Transform[] Ruedas, Partes, Llaves, Garitas;
        public TMP_Text[] Cifras;
        public TMP_Text[] Tambores;            // numero visible de cada rueda
        public Transform PuertaDelArmero, ZonaDelPorton, BarraDelPorton;
        public PuertaZombi Porton;
        public Transform[] Emboscadas;         // donde aparecen los especiales con guion

        public PuzleCodigo Codigo { get; private set; }
        public PuzleRecoger Armero { get; private set; }
        public PuzleDosALaVez Garita { get; private set; }
        public PuzleZona Defensa { get; private set; }

        public override int Capitulo => 2;
        public override string TituloDelCapitulo => "CAPITULO 2 · CORDON";
        public override Toma[] Intro => HistoriaDeCampana.IntroDelCordon;
        public override Toma[] Final => HistoriaDeCampana.FinalDelCordon;
        public override Vector3[] SitiosDelFinal => new[] { new Vector3(-1.2f, 1.05f, 98f), new Vector3(0.8f, 1.05f, 97.4f), new Vector3(-3f, 1.05f, 98.8f), new Vector3(2.8f, 1.05f, 98.6f) };
        protected override Bounds ZonaDeNavegacion => new Bounds(new Vector3(0f, 0f, 55f), new Vector3(80f, 12f, 130f));
        protected override string TextoDelRefugioFinal => "Metanse todos en el galpón de Vialidad y bajen la persiana";

        protected override void ArmarEtapas(System.Random azar)
        {
            Codigo = new PuzleCodigo(Ruedas, Partes, azar);
            for (int i = 0; i < Cifras.Length; i++) Escribir(Cifras[i], $"PARTE {i + 1}\nRUEDA {i + 1}: {Codigo.Solucion[i]}");
            Codigo.AlGirar = k => { Escribir(Tambores[k], Codigo.Puesto[k].ToString()); Sonar("clic"); };
            Codigo.AlLeer = k => { Avisar($"Parte {k + 1}: la rueda {k + 1} va en {Codigo.Solucion[k]}"); Sonar("clic"); };
            Armero = new PuzleRecoger(Llaves, "una llave de garita");
            Armero.AlTomar = k => Sonar("arma");
            Garita = new PuzleDosALaVez(Garitas[0], Garitas[1], "girar la llave");
            Defensa = new PuzleZona(ZonaDelPorton, 9f, SegundosDelPorton);
            Defensa.AlAvanzar = k => { if (BarraDelPorton != null) BarraDelPorton.localPosition = new Vector3(0f, k * 3.1f, 0f); };

            Sumar(FaseDelNivel.Fusibles, Codigo, "Abrí el armero del puesto: la clave está en tres partes",
                alResolver: () => { PuertaDelArmero.gameObject.SetActive(false); Sonar("puerta"); Avisar("El armero se abrio: faltan las llaves"); });
            Sumar(FaseDelNivel.Tablero, Armero, "Sacá las llaves del armero", () => CrearZancudo(Emboscadas[0].position));
            Sumar(FaseDelNivel.Tablero, Garita, "Giren las dos llaves a la vez, una en cada garita", () => { CrearZancudo(Emboscadas[1].position); Director.Horda(6); });
            Sumar(FaseDelNivel.Alarma, Defensa, "¡El portón sube lento! Defiendan la zona amarilla", () => { Sonar("energia"); CrearOdre(Emboscadas[2].position); },
                () => { Abrir(Porton, true); Avisar("El porton esta arriba: al galpon de Vialidad"); });
        }

        protected override void RestaurarEscenario()
        {
            if (PuntoDeControl < 1) PuertaDelArmero.gameObject.SetActive(true);
            if (PuntoDeControl < Etapas.Count) { Abrir(Porton, false); if (BarraDelPorton != null) BarraDelPorton.localPosition = Vector3.zero; }
        }

        public override void CrearEspecialAlAzar(System.Random azar, Vector3 donde)
        {
            int n = azar.Next(10);
            if (n < 4) CrearZancudo(donde); else if (n < 7) CrearAnzuelo(donde); else CrearCampanero(donde);
        }

        public override void AnimarCinematica(bool final, int toma, float k)
        {
            if (final)
            {
                var sitios = SitiosDelFinal;
                float avance = toma > 0 ? 1f : Mathf.Clamp01(k * 1.3f);
                for (int i = 0; i < 4; i++)
                    Actor(i, Vector3.Lerp(sitios[i] + new Vector3(0f, 0f, -3f), sitios[i], avance), avance < 1f ? (float?)null : 180f + (i - 1.5f) * 16f);
                return;
            }
            // El grupo llega caminando por la ruta; en la tercera toma un Zancudo salta sobre un camion.
            for (int i = 0; i < 4; i++)
            {
                var salida = Salidas[i].position;
                var desde = salida + new Vector3(0f, 0f, 9f); var hasta = salida + new Vector3(0f, 0f, 20f);
                if (toma < 4) Caminar(i, desde, hasta, (toma + k) / 4f);
            }
            if (toma == 2)
            {
                var z = Figurante<InfectadoZancudo>("FigZancudo", new Vector3(8f, 0f, 44f));
                float a = Mathf.Clamp01(k * 1.6f - 0.4f);
                z.transform.position = Vector3.Lerp(new Vector3(8f, 0f, 44f), new Vector3(1f, 0f, 38f), a) + Vector3.up * (3.2f * 4f * a * (1f - a));
                z.transform.rotation = Quaternion.Euler(0f, 235f, 0f);
            }
        }
    }
}
