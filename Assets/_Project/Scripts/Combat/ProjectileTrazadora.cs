using UnityEngine;
using SP.Presentation;
using static SP.Combat.Projectile;

namespace SP.Combat
{
    // Lo que se ve de la bala: material, estilo por arma, halo y recorte cerca de la camara.
    internal sealed class ProjectileTrazadora : ProjectileContexto
    {
        internal ProjectileTrazadora(Projectile m) : base(m) { }

        internal void PonerEstilo(WeaponKind arma)
        {
            Arma = arma;
            var e = EstiloDeFuego.Trazadora(arma, ownerTeam);
            Estilo = e;
            AsegurarMaterial();
            if (cachedRenderer != null) cachedRenderer.sharedMaterial.color = e.Color;
            transform.localScale = escalaBase = new Vector3(RestScale * e.Grosor, RestScale * e.Grosor, RestScale * TraceStretch * e.Largo);
            ConfigurarHalo(e.Halo > 0f, e.SpriteDeHalo, e.ColorDeHalo, e.Halo);
            OcultarSiPegadaALaCamara();
        }

        // Halo billboard (sprite "flare_01") que sigue a la bala: SIN padre (la bala tiene escala no uniforme y el halo gira hacia la camara).
        internal void ConfigurarHalo(bool activo, string sprite = "flare_01", Color? tinte = null, float tamano = 2.6f)
        {
            if (!activo) { if (halo != null && halo.gameObject.activeSelf) halo.gameObject.SetActive(false); return; }
            if (halo == null)
            {
                var g = new GameObject("HaloDeTrazadora");
                halo = g.transform; haloSr = g.AddComponent<SpriteRenderer>();
                haloSr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; haloSr.receiveShadows = false; haloSr.sortingOrder = 9;
            }
            haloSr.sprite = SpritesReales.Obtener(sprite);
            haloSr.color = tinte ?? new Color(1f, 0.22f, 0.06f, 0.95f);
            halo.localScale = Vector3.one * tamano;
            halo.position = transform.position;
            halo.gameObject.SetActive(haloSr.sprite != null);
        }

        internal void LateUpdate()
        {
            if (halo == null || !halo.gameObject.activeSelf) return;
            halo.position = transform.position;
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null) halo.rotation = cam.transform.rotation;
        }

        // Primera persona: la trazadora nace en el canon, a un paso de la camara, y su cola estirada hacia atras (y el halo) se veian
        // como una barra gigante pegada al lente. Mientras la bala esta a menos de DistanciaMinimaVisible de la camara no se dibuja.
        const float DistanciaMinimaVisible = 2.2f;

        // La barra de la trazadora es un cubo centrado en su pivote: nacia con media barra DETRAS de la boca del arma (hacia el lente) y,
        // con zoom, esa barra se veia 3-6 veces mas grande entrando por el borde de la mira ("se ve el spawn, la parte de atras").
        // Ahora (1) el largo crece con lo recorrido: la cola nunca queda detras del punto de disparo; (2) cerca de la camara no se corta
        // de golpe: se afina y se desvanece segun la distancia, y esa distancia crece con el zoom (el aumento agranda lo que esta cerca).
        internal void OcultarSiPegadaALaCamara()
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            float recorrido = (transform.position - origenDeVuelo).magnitude;
            float largoMax = escalaBase.z;
            float largo = Mathf.Min(largoMax, Mathf.Max(0.02f, recorrido * 2f));   // cola (mitad del largo) <= recorrido: nunca detras del origen
            float grosor = 1f;
            bool cerca = false;
            if (cam != null)
            {
                float zoom = Mathf.Max(1f, 60f / Mathf.Max(8f, cam.fieldOfView));
                float dMin = DistanciaMinimaVisible * zoom;
                float d = (transform.position - cam.transform.position).magnitude;
                grosor = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(dMin, dMin * 1.8f, d));
                cerca = grosor < 0.02f;
            }
            // Trazadora punteada (subfusil): se corta a tramos de 6 m.
            if (Estilo.Forma == FormaDeTrazadora.Punteada && Mathf.Repeat(recorrido, 6f) > 3.6f) largo *= 0.25f;
            if (!cerca && escalaBase.z > 0.0001f) transform.localScale = new Vector3(escalaBase.x * grosor, escalaBase.y * grosor, largo);
            if (cerca == ocultaPorCamara) return;
            ocultaPorCamara = cerca;
            if (cachedRenderer != null) cachedRenderer.enabled = !cerca;
            if (halo != null && cerca) halo.gameObject.SetActive(false);
            else if (halo != null && haloSr != null && haloSr.sprite != null && (esDeVehiculoEnemigo || explosionRadius > 0f || Estilo.Halo > 0f)) halo.gameObject.SetActive(true);
        }

        internal void AsegurarMaterial()
        {
            if (ownMaterialReady) return;

            if (cachedRenderer == null) cachedRenderer = GetComponent<Renderer>();
            if (cachedRenderer == null)
            {
                Debug.LogWarning($"[Projectile] {name}: no tiene Renderer, no se puede pintar.");
                return;
            }

            var baseMat = cachedRenderer.sharedMaterial;
            cachedRenderer.sharedMaterial = baseMat != null
                ? new Material(baseMat)
                : SafeMaterial.Create(Color.white);
            ownMaterialReady = true;
        }
    }
}
