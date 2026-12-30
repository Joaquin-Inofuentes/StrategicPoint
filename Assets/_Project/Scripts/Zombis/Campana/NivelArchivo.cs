using TMPro;
using UnityEngine;

namespace SP.Zombis
{
    // Capitulo 3, "El archivo": oficinas inundadas de Meridiana. Orientar tres valvulas segun los planos (uno los lee, otro opera) y arrancar
    // la bomba para vaciar el sotano sin electrificarlo; abrir la caja de los planos; sirena y salida por los techos.
    public sealed partial class NivelArchivo : NivelDePuzles
    {
        public const float SegundosDeSirena = 40f;

        [Header("Archivo")]
        public Transform[] Valvulas, Ruedas, Partes, Emboscadas;
        public TMP_Text[] Cifras, Tambores;
        public TMP_Text Plano;
        public Transform Bomba, Agua, ZonaDeLaEscalera;
        public PuertaZombi Boveda, RejaDelTecho;

        public PuzleValvulas Valvuleo { get; private set; }
        public PuzleCodigo Caja { get; private set; }
        public PuzleZona Sirena { get; private set; }
        const float NivelDelAgua = 0.34f;

        public override int Capitulo => 3;
        public override string TituloDelCapitulo => "CAPITULO 3 · EL ARCHIVO";
        public override Toma[] Intro => HistoriaDeCampana.IntroDelArchivo;
        public override Toma[] Final => HistoriaDeCampana.FinalDelArchivo;
        public override Vector3[] SitiosDelFinal => new[] { new Vector3(-1.4f, 5.05f, 79f), new Vector3(0.6f, 5.05f, 78.4f), new Vector3(-3.2f, 5.05f, 79.8f), new Vector3(2.6f, 5.05f, 79.6f) };
        protected override Bounds ZonaDeNavegacion => new Bounds(new Vector3(0f, 1f, 42f), new Vector3(60f, 14f, 100f));
        protected override string TextoDelRefugioFinal => "Suban al techo: métanse en la casilla y bajen la persiana";

        protected override void ArmarEtapas(System.Random azar)
        {
            Valvuleo = new PuzleValvulas(Valvulas, Bomba, azar);
            var texto = "DESAGOTE DEL SUBSUELO";
            for (int i = 0; i < Valvulas.Length; i++) texto += $"\nVALVULA {i + 1}: {PuzleValvulas.Posiciones[Valvuleo.Solucion[i]]}";
            Escribir(Plano, texto);
            Valvuleo.AlGirar = k => { Valvulas[k].localRotation = Quaternion.Euler(0f, Valvulas[k].localEulerAngles.y, -90f * Valvuleo.Puesta[k]); Sonar("clic"); };
            Valvuleo.Bomba.AlFallar = Cortocircuito;
            Caja = new PuzleCodigo(Ruedas, Partes, azar);
            for (int i = 0; i < Cifras.Length; i++) Escribir(Cifras[i], $"EXPEDIENTE {i + 1}\nDIAL {i + 1}: {Caja.Solucion[i]}");
            Caja.AlGirar = k => { Escribir(Tambores[k], Caja.Puesto[k].ToString()); Sonar("clic"); };
            Caja.AlLeer = k => { Avisar($"Expediente {k + 1}: el dial {k + 1} va en {Caja.Solucion[k]}"); Sonar("clic"); };
            Sirena = new PuzleZona(ZonaDeLaEscalera, 8f, SegundosDeSirena);

            Sumar(FaseDelNivel.Fusibles, Valvuleo, "Vaciá el subsuelo: válvulas según el plano y arrancá la bomba", () => CrearOdre(Emboscadas[0].position),
                () => { Secar(true); Avisar("El subsuelo se vacio y la boveda se abre"); });
            Sumar(FaseDelNivel.Tablero, Caja, "Abrí la caja de planos: la clave está en tres expedientes", () => { CrearOdre(Emboscadas[1].position); CrearZancudo(Emboscadas[2].position); },
                () => Avisar("Malena tiene sus planos"));
            Sumar(FaseDelNivel.Alarma, Sirena, "¡Sirena del archivo! Aguanten al pie de la escalera hasta que abra la reja", () => Sonar("sirena"),
                () => { Abrir(RejaDelTecho, true); Avisar("La reja del techo esta abierta: arriba"); });
        }

        void Cortocircuito()
        {
            Sonar("chispa");
            Avisar("¡Chispazo en el agua! Revisá el plano de la sala de mapas");
            foreach (var s in Supervivientes)
                if (s.EnPie && Vector3.Distance(s.transform.position, Bomba.position) < 6f) s.Salud.TakeDamage(12, -1);
            Director.Horda(7);
        }

        void Secar(bool si)
        {
            if (Agua != null) Agua.localPosition = new Vector3(Agua.localPosition.x, si ? -0.3f : NivelDelAgua, Agua.localPosition.z);
            Abrir(Boveda, si);
        }

        protected override void RestaurarEscenario()
        {
            if (PuntoDeControl < 1) Secar(false);
            if (PuntoDeControl < Etapas.Count) Abrir(RejaDelTecho, false);
        }

        public override void CrearEspecialAlAzar(System.Random azar, Vector3 donde)
        {
            int n = azar.Next(20);
            if (n < 7) CrearOdre(donde); else if (n < 12) CrearZancudo(donde); else if (n < 16) CrearCampanero(donde); else CrearAnzuelo(donde);
        }

        // En el techo todo esta a 4 m de altura.
        public override Vector3 LugarEnElRefugio(int k) => CentroDelRefugio + new Vector3(-2.4f + 1.6f * k, 0f, 1f);

        public override void AnimarCinematica(bool final, int toma, float k)
        {
            var sitios = SitiosDelFinal;
            if (final)
            {
                float avance = toma > 0 ? 1f : Mathf.Clamp01(k * 1.3f);
                for (int i = 0; i < 4; i++)
                    Actor(i, Vector3.Lerp(sitios[i] + new Vector3(0f, 0f, -2.3f), sitios[i], avance), avance < 1f ? (float?)null : 180f + (i - 1.5f) * 16f);
                return;
            }
            for (int i = 0; i < 4; i++)
                if (toma < 3) Caminar(i, Salidas[i].position + new Vector3(0f, 0f, 9f), Salidas[i].position + new Vector3(0f, 0f, 16f), (toma + k) / 3f);
            if (toma == 2)
            {
                var o = Figurante<InfectadoOdre>("FigOdre", new Vector3(3f, 0f, 32f));
                o.transform.position = Vector3.Lerp(new Vector3(4f, 0f, 34f), new Vector3(1f, 0f, 27f), k);
                o.transform.rotation = Quaternion.Euler(0f, 205f, 0f);
            }
        }
    }
}
