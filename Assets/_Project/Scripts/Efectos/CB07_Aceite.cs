using System.Collections.Generic;
using SP.Core;
using SP.Vehicles;
using UnityEngine;

namespace SP.Efectos
{
    // CB-07: aceite y combustible (P2.14). Bajo 50 % de vida el vehiculo gotea; al destruirse deja un charco inflamable
    // que se enciende con fuego o explosion y pasa a ser zona de fuego.
    public sealed class CB07_Aceite : EfectoDeCampo
    {
        public const float FraccionDeGoteo = 0.5f, VidaDelCharco = 60f, SegundosDeFuego = 8f;
        const float SegundosDeDesvanecido = 5f;

        public override string Codigo => "CB-07";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(120, 120, 60f);
        public override int Instancias => (gotas != null ? gotas.Activos + manchas.Activos : 0) + charcos.Count;
        public int Charcos => charcos.Count;
        public int Encendidos
        {
            get
            {
                int n = 0;
                foreach (var c in charcos) if (c.Fuego > 0f) n++;
                return n;
            }
        }

        sealed class Charco
        {
            public Vector3 Centro;
            public Vehicle Dueno;
            public float Radio, Resta, Fuego, Llamas;
            public int Zona;
        }

        struct Goteo
        {
            public Vector3 Ultimo;
            public float Espera;
        }

        readonly List<Charco> charcos = new List<Charco>(16);
        readonly Dictionary<Vehicle, Goteo> goteos = new Dictionary<Vehicle, Goteo>();
        readonly System.Random azar = new System.Random(701);
        SelloDeSuelo gotas, manchas;
        EmisorDeVehiculo llamas, humo;

        // Una explosion en 'punto' (radio 'radio'). 'origen' no enciende su propio charco (sus estallidos secundarios).
        public static void Encender(Vector3 punto, float radio, Vehicle origen = null) =>
            DirectorDeEfectos.Efecto<CB07_Aceite>()?.PrenderEnZona(punto, radio, origen);

        protected override void AlIniciar()
        {
            gotas = Propio(new SelloDeSuelo(Raiz, Tope.Instancias, EmisorDeVehiculo.Disco, "GotaDeAceite"));
            manchas = Propio(new SelloDeSuelo(Raiz, 48, EmisorDeVehiculo.Disco, "CharcoDeAceite"));
            llamas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "LlamasDeAceite", Maximo = 90, VidaMin = 0.35f, VidaMax = 0.8f, TamanoMin = 0.4f, TamanoMax = 0.8f, CrecimientoFinal = 0.3f, Color = PaletaDeCampo.Fuego, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            humo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HumoDeAceite", Maximo = 30, VidaMin = 1.5f, VidaMax = 2.5f, TamanoMin = 0.6f, TamanoMax = 1f, CrecimientoFinal = 2.4f, Color = new Color(0.12f, 0.11f, 0.11f, 0.55f), Textura = EmisorDeVehiculo.Disco });
            Escuchar<VehicleDestroyedEvent>(AlDestruirse);
            Escuchar<GrenadeExplodedEvent>(e => PrenderEnZona(e.Position, 5f, null));
        }

        void AlDestruirse(VehicleDestroyedEvent e)
        {
            var v = e.Vehicle;
            if (v == null) return;
            goteos.Remove(v);
            // La explosion del vehiculo enciende los charcos ajenos que tenga cerca.
            PrenderEnZona(v.transform.position, 6f, v);
            var p = v.transform.position;
            if (!EnRango(p) || !PisoReal.Altura(p, out var y, out var normal, 1.5f, 12f)) return;
            var centro = new Vector3(p.x, y, p.z);
            float radio = Entre(1.8f, 2.4f);
            if (charcos.Count >= 16) Cerrar(0);
            charcos.Add(new Charco
            {
                Centro = centro, Dueno = v, Radio = radio, Resta = VidaDelCharco,
                Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Aceite, centro, radio, VidaDelCharco)
            });
            // Mancha oscura, un lobulo desparejo y un brillo chico corrido: lee como liquido y no como sombra.
            float giro = Entre(0f, 360f);
            // El desvanecido va dentro de los 60 s del charco (no despues).
            const float vidaDeMancha = VidaDelCharco - SegundosDeDesvanecido;
            manchas.Poner(centro, normal, radio * 2f, radio * 1.6f, giro, Alfa(PaletaDeCampo.Aceite, 0.92f), vidaDeMancha, SegundosDeDesvanecido);
            manchas.Poner(centro + new Vector3(Entre(-1f, 1f), 0.002f, Entre(-1f, 1f)), normal, radio * 1.1f, radio * 1.4f, giro + 70f, Alfa(PaletaDeCampo.Aceite, 0.85f), vidaDeMancha, SegundosDeDesvanecido);
            manchas.Poner(centro + new Vector3(radio * 0.25f, 0.006f, radio * 0.2f), normal, radio * 0.7f, radio * 0.25f, giro + 30f, new Color(0.35f, 0.4f, 0.55f, 0.35f), vidaDeMancha, SegundosDeDesvanecido);
            ContarDisparo();
        }

        void PrenderEnZona(Vector3 punto, float radio, Vehicle origen)
        {
            foreach (var c in charcos)
            {
                if (origen != null && c.Dueno == origen) continue;
                float alcance = radio + c.Radio;
                if ((c.Centro - punto).sqrMagnitude <= alcance * alcance) Prender(c);
            }
        }

        void Prender(Charco c)
        {
            if (c.Fuego > 0f) return;
            c.Fuego = SegundosDeFuego;
            c.Resta = SegundosDeFuego;
            InfluenciaDeCampo.Quitar(c.Zona);
            c.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, c.Centro + Vector3.up * 0.5f, c.Radio, SegundosDeFuego);
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            gotas.Tick(dt);
            manchas.Tick(dt);
            Gotear(dt);
            for (int i = charcos.Count - 1; i >= 0; i--)
            {
                var c = charcos[i];
                c.Resta -= dt;
                if (c.Resta <= 0f) { Cerrar(i); continue; }
                if (c.Fuego <= 0f)
                {
                    if (TocaFuego(c)) Prender(c);
                    continue;
                }
                c.Fuego = c.Resta;
                c.Llamas += dt * 16f * c.Radio * Intensidad;
                while (c.Llamas >= 1f)
                {
                    c.Llamas -= 1f;
                    float ang = Entre(0f, Mathf.PI * 2f), r = c.Radio * Mathf.Sqrt(Entre(0f, 1f));
                    var p = c.Centro + new Vector3(Mathf.Cos(ang) * r, 0.2f, Mathf.Sin(ang) * r);
                    llamas.Emitir(p, new Vector3(0f, Entre(0.8f, 1.8f), 0f), 1);
                    if (azar.Next(8) == 0) humo.Emitir(p + Vector3.up, Contexto.Viento * 0.6f + Vector3.up * 1.4f, 1);
                }
            }
        }

        static bool TocaFuego(Charco c)
        {
            var p = c.Centro + Vector3.up * 0.3f;
            const TipoDeInfluencia fuego = TipoDeInfluencia.Fuego;
            return InfluenciaDeCampo.Consultar(fuego, p)
                || InfluenciaDeCampo.Consultar(fuego, p + Vector3.right * c.Radio) || InfluenciaDeCampo.Consultar(fuego, p + Vector3.left * c.Radio)
                || InfluenciaDeCampo.Consultar(fuego, p + Vector3.forward * c.Radio) || InfluenciaDeCampo.Consultar(fuego, p + Vector3.back * c.Radio);
        }

        void Gotear(float dt)
        {
            var todos = Vehicle.Todos;
            for (int i = 0; i < todos.Count; i++)
            {
                var v = todos[i];
                if (v == null || v.IsDestroyed || !v.Health.IsAlive) continue;
                if (v.Health.Current >= v.Health.MaxHealth * FraccionDeGoteo || !EnRango(v.transform.position)) continue;
                goteos.TryGetValue(v, out var g);
                g.Espera -= dt;
                if (g.Espera <= 0f)
                {
                    var p = v.transform.position;
                    // Andando, una gota cada medio segundo; parado, cada dos (se junta abajo del casco).
                    bool anda = (p - g.Ultimo).sqrMagnitude > 0.25f;
                    g.Espera = anda ? 0.5f : 2f;
                    g.Ultimo = p;
                    var gota = p + new Vector3(Entre(-0.5f, 0.5f), 0f, Entre(-0.5f, 0.5f));
                    float ancho = Entre(0.18f, 0.45f);
                    if (gotas.PonerEnElPiso(gota, ancho, ancho * Entre(1f, 1.5f), Entre(0f, 360f), Alfa(PaletaDeCampo.Aceite, 0.85f), 40f, 5f)) ContarDisparo();
                }
                goteos[v] = g;
            }
        }

        void Cerrar(int i)
        {
            InfluenciaDeCampo.Quitar(charcos[i].Zona);
            charcos.RemoveAt(i);
        }

        protected override void AlApagar()
        {
            while (charcos.Count > 0) Cerrar(charcos.Count - 1);
            goteos.Clear();
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        static Color Alfa(Color c, float a) { c.a = a; return c; }
    }
}
