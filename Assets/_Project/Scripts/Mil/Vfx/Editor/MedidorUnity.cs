using System;
using System.Collections.Generic;
using SP.Efectos;
using SP.Mil.Fx.Modelo;
using SP.Mil.Fx.Vista;
using SP.Vfx;
using UnityEngine;

namespace SP.EditorTools
{
    // La medicion oficial: particulas leidas de los ParticleSystem reales tras Simulate; figuras, rayos, cintas,
    // mallas y sellos, de la anotacion del lienzo (misma geometria que se dibuja).
    public static class MedidorUnity
    {
        sealed class LienzoDoble : ILienzoFx
        {
            public ILienzoFx Real;
            public readonly LienzoCpu Nota = new LienzoCpu();
            public void Particula(string capa, Vector3 pos, Vector3 vel, float tamano, float vida, Color color, float g, float k) => Real.Particula(capa, pos, vel, tamano, vida, color, g, k);
            public void Figura(string f, Vector3 p, Vector3 giro, float a, float b, float vida, Color c, float ang, float largo) { Real.Figura(f, p, giro, a, b, vida, c, ang, largo); Nota.Figura(f, p, giro, a, b, vida, c, ang, largo); }
            public void Rayo(Vector3 a, Vector3 b, Color c, float ancho, float vida, float q) { Real.Rayo(a, b, c, ancho, vida, q); Nota.Rayo(a, b, c, ancho, vida, q); }
            public void Luz(Vector3 p, Color c, float i, float r, float vida) { Real.Luz(p, c, i, r, vida); Nota.Luz(p, c, i, r, vida); }
            public void Cinta(Vector3[] p, Color c, float ancho, float vida, float rev) { Real.Cinta(p, c, ancho, vida, rev); Nota.Cinta(p, c, ancho, vida, rev); }
            public void Malla(string f, Vector3 p, float g, float i, Vector3 a, Vector3 b, float vida, Color c, float s) { Real.Malla(f, p, g, i, a, b, vida, c, s); Nota.Malla(f, p, g, i, a, b, vida, c, s); }
            public void Sello(string t, Vector3 p, Vector3 n, float tam, float g, float vida, Color c) { Real.Sello(t, p, n, tam, g, vida, c); Nota.Sello(t, p, n, tam, g, vida, c); }
            public void Sonido(string id, Vector3 p) { }
        }

        static ParticleSystem.Particle[] bufer = new ParticleSystem.Particle[4000];

        public static IEnumerable<ParticleSystem> Sistemas()
        {
            if (VfxNucleo.Existe) foreach (var s in VfxNucleo.Actual.Capas) yield return s;
            if (NucleoMil.Existe) foreach (var s in NucleoMil.Actual.Sistemas) yield return s;
        }

        public static void Limpiar()
        {
            VfxNucleo.Actual.Limpiar();
            VfxNucleo.Actual.Tick(0.25f);        // vuelve a contar el presupuesto
            NucleoMil.Actual.Limpiar();
            PresupuestoDeEfectos.Contar();
        }

        static void Avanzar(float dt)
        {
            while (dt > 1e-5f)
            {
                float paso = Mathf.Min(dt, 0.05f);
                VfxNucleo.Actual.Tick(paso);
                NucleoMil.Actual.Tick(paso);
                foreach (var s in Sistemas()) if (s.particleCount > 0) s.Simulate(paso, false, false, false);
                dt -= paso;
            }
        }

        static InstanteFx[] Correr(FichaFx f, FamiliaFx receta, int variacion, LienzoDoble lienzo)
        {
            Limpiar();
            VfxNucleo.Actual.Azar = new System.Random(73 + variacion);
            lienzo.Real = LienzoNucleo.De(VfxNucleo.Actual);
            lienzo.Nota.Limpiar();
            var pedido = new PedidoFx(Vector3.zero, Vector3.up, 1f, null, null, variacion);
            var guion = Medicion.Guion(f);
            var r = new InstanteFx[DescriptorFx.Instantes];
            float reloj = 0f;
            int g = 0;
            for (int i = 0; i < r.Length; i++)
            {
                float hasta = f.Duracion * DescriptorFx.Momentos[i];
                while (g < guion.Count && guion[g].t <= hasta)
                {
                    Avanzar(guion[g].t - reloj);
                    reloj = guion[g].t;
                    lienzo.Nota.Ahora = reloj;
                    receta.Pintar(lienzo, f, guion[g].p, pedido, guion[g].fase);
                    g++;
                }
                Avanzar(hasta - reloj);
                reloj = hasta;
                r[i] = Muestrear(lienzo.Nota, hasta);
            }
            return r;
        }

        static InstanteFx Muestrear(LienzoCpu nota, float t)
        {
            var ins = new InstanteFx();
            nota.Muestrear(t, ins, false);
            foreach (var s in Sistemas())
            {
                int n = s.GetParticles(bufer);
                for (int i = 0; i < n; i++)
                {
                    var p = bufer[i];
                    var pos = p.position;
                    ins.Particulas++;
                    ins.Muestras.Add(new MuestraFx(pos.x, pos.y, pos.z, p.GetCurrentSize(s) * p.GetCurrentColor(s).a / 255f));
                }
            }
            return ins;
        }

        public static DescriptorFx Descriptor(FichaFx f, FamiliaFx receta)
        {
            var lienzo = new LienzoDoble();
            var corridas = new InstanteFx[DescriptorFx.Semillas][];
            for (int s = 0; s < corridas.Length; s++) corridas[s] = Correr(f, receta, s, lienzo);
            return DescriptorFx.De(f.Id, f.FirmaDePasos(), corridas);
        }
    }
}
