using System;
using System.Collections.Generic;
using System.Diagnostics;
using SP.Core;
using SP.Moba;
using Dificultad = SP.Moba.Dificultad;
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

        // Carga pesada sostenida: explosiones, habilidades, 40 unidades con estado, estelas y dos ambientes.
        static void CargaPesada(VfxNucleo n, List<Transform> unidades, int cuadro)
        {
            if (cuadro % 6 == 0) V.Explosion(ExplosionVfx.Media, new Vector3(cuadro % 17, 0f, cuadro % 11));
            if (cuadro % 9 == 0) V.Habilidad(HabilidadVfx.GolpeSuelo, new Vector3(cuadro % 7, 0f, 3f), 4f);
            V.Impacto(SuperficieVfx.Concreto, new Vector3(cuadro % 13, 0.5f, 2f), Vector3.up);
            if (cuadro % 30 == 0)
                for (int i = 0; i < unidades.Count; i++)
                    V.Estado(unidades[i], (EstadoVfx)(i % 14), 1f);
            foreach (var u in unidades) u.position += Vector3.right * 0.05f;
        }

        static List<Transform> Cargar(VfxNucleo n)
        {
            var unidades = new List<Transform>();
            for (int i = 0; i < 40; i++)
            {
                var t = new GameObject("U" + i).transform;
                t.position = new Vector3(i % 8, 0f, i / 8);
                unidades.Add(t);
            }
            for (int i = 0; i < 10; i++) V.Estela(unidades[i], (EstelaVfx)(i % 9));
            V.Ambiente(AmbienteVfx.Lluvia, Vector3.up * 4f, new Vector3(30f, 8f, 30f));
            V.Ambiente(AmbienteVfx.Ceniza, Vector3.up * 4f, new Vector3(30f, 8f, 30f));
            return unidades;
        }

        [Coherencia("TOT-VFX-TOPE")]
        public static string TotVfx_Tope() => ConVfx(n =>
        {
            var unidades = Cargar(n);
            try
            {
                for (int i = 0; i < 100; i++) V.Estela(unidades[i % 40], EstelaVfx.Fuego);
                int hijos = -1, pico = 0;
                for (int c = 0; c < 240; c++)
                {
                    CargaPesada(n, unidades, c);
                    for (int k = 0; k < 8; k++) V.Explosion(ExplosionVfx.Grande, new Vector3(k, 0f, 0f), 2f);
                    n.Simular(0.02f);
                    pico = Math.Max(pico, n.ParticulasVivas);
                    // Entre recuentos (0,2 s) el tope se cuida contando lo pedido, asi que nunca se pasa.
                    if (n.ParticulasVivas > VfxNucleo.TopeDeParticulas) return "cuadro " + c + ": " + n.ParticulasVivas + " particulas, tope " + VfxNucleo.TopeDeParticulas;
                    foreach (Capa capa in Enum.GetValues(typeof(Capa)))
                        if (n.Capas[(int)capa].particleCount > VfxNucleo.TopeDe(capa).Particulas) return capa + " pasa su tope declarado";
                    if (SP.Efectos.PresupuestoDeEfectos.ParticulasVivas < n.ParticulasVivas) return "las particulas no cuentan en el presupuesto global";
                    if (n.Seguidos.Activos > VfxNucleo.MaxSeguidos) return "seguidos " + n.Seguidos.Activos;
                    if (n.FigurasActivas > VfxNucleo.MaxFiguras || n.RayosActivos > VfxNucleo.MaxRayos || n.LucesActivas > VfxNucleo.MaxLuces || n.TextosActivos > VfxNucleo.MaxTextos) return "un pool se pasa";
                    if (c == 120) hijos = n.transform.childCount;
                }
                if (n.transform.childCount > VfxNucleo.MaxFiguras + VfxNucleo.MaxRayos + VfxNucleo.MaxLuces + VfxNucleo.MaxTextos + n.Capas.Length) return "demasiados objetos";
                UnityEngine.Debug.Log("[Coherencia] TOT-VFX-TOPE pico " + pico + " particulas, " + hijos + " objetos");
                return pico > 0 ? null : "no se emitio nada";
            }
            finally { foreach (var u in unidades) UnityEngine.Object.DestroyImmediate(u.gameObject); }
        });

        [Coherencia("TOT-VFX-AVISOS")]
        public static string TotVfx_Avisos()
        {
            var vistas = new Dictionary<string, SP.Bestiario.Ataque>();
            foreach (SP.Bestiario.Ataque a in Enum.GetValues(typeof(SP.Bestiario.Ataque)))
            {
                var f = VfxModos.FirmaDeAviso(a);
                var clave = f.Forma + " " + ColorUtility.ToHtmlStringRGB(f.Color);
                if (vistas.TryGetValue(clave, out var otro)) return a + " avisa igual que " + otro;
                vistas[clave] = a;
            }
            return vistas.Count == 12 ? null : "se esperaban 12 avisos, hay " + vistas.Count;
        }

        [Coherencia("TOT-VFX-HISTORIA")]
        public static string TotVfx_Historia()
        {
            var escena = SP.Historia.EscenaDeHistoria.Abrir(SP.Historia.GuionDeCampana.Capitulos[0], SP.Historia.Momento.Antes);
            var go = new GameObject("vfxh");
            try
            {
                var h = go.AddComponent<VfxHistoria>();
                h.Tick(0.1f, escena);
                if (h.Piezas == 0 || h.Piezas > VfxHistoria.MaxPiezas) return "piezas " + h.Piezas + " (tope " + VfxHistoria.MaxPiezas + ")";
                for (int i = 0; i < 40; i++) h.Tick(0.1f, escena);
                if (h.Piezas > VfxHistoria.MaxPiezas) return "crece con el tiempo";
                foreach (var img in h.Lienzo.GetComponentsInChildren<UnityEngine.UI.Image>())
                {
                    if (img.raycastTarget) return img.name + " se come los clics";
                    if (img.name != "Linea" && img.color.a > VfxHistoria.AlfaMaximoDeClima + 0.001f) return img.name + " tapa demasiado: " + img.color.a;
                }
                h.Tick(0.1f, null);
                return h.Lienzo.enabled ? "no se apaga al cerrar la escena" : null;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
                if (escena != null) UnityEngine.Object.DestroyImmediate(escena.gameObject);
            }
        }

        // La misma partida MOBA con el puente de efectos escuchando y con -vfxoff tiene que terminar igual.
        static string PartidaMobaConEfectos(bool apagado, out int pedidos)
        {
            bool antes = V.Apagado;
            V.Apagado = apagado;
            VfxModos.EnPrueba = true;
            int p0 = VfxModos.Pedidos;
            try
            {
                var s = new SimMoba(11, new[] { 0, 1, 2, 3, 4 }, new[] { 5, 6, 7, 0, 1 }, Dificultad.Normal, Dificultad.Normal);
                for (int i = 0; i < 6000 && !s.Ganador.HasValue; i++)
                {
                    s.Paso(0.05f);
                    foreach (var e in s.Eventos) VfxModos.Moba(e);
                    s.Eventos.Clear();
                    VfxModos.EstructurasMoba(s);
                    if (!apagado && VfxNucleo.Existe) VfxNucleo.Actual.Tick(0.05f);
                }
                var sb = new System.Text.StringBuilder().Append(s.Tiempo).Append('|').Append(s.Azar.Next());
                foreach (var u in s.Unidades) sb.Append('|').Append(u.Id).Append(':').Append(u.Vida).Append('@').Append(u.Pos.x).Append(',').Append(u.Pos.y);
                pedidos = VfxModos.Pedidos - p0;
                return sb.ToString();
            }
            finally
            {
                V.Apagado = antes;
                VfxModos.EnPrueba = false;
                if (VfxNucleo.Existe) UnityEngine.Object.DestroyImmediate(VfxNucleo.Actual.gameObject);
            }
        }

        [Coherencia("TOT-VFX-APAGADO")]
        public static string TotVfx_Apagado()
        {
            string con = PartidaMobaConEfectos(false, out int pedidos);
            string sin = PartidaMobaConEfectos(true, out int pedidosApagado);
            if (pedidos == 0) return "la partida no pidio ningun efecto: la prueba no prueba nada";
            if (pedidosApagado != 0) return "con -vfxoff se pidieron " + pedidosApagado + " efectos";
            if (con != sin) return "la simulacion cambia con los efectos";
            bool antes = V.Apagado;
            V.Apagado = true;
            try
            {
                if (VfxNucleo.Existe) UnityEngine.Object.DestroyImmediate(VfxNucleo.Actual.gameObject);
                V.Explosion(Vector3.zero);
                V.AvisoCircular(Vector3.zero, 2f, 1f);
                V.Rayo(Vector3.zero, Vector3.one);
                V.Caida(Vector3.zero);
                VfxUi.Golpe();
                if (VfxNucleo.Existe) return "apagado y aun asi crea objetos";
            }
            finally { V.Apagado = antes; }
            UnityEngine.Debug.Log("[Coherencia] TOT-VFX-APAGADO " + pedidos + " pedidos, mismo estado final");
            return null;
        }

        // Costo de CPU del hilo principal (reloj + pedidos + simulacion de particulas) con la carga al maximo. No mide el dibujo.
        [Coherencia("TOT-VFX-COSTO")]
        public static string TotVfx_Costo() => ConVfx(n =>
        {
            var unidades = Cargar(n);
            try
            {
                var tiempos = new List<double>();
                var reloj = new Stopwatch();
                const float dt = 1f / 60f;
                long vivas = 0;
                for (int c = 0; c < 600; c++)
                {
                    reloj.Restart();
                    CargaPesada(n, unidades, c);
                    n.Tick(dt);
                    foreach (var ps in n.Capas) ps.Simulate(dt, false, false, false);
                    reloj.Stop();
                    if (c >= 120) { tiempos.Add(reloj.Elapsed.TotalMilliseconds); vivas += n.ParticulasVivas; }
                }
                tiempos.Sort();
                double mediana = tiempos[tiempos.Count / 2], p95 = tiempos[tiempos.Count * 95 / 100];
                UnityEngine.Debug.Log($"[Coherencia] TOT-VFX-COSTO mediana {mediana:F3} ms, p95 {p95:F3} ms, {vivas / tiempos.Count} particulas en promedio");
                return mediana <= 0.5 ? null : $"mediana {mediana:F3} ms (p95 {p95:F3}) sobre 0,5 ms";
            }
            finally { foreach (var u in unidades) UnityEngine.Object.DestroyImmediate(u.gameObject); }
        });
    }
}
