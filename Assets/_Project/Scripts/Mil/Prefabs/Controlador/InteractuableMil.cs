using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using SP.Actors;
using SP.Ambiente;
using SP.Combat;
using SP.Core;
using SP.Interaction;
using SP.Player;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;

namespace SP.Mil.Piezas.Controlador
{
    // Interactuables, destructibles, objetivos y desplegables: estados, usos y efecto segun la ficha.
    public sealed class InteractuableMil : MonoBehaviour, IInteractable, IEstadoGuardable, IConBando, IPoolable
    {
        public DatosDeInteraccion Datos { get; private set; }
        public VistaPiezaMil Vista { get; private set; }
        public int Estado { get; private set; }
        public int UsosHechos { get; private set; }
        public Bando Bando { get; private set; } = Bando.Neutral;
        public int Vida { get; private set; }
        public bool Destruido => Datos != null && Vida <= 0;
        bool Destructible => Vista.Ficha.Clase == ClaseDePieza.Destructible;
        bool registrado;

        void Awake() => Asegurar();

        public bool Asegurar()
        {
            if (Datos != null) return true;
            Vista = GetComponent<VistaPiezaMil>();
            if (Vista == null || !Vista.Asegurar()) return false;
            Datos = DatosDeInteraccion.Desde(Vista.Ficha);
            Vida = Datos.Vida;
            return true;
        }

        void OnEnable()
        {
            if (!Application.isPlaying) return;
            Projectile.ImpactoEnEscenario += Impacto;
            if (Asegurar() && !registrado) { SesionLog.RegistrarGuardable(this); registrado = true; }
        }

        void OnDisable() => Projectile.ImpactoEnEscenario -= Impacto;

        void Impacto(Vector3 punto, Vector3 normal, Vector3 dir, Collider c, TeamId bando)
        {
            if (c == null || Datos == null || !Destructible || !c.transform.IsChildOf(transform)) return;
            Danar(25);
        }

        public void OnSpawn() { if (!Asegurar()) return; Estado = 0; UsosHechos = 0; Vida = Datos.Vida; Bando = Bando.Neutral; Vista.Reiniciar(); }
        public void OnDespawn() { Projectile.ImpactoEnEscenario -= Impacto; }

        public void Danar(int dano)
        {
            if (!Asegurar() || Vida <= 0 || dano <= 0) return;
            Vida = Mathf.Max(0, Vida - dano);
            Vista.Dano(Vida / (float)Mathf.Max(1, Datos.Vida));
            if (Vida > 0) return;
            Estado = Datos.Estados - 1; Vista.Estado(Estado, 1f);
            if (Datos.Efecto == "explosion") Explotar();
            else if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.Caida(transform.position, 1f);
        }

        void Explotar()
        {
            SP.Enemigos.KitDeEnemigo.DanarEnRadio(transform.position + Vector3.up * 0.5f, Datos.Radio, Datos.Cantidad, -1);
            if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.Explosion(transform.position, Datos.Radio / 4f);
        }

        public string GetPrompt(PlayerInputDriver player) => Asegurar() ? Datos.Texto.Replace('_', ' ').ToUpperInvariant() : "USAR";

        public bool CanInteract(PlayerInputDriver player) => Asegurar() && !Destruido && (Datos.Usos <= 0 || UsosHechos < Datos.Usos);

        public void Interact(PlayerInputDriver player)
        {
            var yo = player != null && player.Brain != null ? player.Brain.Current : null;
            Usar(yo);
        }

        public bool Usar(Soldier actor)
        {
            if (!CanInteract(null)) return false;
            if (actor != null && !string.IsNullOrEmpty(Datos.RolRequerido) && System.Enum.TryParse(Datos.RolRequerido, out RoleType rol) && actor.Role != rol)
            {
                SP.Interaction.RolRequerido.Avisar(actor, rol, Datos.Texto.Replace('_', ' ').ToUpperInvariant());
                return false;
            }
            UsosHechos++;
            Estado = (Estado + 1) % Datos.Estados;
            Vista.Estado(Estado, 1f);
            if (Destructible) Vista.Dano(Estado > 0 ? 0f : Vida / (float)Mathf.Max(1, Datos.Vida));   // desguazar tambien deja restos
            Efecto(actor);
            return true;
        }

        void Efecto(Soldier actor)
        {
            var arriba = transform.position + Vector3.up;
            switch (Datos.Efecto)
            {
                case "vida": if (actor != null && actor.Health != null) actor.Health.Heal(Datos.Cantidad); break;
                case "municion": if (actor != null && actor.Weapon != null) actor.Weapon.ReponerMunicion(); break;
                case "explosion": Vida = 0; Vista.Dano(0f); Explotar(); break;
                case "trampa": SP.Enemigos.KitDeEnemigo.DanarEnRadio(arriba, Datos.Radio, Datos.Cantidad, -1, false); break;
                case "captura": Bando = actor == null || actor.Team == TeamId.Player ? Bando.Aliado : Bando.Enemigo; break;
                case "senal": if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.AvisoCircular(transform.position, Datos.Radio, 3f); break;
                case "curar_zona":
                    foreach (var s in ActorRegistry.All)
                        if (s != null && s.Team == TeamId.Player && s.Health != null && s.Health.IsAlive && (s.transform.position - transform.position).sqrMagnitude <= Datos.Radio * Datos.Radio) s.Health.Heal(Datos.Cantidad);
                    break;
            }
            if (Application.isPlaying && Datos.Efecto != "ninguno") SP.Mensajeria.Dibuja.Zona.Texto(arriba, Datos.Texto.Replace('_', ' '), Color.white);
        }

        // ---- guardado ----
        public string ClaveEstado => "mil:" + (Vista != null ? Vista.Id : name) + ":" + name;

        public void CapturarEstado(Dictionary<string, string> kv)
        {
            kv[ClaveEstado] = string.Join(",", Estado, UsosHechos, Vida, (int)Bando);
        }

        public void RestaurarEstado(Dictionary<string, string> kv)
        {
            if (!Asegurar() || !kv.TryGetValue(ClaveEstado, out var t)) return;
            var p = t.Split(',');
            if (p.Length != 4) return;
            int N(int i) => int.TryParse(p[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out var x) ? x : 0;
            Estado = N(0); UsosHechos = N(1); Vida = N(2); Bando = (Bando)N(3);
            Vista.Estado(Estado, 1f); Vista.Dano(Vida / (float)Mathf.Max(1, Datos.Vida));
        }
    }
}
