using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Efectos
{
    [Flags]
    public enum BiomaDeCampo { Ninguno = 0, Bosque = 1, Ruta = 2, Ciudad = 4, Industrial = 8, Todos = Bosque | Ruta | Ciudad | Industrial }

    // Donde estamos: bioma, superficie y viento compartido. Primero mandan las coordenadas conocidas del nivel (el asfalto
    // de la Operacion son cubos SIN collider, un rayo no lo ve), despues los parches del vestido y por ultimo el nombre de
    // lo que hay debajo (cacheado por collider: preguntar no asigna memoria).
    public sealed class ContextoDeNivel
    {
        readonly struct Franja
        {
            public readonly float X, Z, Ancho, Largo, Tope;
            public readonly SuperficieDeCampo Superficie;
            public Franja(float x, float z, float ancho, float largo, float tope, SuperficieDeCampo superficie)
            { X = x; Z = z; Ancho = ancho; Largo = largo; Tope = tope; Superficie = superficie; }
            public bool Contiene(Vector3 p, float margen) => Mathf.Abs(p.x - X) <= Ancho * 0.5f + margen && Mathf.Abs(p.z - Z) <= Largo * 0.5f + margen;
        }

        // Lo pintado sobre el suelo de SC_Operacion (x, z, ancho, largo, altura de la cara de arriba): ver OperacionBuilder.
        static readonly Franja[] PintadoDeOperacion =
        {
            new Franja(0f, -359f, 10f, 40f, 0.08f, SuperficieDeCampo.Tierra),       // camino de aproximacion (camino de tierra)
            new Franja(0f, 22f, 30f, 30f, 0.12f, SuperficieDeCampo.Hormigon),       // plaza de cemento del patio
            new Franja(0f, -15f, 12f, 50f, 0.08f, SuperficieDeCampo.Asfalto),       // calle de salida
            new Franja(0f, 22f, 52f, 46f, 0.08f, SuperficieDeCampo.Asfalto),        // patio del tanque
            new Franja(322f, 228f, 34f, 34f, 0.11f, SuperficieDeCampo.Hormigon),    // plaza de la ciudad
            new Franja(321f, 228f, 118f, 12f, 0.08f, SuperficieDeCampo.Asfalto),    // calle principal
            new Franja(322f, 230f, 12f, 122f, 0.08f, SuperficieDeCampo.Asfalto),    // transversal
            new Franja(317f, 296f, 134f, 10f, 0.075f, SuperficieDeCampo.Asfalto),
            new Franja(317f, 162f, 134f, 10f, 0.075f, SuperficieDeCampo.Asfalto),
            new Franja(266f, 229f, 8f, 144f, 0.075f, SuperficieDeCampo.Asfalto),
            new Franja(380f, 229f, 7f, 144f, 0.075f, SuperficieDeCampo.Asfalto),
        };

        // Puntos de control de la autopista del tanque (calzada de 14 m): los mismos de OperacionBuilder.Huida.
        public static readonly Vector2[] Autopista =
        {
            new Vector2(0f, 40f), new Vector2(0f, 105f), new Vector2(14f, 142f), new Vector2(30f, 185f), new Vector2(10f, 225f),
            new Vector2(-35f, 250f), new Vector2(-95f, 262f), new Vector2(-150f, 268f), new Vector2(-170f, 322f), new Vector2(-130f, 342f),
            new Vector2(-55f, 349f), new Vector2(10f, 345f), new Vector2(70f, 372f), new Vector2(128f, 362f), new Vector2(160f, 325f),
            new Vector2(140f, 282f), new Vector2(95f, 255f), new Vector2(58f, 222f), new Vector2(55f, 178f), new Vector2(95f, 148f),
            new Vector2(150f, 142f), new Vector2(160f, 170f), new Vector2(172f, 205f), new Vector2(200f, 230f), new Vector2(238f, 228f),
            new Vector2(262f, 228f),
        };

        const float MediaCalzada = 7f;

        struct Ficha { public BiomaDeCampo Bioma; public SuperficieDeCampo Superficie; }

        readonly RaycastHit[] golpes = new RaycastHit[16];
        readonly Dictionary<Collider, Ficha> fichas = new Dictionary<Collider, Ficha>(128);

        public ContextoDeNivel(string escena)
        {
            Escena = escena ?? string.Empty;
            BiomaBase = BiomaDeNombre(Escena, BiomaDeCampo.Bosque);
            Viento = new Vector3(0.8f, 0f, 0.4f);
            Vestido = VestidoDeContexto.Generar(Escena, VestidoDeContexto.SemillaDe(Escena));
        }

        public string Escena { get; }
        public BiomaDeCampo BiomaBase { get; }
        // Parches de barro, sitios de charco y bolsas de niebla del nivel (P2.4).
        public VestidoDeContexto Vestido { get; }
        // Metros por segundo; lo mueve CB-28 y lo leen humo, hojas y lluvia.
        public Vector3 Viento { get; set; }

        public BiomaDeCampo BiomaEn(Vector3 punto)
        {
            if (BiomaPorCoordenada(Escena, punto, out var bioma)) return bioma;
            return Piso(punto + Vector3.up * 1.5f, 12f, out var golpe) ? FichaDe(golpe.collider).Bioma : BiomaBase;
        }

        public SuperficieDeCampo SuperficieEn(Vector3 punto) =>
            Piso(punto + Vector3.up * 1.5f, 12f, out var golpe)
                ? SuperficieDe(golpe.collider, golpe.point, out _)
                : SuperficieSinCollider(punto);

        // Superficie de un golpe ya hecho. tope = altura de lo pintado encima (asfalto, plaza) o 0.
        public SuperficieDeCampo SuperficieDe(Collider collider, Vector3 punto, out float tope)
        {
            tope = 0f;
            if (punto.y < 0.6f)
            {
                bool pintado = Pintado(Escena, punto, out var pintura, out tope);
                if (Vestido.SitioEn(punto, TipoDeSitio.Charco)) return SuperficieDeCampo.Agua;
                if (Vestido.SitioEn(punto, TipoDeSitio.Barro)) return SuperficieDeCampo.Barro;
                if (pintado) return pintura;
            }
            var ficha = FichaDe(collider);
            if (BiomaPorCoordenada(Escena, punto, out var bioma) && ficha.Superficie == PorBioma(ficha.Bioma)) return PorBioma(bioma);
            return ficha.Superficie;
        }

        // Lo que hay donde el rayo no encuentra nada (y lo que esperan las comprobaciones sin escena cargada).
        public SuperficieDeCampo SuperficieSinCollider(Vector3 punto)
        {
            if (Vestido.SitioEn(punto, TipoDeSitio.Charco)) return SuperficieDeCampo.Agua;
            if (Vestido.SitioEn(punto, TipoDeSitio.Barro)) return SuperficieDeCampo.Barro;
            if (Pintado(Escena, punto, out var s, out _)) return s;
            if (Tiene(Escena, "Gameplay")) return SuperficieDeCampo.Tierra;   // el terreno de la aldea es de tierra
            return PorBioma(BiomaPorCoordenada(Escena, punto, out var bioma) ? bioma : BiomaBase);
        }

        // La Operacion se reparte en tres tramos por coordenadas (cuartel, autopista, ciudad).
        public static bool BiomaPorCoordenada(string escena, Vector3 p, out BiomaDeCampo bioma)
        {
            bioma = BiomaDeCampo.Ninguno;
            if (!string.Equals(escena, "SC_Operacion", StringComparison.Ordinal)) return false;
            if (p.x >= 255f && p.z >= 145f && p.z <= 305f) bioma = BiomaDeCampo.Ciudad;
            else if (p.z < 50f && Mathf.Abs(p.x) <= 62f) bioma = BiomaDeCampo.Bosque;
            else bioma = BiomaDeCampo.Ruta;
            return true;
        }

        public static bool Pintado(string escena, Vector3 p, out SuperficieDeCampo superficie, out float tope)
        {
            superficie = SuperficieDeCampo.Tierra;
            tope = 0f;
            if (!string.Equals(escena, "SC_Operacion", StringComparison.Ordinal)) return false;
            for (int i = 0; i < PintadoDeOperacion.Length; i++)
            {
                if (!PintadoDeOperacion[i].Contiene(p, 0f)) continue;
                superficie = PintadoDeOperacion[i].Superficie;
                tope = PintadoDeOperacion[i].Tope;
                return true;
            }
            if (DistanciaALaAutopista(p) > MediaCalzada) return false;
            superficie = SuperficieDeCampo.Asfalto;
            tope = 0.08f;
            return true;
        }

        // true si el circulo (p, margen) pisa una ruta de vehiculos de la Operacion.
        public static bool EnRutaDeVehiculos(string escena, Vector3 p, float margen)
        {
            if (!string.Equals(escena, "SC_Operacion", StringComparison.Ordinal)) return false;
            for (int i = 0; i < PintadoDeOperacion.Length; i++)
                if (PintadoDeOperacion[i].Contiene(p, margen)) return true;
            return DistanciaALaAutopista(p) <= MediaCalzada + margen;
        }

        public static float DistanciaALaAutopista(Vector3 p)
        {
            var q = new Vector2(p.x, p.z);
            float mejor = float.MaxValue;
            for (int i = 0; i < Autopista.Length - 1; i++)
            {
                Vector2 a = Autopista[i], ab = Autopista[i + 1] - a;
                float k = Mathf.Clamp01(Vector2.Dot(q - a, ab) / ab.sqrMagnitude);
                mejor = Mathf.Min(mejor, (q - (a + ab * k)).sqrMagnitude);
            }
            return Mathf.Sqrt(mejor);
        }

        // El piso fijo mas alto por debajo de 'desde': sin soldados, vehiculos, cuerpos sueltos ni cosas que se rompen.
        public bool Piso(Vector3 desde, float largo, out RaycastHit mejor)
        {
            mejor = default;
            int n = Physics.RaycastNonAlloc(desde, Vector3.down, golpes, largo, ~0, QueryTriggerInteraction.Ignore);
            bool hay = false;
            for (int i = 0; i < n; i++)
            {
                if (hay && golpes[i].distance >= mejor.distance) continue;
                if (golpes[i].normal.y < 0.6f || !EsFijo(golpes[i].collider)) continue;
                mejor = golpes[i];
                hay = true;
            }
            return hay;
        }

        static bool EsFijo(Collider c)
        {
            var cuerpo = c.attachedRigidbody;
            if (cuerpo != null && !cuerpo.isKinematic) return false;
            if (c is TerrainCollider) return true;
            if (c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) return false;
            var marca = c.GetComponentInParent<SP.Presentation.ObstacleMarker>();
            return marca == null || !marca.EsDestruible || marca.MaxHealth >= 5000;
        }

        Ficha FichaDe(Collider c)
        {
            if (fichas.TryGetValue(c, out var ficha)) return ficha;
            ficha.Bioma = BiomaDeNombre(c.gameObject.scene.name, BiomaBase);
            ficha.Superficie = SuperficiePorNombre(c, ficha.Bioma);
            fichas[c] = ficha;
            return ficha;
        }

        SuperficieDeCampo SuperficiePorNombre(Collider c, BiomaDeCampo bioma)
        {
            if (c is TerrainCollider) return Tiene(Escena, "Gameplay") ? SuperficieDeCampo.Tierra : PorBioma(bioma);
            string nombre = c.name;
            if (Tiene(nombre, "Asfalto") || Tiene(nombre, "Calle") || Tiene(nombre, "Ruta")) return SuperficieDeCampo.Asfalto;
            if (Tiene(nombre, "Madera") || Tiene(nombre, "Caja")) return SuperficieDeCampo.Madera;
            if (Tiene(nombre, "Metal") || Tiene(nombre, "Chapa")) return SuperficieDeCampo.Metal;
            if (Tiene(nombre, "Barro")) return SuperficieDeCampo.Barro;
            if (Tiene(nombre, "Agua") || Tiene(nombre, "Charco")) return SuperficieDeCampo.Agua;
            if (Tiene(nombre, "Cemento") || Tiene(nombre, "Hormigon") || Tiene(nombre, "Piso")) return SuperficieDeCampo.Hormigon;
            return PorBioma(bioma);
        }

        static SuperficieDeCampo PorBioma(BiomaDeCampo bioma) =>
            bioma == BiomaDeCampo.Bosque ? SuperficieDeCampo.Barro
            : bioma == BiomaDeCampo.Ruta ? SuperficieDeCampo.Tierra
            : SuperficieDeCampo.Hormigon;

        public static BiomaDeCampo BiomaDeNombre(string nombre, BiomaDeCampo porDefecto)
        {
            if (Tiene(nombre, "Cuarteles") || Tiene(nombre, "Tutorial") || Tiene(nombre, "Nivel3") || Tiene(nombre, "Nivel5")) return BiomaDeCampo.Bosque;
            if (Tiene(nombre, "Ruta") || Tiene(nombre, "Dominio")) return BiomaDeCampo.Ruta;
            if (Tiene(nombre, "Nivel4")) return BiomaDeCampo.Industrial;
            if (Tiene(nombre, "Ciudad") || Tiene(nombre, "Gameplay")) return BiomaDeCampo.Ciudad;
            return porDefecto;
        }

        static bool Tiene(string texto, string parte) => texto.IndexOf(parte, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
