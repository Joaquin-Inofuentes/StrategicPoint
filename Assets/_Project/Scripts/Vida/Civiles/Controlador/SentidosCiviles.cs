using UnityEngine;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Gente
{
    // Conecta a los civiles con el juego sin editar nada existente: disparos (EventBus), balas contra su capsula y granadas.
    public static class SentidosCiviles
    {
        public const int DanoDeBala = 34, DanoDeGranada = 80;
        static System.IDisposable tiros, granadas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Conectar()
        {
            tiros?.Dispose(); granadas?.Dispose();
            tiros = EventBus.Instance.Subscribe<ShotFiredEvent>(Tiro);
            granadas = EventBus.Instance.Subscribe<GrenadeExplodedEvent>(Granada);
            Projectile.ImpactoEnEscenario -= Bala;
            Projectile.ImpactoEnEscenario += Bala;
        }

        // Pruebas en edicion: suelta lo que Conectar tomo, para no dejar escuchas entre comprobaciones.
        public static void Desconectar()
        {
            tiros?.Dispose(); granadas?.Dispose(); tiros = granadas = null;
            Projectile.ImpactoEnEscenario -= Bala;
        }

        static void Tiro(ShotFiredEvent e)
        {
            if (CivilVida.Vivos.Count == 0) return;
            var s = ActorRegistry.FindById(e.ShooterId);
            if (s == null) return;
            Ruido(s.transform.position, Estimulo.Disparo, CivilVida.Oido);
        }

        public static void Ruido(Vector3 origen, Estimulo que, float radio)
        {
            for (int i = 0; i < CivilVida.Vivos.Count; i++)
            {
                var c = CivilVida.Vivos[i];
                if ((c.transform.position - origen).sqrMagnitude <= radio * radio) c.Estimular(que, origen, 1f);
            }
        }

        static void Granada(GrenadeExplodedEvent e)
        {
            for (int i = CivilVida.Vivos.Count - 1; i >= 0; i--)
            {
                var c = CivilVida.Vivos[i];
                if ((c.transform.position - e.Position).sqrMagnitude < 25f) c.Salud.TakeDamage(DanoDeGranada, e.OwnerId);
            }
            Ruido(e.Position, Estimulo.Explosion, CivilVida.Oido * 1.5f);
        }

        static void Bala(Vector3 punto, Vector3 normal, Vector3 direccion, Collider collider, TeamId bando)
        {
            if (collider == null) return;
            var c = collider.GetComponent<CivilVida>();
            if (c != null) c.Salud.TakeDamage(DanoDeBala, -1);
        }
    }
}
