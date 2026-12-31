using System.Collections.Generic;
using SP.Vfx;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // El lienzo en juego: lo base va a VfxNucleo; lo nuevo, a NucleoMil.
    public sealed class LienzoNucleo : ILienzoFx
    {
        static LienzoNucleo actual;
        VfxNucleo n;
        public static LienzoNucleo De(VfxNucleo nucleo)
        {
            if (actual == null) actual = new LienzoNucleo();
            actual.n = nucleo;
            return actual;
        }

        // Enum.TryParse pide memoria en cada llamada y esto corre por particula: cada nombre se resuelve una vez.
        static readonly Dictionary<string, (bool, Capa)> capas = new Dictionary<string, (bool, Capa)>();
        static readonly Dictionary<string, (bool, Forma)> formas = new Dictionary<string, (bool, Forma)>();

        // Al cargar: los nombres de capa y de forma ya resueltos (la primera lectura de cada uno pide memoria).
        public static void Precalentar()
        {
            foreach (var nombre in CapasFx.Nombres) Base(nombre, out _);
            foreach (var nombre in System.Enum.GetNames(typeof(Forma))) if (!formas.ContainsKey(nombre)) formas[nombre] = (true, (Forma)System.Enum.Parse(typeof(Forma), nombre));
        }

        static bool Base(string nombre, out Capa capa)
        {
            if (!capas.TryGetValue(nombre, out var r))
            {
                Capa leida = default;
                bool es = !CapasFx.De(nombre).Propia && System.Enum.TryParse(nombre, out leida);
                capas[nombre] = r = (es, leida);
            }
            capa = r.Item2;
            return r.Item1;
        }

        public void Particula(string capa, Vector3 pos, Vector3 vel, float tamano, float vida, Color color, float gravedad, float arrastre)
        {
            if (Mathf.Abs(gravedad) < 0.125f && arrastre < 0.125f && Base(capa, out var c)) n.Emitir(c, pos, vel, tamano, vida, color);
            else
            {
                if (capa == "Brillo") color.a = Mathf.Min(color.a, VfxNucleo.AlfaMaximoDeBrillo);
                if (n.EnRango(pos)) NucleoMil.Actual.Emitir(capa, pos, vel, tamano, vida, color, gravedad, arrastre);
            }
        }

        public void Figura(string forma, Vector3 pos, Vector3 giro, float radioIni, float radioFin, float vida, Color color, float angulo, float largo)
        {
            if (!formas.TryGetValue(forma, out var r)) formas[forma] = r = (System.Enum.TryParse(forma, out Forma leida), leida);
            if (r.Item1) n.Figurar(r.Item2, pos, giro, radioIni, radioFin, vida, color, angulo, largo);
        }

        public void Rayo(Vector3 a, Vector3 b, Color color, float ancho, float vida, float quiebre) => n.Trazar(a, b, color, ancho, vida, quiebre);
        public void Luz(Vector3 pos, Color color, float intensidad, float rango, float vida) => n.Alumbrar(pos, color, intensidad, rango, vida);
        public void Cinta(Vector3[] puntos, Color color, float ancho, float vida, float revelado) { if (n.EnRango(puntos[0])) NucleoMil.Actual.Cinta(puntos, color, ancho, vida, revelado); }
        public void Malla(string forma, Vector3 pos, float giro, float inclinacion, Vector3 escalaIni, Vector3 escalaFin, float vida, Color color, float subida)
        { if (n.EnRango(pos)) NucleoMil.Actual.Malla(forma, pos, giro, inclinacion, escalaIni, escalaFin, vida, color, subida); }
        public void Sello(string textura, Vector3 pos, Vector3 normal, float tamano, float giro, float vida, Color color)
        { if (n.EnRango(pos)) NucleoMil.Actual.Sello(textura, pos, normal, tamano, giro, vida, color); }
        public void Sonido(string id, Vector3 pos) => SP.Ambiente.KitDeAmbiente.SonarEn(id, pos, 0.6f);
    }
}
