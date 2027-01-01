using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    [FamiliaVida("veneno", "zombis")]
    public sealed class FamiliaVeneno : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaVeneno.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            26 => new MordidaVenenosa(),
            27 => new Esporada(),
            28 => new PuasSangrantes(),
            29 => new Camada(),
            _ => new AuraRadiactiva()
        };
    }

    // 26: se agazapa y salta al punto donde estabas; la mordida deja veneno acumulable 20 s. Un paso al costado la esquiva.
    public sealed class MordidaVenenosa : AtaqueZombi
    {
        static readonly Color Toxina = new Color(0.78f, 0.22f, 0.95f);
        const float Vuelo = 0.35f;
        Vector3 desde, hasta, punto;
        float k;
        bool saltando;

        public override float Alcance => 4.5f;
        public override float Distancia => 3.5f;
        public override float Aviso => 0.85f;
        public override float Enfriamiento => 3.5f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), 1.1f, Aviso, Toxina);

        public override void Iniciar(Vector3 blanco)
        {
            punto = Suelo(blanco); desde = Pos;
            var d = Plano(punto - desde);
            hasta = desde + d.normalized * Mathf.Max(0f, d.magnitude - 0.8f);
            k = 0f; saltando = true;
        }

        public override bool Mover(float dt, SupervivienteZombi blanco)
        {
            if (!saltando) return false;
            k = Mathf.Min(1f, k + dt / Vuelo);
            var p = Vector3.Lerp(desde, hasta, k);
            if (NavMesh.SamplePosition(p, out var h, 0.6f, NavMesh.AllAreas)) p = h.position;
            if (Vision.Libre(Pos + Vector3.up * 0.5f, p + Vector3.up * 0.5f)) T.position = p;
            Yo.AlturaExtra = Mathf.Sin(k * Mathf.PI) * 0.55f;
            if (k < 1f) return true;
            saltando = false; Yo.AlturaExtra = 0f;
            // Muerde donde apunto el salto: quien se corrio no recibe nada.
            Zona(new Zona { Pos = punto, Radio = 1.1f, Dano = Dano, Estado = EstadoV.Veneno, EstadoSegundos = 20f, EstadoMag = 1.5f, Aspecto = Aspecto.Nada });
            Zona(new Zona { Pos = punto, Radio = 0.9f, Vida = 0.8f, Color = Toxina });
            return true;
        }

        void Parar() { saltando = false; if (Yo != null) Yo.AlturaExtra = 0f; }
        public override void AlMorir() => Parar();
        public override void Reiniciar() => Parar();
    }

    // 27: suelta una nube de esporas que deriva. Infecta: quien muere infectado deja un brote que se levanta y muerde.
    public sealed class Esporada : AtaqueZombi
    {
        static readonly Color Ocre = new Color(0.92f, 0.66f, 0.18f);

        public override float Alcance => 9f;
        public override float Distancia => 6.5f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 14f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Suelo(blanco), 3.2f, Aviso, Ocre);

        public override void Iniciar(Vector3 blanco)
        {
            EstadosDeVictima.AlLevantarseInfectado ??= Brotar;
            var dir = Plano(blanco - Pos).normalized;
            Zona(new Zona
            {
                Pos = Suelo(blanco) - dir * 1.5f, Velocidad = dir * 0.35f, Radio = 3.2f, Vida = 9f, Aspecto = Aspecto.Nube, Color = Ocre,
                Estado = EstadoV.Infectado, EstadoSegundos = 4f, DanoPorSegundo = Dano
            });
        }

        // El caido infectado vuelve como un brote: se arrastra hacia el vivo mas cercano y muerde; se rompe a tiros.
        static void Brotar(Vector3 donde)
        {
            var o = ObjetoPlaga.Crear(new Vector3(donde.x, CampoDeEfectos.Piso, donde.z), 80, 0.35f, MallaProcedural.Cupula(0.42f, 12, 3), Ocre, 14f, 0);
            var m = o.Modelo_;
            var tallo = KitDeEnemigo.Material("plaga_hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);
            KitDeEnemigo.Pieza(m, "tallo", MallaProcedural.TroncoDeCono(0.18f, 0.12f, 0.5f, 8), tallo, new Vector3(0f, 0.25f, 0f));
            for (int i = 0; i < 5; i++)
                KitDeEnemigo.Pieza(m, "raiz", MallaProcedural.TroncoDeCono(0.07f, 0.01f, 0.45f, 5), tallo, Quaternion.Euler(0f, i * 72f, 0f) * new Vector3(0f, 0.08f, 0.28f), new Vector3(70f, i * 72f, 0f));
            float proxima = 1.5f;
            o.AlPasarObjeto = (yo, objetivos) =>
            {
                SupervivienteZombi cerca = null; float md = 10f;
                for (int i = 0; i < objetivos.Count; i++)
                {
                    var v = objetivos[i];
                    if (v == null || !v.Salud.IsAlive) continue;
                    float d = DistPlana(v.transform.position, yo.transform.position);
                    if (d < md) { md = d; cerca = v; }
                }
                yo.Velocidad_ = Vector3.zero;
                if (cerca == null) return;
                if (md > 0.9f) yo.Velocidad_ = Plano(cerca.transform.position - yo.transform.position).normalized * 1.8f;
                else if (yo.Reloj_ >= proxima) { proxima = yo.Reloj_ + 1f; EstadosDeVictima.Danar(cerca, 6, yo.Autor); }
            };
        }
    }

    // 28: tres puas rectas en abanico, adelantando el tiro. Sangrado: corriendo duele mucho, quieto casi nada.
    public sealed class PuasSangrantes : AtaqueZombi
    {
        const float Rapidez = 20f;
        static readonly Color Hueso = new Color(0.9f, 0.82f, 0.95f);
        SupervivienteZombi mira;
        Vector3 previa, marcha;

        public override float Alcance => 12f;
        public override float Distancia => 8f;
        public override float Enfriamiento => 5f;
        public override bool SigueApuntando => true;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCono(Pos, Plano(blanco - Pos).normalized, Alcance, 20f, Aviso, new Color(0.78f, 0.22f, 0.95f));

        public override void Paso(float dt)
        {
            if (dt <= 0f) return;
            var v = MasCercano(Pos, 20f);
            if (v == null) { mira = null; marcha = Vector3.zero; return; }
            var p = v.transform.position;
            marcha = v == mira ? Vector3.ClampMagnitude(Plano(p - previa) / dt, 7f) : Vector3.zero;
            mira = v; previa = p;
        }

        public override void Iniciar(Vector3 blanco)
        {
            var desde = Boca;
            var meta = blanco;
            meta += marcha * (Vector3.Distance(desde, blanco) / Rapidez);
            for (int i = -1; i <= 1; i++)
            {
                var vel = Quaternion.Euler(0f, i * 9f, 0f) * (meta - desde).normalized * Rapidez;
                CampoDeEfectos.Lanzar(new Tiro
                {
                    Pos = desde, Vel = vel, Autor = Autor, Radio = 0.85f, Vida = Alcance * 1.3f / Rapidez,
                    AlChocar = (t, v) => { if (v == null) return; Danar(v, Dano); Poner(v, EstadoV.Sangrado, 8f, 3f); }
                }, CuerpoPlaga.Caja(0.07f, 0.07f, 0.7f), Hueso);
            }
        }

        public override void Reiniciar() { mira = null; marcha = Vector3.zero; }
    }

    // 29: suelta cuatro larvas que saltan hacia su presa y se le prenden; comen hasta que se las sacude (empujar).
    public sealed class Camada : AtaqueZombi
    {
        static readonly Color Carne = new Color(0.95f, 0.45f, 0.55f);

        public override float Alcance => 9f;
        public override float Distancia => 6f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 10f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoLinea(Pos, Plano(blanco - Pos).normalized, Plano(blanco - Pos).magnitude, 1.2f, Aviso, Carne);

        public override void Iniciar(Vector3 blanco)
        {
            var presa = MasCercano(blanco, 2f) ?? MasCercano(Pos, Alcance);
            if (presa == null) return;
            var costado = Vector3.Cross(Vector3.up, Frente);
            for (int i = 0; i < 4; i++) Soltar(Suelo(Pos + Frente * 0.4f + costado * ((i - 1.5f) * 0.55f)), presa, i);
        }

        void Soltar(Vector3 donde, SupervivienteZombi presa, int n)
        {
            var o = ObjetoPlaga.Crear(donde, 20, 0.16f, CuerpoPlaga.Esfera(0.15f), Carne, 6f, Autor);
            var m = o.Modelo_;
            var lomo = KitDeEnemigo.Material("plaga_larva", new Color(0.95f, 0.5f, 0.55f), 0.6f);
            for (int i = 1; i <= 3; i++)
                KitDeEnemigo.Pieza(m, "anillo", CuerpoPlaga.Esfera(0.14f - 0.025f * i), lomo, new Vector3(0f, 0.15f - 0.02f * i, -0.15f * i));
            float rapidez = 3.8f + 0.35f * n;
            o.AlPasarObjeto = (yo, objetivos) =>
            {
                if (presa == null || !presa.Salud.IsAlive) { yo.Terminar(); return; }
                var p = yo.transform.position;
                var d = Plano(presa.transform.position - p);
                if (d.magnitude < 0.55f)
                {
                    Danar(presa, 3);
                    Poner(presa, EstadoV.Parasitos, 14f, Dano);
                    yo.Terminar();
                    return;
                }
                yo.Velocidad_ = d.normalized * rapidez;
                yo.transform.rotation = Quaternion.LookRotation(d);
                m.localPosition = Vector3.up * (Mathf.Abs(Mathf.Sin(yo.Reloj_ * 9f + n * 0.7f)) * 0.3f);
            };
        }
    }

    // 30: enciende el nucleo: un aura que lo sigue y va comiendo la vida maxima cuanto mas tiempo se esta cerca.
    public sealed class AuraRadiactiva : AtaqueZombi
    {
        static readonly Color Isotopo = new Color(0.72f, 1f, 0.16f);
        const float Radio = 4.5f;
        readonly Dictionary<SupervivienteZombi, float> expuesto = new Dictionary<SupervivienteZombi, float>();
        Zona aura;

        public override float Alcance => 4f;
        public override float Distancia => 2.8f;
        public override float Aviso => 1.2f;
        public override float Enfriamiento => 6f;

        public override void AlAvisar(Vector3 blanco) => SP.Mensajeria.Dibuja.Zona.AvisoCircular(Pos, Radio, Aviso, Isotopo);

        public override void Iniciar(Vector3 blanco)
        {
            Apagar();
            expuesto.Clear();
            aura = Zona(new Zona { Pos = Pos, Radio = Radio, Vida = 9f, Sigue = T, Aspecto = Aspecto.Onda, Color = Isotopo });
            var pulsos = new Transform[3];
            if (aura.Dibujo != null)
            {
                var mat = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(Isotopo), Isotopo * 0.55f, 0.7f, 0f, Isotopo * 1.4f);
                for (int i = 0; i < pulsos.Length; i++)
                {
                    pulsos[i] = KitDeEnemigo.Nodo(aura.Dibujo.transform, "Pulso", new Vector3(0f, 0.1f, 0f));
                    KitDeEnemigo.Pieza(pulsos[i], "a", MallaProcedural.Anillo(1f, 0.05f, 28), mat, Vector3.zero);
                }
            }
            aura.AlPasar = (z, dt, objetivos) =>
            {
                for (int i = 0; i < pulsos.Length; i++)
                {
                    if (pulsos[i] == null) continue;
                    float k = Mathf.Repeat(z.Reloj * 0.7f + i / 3f, 1f);
                    pulsos[i].localScale = new Vector3(k * Radio, 1f, k * Radio);
                    pulsos[i].localPosition = new Vector3(0f, 0.1f + k * 0.9f, 0f);
                }
                for (int i = 0; i < objetivos.Count; i++)
                {
                    var v = objetivos[i];
                    if (v == null || !v.Salud.IsAlive || !z.Contiene(v.transform.position)) continue;
                    expuesto.TryGetValue(v, out var s);
                    expuesto[v] = s += dt;
                    // Dano = puntos porcentuales de vida maxima por segundo; tope 50 %.
                    Poner(v, EstadoV.VidaReducida, 4f, Mathf.Min(0.5f, 0.08f + s * Dano * 0.01f));
                }
            };
        }

        void Apagar() { if (aura != null) aura.Terminada = true; aura = null; }
        public override void AlMorir() => Apagar();
        public override void Reiniciar() { Apagar(); expuesto.Clear(); }
    }
}
