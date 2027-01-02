using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using SP.UI;

namespace SP.Rts
{
    // El panel de lo elegido: iconos con cantidad, la vida, la orden en curso y los grupos.
    public sealed class FichaRts
    {
        const int Fichas = 8;
        readonly IconoRts[] iconos = new IconoRts[Fichas];
        readonly Text[] cuentas = new Text[Fichas];
        readonly IconoRts orden;
        readonly Text vida, grupos;
        readonly StringBuilder sb = new StringBuilder(128);
        readonly int[] porTipo = new int[RtsCatalogo.Unidades.Length];

        public FichaRts(Transform panel)
        {
            for (int i = 0; i < Fichas; i++)
            {
                var pos = new Vector2(36f + i * 63f, 12f);
                iconos[i] = IconoRts.Crear(panel, 56f, pos, new Vector2(0f, 0.5f));
                var rt = PiezasDeHud.Nodo(panel, "Cuenta" + i, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), pos + new Vector2(0f, -36f), new Vector2(60f, 18f));
                cuentas[i] = PiezasDeHud.Texto(rt, "", 15, TextAnchor.MiddleCenter);
            }
            orden = IconoRts.Crear(panel, 40f, new Vector2(110f, 16f), new Vector2(0f, 0.5f));
            vida = PiezasDeHud.Texto(PiezasDeHud.Nodo(panel, "Vida", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(180f, 16f), new Vector2(90f, 24f)), "", 18, TextAnchor.MiddleLeft);
            grupos = PiezasDeHud.Texto(panel, "", 12, TextAnchor.LowerRight);
            grupos.rectTransform.offsetMax = new Vector2(-6f, 0f); grupos.rectTransform.offsetMin = new Vector2(0f, 2f);
        }

        static string ClaveDe(Orden o)
        {
            switch (o)
            {
                case Orden.Mover: return "mover";
                case Orden.AtacarMover: return "atacar-mover";
                case Orden.Patrullar: return "patrullar";
                case Orden.Mantener: return "mantener";
                case Orden.Atacar: return "atacar";
                case Orden.Recolectar: return "chatarra";
                case Orden.Construir: return "e:1";
                default: return "";
            }
        }

        public void Pintar(RtsControles c)
        {
            var e = c.Edificio;
            int n = 0;
            sb.Clear();
            string icono = "";
            if (e != null)
            {
                Ficha(n++, DibujoDeIconosRts.De(e.Tipo), c.Guarnicion.Cantidad(e));
                sb.Num(e.Salud.Current).Append('/').Num(e.Salud.MaxHealth);
            }
            else if (c.Seleccion.Count == 1)
            {
                var u = c.Seleccion[0];
                Ficha(n++, DibujoDeIconosRts.De(u.Tipo), c.Guarnicion.Cantidad(u));
                sb.Num(u.Salud.Current).Append('/').Num(u.Salud.MaxHealth);
                if (u.Carga > 0) sb.Append("  +").Num(u.Carga);
                icono = ClaveDe(u.Orden);
            }
            else if (c.Seleccion.Count > 1)
            {
                System.Array.Clear(porTipo, 0, porTipo.Length);
                foreach (var u in c.Seleccion) porTipo[(int)u.Tipo]++;
                for (int t = 0; t < porTipo.Length && n < Fichas; t++)
                    if (porTipo[t] > 0) Ficha(n++, DibujoDeIconosRts.De((TipoDeUnidad)t), porTipo[t]);
            }
            for (; n < Fichas; n++) { iconos[n].Poner(""); if (cuentas[n].text.Length > 0) cuentas[n].text = ""; }
            orden.Poner(icono);
            TextoSinBasura.Poner(vida, sb);
            sb.Clear();
            for (int i = 1; i <= 9; i++)
                if (c.Grupos[i].Count > 0) sb.Append("  ").Num(i).Append(':').Num(c.Grupos[i].Count);
            TextoSinBasura.Poner(grupos, sb);
        }

        void Ficha(int i, string clave, int cuenta)
        {
            iconos[i].Poner(clave);
            string t = cuenta > 0 ? cuenta.ToString() : "";
            if (cuentas[i].text != t) cuentas[i].text = t;
        }
    }
}
