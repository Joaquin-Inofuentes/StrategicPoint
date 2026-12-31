using UnityEngine;
using SP.CameraSystem;
using SP.Player;

// Para las partidas de prueba del piloto: "-vistatactica 1,9" pone la vista desde arriba (la tactica) centrada en el soldado que maneja el bot
// entre el segundo 1 y el 9 desde que aparece la escuadra, y despues vuelve a la camara de siempre. Lo usa sub35 (techos) para grabar la casa
// vista desde arriba con el soldado adentro. Sin el argumento no existe.
public sealed class VistaTacticaDePrueba : MonoBehaviour
{
    float desde, hasta, inicio = -1f;
    bool puesta;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-vistatactica");
        if (i < 0 || i + 1 >= args.Length) return;
        var p = args[i + 1].Split(',');
        var go = new GameObject("VistaTacticaDePrueba");
        DontDestroyOnLoad(go);
        var v = go.AddComponent<VistaTacticaDePrueba>();
        v.desde = float.Parse(p[0], System.Globalization.CultureInfo.InvariantCulture);
        v.hasta = float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture);
    }

    void LateUpdate()
    {
        var drv = PlayerInputDriver.Activo;
        var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
        if (yo == null || drv.Rig == null) { inicio = -1f; puesta = false; return; }
        if (inicio < 0f) inicio = Time.time;
        float t = Time.time - inicio;
        bool quiere = t >= desde && t < hasta;
        if (quiere)
        {
            if (drv.Rig.Mode != ControlMode.Rts) drv.Rig.SetMode(ControlMode.Rts, yo.transform.position);
            drv.Rig.CentrarRtsEn(yo.transform.position, 9f);
            if (!puesta) Debug.Log($"[BOT] vista tactica de prueba sobre {yo.transform.position}");
            puesta = true;
        }
        else if (puesta) { puesta = false; drv.Rig.SetMode(ControlMode.Fps); Debug.Log("[BOT] vuelve la camara de siempre"); }
    }
}
