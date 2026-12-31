using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.Red;

namespace SP.Zombis
{
    // Salmuera del Odre en los ojos: tapa el centro de la vista pero deja claras las franjas del HUD, dice que pasa y cuanto falta.
    // Manteniendo [Empujar] se limpia mas rapido (mejora 1).
    public sealed class Salmuera
    {
        public const float AceleraAlLimpiarse = 3f, AlfaEnElHud = 0.15f, AlfaAlCentro = 0.95f;

        readonly RawImage velo;
        readonly Text aviso;
        int segundosPintados = -1;
        static Texture2D mancha;

        // Lo que queda de ceguera despues de 'dt' (lo decide la autoridad con el comando del jugador).
        public static float Secar(float queda, float dt, int jugador)
        {
            bool limpia = queda > 0f && Sesion.Actual.TryComando(jugador, out var c) && c.Empujar;
            return Mathf.Max(0f, queda - dt * (limpia ? AceleraAlLimpiarse : 1f));
        }

        // Opacidad segun la altura de pantalla (0 abajo, 1 arriba): el HUD vive en las franjas de arriba y de abajo.
        public static float Alfa(float v) =>
            Mathf.Lerp(AlfaEnElHud, AlfaAlCentro, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.13f, 0.27f, Mathf.Min(v, 1f - v))));

        public Salmuera(Transform padre)
        {
            var go = new GameObject("Salmuera", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(padre, false);
            velo = go.GetComponent<RawImage>();
            velo.raycastTarget = false; velo.texture = Mancha(); velo.color = Color.clear;
            var rt = velo.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            aviso = TextoDeHud.Crear(rt, 30, new Vector2(900f, 90f), Color.white);
            aviso.rectTransform.anchorMin = aviso.rectTransform.anchorMax = new Vector2(0.5f, 0.57f);
            velo.enabled = false; aviso.enabled = false;
        }

        public void Poner(float segundos)
        {
            bool si = segundos > 0f;
            velo.enabled = aviso.enabled = si;
            if (!si) { segundosPintados = -1; return; }
            velo.color = new Color(1f, 1f, 1f, Mathf.Clamp01(segundos / 1.5f));
            int s = Mathf.CeilToInt(segundos);
            if (s == segundosPintados) return;
            segundosPintados = s;
            SP.Sonido.Voz.Dialogo.SiCambia(aviso.text, $"¡SALMUERA EN LOS OJOS! · {s} s\n<size=22>MANTENÉ [V] PARA LIMPIARTE</size>");
                aviso.text = $"¡SALMUERA EN LOS OJOS! · {s} s\n<size=22>MANTENÉ [V] PARA LIMPIARTE</size>";
        }

        static Texture2D Mancha()
        {
            if (mancha != null) return mancha;
            const int ancho = 256, alto = 144;
            mancha = new Texture2D(ancho, alto, TextureFormat.RGBA32, false) { name = "salmuera", wrapMode = TextureWrapMode.Clamp };
            var p = new Color32[ancho * alto];
            for (int y = 0; y < alto; y++)
                for (int x = 0; x < ancho; x++)
                {
                    float gota = Mathf.PerlinNoise(x * 0.028f, y * 0.045f), grano = Mathf.PerlinNoise(x * 0.12f + 7f, y * 0.12f + 3f);
                    var c = Color.Lerp(new Color(0.42f, 0.52f, 0.59f), new Color(0.62f, 0.72f, 0.78f), Mathf.Clamp01((gota - 0.3f) * 1.6f));
                    c.a = Alfa((y + 0.5f) / alto) * Mathf.Lerp(0.96f, 1.04f, grano);
                    p[y * ancho + x] = c;
                }
            mancha.SetPixels32(p); mancha.Apply(false, true);
            return mancha;
        }
    }

    static class TextoDeHud
    {
        public static Text Crear(Transform padre, int cuerpo, Vector2 caja, Color color)
        {
            var go = new GameObject("T", typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(0); t.fontSize = cuerpo; t.color = color; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.rectTransform.sizeDelta = caja;
            var borde = go.GetComponent<Outline>();
            borde.effectColor = new Color(0f, 0f, 0f, 0.9f); borde.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }
    }

    // Marcadores sobre la vista: compañeros caidos o agarrados, esten donde esten (mejora 2), y especiales cercanos que quedan
    // fuera de la pantalla, con su direccion y distancia (mejora 3). Solo lee el estado: en red sirve igual.
    public sealed class MarcadoresZombi
    {
        public const float AlcanceDeAviso = 22f;
        const float MinX = 0.1f, MaxX = 0.9f, MinY = 0.2f, MaxY = 0.78f;

        readonly Transform padre;
        readonly List<Text> textos = new List<Text>();
        readonly List<int> claves = new List<int>();
        int usados;

        public MarcadoresZombi(Transform raiz) => padre = raiz;

        public int Visibles => usados;
        public string TextoDe(int i) => textos[i].text;

        // Punto de la pantalla (0..1) donde marcar 'mundo'; 'fuera' si no esta a la vista y se lo pega al borde que corresponde.
        public static Vector2 Proyectar(Transform camara, float fovVertical, float aspecto, Vector3 mundo, out bool fuera)
        {
            Vector3 l = camara.InverseTransformPoint(mundo);
            float t = Mathf.Tan(fovVertical * 0.5f * Mathf.Deg2Rad);
            if (l.z <= 0.1f) { fuera = true; return new Vector2(l.x >= 0f ? MaxX : MinX, 0.3f); }
            var v = new Vector2(0.5f + l.x / (2f * l.z * t * aspecto), 0.5f + l.y / (2f * l.z * t));
            fuera = v.x < 0.02f || v.x > 0.98f || v.y < 0.02f || v.y > 0.98f;
            return new Vector2(Mathf.Clamp(v.x, MinX, MaxX), Mathf.Clamp(v.y, MinY, MaxY));
        }

        public static string Rumbo(Transform camara, Vector3 mundo)
        {
            Vector3 f = camara.forward, d = mundo - camara.position;
            f.y = d.y = 0f;
            float a = Vector3.SignedAngle(f, d, Vector3.up);
            return Mathf.Abs(a) <= 45f ? "DELANTE" : Mathf.Abs(a) >= 135f ? "DETRAS" : a > 0f ? "A LA DERECHA" : "A LA IZQUIERDA";
        }

        public void Refrescar(Camera camara, IReadOnlyList<SupervivienteZombi> equipo, SupervivienteZombi yo, IReadOnlyList<Infectado> especiales)
        {
            usados = 0;
            var c = camara.transform;
            foreach (var s in equipo)
            {
                if (s == yo || !s.Vivo || (s.EnPie && s.AgarradoPor == null)) continue;
                var p = Proyectar(c, camara.fieldOfView, camara.aspect, s.transform.position + Vector3.up * 0.9f, out _);
                int metros = Mathf.RoundToInt(Vector3.Distance(s.transform.position, yo.transform.position));
                bool caido = s.Estado == EstadoDeSuperviviente.Caido;
                int dato = caido ? Mathf.CeilToInt(s.Desangre) : 0;
                if (Poner(p, caido ? new Color(1f, 0.35f, 0.25f) : new Color(1f, 0.65f, 0.2f), (s.Jugador << 24) | (metros << 12) | (dato << 1) | (caido ? 1 : 0), out var t))
                    t.text = caido ? $"+ {s.Nombre.ToUpperInvariant()} CAIDO\n{metros} m · {dato} s" : $"! {s.Nombre.ToUpperInvariant()} AGARRADO\n{metros} m";
            }
            foreach (var e in especiales)
            {
                if (e == null || !e.Salud.IsAlive || e.Ignorable || !(e is InfectadoOdre || e is InfectadoAnzuelo || e is InfectadoZancudo || e is InfectadoCampanero)) continue;
                float d = Vector3.Distance(e.transform.position, yo.transform.position);
                if (d > AlcanceDeAviso) continue;
                var p = Proyectar(c, camara.fieldOfView, camara.aspect, e.transform.position + Vector3.up * 1.2f, out bool fuera);
                if (!fuera) continue;   // lo que se ve no necesita aviso
                string rumbo = Rumbo(c, e.transform.position);
                int metros = Mathf.RoundToInt(d);
                if (Poner(p, new Color(1f, 0.82f, 0.25f), unchecked((int)0x80000000) | (e.Id << 10) | (metros << 3) | rumbo.Length % 8, out var t))
                    t.text = $"{e.name.ToUpperInvariant()} {rumbo}\n{metros} m";
            }
            for (int i = usados; i < textos.Count; i++) textos[i].enabled = false;
        }

        public void Ocultar()
        {
            usados = 0;
            foreach (var t in textos) t.enabled = false;
        }

        // True si el texto de ese lugar tiene que reescribirse.
        bool Poner(Vector2 p, Color color, int clave, out Text t)
        {
            if (usados == textos.Count) { textos.Add(TextoDeHud.Crear(padre, 17, new Vector2(260f, 44f), Color.white)); claves.Add(0); }
            int i = usados++;
            t = textos[i];
            // Dos marcas en el mismo sitio se apilan.
            for (int j = 0; j < i; j++)
                if (Mathf.Abs(textos[j].rectTransform.anchorMin.x - p.x) < 0.12f && Mathf.Abs(textos[j].rectTransform.anchorMin.y - p.y) < 0.065f)
                    p.y = textos[j].rectTransform.anchorMin.y + 0.07f;
            t.enabled = true; t.color = color;
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = p;
            if (claves[i] == clave) return false;
            claves[i] = clave;
            return true;
        }
    }
}
