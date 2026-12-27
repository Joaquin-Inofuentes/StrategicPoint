using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Vida.Fauna
{
    // Base de cada familia (un archivo Familia_<X>.cs con [FamiliaVida("x", grupo)]): piezas propias de cada especie y el gesto de su clip propio.
    public abstract class FamiliaAnimal
    {
        // Piezas y huesos extra, despues de armado el esqueleto. Se elige por f.Id.
        public virtual void Construir(CuerpoAnimal c, FichaAnimal f) { }
        // Clip propio: modifica la pose de 'quieto'. t en segundos, ciclico.
        public abstract void Gesto(FichaAnimal f, string clip, float t, Postura p);
        // Retoque opcional de los clips comunes.
        public virtual void Matiz(FichaAnimal f, string clip, float t, float metros, Postura p) { }

        static Dictionary<string, FamiliaAnimal> registro;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => registro = null;

        public static FamiliaAnimal De(string familia)
        {
            if (registro == null)
            {
                registro = new Dictionary<string, FamiliaAnimal>();
                foreach (var tipo in typeof(FamiliaAnimal).Assembly.GetTypes())
                {
                    if (tipo.IsAbstract || !typeof(FamiliaAnimal).IsAssignableFrom(tipo)) continue;
                    var a = (FamiliaVidaAttribute)Attribute.GetCustomAttribute(tipo, typeof(FamiliaVidaAttribute));
                    if (a != null) registro[a.Nombre] = (FamiliaAnimal)Activator.CreateInstance(tipo);
                }
            }
            return registro.TryGetValue(familia, out var f) ? f : null;
        }
    }

    public sealed class VistaAnimales : IVistaVida<FichaAnimal>
    {
        public static EsqueletoAnimal Armazon(Esqueleto e)
        {
            switch (e)
            {
                case Esqueleto.Cuadrupedo: return new Cuadrupedo();
                case Esqueleto.Bipedo: return new Bipedo();
                case Esqueleto.Ave: return new Ave();
                case Esqueleto.Pez: return new Pez();
                case Esqueleto.Cadena: return new Cadena();
                case Esqueleto.Artropodo: return new Artropodo();
                default: return new Radial();
            }
        }

        public ICuerpoVida Armar(FichaAnimal ficha, Transform padre, int lod = 0)
        {
            var familia = FamiliaAnimal.De(ficha.Familia);
            if (familia == null) throw new InvalidOperationException("no hay clase de familia para " + ficha.Familia);
            return new CuerpoAnimal(ficha, padre, Armazon(ficha.Esqueleto), familia);
        }
    }
}
