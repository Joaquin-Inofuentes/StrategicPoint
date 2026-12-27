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
        static readonly Dictionary<long, int> estelas = new Dictionary<long, int>();   // sub06: la clave con el enum en una tupla lo encajonaba
        static float proximaGota, proximoHumoDeTren;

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
        static void Reiniciar() { estelas.Clear(); proximoHumo.Clear(); EnPrueba = false; Pedidos = 0; proximaGota = proximoHumoDeTren = 0f; }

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
        public static void OrdenRts(Vector3 punto, bool ataque) { if (Activo) Vfx.Orden(punto, ataque, 2.2f); }   // camara alta: a escala 1 no se ve
        public static void ObraLista(Vector3 pos, float radio) { if (Activo) Vfx.Habilidad(HabilidadVfx.OndaDeChoque, pos, radio * 2.6f, new Color(0.4f, 0.95f, 0.6f)); }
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
        public static void Tren(Transform locomotora)
        {
            if (!Activo) return;
            Seguir(locomotora, EstelaVfx.Polvo, 3f);
            Seguir(locomotora, EstelaVfx.Chispas, 2f);
            if (Time.time < proximoHumoDeTren && proximoHumoDeTren - Time.time < 1f) return;
            proximoHumoDeTren = Time.time + 0.08f;
            Vfx.Humareda(locomotora.position + Vector3.up * 4f, false);   // chimenea
        }

        // ---------- vehiculos ----------
        public static void Seguir(Transform vehiculo, EstelaVfx tipo, float escala)
        {
            if (vehiculo == null || Vfx.Apagado || !(Application.isPlaying || EnPrueba)) return;
            long clave = ((long)vehiculo.GetHashCode() << 8) | (uint)(int)tipo;
            if (estelas.TryGetValue(clave, out var id) && VfxNucleo.Existe && VfxNucleo.Actual.Seguidos.Vivo(id)) return;
            estelas[clave] = Vfx.Estela(vehiculo, tipo, 0f, escala);
        }

        // Salpicon a los dos costados y un poco adelante: con la camara detras, lo que queda atras de la rueda no se ve.
        public static void Barro(Vector3 pos)
        {
            if (!Activo) return;
            for (int s = -1; s <= 1; s += 2)
            {
                var p = pos + new Vector3(s * 1.1f, 0.1f, 2.5f);
                Vfx.Impacto(SuperficieVfx.Tierra, p, new Vector3(s * 0.5f, 1f, 0.6f), 3f);
                Vfx.Impacto(SuperficieVfx.Arena, p, Vector3.up, 2f);
            }
        }
        public static void ExplosionDeSecuencia(Vector3 pos, float radio) { if (Activo) Vfx.Explosion(pos - Vector3.up * 0.5f, Mathf.Clamp(radio * 0.5f, 0.5f, 2.5f)); }

        // ---------- MOBA: estado de torres y Nucleo ----------
        static readonly Dictionary<int, float> proximoHumo = new Dictionary<int, float>();

        // Humo bajo la mitad de la vida; fuego bajo un cuarto.
        public static void EstructurasMoba(SimMoba sim)
        {
            if (Vfx.Apagado || !(Application.isPlaying || EnPrueba)) return;
            foreach (var u in sim.Unidades)
            {
                if (!u.EsEstructura || !u.Viva || u.Fraccion >= 0.5f) continue;
                if (proximoHumo.TryGetValue(u.Id, out var t) && sim.Tiempo < t && t - sim.Tiempo < 1f) continue;
                proximoHumo[u.Id] = sim.Tiempo + 0.25f;
                Pedidos++;
                Vfx.Humareda(P(u.Pos, u.Tipo == TipoDeUnidad.Nucleo ? 3.5f : 4.5f), u.Fraccion < 0.25f);
            }
        }

        // ---------- helicoptero artillero ----------
        static float proximoLavado, proximoTiro;

        // Anillos de polvo en el piso mientras el helicoptero vuela sobre el valle.
        public static void LavadoDeRotor(Vector3 heli)
        {
            if (Time.time < proximoLavado && proximoLavado - Time.time < 1f) return;
            proximoLavado = Time.time + 0.12f;
            if (heli.y > 40f || !Activo) return;
            Vfx.Caida(new Vector3(heli.x - 6f, 0.05f, heli.z), 2.5f);
        }

        // Trazadora y polvo donde pega (con tope de ritmo: la cadencia del arma es mas rapida que lo que se necesita ver).
        public static void Tiro(Vector3 boca, Vector3 destino)
        {
            if (Time.time < proximoTiro && proximoTiro - Time.time < 1f) return;
            proximoTiro = Time.time + 0.1f;
            if (!Activo) return;
            Vfx.Trazador(Vector3.Lerp(boca, destino, 0.1f), destino, new Color(1f, 0.75f, 0.3f, 0.7f), 0.08f);
            if (destino.y < 1.5f) Vfx.Impacto(SuperficieVfx.Tierra, destino, Vector3.up, 2.5f);
        }

        // ---------- bestiario: cada tipo de ataque avisa con su forma y color (no los del enemigo) ----------
        public readonly struct Firma
        {
            public readonly Forma Forma; public readonly Color Color; public readonly float Medida;   // angulo del cono o ancho de la linea
            public readonly bool Doble;
            public Firma(Forma f, Color c, float medida = 0f, bool doble = false) { Forma = f; Color = c; Medida = medida; Doble = doble; }
        }

        static Color C(float r, float g, float b) => new Color(r, g, b, 0.5f);

        public static Firma FirmaDeAviso(Ataque a)
        {
            switch (a)
            {
                case Ataque.Zarpa: return new Firma(Forma.Sector, C(0.95f, 0.95f, 0.9f), 80f);
                case Ataque.Mazazo: return new Firma(Forma.Disco, C(1f, 0.55f, 0.1f), 0f, true);
                case Ataque.Escupe: return new Firma(Forma.Linea, C(0.6f, 0.95f, 0.15f), 0.6f);
                case Ataque.Estalla: return new Firma(Forma.Disco, C(1f, 0.12f, 0.08f), 0f, true);
                case Ataque.Cable: return new Firma(Forma.Linea, C(0.95f, 0.25f, 0.9f), 0.3f);
                case Ataque.Rayo: return new Firma(Forma.Linea, C(0.25f, 0.9f, 1f), 0.15f);
                case Ataque.Lluvia: return new Firma(Forma.Disco, C(0.25f, 0.4f, 1f));
                case Ataque.Rocia: return new Firma(Forma.Disco, C(0.15f, 0.75f, 0.35f));
                case Ataque.Grito: return new Firma(Forma.Sector, C(1f, 0.9f, 0.2f), 70f, true);
                case Ataque.Drena: return new Firma(Forma.Sector, C(0.55f, 0.2f, 0.85f), 55f);
                case Ataque.Topetazo: return new Firma(Forma.Linea, C(0.75f, 0.45f, 0.2f), 1.4f);
                default: return new Firma(Forma.Sector, C(1f, 0.75f, 0.45f), 40f);   // Rafaga
            }
        }

        public static void AvisoDeAtaque(Ataque ataque, Vector3 desde, Vector3 blanco, float segundos, float alcance)
        {
            if (!Activo) return;
            var f = FirmaDeAviso(ataque);
            var d = blanco - desde; d.y = 0f;
            bool enElBlanco = ataque == Ataque.Lluvia || ataque == Ataque.Rocia;
            var centro = enElBlanco ? new Vector3(blanco.x, desde.y, blanco.z) : desde;
            switch (f.Forma)
            {
                case Forma.Disco:
                    float radio = ataque == Ataque.Mazazo ? alcance + 0.6f : ataque == Ataque.Estalla ? 3.5f : ataque == Ataque.Lluvia ? 2.4f : 1.8f;
                    Vfx.AvisoCircular(centro, radio, segundos, f.Color);
                    if (f.Doble) Vfx.AvisoCircular(centro, radio * 0.5f, segundos, f.Color);
                    break;
                case Forma.Sector:
                    Vfx.AvisoCono(desde, d, alcance + 0.45f, f.Medida, segundos, f.Color);
                    if (f.Doble) Vfx.AvisoCono(desde, d, alcance * 0.6f, f.Medida, segundos, f.Color);
                    break;
                default:
                    Vfx.AvisoLinea(desde, d, ataque == Ataque.Topetazo ? alcance + 1.5f : Mathf.Max(1f, d.magnitude), f.Medida, segundos, f.Color);
                    break;
            }
        }

        public static void Muerte(Vector3 pies) { if (Activo) Vfx.Caida(pies, 1.2f); }
    }
}
