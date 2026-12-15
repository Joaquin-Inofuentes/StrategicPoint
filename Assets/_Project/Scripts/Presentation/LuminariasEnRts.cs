using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.CameraSystem;

namespace SP.Presentation
{
    // Bug #43 (2026-12-14): "En RTS quita las luminarias". Vistas desde arriba, los apliques, faroles, farolas y guirnaldas
    // son manchas amarillas que tapan la lectura del mapa tactico. Mientras la camara esta en modo RTS se apagan los RENDERERS de
    // esos artefactos (las luces y su efecto sobre la vision enemiga siguen intactos); al volver a FPS se restauran tal cual estaban.
    public class LuminariasEnRts : MonoBehaviour
    {
        static readonly string[] Prefijos =
        {
            "Aplique_", "Lampara", "Farol", "Farola", "Farolito", "Farolillo", "Foco", "Reflector", "Portico_Lampara", "Recibidor_Farol", "Servicio_Farol",
            "Luz_Hada", "Luz_Puerta", "Luz_Techo", "Guirnalda", "Patio_Guirnalda", "SM_Env_Farol", "Baliza_Techo_Foco", "Baliza_Helipuerto", "Lente"
        };
        static readonly string[] Sufijos = { "_Bombilla" };

        static bool creado;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { creado = false; Oculto = false; }
        public static bool Oculto { get; private set; }
        public static int UltimaCantidad { get; private set; }

        readonly List<Renderer> apagados = new List<Renderer>();
        float proximo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear()
        {
            if (creado) return;
            creado = true;
            var go = new GameObject("LuminariasEnRts");
            DontDestroyOnLoad(go);
            go.AddComponent<LuminariasEnRts>();
        }

        public static bool EsLuminaria(Renderer r)
        {
            if (r == null) return false;
            if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) return false;
            var n = r.name;
            foreach (var p in Prefijos) if (n.StartsWith(p, System.StringComparison.Ordinal)) return true;
            foreach (var s in Sufijos) if (n.EndsWith(s, System.StringComparison.Ordinal)) return true;
            return r.GetComponentInParent<Luminaria>() != null;
        }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + 0.2f;
            var rig = CameraRig.Instance;
            bool rts = rig != null && rig.Mode == ControlMode.Rts;
            if (rts && !Oculto) Ocultar();
            else if (!rts && Oculto) Restaurar();
        }

        void OnDestroy() { if (Oculto) Restaurar(); }

        public void Ocultar()
        {
            apagados.Clear();
            foreach (var r in FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (!r.enabled || !EsLuminaria(r)) continue;
                r.enabled = false; apagados.Add(r);
            }
            Oculto = true; UltimaCantidad = apagados.Count;
        }

        public void Restaurar()
        {
            foreach (var r in apagados) if (r != null) r.enabled = true;
            apagados.Clear();
            Oculto = false;
        }
    }
}
