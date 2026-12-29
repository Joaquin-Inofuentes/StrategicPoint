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
            Log($"Familia {familia}: {string.Join(", ", suyos.Select(t => t.Nombre))}");
            var hizo = new Dictionary<Soldier, (int n, string estados)>();
            for (float s = 0f; s < 15f; s += Time.deltaTime)
            {
                // Uno por vez, lo que hace: el cartel sale de la ficha.
                if (hud != null && suyos.Count > 0) { var t = suyos[Mathf.Min((int)(s / 15f * suyos.Count), suyos.Count - 1)]; hud.Avisar(t.Nombre + ": " + t.QueHace); }
                foreach (var c in cuerpos) { var v = SoldadoDeTipo.De(c); if (v != null) hizo[c] = (v.Conducta.Decisiones, string.Join(",", v.Conducta.Vistos)); }
                yield return null;
            }
            foreach (var c in cuerpos) if (hizo.TryGetValue(c, out var h)) { if (h.n > 0) trabajaron++; Log($"  {CatalogoDeTropa.De(c.Clase).Nombre}: mando {h.n} cuadros ({h.estados})"); }
        }
        EntradaVirtual.IgnorarHumano = false;
        Log($"Tipos: {trabajaron} de {CatalogoDeTropa.Tipos.Count} hicieron lo suyo en la partida");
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
