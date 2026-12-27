using System.Collections.Generic;
using SP.Bestiario;
using SP.Moba;
using UnityEngine;

namespace SP.Vfx
{
    // Puente entre los modos y la API: cada modulo llama UNA vez por evento y la traduccion a efectos vive aca.
    // Solo lee: no toca la simulacion ni su azar. Fuera de Play no hace nada (salvo que una prueba lo fuerce).
    public static class VfxModos
    {
        public static bool EnPrueba;
        public static int Pedidos { get; private set; }   // cuantas veces un modo pidio un efecto
        static readonly Dictionary<Transform, int> estelas = new Dictionary<Transform, int>();
        static float proximaGota;

        static bool Activo
        {
            get
            {
                if (Vfx.Apagado || !(Application.isPlaying || EnPrueba)) return false;
                Pedidos++;
                return true;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { estelas.Clear(); EnPrueba = false; Pedidos = 0; proximaGota = 0f; }

        static Vector3 P(Vector2 p, float y = 0f) => new Vector3(p.x, y, p.y);

        // ---------- MOBA ----------
        public static void Moba(in Evento e)
        {
            var u = e.Unidad;
            switch (e.Tipo)
            {
                case TipoDeEvento.Area:
                    if (Activo) Vfx.Habilidad(e.Radio > 4f ? HabilidadVfx.ExplosionArcana : HabilidadVfx.OndaDeChoque, P(e.A), e.Radio, e.Color);
                    break;
                case TipoDeEvento.SubeNivel:
                    if (Activo) Vfx.Habilidad(HabilidadVfx.SubirDeNivel, P(e.A), 2.2f, new Color(1f, 0.82f, 0.25f));
                    break;
                case TipoDeEvento.Curacion:
                    if (Activo) Vfx.Habilidad(HabilidadVfx.CuracionEnArea, P(e.A), Mathf.Max(1f, e.Radio));
                    break;
                case TipoDeEvento.Salto:
                    if (!Activo) break;
                    Vfx.Habilidad(HabilidadVfx.Teletransporte, P(e.A), 1.4f, e.Color);
                    Vfx.Habilidad(HabilidadVfx.GolpeSuelo, P(e.B), 2f, e.Color);
                    break;
                case TipoDeEvento.Rayo:
                    if (Activo) Vfx.Rayo(P(e.B, 1.2f), P(e.A, 1.2f), e.Color);
                    break;
                case TipoDeEvento.Disparo:
                    if (u != null && u.Tipo == TipoDeUnidad.Torre && Activo) Vfx.Habilidad(HabilidadVfx.DisparoDeTorre, P(e.A, 6.2f), 2f, e.Color);
                    break;
                case TipoDeEvento.Muerte:
                    if (u == null || !Activo) break;
                    if (u.EsEstructura) Vfx.Explosion(ExplosionVfx.Grande, P(e.A), u.Tipo == TipoDeUnidad.Nucleo ? 2f : 1.3f);
                    else Vfx.Caida(P(e.A), u.Tipo == TipoDeUnidad.Tropa ? 0.8f : 1.5f);
                    break;
            }
        }

        // ---------- RTS ----------
        public static void OrdenRts(Vector3 punto, bool ataque) { if (Activo) Vfx.Orden(punto, ataque); }
        public static void ObraLista(Vector3 pos, float radio) { if (Activo) Vfx.Habilidad(HabilidadVfx.OndaDeChoque, pos, radio * 1.6f, new Color(0.4f, 0.95f, 0.6f)); }
        public static void Derrumbe(Vector3 pos, float radio) { if (Activo) Vfx.Explosion(ExplosionVfx.Media, pos, Mathf.Clamp(radio * 0.4f, 0.8f, 1.5f)); }

        // ---------- clima ----------
        public static void Tornado(Transform embudo, float radio)
        {
            if (!Activo) return;
            Vfx.Estela(embudo, EstelaVfx.Polvo, 0f, 3f);
            Vfx.Ambiente(AmbienteVfx.Hojas, Vector3.up * 3f, new Vector3(radio, 6f, radio), embudo);
        }

        // Gotas que pegan en el piso alrededor de quien mira.
        public static void Lluvia(Vector3 camara, float piso, float total)
        {
            if (total < proximaGota && proximaGota - total < 1f) return;
            proximaGota = total + 0.04f;
            if (!Activo) return;
            float a = total * 137.5f, r = 2f + Mathf.Repeat(total * 31f, 9f);
            Vfx.Impacto(SuperficieVfx.Agua, new Vector3(camara.x + Mathf.Cos(a) * r, piso + 0.02f, camara.z + Mathf.Sin(a) * r), Vector3.up, 0.45f);
        }

        // Se llama mientras el tren pasa (la estela se va sola cuando el tren se oculta).
        public static void Tren(Transform locomotora) { if (Activo) Seguir(locomotora, EstelaVfx.Polvo, 3f); }

        // ---------- vehiculos ----------
        public static void Seguir(Transform vehiculo, EstelaVfx tipo, float escala)
        {
            if (vehiculo == null || Vfx.Apagado || !(Application.isPlaying || EnPrueba)) return;
            if (estelas.TryGetValue(vehiculo, out var id) && VfxNucleo.Existe && VfxNucleo.Actual.Seguidos.Vivo(id)) return;
            estelas[vehiculo] = Vfx.Estela(vehiculo, tipo, 0f, escala);
        }

        public static void Barro(Vector3 pos) { if (Activo) { Vfx.Impacto(SuperficieVfx.Tierra, pos, Vector3.up, 2.2f); Vfx.Caida(pos, 1.6f); } }
        public static void ExplosionDeSecuencia(Vector3 pos, float radio) { if (Activo) Vfx.Explosion(pos - Vector3.up * 0.5f, Mathf.Clamp(radio * 0.5f, 0.5f, 2.5f)); }

        // ---------- bestiario: cada tipo de ataque avisa con su forma ----------
        public static void AvisoDeAtaque(Ataque ataque, Vector3 desde, Vector3 blanco, float segundos, float alcance, Color color)
        {
            if (!Activo) return;
            var c = color; c.a = 0.65f;
            var d = blanco - desde; d.y = 0f;
            var suelo = new Vector3(blanco.x, desde.y, blanco.z);
            switch (ataque)
            {
                case Ataque.Mazazo: Vfx.AvisoCircular(desde, alcance + 0.6f, segundos, c); break;
                case Ataque.Estalla: Vfx.AvisoCircular(desde, 3.5f, segundos, c); break;
                case Ataque.Lluvia: Vfx.AvisoCircular(suelo, 2.4f, segundos, c); break;
                case Ataque.Rocia: Vfx.AvisoCircular(suelo, 1.8f, segundos, c); break;
                case Ataque.Grito: Vfx.AvisoCono(desde, d, alcance + 0.5f, 70f, segundos, c); break;
                case Ataque.Zarpa:
                case Ataque.Drena:
                case Ataque.Rafaga: Vfx.AvisoCono(desde, d, alcance + 0.4f, 80f, segundos, c); break;
                case Ataque.Topetazo: Vfx.AvisoLinea(desde, d, alcance + 1.5f, 1.2f, segundos, c); break;
                default: Vfx.AvisoLinea(desde, d, Mathf.Max(1f, d.magnitude), 0.35f, segundos, c); break;   // escupe, cable, rayo
            }
        }

        public static void Muerte(Vector3 pies) { if (Activo) Vfx.Caida(pies, 1.2f); }
    }
}
