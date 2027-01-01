using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Presentation;
using SP.UI;

namespace SP.Operacion
{
    // Bug #077: toma final de la extraccion. En vez de planos aereos y un fundido a negro, la camara salta al piso (1,2 m), detras
    // y entre tres enemigos de la plaza que giran hacia el helicoptero y le disparan mientras se achica (de ~60 a 250 m). La pantalla
    // de resultado entra translucida sobre esta misma toma, que sigue en camara lenta.
    public partial class OperacionDirector
    {
        public const float AlfaDeFondoDeVictoria = 0.55f;
        public const float AlturaDeCamaraFinal = 1.2f;

        readonly List<Soldier> tiradoresFinales = new List<Soldier>();
        readonly Dictionary<Soldier, float> ultimoTiro = new Dictionary<Soldier, float>();
        float[] proximoTiro, pausaTiro; int[] restantesTiro;
        Vector3 posCamaraFinal;
        Camera camaraFinal;

        public bool TomaFinalActiva { get; private set; }
        public Camera CamaraFinal => camaraFinal;
        public IReadOnlyList<Soldier> TiradoresFinales => tiradoresFinales;
        public int DisparosDeLaTomaFinal { get; private set; }
        public int FigurantesDeLaTomaFinal { get; private set; }
        public float DistanciaInicialCamaraHeli { get; private set; }
        public float DistanciaMaximaCamaraHeli { get; private set; }
        public float DistanciaCamaraHeli { get; private set; }
        public float AlturaDeCamaraSobrePiso { get; private set; }

        CamaraDeLaTomaFinal camarasDeToma;
        CamaraDeLaTomaFinal camarasDeLaToma => camarasDeToma ??= new CamaraDeLaTomaFinal(() => heli, tiradoresFinales);
        static bool PisoBajo(Vector3 desde, out float y) => CamaraDeLaTomaFinal.PisoBajo(desde, out y);
        Vector3 ElegirCamaraDeLaAzotea(Vector3 heliBase, Vector3 atras, Vector3 lateral) => camarasDeLaToma.ElegirCamaraDeLaAzotea(heliBase, atras, lateral);
        static bool CamaraFinalLibre(Vector3 pos, Vector3 heliBase, Vector3 rumbo, List<Soldier> tiradores, out int visibles, out int heliVisto, out int rayosLibres) => CamaraDeLaTomaFinal.CamaraFinalLibre(pos, heliBase, rumbo, tiradores, out visibles, out heliVisto, out rayosLibres);
        bool ElegirCamaraFinal(Vector3 centro, Vector3 haciaGrupo, Vector3 heliBase, Vector3 rumbo, out Vector3 mejor, out int mejorVis, out int mejorHeli) => camarasDeLaToma.ElegirCamaraFinal(centro, haciaGrupo, heliBase, rumbo, out mejor, out mejorVis, out mejorHeli);
        Vector3 ReubicarTiradoresEnFila(Vector3 punto0, Vector3 lateral, Vector3 atras) => camarasDeLaToma.ReubicarTiradoresEnFila(punto0, lateral, atras);
        static Quaternion RotacionHaciaElHeli(Vector3 pos, Vector3 heliPos) => CamaraDeLaTomaFinal.RotacionHaciaElHeli(pos, heliPos);

        // Cuantos tiradores dispararon en los ultimos `ventana` segundos y estan dentro del frustum de la camara final.
        public int TiradoresDisparandoEnPantalla(float ventana = 1f)
        {
            if (camaraFinal == null) return 0;
            var planos = GeometryUtility.CalculateFrustumPlanes(camaraFinal);
            int n = 0;
            foreach (var s in tiradoresFinales)
            {
                if (s == null || !s.gameObject.activeInHierarchy) continue;
                if (!ultimoTiro.TryGetValue(s, out float t) || Time.unscaledTime - t > ventana) continue;
                var b = new Bounds(s.transform.position, new Vector3(0.8f, 1.8f, 0.8f));
                if (GeometryUtility.TestPlanesAABB(planos, b)) n++;
            }
            return n;
        }


        // Elige a los tres tiradores (enemigos reales de la plaza; si faltan, figurantes tomados de la reserva), fija la camara y
        // esconde el HUD. heliBase = donde estaba posado; rumbo = hacia donde se va.
        void PrepararTomaFinal(Camera cam, Vector3 heliBase, Vector3 rumbo)
        {
            if (heliBase.y > 10f && MansionGeometria.Dentro(heliBase, 2f)) { PrepararTomaFinalEnLaAzotea(cam, heliBase, rumbo); return; }
            TomaFinalEnLaAzotea = false;
            TomaFinalActiva = true;
            camaraFinal = cam;
            tiradoresFinales.Clear(); ultimoTiro.Clear();
            DisparosDeLaTomaFinal = 0; FigurantesDeLaTomaFinal = 0;
            DistanciaMaximaCamaraHeli = 0f; DistanciaInicialCamaraHeli = 0f;

            var atras = -Plano(rumbo, Vector3.zero); atras = atras.sqrMagnitude > 0.01f ? atras.normalized : Vector3.back;
            var lateral = Vector3.Cross(Vector3.up, atras);
            var punto0 = heliBase + atras * 30f;

            // 1) enemigos reales, vivos y activos cerca de donde tiene que quedar la toma.
            var cand = new List<Soldier>();
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && Plano(s.transform.position, punto0).magnitude < 55f)
                    cand.Add(s);
            cand.Sort((a, b) => Plano(a.transform.position, punto0).sqrMagnitude.CompareTo(Plano(b.transform.position, punto0).sqrMagnitude));
            for (int i = 0; i < cand.Count && tiradoresFinales.Count < 3; i++) tiradoresFinales.Add(cand[i]);

            // 2) figurantes: enemigos vivos de la reserva (apagados) puestos en fila detras del helipuerto.
            if (tiradoresFinales.Count < 3)
            {
                int k = tiradoresFinales.Count;
                foreach (var s in ActorRegistry.All)
                {
                    if (tiradoresFinales.Count >= 3) break;
                    if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || s.gameObject.activeInHierarchy || tiradoresFinales.Contains(s)) continue;
                    var deseada = punto0 + lateral * ((k - 1) * 3.4f + Random.Range(-0.6f, 0.6f)) + atras * Random.Range(-1.5f, 1.5f);
                    if (UnityEngine.AI.NavMesh.SamplePosition(deseada, out var h, 8f, UnityEngine.AI.NavMesh.AllAreas)) deseada = h.position;
                    s.transform.position = new Vector3(deseada.x, s.transform.position.y, deseada.z);
                    EntradaDeReserva.Marcar(s.transform.position);
                    s.gameObject.SetActive(true);
                    ApoyoEnElPiso.Apoyar(s.transform);
                    tiradoresFinales.Add(s);
                    FigurantesDeLaTomaFinal++;
                    k++;
                }
            }
            int n = tiradoresFinales.Count;
            proximoTiro = new float[n]; pausaTiro = new float[n]; restantesTiro = new int[n];
            var centro = Vector3.zero;
            for (int i = 0; i < n; i++)
            {
                var s = tiradoresFinales[i];
                if (s.Brain != null) { s.Brain.Pasivo = true; s.Brain.Quieto = true; }
                if (s.Motor != null) s.Motor.SetCrouching(false);
                proximoTiro[i] = Time.time + 0.1f + i * 0.17f;
                centro += s.transform.position;
            }
            if (n == 0) centro = punto0; else centro /= n;

            // Camara: detras del grupo (del lado opuesto al helicoptero), a 1,2 m del piso, con un leve descentrado.
            var haciaGrupo = Plano(centro - heliBase, Vector3.zero);
            haciaGrupo = haciaGrupo.sqrMagnitude > 0.01f ? haciaGrupo.normalized : atras;
            var pos = centro + haciaGrupo * 3.8f + Vector3.Cross(Vector3.up, haciaGrupo) * 0.7f;
            pos.y = centro.y;
            if (PisoBajo(pos, out float piso)) pos.y = piso + AlturaDeCamaraFinal; else pos.y = centro.y - 0.8f + AlturaDeCamaraFinal;
            pos = CinematicaDeVictoria.EvitarObstruccion(centro + Vector3.up * 1.2f, pos);
            if (PisoBajo(pos, out piso)) pos.y = Mathf.Max(pos.y, piso + AlturaDeCamaraFinal) ;
            // Validacion #077: en la partida real los enemigos que quedan estan pegados a casas o en callejones y la camara caia a menos de 1 m de una
            // pared o sin ver al helicoptero (cuadro tapado, tiradores fuera de plano). Se prueban posiciones alrededor del grupo y se queda con la
            // que mejor ve; si ninguna sirve, los tiradores pasan a una fila despejada detras del helipuerto (el corte de camara oculta el salto).
            int minTiradores = Mathf.Min(2, tiradoresFinales.Count);
            bool buena = CamaraFinalLibre(pos, heliBase, rumbo, tiradoresFinales, out int vis0, out int heliVis0, out _) && heliVis0 >= 4 && vis0 >= minTiradores;
            if (!buena)
            {
                if (ElegirCamaraFinal(centro, haciaGrupo, heliBase, rumbo, out var mejor, out int visM, out int heliM)) { pos = mejor; buena = heliM >= 4 && visM >= minTiradores; }
                if (!buena)
                {
                    var enFila = ReubicarTiradoresEnFila(punto0, lateral, atras);
                    if (enFila != Vector3.zero)
                    {
                        centro = enFila;
                        haciaGrupo = Plano(centro - heliBase, Vector3.zero); haciaGrupo = haciaGrupo.sqrMagnitude > 0.01f ? haciaGrupo.normalized : atras;
                        if (ElegirCamaraFinal(centro, haciaGrupo, heliBase, rumbo, out mejor, out visM, out heliM)) pos = mejor;
                    }
                }
            }
            posCamaraFinal = pos;
            cam.transform.position = pos;
            cam.fieldOfView = 58f;
            var mira0 = heli.position;
            cam.transform.rotation = RotacionHaciaElHeli(pos, mira0);

            OcultarHudDeLaToma();
            if (baliza != null) { baliza.Quitar(); baliza = null; }   // el cartel "HELICOPTERO" del piso no entra en la toma
            DistanciaInicialCamaraHeli = (heli.position - pos).magnitude;
            GameLog.Line($"[Operacion] Toma final: {n} tiradores ({FigurantesDeLaTomaFinal} figurantes), camara a {AlturaDeCamaraFinal:0.0} m, heli a {DistanciaInicialCamaraHeli:0} m");
        }

        // Bug #341 ("la toma final deberia ser distinta"): con el rescate en el techo la camara se queda ARRIBA de la mansion, detras del helipuerto y a
        // 1,7 m del techo, y sube despacio (grua) mientras el helicoptero se va sobre la ciudad iluminada; los enemigos que quedan en el techo le disparan.
        // No se usa la orbita de la escuadra (TomaDeVictoria): la escuadra va adentro del helicoptero.
        public bool TomaFinalEnLaAzotea { get; private set; }
        public const int TiradoresEnLaAzotea = 8;
        float proximaExplosionDeLaToma, proximaExplosionEnElTecho;
        public int ExplosionesDeLaToma { get; private set; }

        void PrepararTomaFinalEnLaAzotea(Camera cam, Vector3 heliBase, Vector3 rumbo)
        {
            TomaFinalEnLaAzotea = true;
            TomaFinalActiva = true;
            camaraFinal = cam;
            tiradoresFinales.Clear(); ultimoTiro.Clear();
            DisparosDeLaTomaFinal = 0; FigurantesDeLaTomaFinal = 0;
            DistanciaMaximaCamaraHeli = 0f; DistanciaInicialCamaraHeli = 0f;

            var atras = -Plano(rumbo, Vector3.zero); atras = atras.sqrMagnitude > 0.01f ? atras.normalized : Vector3.back;
            var lateral = Vector3.Cross(Vector3.up, atras);
            var cand = new List<Soldier>();
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && s.transform.position.y > 15f && MansionGeometria.Dentro(s.transform.position, 1f))
                    cand.Add(s);
            cand.Sort((a, b) => Plano(a.transform.position, heliBase).sqrMagnitude.CompareTo(Plano(b.transform.position, heliBase).sqrMagnitude));
            for (int i = 0; i < cand.Count && tiradoresFinales.Count < TiradoresEnLaAzotea; i++) tiradoresFinales.Add(cand[i]);
            // Frenesi: si en el techo quedan pocos, se completan con enemigos de la reserva (apagados) puestos entre el helipuerto y el parapeto.
            if (tiradoresFinales.Count < TiradoresEnLaAzotea)
            {
                int k = tiradoresFinales.Count;
                foreach (var s in ActorRegistry.All)
                {
                    if (tiradoresFinales.Count >= TiradoresEnLaAzotea) break;
                    if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || s.gameObject.activeInHierarchy || tiradoresFinales.Contains(s)) continue;
                    float ang = (k * 47f + Random.Range(-12f, 12f)) * Mathf.Deg2Rad, rad = Random.Range(5.5f, 10f);
                    var deseada = new Vector3(heliBase.x + Mathf.Cos(ang) * rad * 1.5f, heliBase.y, heliBase.z + Mathf.Sin(ang) * rad);
                    deseada.x = Mathf.Clamp(deseada.x, MansionGeometria.X0 + 2f, MansionGeometria.X1 - 2f);
                    deseada.z = Mathf.Clamp(deseada.z, MansionGeometria.Z0 + 2f, MansionGeometria.Z1 - 2f);
                    if (UnityEngine.AI.NavMesh.SamplePosition(deseada, out var h, 3f, UnityEngine.AI.NavMesh.AllAreas)) deseada = h.position;
                    s.transform.position = deseada;
                    s.gameObject.SetActive(true);
                    ApoyoEnElPiso.Apoyar(s.transform);
                    tiradoresFinales.Add(s);
                    FigurantesDeLaTomaFinal++;
                    k++;
                }
            }
            int n = tiradoresFinales.Count;
            proximoTiro = new float[n]; pausaTiro = new float[n]; restantesTiro = new int[n];
            for (int i = 0; i < n; i++)
            {
                var s = tiradoresFinales[i];
                if (s.Brain != null) { s.Brain.Pasivo = true; s.Brain.Quieto = true; }
                if (s.Motor != null) s.Motor.SetCrouching(false);
                proximoTiro[i] = Time.time + 0.05f + i * 0.09f;
            }
            proximaExplosionDeLaToma = Time.time + 0.4f; proximaExplosionEnElTecho = Time.time + 0.9f;

            var pos = ElegirCamaraDeLaAzotea(heliBase, atras, lateral);
            posCamaraFinal = pos;
            cam.transform.position = pos;
            cam.fieldOfView = 55f;
            cam.transform.rotation = RotacionHaciaElHeli(pos, heli.position);
            OcultarHudDeLaToma();
            if (baliza != null) { baliza.Quitar(); baliza = null; }
            DistanciaInicialCamaraHeli = (heli.position - pos).magnitude;
            GameLog.Line($"[Operacion] Toma final en la azotea: {n} tiradores, camara a {pos.y - heliBase.y:0.0} m del techo, heli a {DistanciaInicialCamaraHeli:0} m");
        }

        void TickTomaFinal(Camera cam, float dt)
        {
            if (cam == null || heli == null) return;
            float udt = Time.unscaledDeltaTime;
            if (TomaFinalEnLaAzotea) posCamaraFinal += Vector3.up * (0.22f * udt);   // grua lenta hacia arriba
            cam.transform.position = posCamaraFinal + new Vector3(Mathf.Sin(Time.unscaledTime * 1.3f), Mathf.Sin(Time.unscaledTime * 1.9f) * 0.5f, 0f) * 0.02f
                + (TomaFinalEnLaAzotea ? Random.insideUnitSphere * 0.05f : Vector3.zero);   // temblor: el techo se sacude con cada explosion
            cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, RotacionHaciaElHeli(posCamaraFinal, heli.position), 1f - Mathf.Exp(-5f * udt));
            DistanciaCamaraHeli = (heli.position - cam.transform.position).magnitude;
            DistanciaMaximaCamaraHeli = Mathf.Max(DistanciaMaximaCamaraHeli, DistanciaCamaraHeli);
            if (PisoBajo(cam.transform.position, out float piso)) AlturaDeCamaraSobrePiso = cam.transform.position.y - piso;
            if (DistanciaCamaraHeli > 330f && heli.gameObject.activeSelf) heli.gameObject.SetActive(false);

            // Tiradores: giran hacia el helicoptero y disparan rafagas de 8 con pausas (trazadoras sin dano, con fogonazo).
            var pool = ProjectilePool.Activo;
            for (int i = 0; i < tiradoresFinales.Count; i++)
            {
                var s = tiradoresFinales[i];
                if (s == null || !s.gameObject.activeInHierarchy || s.Health == null || !s.Health.IsAlive) continue;
                var miraHeli = heli.position + Vector3.up * 1.2f;
                var haciaHeli = miraHeli - s.transform.position; haciaHeli.y = 0f;
                if (haciaHeli.sqrMagnitude > 0.01f)
                    s.transform.rotation = Quaternion.Slerp(s.transform.rotation, Quaternion.LookRotation(haciaHeli.normalized), 1f - Mathf.Exp(-8f * dt));
                if (pool == null || !heli.gameObject.activeSelf || Time.time < proximoTiro[i]) continue;
                if (restantesTiro[i] <= 0)
                {
                    if (Time.time < pausaTiro[i]) continue;
                    restantesTiro[i] = TomaFinalEnLaAzotea ? Random.Range(12, 24) : Random.Range(7, 12);
                }
                restantesTiro[i]--;
                proximoTiro[i] = Time.time + (restantesTiro[i] > 0 ? (TomaFinalEnLaAzotea ? 0.07f : 0.11f) : 0f);
                if (restantesTiro[i] <= 0) pausaTiro[i] = Time.time + (TomaFinalEnLaAzotea ? Random.Range(0.1f, 0.35f) : Random.Range(0.5f, 1.0f));
                var boca = s.Weapon != null && s.Weapon.Muzzle != null ? s.Weapon.Muzzle.position : s.transform.position + Vector3.up * 1.4f + s.transform.forward * 0.5f;
                var dir = (miraHeli - boca).normalized;
                dir = (dir + Random.insideUnitSphere * 0.03f).normalized;
                pool.Spawn(boca, dir, -1, TeamId.Enemy, 0, new Color(1f, 0.45f, 0.25f));
                MuzzleLightPool.Flash(boca, new Color(1f, 0.6f, 0.3f), 4f, 7f);
                SP.Mensajeria.Dibuja.Sprites.Lanzar("muzzle_01", boca + dir * 0.2f, new Color(1f, 0.78f, 0.4f, 1f), 0.4f, 0.65f, 0.05f, Random.Range(0f, 360f), default, 0f, 6);
                EventBus.Instance.Publish(new ShotFiredEvent(s.Id));
                if ((restantesTiro[i] & 1) == 0) SP.Mensajeria.Suena.En(SfxKind.Shoot, boca, 0.3f);
                ultimoTiro[s] = Time.unscaledTime;
                DisparosDeLaTomaFinal++;
            }
            if (TomaFinalEnLaAzotea) FrenesiDeLaAzotea();
        }

        // Bug #341 (frenesi): mientras el helicoptero se va, revientan rafagas antiaereas alrededor suyo y explosiones sacuden el techo.
        void FrenesiDeLaAzotea()
        {
            if (Time.time >= proximaExplosionDeLaToma && heli != null && heli.gameObject.activeSelf)
            {
                proximaExplosionDeLaToma = Time.time + Random.Range(0.12f, 0.3f);
                var alrededor = Random.onUnitSphere * Random.Range(5f, 13f);
                var p = heli.position + alrededor;
                SP.Mensajeria.Dibuja.Sprites.Explosion(p, Random.Range(1.6f, 3.2f));
                SP.Mensajeria.Suena.En(SfxKind.Explosion, p, 0.5f);
                ExplosionesDeLaToma++;
            }
            if (Time.time >= proximaExplosionEnElTecho)
            {
                proximaExplosionEnElTecho = Time.time + Random.Range(0.45f, 0.95f);
                var c = posCamaraFinal; c.y = heli != null ? heli.position.y : posCamaraFinal.y;
                var p = new Vector3(Random.Range(MansionGeometria.X0 + 3f, MansionGeometria.X1 - 3f), MansionGeometria.Nivel(3) + 0.2f, Random.Range(MansionGeometria.Z0 + 3f, MansionGeometria.Z1 - 3f));
                SP.Mensajeria.Dibuja.Sprites.Explosion(p, Random.Range(2.2f, 3.6f));
                SP.Mensajeria.Suena.En(SfxKind.Explosion, p, 0.7f);
                ScreenFlashView.Explosion(0.18f);
                ExplosionesDeLaToma++;
            }
        }

        void TerminarTomaFinal()
        {
            // La escena sigue viva bajo la pantalla de resultado; no hay nada que restaurar (Reintentar / Salir recargan la escena).
            tiradoresFinales.Clear();
        }

        // Sin HUD durante la toma final: se apagan los canvas de pantalla (la pantalla de resultado trae su propio canvas anidado,
        // que se dibuja igual) y los rombos de la escuadra/objetivo.
        void OcultarHudDeLaToma()
        {
            foreach (var c in FindObjectsByType<Canvas>())
            {
                if (c == null || c.renderMode == RenderMode.WorldSpace || c.name == "SesionLog_Indicador") continue;
                c.enabled = false;
            }
            RomboVisibilidad.Suprimidos = true;
            AlertQueue.Clear();
        }
    }
}
