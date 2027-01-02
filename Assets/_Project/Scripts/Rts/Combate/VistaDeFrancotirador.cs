using UnityEngine;
using SP.Core;

namespace SP.Rts
{
    // Lo que distingue al francotirador: rifle agrandado, marca en el piso, circulo de carga sobre el apuntado y su tiro.
    public sealed class VistaDeFrancotirador
    {
        const float EscalaDelRifle = 1.9f;
        static readonly int Color_ = Shader.PropertyToID("_Color"), Carga_ = Shader.PropertyToID("_Carga");
        static Mesh cuadro;
        static Material material;
        static MaterialPropertyBlock bloque;

        readonly GameObject marca, radial;
        readonly Renderer dibujoDelRadial;
        readonly Color color;
        readonly SP.Combat.TeamId bando;
        readonly SP.Actors.Soldier soldado;
        AudioClip estampido;

        public VistaDeFrancotirador(RtsUnidad u)
        {
            bando = u.Bando;
            color = bando == SP.Combat.TeamId.Player ? new Color(0.35f, 0.9f, 1f, 0.85f) : new Color(1f, 0.55f, 0.1f, 0.85f);
            soldado = u.Soldado;
            var arma = soldado.Weapon;
            if (arma != null && arma.WeaponVisualRenderer != null) arma.WeaponVisualRenderer.transform.localScale *= EscalaDelRifle;
            marca = Cuadro("MarcaDeFrancotirador", u.Raiz, 3.6f, out var r);
            marca.transform.position = new Vector3(u.Posicion.x, 0.1f, u.Posicion.z);
            marca.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            Pintar(r, color, 1f);
            radial = Cuadro("CargaDeFrancotirador", null, 2.2f, out dibujoDelRadial);
            radial.SetActive(false);
        }

        static GameObject Cuadro(string nombre, Transform padre, float lado, out Renderer r)
        {
            if (cuadro == null)
                cuadro = new Mesh
                {
                    name = "CuadroDeMarca",
                    vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) },
                    uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f) },
                    triangles = new[] { 0, 2, 1, 0, 3, 2 },
                };
            if (material == null) material = new Material(RecursosCache.Cargar<Shader>("Shaders/SP_MarcaDeFrancotirador"));
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            go.transform.localScale = Vector3.one * lado;
            go.AddComponent<MeshFilter>().sharedMesh = cuadro;
            r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        static void Pintar(Renderer r, Color c, float carga)
        {
            if (bloque == null) bloque = new MaterialPropertyBlock();
            bloque.SetColor(Color_, c);
            bloque.SetFloat(Carga_, carga);
            r.SetPropertyBlock(bloque);
        }

        // blanco null: sin circulo.
        public void Cargar(Transform blanco, float fraccion)
        {
            if (radial == null) return;
            bool ver = blanco != null && fraccion > 0f;
            if (radial.activeSelf != ver) radial.SetActive(ver);
            if (!ver) return;
            var camara = CamaraPrincipal.Actual;
            radial.transform.position = blanco.position + Vector3.up * 0.9f;
            if (camara != null) radial.transform.rotation = camara.transform.rotation;
            Pintar(dibujoDelRadial, Color.Lerp(color, new Color(1f, 0.1f, 0.05f, 1f), fraccion), fraccion);
        }

        public void Disparo(RtsDirector d, Vector3 boca, Vector3 destino)
        {
            var hacia = (destino - boca).normalized;
            if (estampido == null) estampido = SP.Presentation.GenericSfx.GetWeaponShot(SP.Combat.WeaponKind.Sniper);
            SP.Mensajeria.Suena.ClipEn(estampido, boca, 1f, 1f, SP.Presentation.PerfilEspacial.Explosion, 0.7f);
            d.Anotar(boca, destino, bando, false);
            if (d.Pool != null) d.Pool.Spawn(boca, hacia, -1, bando, 0);   // trazadora de adorno
            Cargar(null, 0f);
        }

        public void Quitar()
        {
            var arma = soldado != null ? soldado.Weapon : null;
            if (arma != null && arma.WeaponVisualRenderer != null) arma.WeaponVisualRenderer.transform.localScale /= EscalaDelRifle;
            if (marca != null) RtsMundo.Quitar(marca);
            if (radial != null) RtsMundo.Quitar(radial);
        }
    }
}
