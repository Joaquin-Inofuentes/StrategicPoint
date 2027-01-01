using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Dominio
{
    // Fase 4 (F): en lugar del panel de ordenes, una tira arriba (tienda, fusileros por ronda, quien sigue y quien actua
    // solo) y un rotulo sobre cada unidad propia.
    public partial class DominioHud
    {
        public const float DistanciaDeRotulo = 70f;
        Text porRondaTexto, conductasTexto;
        readonly List<Text> rotulos = new List<Text>();
        public string TextoDeConductas => conductasTexto != null ? conductasTexto.text : "";
        public string TextoPorRonda => porRondaTexto != null ? porRondaTexto.text : "";

        public void CambiarPorRonda(int paso)
        {
            if (mando == null || !mando.Autonomas) return;
            mando.ElegirPorRonda(mando.PorRonda + paso);
            Refrescar();
        }

        void ArmarRefuerzos()
        {
            var arriba = new Vector2(0.5f, 1f);
            var tira = Panel(Raiz, "Refuerzos", arriba, new Vector2(0f, -170f), new Vector2(560f, 30f));
            UiKit.Redondear(tira.GetComponent<Image>());
            var medio = new Vector2(0f, 0.5f);
            FondoDe(BotonConTexto(tira, SP.Tutorial.TextosTactiles.De("TIENDA  [Ñ]"), medio, new Vector2(3f, 0f), new Vector2(110f, 26f), () => AbrirTienda(!TiendaAbierta))).color = UiKit.Primario;
            BotonConTexto(tira, "-", medio, new Vector2(120f, 0f), new Vector2(28f, 26f), () => CambiarPorRonda(-1));
            porRondaTexto = Texto(tira, "", 14, medio, new Vector2(150f, 0f), new Vector2(188f, 26f));
            BotonConTexto(tira, "+", medio, new Vector2(340f, 0f), new Vector2(28f, 26f), () => CambiarPorRonda(1));
            conductasTexto = Texto(tira, "", 14, medio, new Vector2(372f, 0f), new Vector2(184f, 26f));
            conductasTexto.color = UiKit.Dorado;
        }

        void RefrescarRefuerzos()
        {
            if (porRondaTexto == null || mando == null) return;
            Poner(porRondaTexto, "FUSILEROS CADA " + (int)MandoDeDominio.SegundosPorRonda + " S: " + mando.PorRonda);
            int siguen = 0, solas = 0, van = 0;
            var drv = SP.Player.PlayerInputDriver.Activo;
            var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
            foreach (var s in ActorRegistry.All)
            {
                if (!EsTropa(s, yo)) continue;
                var c = mando.ConductaDe(s);
                if (c == ConductaDeTropa.Sigue) siguen++; else if (c == ConductaDeTropa.AlPunto) van++; else solas++;
            }
            Poner(conductasTexto, "SIGUEN " + siguen + " · SOLAS " + solas + (van > 0 ? " · AL PUNTO " + van : ""));
        }

        bool EsTropa(Soldier s, Soldier yo)
            => s != null && s != yo && s.Team == bando && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy;

        void ActualizarEtiquetas()
        {
            if (mando == null || !mando.Autonomas || Raiz == null) return;
            int n = 0;
            var camara = CamaraPrincipal.Actual;
            if (camara != null && marcador.Fase != FaseDePartida.Terminada && !TiendaAbierta)
            {
                var drv = SP.Player.PlayerInputDriver.Activo;
                var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
                var area = Raiz.rect.size;
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!EsTropa(s, yo)) continue;
                    var p = camara.WorldToViewportPoint(s.transform.position + Vector3.up * 1.35f);
                    if (p.z <= 0f || p.z > DistanciaDeRotulo || p.x < 0f || p.x > 1f || p.y < 0f || p.y > 1f) continue;
                    if (n == rotulos.Count)
                    {
                        var t = Texto(Raiz, "", 12, Vector2.zero, Vector2.zero, new Vector2(90f, 16f));
                        t.rectTransform.pivot = new Vector2(0.5f, 0f);
                        t.fontStyle = FontStyle.Bold;
                        t.gameObject.AddComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.95f);
                        t.transform.SetAsFirstSibling();
                        rotulos.Add(t);
                    }
                    var r = rotulos[n++];
                    r.gameObject.SetActive(true);
                    r.rectTransform.anchoredPosition = new Vector2(p.x * area.x, p.y * area.y);
                    var c = mando.ConductaDe(s);
                    Poner(r, c == ConductaDeTropa.Sigue ? "TE SIGUE" : c == ConductaDeTropa.AlPunto ? "AL PUNTO" : "SOLO");
                    r.color = c == ConductaDeTropa.Sigue ? UiKit.Dorado : c == ConductaDeTropa.AlPunto ? UiKit.Exito : new Color(0.62f, 0.8f, 1f);
                }
            }
            for (; n < rotulos.Count; n++) rotulos[n].gameObject.SetActive(false);
        }
    }
}
