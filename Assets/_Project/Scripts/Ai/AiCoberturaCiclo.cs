using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // Ciclo oculto/asoma de quien ya esta en su cobertura.
    internal sealed class AiCoberturaCiclo : AiContexto
    {
        internal AiCoberturaCiclo(AiBrain m) : base(m) { }

        internal void EntrarEnCoberturaBase()
        {
            subStateCobertura = CoverSubState.Hidden;
            relojSubStateCobertura = DuracionOculto();
            esCoberturaDeBorde = false;
            lateralOffset = Vector3.zero;

            if (coberturaDueno != null)
            {
                if (coberturaDueno.bounds.size.y >= 1.4f)
                {
                    esCoberturaDeBorde = true;
                }
            }
        }

        // Ciclo oculto/asoma. Antes fijo (oculto 1.2-2.0 s, asoma 0.8-1.4 s: dispara ~40% del tiempo). Con F_CICLO depende de la vida:
        // sano asoma casi todo el tiempo, herido se esconde mas.
        internal float DuracionOculto()
        {
            if (!CoberturasPuntuadas.Usa(VersionDeCobertura, CoberturasPuntuadas.F_CICLO)) return UnityEngine.Random.Range(1.2f, 2.0f);
            return Mathf.Lerp(0.35f, 1.8f, 1f - Vida01) * UnityEngine.Random.Range(0.85f, 1.15f);
        }

        internal float DuracionAsomado()
        {
            if (!CoberturasPuntuadas.Usa(VersionDeCobertura, CoberturasPuntuadas.F_CICLO)) return UnityEngine.Random.Range(0.8f, 1.4f);
            return Mathf.Lerp(2.2f, 0.7f, 1f - Vida01) * UnityEngine.Random.Range(0.85f, 1.15f);
        }

        internal void TickCicloCobertura(float dt)
        {
            if (!enCobertura) return;

            bool isReloading = self.Weapon != null && self.Weapon.IsReloading;
            bool isMagazineEmpty = self.Weapon != null && self.Weapon.CurrentAmmo <= 0;

            // WP4 (#085): sin blanco (guardia atrincherado, aliado que ya termino el combate) la cobertura se queda oculta y quieta: no
            // sube y baja cada segundo. Vale tambien para la que ORDENO el jugador: antes se excluia, y sin nadie a quien tirarle el
            // aliado pasaba ~0,35 s agachado y ~2,2 s parado asomandose (con vida llena), contra el "se agacha y se queda ahi" de la orden
            // (y de #164). La vista de la IA no baja al agacharse, asi que oculto sigue detectando; con blanco el ciclo es el de siempre.
            bool reposo = target == null && State != AiState.Attack && State != AiState.Chase;
            // Bug #251 ("quiero que cada tanto se asomen para disparar"): el defensor de un sector sin blanco NO queda oculto para siempre: cada
            // 3-6 s se asoma ~1,5 s a vigilar (y dispara si ve algo). Los guardias atrincherados y las coberturas por orden siguen quietos.
            bool escanea = reposo && Stance == CombatStance.Defensiva;
            if (reposo && !escanea) { subStateCobertura = CoverSubState.Hidden; relojSubStateCobertura = 0.4f; }
            else relojSubStateCobertura -= dt;

            if (reposo && !escanea) { }
            else if (escanea)
            {
                if (relojSubStateCobertura <= 0f)
                {
                    if (subStateCobertura == CoverSubState.Hidden && !isReloading && !isMagazineEmpty)
                    {
                        subStateCobertura = CoverSubState.Peeking;
                        relojSubStateCobertura = UnityEngine.Random.Range(1.2f, 1.9f);
                        if (esCoberturaDeBorde)
                        {
                            Vector3 frente = Coberturas.FrenteDe(coberturaPunto, coberturaDueno);
                            lateralOffset = Vector3.Cross(Vector3.up, frente).normalized * (UnityEngine.Random.value < 0.5f ? 0.6f : -0.6f);
                        }
                    }
                    else
                    {
                        subStateCobertura = CoverSubState.Hidden;
                        relojSubStateCobertura = UnityEngine.Random.Range(3f, 6f);
                    }
                }
            }
            else if (subStateCobertura == CoverSubState.Peeking && isMagazineEmpty)
            {
                subStateCobertura = CoverSubState.Hidden;
                if (self.Weapon != null) self.Weapon.Reload();
                relojSubStateCobertura = (self.Weapon != null && self.Weapon.ReloadRemaining > 0f) ? self.Weapon.ReloadRemaining : 1.5f;
            }
            else if (relojSubStateCobertura <= 0f)
            {
                if (subStateCobertura == CoverSubState.Hidden)
                {
                    if (isReloading || isMagazineEmpty)
                    {
                        relojSubStateCobertura = 0.1f;
                    }
                    else
                    {
                        subStateCobertura = CoverSubState.Peeking;
                        relojSubStateCobertura = DuracionAsomado();

                        if (esCoberturaDeBorde)
                        {
                            Vector3 frente = Coberturas.FrenteDe(coberturaPunto, coberturaDueno);
                            Vector3 derecha = Vector3.Cross(Vector3.up, frente).normalized;
                            if (target != null)
                            {
                                Vector3 toTarget = target.transform.position - coberturaPunto;
                                if (Vector3.Dot(toTarget, derecha) < 0) derecha = -derecha;
                            }
                            lateralOffset = derecha * 0.6f;
                        }
                    }
                }
                else
                {
                    subStateCobertura = CoverSubState.Hidden;
                    relojSubStateCobertura = DuracionOculto();
                }
            }

            Vector3 targetPos = coberturaPunto;
            if (subStateCobertura == CoverSubState.Peeking && esCoberturaDeBorde)
            {
                targetPos = coberturaPunto + lateralOffset;
            }

            Vector3 disp = targetPos - self.transform.position;
            disp.y = 0f;
            if (disp.sqrMagnitude > 0.01f && !(SeparandoseDeUnCompanero && disp.sqrMagnitude < 1f))   // WP4 (#086): sin tironear mientras se separa
            {
                self.Motor.Move(disp.normalized, dt);
            }

            if (State != AiState.Attack)
            {
                if (subStateCobertura == CoverSubState.Hidden)
                    self.Motor.SetCrouching(true);
                else
                    self.Motor.SetCrouching(esCoberturaDeBorde);
            }
        }
    }
}
