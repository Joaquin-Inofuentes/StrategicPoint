using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Mil.Piezas.Vista;
using SP.Vida.Fauna;

namespace SP.Secuencias
{
    // Modelos ya hechos en Mil/ (motos, drones, barriles, troncos, escombros) y Vida/ (tiburones) como adorno de las misiones: solo la
    // vista, sin vida, colision ni controlador propios. Se arman al cargar; en la partida solo se prenden y se apagan.
    public static class PiezasReusadas
    {
        static readonly VistaDePiezas piezas = new VistaDePiezas();
        static readonly SP.Mil.Geo.Vista.VistaGeo geo = new SP.Mil.Geo.Vista.VistaGeo();
        static readonly VistaAnimales animales = new VistaAnimales();

        public static VistaPiezaMil Mil(Transform padre, string id, float escala = 1f, Vector3 pos = default, int lod = 0)
        {
            var f = SP.Mil.Piezas.Modelo.CatalogoDePiezas.Actual.Buscar(id);
            if (f == null) return null;
            var go = piezas.Armar(f, padre, lod);
            Acomodar(go.transform, escala, pos);
            return go.GetComponent<VistaPiezaMil>();
        }

        public static Transform Geo(Transform padre, string id, float escala = 1f, Vector3 pos = default, int lod = 1)
        {
            var f = SP.Mil.Geo.Modelo.CatalogoGeo.Actual.Buscar(id);
            if (f == null) return null;
            var t = geo.Armar(f, padre, lod).transform;
            Acomodar(t, escala, pos);
            return t;
        }

        public static CuerpoAnimal Animal(Transform padre, string id)
        {
            var f = FabricaAnimales.Cargar().Buscar(id);
            return f != null ? animales.Armar(f, padre) as CuerpoAnimal : null;
        }

        // Las piezas del desgaste se crean con el primer dano: aca se las hace armar al cargar, y en la partida solo se prenden.
        public static Blanco ConDesgaste(Blanco b)
        {
            b.Desgaste = Desgastable(b.T, false);
            return b;
        }

        public static SP.Vehicles.DesgasteVisual Desgastable(Transform t, bool propio)
        {
            var d = SP.Vehicles.DesgasteVisual.De(t, propio);
            d.Poner(0f); d.Poner(1f);
            return d;
        }

        static void Acomodar(Transform t, float escala, Vector3 pos)
        {
            t.localPosition = pos;
            t.localScale = Vector3.one * escala;
            foreach (var c in t.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        }
    }

    // Onda de una bomba, venga de un tiro, de un tiburon o de un choque: dana a todo blanco cercano. Las otras bombas alcanzadas se
    // encadenan solas (Destruir las apaga antes de llamar a su propia onda, asi que la cadena siempre termina).
    public static class OndaExpansiva
    {
        public static int Golpear(List<Blanco> blancos, Vector3 centro, float radio, float dano, Blanco origen, Action<Blanco> destruir, Action<bool> marcar = null)
        {
            int golpeados = 0;
            for (int i = 0; i < blancos.Count; i++)
            {
                var b = blancos[i];
                if (b == origen || !b.Vivo) continue;
                if ((b.Posicion - centro).sqrMagnitude > (radio + b.Radio) * (radio + b.Radio)) continue;
                b.Vida -= dano; golpeados++;
                marcar?.Invoke(b.Vida <= 0f);   // la misma marca de impacto que un tiro
                if (b.Vida <= 0f) destruir(b);
            }
            return golpeados;
        }
    }
}
