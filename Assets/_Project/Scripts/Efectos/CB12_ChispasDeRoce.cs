using SP.Mensajeria;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-12: chispas cuando un vehiculo raspa una pared u obstaculo, o gira con orugas sobre piso duro.
    // Influencia: el roce hace ruido (zona de Ruido que la IA oye).
    public sealed class CB12_ChispasDeRoce : EfectoDeCampo
    {
        public const float RadioDeRuido = 18f, SegundosDeRuido = 1.5f, GiroMinimo = 35f;
        const float Intervalo = 0.1f;

        static readonly Color Metal = new Color(1f, 0.72f, 0.28f);
        static readonly Color Piedra = new Color(0.9f, 0.55f, 0.2f);
        static readonly Color Astilla = new Color(0.45f, 0.3f, 0.16f);

        readonly RastreoDeVehiculos rastreo = new RastreoDeVehiculos();
        readonly System.Random azar = new System.Random(1212);
        readonly Collider[] toques = new Collider[12];
        EmisorCompartido chispas, astillas;
        RelojDeRafagas rafagas;
        float hastaElRuido;

        public override string Codigo => "CB-12";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 12, 60f);
        public override int Instancias => rafagas != null ? rafagas.Activas : 0;
        public int Roces { get; private set; }

        protected override void AlIniciar()
        {
            chispas = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Chispas", Maximo = Tope.Particulas * 3 / 4, Gravedad = 1f, Aditivo = true, Estirada = true });
            astillas = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Astillas", Maximo = Tope.Particulas / 4, Gravedad = 1f });
            Rebotar(chispas.Sistema);
            rafagas = new RelojDeRafagas(Tope.Instancias);
        }

        static void Rebotar(ParticleSystem ps)
        {
            var choque = ps.collision;
            choque.enabled = true;
            choque.type = ParticleSystemCollisionType.World;
            choque.mode = ParticleSystemCollisionMode.Collision3D;
            choque.quality = ParticleSystemCollisionQuality.Low;
            choque.bounce = 0.45f;
            choque.dampen = 0.2f;
            choque.lifetimeLoss = 0.25f;
        }

        protected override void AlApagar()
        {
            rastreo.Limpiar();
            chispas = astillas = null;
            rafagas = null;
            hastaElRuido = 0f;
        }

        protected override void AlTick(float dt)
        {
            rafagas.Tick(dt);
            if (hastaElRuido > 0f) hastaElRuido -= dt;
            rastreo.Actualizar(dt);
            for (int i = 0; i < rastreo.Cantidad; i++)
            {
                var v = rastreo[i];
                v.Reloj -= dt;
                if (v.Reloj > 0f) continue;
                bool anda = v.Rapidez > 1f, gira = !v.Ruedas && Mathf.Abs(v.Giro) > GiroMinimo;
                if ((!anda && !gira) || !EnRango(v.Posicion)) continue;
                v.Reloj = Intervalo;
                if (!Raspar(v) && gira) Girar(v);
            }
        }

        // Algo fijo pegado a los costados o al frente del casco.
        bool Raspar(VehiculoSeguido v)
        {
            var mitad = new Vector3(v.MitadAncho + 0.15f, Mathf.Max(0.1f, v.MitadAlto - 0.3f), v.MitadLargo + 0.15f);
            var centro = v.Centro + Vector3.up * 0.3f;
            int n = Physics.OverlapBoxNonAlloc(centro, mitad, toques, v.Vehiculo.transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = toques[i];
                if (c is TerrainCollider || c.transform.IsChildOf(v.Vehiculo.transform) || !SP.Core.NavService.BlocksMovement(c)) continue;
                if (c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                var punto = c.ClosestPointOnBounds(centro);
                var afuera = centro - punto;
                afuera.y = 0f;
                if (afuera.sqrMagnitude < 0.01f) afuera = -v.Vehiculo.transform.forward;
                bool madera = c.name.IndexOf("Madera", System.StringComparison.OrdinalIgnoreCase) >= 0 || c.name.IndexOf("Caja", System.StringComparison.OrdinalIgnoreCase) >= 0;
                float fuerza = Mathf.Clamp01(v.Rapidez / 10f);
                var arrastre = -v.Vehiculo.transform.forward * Mathf.Sign(v.Velocidad) * v.Rapidez * 0.4f;
                if (madera) Saltar(astillas, punto, afuera.normalized + arrastre, Astilla, Mathf.RoundToInt(4 + 6 * fuerza), 0.09f);
                else Saltar(chispas, punto, afuera.normalized * 1.5f + arrastre, Metal, Mathf.RoundToInt(6 + 12 * fuerza), 0.045f);
                Anotar(punto);
                return true;
            }
            return false;
        }

        // Las orugas rascan el asfalto o el hormigon al girar sobre el lugar.
        void Girar(VehiculoSeguido v)
        {
            var superficie = Contexto.SuperficieEn(v.PuntoBase(0f, 0f) + Vector3.up * 0.2f);
            if (superficie != SuperficieDeCampo.Asfalto && superficie != SuperficieDeCampo.Hormigon && superficie != SuperficieDeCampo.Metal) return;
            float lado = azar.NextDouble() < 0.5 ? -1f : 1f, punta = azar.NextDouble() < 0.5 ? -1f : 1f;
            var punto = v.PuntoBase(lado * v.MitadAncho * 0.85f, punta * v.MitadLargo * 0.8f) + Vector3.up * 0.08f;
            var tangente = v.Vehiculo.transform.right * (Mathf.Sign(v.Giro) * -punta) + v.Vehiculo.transform.forward * lado * 0.5f;
            Saltar(chispas, punto, tangente * 3f, superficie == SuperficieDeCampo.Metal ? Metal : Piedra,
                superficie == SuperficieDeCampo.Hormigon ? 4 : 8, 0.035f);
            Anotar(punto);
        }

        void Saltar(EmisorCompartido emisor, Vector3 punto, Vector3 hacia, Color color, int cuantas, float talla)
        {
            int n = AzarDeCampo.Cantidad(cuantas, Intensidad);
            for (int i = 0; i < n; i++)
                emisor.Emitir(punto + azar.Disco(0.12f), hacia * azar.Entre(0.5f, 1.8f) + azar.Disco(1.8f) + Vector3.up * azar.Entre(0.5f, 3.5f),
                    azar.Matiz(color, 0.2f, 1f), talla * azar.Entre(0.6f, 1.5f), azar.Entre(0.25f, 0.8f));
        }

        void Anotar(Vector3 punto)
        {
            Roces++;
            Suena.Golpe(SfxKind.ChispasDeRoce, punto, 0.4f);
            rafagas.Agregar(0.8f);
            ContarDisparo();
            if (hastaElRuido > 0f) return;
            hastaElRuido = 0.5f;
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Ruido, punto, RadioDeRuido, SegundosDeRuido);
        }
    }
}
