using SP.Mensajeria;
using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-14: municion en cadena (P2.8). Tras destruirse un vehiculo, 6 s de estallidos secundarios y trazadoras sueltas,
    // con zona de peligro (la IA se aleja) y dano leve a quien este encima de cada estallido.
    public sealed class CB14_MunicionEnCadena : EfectoDeCampo
    {
        public const float Segundos = 6f, RadioDePeligro = 6f, RadioDeEstallido = 2.5f;
        public const int Dano = 4;

        public override string Codigo => "CB-14";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 120f);
        public override int Instancias => cadenas.Count;
        public int Estallidos { get; private set; }

        sealed class Cadena
        {
            public Vector3 Punto;
            public Vehicles.Vehicle Vehiculo;
            public float Resta, Proximo;
            public int Zona;
        }

        readonly List<Cadena> cadenas = new List<Cadena>(8);
        readonly System.Random azar = new System.Random(1401);
        EmisorDeVehiculo fogonazos, chispas, trazas, humo;

        protected override void AlIniciar()
        {
            fogonazos = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Estallido", Maximo = 40, VidaMin = 0.12f, VidaMax = 0.28f, TamanoMin = 0.9f, TamanoMax = 1.8f, CrecimientoFinal = 1.6f, Color = PaletaDeCampo.Fuego, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            chispas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ChispasDeMunicion", Maximo = 150, VidaMin = 0.3f, VidaMax = 0.8f, TamanoMin = 0.05f, TamanoMax = 0.11f, Color = new Color(1f, 0.78f, 0.35f), Aditivo = true, Estirada = true, Gravedad = 1f });
            trazas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "TrazadorasSueltas", Maximo = 40, VidaMin = 0.8f, VidaMax = 1.6f, TamanoMin = 0.14f, TamanoMax = 0.2f, Color = PaletaDeCampo.Objetivo, Aditivo = true, Estirada = true, Gravedad = 0.7f, AlfaFinal = 0.3f });
            humo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HumoDeEstallido", Maximo = 70, VidaMin = 0.9f, VidaMax = 1.6f, TamanoMin = 0.8f, TamanoMax = 1.3f, CrecimientoFinal = 2f, Color = new Color(0.22f, 0.22f, 0.23f, 0.5f), Textura = EmisorDeVehiculo.Disco });
            Escuchar<VehicleDestroyedEvent>(AlDestruirse);
        }

        void AlDestruirse(VehicleDestroyedEvent e)
        {
            var v = e.Vehicle;
            if (v == null || !EnRango(v.transform.position)) return;
            if (cadenas.Count >= Tope.Instancias) Cerrar(0);
            var punto = v.transform.position + Vector3.up;
            // El primer estallido llega despues de la agonia del vehiculo (la explosion final ya tiene su propio efecto).
            cadenas.Add(new Cadena
            {
                Punto = punto, Vehiculo = v, Resta = Segundos, Proximo = Entre(0.4f, 1.2f),
                Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Peligro, punto, RadioDePeligro, Segundos)
            });
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            for (int i = cadenas.Count - 1; i >= 0; i--)
            {
                var c = cadenas[i];
                c.Resta -= dt;
                if (c.Vehiculo != null) c.Punto = c.Vehiculo.transform.position + Vector3.up;
                if (c.Resta <= 0f) { Cerrar(i); continue; }
                c.Proximo -= dt;
                if (c.Proximo > 0f) continue;
                c.Proximo = Entre(0.3f, 1.1f);
                Estallar(c);
            }
        }

        void Estallar(Cadena c)
        {
            var p = c.Punto + new Vector3(Entre(-1.8f, 1.8f), Entre(-0.3f, 0.8f), Entre(-2.2f, 2.2f));
            Estallidos++;
            fogonazos.Emitir(p, Vector3.zero, 2);
            for (int i = 0; i < 12; i++) chispas.Emitir(p, new Vector3(Entre(-5f, 5f), Entre(1f, 7f), Entre(-5f, 5f)), 1);
            for (int i = azar.Next(1, 4); i > 0; i--) trazas.Emitir(p, new Vector3(Entre(-6f, 6f), Entre(9f, 18f), Entre(-6f, 6f)), 1);
            humo.Emitir(p, Contexto.Viento * 0.5f + Vector3.up * 1.2f, 3);
            if (Application.isPlaying) Suena.En(SfxKind.Explosion, p, 0.35f, 0.5f);
            Suena.Golpe(SfxKind.MunicionEstalla, p, 0.6f);
            CB07_Aceite.Encender(p, RadioDeEstallido, c.Vehiculo);
            Herir(p);
        }

        static void Herir(Vector3 p)
        {
            if (!InfluenciaDeCampo.Activa) return;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || !s.gameObject.activeInHierarchy || !s.Health.IsAlive) continue;
                if ((s.transform.position - p).sqrMagnitude <= RadioDeEstallido * RadioDeEstallido) s.Health.TakeDamage(Dano, -1);
            }
        }

        void Cerrar(int i)
        {
            InfluenciaDeCampo.Quitar(cadenas[i].Zona);
            cadenas.RemoveAt(i);
        }

        protected override void AlApagar()
        {
            while (cadenas.Count > 0) Cerrar(cadenas.Count - 1);
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
