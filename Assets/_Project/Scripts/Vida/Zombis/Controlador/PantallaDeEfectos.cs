using SP.Zombis;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Vida.Plaga
{
    // Lo que ve la persona local cuando tiene ceguera, tinta o el HUD apagado.
    public sealed class PantallaDeEfectos : MonoBehaviour
    {
        Image velo;
        Text aviso;
        SupervivienteZombi yo;
        System.Collections.Generic.IReadOnlyList<SupervivienteZombi> equipo;

        public static void Crear(Transform padre, System.Collections.Generic.IReadOnlyList<SupervivienteZombi> equipo)
        {
            var go = new GameObject("EfectosDePlaga", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(padre, false);
            var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 4;
            var p = go.AddComponent<PantallaDeEfectos>();
            p.equipo = equipo;
            p.velo = new GameObject("Velo", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            p.velo.transform.SetParent(go.transform, false);
            var r = p.velo.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            p.velo.raycastTarget = false; p.velo.color = Color.clear;
            p.aviso = new GameObject("Aviso", typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
            p.aviso.transform.SetParent(go.transform, false);
            var q = p.aviso.rectTransform; q.anchorMin = new Vector2(0.2f, 0.16f); q.anchorMax = new Vector2(0.8f, 0.24f); q.offsetMin = q.offsetMax = Vector2.zero;
            p.aviso.font = SP.Presentation.FuentesBelicas.Para(0); p.aviso.fontSize = 20; p.aviso.alignment = TextAnchor.MiddleCenter; p.aviso.raycastTarget = false;
        }

        void Update()
        {
            if (yo == null)
            {
                for (int i = 0; i < equipo.Count; i++) if (equipo[i] != null && equipo[i].Jugador == SP.Red.IdsDeJugador.Local) yo = equipo[i];
                return;
            }
            Color color = Color.clear;
            if (EstadosDeVictima.Tiene(yo, EstadoV.HudApagado)) color = new Color(0.02f, 0.05f, 0.08f, 0.55f);
            if (EstadosDeVictima.Tiene(yo, EstadoV.Tinta)) color = new Color(0.03f, 0.02f, 0.05f, 0.75f);
            if (EstadosDeVictima.Tiene(yo, EstadoV.Cegado)) color = new Color(1f, 0.98f, 0.9f, Mathf.Clamp01(EstadosDeVictima.Queda(yo, EstadoV.Cegado) / 1.5f) * 0.96f);
            if (velo.color != color) velo.color = color;
            string texto = "";
            for (int i = 0; i < EstadosDeVictima.Cuantos; i++)
                if (EstadosDeVictima.Tiene(yo, (EstadoV)i)) { texto = Nombres[i]; break; }
            if (aviso.text != texto) aviso.text = texto;
        }

        static readonly string[] Nombres =
        {
            "LENTO", "CONGELADO", "PEGADO AL PISO", "DERRIBADO", "PISO RESBALADIZO", "ALGO TE ATRAE", "TIEMPO LENTO", "CEGADO", "TINTA EN LOS OJOS", "NO OIS NADA", "SIN HUD", "MIRA SACUDIDA",
            "ARMA TRABADA", "DESARMADO", "SIN CURACION", "VIDA MAXIMA REDUCIDA", "PROTECCION ROTA", "MARCADO: LA HORDA VA POR VOS", "INFECTADO", "ENVENENADO", "SANGRANDO: QUEDATE QUIETO",
            "PARASITOS: EMPUJA PARA SACARLOS", "ARDIENDO", "RADIACION"
        };
    }
}
