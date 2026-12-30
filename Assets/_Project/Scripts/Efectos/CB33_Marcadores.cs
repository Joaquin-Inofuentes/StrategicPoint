using System.Collections.Generic;
using SP.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    public enum TipoDeOrden { Mover, Atacar, Defender, Capturar }

    // CB-33: anillo y flechas que convergen en el punto ordenado y linea de ruta, con el color de la orden (cian = aliado,
    // rojo = atacar, ambar = objetivo). P5.7.
    public sealed class CB33_Marcadores : EfectoDeCampo
    {
        public const float Segundos = 2.5f, Radio = 2.2f;

        public override string Codigo => "CB-33";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 48, 150f);
        public override int Instancias => pool != null ? pool.Activos : 0;
        public Color UltimoColor { get; private set; }

        sealed class Marca
        {
            public Transform Raiz, Anillo;
            public Transform[] Flechas;
            public MeshRenderer[] Renders;
            public LineRenderer Ruta;
            public Color Color;
            public float Edad;
        }

        PoolDeCampo<Marca> pool;

        public static void Orden(TipoDeOrden tipo, Vector3 punto) => DirectorDeEfectos.Efecto<CB33_Marcadores>()?.Marcar(tipo, punto, null);

        // Igual que Orden, con la linea de ruta desde donde parte la tropa.
        public static void Ruta(Vector3 desde, Vector3 hasta, TipoDeOrden tipo) => DirectorDeEfectos.Efecto<CB33_Marcadores>()?.Marcar(tipo, hasta, desde);

        public static Color ColorDe(TipoDeOrden tipo) =>
            tipo == TipoDeOrden.Atacar ? PaletaDeCampo.Enemigo : tipo == TipoDeOrden.Capturar ? PaletaDeCampo.Objetivo : PaletaDeCampo.Aliado;

        protected override void AlIniciar()
        {
            pool = new PoolDeCampo<Marca>(Tope.Instancias, Crear,
                m => m.Raiz.gameObject.SetActive(true),
                m => { if (m.Raiz != null) m.Raiz.gameObject.SetActive(false); });
        }

        protected override void AlApagar() => pool?.Vaciar(m => { if (m.Raiz != null) Destruir(m.Raiz.gameObject); });

        Marca Crear()
        {
            var m = new Marca { Raiz = new GameObject("SP_MarcaDeMando").transform, Flechas = new Transform[4], Renders = new MeshRenderer[5] };
            m.Raiz.SetParent(Raiz, false);
            var material = FabricaDeParticulas.Material(false, null, (int)RenderQueue.Transparent - 40);
            m.Anillo = MallasDeMando.Pieza(m.Raiz, "Anillo", MallasDeMando.Anillo, material, out m.Renders[0]);
            for (int i = 0; i < 4; i++) m.Flechas[i] = MallasDeMando.Pieza(m.Raiz, "Flecha", MallasDeMando.Flecha, material, out m.Renders[i + 1]);
            var linea = new GameObject("SP_Ruta");
            linea.transform.SetParent(m.Raiz, false);
            m.Ruta = linea.AddComponent<LineRenderer>();
            m.Ruta.sharedMaterial = material;
            m.Ruta.useWorldSpace = true;
            m.Ruta.widthMultiplier = 0.25f;
            m.Ruta.positionCount = 2;
            m.Ruta.shadowCastingMode = ShadowCastingMode.Off;
            return m;
        }

        void Marcar(TipoDeOrden tipo, Vector3 punto, Vector3? desde)
        {
            if (!EnRango(punto)) return;
            var m = pool.Pedir();
            if (m == null) return;
            m.Color = UltimoColor = ColorDe(tipo);
            m.Edad = 0f;
            m.Raiz.position = EnElPiso(punto);
            m.Ruta.enabled = desde.HasValue;
            if (desde.HasValue)
            {
                m.Ruta.SetPosition(0, EnElPiso(desde.Value));
                m.Ruta.SetPosition(1, m.Raiz.position);
            }
            Animar(m);
            ContarDisparo();
        }

        static Vector3 EnElPiso(Vector3 p)
        {
            if (PisoReal.Altura(p, out var y, out _, 3f, 20f)) p.y = y;
            p.y += 0.06f;
            return p;
        }

        protected override void AlTick(float dt)
        {
            var m = pool.Primero();
            while (m != null)
            {
                var siguiente = pool.Siguiente(m);
                m.Edad += dt;
                if (m.Edad >= Segundos) pool.Devolver(m);
                else Animar(m);
                m = siguiente;
            }
        }

        void Animar(Marca m)
        {
            float k = m.Edad / Segundos;
            var color = m.Color;
            color.a = 0.85f * Mathf.Clamp01((1f - k) * 3f);
            float radio = Radio * (1f + 0.12f * Mathf.Sin(m.Edad * 9f));
            m.Anillo.localScale = new Vector3(radio, 1f, radio);
            float lejos = Radio * (1f + 0.9f * Mathf.Repeat(1f - m.Edad * 1.6f, 1f));
            for (int i = 0; i < 4; i++)
            {
                var giro = Quaternion.Euler(0f, i * 90f, 0f);
                m.Flechas[i].localPosition = giro * Vector3.forward * lejos;
                m.Flechas[i].localRotation = giro;
            }
            foreach (var r in m.Renders) MallasDeMando.Pintar(r, color);
            if (m.Ruta.enabled)
            {
                color.a *= 0.6f;
                m.Ruta.startColor = m.Ruta.endColor = color;
                MallasDeMando.Pintar(m.Ruta, color);
            }
        }
    }

    // Mallas compartidas de los efectos de mando (R5): anillo y flecha planos de radio 1.
    internal static class MallasDeMando
    {
        public const int Segmentos = 48;

        static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        static readonly int ColorViejo = Shader.PropertyToID("_Color");
        static MaterialPropertyBlock bloque;
        static Mesh anillo, flecha;

        public static Mesh Anillo => anillo != null ? anillo : anillo = CrearAnillo(0.86f);

        // Flecha que apunta hacia -Z (hacia el centro cuando se pone en +Z).
        public static Mesh Flecha
        {
            get
            {
                if (flecha != null) return flecha;
                flecha = new Mesh { name = "SP_FlechaDeMando", hideFlags = HideFlags.HideAndDontSave };
                flecha.vertices = new[] { new Vector3(0f, 0f, -0.45f), new Vector3(-0.45f, 0f, 0.15f), new Vector3(0f, 0f, -0.1f), new Vector3(0.45f, 0f, 0.15f) };
                flecha.colors = new[] { Color.white, Color.white, Color.white, Color.white };
                flecha.triangles = new[] { 0, 1, 2, 0, 2, 3 };
                flecha.RecalculateBounds();
                return flecha;
            }
        }

        public static Mesh CrearAnillo(float interior)
        {
            var v = new Vector3[(Segmentos + 1) * 2];
            var c = new Color[v.Length];
            var t = new int[Segmentos * 6];
            for (int i = 0; i <= Segmentos; i++)
            {
                float a = i * Mathf.PI * 2f / Segmentos;
                var dir = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                v[i * 2] = dir * interior;
                v[i * 2 + 1] = dir;
                c[i * 2] = c[i * 2 + 1] = Color.white;
                if (i == Segmentos) break;
                int b = i * 2, n = i * 6;
                t[n] = b; t[n + 1] = b + 1; t[n + 2] = b + 3;
                t[n + 3] = b; t[n + 4] = b + 3; t[n + 5] = b + 2;
            }
            var m = new Mesh { name = "SP_AnilloDeMando", hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c, triangles = t };
            m.RecalculateBounds();
            return m;
        }

        public static Transform Pieza(Transform padre, string nombre, Mesh malla, Material material, out MeshRenderer render)
        {
            var go = new GameObject("SP_" + nombre);
            go.transform.SetParent(padre, false);
            go.AddComponent<MeshFilter>().sharedMesh = malla;
            render = go.AddComponent<MeshRenderer>();
            render.sharedMaterial = material;
            render.shadowCastingMode = ShadowCastingMode.Off;
            render.receiveShadows = false;
            return go.transform;
        }

        public static void Pintar(Renderer r, Color color)
        {
            if (bloque == null) bloque = new MaterialPropertyBlock();
            bloque.SetColor(ColorBase, color);
            bloque.SetColor(ColorViejo, color);
            r.SetPropertyBlock(bloque);
        }
    }
}
