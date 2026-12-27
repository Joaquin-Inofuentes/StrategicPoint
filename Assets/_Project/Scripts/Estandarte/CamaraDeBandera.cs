using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;

namespace SP.Estandarte
{
    // "-bot bandera" fuera de batch (video): con el control del jugador apagado nadie mueve la camara. Esta sigue al que
    // lleva la bandera enemiga, despues al que lleva la tuya, y si no a un soldado tuyo vivo.
    public class CamaraDeBandera : MonoBehaviour
    {
        const float SegundosMinimos = 6f;
        BanderaDirector director;
        Soldier seguido;
        float reloj;

        public Soldier Seguido => seguido;
        public void Configurar(BanderaDirector d) => director = d;

        void LateUpdate()
        {
            if (director == null || director.Partida == null) return;
            var drv = PlayerInputDriver.Activo;
            if (drv == null || drv.enabled || drv.Rig == null) return;
            reloj -= Time.deltaTime;
            var elegido = Elegir();
            if (elegido != null) seguido = elegido;
            if (seguido != null) drv.Rig.FollowOverShoulder(seguido.transform, distance: 7f, height: 2.6f);
        }

        // Un portador manda enseguida; sin portador se queda un rato con el mismo para no marear.
        public Soldier Elegir()
        {
            var portador = director.Portador(TeamId.Enemy) ?? director.Portador(TeamId.Player);
            if (portador != null) { reloj = SegundosMinimos; return portador; }
            if (Sirve(seguido) && reloj > 0f) return seguido;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Player || !Sirve(s) || director.RolDe(s) != RolDeBandera.Atacante) continue;
                reloj = SegundosMinimos;
                return s;
            }
            return Sirve(seguido) ? seguido : null;
        }

        static bool Sirve(Soldier s) => s != null && s.gameObject.activeInHierarchy && s.Health != null && s.Health.IsAlive;
    }
}
