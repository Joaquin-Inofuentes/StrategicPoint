// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// EC-04 (ficha 23): traduce el ciclo de vida del soldado a poses del maniquí. Cada <see cref="SoldierStateChanged"/>
    /// (Hit, Alive tras un golpe, Falling, Dead, Dissolving, Gone) publica un <see cref="SoldierPoseCue"/> con el estado,
    /// la dirección del golpe, los segundos del estado y la causa. El resto de la muerte (salpicadura, sangre, charco,
    /// disolución, contorno) lo resuelven los controllers de los atómicos con los mismos hechos. No guarda estado.
    /// </summary>
    public sealed class Ec04_MuerteSoldadoController : ControllerBase
    {
        public Ec04_MuerteSoldadoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log)
            : base(domain, cues, clock, log)
        {
            On<SoldierStateChanged>(OnStateChanged);
        }

        private void OnStateChanged(in SoldierStateChanged fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            Cues.Publish(new SoldierPoseCue(fact.Id, fact.State, fact.Direction, fact.StateSeconds, fact.Cause));
        }
    }
}
