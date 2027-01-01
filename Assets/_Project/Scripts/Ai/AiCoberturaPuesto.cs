using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // Ocupar, vigilar, perder y soltar la cobertura.
    internal sealed class AiCoberturaPuesto : AiContexto
    {
        readonly AiCoberturaCiclo ciclo;

        internal AiCoberturaPuesto(AiBrain m, AiCoberturaCiclo ciclo) : base(m) { this.ciclo = ciclo; }

        internal void LiberarCobertura()
        {
            bool estaba = enCobertura || yendoACobertura;
            enCobertura = false;
            yendoACobertura = false;
            coberturaPorOrden = false;
            coberturaDueno = null;
            if (estaba && self != null && self.Motor != null) self.Motor.SetCrouching(false);
        }

        // Llegada a la cobertura ordenada.
        internal void EntrarEnCobertura()
        {
            enCobertura = true;
            yendoACobertura = false;
            hasOrder = false;
            ClearPath();
            SetState(AiState.Idle);
            EntrarEnCoberturaBase();
            self.Motor.SetCrouching(true);
            // Mira hacia afuera del obstaculo (hacia donde vendria el enemigo).
            if (coberturaDueno != null)
            {
                var c = coberturaDueno.bounds.center;
                var f = coberturaPunto - new Vector3(c.x, coberturaPunto.y, c.z);
                f.y = 0f;
                // R19 (punto 9 / bug994o E4): el "dt" de 10 s giraba en el acto; ahora respeta el giro de clase (el escudero, x0,14, ya no encara de golpe
                // al llegar a una cobertura: con x0,14 el paso queda en ~6 grados y el resto lo gira su motor lento). Los demas (x1) siguen encarando al instante.
                if (f.sqrMagnitude > 0.01f) self.Motor.LookTowards(coberturaPunto + f.normalized * 5f, 10f * Mathf.Min(1f, self.Motor.FactorDeGiro * self.Motor.FactorDeGiro));
            }
            Feedback.Accion(SfxKind.CoverTake, null,
                self.transform.position, Feedback.Cover, aviso: false, pulso: true, volumen: 0.5f);
        }

        // Vigila que el obstaculo que lo cubre siga en pie. Barato: cuatro
        // veces por segundo.
        internal void TickCobertura(float dt)
        {
            if (!enCobertura && !yendoACobertura) return;
            relojVigilancia += dt;
            if (relojVigilancia < 0.25f) return;
            relojVigilancia = 0f;
            if (coberturaDueno == null || Coberturas.Vigente(coberturaDueno)) return;
            PerderCobertura();
        }

        // "Se dio cuenta": la cobertura se destruyo. Busca otra cerca; si no
        // hay, pelea de pie.
        internal void PerderCobertura()
        {
            bool ordenada = coberturaPorOrden;
            var donde = self.transform.position;
            enCobertura = false;
            yendoACobertura = false;
            coberturaDueno = null;
            Feedback.Accion(SfxKind.CoverLost,
                ordenada ? $"¡{self.DisplayName.ToUpperInvariant()}: COBERTURA DESTRUIDA!" : "¡COBERTURA DESTRUIDA!",
                donde, Feedback.Warn, aviso: ordenada, pulso: false, volumen: 0.6f);
            self.Motor.SetCrouching(false);

            if (Coberturas.TryCercano(donde, 14f, out var nuevo, out var dueno) && (nuevo - donde).sqrMagnitude > 0.5f)
            {
                if (ordenada) IssueCoverOrder(nuevo, dueno);
                else
                {
                    coberturaPunto = nuevo;
                    coberturaDueno = dueno;
                    yendoACobertura = true;
                    PlanPathTo(nuevo);
                }
            }
            else coberturaPorOrden = false;
        }

        internal void EntrarEnCoberturaTactica()
        {
            enCobertura = true;
            yendoACobertura = false;
            EntrarEnCoberturaBase();
            self.Motor.SetCrouching(true);
        }

        internal void SoltarCobertura()
        {
            tieneCobertura = false;
            relojDeCobertura = 0f;
        }

        void EntrarEnCoberturaBase() => ciclo.EntrarEnCoberturaBase();
    }
}
