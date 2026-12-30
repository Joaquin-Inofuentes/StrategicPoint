using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;

namespace SP.Enemigos
{
    // Mina del ZAPADOR. Armada parpadea despacio; si la pisa alguien del jugador (o un vehiculo suyo) acelera pitidos y luz y estalla a los
    // SegundosDeAviso. Se desactiva a tiros (un disparo del jugador que pasa por ella) o con explosivos: estalla en el acto.
    // Sin collider: no frena soldados ni balas, por eso el tiro se detecta con la linea tirador -> impacto.
    public sealed class MinaDeZapador : MonoBehaviour
    {
        public const int Maximo = 8, Dano = 55, DanoAVehiculo = 80;
        public const float SegundosDeArmado = 1.2f, SegundosDeAviso = 0.9f, RadioDeDisparo = 1.6f, RadioDeVehiculo = 2.6f, Radio = 3.2f, ToleranciaDeTiro = 0.5f;

        static readonly List<MinaDeZapador> activas = new List<MinaDeZapador>();
        public static IReadOnlyList<MinaDeZapador> Activas => activas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => activas.Clear();

        public bool Detonada { get; private set; }
        public bool Disparada => pisadaEn >= 0f;
        public float Aviso { get; private set; }   // anticipacion real con la que estallo al pisarla

        float reloj, pisadaEn = -1f, proximoPitido;
        int duenoId;
        Renderer luz;
        IDisposable oyente;

        public static int Vigentes
        {
            get { activas.RemoveAll(m => m == null || m.Detonada); return activas.Count; }
        }

        // null si ya hay Maximo minas puestas.
        public static MinaDeZapador Crear(Vector3 suelo, int duenoId)
        {
            if (Vigentes >= Maximo) return null;
            var go = new GameObject("MinaDeZapador");
            go.transform.position = suelo;
            var m = go.AddComponent<MinaDeZapador>();
            m.duenoId = duenoId;
            var t = go.transform;
            KitDeEnemigo.Pieza(t, "Plato", MallaProcedural.Cilindro(0.24f, 0.07f, 10), KitDeEnemigo.Oliva, new Vector3(0f, 0.035f, 0f));
            KitDeEnemigo.Pieza(t, "Franja", MallaProcedural.Anillo(0.2f, 0.04f, 12), KitDeEnemigo.Material("mina_pintura", new Color(0.86f, 0.72f, 0.10f), 0.2f), new Vector3(0f, 0.075f, 0f));
            KitDeEnemigo.Pieza(t, "Tapa", MallaProcedural.Cupula(0.11f, 8, 2), KitDeEnemigo.Acero, new Vector3(0f, 0.07f, 0f));
            for (int i = 0; i < 3; i++)
            {
                var d = Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 0.15f;
                KitDeEnemigo.Pieza(t, "Espiga", MallaProcedural.Cilindro(0.012f, 0.1f, 5), KitDeEnemigo.Metal, new Vector3(d.x, 0.12f, d.z));
            }
            m.luz = KitDeEnemigo.Pieza(t, "Luz", MallaProcedural.Capsula(0.035f, 0.09f, 8), KitDeEnemigo.Luz(KitDeEnemigo.AcentoRojo), new Vector3(0f, 0.2f, 0f));
            m.oyente = EventBus.Instance.Subscribe<EnvironmentHitEvent>(m.AlPegarCerca);
            activas.Add(m);
            if (Application.isPlaying) AudioDirector.PlayAt(SfxKind.MinaArmada, suelo, 0.8f, 1f);
            return m;
        }

        void Update() => Tick(Time.deltaTime);

        public void Tick(float dt)
        {
            if (Detonada || dt <= 0f) return;
            reloj += dt;
            if (pisadaEn < 0f)
            {
                KitDeEnemigo.Iluminar(luz, KitDeEnemigo.AcentoRojo, reloj % 1.4f < 0.15f ? 4f : 0.3f);
                if (reloj >= SegundosDeArmado && Pisada())
                {
                    pisadaEn = reloj; proximoPitido = reloj;
                }
                return;
            }
            float k = (reloj - pisadaEn) / SegundosDeAviso;
            KitDeEnemigo.Iluminar(luz, KitDeEnemigo.AcentoRojo, Mathf.Repeat(reloj * Mathf.Lerp(8f, 18f, k), 1f) < 0.5f ? 6f : 0.2f);
            if (reloj >= proximoPitido)
            {
                proximoPitido = reloj + Mathf.Lerp(0.25f, 0.08f, k);
                if (Application.isPlaying) AudioDirector.PlayAt(SfxKind.MinaPitido, transform.position, 1f, 1f + 0.5f * k);
            }
            if (k >= 1f) { Aviso = reloj - pisadaEn; Detonar(duenoId); }
        }

        bool Pisada()
        {
            var pos = transform.position;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                var d = s.transform.position - pos;
                if (Mathf.Abs(d.y) < 2f && d.x * d.x + d.z * d.z <= RadioDeDisparo * RadioDeDisparo) return true;
            }
            foreach (var v in Vehicle.Todos)
                if (v != null && !v.IsDestroyed && v.Bando == TeamId.Player && (v.transform.position - pos).sqrMagnitude <= RadioDeVehiculo * RadioDeVehiculo) return true;
            return false;
        }

        // Solo los tiros del bando del jugador; la linea desde el tirador cubre los disparos rasantes (el impacto cae detras de la mina).
        void AlPegarCerca(EnvironmentHitEvent e)
        {
            if (Detonada) return;
            var tirador = ActorRegistry.FindById(e.ShooterId);
            if (tirador == null || tirador.Team != TeamId.Player) return;
            var centro = transform.position + Vector3.up * 0.1f;
            var desde = tirador.transform.position + Vector3.up * 0.6f;
            var tramo = e.Point - desde;
            float t = tramo.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector3.Dot(centro - desde, tramo) / tramo.sqrMagnitude) : 1f;
            if ((desde + tramo * t - centro).sqrMagnitude <= ToleranciaDeTiro * ToleranciaDeTiro) Detonar(-1);
        }

        // Lo llama Projectile.ExplodeAt: una explosion cercana la hace estallar (asi se limpian con explosivos o con el canon).
        public static void Explosion(Vector3 punto, float radio)
        {
            for (int i = activas.Count - 1; i >= 0; i--)
            {
                if (i >= activas.Count) continue;
                var m = activas[i];
                if (m != null && !m.Detonada && (m.transform.position - punto).sqrMagnitude <= (radio + 0.3f) * (radio + 0.3f)) m.Detonar(-1);
            }
        }

        // atacanteId = -1: dana a cualquiera (la detono el jugador).
        void Detonar(int atacanteId)
        {
            if (Detonada) return;
            Detonada = true;
            Desactivar();
            var pos = transform.position;
            Explosiones.Estallar(pos, Radio, Dano, DanoAVehiculo, atacanteId);
            if (Application.isPlaying) Destroy(gameObject);
            else gameObject.SetActive(false);
        }

        // La desactivo un desminador: se retira sin estallar.
        public void Desarmar()
        {
            if (Detonada) return;
            Detonada = true;
            Desactivar();
            if (Application.isPlaying) Destroy(gameObject);
            else gameObject.SetActive(false);
        }

        void Desactivar()
        {
            oyente?.Dispose(); oyente = null;
            activas.Remove(this);
        }

        void OnDestroy() => Desactivar();
    }

    // Estallido de las minas y cargas del zapador (no usa Projectile.ExplodeAt: no dana a sus companeros ni encadena).
    static class Explosiones
    {
        public static void Estallar(Vector3 punto, float radio, int dano, int danoAVehiculo, int atacanteId)
        {
            var centro = punto + Vector3.up * 0.2f;
            KitDeEnemigo.DanarEnRadio(centro, radio, dano, atacanteId, false);
            bool previo = Vehicle.DanoDeExplosionEnCurso;
            Vehicle.DanoDeExplosionEnCurso = true;
            try
            {
                for (int i = Vehicle.Todos.Count - 1; i >= 0; i--)
                {
                    var v = Vehicle.Todos[i];
                    float borde = radio + 2f;   // el casco sobresale del pivote
                    if (v == null || v.IsDestroyed || v.Bando != TeamId.Player || (v.transform.position - punto).sqrMagnitude > borde * borde) continue;
                    v.TakeDamage(danoAVehiculo, atacanteId, punto);
                }
            }
            finally { Vehicle.DanoDeExplosionEnCurso = previo; }
            if (!Application.isPlaying) return;
            AudioDirector.PlayAt(SfxKind.Explosion, punto, 1f, 1.1f);
            ImpactFx.SpawnExplosion(centro, radio);
        }
    }
}
