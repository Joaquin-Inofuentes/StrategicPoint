using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEditor.SceneManagement;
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

        [Coherencia("TOT-VFX-PRECALENTADO")]
        public static string TotVfx_Precalentado()
        {
            VfxMallas.Precalentar();
            var antes = VfxMallas.De(Forma.Sector, 80f);
            if (antes == null || VfxMallas.De(Forma.Sector, 80f) != antes) return "la malla de un cono no queda guardada";
            var escena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var muro = GameObject.CreatePrimitive(PrimitiveType.Cube);
            muro.name = "MuroNorte";
            int n = V.Precalentar(escena);
            if (n != 1) return "el nivel trae 1 colisionador y se clasificaron " + n;
            var c = muro.GetComponent<Collider>();
            muro.name = "Agua";   // si ya estaba clasificado, el nombre nuevo no se vuelve a leer
            return V.SuperficieDe(c) == SuperficieVfx.Concreto ? null : "el precalentado no dejo clasificado el colisionador";
        }

        // ---------- TOT-VFX-APAGADO: misma semilla con y sin efectos, mismo resultado, en cuatro modos ----------

        static int PedidosDeEfectos() => VfxModos.Pedidos + VfxAuto.Impactos + VfxAuto.Caidas + VfxAuto.Curaciones;

        // Lo mismo que hace Unity al entrar en Play: cada modulo vuelve sus estaticos al arranque. Sin esto una corrida
        // hereda cosas de la anterior y no se puede comparar.
        static void ReiniciarEstaticos()
        {
            foreach (var m in UnityEditor.TypeCache.GetMethodsWithAttribute<RuntimeInitializeOnLoadMethodAttribute>())
            {
                var a = (RuntimeInitializeOnLoadMethodAttribute)Attribute.GetCustomAttribute(m, typeof(RuntimeInitializeOnLoadMethodAttribute));
                if (a.loadType == RuntimeInitializeLoadType.SubsystemRegistration && m.GetParameters().Length == 0) m.Invoke(null, null);
            }
        }

        // Ademas hay contadores y relojes estaticos sin reinicio (ids de soldado, turno de tickeo, proximos avisos): se
        // fotografian antes de la primera corrida y se reponen antes de cada una.
        static List<(System.Reflection.FieldInfo, object)> FotoDeEstaticos()
        {
            var foto = new List<(System.Reflection.FieldInfo, object)>();
            foreach (var t in typeof(SP.Ai.WorldSimulationDriver).Assembly.GetTypes())
            {
                if (t.ContainsGenericParameters || t.Namespace == null || !t.Namespace.StartsWith("SP.")) continue;
                foreach (var c in t.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly))
                    if (!c.IsInitOnly && !c.IsLiteral && (c.FieldType.IsPrimitive || c.FieldType.IsEnum)) foto.Add((c, c.GetValue(null)));
            }
            return foto;
        }

        static List<(System.Reflection.FieldInfo, object)> estaticos;

        // Corre un modo con los puentes activos (o apagados) y devuelve la foto final de la simulacion.
        static string CorrerModo(Func<Action<float>, string> modo, bool apagado, out int pedidos)
        {
            bool antes = V.Apagado;
            ReiniciarEstaticos();
            if (estaticos == null) estaticos = FotoDeEstaticos();
            foreach (var (campo, valor) in estaticos) campo.SetValue(null, valor);
            V.Apagado = apagado;
            VfxModos.EnPrueba = VfxAuto.EnPrueba = true;
            bool enganchado = VfxAuto.Enganchado;
            VfxAuto.Soltar();
            if (!apagado) VfxAuto.Enganchar();
            int p0 = PedidosDeEfectos(), pasada = 0, mirados = 0;
            var azar = UnityEngine.Random.state;
            UnityEngine.Random.InitState(11);
            try
            {
                string foto = modo(dt =>
                {
                    if (apagado) return;
                    mirados += VfxVigia.Revisar(pasada++);
                    if (VfxNucleo.Existe) VfxNucleo.Actual.Tick(dt);
                });
                pedidos = PedidosDeEfectos() - p0 + mirados;
                return foto;
            }
            finally
            {
                UnityEngine.Random.state = azar;
                VfxAuto.Soltar();
                if (enganchado) VfxAuto.Enganchar();
                V.Apagado = antes;
                VfxModos.EnPrueba = VfxAuto.EnPrueba = false;
                if (VfxNucleo.Existe) UnityEngine.Object.DestroyImmediate(VfxNucleo.Actual.gameObject);
            }
        }

        static void Anotar(StringBuilder sb, Vector3 p, int vida) => sb.Append('|').Append(vida).Append('@').Append(p.x.ToString("R")).Append(',').Append(p.z.ToString("R"));

        static string ModoMoba(Action<float> efectos)
        {
            var s = new SimMoba(11, new[] { 0, 1, 2, 3, 4 }, new[] { 5, 6, 7, 0, 1 }, Dificultad.Normal, Dificultad.Normal);
            for (int i = 0; i < 6000 && !s.Ganador.HasValue; i++)
            {
                s.Paso(0.05f);
                foreach (var e in s.Eventos) VfxModos.Moba(e);
                s.Eventos.Clear();
                VfxModos.EstructurasMoba(s);
                efectos(0.05f);
            }
            var sb = new StringBuilder().Append(s.Tiempo).Append('|').Append(s.Azar.Next());
            foreach (var u in s.Unidades) sb.Append('|').Append(u.Id).Append(':').Append(u.Vida).Append('@').Append(u.Pos.x).Append(',').Append(u.Pos.y);
            return sb.ToString();
        }

        static void PasoDeSoldados(float dt)
        {
            Physics.SyncTransforms();
            SP.Ai.WorldSimulationDriver.Step(dt);
            foreach (var p in SP.Combat.Projectile.ActiveInstances.ToArray()) p.Tick(dt);
        }

        static string FotoDeSoldados(List<SP.Actors.Soldier> lista)
        {
            var sb = new StringBuilder().Append(lista.Count);
            foreach (var s in lista) Anotar(sb, s.transform.position, s.Health.Current);
            return sb.ToString();
        }

        static string ModoCampana(Action<float> efectos)
        {
            var escena = EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Nivel3.unity", OpenSceneMode.Single);
            SP.Red.Sesion.Reiniciar(); ActorRegistry.Clear();
            // Registro en el orden de la jerarquia: el de FindObjects cambia entre cargas y con el la simulacion.
            var lista = new List<SP.Actors.Soldier>();
            foreach (var raiz in escena.GetRootGameObjects()) lista.AddRange(raiz.GetComponentsInChildren<SP.Actors.Soldier>(true));
            foreach (var s in lista) ActorRegistry.Register(s);
            try
            {
                // La escuadra se planta junto al primer enemigo para que haya tiros.
                var enemigo = lista.Find(s => s.Team == SP.Combat.TeamId.Enemy);
                int k = 0;
                foreach (var s in lista)
                    if (s.Team == SP.Combat.TeamId.Player && enemigo != null) s.transform.position = enemigo.transform.position + new Vector3(-3f + 2f * k++, 0f, -12f);
                for (int i = 0; i < 400; i++) { PasoDeSoldados(0.1f); efectos(0.1f); }
                return FotoDeSoldados(lista);
            }
            finally
            {
                foreach (var p in SP.Combat.Projectile.ActiveInstances.ToArray()) UnityEngine.Object.DestroyImmediate(p.gameObject);
                ActorRegistry.Clear(); SP.Red.Sesion.Reiniciar();
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        static string ModoRts(Action<float> efectos)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<SP.Rts.RtsDirector>();
            BuilderRts.Asignar(d);
            try
            {
                d.Preparar(0);
                d.Comandantes.Clear();
                d.Comandantes.Add(new SP.Rts.RtsIA(d, SP.Combat.TeamId.Player, 2));
                d.Comandantes.Add(new SP.Rts.RtsIA(d, SP.Combat.TeamId.Enemy, 1));
                for (int i = 0; i < 2400 && !d.Terminada; i++)
                {
                    d.Avanzar(0.1f);
                    PasoDeSoldados(0.1f);
                    efectos(0.1f);
                }
                var sb = new StringBuilder().Append(d.Tiempo).Append('|').Append(d.Unidades.Count).Append('|').Append(d.Edificios.Count);
                foreach (var u in d.Unidades) Anotar(sb, u.Posicion, u.Salud != null ? u.Salud.Current : 0);
                foreach (var e in d.Edificios) Anotar(sb, e.Posicion, e.Salud.Current);
                return sb.ToString();
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                foreach (var p in SP.Combat.Projectile.ActiveInstances.ToArray()) UnityEngine.Object.DestroyImmediate(p.gameObject);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                ActorRegistry.Clear();
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
            }
        }

        static string ModoOlas(Action<float> efectos)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            bool bestiario = SP.Bestiario.BestiarioEnOlas.Activo;
            SP.Bestiario.BestiarioEnOlas.Activo = true;
            string foto = null;
            try
            {
                ConArena("Estacion", a =>
                {
                    a.Automatico = true;
                    for (int i = 0; i < 2400 && a.Estado != SP.Zombis.Olas.EstadoDeOlas.Terminada; i++) { a.Paso(0.05f); efectos(0.05f); }
                    var sb = new StringBuilder().Append(a.Tiempo).Append('|').Append(a.Ola).Append('|').Append(a.Bajas);
                    foreach (var s in a.Supervivientes) Anotar(sb, s.transform.position, s.Salud.Current);
                    foreach (var z in SP.Zombis.Infectado.Vivos) Anotar(sb, z.transform.position, z.Salud.Current);
                    foto = sb.ToString();
                    return null;
                });
                return foto;
            }
            finally
            {
                SP.Bestiario.BestiarioEnOlas.Activo = bestiario;
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        [Coherencia("TOT-VFX-APAGADO")]
        public static string TotVfx_Apagado()
        {
            var fallas = new List<string>();
            var resumen = new StringBuilder();
            foreach (var (nombre, modo) in new (string, Func<Action<float>, string>)[] { ("MOBA", ModoMoba), ("RTS", ModoRts), ("campaña (Nivel3)", ModoCampana), ("olas (Estacion)", ModoOlas) })
            {
                string sin = CorrerModo(modo, true, out int apagados);
                string con = CorrerModo(modo, false, out int pedidos);
                resumen.Append($" {nombre}: {pedidos} pedidos, foto de {sin.Length} caracteres;");
                if (apagados != 0) fallas.Add($"{nombre}: apagado y aun asi {apagados} pedidos");
                if (pedidos == 0) fallas.Add($"{nombre}: no se pidio ningun efecto, la prueba no prueba nada");
                if (con != sin)
                {
                    bool repite = CorrerModo(modo, true, out _) == sin;
                    fallas.Add(repite ? $"{nombre}: la simulacion cambia con los efectos" : $"{nombre}: la simulacion no se repite ni sin efectos (no se puede comparar)");
                }
            }
            UnityEngine.Debug.Log("[Coherencia] TOT-VFX-APAGADO" + resumen);
            return fallas.Count == 0 ? null : string.Join("; ", fallas);
        }

        // ---------- TOT-VFX-COSTO: en partida real, contra la medicion versionada ----------
        // La medicion necesita Play: la hace MedirVfxPares (efectos si/no alternados dentro de una misma partida) y se guarda
        // en este archivo. Pasa solo si el intervalo de 95 % de la diferencia pareada queda entero en 0,5 ms o menos Y el p95 del cuadro
        // no sube mas de 0,5 ms. Cada linea dice su commit, y Scripts/Vfx tiene que ser igual al de ese commit: si el modulo
        // cambia, hay que volver a medir. CPU sin dibujo, no dice nada de GPU.
        public const string MedicionDeCosto = "Docs/FASE_TOTAL/vfx_costo.tsv";
        static readonly string[] MedicionesDeCosto = { "operacion base", "operacion con_mil", "dominio base", "moba_tarde base" };

        [Coherencia("TOT-VFX-COSTO")]
        public static string TotVfx_Costo()
        {
            if (!System.IO.File.Exists(MedicionDeCosto)) return "no hay medicion " + MedicionDeCosto;
            var fallas = new List<string>();
            var vistas = new HashSet<string>();
            var lineas = System.IO.File.ReadAllLines(MedicionDeCosto);
            if (lineas.Length == 0 || !System.Text.RegularExpressions.Regex.IsMatch(lineas[0], @"^# medido sobre [0-9a-f]{7,} el \d{4}-\d{2}-\d{2}"))
                return "la medicion no dice sobre que commit ni cuando se hizo";
            foreach (var linea in lineas)
            {
                var c = linea.Split('\t');
                if (linea.StartsWith("#") || c.Length < 14 || c[0] == "escenario") continue;
                double N(int i) => double.Parse(c[i], System.Globalization.CultureInfo.InvariantCulture);
                string id = c[0] + " " + c[1];
                double mediana = N(3), bajo = N(4), alto = N(5);
                vistas.Add(id);
                if (!System.Text.RegularExpressions.Regex.IsMatch(c[13], "^[0-9a-f]{7,40}$") || !MedirVfxPares.VfxIgualA(c[13]))
                    fallas.Add($"{id}: medido sobre {c[13]}, que no tiene el Scripts/Vfx actual: volver a medir");
                double p95 = N(9) - N(8);
                if (p95 > 0.5) fallas.Add($"{id}: el p95 del cuadro sube {p95:F2} ms (tope 0,5)");
                UnityEngine.Debug.Log($"[Coherencia] TOT-VFX-COSTO {id}: {mediana:F3} ms [{bajo:F3} ; {alto:F3}], {c[2]} pares");
                // Guarda contra una medicion vacia: particulas casi siempre (la herramienta pone carga fija) y, con Mil, efectos suyos.
                if (N(10) < 90 || (c[1] == "con_mil" && N(12) < 1)) fallas.Add($"{id}: casi sin efectos ({c[10]} % de cuadros con particulas, {c[12]} mil), no prueba nada");
                if (bajo > 0.5) fallas.Add($"{id}: los efectos suman {mediana:F2} ms [{bajo:F2} ; {alto:F2}] (tope 0,5)");
                else if (alto > 0.5) fallas.Add($"{id}: no se distingue del tope: {mediana:F2} ms [{bajo:F2} ; {alto:F2}]");
            }
            foreach (var m in MedicionesDeCosto) if (!vistas.Contains(m)) fallas.Add("falta medir " + m);
            return fallas.Count == 0 ? null : string.Join("; ", fallas);
        }

        // Ademas del costo en partida: el modulo solo, con la carga al maximo (reloj + pedidos + particulas).
        [Coherencia("TOT-VFX-CARGA")]
        public static string TotVfx_Carga() => ConVfx(n =>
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
                UnityEngine.Debug.Log($"[Coherencia] TOT-VFX-CARGA mediana {mediana:F3} ms, p95 {p95:F3} ms, {vivas / tiempos.Count} particulas en promedio");
                return mediana <= 0.5 ? null : $"mediana {mediana:F3} ms (p95 {p95:F3}) sobre 0,5 ms";
            }
            finally { foreach (var u in unidades) UnityEngine.Object.DestroyImmediate(u.gameObject); }
        });
    }
}
