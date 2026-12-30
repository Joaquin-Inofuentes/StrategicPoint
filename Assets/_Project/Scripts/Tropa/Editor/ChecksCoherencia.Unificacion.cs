using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Player;
using SP.Rts;
using SP.Tropa;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // UNI-*: una sola base de soldado para todos los modos (Docs/UNIFICACION/AUDITORIA.md).
    public static partial class ChecksCoherencia
    {
        // Los modelos del comienzo (SoldierVariantBuilder): ninguna clase puede traer otro cuerpo.
        static readonly string[] MallasOriginales = { "Fusilero", "Asalto", "Medico", "Francotirador", "Flanqueador" };

        // Con bandos iguales la IA no pregunta de que lado esta: nadie queda del lado del rival de la campana.
        [Coherencia("UNI-BANDO-01")]
        static List<string> UniBandosIguales()
        {
            var f = new List<string>();
            bool antes = Projectile.BandosIguales;
            try
            {
                Projectile.BandosIguales = false;
                if (!Bandos.ComoPropio(TeamId.Player) || !Bandos.ComoRival(TeamId.Enemy)) f.Add("en la campana cambiaron las ventajas de cada bando");
                Projectile.BandosIguales = true;
                if (Bandos.ComoRival(TeamId.Player) || Bandos.ComoRival(TeamId.Enemy)) f.Add("con bandos iguales alguno sigue como rival");
                // La conducta, no solo la pregunta: los dos cumplen la misma orden y despues sostienen el punto o no, segun el modo.
                var d = DomEscenario();
                try
                {
                    foreach (bool iguales in new[] { false, true })
                    {
                        Projectile.BandosIguales = iguales;
                        foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                        {
                            var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = bando == TeamId.Player ? d.prefabAliado : d.prefabEnemigo, Nombre = "Parejo", Bando = bando,
                                Clase = ClaseDeTropa.Fusilero, Vida = 100, Rumbo = Quaternion.identity, Punto = new Vector3(60f, 0f, 60f) });
                            s.Brain.IssueMoveOrder(s.transform.position);
                            for (int i = 0; i < 40 && s.Brain.State == SP.Ai.AiState.MovingToOrder; i++) s.Brain.Tick(0.1f);
                            bool espera = iguales || bando == TeamId.Player;
                            if (s.Brain.State == SP.Ai.AiState.MovingToOrder) f.Add($"{bando}: no cumple la orden, no se midio");
                            else if (s.Brain.MantienePosicion != espera) f.Add($"{bando} con bandos {(iguales ? "iguales" : "de campana")}: sostiene el punto = {s.Brain.MantienePosicion}");
                            FabricaDeSoldados.Retirar(s);
                        }
                    }
                }
                finally { d.Liberar(); }
            }
            finally { Projectile.BandosIguales = antes; }
            return f;
        }

        [Coherencia("UNI-CLASE-01")]
        static List<string> UniCatalogoDeTropa()
        {
            var f = new List<string>();
            var clases = (ClaseDeTropa[])Enum.GetValues(typeof(ClaseDeTropa));
            if (CatalogoDeTropa.Todas.Count != clases.Length - 1) f.Add($"{clases.Length - 1} clases y {CatalogoDeTropa.Todas.Count} fichas");
            for (int i = 0; i < CatalogoDeTropa.Todas.Count; i++)
            {
                var x = CatalogoDeTropa.Todas[i];
                if ((int)x.Clase != i + 1) f.Add($"{x.Nombre}: fuera del orden del enum");
                if (Array.IndexOf(MallasOriginales, x.Malla) < 0) f.Add($"{x.Nombre}: la malla {x.Malla} no es de las originales");
                if (Resources.Load<Mesh>("Soldados/Mesh_" + x.Malla) == null) f.Add($"{x.Nombre}: falta Mesh_{x.Malla}");
                if (x.Arsenal == null || x.Arsenal.Length == 0 || string.IsNullOrEmpty(x.QueHace)) f.Add($"{x.Nombre}: sin arsenal o sin descripcion");
            }
            if (CatalogoDeTropa.Todas.Select(x => x.Nombre).Distinct().Count() != CatalogoDeTropa.Todas.Count) f.Add("nombres repetidos");
            return f;
        }

        // Dominio y RTS no definen soldados: los toman del catalogo, y el mismo soldado es igual en los dos.
        [Coherencia("UNI-CLASE-02")]
        static List<string> UniLosModosUsanElCatalogo()
        {
            var f = new List<string>();
            foreach (var i in CatalogoDeUnidades.Todos)
                if ((i.Categoria == CategoriaDeCompra.Soldado) != CatalogoDeTropa.Existe(i.Clase)) f.Add($"Dominio {i.Nombre}: clase {i.Clase}");
            foreach (var u in RtsCatalogo.Unidades)
            {
                if (u.Vehiculo) continue;
                if (!CatalogoDeTropa.Existe(u.Clase) || !string.Equals(CatalogoDeTropa.De(u.Clase).Nombre, u.Nombre, StringComparison.OrdinalIgnoreCase)) f.Add($"RTS {u.Nombre}: clase {u.Clase}");
            }
            return f;
        }

        [Coherencia("UNI-FABRICA-01")]
        static List<string> UniFabrica()
        {
            var f = new List<string>();
            var d = DomEscenario();
            try
            {
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                    foreach (var x in CatalogoDeTropa.Todas)
                    {
                        var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = bando == TeamId.Player ? d.prefabAliado : d.prefabEnemigo, Nombre = "Cualquiera",
                            Bando = bando, Clase = x.Clase, Vida = 77, Rumbo = Quaternion.identity });
                        if (s == null) { f.Add($"{x.Nombre} de {bando}: no nace"); continue; }
                        if (s.Clase != x.Clase || s.ClassName != x.Nombre) f.Add($"{bando}: pedi {x.Nombre} y salio {s.ClassName}");   // antes lo decidia el nombre del objeto
                        if (s.Role != x.Rol || s.Health.MaxHealth != 77) f.Add($"{x.Nombre}: rol {s.Role}, vida {s.Health.MaxHealth}");
                        if (!s.Weapon.Loadout.SequenceEqual(x.ArsenalPara(bando))) f.Add($"{x.Nombre} de {bando}: arsenal {string.Join(",", s.Weapon.Loadout)}");
                        if (!Mathf.Approximately(s.Motor.FactorDeClase, x.Rapidez) || s.Weapon.Granadas != x.Granadas) f.Add($"{x.Nombre}: rapidez o granadas");
                        if (s.Brain.PatrolCount != 0) f.Add($"{x.Nombre} de {bando}: nace con una ronda ajena y se va solo");
                        var def = SoldierClasses.Para(s);
                        if (def.Malla != x.Malla || def.Enemigo != (bando == TeamId.Enemy)) f.Add($"{x.Nombre} de {bando}: viste {def.Malla}");
                        FabricaDeSoldados.Retirar(s);
                        if (ActorRegistry.All.Contains(s)) f.Add($"{x.Nombre}: retirado y sigue registrado");
                    }
            }
            finally { d.Liberar(); }
            return f;
        }

        // Caido 10 s, auxiliable, y despues muerte de verdad: Dominio, los dos bandos.
        [Coherencia("UNI-CAIDA-01")]
        static List<string> UniCaidaEnDominio()
        {
            var f = new List<string>();
            var d = DomEscenario();
            try
            {
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    DomSoldado(d, bando, MapaDeDominio.Cuartel(bando));   // uno vivo: sin relevo gratis
                    var a = DomSoldado(d, bando, Vector3.zero); var b = DomSoldado(d, bando, Vector3.right * 20f);
                    DomMatar(a); DomMatar(b);
                    DomCorrer(d, ReglasDeCaida.SegundosCaido - 0.5f);
                    if (!Reanimacion.EstaCaido(a) || !Reanimacion.EstaCaido(b)) f.Add($"{bando}: a los 9,5 s ya no se lo puede auxiliar");
                    if (a.RestoDeCaida <= 0f || a.RestoDeCaida > 0.6f) f.Add($"{bando}: el reloj dice {a.RestoDeCaida}");
                    if (!Reanimacion.Ejecutar(a) || !a.Health.IsAlive) f.Add($"{bando}: no se levanta a los 9,5 s");
                    DomCorrer(d, 1f);
                    if (!a.Health.IsAlive || a.RestoDeCaida >= 0f) f.Add($"{bando}: el levantado sigue con el reloj");
                    if (b != null && (Reanimacion.EstaCaido(b) || Reanimacion.Ejecutar(b))) f.Add($"{bando}: a los 10,5 s se lo pudo revivir");
                    DomCorrer(d, ReglasDeCaida.SegundosDeDespedida + 0.5f);
                    if (b != null) f.Add($"{bando}: el cuerpo no se retira");
                    if (a == null) f.Add($"{bando}: retiraron al que estaba vivo");
                    // Una segunda caida cuenta de nuevo los 10 s.
                    DomMatar(a);
                    DomCorrer(d, 5f);
                    if (!Reanimacion.EstaCaido(a)) f.Add($"{bando}: la segunda caida dura menos");
                }
            }
            finally { d.Liberar(); }
            return f;
        }

        // Mientras lo estan levantando el reloj espera; si lo dejan, sigue.
        [Coherencia("UNI-CAIDA-02")]
        static string UniElAuxilioFrenaElReloj()
        {
            var d = DomEscenario();
            try
            {
                var medico = DomSoldado(d, TeamId.Player, Vector3.zero); var caido = DomSoldado(d, TeamId.Player, Vector3.right);
                DomMatar(caido);
                DomCorrer(d, 9f);
                for (int i = 0; i < 20; i++) { AccionesEnCurso.Reportar(medico, AccionesEnCurso.VerboDeRevivir, caido.transform.position, 0.5f, 1f, caido.transform); d.TickPartida(DomPaso); }
                if (!Reanimacion.EstaCaido(caido)) return "murio mientras lo levantaban";
                AccionesEnCurso.Terminar(medico);
                DomCorrer(d, 2f);
                return caido != null && Reanimacion.EstaCaido(caido) ? "dejaron de auxiliarlo y el reloj no siguio" : null;
            }
            finally { d.Liberar(); }
        }

        // La misma regla en Captura la bandera (el reemplazo llega recien con la muerte) y en el RTS.
        [Coherencia("UNI-CAIDA-03")]
        static List<string> UniCaidaEnBandera()
        {
            var f = new List<string>();
            var d = CtfEscenario();
            try
            {
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    var s = CtfVivos(bando)[0];
                    int vueltas = d.Reapariciones;
                    s.Health.TakeDamage(100000, -1);
                    for (int i = 0; i < 38; i++) d.TickBandera(0.25f);
                    if (!Reanimacion.EstaCaido(s)) f.Add($"{bando}: no espera los 10 s");
                    if (d.Reapariciones != vueltas) f.Add($"{bando}: el reemplazo llega con el soldado todavia auxiliable");
                    for (int i = 0; i < 4; i++) d.TickBandera(0.25f);
                    if (d.Reapariciones != vueltas + 1) f.Add($"{bando}: llegaron {d.Reapariciones - vueltas} reemplazos");
                }
            }
            finally { d.Liberar(); CtfLimpiar(); }
            return f;
        }

        static void UniRts(Action<RtsDirector> prueba)
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            try { d.Preparar(0); prueba(d); }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
                ActorRegistry.Clear();
            }
        }

        [Coherencia("UNI-CAIDA-04")]
        static List<string> UniCaidaEnRts()
        {
            var f = new List<string>();
            UniRts(d =>
            {
                var a = d.CrearUnidad(TeamId.Player, TipoDeUnidad.Fusilero, d.Mapa.Bases[0]); var b = d.CrearUnidad(TeamId.Player, TipoDeUnidad.Fusilero, d.Mapa.Bases[0]);
                void Correr(float s) { for (float t = 0f; t < s - 0.01f; t += 0.25f) d.Avanzar(0.25f); }
                int perdidas = d.Bando(TeamId.Player).UnidadesPerdidas;
                a.Salud.TakeDamage(100000, -1); b.Salud.TakeDamage(100000, -1);
                Correr(9f);
                if (!Reanimacion.EstaCaido(a.Soldado)) f.Add("a los 9 s ya no se lo puede auxiliar");
                Reanimacion.Ejecutar(a.Soldado);
                Correr(4f);
                if (!d.Unidades.Contains(a) || !a.Viva) f.Add("el levantado no vuelve a la partida");
                if (d.Unidades.Contains(b) || b.Soldado != null) f.Add("el muerto sigue en la partida");
                if (d.Bando(TeamId.Player).UnidadesPerdidas != perdidas + 1) f.Add($"perdidas: {d.Bando(TeamId.Player).UnidadesPerdidas - perdidas}");
            });
            return f;
        }

        // Mas de tres opciones en cada seleccion, y la lista cambia con lo que se elige.
        [Coherencia("UNI-OFERTA-01")]
        static List<string> UniOfertaDeDominio()
        {
            var f = new List<string>();
            var vistas = new HashSet<string>();
            var lista = new List<TipoDeCompra>();
            foreach (var seccion in OfertaDeReclutamiento.Secciones)
                foreach (DestinoDeCompra destino in Enum.GetValues(typeof(DestinoDeCompra)))
                {
                    OfertaDeReclutamiento.Llenar(lista, seccion, destino, TeamId.Player);
                    string cual = $"{seccion}/{destino}";
                    if (lista.Count < OfertaDeReclutamiento.MinimoPorSeccion) f.Add($"{cual}: {lista.Count} opciones");
                    if (lista.Count > DominioHud.FilasDeTienda) f.Add($"{cual}: {lista.Count} opciones y {DominioHud.FilasDeTienda} filas");
                    if (lista.Distinct().Count() != lista.Count) f.Add($"{cual}: repetidas");
                    if (lista.Exists(t => CatalogoDeUnidades.Item(t).SoloEnemigo)) f.Add($"{cual}: ofrece especiales del rival");
                    if (!vistas.Add(string.Join(",", lista))) f.Add($"{cual}: la misma oferta que otra seleccion");
                    if (!OfertaDeReclutamiento.Recomendado(lista[0], destino) || !OfertaDeReclutamiento.Recomendado(lista[1], destino)) f.Add($"{cual}: no empieza por lo recomendado");
                }
            var todo = new HashSet<TipoDeCompra>();
            // La tropa tiene una pagina por familia (los tipos especializados): cada una entra en la pantalla y ofrece mas de tres.
            foreach (var seccion in OfertaDeReclutamiento.Secciones)
                foreach (var familia in OfertaDeReclutamiento.Familias)
                {
                    OfertaDeReclutamiento.Llenar(lista, seccion, DestinoDeCompra.Conmigo, TeamId.Player, familia);
                    if (seccion != SeccionDeTienda.Tropa && familia != FamiliaDeTropa.Linea) continue;
                    if (lista.Count < OfertaDeReclutamiento.MinimoPorSeccion || lista.Count > DominioHud.FilasDeTienda) f.Add($"{seccion}/{familia}: {lista.Count} opciones");
                    if (familia != FamiliaDeTropa.Linea && !vistas.Add(string.Join(",", lista))) f.Add($"{seccion}/{familia}: la misma oferta que otra seleccion");
                    todo.UnionWith(lista);
                }
            foreach (var i in CatalogoDeUnidades.Todos) if (!i.SoloEnemigo && !todo.Contains(i.Tipo)) f.Add($"{i.Nombre} no esta en ninguna seccion");
            return f;
        }

        // El selector sigue al punto: si la bandera cambia de dueno, cambia lo recomendado sin perder lo elegido.
        [Coherencia("UNI-OFERTA-02")]
        static string UniSelector()
        {
            bool mia = false;
            var s = new SelectorDeTienda(TeamId.Player, i => mia);
            var conmigo = s.Elegido;
            s.ElegirDestino(2);
            if (s.Clase != DestinoDeCompra.PuntoAjeno || s.Elegido == conmigo) return "elegir un punto ajeno no cambia la oferta";
            s.Mover(1);
            var elegido = s.Elegido;
            mia = true;
            if (!s.Actualizar() || s.Clase != DestinoDeCompra.PuntoPropio) return "no nota que el punto ahora es propio";
            if (s.Elegido != elegido) return "al cambiar de dueno perdio el articulo elegido";
            if (s.Actualizar()) return "se rehace sin cambios";
            for (int i = 0; i < 4; i++) { s.PasarSeccion(1); if (s.Lista.Count < 4) return s.Seccion + " con " + s.Lista.Count; }
            return s.Seccion == SeccionDeTienda.Tropa ? null : "la vuelta de secciones no cierra";
        }

        [Coherencia("UNI-OFERTA-03")]
        static List<string> UniEscuadras()
        {
            var f = new List<string>();
            foreach (var item in CatalogoDeUnidades.Todos)
            {
                if (item.Categoria != CategoriaDeCompra.Escuadra) continue;
                int suelto = item.Integrantes.Sum(t => CatalogoDeUnidades.Item(t).Costo);
                if (item.Costo >= suelto) f.Add($"{item.Nombre}: cuesta {item.Costo} y por separado {suelto}");
                var d = DomEscenario();
                try
                {
                    DomAhorrar(d, TeamId.Player, item.Costo);
                    if (d.Tienda.Comprar(TeamId.Player, item.Tipo) != ResultadoDeCompra.Ok) { f.Add($"{item.Nombre}: compra rechazada"); continue; }
                    if (d.Tienda.Conteo(TeamId.Player, item.Tipo).Soldados != item.Integrantes.Count) f.Add($"{item.Nombre}: en camino ocupa {d.Tienda.Conteo(TeamId.Player, item.Tipo).Soldados}");
                    DomCorrer(d, item.SegundosDeEntrega + 0.5f);
                    var llegaron = d.Tienda.Unidades.Select(u => u.Tipo).ToList();
                    if (!llegaron.SequenceEqual(item.Integrantes)) f.Add($"{item.Nombre}: llegaron {string.Join(",", llegaron)}");
                }
                finally { d.Liberar(); }
            }
            return f;
        }

        // Cada edificio que produce ofrece mas de tres unidades, distintas a las de los otros.
        [Coherencia("UNI-OFERTA-04")]
        static List<string> UniOfertaDelRts()
        {
            var f = new List<string>();
            UniRts(d =>
            {
                var c = d.gameObject.AddComponent<RtsControles>();
                c.Iniciar(d);
                d.Bando(TeamId.Player).Chatarra = d.Bando(TeamId.Player).Combustible = 9999;
                var textos = new HashSet<string>();
                foreach (var tipo in new[] { TipoDeEdificio.Centro, TipoDeEdificio.Cuartel, TipoDeEdificio.Fabrica, TipoDeEdificio.Arsenal })
                {
                    var e = d.Buscar(TeamId.Player, tipo) ?? d.CrearEdificio(TeamId.Player, tipo, new RtsIA(d, TeamId.Player, 1).Sitio(tipo, 0f) ?? Vector3.zero, true);
                    c.SeleccionarEdificio(e);
                    int n = tipo == TipoDeEdificio.Arsenal ? RtsCatalogo.Mejoras.Length : RtsCatalogo.Unidades.Count(u => u.Productor == tipo);
                    // El panel muestra una familia por vez: entre todas sus paginas tienen que estar todas las unidades del edificio.
                    int paginas = Mathf.Max(1, RtsControles.Paginas(tipo)); var ofrecidas = new HashSet<string>();
                    for (int pagina = 0; pagina < paginas; pagina++)
                    {
                        var l = c.Comandos();
                        if (l.Count > 15) f.Add($"{tipo}: {l.Count} botones y el panel tiene 15");
                        if (l.Select(x => x.Tecla).Distinct().Count() != l.Count) f.Add($"{tipo}: teclas repetidas");
                        if (!textos.Add(string.Join("|", l.Select(x => x.Texto)))) f.Add($"{tipo}: ofrece lo mismo que otro edificio");
                        int suyas = 0;
                        foreach (var x in l)
                        {
                            string nombre = x.Texto.Split('\n')[0];
                            if (tipo == TipoDeEdificio.Arsenal ? RtsCatalogo.Mejoras.Any(m => m.Nombre == nombre) : RtsCatalogo.Unidades.Any(u => u.Productor == tipo && u.Nombre == nombre)) { suyas++; if (!ofrecidas.Add(nombre)) f.Add($"{tipo}: {nombre} dos veces"); }
                        }
                        if (suyas < 4) f.Add($"{tipo}: {suyas} opciones en la pagina {pagina + 1}");
                        c.PasarPagina(tipo);
                    }
                    if (ofrecidas.Count != n) f.Add($"{tipo}: {n} opciones y se ofrecen {ofrecidas.Count}");
                }
            });
            return f;
        }
    }
}
