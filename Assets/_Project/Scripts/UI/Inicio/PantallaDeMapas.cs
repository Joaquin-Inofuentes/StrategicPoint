using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Core;
using SP.Metricas;
using SP.UI.Modos;

namespace SP.UI.Inicio
{
    // [fase 3] Niveles o mapas del modo elegido, cada uno con su record (puntaje maximo y en cuanto tiempo). Tocar uno ENTRA DIRECTO:
    // PartidaActual.Elegir(modo, mapa) y a cargar, sin confirmacion ni pantalla intermedia. Los ajustes que antes tenian pantalla
    // propia (dificultad, duracion...) son botones de esta misma pantalla. ESC / B / VOLVER: un paso atras, a los modos.
    public sealed class PantallaDeMapas : MonoBehaviour
    {
        public const string NombreDelPanel = "PanelMapas", NombreDeVolver = "VolverDeMapas", NombreAnterior = "PaginaAnterior", NombreSiguiente = "PaginaSiguiente";
        public const string Ayuda = "Elegí y entrás directo  ·  ESC vuelve", AyudaTactil = "Tocá un mapa y entrás directo";
        public const string TextoBloqueado = "BLOQUEADO · ", TextoHecho = "(COMPLETADO)";

        public sealed class Ficha
        {
            public Mapa Mapa;
            public Button Boton;
            public Text Nombre, Record;
        }

        Transform raiz;
        Vector2 dispuesto;
        Text titulo, ayuda, pagina;
        Button volver, anterior, siguiente;
        readonly List<Ficha> fichas = new List<Ficha>();
        readonly List<Button> opciones = new List<Button>();
        readonly List<Text> textosDeOpcion = new List<Text>();
        int porPagina = 1, columnas = 1;
        bool cargando, ventanaDeOpcion;

        public Modo Modo { get; private set; }
        public IReadOnlyList<Ficha> Fichas => fichas;
        public IReadOnlyList<Button> Opciones => opciones;
        public Button Volver => volver;
        public Button Anterior => anterior;
        public Button Siguiente => siguiente;
        public Text Titulo => titulo;
        public Text TextoDeAyuda => ayuda;
        public Text TextoDePagina => pagina;
        public int Pagina { get; private set; }
        public int Paginas => Mathf.Max(1, (fichas.Count + porPagina - 1) / porPagina);
        public int PorPagina => porPagina;
        public bool Cargando => cargando;
        public Ficha FichaDe(string idDeMapa) => fichas.Find(f => f.Mapa.Id == idDeMapa);

        public static PantallaDeMapas Abrir(Transform raiz, Modo modo)
        {
            var go = PiezasDeMenu.Panel(raiz, NombreDelPanel, PiezasDeMenu.Fondo);
            var p = go.AddComponent<PantallaDeMapas>();
            p.raiz = raiz; p.Modo = modo;
            p.Armar();
            go.transform.SetAsLastSibling();
            Transiciones.Aparecer(go);
            PiezasDeMenu.Pantalla("mapas");   // solo "pantalla": el modo ya viaja en modo_elegido (catalogo de Docs/METRICAS.md)
            p.ElegirPrimero();
            return p;
        }

        void Armar()
        {
            titulo = PiezasDeMenu.Texto(transform, "Titulo", Modo.Nombre, 32, UiKit.Dorado);
            ayuda = PiezasDeMenu.Texto(transform, "Ayuda", SP.Player.PerfilesEnPantalla.EsTactil ? AyudaTactil : Ayuda, 15, UiKit.TextoSuave);
            pagina = PiezasDeMenu.Texto(transform, "Pagina", "", 15, UiKit.TextoSuave);

            foreach (var o in Modo.Opciones)
            {
                var opcion = o;
                var b = PiezasDeMenu.Boton(transform, "Opcion_" + opcion.Id, UiKit.Neutro);
                var t = PiezasDeMenu.Texto(b.transform, "Texto", opcion.Texto() + "   >", 18, Color.white);
                b.onClick.AddListener(() => { opcion.Cambiar(); t.text = opcion.Texto() + "   >"; });
                opciones.Add(b); textosDeOpcion.Add(t);
            }

            foreach (var m in Modo.Mapas)
            {
                if (!m.SeVe) continue;
                var mapa = m;
                var b = PiezasDeMenu.Boton(transform, "Mapa_" + mapa.Id, Modo.Color);
                var f = new Ficha { Mapa = mapa, Boton = b };
                f.Nombre = PiezasDeMenu.Texto(b.transform, "Nombre", mapa.NombreCompleto, 20, Color.white);
                f.Record = PiezasDeMenu.Texto(b.transform, "Record", "", 15, UiKit.Dorado);
                b.onClick.AddListener(() => Elegir(f));
                fichas.Add(f);
            }

            volver = PiezasDeMenu.Boton(transform, NombreDeVolver, PiezasDeMenu.Volver);
            PiezasDeMenu.Texto(volver.transform, "Texto", "VOLVER", 20, Color.white);
            volver.onClick.AddListener(Cerrar);
            anterior = PiezasDeMenu.Boton(transform, NombreAnterior, UiKit.Neutro);
            PiezasDeMenu.Texto(anterior.transform, "Texto", "< ANTERIORES", 18, Color.white);
            anterior.onClick.AddListener(() => IrAPagina(Pagina - 1, true));
            siguiente = PiezasDeMenu.Boton(transform, NombreSiguiente, UiKit.Neutro);
            PiezasDeMenu.Texto(siguiente.transform, "Texto", "MÁS >", 18, Color.white);
            siguiente.onClick.AddListener(() => IrAPagina(Pagina + 1, true));

            Refrescar();
            Disponer(PiezasDeMenu.Lienzo(raiz));
        }

        // Record de cada mapa (o por que esta bloqueado).
        public void Refrescar()
        {
            foreach (var f in fichas)
            {
                string motivo = f.Mapa.MotivoDeBloqueo;
                bool abierto = motivo.Length == 0;
                var marca = Records.Mejor(Modo.Id, f.Mapa.Record);
                f.Record.text = abierto ? Records.Texto(marca) : TextoBloqueado + motivo;
                f.Record.color = !abierto ? UiKit.Falta : marca.Hay ? UiKit.Dorado : UiKit.TextoSuave;
                f.Boton.GetComponent<Image>().color = abierto ? Modo.Color : new Color(0.2f, 0.22f, 0.26f);
                bool hecho = abierto && f.Mapa.Completado;
                f.Nombre.text = f.Mapa.NombreCompleto + (hecho ? "  " + TextoHecho : "");
                f.Nombre.color = hecho ? UiKit.Exito : new Color(1f, 1f, 1f, abierto ? 1f : 0.55f);
            }
            for (int i = 0; i < opciones.Count; i++) textosDeOpcion[i].text = Modo.Opciones[i].Texto() + "   >";
        }

        // Reparte todo en un lienzo de ese tamaño. Las fichas que no entran pasan a otra pagina (nunca se achican hasta no leerse).
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float W = lienzo.x, H = lienzo.y, k = PiezasDeMenu.Escala(lienzo);
            bool vertical = PiezasDeMenu.EsVertical(lienzo);
            float margen = 14f * k, aire = 8f * k, ancho = W - 40f;
            float arriba = H * 0.5f - margen;
            PiezasDeMenu.Poner(titulo, new Vector2(0f, arriba - 20f * k), new Vector2(Mathf.Min(ancho, 760f * k), 40f * k), 32f * k);
            arriba -= 40f * k;
            PiezasDeMenu.Poner(ayuda, new Vector2(0f, arriba - 12f * k), new Vector2(ancho, 24f * k), 16f * k);
            arriba -= 24f * k + aire;

            // Ajustes del modo, en renglones.
            if (opciones.Count > 0)
            {
                int porRenglon = Mathf.Min(opciones.Count, vertical ? 1 : opciones.Count > 2 ? 2 : opciones.Count);
                float altoOp = PiezasDeMenu.AltoDeBoton * k, anchoOp = Mathf.Min((ancho - aire * (porRenglon - 1)) / porRenglon, 440f * k);
                int renglones = (opciones.Count + porRenglon - 1) / porRenglon;
                for (int i = 0; i < opciones.Count; i++)
                {
                    int r = i / porRenglon, c = i % porRenglon, enRenglon = r == renglones - 1 ? opciones.Count - r * porRenglon : porRenglon;
                    PiezasDeMenu.Poner(opciones[i], new Vector2((c - (enRenglon - 1) * 0.5f) * (anchoOp + aire), arriba - altoOp * 0.5f - r * (altoOp + aire)), new Vector2(anchoOp, altoOp), 18f * k);
                }
                arriba -= renglones * (altoOp + aire);
            }

            // Pie: ANTERIORES, VOLVER, MÁS y el numero de pagina.
            float abajo = -H * 0.5f + margen, altoPie = PiezasDeMenu.AltoDeBoton * k;
            float anchoVolver = Mathf.Min(200f * k, (ancho - aire * 2f) / 3f), anchoPag = Mathf.Min(190f * k, (ancho - aire * 2f) / 3f);
            PiezasDeMenu.Poner(volver, new Vector2(0f, abajo + altoPie * 0.5f), new Vector2(anchoVolver, altoPie), 20f * k);
            PiezasDeMenu.Poner(anterior, new Vector2(-(anchoVolver + anchoPag) * 0.5f - aire, abajo + altoPie * 0.5f), new Vector2(anchoPag, altoPie), 18f * k);
            PiezasDeMenu.Poner(siguiente, new Vector2((anchoVolver + anchoPag) * 0.5f + aire, abajo + altoPie * 0.5f), new Vector2(anchoPag, altoPie), 18f * k);
            abajo += altoPie + aire;
            PiezasDeMenu.Poner(pagina, new Vector2(0f, abajo + 10f * k), new Vector2(ancho, 20f * k), 15f * k);
            abajo += 20f * k + aire;

            // Fichas: cuantas columnas y filas entran sin bajar del tamaño minimo.
            float minW = 290f * k, minH = 64f * k, maxH = 100f * k, zonaAlto = Mathf.Max(minH, arriba - abajo);
            columnas = Mathf.Clamp(Mathf.FloorToInt((ancho + aire) / (minW + aire)), 1, 3);
            int filas = Mathf.Max(1, Mathf.FloorToInt((zonaAlto + aire) / (minH + aire)));
            porPagina = columnas * filas;
            int enLaMasLlena = Mathf.Min(porPagina, Mathf.Max(1, fichas.Count));
            columnas = Mathf.Min(columnas, enLaMasLlena);
            int filasUsadas = (enLaMasLlena + columnas - 1) / columnas;
            var ficha = new Vector2(Mathf.Min((ancho - aire * (columnas - 1)) / columnas, 440f * k), Mathf.Min(maxH, (zonaAlto - aire * (filasUsadas - 1)) / filasUsadas));
            float centroY = (arriba + abajo) * 0.5f;
            for (int i = 0; i < fichas.Count; i++)
            {
                int j = i % porPagina, enPagina = Mathf.Min(porPagina, fichas.Count - (i / porPagina) * porPagina);
                int filasDePagina = (enPagina + columnas - 1) / columnas, fila = j / columnas, col = j % columnas;
                int enFila = fila == filasDePagina - 1 ? enPagina - fila * columnas : columnas;
                var pos = new Vector2((col - (enFila - 1) * 0.5f) * (ficha.x + aire), centroY + ((filasUsadas - 1) * 0.5f - fila) * (ficha.y + aire));
                var f = fichas[i];
                PiezasDeMenu.Poner((RectTransform)f.Boton.transform, pos, ficha);
                PiezasDeMenu.Poner(f.Nombre, new Vector2(0f, ficha.y * 0.19f), new Vector2(ficha.x - 16f * k, ficha.y * 0.50f), Mathf.Min(21f * k, ficha.y * 0.34f));
                PiezasDeMenu.Poner(f.Record, new Vector2(0f, -ficha.y * 0.26f), new Vector2(ficha.x - 16f * k, ficha.y * 0.34f), Mathf.Min(15f * k, ficha.y * 0.24f));
            }
            IrAPagina(Pagina, false);
        }

        public void IrAPagina(int n, bool elegir)
        {
            Pagina = Mathf.Clamp(n, 0, Paginas - 1);
            for (int i = 0; i < fichas.Count; i++) fichas[i].Boton.gameObject.SetActive(i / porPagina == Pagina);
            bool varias = Paginas > 1;
            anterior.gameObject.SetActive(varias && Pagina > 0);
            siguiente.gameObject.SetActive(varias && Pagina < Paginas - 1);
            pagina.gameObject.SetActive(varias);
            pagina.text = "PÁGINA " + (Pagina + 1) + " DE " + Paginas;
            Navegacion();
            if (elegir) ElegirPrimero();
        }

        void ElegirPrimero()
        {
            int primero = Pagina * porPagina;
            // El primero ABIERTO de la pagina (si hay CONTINUAR, es el primero).
            for (int i = primero; i < Mathf.Min(fichas.Count, primero + porPagina); i++)
                if (fichas[i].Mapa.Abierto) { UiKit.Elegir(fichas[i].Boton); return; }
            UiKit.Elegir(primero < fichas.Count ? fichas[primero].Boton : volver);
        }

        // Navegacion explicita: opciones arriba, fichas de la pagina en grilla, pie abajo.
        void Navegacion()
        {
            int primero = Pagina * porPagina, n = Mathf.Min(porPagina, fichas.Count - primero);
            Button primeraFicha = n > 0 ? fichas[primero].Boton : volver;
            for (int i = 0; i < opciones.Count; i++)
                opciones[i].navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = i > 0 ? opciones[i - 1] : null, selectOnLeft = i > 0 ? opciones[i - 1] : null,
                    selectOnDown = i + 1 < opciones.Count ? opciones[i + 1] : primeraFicha, selectOnRight = i + 1 < opciones.Count ? opciones[i + 1] : null,
                };
            Button ultimaOpcion = opciones.Count > 0 ? opciones[opciones.Count - 1] : null;
            for (int j = 0; j < n; j++)
            {
                int col = j % columnas;
                var nav = new Navigation { mode = Navigation.Mode.Explicit };
                if (col > 0) nav.selectOnLeft = fichas[primero + j - 1].Boton;
                if (col < columnas - 1 && j + 1 < n) nav.selectOnRight = fichas[primero + j + 1].Boton;
                nav.selectOnUp = j >= columnas ? fichas[primero + j - columnas].Boton : ultimaOpcion;
                nav.selectOnDown = j + columnas < n ? fichas[primero + j + columnas].Boton : j / columnas < (n - 1) / columnas ? fichas[primero + n - 1].Boton : volver;
                fichas[primero + j].Boton.navigation = nav;
            }
            Button ultimaFicha = n > 0 ? fichas[primero + n - 1].Boton : ultimaOpcion;
            volver.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = ultimaFicha, selectOnLeft = anterior.gameObject.activeSelf ? anterior : null, selectOnRight = siguiente.gameObject.activeSelf ? siguiente : null };
            anterior.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = ultimaFicha, selectOnRight = volver };
            siguiente.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = ultimaFicha, selectOnLeft = volver };
        }

        // Tocar un mapa: entra directo.
        public void Elegir(Ficha f)
        {
            if (cargando || f == null) return;
            string motivo = f.Mapa.MotivoDeBloqueo;
            if (motivo.Length > 0) { ayuda.text = f.Mapa.Nombre + ": " + motivo; ayuda.color = UiKit.Falta; return; }
            cargando = true;
            if (!CatalogoDeModos.Entrar(Modo, f.Mapa)) { cargando = false; ayuda.text = "No se pudo abrir " + f.Mapa.Nombre; ayuda.color = UiKit.Falta; return; }
            // El mapa se publica como quedo dicho en PartidaActual (CONTINUAR de zombis lo resuelve al capitulo que retoma).
            MetricasBus.Publicar(EventosDeMetricas.MapaElegido, ("modo", Modo.Id), ("mapa", PartidaActual.Mapa));
        }

        public bool ElegirPorId(string idDeMapa)
        {
            var f = FichaDe(idDeMapa);
            if (f == null) return false;
            Elegir(f);
            return cargando;
        }

        // Un paso atras: a los modos (la pantalla de modos mira cuando este panel deja de existir).
        public void Cerrar()
        {
            if (cargando) return;
            var yo = gameObject;
            cargando = true;   // no se elige nada mientras se va
            Transiciones.Desaparecer(yo, () => PiezasDeMenu.Destruir(yo));
        }

        void Update()
        {
            var lienzo = PiezasDeMenu.Lienzo(raiz);
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
            if (cargando) return;
            // Una opcion abrio su propia ventana (la libreta en papel): mientras viva, las teclas son de ella; y el cuadro en que se
            // cierra tampoco cuenta (su ESC no cierra ademas esta pantalla).
            bool hayVentana = false;
            foreach (var o in Modo.Opciones) if (o.Abierta != null && o.Abierta()) hayVentana = true;
            if (hayVentana) { ventanaDeOpcion = true; return; }
            if (ventanaDeOpcion) { ventanaDeOpcion = false; UiKit.Elegir(opciones.Count > 0 ? opciones[0] : volver); return; }
            if (Atras.Pedido()) { Cerrar(); return; }
            if (Paginas <= 1) return;
            // Paginas con RePag / AvPag o los gatillos de arriba del mando.
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            if ((kb != null && kb.pageDownKey.wasPressedThisFrame) || (pad != null && pad.rightShoulder.wasPressedThisFrame)) IrAPagina(Pagina + 1, true);
            else if ((kb != null && kb.pageUpKey.wasPressedThisFrame) || (pad != null && pad.leftShoulder.wasPressedThisFrame)) IrAPagina(Pagina - 1, true);
        }
    }
}
