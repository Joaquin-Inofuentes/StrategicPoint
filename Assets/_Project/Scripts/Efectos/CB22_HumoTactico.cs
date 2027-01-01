using SP.Mensajeria;
using System.Collections.Generic;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-22: volumen de humo que crece, deriva con el viento (y el lavado de rotor), se disipa y mientras tanto bloquea
    // la vision (zona de Humo que lo acompana). Tres formas: rastrero, columna y revuelto. P3.8.
    public sealed class CB22_HumoTactico : EfectoDeCampo
    {
        public const float SegundosPorDefecto = 25f;
        const float Crecimiento = 2.5f, Disipacion = 4f, ArrastreDelViento = 0.6f;

        public override string Codigo => "CB-22";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(600, 8, 120f);
        public override int Instancias => nubes.Count;

        sealed class Nube
        {
            public Vector3 Centro;
            public Color Color;
            public float Radio, Edad, Vida, Resto, RadioAhora;
            public int Forma, Zona;
        }

        readonly List<Nube> nubes = new List<Nube>(8);
        readonly System.Random azar = new System.Random(2201);
        EmisorDeVehiculo humo;

        // Grupo FUEGO Y HUMO. Volumen de 'radio' metros que dura 'segundos' (<= 0: 25 s).
        public static void Lanzar(Vector3 punto, float radio, float segundos) => DirectorDeEfectos.Efecto<CB22_HumoTactico>()?.Soltar(punto, radio, segundos);

        // Centro actual de la nube i (para comprobaciones y marcadores).
        public Vector3 CentroDe(int i) => nubes[i].Centro;

        protected override void AlIniciar() =>
            humo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HumoTactico", Maximo = 600, VidaMin = 3f, VidaMax = 4.5f, TamanoMin = 1.6f, TamanoMax = 3f, CrecimientoFinal = 1.6f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });

        protected override void AlApagar()
        {
            while (nubes.Count > 0) Cerrar(nubes.Count - 1);
        }

        void Soltar(Vector3 punto, float radio, float segundos)
        {
            if (radio <= 0f) return;
            if (nubes.Count >= Tope.Instancias) Cerrar(0);
            float g = Entre(0.5f, 0.68f);
            nubes.Add(new Nube
            {
                Centro = punto, Radio = radio, Vida = segundos > 0f ? segundos : SegundosPorDefecto, Forma = azar.Next(3),
                Color = new Color(g, g * Entre(0.96f, 1f), g * Entre(0.9f, 1f), 0.5f)
            });
            Suena.En(SfxKind.VaporFuga, punto, 0.8f, 0.6f);
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            for (int i = nubes.Count - 1; i >= 0; i--)
            {
                var n = nubes[i];
                n.Edad += dt;
                if (n.Edad >= n.Vida) { Cerrar(i); continue; }
                var rotor = CB16_LavadoDeRotor.Empuje(n.Centro);
                var deriva = Contexto.Viento * ArrastreDelViento + rotor;
                // Rafagas de CB-28 (explosiones, derrumbes) sobre el viento general; sin CB-28 no hay.
                var viento = CB28_Viento.VientoEn(n.Centro);
                if (viento != Vector3.zero) deriva += viento - Contexto.Viento - rotor;
                deriva.y = 0f;
                n.Centro += deriva * dt;
                float crece = Mathf.SmoothStep(0.3f, 1f, n.Edad / Crecimiento);
                float queda = Mathf.Clamp01((n.Vida - n.Edad) / Disipacion);
                n.RadioAhora = n.Radio * crece * Mathf.Lerp(0.55f, 1f, queda);
                var vision = n.Centro + Vector3.up * 1f;
                if (n.Zona == 0) n.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Humo, vision, n.RadioAhora, 0f);
                // Casi disipado ya se ve a traves.
                if (queda < 0.3f) InfluenciaDeCampo.Mover(n.Zona, vision, 0f);
                else InfluenciaDeCampo.Mover(n.Zona, vision, n.RadioAhora);

                n.Resto += dt * (4f + n.Radio * 3f) * (n.Edad < Crecimiento ? 2f : 1f) * queda * Intensidad;
                while (n.Resto >= 1f)
                {
                    n.Resto -= 1f;
                    Bocanada(n, deriva);
                }
            }
        }

        void Bocanada(Nube n, Vector3 deriva)
        {
            float a = Entre(0f, 6.28f), r = n.RadioAhora * Mathf.Sqrt(Entre(0f, 1f)) * 0.85f;
            var radial = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            var p = n.Centro + radial * r;
            var v = deriva;
            switch (n.Forma)
            {
                case 0: p.y += Entre(0.2f, 1.2f); v += radial * Entre(0.1f, 0.5f); break;                        // rastrero
                case 1: p.y += Entre(0.2f, 2.6f); v += Vector3.up * Entre(0.2f, 0.7f); break;                     // columna
                default: p.y += Entre(0.2f, 1.8f); v += new Vector3(-radial.z, 0.1f, radial.x) * Entre(0.4f, 1f); break;   // revuelto
            }
            var color = n.Color * Entre(0.85f, 1.1f);
            color.a = n.Color.a;
            humo.Emitir(p, v, 1, color);
        }

        void Cerrar(int i)
        {
            if (nubes[i].Zona != 0) InfluenciaDeCampo.Quitar(nubes[i].Zona);
            nubes.RemoveAt(i);
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
