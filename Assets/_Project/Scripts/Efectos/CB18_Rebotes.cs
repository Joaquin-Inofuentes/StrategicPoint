using SP.Mensajeria;
using System;
using SP.Combat;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // Suscripcion al gancho de impactos de Projectile (la usan CB-18, CB-19 y CB-20); se suelta al apagar.
    public sealed class CB18_GanchoDeImpacto : IDisposable
    {
        readonly Action<Vector3, Vector3, Vector3, Collider, TeamId> manejador;

        public CB18_GanchoDeImpacto(Action<Vector3, Vector3, Vector3, Collider, TeamId> manejador)
        {
            this.manejador = manejador;
            Projectile.ImpactoEnEscenario += manejador;
        }

        public void Dispose() => Projectile.ImpactoEnEscenario -= manejador;
    }

    // CB-18: impacto rasante en metal o piedra: trazo desviado, chispas y zumbido; suma supresion donde cae. P3.7.
    public sealed class CB18_Rebotes : EfectoDeCampo
    {
        // |cos| del angulo con la normal por debajo de esto = rasante.
        public const float CosenoRasante = 0.5f;
        const float Vida = 0.3f;

        public override string Codigo => "CB-18";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(150, 32, 70f);
        public override int Instancias => trazos != null ? trazos.Activos : 0;

        sealed class Trazo
        {
            public LineRenderer Linea;
            public Vector3 Punta, Velocidad;
            public float Edad, Vida, Largo;
        }

        readonly System.Random azar = new System.Random(1801);
        PoolDeCampo<Trazo> trazos;
        EmisorDeVehiculo chispas;

        public Vector3 UltimaDireccion { get; private set; }

        public static bool EsRasante(Vector3 direccion, Vector3 normal) =>
            Mathf.Abs(Vector3.Dot(direccion.normalized, normal.normalized)) < CosenoRasante;

        public static bool RebotaEn(SuperficieDeCampo s) =>
            s == SuperficieDeCampo.Metal || s == SuperficieDeCampo.Hormigon || s == SuperficieDeCampo.Asfalto;

        protected override void AlIniciar()
        {
            chispas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ChispasDeRebote", Maximo = 110, VidaMin = 0.15f, VidaMax = 0.45f, TamanoMin = 0.04f, TamanoMax = 0.08f, Color = new Color(1f, 0.82f, 0.45f), Aditivo = true, Estirada = true, Gravedad = 1f });
            var raiz = Raiz;
            trazos = new PoolDeCampo<Trazo>(Tope.Instancias, () =>
            {
                var go = new GameObject("SP_TrazoDeRebote");
                go.transform.SetParent(raiz, false);
                var l = go.AddComponent<LineRenderer>();
                l.sharedMaterial = FabricaDeParticulas.Material(true);
                l.positionCount = 2;
                l.useWorldSpace = true;
                l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                l.receiveShadows = false;
                return new Trazo { Linea = l };
            },
            t => t.Linea.enabled = true,
            t => { if (t.Linea != null) t.Linea.enabled = false; });
            Propio(new CB18_GanchoDeImpacto(Impacto));
        }

        protected override void AlApagar() => trazos?.Vaciar(t => { if (t.Linea != null) Destruir(t.Linea.gameObject); });

        public void Impacto(Vector3 punto, Vector3 normal, Vector3 direccion, Collider col, TeamId bando)
        {
            if (col == null || !EsRasante(direccion, normal) || !EnRango(punto)) return;
            var superficie = Contexto.SuperficieDe(col, punto, out _);
            bool chapa = superficie == SuperficieDeCampo.Metal || col.GetComponentInParent<SP.Vehicles.Vehicle>() != null;
            // La cobertura solida del juego (ObstacleMarker) es piedra aunque su nombre no lo diga.
            if (!chapa && !RebotaEn(superficie) && col.GetComponentInParent<ObstacleMarker>() == null) return;

            var salida = (Vector3.Reflect(direccion.normalized, normal) + Azar() * 0.25f + normal * 0.12f).normalized;
            UltimaDireccion = salida;
            var t = trazos.Pedir();
            if (t == null) return;
            t.Edad = 0f;
            t.Vida = Entre(0.12f, Vida);
            t.Largo = Entre(0.8f, 2.4f);
            t.Punta = punto;
            t.Velocidad = salida * Entre(35f, 70f);
            var color = bando == TeamId.Enemy ? Projectile.ColorDeTrazadoraEnemiga : Projectile.ColorDeTrazadoraAliada;
            t.Linea.startWidth = 0.01f;
            t.Linea.endWidth = chapa ? 0.07f : 0.05f;
            t.Linea.startColor = new Color(color.r, color.g, color.b, 0f);
            t.Linea.endColor = Color.Lerp(color, new Color(1f, 0.85f, 0.5f), 0.55f);
            t.Linea.SetPosition(0, punto);
            t.Linea.SetPosition(1, punto);

            int n = Mathf.RoundToInt((chapa ? Entre(8f, 14f) : Entre(4f, 8f)) * Intensidad);
            for (int i = 0; i < n; i++)
                chispas.Emitir(punto, (salida + Azar() * 0.6f) * Entre(3f, 9f), 1);
            CB19_Supresion.Castigar(punto, bando, 0.2f);
            Suena.En(SfxKind.ReboteDeBala, punto, 0.6f, 0.35f);
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            var t = trazos.Primero();
            while (t != null)
            {
                var siguiente = trazos.Siguiente(t);
                t.Edad += dt;
                if (t.Edad >= t.Vida) trazos.Devolver(t);
                else
                {
                    var origen = t.Punta;
                    t.Velocidad.y -= 9.8f * dt;
                    t.Punta += t.Velocidad * dt;
                    var cola = t.Punta - t.Velocidad.normalized * Mathf.Min(t.Largo, t.Velocidad.magnitude * t.Edad);
                    t.Linea.SetPosition(0, cola);
                    t.Linea.SetPosition(1, t.Punta);
                }
                t = siguiente;
            }
        }

        Vector3 Azar() => new Vector3(Entre(-1f, 1f), Entre(-1f, 1f), Entre(-1f, 1f));
        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
