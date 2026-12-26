using System.Collections.Generic;
using SP.Combat;
using SP.Core;
using UnityEngine;

namespace SP.Efectos
{
    // CB-21: al estallar una granada de fragmentacion, trazos radiales que llegan hasta el radio real de dano (o hasta
    // la pared que los frena), anillo de polvo y terrones. Quien este a cubierto cerca queda suprimido. P3.8.
    public sealed class CB21_Metralla : EfectoDeCampo
    {
        public const float SegundosDeTrazo = 0.16f, SegundosDeEstallido = 1.6f;

        public override string Codigo => "CB-21";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 80f);
        public override int Instancias => vivos.Count;

        readonly List<float> vivos = new List<float>(8);
        readonly List<float> alcances = new List<float>(32);
        readonly RaycastHit[] golpes = new RaycastHit[8];
        readonly System.Random azar = new System.Random(2101);
        EmisorDeVehiculo trazos, anillo, terrones;

        // Largo de cada trazo del ultimo estallido.
        public IReadOnlyList<float> Alcances => alcances;

        protected override void AlIniciar()
        {
            trazos = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Metralla", Maximo = 100, VidaMin = SegundosDeTrazo, VidaMax = SegundosDeTrazo, TamanoMin = 0.06f, TamanoMax = 0.1f, Color = new Color(1f, 0.82f, 0.5f), Aditivo = true, Estirada = true, AlfaFinal = 0.5f });
            anillo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "AnilloDePolvo", Maximo = 120, VidaMin = 0.7f, VidaMax = 0.7f, TamanoMin = 0.6f, TamanoMax = 1f, CrecimientoFinal = 2f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            terrones = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Terrones", Maximo = 80, VidaMin = 0.9f, VidaMax = 1.5f, TamanoMin = 0.07f, TamanoMax = 0.2f, Color = Color.white, Gravedad = 1.3f, AlfaFinal = 0.8f });
            Escuchar<GrenadeExplodedEvent>(e => Estallar(e.Position));
        }

        protected override void AlApagar()
        {
            vivos.Clear();
            alcances.Clear();
        }

        public void Estallar(Vector3 punto)
        {
            if (!EnRango(punto)) return;
            if (!PisoReal.Altura(punto, out var y, out _, 1f, 8f)) y = punto.y;
            var piso = new Vector3(punto.x, y, punto.z);
            var centro = piso + Vector3.up * 0.6f;
            const float radio = Granada.RadioDeExplosion;
            if (vivos.Count >= Tope.Instancias) vivos.RemoveAt(0);
            vivos.Add(SegundosDeEstallido);
            ContarDisparo();

            alcances.Clear();
            int n = Mathf.Max(8, Mathf.RoundToInt(Entre(20f, 30f) * Intensidad));
            float giro = Entre(0f, 6.28f);
            for (int i = 0; i < n; i++)
            {
                float a = giro + (i + Entre(-0.35f, 0.35f)) / n * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), Entre(-0.04f, 0.22f), Mathf.Sin(a)).normalized;
                float largo = Alcance(centro, dir, radio);
                alcances.Add(largo);
                trazos.Emitir(centro, dir * (largo / SegundosDeTrazo), 1);
            }

            var superficie = Contexto.SuperficieEn(piso);
            var suelo = PaletaDeCampo.DeSuperficie(superficie);
            var color = Color.Lerp(suelo, PaletaDeCampo.Polvo, 0.5f); color.a = 0.42f;
            for (int i = 0; i < 36; i++)
            {
                float a = i / 36f * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                // El anillo se detiene donde termina el dano.
                anillo.Emitir(piso + Vector3.up * 0.2f, dir * (Alcance(centro, dir, radio - 0.5f) / 0.7f), 1, color);
            }
            bool mojado = superficie == SuperficieDeCampo.Barro || superficie == SuperficieDeCampo.Agua;
            var terron = mojado ? PaletaDeCampo.Barro : suelo * 0.85f; terron.a = 1f;
            int t = Mathf.RoundToInt(Entre(mojado ? 22f : 14f, mojado ? 34f : 24f) * Intensidad);
            for (int i = 0; i < t; i++)
                terrones.Emitir(piso + Vector3.up * 0.2f, new Vector3(Entre(-3.5f, 3.5f), Entre(3f, 8f), Entre(-3.5f, 3.5f)), 1, terron);
            CB19_Supresion.Castigar(piso + Vector3.up, null, 0.5f);
        }

        // Hasta donde llega la esquirla: la misma regla que la onda (las paredes la frenan, los cuerpos no).
        float Alcance(Vector3 desde, Vector3 dir, float radio)
        {
            int n = Physics.RaycastNonAlloc(desde, dir, golpes, radio, ~0, QueryTriggerInteraction.Ignore);
            float mejor = radio;
            for (int i = 0; i < n; i++)
                if (golpes[i].distance < mejor && NavService.BlocksMovement(golpes[i].collider)) mejor = golpes[i].distance;
            return mejor;
        }

        protected override void AlTick(float dt)
        {
            for (int i = vivos.Count - 1; i >= 0; i--)
            {
                vivos[i] -= dt;
                if (vivos[i] <= 0f) vivos.RemoveAt(i);
            }
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
