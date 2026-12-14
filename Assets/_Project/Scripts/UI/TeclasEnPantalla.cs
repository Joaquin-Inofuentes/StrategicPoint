using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Player;

namespace SP.UI
{
    // PM2 (actualizacion dinamica de inputs): todo texto del juego nombra las teclas con su letra POR DEFECTO entre corchetes ("[E] SUBIR AL
    // TANQUE", "MANTEN [E] PARA REVIVIR", "[Q] radial"). KeyBindings.Texto() resuelve cada token a la tecla VIGENTE; esta capa lo aplica a lo
    // que de verdad se dibuja, sin importar quien escribio el texto (carteles, tutorial, HUD, tabla de controles):
    //   * mientras todas las teclas estan en su valor de fabrica no hace NADA (cero costo);
    //   * al reasignar una tecla (KeyBindings.Cambio) reescribe los Text afectados en el mismo cuadro, sin reiniciar;
    //   * si el dueno del Text lo vuelve a escribir (los carteles se renuevan solos) se traduce otra vez antes de dibujar (LateUpdate).
    // Por cada Text se recuerda el texto "crudo" del dueno y el traducido: nunca se traduce dos veces el mismo texto (un intercambio E <-> R
    // dejaria todo al reves).
    public class TeclasEnPantalla : MonoBehaviour
    {
        static TeclasEnPantalla instancia;

        struct Reg { public string mostrado, crudo; public int version; }
        static readonly Dictionary<Text, Reg> reg = new Dictionary<Text, Reg>();
        static readonly List<Text> candidatos = new List<Text>();
        float proximoBarrido;

        public static int Traducidos => reg.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; reg.Clear(); candidatos.Clear(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear() { if (Application.isPlaying) Asegurar(); }

        public static TeclasEnPantalla Asegurar()
        {
            if (instancia != null) return instancia;
            if (!Application.isPlaying) return null;
            var go = new GameObject("TeclasEnPantalla");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<TeclasEnPantalla>();
            return instancia;
        }

        void Awake()
        {
            if (instancia != null && instancia != this) { Destroy(gameObject); return; }
            instancia = this;
            KeyBindings.Cambio += AlCambiar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargarEscena;
        }

        void OnDestroy()
        {
            KeyBindings.Cambio -= AlCambiar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargarEscena;
            if (instancia == this) instancia = null;
        }

        void AlCargarEscena(UnityEngine.SceneManagement.Scene e, UnityEngine.SceneManagement.LoadSceneMode m) { proximoBarrido = 0f; }

        void AlCambiar() { proximoBarrido = 0f; Barrer(); Aplicar(); }

        void LateUpdate()
        {
            if (!KeyBindings.HayReasignadas) { if (reg.Count > 0) Restaurar(); return; }
            if (Time.unscaledTime >= proximoBarrido) { proximoBarrido = Time.unscaledTime + 0.25f; Barrer(); }
            Aplicar();
        }

        // Busca los Text que hoy llevan algun token de tecla (los que no, no cuestan nada en los cuadros siguientes).
        static void Barrer()
        {
            if (!KeyBindings.HayReasignadas) return;
            candidatos.Clear();
            foreach (var t in Object.FindObjectsByType<Text>(FindObjectsInactive.Include))
            {
                if (t == null) continue;
                if (reg.ContainsKey(t) || TieneToken(t.text)) candidatos.Add(t);
            }
            // Los destruidos salen del registro.
            List<Text> muertos = null;
            foreach (var k in reg.Keys) if (k == null) (muertos ??= new List<Text>()).Add(k);
            if (muertos != null) foreach (var k in muertos) reg.Remove(k);
        }

        static bool TieneToken(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            return s.IndexOf('[') >= 0 || s.IndexOf("{tecla:", System.StringComparison.Ordinal) >= 0;
        }

        static void Aplicar()
        {
            int v = KeyBindings.Version;
            for (int i = candidatos.Count - 1; i >= 0; i--)
            {
                var t = candidatos[i];
                if (t == null) { candidatos.RemoveAt(i); continue; }
                string actual = t.text;
                if (reg.TryGetValue(t, out var r))
                {
                    if (actual == r.mostrado)
                    {
                        if (r.version == v) continue;   // ya esta al dia
                        string nuevo = KeyBindings.Texto(r.crudo);
                        t.text = nuevo; reg[t] = new Reg { mostrado = nuevo, crudo = r.crudo, version = v };
                        continue;
                    }
                    // El dueno lo reescribio: ese texto es el nuevo crudo.
                    reg.Remove(t);
                }
                string traducido = KeyBindings.Texto(actual);
                if (traducido != actual) { t.text = traducido; reg[t] = new Reg { mostrado = traducido, crudo = actual, version = v }; }
            }
        }

        // Todas las teclas volvieron a su valor de fabrica: cada Text recupera su texto original.
        static void Restaurar()
        {
            foreach (var kv in reg)
                if (kv.Key != null && kv.Key.text == kv.Value.mostrado) kv.Key.text = kv.Value.crudo;
            reg.Clear(); candidatos.Clear();
        }

        // Para pruebas: corre un barrido y una aplicacion ahora mismo.
        public static void ForzarAhora() { if (KeyBindings.HayReasignadas) { Barrer(); Aplicar(); } else Restaurar(); }
    }
}
