using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using UnityEngine;

namespace SP.Efectos
{
    // CB-05: pisadas alternadas sobre barro, tierra, arena, sangre (CB-09) o tras pisar agua.
    // Influencia: las pisadas enemigas de menos de 15 s se ven mas y se pueden consultar (RastroEnemigo).
    public sealed class CB05_Pisadas : EfectoDeCampo
    {
        public const float SegundosDeRastreo = 15f;
        const float Zancada = 0.75f, Vida = 30f, Desvanecido = 10f;
        const int PisadasMojadas = 8, PisadasDeSangre = 6;

        static readonly Color Sangre = new Color(0.3f, 0.03f, 0.02f);
        static readonly Color Mojado = new Color(0.05f, 0.07f, 0.09f);

        sealed class Caminante
        {
            public Vector3 Posicion;
            public float Acumulado;
            public bool Izquierdo;
            public int Mojado, Sangrientas;
        }

        struct Huella
        {
            public Vector3 Punto, Rumbo;
            public float Edad;
        }

        readonly Dictionary<int, Caminante> caminantes = new Dictionary<int, Caminante>(64);
        readonly System.Random azar = new System.Random(505);
        readonly SelloDeSuelo[] sellos = new SelloDeSuelo[2];
        readonly Huella[] frescas = new Huella[64];
        int cantidadDeFrescas, proxima;

        public override string Codigo => "CB-05";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(0, 400, 45f);
        public override int Instancias => (sellos[0] != null ? sellos[0].Activos : 0) + (sellos[1] != null ? sellos[1].Activos : 0);

        public Color UltimoColor { get; private set; }

        // La pisada enemiga fresca mas nueva a menos de 'radio': donde esta y hacia donde iba.
        public bool RastroEnemigo(Vector3 punto, float radio, out Vector3 huella, out Vector3 rumbo)
        {
            huella = rumbo = Vector3.zero;
            float mejor = SegundosDeRastreo;
            for (int i = 0; i < cantidadDeFrescas; i++)
            {
                var f = frescas[i];
                if (f.Edad >= mejor || (f.Punto - punto).sqrMagnitude > radio * radio) continue;
                mejor = f.Edad;
                huella = f.Punto;
                rumbo = f.Rumbo;
            }
            return mejor < SegundosDeRastreo;
        }

        protected override void AlIniciar()
        {
            for (int i = 0; i < sellos.Length; i++)
                sellos[i] = Propio(new SelloDeSuelo(Raiz, Mathf.Max(1, Tope.Instancias / 2), TexturasDeRastro.Bota(i), "Pisada"));
        }

        protected override void AlApagar()
        {
            caminantes.Clear();
            Array.Clear(sellos, 0, sellos.Length);
            cantidadDeFrescas = proxima = 0;
        }

        protected override void AlTick(float dt)
        {
            sellos[0].Tick(dt);
            sellos[1].Tick(dt);
            for (int i = 0; i < cantidadDeFrescas; i++) frescas[i].Edad += dt;

            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || !s.gameObject.activeInHierarchy || s.Health == null || !s.Health.IsAlive) continue;
                var p = s.transform.position;
                if (!caminantes.TryGetValue(s.Id, out var c))
                {
                    caminantes[s.Id] = new Caminante { Posicion = p };
                    continue;
                }
                var delta = p - c.Posicion;
                delta.y = 0f;
                c.Posicion = p;
                float paso = delta.magnitude;
                if (paso < 0.001f || paso > 5f || (s.Brain != null && s.Brain.MontadoEnVehiculo)) continue;
                c.Acumulado += paso;
                if (c.Acumulado < Zancada) continue;
                c.Acumulado %= Zancada;
                if (EnRango(p)) Pisar(s, c, p, delta / paso);
            }
        }

        void Pisar(Soldier s, Caminante c, Vector3 posicion, Vector3 rumbo)
        {
            c.Izquierdo = !c.Izquierdo;
            var lado = Vector3.Cross(Vector3.up, rumbo);
            var punto = posicion + lado * (c.Izquierdo ? -0.17f : 0.17f);
            var superficie = Contexto.SuperficieEn(punto);

            var sangre = DirectorDeEfectos.Efecto<CB09_RastroDeSangre>();
            if (sangre != null && sangre.HaySangre(punto)) c.Sangrientas = PisadasDeSangre;
            if (superficie == SuperficieDeCampo.Agua || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Charco, punto)) c.Mojado = PisadasMojadas;

            Color color;
            if (c.Sangrientas > 0)
            {
                color = Sangre;
                color.a = 0.8f * c.Sangrientas-- / PisadasDeSangre;
            }
            else if (c.Mojado > 0 && superficie != SuperficieDeCampo.Agua)
            {
                color = Mojado;
                color.a = 0.65f * c.Mojado-- / PisadasMojadas;
            }
            else
            {
                switch (superficie)
                {
                    case SuperficieDeCampo.Barro: color = PaletaDeCampo.Barro * 0.6f; color.a = 0.85f; break;
                    case SuperficieDeCampo.Tierra: color = PaletaDeCampo.Tierra * 0.65f; color.a = 0.6f; break;
                    case SuperficieDeCampo.Arena: color = PaletaDeCampo.Polvo * 0.7f; color.a = 0.6f; break;
                    default: return;
                }
            }

            bool enemiga = s.Team == TeamId.Enemy;
            if (enemiga) color.a = Mathf.Min(1f, color.a * 1.2f);
            float giro = Mathf.Atan2(rumbo.x, rumbo.z) * Mathf.Rad2Deg + (c.Izquierdo ? -6f : 6f) + azar.Entre(-4f, 4f);
            float talla = azar.Entre(0.92f, 1.08f) * (s.Motor != null && s.Motor.IsCrouching ? 1.1f : 1f);
            var sello = sellos[s.Id & 1];
            float vida = enemiga ? SegundosDeRastreo : Vida;
            if (!sello.PonerEnElPiso(punto, 0.17f * talla, 0.34f * talla, giro, color, vida, Desvanecido))
                sello.Poner(punto + Vector3.down * 0.8f, Vector3.up, 0.17f * talla, 0.34f * talla, giro, color, vida, Desvanecido);
            UltimoColor = color;

            if (enemiga)
            {
                frescas[proxima] = new Huella { Punto = punto, Rumbo = rumbo };
                proxima = (proxima + 1) % frescas.Length;
                if (cantidadDeFrescas < frescas.Length) cantidadDeFrescas++;
            }
            ContarDisparo();
        }
    }
}
