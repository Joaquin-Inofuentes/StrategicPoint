using System.Collections.Generic;
using SP.Combat;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-20: astillas pasantes en madera, chorro de arena persistente en sacos, esquirlas en hormigon y agujero
    // incandescente en chapa. Un saco con 3 fugas pierde un nivel de cobertura. P3.8.
    public sealed class CB20_Astillado : EfectoDeCampo
    {
        public const int FugasPorNivel = 3;
        const float EsperaEntreFugas = 0.25f, VidaDeFuga = 5f, VidaDeAgujero = 6f;

        public enum Material { Ninguno, Madera, Saco, Hormigon, Chapa }

        public override string Codigo => "CB-20";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 32, 60f);
        public override int Instancias => fugas.Count + (agujeros != null ? agujeros.Activos : 0);
        public int Fugas => fugas.Count;

        struct Fuga
        {
            public Vector3 Punto, Salida;
            public float Edad, Vida, Resto;
        }

        struct Saco
        {
            public int Fugas;
            public float Libre;   // hasta cuando no cuenta otra fuga
        }

        readonly List<Fuga> fugas = new List<Fuga>(32);
        readonly Dictionary<Transform, Saco> sacos = new Dictionary<Transform, Saco>();
        readonly System.Random azar = new System.Random(2001);
        EmisorDeVehiculo astillas, arena, polvo, chispas;
        SelloDeSuelo agujeros;
        float reloj;

        public int FugasDe(Transform saco) => saco != null && sacos.TryGetValue(saco, out var s) ? s.Fugas : 0;

        public static Material MaterialDe(Collider col, SuperficieDeCampo superficie)
        {
            if (col == null) return Material.Ninguno;
            var marca = col.GetComponentInParent<ObstacleMarker>();
            var padre = col.transform.parent;
            if (Dice(col.name, "Saco") || (marca != null && Dice(marca.name, "Saco")) || (padre != null && Dice(padre.name, "Saco"))) return Material.Saco;
            if (col.GetComponentInParent<SP.Vehicles.Vehicle>() != null || superficie == SuperficieDeCampo.Metal) return Material.Chapa;
            if (superficie == SuperficieDeCampo.Madera) return Material.Madera;
            if (superficie == SuperficieDeCampo.Hormigon || superficie == SuperficieDeCampo.Asfalto || marca != null) return Material.Hormigon;
            return Material.Ninguno;
        }

        static bool Dice(string nombre, string parte) => nombre.IndexOf(parte, System.StringComparison.OrdinalIgnoreCase) >= 0;

        protected override void AlIniciar()
        {
            astillas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Astillas", Maximo = 100, VidaMin = 0.35f, VidaMax = 0.9f, TamanoMin = 0.03f, TamanoMax = 0.07f, Color = Color.white, Estirada = true, Gravedad = 1.3f, AlfaFinal = 0.6f });
            arena = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ArenaDeSaco", Maximo = 120, VidaMin = 0.4f, VidaMax = 0.65f, TamanoMin = 0.05f, TamanoMax = 0.11f, Color = Color.white, Gravedad = 1f, Textura = EmisorDeVehiculo.Disco });
            polvo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "PolvoDeImpacto", Maximo = 50, VidaMin = 0.4f, VidaMax = 1f, TamanoMin = 0.2f, TamanoMax = 0.4f, CrecimientoFinal = 2.5f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            chispas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ChispasDeChapa", Maximo = 30, VidaMin = 0.1f, VidaMax = 0.3f, TamanoMin = 0.03f, TamanoMax = 0.06f, Color = new Color(1f, 0.75f, 0.35f), Aditivo = true, Estirada = true, Gravedad = 1f });
            agujeros = Propio(new SelloDeSuelo(Raiz, Tope.Instancias, EmisorDeVehiculo.Disco, "AgujeroAlRojo"));
            reloj = 0f;
            Propio(new CB18_GanchoDeImpacto(Impacto));
        }

        protected override void AlApagar()
        {
            fugas.Clear();
            sacos.Clear();
        }

        public void Impacto(Vector3 punto, Vector3 normal, Vector3 direccion, Collider col, TeamId bando)
        {
            if (col == null || !EnRango(punto)) return;
            var material = MaterialDe(col, Contexto.SuperficieDe(col, punto, out _));
            if (material == Material.Ninguno) return;
            ContarDisparo();
            var dir = direccion.normalized;
            switch (material)
            {
                case Material.Madera:
                {
                    var color = PaletaDeCampo.DeSuperficie(SuperficieDeCampo.Madera);
                    Rociar(astillas, punto, normal, Cuantas(5, 10), 1.5f, 4f, color);
                    // Las pasantes: salen por la cara de atras, en el sentido de la bala.
                    var atras = col.bounds.ClosestPoint(punto + dir * 1.2f);
                    if ((atras - punto).sqrMagnitude < 1.5f) Rociar(astillas, atras + dir * 0.05f, dir, Cuantas(3, 7), 2f, 6f, color * 1.25f);
                    break;
                }
                case Material.Hormigon:
                {
                    var gris = PaletaDeCampo.Ceniza; gris.a = 0.6f;
                    Rociar(polvo, punto, normal, Cuantas(2, 5), 0.3f, 1.4f, gris);
                    Rociar(astillas, punto, normal, Cuantas(3, 7), 2f, 5f, PaletaDeCampo.Ceniza);
                    break;
                }
                case Material.Chapa:
                    Rociar(chispas, punto, normal, Cuantas(3, 6), 1.5f, 5f, new Color(1f, 0.75f, 0.35f));
                    // En un vehiculo el agujero quedaria flotando cuando arranque.
                    if (col.GetComponentInParent<SP.Vehicles.Vehicle>() == null)
                    {
                        float lado = Entre(0.07f, 0.13f);
                        agujeros.Poner(punto, normal, lado * 2.2f, lado * 2.2f, 0f, new Color(1f, 0.35f, 0.06f, 0.55f), 1f, VidaDeAgujero - 1f);
                        agujeros.Poner(punto + normal * 0.004f, normal, lado * 0.8f, lado * 0.8f, 0f, new Color(1f, 0.82f, 0.4f, 1f), 0.6f, 2.4f);
                    }
                    break;
                case Material.Saco:
                    Fugar(punto, normal, col);
                    break;
            }
        }

        void Fugar(Vector3 punto, Vector3 normal, Collider col)
        {
            var color = PaletaDeCampo.Tierra; color.a = 0.7f;
            Rociar(polvo, punto, normal, Cuantas(2, 4), 0.3f, 1f, color);
            var marca = col.GetComponentInParent<ObstacleMarker>();
            var clave = marca != null ? marca.transform : col.transform;
            sacos.TryGetValue(clave, out var saco);
            if (reloj < saco.Libre) return;
            saco.Libre = reloj + EsperaEntreFugas;
            saco.Fugas++;
            if (fugas.Count >= Tope.Instancias) fugas.RemoveAt(0);
            fugas.Add(new Fuga { Punto = punto + normal * 0.03f, Salida = normal * Entre(0.5f, 1.3f), Vida = Entre(VidaDeFuga * 0.6f, VidaDeFuga) });
            if (saco.Fugas >= FugasPorNivel)
            {
                saco.Fugas = 0;
                // Un nivel menos de cobertura: algo mas de un tercio, para cruzar el umbral de etapa de ObstacleMarker (0,66 / 0,33).
                if (marca != null && marca.EsDestruible && !marca.IsCollapsed)
                    marca.TakeDamage(Mathf.CeilToInt(marca.MaxHealth * 0.35f), punto);
                Rociar(polvo, punto + Vector3.up * 0.3f, Vector3.up, Cuantas(6, 10), 0.6f, 1.8f, color);
            }
            sacos[clave] = saco;
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            agujeros.Tick(dt);
            var color = PaletaDeCampo.Tierra * 1.15f; color.a = 0.95f;
            for (int i = fugas.Count - 1; i >= 0; i--)
            {
                var f = fugas[i];
                f.Edad += dt;
                if (f.Edad >= f.Vida) { fugas.RemoveAt(i); continue; }
                // El chorro pierde presion a medida que se vacia.
                float presion = 1f - f.Edad / f.Vida;
                f.Resto += dt * Mathf.Lerp(6f, 30f, presion) * Intensidad;
                while (f.Resto >= 1f)
                {
                    f.Resto -= 1f;
                    arena.Emitir(f.Punto, f.Salida * (0.3f + presion) + Azar() * 0.08f, 1, color);
                }
                fugas[i] = f;
            }
        }

        void Rociar(EmisorDeVehiculo emisor, Vector3 punto, Vector3 hacia, int cantidad, float vMin, float vMax, Color color)
        {
            for (int i = 0; i < cantidad; i++)
                emisor.Emitir(punto, (hacia + Azar() * 0.7f).normalized * Entre(vMin, vMax), 1, color);
        }

        int Cuantas(int min, int max) => Mathf.Max(1, Mathf.RoundToInt(azar.Next(min, max + 1) * Intensidad));
        Vector3 Azar() => new Vector3(Entre(-1f, 1f), Entre(-1f, 1f), Entre(-1f, 1f));
        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
