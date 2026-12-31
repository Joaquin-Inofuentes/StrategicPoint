using System.Collections.Generic;
using System.Linq;
using SP.Combat;
using SP.Dominio;
using UnityEngine;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // Fase 4, area F, sobre Captura de puestos: sin panel de ordenes, reclutas por ronda y tropa que actua sola.
    public static partial class ChecksCoherencia
    {
        [Coherencia("F4-F-PANEL Captura de puestos no tiene el panel de ordenes; trae tienda, reclutas por ronda y quien sigue; bandera y horda no cambian")]
        static List<string> F4RtsPanel()
        {
            var f = new List<string>();
            foreach (bool autonomas in new[] { true, false })
            {
                using var o = new Objetos();
                var m = new Marcador();
                var e = new Economia(m);
                var t = new TiendaFalsa { Economia = e };
                var mando = o.Nuevo<MandoDeDominio>();
                mando.Autonomas = autonomas;
                mando.Configurar(TeamId.Player, BanderasDePrueba(), t, () => t.Tropa(TeamId.Player), () => null);
                var hud = o.Nuevo<DominioHud>();
                hud.Configurar(TeamId.Player, m, e, BanderasDePrueba(), t, mando);
                var textos = hud.Raiz.GetComponentsInChildren<Text>(true).Select(x => x.text).ToList();
                bool panel = textos.Any(x => x.StartsWith("CONMIGO  [") || x.StartsWith("DEFENDER  ["));
                if (autonomas)
                {
                    if (panel || hud.Raiz.Find("Mando") != null) f.Add("sigue el panel de ordenes");
                    if (!textos.Any(x => x.StartsWith("TIENDA"))) f.Add("se perdio el boton de la tienda");
                    if (!hud.TextoPorRonda.EndsWith(": 0")) f.Add("no muestra los reclutas por ronda: " + hud.TextoPorRonda);
                    hud.CambiarPorRonda(2);
                    if (mando.PorRonda != 2 || !hud.TextoPorRonda.EndsWith(": 2")) f.Add("no se puede elegir cuantos comprar");
                    hud.CambiarPorRonda(99);
                    if (mando.PorRonda != MandoDeDominio.MaximoPorRonda) f.Add("sin tope de reclutas por ronda");
                    hud.CambiarPorRonda(-99);
                    if (mando.PorRonda != 0) f.Add("no se puede dejar de comprar");
                    var fuera = new List<string>();
                    foreach (RectTransform hijo in hud.Raiz) RevisarDentro(hijo, new Rect(Vector2.zero, DominioHud.Referencia), fuera);
                    f.AddRange(fuera);
                }
                else if (!panel) f.Add("bandera / horda perdieron su panel de ordenes");
            }
            return f;
        }

        [Coherencia("F4-F-SOLAS sin orden la tropa va a las banderas que no son propias; el recluta nuevo no sigue al jugador; las rondas compran lo elegido")]
        static List<string> F4RtsSolas()
        {
            var f = new List<string>();
            using var o = new Objetos();
            var m = new Marcador();
            var e = new Economia(m);
            var t = new TiendaFalsa { Economia = e };
            var banderas = BanderasDePrueba();
            var mando = o.Nuevo<MandoDeDominio>();
            mando.Autonomas = true;
            mando.EsPropia = i => i == ReglasDeDominio.BanderaA;
            mando.Configurar(TeamId.Player, banderas, t, () => t.Tropa(TeamId.Player), () => null);
            e.Subsidiar(TeamId.Player, 2000);
            mando.ElegirPorRonda(2);
            mando.TickDeRonda(MandoDeDominio.SegundosPorRonda - 1f);
            if (t.Compradas != 0) f.Add("compra antes de la ronda");
            mando.TickDeRonda(1.5f);
            if (t.Compradas != 2) f.Add("la ronda compro " + t.Compradas + " (elegidos 2)");
            for (int i = 0; i < 4; i++) mando.Tick(1f);
            var tropa = t.Tropa(TeamId.Player);
            if (tropa.Count == 0) { f.Add("sin tropa"); return f; }
            foreach (var u in tropa)
            {
                if (mando.TieneOrden(u.Id)) f.Add("un recluta nuevo quedo con orden");
                var destino = mando.ObjetivoDe(u.Posicion, u.Id);
                if (!destino.HasValue || Vector3.Distance(destino.Value, banderas[ReglasDeDominio.BanderaA]) < 5f) f.Add("va sola a una bandera propia o a ninguna");
            }
            if (t.Unidades.Any(u => !u.Destino.HasValue && Plano(u.Posicion, banderas[ReglasDeDominio.BanderaA]) < 1f)) f.Add("hay unidades quietas sin orden");
            return f;
        }
    }
}
