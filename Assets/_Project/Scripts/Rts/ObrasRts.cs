using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Enemigos;
using SP.Mensajeria;

namespace SP.Rts
{
    // Lo que se ve de una obra: material de construccion, andamio, obrero martillando con chispas y polvo, y los segundos que faltan.
    public sealed class ObrasRts
    {
        public const string RutaDelShader = "Shaders/SP_Obra";
        const float GolpesPorSegundo = 2.2f;

        sealed class Obra
        {
            public GameObject Andamio;
            public Text Segundos;
            public readonly List<(Renderer dibujo, Material antes)> Materiales = new List<(Renderer, Material)>();
        }

        sealed class Martillo { public Transform Pivote; public float Fase; }

        readonly RtsControles c;
        readonly Dictionary<RtsEdificio, Obra> obras = new Dictionary<RtsEdificio, Obra>();
        readonly Dictionary<RtsUnidad, Martillo> martillos = new Dictionary<RtsUnidad, Martillo>();
        readonly List<RtsEdificio> terminadas = new List<RtsEdificio>();
        readonly List<RtsUnidad> sueltos = new List<RtsUnidad>();
        Material material;

        public ObrasRts(RtsControles controles) { c = controles; }

        // Cada obrero suma al avance: con dos, la mitad de tiempo. Sin nadie, lo que tardaria uno.
        public static int SegundosDeObra(float avance, float segundos, int obreros)
            => Mathf.CeilToInt(Mathf.Clamp01(1f - avance) * segundos / Mathf.Max(1, obreros));

        static bool Trabajando(RtsUnidad u)
        {
            if (u.Orden != Orden.Construir || u.Obra == null || !u.Obra.Viva || !u.Viva) return false;
            var d = u.Posicion - u.Obra.Posicion; d.y = 0f;
            return d.magnitude <= u.Obra.Radio + 2.2f;
        }

        public void Actualizar(Transform lienzo, Camera camara, float escala)
        {
            Terminadas();
            foreach (var e in c.Director.Edificios)
            {
                if (e.Listo || !e.Viva) continue;
                if (!obras.TryGetValue(e, out var o)) obras[e] = o = Empezar(e, lienzo);
                int obreros = 0;
                foreach (var u in c.Director.Unidades) if (u.Obra == e && Trabajando(u)) obreros++;
                o.Andamio.SetActive(!e.Oculta);
                var p = camara.WorldToScreenPoint(e.Posicion + Vector3.up * (e.Ficha.Alto + 2.6f));
                var caja = (RectTransform)o.Segundos.transform.parent;
                bool mia = e.Bando == c.Director.Vista && p.z > 0f;
                caja.gameObject.SetActive(mia);
                if (!mia) continue;
                caja.anchoredPosition = (Vector2)p / escala;
                string t = SegundosDeObra(e.Avance, e.Ficha.Segundos, obreros).ToString();
                if (o.Segundos.text != t) o.Segundos.text = t;
                o.Segundos.color = obreros > 0 ? new Color(1f, 0.86f, 0.3f) : new Color(0.7f, 0.72f, 0.76f);   // gris: nadie la levanta
            }
            Martillar();
        }

        Obra Empezar(RtsEdificio e, Transform lienzo)
        {
            var o = new Obra();
            if (material == null)
            {
                var s = RecursosCache.Cargar<Shader>(RutaDelShader);
                if (s != null) material = new Material(s);
            }
            if (material != null)
                foreach (var r in e.Modelo.GetComponentsInChildren<Renderer>())
                {
                    o.Materiales.Add((r, r.sharedMaterial));
                    r.sharedMaterial = material;
                }
            o.Andamio = Andamio(e);
            var caja = PiezasDeHud.Nodo(lienzo, "Obra", Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(100f, 44f));
            o.Segundos = PiezasDeHud.Texto(caja, "", 34, TextAnchor.MiddleCenter);
            caja.SetAsFirstSibling();
            return o;
        }

        static GameObject Andamio(RtsEdificio e)
        {
            var g = new GameObject("Andamio");
            g.transform.SetParent(e.Raiz, false);
            var madera = KitDeEnemigo.Material("rts_andamio", new Color(0.72f, 0.5f, 0.2f), 0.1f, 0f, new Color(0.14f, 0.09f, 0f));
            float m = e.Ficha.Lado * 0.5f, h = e.Ficha.Alto;
            var poste = MallaProcedural.Caja(new Vector3(0.14f, h, 0.14f), 0.02f);
            var tabla = MallaProcedural.Caja(new Vector3(m * 2f, 0.1f, 0.14f), 0.02f);
            for (int i = 0; i < 4; i++)
            {
                var giro = Quaternion.Euler(0f, 90f * i, 0f);
                KitDeEnemigo.Pieza(g.transform, "Poste", poste, madera, giro * new Vector3(m, 0f, m) + Vector3.up * (h * 0.5f));
                KitDeEnemigo.Pieza(g.transform, "Tabla", tabla, madera, giro * new Vector3(0f, 0f, m) + Vector3.up * (h * 0.66f), new Vector3(0f, 90f * i, 0f));
            }
            return g;
        }

        void Terminadas()
        {
            terminadas.Clear();
            foreach (var par in obras) if (par.Key.Listo || !par.Key.Viva) terminadas.Add(par.Key);
            foreach (var e in terminadas)
            {
                var o = obras[e];
                obras.Remove(e);
                foreach (var (dibujo, antes) in o.Materiales) if (dibujo != null) dibujo.sharedMaterial = antes;
                if (o.Andamio != null) RtsMundo.Quitar(o.Andamio);
                if (o.Segundos != null) RtsMundo.Quitar(o.Segundos.transform.parent.gameObject);
            }
        }

        // El soldado no tiene animacion de obra: un martillo que golpea, mirando a la construccion.
        void Martillar()
        {
            sueltos.Clear();
            foreach (var par in martillos) if (!Trabajando(par.Key)) sueltos.Add(par.Key);
            foreach (var u in sueltos)
            {
                if (martillos[u].Pivote != null) RtsMundo.Quitar(martillos[u].Pivote.gameObject);
                martillos.Remove(u);
            }
            foreach (var u in c.Director.Unidades)
            {
                if (u.Tipo != TipoDeUnidad.Obrero || !Trabajando(u)) continue;
                if (!martillos.TryGetValue(u, out var m)) martillos[u] = m = Nuevo(u);
                var hacia = u.Obra.Posicion - u.Posicion; hacia.y = 0f;
                if (hacia.sqrMagnitude > 0.1f) u.Raiz.rotation = Quaternion.LookRotation(hacia);
                float antes = m.Fase;
                m.Fase += Time.deltaTime * GolpesPorSegundo;
                float f = m.Fase % 1f;
                // Sube despacio y baja de golpe.
                m.Pivote.localRotation = Quaternion.Euler(f < 0.75f ? Mathf.Lerp(70f, -60f, f / 0.75f) : Mathf.Lerp(-60f, 70f, (f - 0.75f) * 4f), 0f, 0f);
                if ((int)antes == (int)m.Fase || u.Oculta) continue;
                var golpe = u.Posicion + hacia.normalized * 0.9f;
                golpe.y = 0.9f;
                Dibuja.Choque.SpawnArmorSparks(golpe, -hacia.normalized);
                if ((int)m.Fase % 3 == 0) Dibuja.Choque.Spawn(new Vector3(golpe.x, 0.25f, golpe.z), new Color(0.62f, 0.52f, 0.38f), 0.8f, 0.6f);
            }
        }

        static Martillo Nuevo(RtsUnidad u)
        {
            var p = new GameObject("Martillo").transform;
            p.SetParent(u.Raiz, false);
            p.localPosition = new Vector3(0.3f, 0.35f, 0.25f);
            var mango = KitDeEnemigo.Material("rts_mango", new Color(0.5f, 0.33f, 0.16f), 0.1f, 0f, null);
            var hierro = KitDeEnemigo.Material("rts_hierro", new Color(0.75f, 0.77f, 0.8f), 0.5f, 0f, new Color(0.1f, 0.1f, 0.1f));
            KitDeEnemigo.Pieza(p, "Mango", MallaProcedural.Caja(new Vector3(0.09f, 0.09f, 0.75f), 0.01f), mango, new Vector3(0f, 0f, 0.35f));
            KitDeEnemigo.Pieza(p, "Cabeza", MallaProcedural.Caja(new Vector3(0.22f, 0.4f, 0.2f), 0.03f), hierro, new Vector3(0f, 0f, 0.74f));
            return new Martillo { Pivote = p };
        }

        public void Soltar() => RtsMundo.Quitar(material);
    }
}
