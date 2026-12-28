using UnityEngine;
using SP.Actors;
using SP.Tropa;

namespace SP.Presentation
{
    // Vista de CaidasDeTropa: cuando nadie llego a levantarlo, el cuerpo se deshace en cubos y se avisa si era de los tuyos.
    public static class MuerteDefinitivaFx
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Registrar()
        {
            CaidasDeTropa.AlguienMurioDeVerdad -= AlMorir;
            CaidasDeTropa.AlguienMurioDeVerdad += AlMorir;
        }

        static void AlMorir(Soldier s)
        {
            if (!Application.isPlaying || s == null) return;
            RetiroDeEnemigosCaidos.Disolver(s);
            if (s.Team == SP.Combat.TeamId.Player) SP.UI.AlertQueue.Push(s.ClassName + " MURIO: NADIE LLEGO A LEVANTARLO", SP.UI.AlertPriority.Media, 2.5f);
        }
    }
}
