using SP.Mensajeria;
using System.Collections.Generic;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-17: cono de rebufo, estela en espiral y brillo del motor. El rebufo delata al tirador 3 s: zona de luz (+40 %
    // de deteccion), ruido que atrae y marca en el suelo del color de su bando. P3.7.
    public sealed class CB17_EstelaDeCohete : EfectoDeCampo
    {
        public const float SegundosDeMarca = 3f, RadioDeMarca = 3f, RadioDeRuido = 35f;

        public override string Codigo => "CB-17";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(400, 12, 150f);
        public override int Instancias => (vuelos != null ? vuelos.Count : 0) + (marcas != null ? marcas.Activos : 0);

        // Cada cohete sale distinto: giro, paso y grosor de la espiral.
        struct Vuelo
        {
            public Vector3 Punto;
            public float Fase, Sentido, Radio, Paso, Resto;
        }

        sealed class Marca
        {
            public CB24_Anillo Anillo;
            public Vector3 Centro;
            public Color Color;
            public float Resta;
        }

        Dictionary<int, Vuelo> vuelos = new Dictionary<int, Vuelo>(), otros = new Dictionary<int, Vuelo>();
        readonly System.Random azar = new System.Random(1701);
        PoolDeCampo<Marca> marcas;
        EmisorDeVehiculo rebufo, estela, motor;

        protected override void AlIniciar()
        {
            rebufo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Rebufo", Maximo = 110, VidaMin = 0.25f, VidaMax = 0.9f, TamanoMin = 0.35f, TamanoMax = 0.9f, CrecimientoFinal = 2.4f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            estela = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "EstelaDeCohete", Maximo = 240, VidaMin = 0.9f, VidaMax = 1.8f, TamanoMin = 0.22f, TamanoMax = 0.4f, CrecimientoFinal = 2.6f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            motor = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "MotorDeCohete", Maximo = 50, VidaMin = 0.05f, VidaMax = 0.1f, TamanoMin = 0.5f, TamanoMax = 1f, Color = PaletaDeCampo.Fuego, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            marcas = new PoolDeCampo<Marca>(Tope.Instancias,
                () => new Marca { Anillo = CB24_Anillo.Crear(Raiz) },
                m => m.Anillo.Mostrar(true),
                m => m.Anillo.Mostrar(false));
        }

        protected override void AlApagar()
        {
            marcas?.Vaciar();
            vuelos.Clear();
            otros.Clear();
        }

        // Un cohete es un proyectil explosivo lento (el obus del tanque vuela al doble de la velocidad base).
        static bool EsCohete(Projectile p) =>
            p.RadioDeExplosion > 0f && p.Velocity.sqrMagnitude < Projectile.VelocidadBase * Projectile.VelocidadBase * 0.56f;

        protected override void AlTick(float dt)
        {
            var balas = Projectile.ActiveInstances;
            otros.Clear();
            for (int i = 0; i < balas.Count; i++)
            {
                var p = balas[i];
                if (p == null || !EsCohete(p)) continue;
                var pos = p.transform.position;
                var dir = p.Velocity.normalized;
                if (!vuelos.TryGetValue(p.InstanciaId, out var v))
                {
                    var boca = pos - p.Velocity * dt;
                    if (!EnRango(boca)) continue;
                    Lanzamiento(boca, dir, p.BandoDelDueno);
                    v = NuevoVuelo(boca);
                }
                Seguir(ref v, pos, dir);
                otros[p.InstanciaId] = v;
            }
            var cambio = vuelos; vuelos = otros; otros = cambio;

            var marca = marcas.Primero();
            while (marca != null)
            {
                var siguiente = marcas.Siguiente(marca);
                marca.Resta -= dt;
                if (marca.Resta <= 0f) marcas.Devolver(marca);
                else
                {
                    // Late tres veces mientras se apaga.
                    float k = marca.Resta / SegundosDeMarca, pulso = 1f - Mathf.Repeat(marca.Resta * 1.5f, 1f) * 0.4f;
                    var c = marca.Color; c.a = 0.75f * k;
                    marca.Anillo.Poner(marca.Centro, RadioDeMarca * pulso, c, 0.12f);
                }
                marca = siguiente;
            }
        }

        Vuelo NuevoVuelo(Vector3 boca) => new Vuelo
        {
            Punto = boca, Fase = Entre(0f, 6.28f), Sentido = azar.Next(2) == 0 ? -1f : 1f,
            Radio = Entre(0.12f, 0.45f), Paso = Entre(1.2f, 2.8f)
        };

        // Rebufo en la boca del lanzador y delacion del tirador.
        public void Lanzamiento(Vector3 boca, Vector3 direccion, TeamId bando)
        {
            var atras = -direccion.normalized;
            int n = Mathf.RoundToInt(Entre(28f, 44f) * Intensidad);
            float apertura = Entre(0.2f, 0.45f);
            for (int i = 0; i < n; i++)
            {
                var v = (atras + Azar() * apertura).normalized * Entre(4f, 14f);
                float g = Entre(0.35f, 0.65f);
                rebufo.Emitir(boca + atras * 0.6f, v, 1, i < 8 ? new Color(1f, 0.6f, 0.2f, 0.8f) : new Color(g, g * 0.95f, g * 0.88f, 0.5f));
            }
            if (!PisoReal.Altura(boca, out var y, out _, 0.5f, 6f)) y = boca.y - 1.3f;
            var piso = new Vector3(boca.x, y, boca.z);
            var polvo = PaletaDeCampo.Polvo; polvo.a = 0.45f;
            for (int i = 0; i < 14; i++)
            {
                float a = i / 14f * Mathf.PI * 2f;
                rebufo.Emitir(piso + Vector3.up * 0.15f, new Vector3(Mathf.Cos(a), 0.15f, Mathf.Sin(a)) * Entre(2f, 4f) + atras * 3f, 1, polvo);
            }

            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Luz, piso + Vector3.up, RadioDeMarca, SegundosDeMarca);
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Ruido, piso, RadioDeRuido, 1f);
            var marca = marcas.Pedir();
            if (marca != null)
            {
                marca.Centro = piso + Vector3.up * 0.06f;
                marca.Color = bando == TeamId.Enemy ? PaletaDeCampo.Enemigo : PaletaDeCampo.Aliado;
                marca.Resta = SegundosDeMarca;
                marca.Anillo.Poner(marca.Centro, RadioDeMarca, marca.Color, 0.12f);
            }
            Suena.En(SfxKind.CanonCola, boca, 0.5f, 0.6f);
            ContarDisparo();
        }

        void Seguir(ref Vuelo v, Vector3 pos, Vector3 dir)
        {
            motor.Emitir(pos - dir * 0.3f, Vector3.zero, 1);
            var tramo = pos - v.Punto;
            float largo = tramo.magnitude;
            if (largo < 0.001f) return;
            var lado = Vector3.Cross(dir, Vector3.up);
            if (lado.sqrMagnitude < 0.01f) lado = Vector3.right;
            lado.Normalize();
            var alto = Vector3.Cross(lado, dir);
            float cada = 0.45f / Mathf.Max(0.3f, Intensidad);
            float d = cada - v.Resto;
            for (int k = 0; d <= largo && k < 24; d += cada, k++)
            {
                v.Fase += v.Sentido * cada * v.Paso * 2f;
                var radial = lado * Mathf.Cos(v.Fase) + alto * Mathf.Sin(v.Fase);
                float g = Entre(0.5f, 0.7f);
                estela.Emitir(v.Punto + tramo * (d / largo) + radial * v.Radio, radial * 0.4f + Contexto.Viento * 0.4f, 1, new Color(g, g, g * 0.97f, 0.55f));
            }
            v.Resto = (v.Resto + largo) % cada;
            v.Punto = pos;
        }

        Vector3 Azar() => new Vector3(Entre(-1f, 1f), Entre(-0.6f, 1f), Entre(-1f, 1f));
        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
