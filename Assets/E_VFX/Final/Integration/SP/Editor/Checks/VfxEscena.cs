// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.IO;
using System.Reflection;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Mediciones de escena para los checks (sólo Editor, sólo lectura salvo las capturas): el ámbito de efectos del
    /// juego, el relevo del observador de la compuerta, el renderer de la cámara, objetos y materiales nuestros,
    /// partículas y calcomanías. Usa búsquedas por tipo una vez por medición (estas reglas de I-x no miran
    /// <c>Integration/SP/Editor/</c>: las búsquedas acá no corren en el juego).
    /// </summary>
    public static class VfxEscena
    {
        /// <summary>Prefijo de todo lo que creamos (regla NewObjects_UseVfxfPrefix).</summary>
        public const string Prefijo = "VFXF_";

        /// <summary>Raíz del proyecto (la carpeta que contiene Assets).</summary>
        public static string Proyecto => Path.GetDirectoryName(Application.dataPath.Replace('/', Path.DirectorySeparatorChar));

        /// <summary>Carpeta de evidencia JSON: <c>Logs/vfx_checks</c> del proyecto.</summary>
        /// <remarks>G2b (Integrador): antes era <c>Temp/vfx_checks</c>, pero Unity borra <c>Temp/</c> al cerrar el Editor y
        /// el arrancador cierra el Editor al terminar: la evidencia y <c>resultado.json</c> no llegaban nunca al script.
        /// <c>Logs/</c> sobrevive al cierre y git la ignora.</remarks>
        public static string CarpetaDeEvidencia => Path.Combine(Proyecto, "Logs", "vfx_checks");

        /// <summary>Carpeta de capturas: <c>Assets/Validacion~/vfx</c> (Unity no la importa).</summary>
        public static string CarpetaDeCapturas => Path.Combine(Application.dataPath, "Validacion~", "vfx");

        /// <summary>
        /// El ámbito de efectos del juego: el <see cref="SceneCompositionRoot"/> construido, preferentemente uno cuyo
        /// objeto empieza con <see cref="Prefijo"/>. null si no hay ninguno construido.
        /// </summary>
        public static SceneCompositionRoot BuscarAmbito(out int construidos)
        {
            construidos = 0;
            SceneCompositionRoot elegido = null;
            foreach (SceneCompositionRoot root in VfxBuscar.Todos<SceneCompositionRoot>(false))
            {
                if (root == null || !root.IsBuilt)
                {
                    continue;
                }

                construidos++;
                if (elegido == null || (!elegido.name.StartsWith(Prefijo, StringComparison.Ordinal) && root.name.StartsWith(Prefijo, StringComparison.Ordinal)))
                {
                    elegido = root;
                }
            }

            return elegido;
        }

        /// <summary>
        /// Pone (o saca, con null) el destino del relevo de la compuerta (PED-W18-01): el puerto
        /// <see cref="ICueGateObserver"/> del ámbito tiene que exponer <c>ICueGateObserver Target { get; set; }</c>.
        /// Devuelve "relevo", "sin-puerto" o "puerto-sin-Target".
        /// </summary>
        public static string ApuntarRelevo(Scope scope, ICueGateObserver destino)
        {
            if (scope == null || !scope.TryPort(out ICueGateObserver puerto) || puerto == null)
            {
                return "sin-puerto";
            }

            PropertyInfo target = puerto.GetType().GetProperty("Target", BindingFlags.Public | BindingFlags.Instance);
            if (target == null || target.PropertyType != typeof(ICueGateObserver) || !target.CanWrite)
            {
                return "puerto-sin-Target";
            }

            target.SetValue(puerto, destino);
            return "relevo";
        }

        /// <summary>true si el ámbito tiene ajustes por efecto (la compuerta existe).</summary>
        public static bool TieneAjustes(Scope scope) => scope != null && scope.TryPort(out IEffectTuning _);

        /// <summary>Índice de renderer de la cámara (−1 = el por defecto del asset); <see cref="int.MinValue"/> si no se sabe.</summary>
        public static int IndiceDeRenderer(Camera camara)
        {
            if (camara == null)
            {
                return int.MinValue;
            }

            var datos = camara.GetComponent<UniversalAdditionalCameraData>();
            if (datos == null)
            {
                return -1;   // sin datos adicionales, URP usa el renderer por defecto
            }

            FieldInfo campo = typeof(UniversalAdditionalCameraData).GetField("m_RendererIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            return campo != null && campo.GetValue(datos) is int i ? i : int.MinValue;
        }

        /// <summary>Objetos con nombre VFXF_ en las escenas cargadas (activos e inactivos); <paramref name="sueltos"/> = fuera del ámbito.</summary>
        public static int ContarObjetosNuestros(Transform ambito, out int sueltos)
        {
            int total = 0;
            sueltos = 0;
            foreach (Transform t in VfxBuscar.Todos<Transform>(true))
            {
                if (t == null || !t.name.StartsWith(Prefijo, StringComparison.Ordinal))
                {
                    continue;
                }

                total++;
                if (ambito == null || !t.IsChildOf(ambito))
                {
                    sueltos++;
                }
            }

            return total;
        }

        /// <summary>Componentes cuyo tipo está en un espacio de nombres <c>DaVinci.VFXFinal</c>.</summary>
        public static int ContarComponentesNuestros()
        {
            int total = 0;
            foreach (MonoBehaviour b in VfxBuscar.Todos<MonoBehaviour>(true))
            {
                string ns = b != null ? b.GetType().Namespace : null;
                if (ns != null && ns.StartsWith("DaVinci.VFXFinal", StringComparison.Ordinal))
                {
                    total++;
                }
            }

            return total;
        }

        /// <summary>Renderers activos que usan al menos un material VFXF_ (intercambio de materiales aplicado).</summary>
        public static int ContarRenderersConMaterialNuestro()
        {
            int total = 0;
            foreach (Renderer r in VfxBuscar.Todos<Renderer>(false))
            {
                if (r == null)
                {
                    continue;
                }

                foreach (Material m in r.sharedMaterials)
                {
                    if (m != null && m.name.StartsWith(Prefijo, StringComparison.Ordinal))
                    {
                        total++;
                        break;
                    }
                }
            }

            return total;
        }

        /// <summary>Partículas vivas de nuestros sistemas (Shuriken y VFX Graph) debajo del ámbito.</summary>
        public static int ContarParticulas(Transform ambito)
        {
            if (ambito == null)
            {
                return 0;
            }

            int total = 0;
            foreach (ParticleSystem ps in ambito.GetComponentsInChildren<ParticleSystem>(false))
            {
                total += ps.particleCount;
            }

            foreach (UnityEngine.VFX.VisualEffect vfx in ambito.GetComponentsInChildren<UnityEngine.VFX.VisualEffect>(false))
            {
                total += vfx.aliveParticleCount;
            }

            return total;
        }

        /// <summary>Calcomanías (DecalProjector de URP) activas debajo del ámbito.</summary>
        public static int ContarCalcomanias(Transform ambito)
        {
            if (ambito == null)
            {
                return 0;
            }

            int total = 0;
            foreach (DecalProjector d in ambito.GetComponentsInChildren<DecalProjector>(false))
            {
                if (d.isActiveAndEnabled)
                {
                    total++;
                }
            }

            return total;
        }

        /// <summary>
        /// Foto de lo que ve <paramref name="camara"/> (con su renderer, o sea con nuestros efectos) en
        /// <c>Assets/Validacion~/vfx/&lt;nombre&gt;.jpg</c>. Devuelve la ruta relativa al proyecto, o null si no se pudo.
        /// </summary>
        public static string Capturar(Camera camara, string nombre, int ancho = 960, int alto = 540)
        {
            if (camara == null)
            {
                return null;
            }

            RenderTexture previa = camara.targetTexture;
            RenderTexture activa = RenderTexture.active;
            var rt = new RenderTexture(ancho, alto, 24, RenderTextureFormat.ARGB32) { name = "VFXF_CapturaDeCheck" };
            var tex = new Texture2D(ancho, alto, TextureFormat.RGB24, false) { name = "VFXF_CapturaDeCheck" };
            try
            {
                camara.targetTexture = rt;
                camara.Render();
                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
                tex.Apply();
                Directory.CreateDirectory(CarpetaDeCapturas);
                string ruta = Path.Combine(CarpetaDeCapturas, nombre + ".jpg");
                File.WriteAllBytes(ruta, tex.EncodeToJPG(88));
                return "Assets/Validacion~/vfx/" + nombre + ".jpg";
            }
            catch (Exception e)
            {
                Debug.LogWarning("[VFXF checks] no se pudo capturar " + nombre + ": " + e.Message);
                return null;
            }
            finally
            {
                camara.targetTexture = previa;
                RenderTexture.active = activa;
                rt.Release();
                Destruir(tex);
                Destruir(rt);
            }
        }

        private static void Destruir(Object o)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(o);
            }
            else
            {
                Object.DestroyImmediate(o);
            }
        }

        /// <summary>Escribe la evidencia JSON del check. Devuelve la ruta, o null si falló (se avisa con un warning).</summary>
        public static string EscribirEvidencia(string check, string json)
        {
            try
            {
                Directory.CreateDirectory(CarpetaDeEvidencia);
                string ruta = Path.Combine(CarpetaDeEvidencia, check + ".json");
                File.WriteAllText(ruta, json);
                return ruta;
            }
            catch (Exception e)
            {
                Debug.LogWarning("[VFXF checks] no se pudo escribir la evidencia de " + check + ": " + e.Message);
                return null;
            }
        }

        /// <summary>Lee <c>uso_en_juego.json</c> del proyecto. null y el motivo si falta o está roto.</summary>
        public static UsoEnJuego CargarUso(out string motivo)
        {
            motivo = null;
            string ruta = Path.Combine(Proyecto, UsoEnJuego.RutaRelativa.Replace('/', Path.DirectorySeparatorChar));
            try
            {
                return UsoEnJuego.Leer(File.ReadAllText(ruta));
            }
            catch (Exception e)
            {
                motivo = "no se pudo leer " + UsoEnJuego.RutaRelativa + ": " + e.Message;
                return null;
            }
        }
    }
}
