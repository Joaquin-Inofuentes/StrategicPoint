using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Rts
{
    // Los recorridos de las unidades propias sobre el suelo: flechas que avanzan. Patrullas siempre; secuencias, con la unidad elegida.
    public sealed class LineasDeOrdenes
    {
        const float Alto = 0.22f, Ancho = 0.45f;
        const int MaximoDeNumeros = 12;

        public struct Recorrido { public List<Vector3> Puntos; public bool Patrulla, Cerrado; public int Primero; }

        readonly RtsControles c;
        readonly Transform raiz;
        readonly List<LineRenderer> lineas = new List<LineRenderer>();
        readonly List<Text> numeros = new List<Text>();
        readonly List<Vector3> puntos = new List<Vector3>(16);
        Material verde, azul;
        Texture2D flechas;
        int usadas;

        public int Visibles => usadas;

        public LineasDeOrdenes(RtsControles controles, Transform padre)
        {
            c = controles;
            raiz = new GameObject("LineasDeOrdenes").transform;
            raiz.SetParent(padre, false);
        }

        // Los puntos de lo que va a hacer la unidad. False si no hay nada que mostrar. Publico: es lo que se comprueba.
        public static bool De(RtsControles c, RtsUnidad u, bool elegida, List<Vector3> salida, out bool patrulla, out bool cerrado)
        {
            salida.Clear();
            patrulla = cerrado = false;
            if (u.Bando != c.Director.Vista || !u.Viva) return false;
            var cola = c.Colas.De(u);
            if (cola != null && !cola.Vacia)
            {
                patrulla = cerrado = cola.Ciclica;
                if (!elegida && !cola.Ciclica) return false;
                if (!cerrado) salida.Add(u.Posicion);
                for (int i = 0; i < cola.Pasos.Count; i++)
                {
                    var p = cola.Pasos[i];
                    salida.Add(p.Objetivo != null && p.Objetivo.Viva ? p.Objetivo.Posicion : p.Punto);
                }
                return salida.Count > 1;
            }
            if (u.Orden != Orden.Patrullar) return false;
            patrulla = true;
            salida.Add(u.Origen); salida.Add(u.Destino);
            return true;
        }

        public void Actualizar(Transform lienzo, Camera camara, float escala)
        {
            if (verde == null) Materiales();
            usadas = 0;
            int numero = 0;
            foreach (var u in c.Director.Unidades)
            {
                if (u.Bando != c.Director.Vista) continue;
                bool elegida = c.Seleccion.Contains(u);
                if (!De(c, u, elegida, puntos, out bool patrulla, out bool cerrado)) continue;
                Linea(patrulla, cerrado);
                // Numeros de la secuencia de la primera unidad elegida.
                if (numero == 0 && elegida && c.Colas.De(u) != null)
                    for (int i = cerrado ? 0 : 1; i < puntos.Count && numero < MaximoDeNumeros; i++) Numero(numero++, lienzo, camara, escala, puntos[i]);
            }
            for (int i = usadas; i < lineas.Count; i++) lineas[i].enabled = false;
            for (int i = numero; i < numeros.Count; i++) numeros[i].transform.parent.gameObject.SetActive(false);
            var corrimiento = new Vector2(-Time.unscaledTime * 1.6f % 1f, 0f);
            verde.mainTextureOffset = azul.mainTextureOffset = corrimiento;
        }

        void Linea(bool patrulla, bool cerrado)
        {
            if (usadas == lineas.Count) lineas.Add(Nueva());
            var l = lineas[usadas++];
            l.enabled = true;
            l.sharedMaterial = patrulla ? azul : verde;
            l.loop = cerrado && puntos.Count > 2;
            l.positionCount = puntos.Count;
            for (int i = 0; i < puntos.Count; i++) l.SetPosition(i, new Vector3(puntos[i].x, Alto, puntos[i].z));
        }

        LineRenderer Nueva()
        {
            var go = new GameObject("Recorrido");
            go.transform.SetParent(raiz, false);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);   // la cinta, acostada sobre el suelo
            var l = go.AddComponent<LineRenderer>();
            l.alignment = LineAlignment.TransformZ;
            l.textureMode = LineTextureMode.Tile;
            l.widthMultiplier = Ancho;
            l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            l.receiveShadows = false;
            return l;
        }

        void Materiales()
        {
            // Una punta de flecha y un hueco: repetida, marca el sentido.
            flechas = new Texture2D(32, 16, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            var px = new Color32[32 * 16];
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 32; x++)
                {
                    float d = Mathf.Abs(y - 7.5f), punta = 24f - d * 1.4f;
                    bool si = d < 1.6f || (x <= punta && x > punta - 7f);
                    px[y * 32 + x] = new Color32(255, 255, 255, (byte)(si ? 235 : 0));
                }
            flechas.SetPixels32(px);
            flechas.Apply(false);
            var sombra = Shader.Find("Sprites/Default");
            verde = new Material(sombra) { mainTexture = flechas, color = new Color(0.38f, 0.95f, 0.48f, 0.9f) };
            azul = new Material(sombra) { mainTexture = flechas, color = new Color(0.4f, 0.7f, 1f, 0.9f) };
        }

        void Numero(int i, Transform lienzo, Camera camara, float escala, Vector3 donde)
        {
            if (i == numeros.Count)
            {
                var r = PiezasDeHud.Panel(lienzo, "Punto" + i, Vector2.zero, Vector2.zero, new Vector2(18f, 18f), 0.85f);
                r.GetComponent<Image>().raycastTarget = false;
                var t = PiezasDeHud.Texto(r, (i + 1).ToString(), 12, TextAnchor.MiddleCenter);
                r.SetAsFirstSibling();
                numeros.Add(t);
            }
            var p = camara.WorldToScreenPoint(donde + Vector3.up * Alto);
            var caja = (RectTransform)numeros[i].transform.parent;
            caja.gameObject.SetActive(p.z > 0f);
            caja.anchoredPosition = (Vector2)p / escala;
        }

        public void Soltar()
        {
            RtsMundo.Quitar(verde); RtsMundo.Quitar(azul); RtsMundo.Quitar(flechas);
        }
    }
}
