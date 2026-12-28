using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Cada familia: un archivo Vista/Familias (cuerpos) + Controlador (ataques) + su fichas/<familia>.txt. Lleva [FamiliaVida(nombre, "zombis")].
    public abstract class FamiliaZombi
    {
        public abstract CuerpoPlaga Armar(FichaZombi f, Transform padre);
        public abstract AtaqueZombi CrearAtaque(FichaZombi f);
    }

    public static class Familias
    {
        static Dictionary<string, FamiliaZombi> porNombre;
        public static IReadOnlyDictionary<string, FamiliaZombi> Todas => porNombre ??= Buscar();

        static Dictionary<string, FamiliaZombi> Buscar()
        {
            var d = new SortedDictionary<string, FamiliaZombi>(StringComparer.Ordinal);
            foreach (var t in typeof(FamiliaZombi).Assembly.GetTypes())
            {
                if (t.IsAbstract || !typeof(FamiliaZombi).IsAssignableFrom(t)) continue;
                var a = (FamiliaVidaAttribute)Attribute.GetCustomAttribute(t, typeof(FamiliaVidaAttribute));
                if (a != null) d.Add(a.Nombre, (FamiliaZombi)Activator.CreateInstance(t));
            }
            return d.ToDictionary(p => p.Key, p => p.Value);
        }
    }
}
