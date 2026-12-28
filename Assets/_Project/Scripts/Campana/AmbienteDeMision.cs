using UnityEngine;
using UnityEngine.Rendering;
using SP.Core;
using SP.Efectos;

namespace SP.Campana
{
    // Vista: con el mismo mapa cambia la luz, la bruma, el suelo y lo que cae. No toca colisiones, navegacion ni reglas.
    public sealed class AmbienteDeMision : MonoBehaviour
    {
        public struct Aspecto { public Color Sol, Cielo, Bruma, Suelo; public float Intensidad, Desde, Hasta, Altura; }

        struct Caida { public int Maximo; public float Ritmo, Gravedad, TamMin, TamMax, Vida; public Vector3 Viento; public Color Color; public bool Trazo; }

        const float Lado = 34f, AlturaDeCaida = 11f;
        Paisaje paisaje;
        ClimaDeMision clima;
        ParticleSystem cae;
        Caida receta;
        float resto;
        bool cubierto;
        Camera pintada;
        static MaterialPropertyBlock bloque;

        public void Configurar(Paisaje p, ClimaDeMision c) { paisaje = p; clima = c; }

        // Que se ve en cada paisaje con cada clima. Pura, para poder comprobar que las combinaciones se distinguen.
        public static Aspecto De(Paisaje p, ClimaDeMision c)
        {
            Aspecto a;
            switch (p)
            {
                case Paisaje.Selva: a = new Aspecto { Sol = new Color(1f, 0.93f, 0.75f), Cielo = new Color(0.34f, 0.42f, 0.33f), Bruma = new Color(0.50f, 0.60f, 0.48f), Suelo = new Color(0.55f, 0.75f, 0.42f) }; break;
                case Paisaje.Turba: a = new Aspecto { Sol = new Color(0.86f, 0.91f, 1f), Cielo = new Color(0.40f, 0.45f, 0.52f), Bruma = new Color(0.62f, 0.67f, 0.72f), Suelo = new Color(0.72f, 0.66f, 0.46f) }; break;
                case Paisaje.Desierto: a = new Aspecto { Sol = new Color(1f, 0.90f, 0.68f), Cielo = new Color(0.52f, 0.46f, 0.36f), Bruma = new Color(0.82f, 0.70f, 0.50f), Suelo = new Color(1.25f, 1.02f, 0.68f) }; break;
                case Paisaje.Ciudad: a = new Aspecto { Sol = new Color(0.94f, 0.94f, 0.98f), Cielo = new Color(0.40f, 0.42f, 0.46f), Bruma = new Color(0.58f, 0.60f, 0.64f), Suelo = new Color(0.62f, 0.62f, 0.66f) }; break;
                default: a = new Aspecto { Sol = new Color(1f, 0.95f, 0.84f), Cielo = new Color(0.44f, 0.48f, 0.50f), Bruma = new Color(0.68f, 0.74f, 0.78f), Suelo = new Color(0.80f, 0.92f, 0.60f) }; break;
            }
            a.Intensidad = 1.15f; a.Desde = 60f; a.Hasta = 260f; a.Altura = 48f;
            switch (c)
            {
                case ClimaDeMision.Lluvia: a.Intensidad = 0.65f; a.Desde = 25f; a.Hasta = 150f; a.Bruma *= 0.75f; a.Cielo *= 0.85f; break;
                case ClimaDeMision.Niebla: a.Intensidad = 0.7f; a.Desde = 8f; a.Hasta = 75f; a.Bruma = Color.Lerp(a.Bruma, Color.white, 0.3f); break;
                case ClimaDeMision.Polvo: a.Intensidad = 0.8f; a.Desde = 10f; a.Hasta = 80f; a.Bruma = Color.Lerp(a.Bruma, new Color(0.85f, 0.62f, 0.36f), 0.7f); a.Altura = 30f; break;
                case ClimaDeMision.Noche: a.Intensidad = 0.42f; a.Sol = new Color(0.58f, 0.70f, 1f); a.Cielo = new Color(0.16f, 0.19f, 0.27f); a.Bruma = new Color(0.07f, 0.09f, 0.14f); a.Desde = 25f; a.Hasta = 130f; a.Altura = 35f; break;
                case ClimaDeMision.Humo: a.Intensidad = 0.6f; a.Desde = 14f; a.Hasta = 105f; a.Bruma = Color.Lerp(a.Bruma, new Color(0.22f, 0.19f, 0.17f), 0.75f); a.Sol = new Color(1f, 0.66f, 0.42f); a.Altura = 22f; break;
                case ClimaDeMision.Ventisca: a.Intensidad = 0.75f; a.Desde = 12f; a.Hasta = 95f; a.Bruma = Color.Lerp(a.Bruma, Color.white, 0.45f); a.Suelo = Color.Lerp(a.Suelo, Color.white, 0.35f); break;
            }
            return a;
        }

        static Caida? LoQueCae(ClimaDeMision c)
        {
            switch (c)
            {
                case ClimaDeMision.Polvo: return new Caida { Maximo = 420, Ritmo = 160f, TamMin = 0.03f, TamMax = 0.09f, Vida = 2.4f, Viento = new Vector3(11f, -0.6f, 2f), Color = new Color(0.86f, 0.68f, 0.42f, 0.5f) };
                case ClimaDeMision.Humo: return new Caida { Maximo = 260, Ritmo = 70f, TamMin = 0.02f, TamMax = 0.06f, Vida = 3.5f, Viento = new Vector3(1.8f, -0.7f, 0.6f), Color = new Color(0.16f, 0.14f, 0.13f, 0.8f) };
                case ClimaDeMision.Ventisca: return new Caida { Maximo = 700, Ritmo = 320f, TamMin = 0.03f, TamMax = 0.06f, Vida = 2f, Viento = new Vector3(7f, -4.5f, 1.5f), Color = new Color(0.95f, 0.97f, 1f, 0.75f) };
                default: return null;
            }
        }

        void Start()
        {
            var a = De(paisaje, clima);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = a.Bruma; RenderSettings.fogStartDistance = a.Desde; RenderSettings.fogEndDistance = a.Hasta;
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = a.Cielo;
            if (clima == ClimaDeMision.Despejado) RenderSettings.skybox = RecursosCache.Cargar<Material>("Campana/M_CieloDeMision");
            else if (clima != ClimaDeMision.Noche) { RenderSettings.skybox = null; cubierto = true; }   // tapado: el cielo es la misma bruma
            Light sol = null;
            foreach (var raiz in gameObject.scene.GetRootGameObjects())
            {
                foreach (var l in raiz.GetComponentsInChildren<Light>()) if (l.type == LightType.Directional && sol == null) sol = l;
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>()) if (r.name == "Ground") Teñir(r, a.Suelo);
            }
            if (sol != null)
            {
                RenderSettings.sun = sol;
                sol.color = a.Sol; sol.intensity = a.Intensidad;
                sol.transform.rotation = Quaternion.Euler(a.Altura, sol.transform.eulerAngles.y, 0f);
            }
            // La lluvia es la del juego (con truenos): en los mapas de bosque llovia siempre.
            var tormenta = DirectorDeEfectos.Efecto<CB30_Tormenta>();
            if (tormenta != null) tormenta.Clima = clima == ClimaDeMision.Lluvia;
            var c = LoQueCae(clima);
            if (!c.HasValue || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            receta = c.Value;
            cae = FabricaDeParticulas.Crear(transform, new RecetaDeParticulas { Nombre = "Cae_" + clima, Maximo = receta.Maximo, Bucle = true, VidaMin = receta.Vida * 0.8f, VidaMax = receta.Vida,
                TamanoMin = receta.TamMin, TamanoMax = receta.TamMax, Color = receta.Color, AlfaFinal = 0.4f, Estirada = receta.Trazo, Textura = receta.Trazo ? null : EmisorDeVehiculo.Disco });
            cae.Play();
        }

        // Multiplica el color del suelo sin clonar su material.
        static void Teñir(Renderer r, Color c)
        {
            if (bloque == null) bloque = new MaterialPropertyBlock();
            var m = r.sharedMaterial;
            var propio = m != null && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white;
            r.GetPropertyBlock(bloque);
            bloque.SetColor("_BaseColor", new Color(Mathf.Clamp01(propio.r * c.r), Mathf.Clamp01(propio.g * c.g), Mathf.Clamp01(propio.b * c.b), 1f));
            r.SetPropertyBlock(bloque);
        }

        void LateUpdate()
        {
            var camara = CamaraPrincipal.Actual;
            if (cubierto && camara != null && camara != pintada) { pintada = camara; camara.backgroundColor = RenderSettings.fogColor; }
            if (cae == null || camara == null) return;
            var ojo = camara.transform.position;
            resto += receta.Ritmo * Mathf.Min(Time.deltaTime, 0.05f);
            int n = (int)resto; resto -= n;
            // Nace corrido contra el viento, para que cruce por donde se mira.
            var origen = ojo - new Vector3(receta.Viento.x, 0f, receta.Viento.z) * receta.Vida * 0.5f + Vector3.up * (receta.Trazo ? AlturaDeCaida : Mathf.Max(3f, -receta.Viento.y * receta.Vida * 0.5f));
            for (int i = 0; i < n; i++)
            {
                var p = new ParticleSystem.EmitParams
                {
                    position = origen + new Vector3(Random.Range(-Lado, Lado) * 0.5f, Random.Range(-1f, 1f) * (receta.Trazo ? 1f : 4f), Random.Range(-Lado, Lado) * 0.5f),
                    velocity = receta.Viento * Random.Range(0.8f, 1.2f),
                };
                cae.Emit(p, 1);
            }
        }
    }
}
