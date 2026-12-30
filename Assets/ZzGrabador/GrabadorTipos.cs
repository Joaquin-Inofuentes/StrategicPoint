using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.CameraSystem;
using SP.Combat;
using SP.Dominio;
using SP.Player;
using SP.Tutorial;
using SP.Tropa;
using SP.Tropa.Tipos;

// -bot tipos: los 50 tipos de tropa en una partida de Dominio, por familia. La tienda se abre en la pagina de la familia, llega la
// escuadra comprada y pelea contra la linea comun del rival; el registro dice que hizo cada uno.
public partial class Grabador
{
    IEnumerator Tipos()
    {
        var d = DominioDirector.Activo;
        if (d == null) { Log("No hay DominioDirector en la escena"); yield break; }
        EntradaVirtual.IgnorarHumano = true;
        var rival = d.GetComponent<ComandanteIA>();
        if (rival != null) rival.enabled = false;
        var centro = d.PosicionDe(ReglasDeDominio.BanderaC);
        var hud = DominioHud.Activo;
        var drv = PlayerInputDriver.Activo;
        if (drv != null && drv.Rig != null) { drv.Rig.SetMode(ControlMode.Rts, centro); yield return null; drv.Rig.CentrarRtsEn(centro, 11f); }
        int trabajaron = 0;
        foreach (var familia in OfertaDeReclutamiento.Familias.Where(f => f != FamiliaDeTropa.Linea))
        {
            VaciarTropa(d);
            if (hud != null)
            {
                hud.AbrirTienda(true); hud.ElegirSeccion(SeccionDeTienda.Tropa);
                for (int i = 0; i < (int)familia; i++) hud.PasarFamilia(1);
            }
            yield return Espera(2.5f);
            if (hud != null) hud.AbrirTienda(false);
            var suyos = CatalogoDeTropa.Tipos.Where(t => t.Familia == familia).ToList();
            for (int i = 0; i < 5; i++) d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero, centro, EnElSuelo(centro + new Vector3((i - 2) * 3f, 0f, 13f)));
            for (int i = 0; i < 2; i++) d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero, centro, EnElSuelo(centro + new Vector3(i == 0 ? -5f : 5f, 0f, -7f)));
            var cuerpos = new List<Soldier>();
            for (int i = 0; i < suyos.Count; i++)
            {
                var u = d.Tienda.Regalar(TeamId.Player, CatalogoDeUnidades.De(suyos[i].Clase), centro, EnElSuelo(centro + new Vector3((i - (suyos.Count - 1) * 0.5f) * 2.6f, 0f, -10f)));
                if (u != null) cuerpos.Add(u.Soldado); else Log($"ERROR: {suyos[i].Nombre} no llego");
            }
            var tanque = familia == FamiliaDeTropa.Especiales ? d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Blindado, centro, EnElSuelo(centro + new Vector3(0f, 0f, 24f))) : null;   // blanco del cazador de tanques
            Log($"Familia {familia}: {string.Join(", ", suyos.Select(t => t.Nombre))}" + (tanque != null ? " (con un blindado rival)" : ""));
            var fichas = cuerpos.Select(c => CatalogoDeTropa.De(c.Clase)).ToList();
            var hizo = new Dictionary<Soldier, (int n, string estados)>();
            void Anotar() { foreach (var c in cuerpos) { var v = SoldadoDeTipo.De(c); if (v != null) hizo[c] = (v.Conducta.Decisiones, string.Join(",", v.Conducta.Vistos)); } }
            // La escuadra entera desde arriba y despues un plano cercano de cada uno. Durante la toma se los cura, para que los seis lleguen a verse.
            protegidos.Clear(); protegidos.AddRange(cuerpos);
            for (float s = 0f; s < 2.5f; s += Time.deltaTime) { Proteger(); Anotar(); yield return null; }
            var lienzos = FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.enabled).ToList();
            if (drv != null && drv.Rig != null) drv.Rig.enabled = false;
            cam = drv != null && drv.Rig != null && drv.Rig.Cam != null ? drv.Rig.Cam : Camera.main;
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += SinRombos;
            for (int i = 0; i < cuerpos.Count; i++)
            {
                var ficha = fichas[i]; var c = Vigente(d, cuerpos, i, ficha, centro);
                Cartel(ficha.Nombre, ficha.QueHace);
                int vivos = d.Tienda.Unidades.Count(u => u.Soldado != null && u.Soldado.Team == TeamId.Enemy && u.Soldado.Health.IsAlive);
                for (int k = vivos; k < 4; k++) d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero, centro, EnElSuelo(centro + new Vector3((k - 1.5f) * 3f, 0f, 13f)));
                float grados = AnguloLibre(c);
                var foco = c.transform.position;
                for (float s = 0f; s < 3.4f; s += Time.deltaTime)
                {
                    c = Vigente(d, cuerpos, i, ficha, centro);
                    Proteger(); Anotar();
                    foreach (var l in lienzos) if (l != null) l.enabled = false;   // el HUD se vuelve a prender solo
                    foco = Vector3.Lerp(foco, c.transform.position, s == 0f ? 1f : 8f * Time.deltaTime);
                    Mirar(Orbita(foco, grados + s * 7f, 3.9f, 1.3f), foco + Vector3.up * 0.25f);
                    yield return null;
                }
            }
            cartel = null; protegidos.Clear();
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= SinRombos;
            foreach (var c in lienzos) if (c != null) c.enabled = true;
            if (drv != null && drv.Rig != null) { drv.Rig.enabled = true; drv.Rig.CentrarRtsEn(centro, 11f); }
            if (tanque != null && tanque.Vehiculo != null) Destroy(tanque.Vehiculo.gameObject);
            for (int i = 0; i < cuerpos.Count; i++) if (hizo.TryGetValue(cuerpos[i], out var h)) { if (h.n > 0) trabajaron++; Log($"  {fichas[i].Nombre}: mando {h.n} cuadros ({h.estados})"); }
        }
        EntradaVirtual.IgnorarHumano = false;
        Log($"Tipos: {trabajaron} de {CatalogoDeTropa.Tipos.Count} hicieron lo suyo en la partida");
    }

    // Los cuerpos se reciclan: el de uno que cayo puede volver con el rival. Si ya no es el de la ficha, llega otro igual.
    Soldier Vigente(DominioDirector d, List<Soldier> cuerpos, int i, FichaDeTropa ficha, Vector3 centro)
    {
        var c = cuerpos[i];
        if (c != null && c.gameObject.activeInHierarchy && c.Team == TeamId.Player && c.Clase == ficha.Clase && c.Health.IsAlive) return c;
        var u = d.Tienda.Regalar(TeamId.Player, CatalogoDeUnidades.De(ficha.Clase), centro, EnElSuelo(centro + new Vector3(0f, 0f, -8f)));
        if (u == null || u.Soldado == null) return c;
        Log($"{ficha.Nombre} habia caido: llega otro");
        protegidos.Remove(c); protegidos.Add(u.Soldado);
        return cuerpos[i] = u.Soldado;
    }

    // De tres cuartos por delante; si una pared tapa, el siguiente angulo.
    static float AnguloLibre(Soldier c)
    {
        float frente = c.transform.eulerAngles.y;
        foreach (float g in new[] { 35f, -35f, 80f, -80f, 130f, -130f, 180f })
        {
            var ojo = Orbita(c.transform.position, frente + g, 3.9f, 1.3f);
            if (!Physics.Linecast(c.transform.position + Vector3.up * 0.4f, ojo, out var h, ~0, QueryTriggerInteraction.Ignore) || h.collider.GetComponentInParent<Soldier>() != null) return frente + g;
        }
        return frente + 35f;
    }

    static Vector3 EnElSuelo(Vector3 p) => NavMesh.SamplePosition(p, out var h, 8f, NavMesh.AllAreas) ? h.position : p;

    static void VaciarTropa(DominioDirector d)
    {
        var yo = PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.Brain != null ? PlayerInputDriver.Activo.Brain.Current : null;
        foreach (var s in d.Tienda.Unidades.Select(u => u.Soldado).ToList())
        {
            if (s == null || s == yo) continue;
            d.Tienda.Olvidar(s);
            FabricaDeSoldados.Retirar(s);
        }
    }
}
