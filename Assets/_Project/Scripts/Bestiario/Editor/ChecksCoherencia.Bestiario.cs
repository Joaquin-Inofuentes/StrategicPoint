using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.AI;
using SP.Bestiario;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // ------------------------------------------------------------ datos
        [Coherencia("COH-BES-01 bestiario: mas de 100 tipos con nombre, descripcion y counter, 8 por familia")]
        static List<string> BestiarioDatos()
        {
            var f = new List<string>();
            var t = CatalogoDeEnemigos.Todos;
            if (t.Count <= 100) f.Add("solo " + t.Count);
            if (t.Select(x => x.Id).Distinct().Count() != t.Count) f.Add("ids repetidos");
            if (t.Select(x => x.Nombre).Distinct().Count() != t.Count) f.Add("nombres repetidos");
            if (t.Select(x => x.Lema).Distinct().Count() != t.Count) f.Add("lemas repetidos");
            if (t.Count != PantallaDeBestiario.Familias.Length * 8) f.Add("la pantalla espera 8 por familia");
            foreach (var x in t)
            {
                if ((int)x.Silueta != x.Indice / 8) f.Add(x.Id + " fuera de su familia");
                if (!CuerpoDeBestiario.Paletas.ContainsKey(x.Paleta)) f.Add(x.Id + " paleta " + x.Paleta);
                if (x.Nombre.Length < 3 || x.Descripcion.Length < 60 || x.Counter.Length < 30) f.Add(x.Id + " sin texto");
            }
            return f;
        }

        [Coherencia("COH-BES-02 bestiario: ningun par comparte mecanica (difieren en 2 modulos o mas) ni silueta+paleta ni silueta+adorno")]
        static List<string> BestiarioDistintos()
        {
            var f = new List<string>();
            var t = CatalogoDeEnemigos.Todos;
            for (int i = 0; i < t.Count; i++)
                for (int j = i + 1; j < t.Count; j++)
                {
                    var a = t[i]; var b = t[j];
                    int distintos = (a.Locomocion != b.Locomocion ? 1 : 0) + (a.Ataque != b.Ataque ? 1 : 0) + (a.Defensa != b.Defensa ? 1 : 0) + (a.Habilidad != b.Habilidad ? 1 : 0) + (a.Muerte != b.Muerte ? 1 : 0);
                    if (distintos < 2) f.Add($"{a.Id}/{b.Id} mecanica casi igual ({a.Mecanica})");
                    if (a.Silueta == b.Silueta && a.Paleta == b.Paleta) f.Add($"{a.Id}/{b.Id} misma silueta y paleta");
                    if (a.Silueta == b.Silueta && a.Adorno == b.Adorno) f.Add($"{a.Id}/{b.Id} misma silueta y adorno");
                }
            return f;
        }

        [Coherencia("COH-BES-03 bestiario: los 112 modelos armados difieren en forma y en forma+color")]
        static List<string> BestiarioModelos()
        {
            var f = new List<string>();
            var formas = new Dictionary<string, string>();
            var colores = new Dictionary<string, string>();
            var raiz = new GameObject("modelos").transform;
            foreach (var x in CatalogoDeEnemigos.Todos)
            {
                var c = CuerpoDeBestiario.Armar(x, raiz);
                var forma = new StringBuilder(); var color = new SortedSet<string>(StringComparer.Ordinal);
                var renderers = c.Raiz.GetComponentsInChildren<MeshRenderer>();
                foreach (var r in renderers)
                {
                    var p = c.Raiz.InverseTransformPoint(r.transform.position);
                    forma.Append(r.GetComponent<MeshFilter>().sharedMesh.name).Append('@').Append(p.ToString("F2")).Append(';');
                    color.Add(ColorUtility.ToHtmlStringRGB(r.sharedMaterial.GetColor("_BaseColor")));
                }
                if (renderers.Length < 8) f.Add(x.Id + " con " + renderers.Length + " piezas");
                if (c.Alto < 0.6f || c.Alto > 3f || c.Ojos.Count == 0) f.Add(x.Id + " alto " + c.Alto + " ojos " + c.Ojos.Count);
                string k = forma.ToString();
                if (formas.TryGetValue(k, out var otro)) f.Add($"{x.Id}/{otro} misma forma"); else formas[k] = x.Id;
                k += string.Join(",", color);
                if (colores.TryGetValue(k, out otro)) f.Add($"{x.Id}/{otro} misma forma y color"); else colores[k] = x.Id;
                UnityEngine.Object.DestroyImmediate(c.Raiz.gameObject);
            }
            return f;
        }

        [Coherencia("COH-BES-04 bestiario: cada mecanica base la usa algun tipo")]
        static List<string> BestiarioModulos()
        {
            var f = new List<string>();
            var t = CatalogoDeEnemigos.Todos;
            void Ver<T>(Func<FichaDeEnemigo, T> de, string[] textos) where T : Enum
            {
                var valores = (T[])Enum.GetValues(typeof(T));
                if (valores.Length != textos.Length) f.Add(typeof(T).Name + " sin texto para todos");
                foreach (var v in valores) if (!t.Any(x => de(x).Equals(v))) f.Add(typeof(T).Name + "." + v + " sin usar");
            }
            Ver(x => x.Locomocion, TextosDeModulo.Locomocion); Ver(x => x.Ataque, TextosDeModulo.Ataque); Ver(x => x.Defensa, TextosDeModulo.Defensa);
            Ver(x => x.Habilidad, TextosDeModulo.Habilidad); Ver(x => x.Muerte, TextosDeModulo.Muerte);
            return f;
        }

        // ------------------------------------------------------------ sala de pruebas
        sealed class Sala : IDisposable
        {
            public readonly Transform Raiz;
            public readonly List<SupervivienteZombi> Objetivos = new List<SupervivienteZombi>();
            public int Dano, Crias;
            NavMeshDataInstance malla;
            NavMeshData datos;
            static int cerradas;
            int indice;
            public int Semilla { set => indice = value; }   // corre los id (y con ellos los desfases) de los bichos

            public Sala(Action<Transform> obstaculos = null)   // los obstaculos entran en la malla de navegacion
            {
                Sesion.Reiniciar(); Infectado.Vivos.Clear(); CampoDePeligros.Limpiar();
                CampoDePeligros.AlPedirCrias = (p, n) => Crias += n;
                Raiz = new GameObject("Sala").transform;
                var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piso.transform.SetParent(Raiz, false); piso.transform.position = new Vector3(0f, -0.5f, 0f); piso.transform.localScale = new Vector3(60f, 1f, 60f);
                obstaculos?.Invoke(Raiz);
                Physics.SyncTransforms();
                var fuentes = new List<NavMeshBuildSource>();
                NavMeshBuilder.CollectSources(Raiz, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
                datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(70f, 10f, 70f)), Vector3.zero, Quaternion.identity);
                malla = NavMesh.AddNavMeshData(datos);
            }

            // El superviviente queda mirando para el otro lado (los que acechan avanzan).
            public SupervivienteZombi Superviviente(Vector3 pos)
            {
                var go = new GameObject("Blanco" + Objetivos.Count);
                go.transform.SetParent(Raiz, false); go.transform.SetPositionAndRotation(pos + Vector3.up, Quaternion.Euler(0f, 180f, 0f));
                var cc = go.AddComponent<CharacterController>(); cc.height = 2f; cc.radius = 0.3f;
                var s = go.AddComponent<SupervivienteZombi>();
                s.Jugador = Objetivos.Count; s.SeLevantaSolo = false; s.Preparar();
                Objetivos.Add(s);
                Physics.SyncTransforms();
                return s;
            }

            public InfectadoDeBestiario Bicho(FichaDeEnemigo f, Vector3 pos)
            {
                var z = InfectadoDeBestiario.Crear(Raiz, f, indice++);
                z.Aparecer(pos);
                z.transform.rotation = Quaternion.LookRotation(Vector3.back);
                Physics.SyncTransforms();
                return z;
            }

            // Un paso de todos; los supervivientes se curan y lo que perdieron se suma a Dano.
            public void Paso(float dt = 0.1f)
            {
                Physics.SyncTransforms();
                for (int i = 0; i < Infectado.Vivos.Count; i++) Infectado.Vivos[i].Paso(dt, Objetivos);
                CampoDePeligros.Paso(dt, Objetivos);
                foreach (var s in Objetivos)
                {
                    int falta = s.Salud.MaxHealth - s.Salud.Current;
                    if (falta <= 0) continue;
                    Dano += falta;
                    if (s.Salud.IsAlive) s.Salud.Heal(falta); else s.Salud.Initialize(s.Salud.ActorId, SupervivienteZombi.VidaMaxima);
                }
            }

            public void Correr(float segundos) { for (float t = 0f; t < segundos; t += 0.1f) Paso(); }

            public void Dispose()
            {
                CampoDePeligros.Limpiar(); Infectado.Vivos.Clear();
                if (malla.valid) malla.Remove();
                UnityEngine.Object.DestroyImmediate(Raiz.gameObject);
                if (datos != null) UnityEngine.Object.DestroyImmediate(datos);
                // Miles de arenas seguidas (BuscarVariantes) agotaban la memoria con las mallas que quedaban sueltas.
                if (++cerradas % 500 == 0) UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate();
                Sesion.Reiniciar();
            }
        }

        static FichaDeEnemigo Prueba(Locomocion l = Locomocion.Camina, Ataque a = Ataque.Zarpa, Defensa d = Defensa.Nada, Habilidad h = Habilidad.Ninguna, Muerte m = Muerte.Cae, Silueta s = Silueta.Encorvado) =>
            new FichaDeEnemigo { Id = "prueba", Nombre = "Prueba", Lema = "", Paleta = "cal", Silueta = s, Locomocion = l, Ataque = a, Defensa = d, Habilidad = h, Muerte = m };

        static void Matar(Infectado z) => z.Salud.TakeDamage(z.Salud.Current, -1);

        [Coherencia("COH-BES-05 bestiario: los 112 llegan a lastimar a un blanco quieto")]
        static List<string> BestiarioAtacan()
        {
            var f = new List<string>();
            foreach (var x in CatalogoDeEnemigos.Todos)
                using (var s = new Sala())
                {
                    s.Superviviente(Vector3.zero);
                    s.Bicho(x, new Vector3(0f, 0f, 8f));
                    for (float t = 0f; t < 30f && s.Dano == 0; t += 0.1f) s.Paso();
                    if (s.Dano == 0) f.Add($"{x.Id} ({x.Mecanica}) no hizo dano");
                }
            return f;
        }

        [Coherencia("COH-BES-06 bestiario: los 112 mueren a tiros y se pueden retirar")]
        static List<string> BestiarioMueren()
        {
            var f = new List<string>();
            foreach (var x in CatalogoDeEnemigos.Todos)
                using (var s = new Sala())
                {
                    s.Superviviente(new Vector3(0f, 0f, -20f));
                    var z = s.Bicho(x, new Vector3(0f, 0f, 8f));
                    float t = 0f;
                    for (; t < 60f && (z.Salud.IsAlive || z.PorVolver || z.Muerto < HordaZombi.SegundosDeCuerpoEnElPiso); t += 0.12f)
                    {
                        if (z.Salud.IsAlive) z.Salud.TakeDamage(z.Mitigar(34, z.transform.position - z.transform.forward * 3f + Vector3.up), -1);
                        s.Paso(0.12f);
                    }
                    if (t >= 60f) f.Add($"{x.Id} no muere ({z.Salud.Current}/{z.Salud.MaxHealth})");
                    z.Retirar();
                    if (z.gameObject.activeSelf || Infectado.Vivos.Contains(z)) f.Add(x.Id + " no se retira");
                }
            return f;
        }

        [Coherencia("COH-BES-07 bestiario: las 13 formas de moverse se comportan distinto")]
        static List<string> BestiarioMovimiento()
        {
            var f = new List<string>();
            void Ver(Locomocion l, Func<Sala, InfectadoDeBestiario, bool> ok, float distancia = 14f, Ataque a = Ataque.Zarpa)
            {
                using (var s = new Sala())
                {
                    s.Superviviente(Vector3.zero);
                    var z = s.Bicho(Prueba(l, a), new Vector3(0f, 0f, distancia));
                    if (!ok(s, z)) f.Add(l + " no hace lo suyo (" + z.transform.position + ")");
                }
            }
            float Recorre(Sala s, InfectadoDeBestiario z, float seg) { var a = z.transform.position; s.Correr(seg); return Vector3.Distance(a, z.transform.position); }
            bool Alguna(Sala s, InfectadoDeBestiario z, float seg, Func<Vector3, bool> pasa)
            {
                var antes = z.transform.position;
                for (float t = 0f; t < seg; t += 0.1f) { s.Paso(); if (pasa(antes)) return true; antes = z.transform.position; }
                return false;
            }
            Ver(Locomocion.Camina, (s, z) => { float d = Recorre(s, z, 2f); return d > 4f && d < 8f; });
            Ver(Locomocion.Corre, (s, z) => { float a = Recorre(s, z, 0.5f); s.Correr(1f); return Recorre(s, z, 0.5f) > a * 1.4f; }, 25f);
            Ver(Locomocion.Salta, (s, z) => Alguna(s, z, 4f, _ => z.transform.position.y > 1.5f), 10f);
            Ver(Locomocion.Repta, (s, z) => z.GetComponent<CapsuleCollider>().height <= 0.81f && Recorre(s, z, 1f) > 1f);
            Ver(Locomocion.Embiste, (s, z) => Alguna(s, z, 5f, a => Vector3.Distance(a, z.transform.position) > 0.8f), 12f);
            Ver(Locomocion.Zigzag, (s, z) => Alguna(s, z, 4f, _ => Mathf.Abs(z.transform.position.x) > 0.8f), 20f);
            Ver(Locomocion.Parpadea, (s, z) => Alguna(s, z, 4f, a => Vector3.Distance(a, z.transform.position) > 3f));
            Ver(Locomocion.Flota, (s, z) =>
            {
                var muro = GameObject.CreatePrimitive(PrimitiveType.Cube);   // barricada baja: la pasa por arriba
                muro.transform.SetParent(s.Raiz, false); muro.transform.position = new Vector3(0f, 0.6f, 7f); muro.transform.localScale = new Vector3(6f, 1.2f, 0.4f);
                s.Correr(3f);
                return z.transform.position.z < 6f && z.transform.Find("Modelo").localPosition.y > 0.3f && BestiarioEnOlas.PasaPorArriba(z);
            });
            Ver(Locomocion.Cava, (s, z) => { s.Correr(0.3f); bool abajo = z.BajoTierra && z.Ignorable && !z.GetComponent<Collider>().enabled; s.Correr(5f); return abajo && !z.BajoTierra && z.GetComponent<Collider>().enabled; });
            Ver(Locomocion.Acecha, (s, z) =>
            {
                float libre = Recorre(s, z, 1f);
                s.Objetivos[0].transform.rotation = Quaternion.identity;   // ahora lo miran (+Z)
                return Recorre(s, z, 1f) < libre * 0.35f;
            }, 20f);
            Ver(Locomocion.Rueda, (s, z) =>
            {
                s.Correr(2f);
                s.Objetivos[0].Teletransportar(new Vector3(0f, 1f, 25f));   // queda a su espalda: la inercia lo sigue llevando
                float a = z.transform.position.z; s.Correr(0.5f);
                return z.transform.position.z < a - 0.5f;
            }, 20f);
            Ver(Locomocion.Fijo, (s, z) => Recorre(s, z, 3f) < 0.01f);
            Ver(Locomocion.Anida, (s, z) =>
            {
                bool quieto = Recorre(s, z, 3f) < 0.01f && z.Dormido;
                z.Salud.TakeDamage(5, -1); s.Correr(InfectadoDeBestiario.KitDeAviso + 0.2f);
                return quieto && !z.Dormido && Recorre(s, z, 1f) > 2f;
            });
            return f;
        }

        [Coherencia("COH-BES-08 bestiario: los 12 ataques tienen su efecto")]
        static List<string> BestiarioAtaques()
        {
            var f = new List<string>();
            void Ver(Ataque a, float distancia, Func<Sala, InfectadoDeBestiario, SupervivienteZombi, bool> ok, Locomocion l = Locomocion.Fijo)
            {
                using (var s = new Sala())
                {
                    var o = s.Superviviente(Vector3.zero);
                    var z = s.Bicho(Prueba(l, a), new Vector3(0f, 0f, distancia));
                    if (!ok(s, z, o)) f.Add(a + " sin efecto (dano " + s.Dano + ", golpes " + z.Golpes + ")");
                }
            }
            void Hasta(Sala s, InfectadoDeBestiario z) { for (int i = 0; i < 100 && z.Golpes == 0; i++) s.Paso(); }
            Ver(Ataque.Zarpa, 1.2f, (s, z, o) => { s.Correr(0.3f); bool avisa = s.Dano == 0; Hasta(s, z); return avisa && s.Dano >= 8; });
            Ver(Ataque.Mazazo, 2f, (s, z, o) => { var otro = s.Superviviente(new Vector3(1.5f, 0f, 2f)); Hasta(s, z); s.Paso(); return s.Dano >= 40; });
            Ver(Ataque.Escupe, 10f, (s, z, o) =>
            {
                Hasta(s, z);
                if (!CampoDePeligros.Activos.Any(p => p.Tipo == TipoDePeligro.Proyectil)) return false;
                o.Teletransportar(new Vector3(4f, 1f, 0f));   // de costado: erra
                s.Correr(1.5f);
                return s.Dano == 0;
            });
            Ver(Ataque.Estalla, 1.8f, (s, z, o) => { Hasta(s, z); s.Paso(); return !z.Salud.IsAlive && s.Dano >= 30; });
            Ver(Ataque.Cable, 9f, (s, z, o) =>
            {
                Hasta(s, z);
                float d = Vector3.Distance(o.transform.position, z.transform.position);
                bool agarrado = o.AgarradoPor == z;
                s.Correr(1f);
                bool arrastra = Vector3.Distance(o.transform.position, z.transform.position) < d - 1f;
                z.Salud.TakeDamage(40, -1); s.Paso();
                return agarrado && arrastra && o.AgarradoPor == null;
            });
            Ver(Ataque.Rayo, 12f, (s, z, o) =>
            {
                var muro = GameObject.CreatePrimitive(PrimitiveType.Cube);
                muro.transform.SetParent(s.Raiz, false); muro.transform.position = new Vector3(0f, 2f, 6f); muro.transform.localScale = new Vector3(8f, 4f, 0.5f);
                s.Correr(3f); bool tapado = s.Dano == 0;
                UnityEngine.Object.DestroyImmediate(muro);
                Hasta(s, z); s.Paso();
                return tapado && s.Dano >= 16;
            });
            Ver(Ataque.Lluvia, 10f, (s, z, o) => { Hasta(s, z); bool marca = CampoDePeligros.Activos.Any(p => p.Tipo == TipoDePeligro.Marca); o.Teletransportar(new Vector3(6f, 1f, 0f)); s.Correr(2f); return marca && s.Dano == 0; });
            Ver(Ataque.Rocia, 5f, (s, z, o) => { Hasta(s, z); s.Correr(2f); return CampoDePeligros.Activos.Any(p => p.Tipo == TipoDePeligro.Charco) && s.Dano >= 8; });
            Ver(Ataque.Grito, 4f, (s, z, o) => { Hasta(s, z); return o.transform.position.z < -0.8f; });
            Ver(Ataque.Drena, 1.3f, (s, z, o) => { z.Salud.TakeDamage(50, -1); int v = z.Salud.Current; Hasta(s, z); s.Paso(); return z.Salud.Current > v && s.Dano > 0; });
            Ver(Ataque.Topetazo, 1.4f, (s, z, o) => { Hasta(s, z); return o.transform.position.z < -1.5f; });
            Ver(Ataque.Rafaga, 1.2f, (s, z, o) => { Hasta(s, z); int golpes = 0, antes = s.Dano; for (int i = 0; i < 12; i++) { s.Paso(); if (s.Dano > antes) golpes++; antes = s.Dano; } return golpes == 3; });
            return f;
        }

        [Coherencia("COH-BES-09 bestiario: las 11 defensas cambian el dano recibido")]
        static List<string> BestiarioDefensas()
        {
            var f = new List<string>();
            void Ver(Defensa d, Func<Sala, InfectadoDeBestiario, Vector3, Vector3, bool> ok)
            {
                using (var s = new Sala())
                {
                    s.Superviviente(new Vector3(0f, 0f, -20f));
                    var z = s.Bicho(Prueba(Locomocion.Fijo, d: d), Vector3.zero);   // mira a -Z
                    Vector3 delante = new Vector3(0f, 1f, -6f), atras = new Vector3(0f, 1f, 6f);
                    if (!ok(s, z, delante, atras)) f.Add(d + " no hace nada");
                }
            }
            Ver(Defensa.Pulso, (s, z, a, b) => { int x = z.Mitigar(34, a), y = z.Mitigar(34, a); s.Correr(0.8f); return x == 34 && y == 0 && z.Mitigar(34, a) == 34; });
            Ver(Defensa.Nada, (s, z, a, b) => z.Mitigar(34, a) == 34 && z.Mitigar(34, b) == 34);
            Ver(Defensa.Frente, (s, z, a, b) => z.Mitigar(40, a) == 10 && z.Mitigar(40, b) == 40);
            Ver(Defensa.Umbral, (s, z, a, b) => z.Mitigar(34, a) < 15 && z.Mitigar(68, a) == 68);
            Ver(Defensa.Regenera, (s, z, a, b) => { z.Salud.TakeDamage(60, -1); s.Correr(5f); return z.Salud.Current > 45; });
            Ver(Defensa.Caparazon, (s, z, a, b) => { s.Paso(); int x = z.Mitigar(68, a), y = z.Mitigar(68, a); s.Correr(5f); return x == 0 && y > 0 && z.Escudo == 90f; });
            Ver(Defensa.Esquiva, (s, z, a, b) => z.Mitigar(34, a) == 34 && z.Mitigar(34, a) == 34 && z.Mitigar(34, a) == 0);
            Ver(Defensa.Sigilo, (s, z, a, b) => { s.Correr(2.5f); bool lejos = z.Ignorable; s.Objetivos[0].Teletransportar(new Vector3(0f, 1f, -5f)); s.Paso(); return lejos && !z.Ignorable; });
            Ver(Defensa.Lejania, (s, z, a, b) => z.Mitigar(40, a) == 40 && z.Mitigar(40, new Vector3(0f, 1f, -15f)) == 10);
            Ver(Defensa.Tope, (s, z, a, b) => { int x = z.Mitigar(68, a), y = z.Mitigar(68, a); s.Correr(1.2f); return x + y == 70 && z.Mitigar(68, a) == 68; });
            Ver(Defensa.Nuca, (s, z, a, b) => z.Mitigar(30, b) == 90 && z.Mitigar(30, a) == 18);
            Ver(Defensa.Espinas, (s, z, a, b) => { var o = s.Objetivos[0]; o.Teletransportar(new Vector3(0f, 1f, -2.5f)); z.Mitigar(34, o.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos); s.Paso(); return s.Dano >= 3; });
            return f;
        }

        [Coherencia("COH-BES-10 bestiario: las 12 habilidades tienen su efecto")]
        static List<string> BestiarioHabilidades()
        {
            var f = new List<string>();
            void Ver(Habilidad h, Func<Sala, InfectadoDeBestiario, InfectadoDeBestiario, bool> ok, float distancia = 11f)
            {
                using (var s = new Sala())
                {
                    s.Superviviente(Vector3.zero);
                    var z = s.Bicho(Prueba(Locomocion.Fijo, h: h), new Vector3(0f, 0f, distancia));
                    var aliado = s.Bicho(Prueba(Locomocion.Fijo), new Vector3(3f, 0f, distancia));
                    if (!ok(s, z, aliado)) f.Add(h + " sin efecto");
                }
            }
            Ver(Habilidad.Bramido, (s, z, a) => { s.Correr(3.5f); bool aviso = s.Objetivos[0].transform.position.z > -0.1f; s.Correr(1.5f); return aviso && s.Objetivos[0].transform.position.z < -2f; });
            Ver(Habilidad.Llama, (s, z, a) => { s.Correr(4f); bool aviso = s.Crias == 0; s.Correr(1.5f); return aviso && s.Crias == 3; });
            Ver(Habilidad.Cura, (s, z, a) => { a.Salud.TakeDamage(50, -1); s.Correr(6f); return a.Salud.Current > 60; });
            Ver(Habilidad.Furia, (s, z, a) => { float sano = z.Furor; z.Salud.TakeDamage(60, -1); return sano == 1f && z.Furor > 1.5f; });
            Ver(Habilidad.Acelera, (s, z, a) => { s.Correr(4f); return a.Aceleron > 0f && a.Rapidez == 0f && z.Aceleron == 0f; });
            Ver(Habilidad.Escuda, (s, z, a) => { s.Correr(4f); return a.Mitigar(34, Vector3.zero) == 17 && z.Mitigar(34, Vector3.zero) == 34; });
            Ver(Habilidad.Telarana, (s, z, a) =>
            {
                s.Correr(4f);
                var tela = CampoDePeligros.Activos.FirstOrDefault(p => p.Tipo == TipoDePeligro.Telarana);
                if (tela == null) return false;
                var o = s.Objetivos[0]; o.Teletransportar(tela.Pos + new Vector3(1.8f, 1f, 0f));
                s.Correr(0.5f);
                return CampoDePeligros.Plana(o.transform.position, tela.Pos) < 1f;
            });
            Ver(Habilidad.Iman, (s, z, a) => { s.Correr(5f); return s.Objetivos[0].transform.position.z > 1.5f; });
            Ver(Habilidad.Mina, (s, z, a) => { s.Correr(4f); return CampoDePeligros.Activos.Any(p => p.Tipo == TipoDePeligro.Mina); });
            Ver(Habilidad.Revive, (s, z, a) => { s.Correr(3.5f); Matar(a); s.Correr(0.8f); return a.Salud.IsAlive && a.Muerto == 0f; });
            Ver(Habilidad.Evade, (s, z, a) =>
            {
                var e = s.Bicho(Prueba(h: Habilidad.Evade), new Vector3(-8f, 0f, 11f));
                s.Correr(0.5f);
                float d = Vector3.Distance(e.transform.position, s.Objetivos[0].transform.position);
                e.Salud.TakeDamage(10, -1); s.Correr(0.4f);
                return Vector3.Distance(e.transform.position, s.Objetivos[0].transform.position) > d + 0.8f;
            });
            Ver(Habilidad.Vela, (s, z, a) => { s.Correr(4f); return a.Ignorable && !z.Ignorable; });
            return f;
        }

        [Coherencia("COH-BES-11 bestiario: las 11 muertes especiales tienen su efecto")]
        static List<string> BestiarioMuertes()
        {
            var f = new List<string>();
            void Ver(Muerte m, Func<Sala, InfectadoDeBestiario, InfectadoDeBestiario, SupervivienteZombi, bool> ok)
            {
                using (var s = new Sala())
                {
                    var o = s.Superviviente(Vector3.zero);
                    var z = s.Bicho(Prueba(Locomocion.Fijo, Ataque.Cable, m: m), new Vector3(0f, 0f, 2.5f));
                    var aliado = s.Bicho(Prueba(Locomocion.Fijo, Ataque.Cable), new Vector3(3f, 0f, 2.5f));
                    aliado.Alerta = false;
                    if (!ok(s, z, aliado, o)) f.Add(m + " sin efecto (dano " + s.Dano + ")");
                }
            }
            bool Hay(TipoDePeligro t) => CampoDePeligros.Activos.Any(p => p.Tipo == t);
            Ver(Muerte.Onda, (s, z, a, o) => { Matar(z); s.Paso(); bool aviso = o.transform.position.z > -0.1f; s.Correr(1f); return aviso && o.transform.position.z < -2f; });
            Ver(Muerte.Explota, (s, z, a, o) => { Matar(z); s.Paso(); bool aviso = s.Dano == 0; s.Correr(1f); return aviso && s.Dano >= 18; });
            Ver(Muerte.Charco, (s, z, a, o) => { Matar(z); s.Correr(2f); return Hay(TipoDePeligro.Charco); });
            Ver(Muerte.Brasas, (s, z, a, o) => { int v = a.Salud.Current; a.transform.position = z.transform.position + Vector3.right; Matar(z); s.Correr(2f); return Hay(TipoDePeligro.Fuego) && a.Salud.Current < v; });
            Ver(Muerte.Trampa, (s, z, a, o) => { Matar(z); s.Correr(0.3f); if (!Hay(TipoDePeligro.Mina)) return false; o.Teletransportar(new Vector3(0f, 1f, 2.5f)); s.Correr(1.5f); return s.Dano >= 14; });
            Ver(Muerte.Divide, (s, z, a, o) => { Matar(z); s.Correr(1f); return s.Crias == 2; });
            Ver(Muerte.Renace, (s, z, a, o) => { Matar(z); s.Paso(); bool vuelve = z.PorVolver; s.Correr(1.3f); bool vivo = z.Salud.IsAlive; Matar(z); s.Correr(2f); return vuelve && vivo && !z.Salud.IsAlive && !z.PorVolver; });
            Ver(Muerte.Alarido, (s, z, a, o) => { Matar(z); s.Paso(); return a.Alerta && a.Aceleron > 0f; });
            Ver(Muerte.Metralla, (s, z, a, o) => { Matar(z); s.Paso(); bool aviso = s.Dano == 0; s.Correr(1f); return aviso && s.Dano >= 8; });   // revienta tras el aviso (R10)
            Ver(Muerte.Sana, (s, z, a, o) => { a.Salud.TakeDamage(50, -1); int v = a.Salud.Current; Matar(z); s.Paso(); return a.Salud.Current >= v + 40; });
            Ver(Muerte.Implosion, (s, z, a, o) => { float d = Vector3.Distance(o.transform.position, z.transform.position); Matar(z); s.Paso(); return Vector3.Distance(o.transform.position, z.transform.position) < d - 1f; });
            return f;
        }

        [Coherencia("COH-BES-14 bestiario: la altura a la que apuntan los bots cae dentro del cuerpo de cada tipo")]
        static List<string> BestiarioBlancoDeBots()
        {
            var f = new List<string>();
            foreach (var x in CatalogoDeEnemigos.Todos)
                using (var s = new Sala())
                {
                    var z = s.Bicho(x, new Vector3(0f, 0f, 8f));
                    var ojos = new Vector3(0f, 1f + SupervivienteZombi.AlturaDeOjos, 0f);
                    var v = z.transform.position + Vector3.up * z.AlturaDeBlanco - ojos;
                    if (!z.GetComponent<Collider>().Raycast(new Ray(ojos, v.normalized), out _, 20f)) f.Add($"{x.Id}: tiro a {z.AlturaDeBlanco:0.00} m no le pega");
                }
            return f;
        }

        [Coherencia("COH-BES-12 bestiario: en la supervivencia los bots superan 6 olas con el bestiario activo")]
        static string BestiarioEnSupervivencia()
        {
            BestiarioEnOlas.Activo = true;
            var vistos = new HashSet<string>();
            try
            {
                return ConArena("Estacion", a =>
                {
                    a.Automatico = true;
                    int maximo = 0;
                    while (a.Superadas < 6 && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 1500f)
                    {
                        a.Paso(0.05f);
                        foreach (var e in a.Especiales) if (e is InfectadoDeBestiario b) vistos.Add(b.Ficha.Id);
                        maximo = Mathf.Max(maximo, a.Especiales.Count);
                    }
                    Debug.Log($"[Bestiario] olas {a.Superadas} en {a.Tiempo:0}s, tipos vistos {vistos.Count}: {string.Join(" ", vistos)}; bajas {a.Bajas}, especiales a la vez {maximo}");
                    if (a.Superadas < 6) return $"solo {a.Superadas} olas ({a.Estado}, ola {a.Ola}, vivos {a.VivosDeLaOla}: {string.Join(" ", a.Especiales.Select(e => e.name + "@" + e.transform.position))})";
                    return vistos.Count >= 15 ? null : "pocos tipos: " + vistos.Count;
                });
            }
            finally { BestiarioEnOlas.Activo = false; CampoDePeligros.Limpiar(); }
        }

        [Coherencia("COH-BES-13 bestiario: pantalla del menu, voces y desfile")]
        static List<string> BestiarioPantalla()
        {
            var f = new List<string>();
            var lienzo = new GameObject("Lienzo", typeof(Canvas));
            var p = PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            for (int i = 0; i < PantallaDeBestiario.Familias.Length; i++)
            {
                p.ElegirFamilia(i);
                if (p.Elegida != CatalogoDeEnemigos.Todos[i * 8]) f.Add("familia " + i);
            }
            var texto = p.transform.Find("Detalle").GetComponent<UnityEngine.UI.Text>().text;
            if (!texto.Contains(p.Elegida.Nombre.ToUpperInvariant()) || !texto.Contains(p.Elegida.Counter)) f.Add("detalle sin nombre o counter");
            UnityEngine.Object.DestroyImmediate(lienzo);
            var alturas = new HashSet<string>();
            foreach (var x in CatalogoDeEnemigos.Todos) alturas.Add(x.Silueta + " " + Voces.Altura(x));
            if (alturas.Count != CatalogoDeEnemigos.Todos.Count) f.Add("voces repetidas");
            var d = new GameObject("Desfile").AddComponent<DesfileDeBestiario>();
            d.Armar();
            if (d.Cuerpos.Count != CatalogoDeEnemigos.Todos.Count) f.Add("desfile con " + d.Cuerpos.Count);
            if (!System.IO.File.Exists(BuilderBestiario.Ruta) || !UnityEditor.EditorBuildSettings.scenes.Any(e => e.path == BuilderBestiario.Ruta)) f.Add("falta la escena del desfile");
            return f;
        }
    }
}
