using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace SP.Vida.Gente
{
    public sealed class VistaCiviles : IVistaVida<FichaCivil>
    {
        static Dictionary<string, FamiliaCivil> familias;
        public static FamiliaCivil Familia(string nombre)
        {
            if (familias == null)
            {
                familias = new Dictionary<string, FamiliaCivil>();
                foreach (var t in typeof(VistaCiviles).Assembly.GetTypes())
                {
                    var a = t.GetCustomAttribute<FamiliaVidaAttribute>();
                    if (a != null && typeof(FamiliaCivil).IsAssignableFrom(t)) familias[a.Nombre] = (FamiliaCivil)Activator.CreateInstance(t);
                }
            }
            return familias.TryGetValue(nombre, out var f) ? f : null;
        }

        public ICuerpoVida Armar(FichaCivil ficha, Transform padre, int lod = 0)
        {
            var familia = Familia(ficha.Familia);
            if (familia == null) throw new InvalidOperationException("sin clase de familia para " + ficha.Familia);
            return CuerpoCivil.Armar(ficha, familia, padre);
        }
    }
}
