using System;
using UnityEngine;

namespace SP.Efectos
{
    [Flags]
    public enum BiomaDeCampo { Ninguno = 0, Bosque = 1, Ruta = 2, Ciudad = 4, Industrial = 8, Todos = Bosque | Ruta | Ciudad | Industrial }

    // Donde estamos: bioma, superficie y viento compartido. Version base del kit (por nombre de escena y de lo que hay
    // debajo); P2.3 la afina por coordenadas.
    public sealed class ContextoDeNivel
    {
        readonly RaycastHit[] golpes = new RaycastHit[8];

        public ContextoDeNivel(string escena)
        {
            Escena = escena ?? string.Empty;
            BiomaBase = BiomaDeNombre(Escena, BiomaDeCampo.Bosque);
            Viento = new Vector3(0.8f, 0f, 0.4f);
        }

        public string Escena { get; }
        public BiomaDeCampo BiomaBase { get; }
        // Metros por segundo; lo mueve CB-28 y lo leen humo, hojas y lluvia.
        public Vector3 Viento { get; set; }

        public BiomaDeCampo BiomaEn(Vector3 punto) =>
            Debajo(punto, out var golpe) ? BiomaDeNombre(golpe.collider.gameObject.scene.name, BiomaBase) : BiomaBase;

        public SuperficieDeCampo SuperficieEn(Vector3 punto)
        {
            if (!Debajo(punto, out var golpe)) return PorBioma(BiomaBase);
            var bioma = BiomaDeNombre(golpe.collider.gameObject.scene.name, BiomaBase);
            if (golpe.collider is TerrainCollider) return PorBioma(bioma);
            string nombre = golpe.collider.name;
            if (Tiene(nombre, "Asfalto") || Tiene(nombre, "Calle") || Tiene(nombre, "Ruta")) return SuperficieDeCampo.Asfalto;
            if (Tiene(nombre, "Madera") || Tiene(nombre, "Caja")) return SuperficieDeCampo.Madera;
            if (Tiene(nombre, "Metal") || Tiene(nombre, "Chapa")) return SuperficieDeCampo.Metal;
            if (Tiene(nombre, "Barro")) return SuperficieDeCampo.Barro;
            if (Tiene(nombre, "Agua") || Tiene(nombre, "Charco")) return SuperficieDeCampo.Agua;
            return bioma == BiomaDeCampo.Ciudad || bioma == BiomaDeCampo.Industrial ? SuperficieDeCampo.Hormigon : PorBioma(bioma);
        }

        // La superficie fija mas cercana por debajo del punto (sin soldados ni vehiculos).
        bool Debajo(Vector3 punto, out RaycastHit mejor)
        {
            mejor = default;
            int n = Physics.RaycastNonAlloc(punto + Vector3.up * 1.5f, Vector3.down, golpes, 12f, ~0, QueryTriggerInteraction.Ignore);
            bool hay = false;
            for (int i = 0; i < n; i++)
            {
                var c = golpes[i].collider;
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null || c.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                if (hay && golpes[i].distance >= mejor.distance) continue;
                mejor = golpes[i];
                hay = true;
            }
            return hay;
        }

        static SuperficieDeCampo PorBioma(BiomaDeCampo bioma) =>
            bioma == BiomaDeCampo.Bosque ? SuperficieDeCampo.Barro
            : bioma == BiomaDeCampo.Ruta ? SuperficieDeCampo.Tierra
            : SuperficieDeCampo.Hormigon;

        static BiomaDeCampo BiomaDeNombre(string nombre, BiomaDeCampo porDefecto)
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
