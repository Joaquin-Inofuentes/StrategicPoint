using System.Collections.Generic;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Niveles;

namespace SP.EditorTools
{
    // Sigilo de N4 (A01: la alarma saltaba sola a los 3,4 s porque la escuadra abria fuego).
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-NIV-G-N4c")]
        public static List<string> SigiloN4()
        {
            var fallas = new List<string>();
            var d = AbrirN4(fallas);
            if (d == null) return fallas;
            d.Iniciar();
            foreach (var s in ActorRegistry.All) if (s != null) s.Bootstrap();
            d.Tick(0.1f);
            Soldier propio = null, centinela = d.patrullas[0];
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || s.Brain == null) continue;
                propio = s;
                if (s.Brain.Stance != CombatStance.AltoElFuego) fallas.Add(s.name + " no esta en alto el fuego antes de la alarma");
            }
            if (propio == null) { fallas.Add("sin escuadra"); return fallas; }

            var antes = propio.transform.position;
            propio.transform.position = antes + UnityEngine.Vector3.back * 200f;
            EventBus.Instance.Publish(new ShotFiredEvent(propio.Id));
            if (d.Alarma) fallas.Add("un tiro propio lejos de los centinelas da la alarma");
            EventBus.Instance.Publish(new ShotFiredEvent(centinela.Id));
            if (d.Alarma) fallas.Add("un tiro enemigo da la alarma");

            propio.transform.position = centinela.transform.position + UnityEngine.Vector3.forward * (Nivel4_RefineriaEnLlamas.RadioDeRuido - 1f);
            EventBus.Instance.Publish(new ShotFiredEvent(propio.Id));
            if (!d.Alarma) fallas.Add("un tiro propio junto a un centinela no da la alarma");
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Player && s.Brain != null && s.Brain.Stance == CombatStance.AltoElFuego)
                    fallas.Add(s.name + " sigue en alto el fuego con la alarma sonando");
            propio.transform.position = antes;
            return fallas;
        }
    }
}
