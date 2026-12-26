using System;
using SP.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // Pool de quads apoyados en el suelo (pisadas, gotas, manchas). Un material compartido; color y desvanecido por
    // MaterialPropertyBlock. Al llenarse recicla el mas viejo.
    public sealed class SelloDeSuelo : IDisposable
    {
        public const float Levante = 0.02f;

        sealed class Sello
        {
            public GameObject Objeto;
            public MeshRenderer Render;
            public Color Color;
            public float Edad, Vida, Desvanecido;
        }

        static readonly int ColorBase = Shader.PropertyToID("_BaseColor");
        static readonly int ColorViejo = Shader.PropertyToID("_Color");
        static Mesh quad;

        readonly PoolDeCampo<Sello> pool;
        readonly MaterialPropertyBlock bloque = new MaterialPropertyBlock();

        public SelloDeSuelo(Transform padre, int tope, Texture2D textura = null, string nombre = "Sello")
        {
            var material = FabricaDeParticulas.Material(false, textura, (int)RenderQueue.Transparent - 50);
            pool = new PoolDeCampo<Sello>(tope,
                () =>
                {
                    var go = new GameObject("SP_" + nombre);
                    go.transform.SetParent(padre, false);
                    go.AddComponent<MeshFilter>().sharedMesh = Quad();
                    var render = go.AddComponent<MeshRenderer>();
                    render.sharedMaterial = material;
                    render.shadowCastingMode = ShadowCastingMode.Off;
                    render.receiveShadows = false;
                    return new Sello { Objeto = go, Render = render };
                },
                s => { if (s.Objeto != null) s.Objeto.SetActive(true); },
                s => { if (s.Objeto != null) s.Objeto.SetActive(false); });
        }

        public int Activos => pool.Activos;
        public int Tope => pool.Tope;

        // ancho en X local, largo en el sentido de 'giro' (grados sobre Y). vida: a pleno; desvanecido: lo que tarda en irse.
        public bool Poner(Vector3 punto, Vector3 normal, float ancho, float largo, float giro, Color color, float vida, float desvanecido = 0f)
        {
            var sello = pool.Pedir();
            if (sello == null || sello.Objeto == null) return false;
            sello.Color = color;
            sello.Edad = 0f;
            sello.Vida = vida;
            sello.Desvanecido = desvanecido;
            var t = sello.Objeto.transform;
            t.SetPositionAndRotation(punto + normal * Levante, Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, giro, 0f));
            t.localScale = new Vector3(ancho, 1f, largo);
            Pintar(sello, 1f);
            return true;
        }

        // Busca el piso real bajo el punto (ignora soldados, vehiculos y escombros). false si no hay piso.
        public bool PonerEnElPiso(Vector3 punto, float ancho, float largo, float giro, Color color, float vida, float desvanecido = 0f)
        {
            if (!PisoReal.Altura(punto, out var y, out var normal, 1.5f, 12f)) return false;
            return Poner(new Vector3(punto.x, y, punto.z), normal, ancho, largo, giro, color, vida, desvanecido);
        }

        public void Tick(float dt)
        {
            var sello = pool.Primero();
            while (sello != null)
            {
                var siguiente = pool.Siguiente(sello);
                sello.Edad += dt;
                float resto = sello.Edad - sello.Vida;
                if (resto >= sello.Desvanecido) pool.Devolver(sello);
                else if (resto > 0f) Pintar(sello, 1f - resto / sello.Desvanecido);
                sello = siguiente;
            }
        }

        public void Limpiar() => pool.DevolverTodos();

        public void Dispose() => pool.Vaciar(s => EfectoDeCampo.Destruir(s.Objeto));

        void Pintar(Sello sello, float alfa)
        {
            if (sello.Render == null) return;
            var color = sello.Color;
            color.a *= alfa;
            bloque.SetColor(ColorBase, color);
            bloque.SetColor(ColorViejo, color);
            sello.Render.SetPropertyBlock(bloque);
        }

        // Quad de 1x1 en el plano XZ, mirando arriba.
        static Mesh Quad()
        {
            if (quad != null) return quad;
            quad = new Mesh { name = "SP_QuadDeSuelo", hideFlags = HideFlags.HideAndDontSave };
            quad.vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) };
            quad.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            quad.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            quad.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            quad.RecalculateNormals();
            quad.RecalculateBounds();
            return quad;
        }
    }
}
