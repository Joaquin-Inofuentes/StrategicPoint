using System.Collections.Generic;
using UnityEngine;

namespace SP.Efectos
{
    public enum TipoDeSitio { Barro, Charco, Niebla }

    public readonly struct SitioDeContexto
    {
        public readonly TipoDeSitio Tipo;
        public readonly int Tramo;
        public readonly Vector3 Centro;   // en el plano del suelo; quien lo dibuja apoya la altura con un rayo
        public readonly float Radio;

        public SitioDeContexto(TipoDeSitio tipo, int tramo, Vector3 centro, float radio)
        {
            Tipo = tipo;
            Tramo = tramo;
            Centro = centro;
            Radio = radio;
        }
    }

    // P2.4: donde van el barro, los charcos y la niebla baja, por reglas de bioma y con semilla (misma semilla = mismos
    // lugares). Solo decide posiciones: las dibujan CU-01 (barro), CB-08 (charcos) y CU-10 (niebla); las huellas ya las leen.
    public sealed class VestidoDeContexto
    {
        public const int MaximoPorTramo = 40;
        public const float DistanciaAPuertasYObjetivos = 2f;
        const int Intentos = 40;

        // Puertas y objetivos de la Operacion (rectangulos en XZ: x, z = esquina minima).
        public static readonly Rect[] ZonasLibresDeOperacion =
        {
            new Rect(-8f, -356f, 16f, 12f),     // brecha de entrada
            new Rect(-62f, -224f, 124f, 8f),    // porton norte del cuartel
            new Rect(-62f, -178f, 124f, 16f),   // muralla: bunkers y porton blindado
            new Rect(-26f, -80f, 52f, 40f),     // centro de datos (puertas y computadora)
            new Rect(305f, 211f, 34f, 34f),     // plaza: helipuerto y [E] subir
        };

        readonly List<SitioDeContexto> sitios = new List<SitioDeContexto>(96);
        public IReadOnlyList<SitioDeContexto> Sitios => sitios;

        // Hash estable (string.GetHashCode cambia entre procesos).
        public static int SemillaDe(string escena)
        {
            unchecked
            {
                int h = 17;
                for (int i = 0; escena != null && i < escena.Length; i++) h = h * 31 + escena[i];
                return h;
            }
        }

        public static VestidoDeContexto Generar(string escena, int semilla)
        {
            var v = new VestidoDeContexto();
            var azar = new System.Random(semilla);
            switch (escena)
            {
                case "SC_Operacion":
                    // Donde estaban los dos puestos nevados, ahora corridos a un costado del camino.
                    v.Fijo(TipoDeSitio.Barro, 0, 11f, -362f, 4f);
                    v.Fijo(TipoDeSitio.Charco, 0, 14f, -355f, 1.8f);
                    v.Fijo(TipoDeSitio.Niebla, 0, -14f, -362f, 6f);
                    v.Fijo(TipoDeSitio.Barro, 2, 298f, 243f, 3.5f);
                    v.Fijo(TipoDeSitio.Niebla, 2, 296f, 214f, 5f);
                    var cuartel = new Rect(-55f, -375f, 110f, 330f);
                    v.Sembrar(azar, escena, TipoDeSitio.Barro, 0, cuartel, 15, 2f, 4.5f);
                    v.Sembrar(azar, escena, TipoDeSitio.Charco, 0, cuartel, 11, 1f, 2.2f);
                    v.Sembrar(azar, escena, TipoDeSitio.Niebla, 0, cuartel, 10, 4f, 8f);
                    v.CharcosDeBanquina(azar, escena, 1, 14);
                    v.Sembrar(azar, escena, TipoDeSitio.Niebla, 2, new Rect(272f, 172f, 100f, 112f), 8, 3f, 6f);
                    break;
                case "SC_Gameplay":
                    v.Sembrar(azar, escena, TipoDeSitio.Niebla, 0, new Rect(-46f, -14f, 100f, 300f), 12, 3f, 6f);
                    break;
                default:
                    var bioma = ContextoDeNivel.BiomaDeNombre(escena ?? string.Empty, BiomaDeCampo.Ninguno);
                    var caja = new Rect(-40f, -40f, 80f, 80f);
                    if (bioma == BiomaDeCampo.Bosque)
                    {
                        v.Sembrar(azar, escena, TipoDeSitio.Barro, 0, caja, 12, 2f, 4.5f);
                        v.Sembrar(azar, escena, TipoDeSitio.Niebla, 0, caja, 8, 4f, 8f);
                    }
                    if (bioma == BiomaDeCampo.Bosque || bioma == BiomaDeCampo.Ruta)
                        v.Sembrar(azar, escena, TipoDeSitio.Charco, 0, caja, 8, 1f, 2.2f);
                    break;
            }
            return v;
        }

        public bool SitioEn(Vector3 p, TipoDeSitio tipo)
        {
            for (int i = 0; i < sitios.Count; i++)
            {
                var s = sitios[i];
                if (s.Tipo != tipo) continue;
                float dx = p.x - s.Centro.x, dz = p.z - s.Centro.z;
                if (dx * dx + dz * dz <= s.Radio * s.Radio) return true;
            }
            return false;
        }

        // Barro frena y charco hace ruido (los enganches son de P2.10).
        public void RegistrarInfluencias()
        {
            for (int i = 0; i < sitios.Count; i++)
            {
                var s = sitios[i];
                if (s.Tipo == TipoDeSitio.Barro) InfluenciaDeCampo.Agregar(TipoDeInfluencia.Barro, s.Centro, s.Radio, 0f);
                else if (s.Tipo == TipoDeSitio.Charco) CB08_Charcos.AgregarSitio(s.Centro, s.Radio);   // CB-08 dibuja el charco y registra su zona
            }
        }

        // La distancia del borde del sitio a la puerta u objetivo mas cercano tiene que ser de 2 m o mas.
        public static bool LejosDeObjetivos(string escena, Vector3 p, float radio)
        {
            if (escena != "SC_Operacion") return true;
            foreach (var z in ZonasLibresDeOperacion)
            {
                float dx = Mathf.Max(z.xMin - p.x, 0f, p.x - z.xMax), dz = Mathf.Max(z.yMin - p.z, 0f, p.z - z.yMax);
                if (Mathf.Sqrt(dx * dx + dz * dz) - radio < DistanciaAPuertasYObjetivos) return false;
            }
            return true;
        }

        void Fijo(TipoDeSitio tipo, int tramo, float x, float z, float radio) =>
            sitios.Add(new SitioDeContexto(tipo, tramo, new Vector3(x, 0f, z), radio));

        bool Intentar(string escena, TipoDeSitio tipo, int tramo, Vector3 p, float radio)
        {
            if (ContextoDeNivel.EnRutaDeVehiculos(escena, p, radio) || !LejosDeObjetivos(escena, p, radio)) return false;
            for (int i = 0; i < sitios.Count; i++)
                if (sitios[i].Tipo == tipo && (sitios[i].Centro - p).magnitude < sitios[i].Radio + radio) return false;
            sitios.Add(new SitioDeContexto(tipo, tramo, p, radio));
            return true;
        }

        void Sembrar(System.Random azar, string escena, TipoDeSitio tipo, int tramo, Rect zona, int cuantos, float radioMin, float radioMax)
        {
            for (int n = 0; n < cuantos; n++)
                for (int i = 0; i < Intentos; i++)
                {
                    var p = new Vector3(Entre(azar, zona.xMin, zona.xMax), 0f, Entre(azar, zona.yMin, zona.yMax));
                    if (Intentar(escena, tipo, tramo, p, Entre(azar, radioMin, radioMax))) break;
                }
        }

        // Ruta: charcos a los costados de la calzada, nunca encima.
        void CharcosDeBanquina(System.Random azar, string escena, int tramo, int cuantos)
        {
            var ruta = ContextoDeNivel.Autopista;
            for (int n = 0; n < cuantos; n++)
                for (int i = 0; i < Intentos; i++)
                {
                    int k = azar.Next(ruta.Length - 1);
                    Vector2 a = ruta[k], d = ruta[k + 1] - a;
                    var m = a + d * Entre(azar, 0f, 1f);
                    var lado = new Vector2(d.y, -d.x).normalized * (azar.Next(2) == 0 ? -1f : 1f) * Entre(azar, 9.5f, 15f);
                    if (Intentar(escena, TipoDeSitio.Charco, tramo, new Vector3(m.x + lado.x, 0f, m.y + lado.y), Entre(azar, 1f, 2.2f))) break;
                }
        }

        static float Entre(System.Random azar, float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
