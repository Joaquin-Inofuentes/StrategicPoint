using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Combat;
using SP.Rts;
using SP.UI.Inicio;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // Fase 8: secuencias, patrulla, teclas, cursor, produccion, guarnicion e iconos del RTS.
    public static partial class ChecksCoherencia
    {
        static List<string> F8Partida(Action<RtsDirector, RtsControles, List<string>> prueba)
        {
            var f = new List<string>();
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            var control = new GameObject("Controles");
            try
            {
                d.Preparar(0);
                var c = control.AddComponent<RtsControles>();
                c.Iniciar(d);
                c.LeerEntrada = false;
                prueba(d, c, f);
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                Object.DestroyImmediate(control);
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
            }
            return f;
        }

        static RtsUnidad F8Soldado(RtsDirector d, Vector3 p) => d.CrearUnidad(TeamId.Player, TipoDeUnidad.Fusilero, p);

        [Coherencia("F8-RTS-COLA con secuencia las ordenes se encadenan y se cumplen en orden; sin ella la nueva reemplaza todo")]
        static List<string> F8Cola() => F8Partida((d, c, f) =>
        {
            var u = F8Soldado(d, new Vector3(-30f, 0f, -44f));
            var rival = d.CrearUnidad(TeamId.Enemy, TipoDeUnidad.Fusilero, new Vector3(0f, 0f, -44f));
            c.Seleccionar(new[] { u });
            c.SecuenciaFija = true;
            Vector3 a = new Vector3(-20f, 0f, -44f), b = new Vector3(-20f, 0f, -34f);
            c.OrdenEn(a, null, null);
            c.OrdenEn(b, null, null);
            c.OrdenEn(rival.Posicion, rival, null);
            var cola = c.Colas.De(u);
            if (cola == null || cola.Pasos.Count != 3) { f.Add("no quedan 3 pasos"); return; }
            if (u.Orden != SP.Rts.Orden.Mover || Vector3.Distance(u.Destino, cola.Pasos[0].Punto) > 0.6f) f.Add("no empieza por el primero");
            c.Colas.Tick(0.1f);
            if (cola.Pasos.Count != 3) f.Add("avanza sin terminar");
            u.Orden = SP.Rts.Orden.Quieto;   // llego
            c.Colas.Tick(0.1f);
            if (Vector3.Distance(u.Destino, b) > 0.6f || cola.Pasos.Count != 2) f.Add("no pasa al segundo punto");
            u.Orden = SP.Rts.Orden.Quieto;
            c.Colas.Tick(0.1f);
            if (u.Orden != SP.Rts.Orden.Atacar || u.Objetivo != rival) f.Add("el tercer paso no ataca");
            c.SecuenciaFija = false;
            c.OrdenEn(a, null, null);
            if (c.Colas.De(u) != null || u.Orden != SP.Rts.Orden.Mover) f.Add("una orden sin secuencia no borra la cola");
            c.SecuenciaFija = true;
            c.OrdenEn(b, null, null);
            if (c.Colas.De(u).Pasos.Count != 2) f.Add("la secuencia no respeta lo que ya estaba haciendo");
            c.Detener();
            if (c.Colas.De(u) != null) f.Add("detener no borra la cola");
        });

        [Coherencia("F8-RTS-PATRULLA la patrulla se dibuja (tambien sin elegir) y con secuencia es una ruta de varios puntos")]
        static List<string> F8Patrulla() => F8Partida((d, c, f) =>
        {
            var u = F8Soldado(d, new Vector3(-30f, 0f, -44f));
            var puntos = new List<Vector3>();
            c.Seleccionar(new[] { u });
            c.OrdenEn(new Vector3(-22f, 0f, -44f), null, null);
            if (LineasDeOrdenes.De(c, u, false, puntos, out _, out _)) f.Add("una marcha comun sin elegir dibuja linea");
            c.CambiarModo(ModoDeClic.Patrullar);
            c.OrdenEn(new Vector3(-18f, 0f, -44f), null, null);
            if (!LineasDeOrdenes.De(c, u, false, puntos, out bool patrulla, out _) || !patrulla || puntos.Count != 2) f.Add("la patrulla simple no se dibuja");
            c.SecuenciaFija = true;
            c.CambiarModo(ModoDeClic.Patrullar);
            c.OrdenEn(new Vector3(-18f, 0f, -34f), null, null);
            c.OrdenEn(new Vector3(-30f, 0f, -34f), null, null);
            if (c.Modo != ModoDeClic.Patrullar) f.Add("en secuencia el modo no queda armado");
            if (!LineasDeOrdenes.De(c, u, false, puntos, out patrulla, out bool cerrado) || !patrulla || !cerrado || puntos.Count != 4) f.Add("la ruta no tiene 4 puntos cerrados: " + puntos.Count);
            var cola = c.Colas.De(u);
            for (int i = 0; i < 6; i++) { u.Orden = SP.Rts.Orden.Quieto; c.Colas.Tick(0.1f); }
            if (c.Colas.De(u) != cola || cola.Pasos.Count != 4) f.Add("la ruta no vuelve a empezar");
        });

        [Coherencia("F8-RTS-TECLAS WASD es de la camara: ningun panel repite tecla ni usa W A S D, T o G, y entra en 15 botones")]
        static List<string> F8Teclas() => F8Partida((d, c, f) =>
        {
            var vedadas = new List<Key>(PanelDeComandos.TeclasDeCamara) { Key.T, Key.G };
            void Revisar(string donde)
            {
                var l = c.Comandos();
                var usadas = new HashSet<Key>();
                if (l.Count > 15) f.Add($"{donde}: {l.Count} botones");
                foreach (var x in l)
                {
                    if (x.Tecla == Key.None) continue;
                    if (vedadas.Contains(x.Tecla)) f.Add($"{donde}: {x.Texto} usa {x.Tecla}");
                    if (!usadas.Add(x.Tecla)) f.Add($"{donde}: {x.Tecla} repetida");
                }
            }
            d.Bando(TeamId.Player).Chatarra = d.Bando(TeamId.Player).Combustible = 9999;
            c.Seleccionar(d.Unidades.FindAll(u => u.Bando == TeamId.Player));
            Revisar("obreros");
            var ia = new RtsIA(d, TeamId.Player, 1);
            foreach (var ficha in RtsCatalogo.Edificios)
            {
                var e = d.Buscar(TeamId.Player, ficha.Tipo) ?? d.CrearEdificio(TeamId.Player, ficha.Tipo, ia.Sitio(ficha.Tipo, 0f) ?? Vector3.zero, true);
                c.SeleccionarEdificio(e);
                for (int i = 0; i < Mathf.Max(1, RtsControles.Paginas(ficha.Tipo)); i++) { Revisar(ficha.Nombre); c.PasarPagina(ficha.Tipo); }
            }
        });

        [Coherencia("F8-RTS-CURSOR el cursor dice que hara el clic segun lo que hay debajo")]
        static List<string> F8Cursor()
        {
            var f = new List<string>();
            var con = new ContextoDeCursor { HayUnidades = true, HayInfanteria = true };
            void Pide(string que, ContextoDeCursor x, TipoDeCursor t) { if (CursorPorObjetivo.De(x) != t) f.Add($"{que}: {CursorPorObjetivo.De(x)} en vez de {t}"); }
            Pide("suelo", con, TipoDeCursor.Mover);
            var x1 = con; x1.Enemigo = true; Pide("enemigo", x1, TipoDeCursor.Atacar);
            x1 = con; x1.PuedeEntrar = true; Pide("guarnicion", x1, TipoDeCursor.Entrar);
            x1 = con; x1.SobreRoca = true; Pide("roca", x1, TipoDeCursor.Cubrir);
            x1.HayInfanteria = false; Pide("vehiculo en roca", x1, TipoDeCursor.NoSePuede);
            x1 = con; x1.Modo = ModoDeClic.Patrullar; Pide("patrullar", x1, TipoDeCursor.Patrullar);
            x1 = con; x1.Modo = ModoDeClic.Construir; Pide("obra mal puesta", x1, TipoDeCursor.NoSePuede);
            x1 = con; x1.FueraDelMapa = true; Pide("fuera", x1, TipoDeCursor.NoSePuede);
            x1 = con; x1.SobreElHud = true; Pide("hud", x1, TipoDeCursor.Normal);
            Pide("sin seleccion", new ContextoDeCursor(), TipoDeCursor.Normal);
            var cursor = new CursorRts(null);
            foreach (TipoDeCursor t in Enum.GetValues(typeof(TipoDeCursor)))
            {
                if (t == TipoDeCursor.Normal) continue;
                if (!Array.Exists(cursor.Textura(t).GetPixels32(), p => p.a > 0)) f.Add(t + ": cursor vacio");
            }
            cursor.Soltar();
            return f;
        }

        [Coherencia("F8-RTS-PRODUCCION la lista agrupa lo que se crea por edificio, con segundos, y agranda el elegido")]
        static List<string> F8Produccion() => F8Partida((d, c, f) =>
        {
            var centro = d.Buscar(TeamId.Player, TipoDeEdificio.Centro);
            d.Bando(TeamId.Player).Chatarra = 2000;
            c.Hud.Refrescar();
            if (c.Hud.Produccion.Visible) f.Add("se ve sin nada en produccion");
            d.Entrenar(centro, TipoDeUnidad.Obrero); d.Entrenar(centro, TipoDeUnidad.Obrero);
            var lista = new ListaDeProduccion();
            var g = lista.Armar(d.Edificios, TeamId.Player, null);
            if (g.Count != 1 || g[0].Edificio != centro || g[0].Items.Count != 2 || g[0].Agrandado) { f.Add("grupos mal armados"); return; }
            if (g[0].Items[0].Segundos != Mathf.CeilToInt(RtsCatalogo.De(TipoDeUnidad.Obrero).Segundos)) f.Add("segundos: " + g[0].Items[0].Segundos);
            c.Hud.Refrescar();
            if (!c.Hud.Produccion.Visible || c.Hud.Produccion.Filas != 3) { f.Add("filas: " + c.Hud.Produccion.Filas); return; }
            float chica = c.Hud.Produccion.AltoDeFila(1);
            c.SeleccionarEdificio(centro);
            c.Hud.Refrescar();
            if (c.Hud.Produccion.AltoDeFila(1) <= chica) f.Add("el grupo elegido no se agranda");
            if (ObrasRts.SegundosDeObra(0.5f, 20f, 2) != 5 || ObrasRts.SegundosDeObra(0.5f, 20f, 0) != 10) f.Add("segundos de obra");
        });

        [Coherencia("F8-RTS-GUARNICION la infanteria entra a vehiculos y edificios con cupo, sale con la tecla y al caer lo que la lleva")]
        static List<string> F8Guarnicion() => F8Partida((d, c, f) =>
        {
            var centro = d.Buscar(TeamId.Player, TipoDeEdificio.Centro);
            var u = F8Soldado(d, new Vector3(-30f, 0f, -44f));
            var obrero = d.Unidades.Find(x => x.Bando == TeamId.Player && x.Tipo == TipoDeUnidad.Obrero);
            if (c.Guarnicion.Admite(centro, new[] { obrero })) f.Add("entra un obrero");
            c.Seleccionar(new[] { u });
            c.OrdenEn(centro.Posicion, centro, null);
            if (u.Orden != SP.Rts.Orden.Mover) f.Add("no camina hasta el edificio");
            if (!c.Guarnicion.Meter(u, centro) || u.Viva || d.Unidades.Contains(u) || c.Guarnicion.Cantidad(centro) != 1) f.Add("no queda adentro");
            c.SeleccionarEdificio(centro);
            var salir = c.Comandos().Find(x => x.Tecla == PanelDeComandos.TeclaSalir);
            if (salir.Accion == null) { f.Add("sin boton de salir"); return; }
            salir.Accion();
            if (!u.Viva || !d.Unidades.Contains(u) || c.Guarnicion.Cantidad(centro) != 0) f.Add("no sale");
            var casa = d.CrearEdificio(TeamId.Player, TipoDeEdificio.Vivienda, new RtsIA(d, TeamId.Player, 1).Sitio(TipoDeEdificio.Vivienda, 12f) ?? Vector3.zero, true);
            c.Guarnicion.Meter(u, casa);
            casa.Salud.TakeDamage(999999, -1);
            c.Guarnicion.Tick(0.1f);
            if (!u.Viva || !d.Unidades.Contains(u)) f.Add("al caer el edificio no reaparece");
        });

        [Coherencia("F8-RTS-ICONOS cada unidad, edificio, mejora y orden tiene su dibujo")]
        static List<string> F8Iconos()
        {
            var f = new List<string>();
            var claves = new List<string> { "mover", "atacar-mover", "atacar", "patrullar", "detener", "mantener", "reunion", "cancelar", "salir", "entrar", "mas",
                "secuencia", "secuencia-si", "cubrir", "no", "chatarra", "combustible", "cupo", "reloj", "candado" };
            foreach (var u in RtsCatalogo.Unidades) claves.Add(DibujoDeIconosRts.De(u.Tipo));
            foreach (var e in RtsCatalogo.Edificios) claves.Add(DibujoDeIconosRts.De(e.Tipo));
            foreach (var m in RtsCatalogo.Mejoras) claves.Add(DibujoDeIconosRts.De(m.Id));
            foreach (var k in claves)
                using (var vh = new VertexHelper())
                {
                    DibujoDeIconosRts.Pintar(k, new Lapiz(vh, new Rect(0f, 0f, 100f, 60f), false));
                    if (vh.currentVertCount == 0) f.Add(k + ": sin dibujo");
                }
            return f;
        }
    }
}
