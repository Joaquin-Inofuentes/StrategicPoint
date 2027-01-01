using SP.Mensajeria;
using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-31: fugas de vapor y gas, tuberias que revientan al impactarlas, antorcha de chimenea, cables con chispas y
    // lamparas que parpadean. Influencia: el vapor tapa la vista; el gas es inflamable (cuenta como aceite).
    public sealed class CB31_Vapor : EfectoDeCampo
    {
        public const float SegundosDeChorro = 3.5f, SegundosDePausa = 2f, SegundosDeRotura = 20f, SegundosSinGas = 10f;
        const float RadioDeVapor = 1.8f, RadioDeImpacto = 1.2f, RadioDeExplosion = 4f, IntervaloDeBusqueda = 0.5f;

        static readonly List<PuntoDeVapor> puntos = new List<PuntoDeVapor>(32);

        sealed class Fuente
        {
            public PuntoDeVapor Punto;
            public Light Luz;          // antorcha (propia) o lampara (del punto)
            public float Base, Reloj, Acumulado, Rota, SinGas, Fase;
            public bool Encendida;
            public int Gas;
        }

        readonly List<Fuente> fuentes = new List<Fuente>(24);
        readonly System.Random azar = new System.Random(3101);
        ParticleSystem vapor, llama, chispas;
        float hastaBuscar, reloj;

        public override string Codigo => "CB-31";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(400, 24, 70f);
        public override int Instancias => fuentes.Count;
        public int Particulas => Vivas(vapor) + Vivas(llama) + Vivas(chispas);
        public int Chorros { get { int n = 0; foreach (var f in fuentes) if (f.Encendida) n++; return n; } }

        static int Vivas(ParticleSystem ps) => ps != null ? ps.particleCount : 0;

        public static void Registrar(PuntoDeVapor p)
        {
            if (p != null && !puntos.Contains(p)) puntos.Add(p);
        }

        public static void Olvidar(PuntoDeVapor p) => puntos.Remove(p);

        protected override void AlIniciar()
        {
            hastaBuscar = reloj = 0f;
            vapor = Sistema(new RecetaDeParticulas { Nombre = "Vapor", Maximo = Tope.Particulas / 2, VidaMin = 0.9f, VidaMax = 1.8f, TamanoMin = 0.25f, TamanoMax = 0.5f, CrecimientoFinal = 3f, Textura = EmisorDeVehiculo.Disco });
            llama = Sistema(new RecetaDeParticulas { Nombre = "Antorcha", Maximo = Tope.Particulas / 3, VidaMin = 0.35f, VidaMax = 0.8f, TamanoMin = 0.35f, TamanoMax = 0.8f, CrecimientoFinal = 0.3f, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            chispas = Sistema(new RecetaDeParticulas { Nombre = "ChispasDeCable", Maximo = Tope.Particulas / 6, VidaMin = 0.3f, VidaMax = 0.7f, TamanoMin = 0.04f, TamanoMax = 0.08f, Gravedad = 1f, Aditivo = true, Estirada = true, Textura = EmisorDeVehiculo.Disco });
            Escuchar<GrenadeExplodedEvent>(e => Reventar(e.Position, RadioDeExplosion));
            Escuchar<EnvironmentHitEvent>(e => Reventar(e.Point, RadioDeImpacto));
        }

        ParticleSystem Sistema(RecetaDeParticulas receta)
        {
            receta.Bucle = true;
            receta.AlfaFinal = 0f;
            var ps = FabricaDeParticulas.Crear(Raiz, receta);
            ps.Play();
            return ps;
        }

        // Una tuberia impactada empieza a perder.
        public void Reventar(Vector3 donde, float radio)
        {
            foreach (var f in fuentes)
            {
                if (f.Punto == null || f.Punto.tipo != TipoDeVapor.Tuberia) continue;
                if ((f.Punto.transform.position - donde).sqrMagnitude > radio * radio) continue;
                if (f.Rota <= 0f) { f.Reloj = 0f; f.Encendida = false; }
                f.Rota = SegundosDeRotura;
            }
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            hastaBuscar -= dt;
            if (hastaBuscar <= 0f)
            {
                hastaBuscar = IntervaloDeBusqueda;
                Buscar();
            }
            for (int i = fuentes.Count - 1; i >= 0; i--)
            {
                var f = fuentes[i];
                if (f.Punto == null) { Cerrar(i); continue; }
                switch (f.Punto.tipo)
                {
                    case TipoDeVapor.Antorcha: Antorcha(f, dt); break;
                    case TipoDeVapor.Cable: Cable(f, dt); break;
                    case TipoDeVapor.Lampara: Parpadear(f); break;
                    case TipoDeVapor.Tuberia:
                        if (f.Rota <= 0f) break;
                        f.Rota -= dt;
                        Chorro(f, dt);
                        if (f.Rota <= 0f) { f.Encendida = false; QuitarGas(f); }
                        break;
                    default: Chorro(f, dt); break;
                }
            }
        }

        void Buscar()
        {
            for (int i = fuentes.Count - 1; i >= 0; i--)
                if (fuentes[i].Punto == null || !puntos.Contains(fuentes[i].Punto) || (fuentes[i].Rota <= 0f && !EnRango(fuentes[i].Punto.transform.position))) Cerrar(i);
            for (int i = puntos.Count - 1; i >= 0; i--)
            {
                var p = puntos[i];
                if (p == null) { puntos.RemoveAt(i); continue; }
                if (fuentes.Count >= Tope.Instancias || !EnRango(p.transform.position) || fuentes.Exists(x => x.Punto == p)) continue;
                var f = new Fuente { Punto = p, Fase = (float)azar.NextDouble() * 10f, Reloj = (float)azar.NextDouble() };
                if (p.tipo == TipoDeVapor.Lampara) { if (p.TryGetComponent<Light>(out f.Luz)) f.Base = f.Luz.intensity; }
                else if (p.tipo == TipoDeVapor.Antorcha)
                {
                    f.Luz = new GameObject("SP_LuzDeAntorcha").AddComponent<Light>();
                    f.Luz.transform.SetParent(Raiz, false);
                    f.Luz.transform.position = p.transform.position + Vector3.up;
                    f.Luz.type = LightType.Point;
                    f.Luz.color = PaletaDeCampo.Fuego;
                    f.Luz.range = 18f;
                    f.Luz.shadows = LightShadows.None;
                    f.Base = 2.6f * Intensidad;
                }
                fuentes.Add(f);
            }
        }

        void Chorro(Fuente f, float dt)
        {
            var t = f.Punto.transform;
            f.Reloj -= dt;
            if (f.Reloj <= 0f)
            {
                f.Encendida = !f.Encendida;
                f.Reloj = f.Encendida ? SegundosDeChorro : SegundosDePausa;
                if (f.Encendida)
                {
                    ContarDisparo();
                    InfluenciaDeCampo.Agregar(TipoDeInfluencia.Humo, t.position + t.forward * 1.2f, RadioDeVapor, SegundosDeChorro);
                    if (Application.isPlaying) Suena.En(SfxKind.VaporFuga, t.position, 0.4f, 0.4f);
                }
            }

            // Gas acumulado: se comporta como aceite. Si alguien lo enciende, la zona pasa a fuego y vence sola.
            if (f.Punto.gas)
            {
                var suelo = new Vector3(t.position.x, t.position.y - 0.3f, t.position.z);
                if (f.Gas == 0)
                {
                    f.SinGas -= dt;
                    if (f.SinGas <= 0f) f.Gas = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Aceite, suelo, RadioDeVapor, 0f);
                }
                else if (!InfluenciaDeCampo.Mover(f.Gas, suelo, RadioDeVapor)) { f.Gas = 0; f.SinGas = SegundosSinGas; }
            }

            if (!f.Encendida) return;
            f.Acumulado += dt * 22f * Intensidad;
            while (f.Acumulado >= 1f)
            {
                f.Acumulado -= 1f;
                var v = t.forward * Entre(2f, 3.8f) + new Vector3(Entre(-0.3f, 0.3f), Entre(0f, 0.5f), Entre(-0.3f, 0.3f));
                // Gris sucio: nada que parezca nieve.
                Emitir(vapor, t.position, v, new Color(0.45f, 0.46f, 0.47f, 0.3f));
            }
        }

        void Antorcha(Fuente f, float dt)
        {
            var p = f.Punto.transform.position;
            float ruido = Mathf.PerlinNoise(reloj * 7f, f.Fase);
            if (f.Luz != null) f.Luz.intensity = f.Base * (0.7f + 0.6f * ruido);
            f.Encendida = true;
            f.Acumulado += dt * (18f + ruido * 20f) * Intensidad;
            while (f.Acumulado >= 1f)
            {
                f.Acumulado -= 1f;
                var color = azar.Next(3) == 0 ? new Color(1f, 0.75f, 0.25f, 0.9f) : new Color(0.95f, 0.4f, 0.08f, 0.8f);
                Emitir(llama, p, new Vector3(Entre(-0.3f, 0.3f), Entre(1.8f, 4f), Entre(-0.3f, 0.3f)) + Contexto.Viento * 0.4f, color);
            }
        }

        void Cable(Fuente f, float dt)
        {
            f.Reloj -= dt;
            if (f.Reloj > 0f) return;
            f.Reloj = Entre(1.5f, 4f);
            ContarDisparo();
            var p = f.Punto.transform.position;
            for (int i = 0; i < 12; i++)
                Emitir(chispas, p, new Vector3(Entre(-2f, 2f), Entre(-0.5f, 2.5f), Entre(-2f, 2f)), new Color(1f, 0.8f, 0.45f));
            Suena.Golpe(SfxKind.ChispasDeRoce, p, 0.3f);
        }

        void Parpadear(Fuente f)
        {
            if (f.Luz == null) return;
            float a = Mathf.PerlinNoise(reloj * 9f, f.Fase);
            bool corte = Mathf.PerlinNoise(reloj * 0.7f, f.Fase + 3f) > 0.68f && a < 0.5f;
            f.Luz.intensity = f.Base * (corte ? 0.1f : 0.85f + 0.3f * a);
        }

        void Emitir(ParticleSystem ps, Vector3 punto, Vector3 velocidad, Color color)
        {
            if (Particulas >= Tope.Particulas || PresupuestoDeEfectos.Conceder(1) == 0) return;
            ps.Emit(new ParticleSystem.EmitParams { position = punto, velocity = velocidad, startColor = color }, 1);
        }

        float Entre(float a, float b) => a + (b - a) * (float)azar.NextDouble();

        void QuitarGas(Fuente f)
        {
            if (f.Gas != 0) InfluenciaDeCampo.Quitar(f.Gas);
            f.Gas = 0;
        }

        void Cerrar(int i)
        {
            var f = fuentes[i];
            QuitarGas(f);
            if (f.Luz != null && f.Punto != null && f.Punto.tipo == TipoDeVapor.Lampara) f.Luz.intensity = f.Base;
            else if (f.Luz != null && (f.Punto == null || f.Punto.tipo == TipoDeVapor.Antorcha)) Destruir(f.Luz.gameObject);
            fuentes.RemoveAt(i);
        }

        protected override void AlApagar()
        {
            for (int i = fuentes.Count - 1; i >= 0; i--) Cerrar(i);
            Olvidar(vapor);
            Olvidar(llama);
            Olvidar(chispas);
        }

        static void Olvidar(ParticleSystem ps)
        {
            if (ps != null) PresupuestoDeEfectos.Olvidar(ps);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => puntos.Clear();
    }
}
