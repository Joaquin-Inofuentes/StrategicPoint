using System;
using SP.Vfx;
using UnityEngine;
using V = SP.Vfx.Vfx;

namespace SP.EditorTools
{
    // COH-VFX: presupuesto, limpieza, datos invalidos y que nada ciegue (sin modo Play).
    public static partial class ChecksCoherencia
    {
        static string ConVfx(Func<VfxNucleo, string> prueba)
        {
            var n = VfxNucleo.Actual;
            try { n.Limpiar(); return prueba(n); }
            finally { UnityEngine.Object.DestroyImmediate(n.gameObject); }
        }

        [Coherencia("COH-VFX-01")]
        public static string Vfx01_TodoSeEmiteYSeApaga() => ConVfx(n =>
        {
            foreach (var pagina in VfxGaleriaDemo.Paginas())
                foreach (var puesto in pagina.Item2)
                {
                    n.Limpiar();
                    puesto.Lanzar(Vector3.zero);
                    n.Simular(0.04f);
                    if (n.ParticulasVivas + n.FigurasActivas + n.RayosActivos + n.TextosActivos == 0) return puesto.Nombre + " no muestra nada";
                    if (pagina.Item1 == "explosiones" || pagina.Item1 == "impactos")
                        if (n.ParticulasVivas == 0) return puesto.Nombre + " no deja particulas";
                    n.Simular(6f, 0.1f);
                    int quedan = n.ParticulasVivas + n.FigurasActivas + n.RayosActivos + n.LucesActivas + n.TextosActivos;
                    if (quedan != 0) return puesto.Nombre + " deja " + quedan + " cosas vivas";
                }
            return null;
        });

        [Coherencia("COH-VFX-02")]
        public static string Vfx02_Presupuesto() => ConVfx(n =>
        {
            for (int i = 0; i < 200; i++)
            {
                V.Explosion(ExplosionVfx.Grande, new Vector3(i % 10, 0f, i / 10), 1.5f);
                V.Habilidad(HabilidadVfx.OndaDeChoque, Vector3.zero, 4f);
                V.Numero(Vector3.zero, i);
                V.Rayo(Vector3.zero, Vector3.one * 3f);
            }
            n.Simular(0.04f);
            if (n.ParticulasVivas > VfxNucleo.TopeDeParticulas) return "particulas " + n.ParticulasVivas + " sobre el tope";
            if (n.FigurasActivas > VfxNucleo.MaxFiguras || n.RayosActivos > VfxNucleo.MaxRayos || n.LucesActivas > VfxNucleo.MaxLuces || n.TextosActivos > VfxNucleo.MaxTextos) return "un pool se pasa de tope";
            int hijos = n.transform.childCount;
            for (int i = 0; i < 50; i++) { V.Explosion(Vector3.zero); V.Numero(Vector3.zero, 1); }
            if (n.transform.childCount != hijos) return "con los pools llenos se siguen creando objetos";
            return null;
        });

        [Coherencia("COH-VFX-03")]
        public static string Vfx03_DatosInvalidos() => ConVfx(n =>
        {
            var nan = new Vector3(float.NaN, 0f, 0f);
            V.Impacto(SuperficieVfx.Metal, nan, Vector3.up);
            V.Explosion(nan);
            V.Explosion(ExplosionVfx.Media, Vector3.zero, float.NaN);
            V.Rayo(nan, Vector3.zero);
            V.AvisoCircular(nan, 3f, 1f);
            V.Numero(nan, 3);
            V.Habilidad(HabilidadVfx.GolpeSuelo, Vector3.zero, float.PositiveInfinity);
            V.Impacto(SuperficieVfx.Tierra, Vector3.zero, Vector3.zero);
            n.Simular(0.1f);
            var particulas = new ParticleSystem.Particle[1000];
            foreach (var ps in n.Capas)
            {
                int c = ps.GetParticles(particulas);
                for (int i = 0; i < c; i++)
                    if (!VfxNucleo.Valido(particulas[i].position) || !VfxNucleo.Valido(particulas[i].velocity)) return "particula con NaN en " + ps.name;
            }
            foreach (Forma f in Enum.GetValues(typeof(Forma)))
                foreach (var v in VfxMallas.De(f).vertices)
                    if (!VfxNucleo.Valido(v)) return "malla " + f + " con vertice invalido";
            return null;
        });

        [Coherencia("COH-VFX-04")]
        public static string Vfx04_NoCiega() => ConVfx(n =>
        {
            V.Explosion(ExplosionVfx.Grande, Vector3.zero, 50f);
            V.Explosion(ExplosionVfx.Electrica, Vector3.zero, 50f);
            foreach (var l in n.GetComponentsInChildren<Light>(true))
                if (l.enabled && (l.intensity > VfxNucleo.LuzMaxima || l.range > 14f)) return "luz excesiva: " + l.intensity + " / " + l.range;
            foreach (var r in n.GetComponentsInChildren<ParticleSystemRenderer>(true))
                if (r.maxParticleSize > 0.251f) return r.name + " puede tapar " + r.maxParticleSize + " de la pantalla";
            n.Simular(0.02f);
            var p = new ParticleSystem.Particle[400];
            var brillo = n.Capas[(int)Capa.Brillo];
            int c = brillo.GetParticles(p);
            for (int i = 0; i < c; i++)
                if (p[i].startColor.a > 255 * VfxNucleo.AlfaMaximoDeBrillo + 1 || p[i].startSize > 6f) return "destello sin tope";
            var ui = VfxUi.Actual;
            try
            {
                VfxUi.Borde(Color.red, 100f);
                if (ui.AlfaDeBorde > VfxUi.AlfaMaximoDeBorde + 0.001f) return "el borde de dano pasa el tope";
                ui.Tick(2f);
                if (ui.AlfaDeBorde > 0f) return "el borde de dano no se va";
            }
            finally { UnityEngine.Object.DestroyImmediate(ui.gameObject); }
            return null;
        });

        [Coherencia("COH-VFX-05")]
        public static string Vfx05_EstadosEstelasYContexto() => ConVfx(n =>
        {
            var u = new GameObject("Unidad").transform;
            try
            {
                foreach (EstadoVfx e in Enum.GetValues(typeof(EstadoVfx)))
                {
                    n.Limpiar();
                    V.Estado(u, e, 1f);
                    V.Estado(u, e, 1f);
                    if (n.Seguidos.Activos != 1) return e + " se duplica al reaplicar";
                    n.Simular(0.9f, 0.05f);
                    if (n.ParticulasVivas + n.FigurasActivas + n.RayosActivos == 0) return e + " no se ve";
                    n.Simular(0.3f, 0.05f);
                    if (n.Seguidos.Activos != 0) return e + " no vence";
                }
                foreach (EstelaVfx t in Enum.GetValues(typeof(EstelaVfx)))
                {
                    n.Limpiar();
                    int id = V.Estela(u, t);
                    for (int i = 0; i < 10; i++) { u.position += Vector3.right * 0.5f; n.Simular(0.02f); }
                    if (n.ParticulasVivas == 0) return "estela " + t + " vacia";
                    V.Quitar(id);
                    if (n.Seguidos.Activos != 0) return "Quitar no quita";
                }
                foreach (AmbienteVfx a in Enum.GetValues(typeof(AmbienteVfx)))
                {
                    n.Limpiar();
                    V.Ambiente(a, Vector3.up * 3f, new Vector3(10f, 4f, 10f));
                    n.Simular(0.5f, 0.05f);
                    if (n.ParticulasVivas == 0) return "ambiente " + a + " vacio";
                }
                if (V.SuperficiePorNombre("MuroNorte") != SuperficieVfx.Concreto) return "MuroNorte no es concreto";
                if (V.SuperficiePorNombre("M_Arena_01") != SuperficieVfx.Arena) return "M_Arena_01 no es arena";
                if (V.SuperficiePorNombre("inferior") != SuperficieVfx.Tierra) return "inferior no deberia ser un rio";
                return null;
            }
            finally { UnityEngine.Object.DestroyImmediate(u.gameObject); }
        });
    }
}
