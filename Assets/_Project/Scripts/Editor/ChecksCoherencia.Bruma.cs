using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Core;
using SP.Dominio;
using SP.Presentation;
using SP.Vehicles;

namespace SP.EditorTools
{
    // COH-BRU-01..06: Dominio en la Ciudadela Bruma (nivel sobre Unity Terrain).
    public static partial class ChecksCoherencia
    {
        static (DominioDirector d, SueloDeTerreno suelo, List<Transform> todos) AbrirBruma(List<string> f)
        {
            string ruta = KitDePlano.Dir + Plano_Bruma.Escena + ".unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ruta) == null) { f.Add("no existe " + ruta); return default; }
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            var todos = escena.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(false)).ToList();
            var d = todos.Select(t => t.GetComponent<DominioDirector>()).FirstOrDefault(x => x != null);
            var suelo = todos.Select(t => t.GetComponent<SueloDeTerreno>()).FirstOrDefault(x => x != null);
            if (d == null || suelo == null || suelo.terreno == null) { f.Add("falta el director o el terreno"); return default; }
            Physics.SyncTransforms();
            return (d, suelo, todos);
        }

        [Coherencia("COH-BRU-01")]
        public static List<string> Bruma_Menu()
        {
            var f = new List<string>();
            var n = AbrirBruma(f);
            if (n.d == null) return f;
            if (MainMenuController.EscenaDeBruma != Plano_Bruma.Escena) f.Add("el menu apunta a otra escena");
            if (!EditorBuildSettings.scenes.Any(s => s.enabled && s.path.EndsWith("/" + Plano_Bruma.Escena + ".unity"))) f.Add("la escena no esta en el build");
            if (SP.UI.BriefingDeNivel.LineasDe(Plano_Bruma.Escena) == null) f.Add("sin briefing");
            if (n.d.idDeProgreso != ProgresoDeNiveles.IdBruma) f.Add("guarda el progreso de otro nivel");
            if (n.d.banderas == null || n.d.banderas.Length != ReglasDeDominio.CantidadDeBanderas || n.d.banderas.Any(b => b == null)) f.Add("faltan banderas");
            if (n.d.cuartelAliado == null || n.d.cuartelEnemigo == null) f.Add("faltan cuarteles");
            return f;
        }

        static float LargoDeRuta(Vector3 a, Vector3 b, out bool completa)
        {
            var camino = new NavMeshPath();
            completa = NavMesh.SamplePosition(a, out var x, 2f, NavMesh.AllAreas) && NavMesh.SamplePosition(b, out var y, 2f, NavMesh.AllAreas)
                       && NavMesh.CalculatePath(x.position, y.position, NavMesh.AllAreas, camino) && camino.status == NavMeshPathStatus.PathComplete;
            float largo = 0f;
            for (int i = 1; completa && i < camino.corners.Length; i++) largo += Vector3.Distance(camino.corners[i - 1], camino.corners[i]);
            return largo;
        }

        // NavMesh conectado entre cuarteles, banderas y entregas, y el mismo recorrido para los dos bandos.
        [Coherencia("COH-BRU-02")]
        public static List<string> Bruma_Rutas()
        {
            var f = new List<string>();
            var n = AbrirBruma(f);
            if (n.d == null) return f;
            var aliado = n.d.cuartelAliado.transform.position;
            var rival = n.d.cuartelEnemigo.transform.position;
            var banderas = n.d.banderas.OrderBy(b => b.id).Select(b => b.Posicion).ToArray();
            var largoA = new float[banderas.Length];
            var largoR = new float[banderas.Length];
            for (int i = 0; i < banderas.Length; i++)
            {
                largoA[i] = LargoDeRuta(aliado, banderas[i], out bool ok1);
                largoR[i] = LargoDeRuta(rival, banderas[i], out bool ok2);
                if (!ok1 || !ok2) f.Add($"la bandera {ReglasDeDominio.Letra(i)} no esta conectada con los dos cuarteles");
            }
            LargoDeRuta(aliado, rival, out bool cruza);
            if (!cruza) f.Add("los cuarteles no estan conectados");
            var espejo = new[] { (ReglasDeDominio.BanderaA, ReglasDeDominio.BanderaE), (ReglasDeDominio.BanderaB, ReglasDeDominio.BanderaD),
                (ReglasDeDominio.BanderaC, ReglasDeDominio.BanderaC), (ReglasDeDominio.BanderaD, ReglasDeDominio.BanderaB), (ReglasDeDominio.BanderaE, ReglasDeDominio.BanderaA) };
            foreach (var (a, r) in espejo)
                if (largoA[a] > 0f && Mathf.Abs(largoA[a] - largoR[r]) > 0.12f * largoA[a] + 6f)
                    f.Add($"desequilibrio: aliado a {ReglasDeDominio.Letra(a)} {largoA[a]:0} m, rival a {ReglasDeDominio.Letra(r)} {largoR[r]:0} m");
            foreach (var c in new[] { n.d.cuartelAliado, n.d.cuartelEnemigo })
                foreach (var e in c.entregas.Concat(c.entregasVehiculo))
                {
                    LargoDeRuta(e.position, banderas[ReglasDeDominio.BanderaC], out bool ok);
                    if (!ok) f.Add("sin ruta desde " + e.name);
                }
            return f;
        }

        // Ningun collider solido sin dibujo: los de la decoracion se cubren con vertices de las mallas combinadas.
        [Coherencia("COH-BRU-03")]
        public static List<string> Bruma_SinCollidersInvisibles()
        {
            var f = new List<string>();
            var n = AbrirBruma(f);
            if (n.d == null) return f;
            var rejilla = new Dictionary<Vector2Int, List<Vector3>>();
            foreach (var t in n.todos)
            {
                var mf = t.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null || !mf.name.StartsWith("Paisaje_")) continue;
                foreach (var v in mf.sharedMesh.vertices)
                {
                    var p = t.TransformPoint(v);
                    var k = new Vector2Int(Mathf.FloorToInt(p.x / 8f), Mathf.FloorToInt(p.z / 8f));
                    if (!rejilla.TryGetValue(k, out var lista)) rejilla[k] = lista = new List<Vector3>();
                    lista.Add(p);
                }
            }
            if (rejilla.Count == 0) { f.Add("no hay mallas de paisaje"); return f; }
            foreach (var t in n.todos)
            {
                var c = t.GetComponent<Collider>();
                if (c == null || c.isTrigger || !c.enabled || c is TerrainCollider) continue;
                if (t.GetComponentInParent<Soldier>() != null || t.GetComponentInParent<Vehicle>() != null || t.GetComponentInParent<SP.Combat.WeaponPickup>() != null) continue;
                if (t.GetComponentsInChildren<MeshRenderer>(false).Any(r => r.enabled && r.sharedMaterial != null)) continue;
                var caja = c.bounds;
                bool visto = false;
                for (int x = Mathf.FloorToInt((caja.min.x - 1f) / 8f); !visto && x <= Mathf.FloorToInt((caja.max.x + 1f) / 8f); x++)
                    for (int z = Mathf.FloorToInt((caja.min.z - 1f) / 8f); !visto && z <= Mathf.FloorToInt((caja.max.z + 1f) / 8f); z++)
                        if (rejilla.TryGetValue(new Vector2Int(x, z), out var lista))
                            foreach (var p in lista)
                            {
                                var local = t.InverseTransformPoint(p);
                                var s = t.lossyScale;
                                if (Mathf.Abs(local.x) <= 0.5f + 0.8f / s.x && Mathf.Abs(local.y) <= 0.5f + 0.8f / s.y && Mathf.Abs(local.z) <= 0.5f + 0.8f / s.z) { visto = true; break; }
                            }
                if (!visto) f.Add($"collider sin dibujo: {c.name} en {c.bounds.center}");
            }
            return f;
        }

        // El agua no se camina, los puentes si, y nada queda enterrado ni flotando.
        [Coherencia("COH-BRU-04")]
        public static List<string> Bruma_AguaYApoyo()
        {
            var f = new List<string>();
            var n = AbrirBruma(f);
            if (n.d == null) return f;
            var s = n.suelo;
            int agua = 0;
            for (float x = -s.mitadJugable; x <= s.mitadJugable; x += 7f)
                for (float z = -s.mitadJugable; z <= s.mitadJugable; z += 7f)
                {
                    var p = new Vector3(x, 0f, z);
                    if (s.Altura(p) > s.nivelDelAgua - 0.6f) continue;
                    agua++;
                    p.y = s.Altura(p);
                    if (NavMesh.SamplePosition(p, out _, 0.3f, NavMesh.AllAreas)) f.Add($"hay NavMesh en el agua: {p}");
                    if (s.Transitable(p)) f.Add($"el motor deja pisar el agua: {p}");
                }
            if (agua < 30) f.Add("el rio casi no tiene agua");
            if (s.puentes.Length < 4) f.Add("faltan puentes");
            foreach (var q in s.puentes)
                if (!NavMesh.SamplePosition(q.centro, out var h, 0.6f, NavMesh.AllAreas) || Mathf.Abs(h.position.y - q.centro.y) > 0.4f)
                    f.Add($"puente sin NavMesh en {q.centro}");
            foreach (var t in n.todos)
            {
                if (!t.name.StartsWith("M_")) continue;
                float dif = t.position.y - s.Altura(t.position);
                if (Mathf.Abs(dif) > 0.35f) f.Add($"{t.name} a {dif:0.00} m del piso");
                if (Physics.OverlapSphere(t.position + Vector3.up * 1f, 0.45f, ~0, QueryTriggerInteraction.Ignore)
                    .Any(c => !(c is TerrainCollider) && c.GetComponentInParent<Soldier>() == null && c.GetComponentInParent<Vehicle>() == null && !t.name.StartsWith("M_Bandera") && !t.name.StartsWith("M_Obj")))
                    f.Add(t.name + " quedo dentro de un obstaculo");
            }
            return f;
        }

        // Los motores siguen el terreno (subiendo y bajando) y no se meten al rio.
        [Coherencia("COH-BRU-05")]
        public static List<string> Bruma_Motores()
        {
            var f = new List<string>();
            var n = AbrirBruma(f);
            if (n.d == null) return f;
            var s = n.suelo;

            bool Despejado(Vector3 a, Vector3 b) => !Physics.CapsuleCast(a + Vector3.up * 1f, a + Vector3.up * 2.2f, 1.8f, (b - a).normalized, Vector3.Distance(a, b), ~0, QueryTriggerInteraction.Ignore)
                                                   && !Physics.CheckCapsule(a + Vector3.up * 2.2f, a + Vector3.up * 2.4f, 1.8f, ~0, QueryTriggerInteraction.Ignore);
            Vector3 pie = default, cima = default;
            float mejor = 0f;
            for (float x = -180f; x <= 180f; x += 9f)
                for (float z = -180f; z <= 180f; z += 9f)
                    foreach (var dir in new[] { Vector3.forward, Vector3.right, Vector3.back, Vector3.left })
                    {
                        var a = SueloDeTerreno.Apoyado(new Vector3(x, 0f, z));
                        var b = SueloDeTerreno.Apoyado(a + dir * 14f);
                        float sube = b.y - a.y;
                        if (sube > mejor && sube < 5f && s.Transitable(a) && s.Transitable(b) && Despejado(a, b)) { mejor = sube; pie = a; cima = b; }
                    }
            if (mejor < 0.6f) { f.Add("no hay una cuesta libre donde medir"); return f; }

            var hechos = new List<GameObject>();
            try
            {
                foreach (var (ini, fin) in new[] { (pie, cima), (cima, pie) })
                {
                    var rumbo = fin - ini; rumbo.y = 0f; rumbo.Normalize();
                    var soldado = (GameObject)PrefabUtility.InstantiatePrefab(n.d.prefabAliado);
                    hechos.Add(soldado);
                    soldado.transform.position = ini + Vector3.up * SoldierMotor.PivoteSobrePiso;
                    Physics.SyncTransforms();
                    var motor = soldado.GetComponent<SoldierMotor>();
                    for (int i = 0; i < 40; i++) { motor.Move(rumbo, 0.05f); Physics.SyncTransforms(); }
                    var p = soldado.transform.position;
                    float dif = p.y - s.Altura(p) - SoldierMotor.PivoteSobrePiso;
                    if (Vector3.ProjectOnPlane(p - ini, Vector3.up).magnitude < 4f) f.Add($"el soldado no avanza por la cuesta ({ini} a {p})");
                    if (Mathf.Abs(dif) > 0.35f) f.Add($"el soldado queda a {dif:0.00} m del terreno");
                    Object.DestroyImmediate(soldado);

                    var vehiculo = (GameObject)PrefabUtility.InstantiatePrefab(n.d.prefabVehiculo);
                    hechos.Add(vehiculo);
                    vehiculo.transform.SetPositionAndRotation(ini + Vector3.up * 0.6f, Quaternion.LookRotation(rumbo));
                    Physics.SyncTransforms();
                    var chasis = vehiculo.GetComponent<VehicleMotor>();
                    float alInicio = 0.6f;
                    for (int i = 0; i < 40; i++) { chasis.Nudge(rumbo * 0.3f); Physics.SyncTransforms(); }
                    var v = vehiculo.transform.position;
                    dif = v.y - s.Altura(v) - alInicio;
                    if (Vector3.ProjectOnPlane(v - ini, Vector3.up).magnitude < 6f) f.Add($"el blindado no avanza por la cuesta ({ini} a {v})");
                    if (Mathf.Abs(dif) > 0.4f) f.Add($"el blindado queda a {dif:0.00} m de su altura sobre el terreno");
                    Object.DestroyImmediate(vehiculo);
                }

                // contra el rio, lejos de los puentes
                var orilla = SueloDeTerreno.Apoyado(new Vector3(84f, 0f, 96f));
                var seco = orilla;
                for (float r = 6f; r < 40f; r += 1f)
                {
                    seco = SueloDeTerreno.Apoyado(orilla + new Vector3(0.6f, 0f, -0.8f) * r);
                    if (s.Transitable(seco)) break;
                }
                var u = (GameObject)PrefabUtility.InstantiatePrefab(n.d.prefabAliado);
                hechos.Add(u);
                u.transform.position = seco + Vector3.up * SoldierMotor.PivoteSobrePiso;
                Physics.SyncTransforms();
                var m = u.GetComponent<SoldierMotor>();
                var alRio = orilla - seco; alRio.y = 0f;
                for (int i = 0; i < 100; i++) { m.Move(alRio.normalized, 0.05f); Physics.SyncTransforms(); }
                if (!s.Transitable(u.transform.position)) f.Add("el soldado camina dentro del rio: " + u.transform.position);
            }
            finally { foreach (var g in hechos) if (g != null) Object.DestroyImmediate(g); }
            return f;
        }

        // Los cercos cortan el paso (NavMesh y motor) y dejan huecos.
        [Coherencia("COH-BRU-06")]
        public static List<string> Bruma_Cercos()
        {
            var f = new List<string>();
            var n = AbrirBruma(f);
            if (n.d == null) return f;
            var cercos = n.todos.Where(t => t.name == "Cerco").ToList();
            if (cercos.Count < 100) f.Add($"solo {cercos.Count} tramos de cerco");
            int caminables = cercos.Count(t => NavMesh.SamplePosition(SueloDeTerreno.Apoyado(t.position), out var h, 0.15f, NavMesh.AllAreas));
            if (caminables > 0) f.Add($"{caminables} tramos de cerco con NavMesh encima");
            var sueltos = cercos.Where(t => !NavService.BlocksMovement(t.GetComponent<Collider>())).Count();
            if (sueltos > 0) f.Add($"{sueltos} tramos de cerco no frenan");
            return f;
        }
    }
}
