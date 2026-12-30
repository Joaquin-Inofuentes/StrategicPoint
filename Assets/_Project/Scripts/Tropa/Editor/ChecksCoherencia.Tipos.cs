using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Rts;
using SP.Tropa;
using SP.Tropa.Tipos;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // UNI-TIPO-*: los 50 tipos especializados sobre el soldado original (Docs/FASE_TOTAL/sub/sub31.md).
    public static partial class ChecksCoherencia
    {
        const string CarpetaDeConductas = "Assets/_Project/Scripts/Tropa/Tipos/Conductas";

        // "-tipo A,B" limita las pruebas de arena a esos tipos (para trabajar en uno).
        static List<FichaDeTropa> TiposPedidos()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-tipo");
            var pedidos = i >= 0 && i + 1 < a.Length ? a[i + 1].Split(',') : null;
            return CatalogoDeTropa.Tipos.Where(t => pedidos == null || pedidos.Contains(t.Clase.ToString()) || pedidos.Contains(t.Familia.ToString())).ToList();
        }

        [Coherencia("UNI-TIPO-FICHAS")]
        static List<string> TipoFichas()
        {
            var f = new List<string>();
            var tipos = CatalogoDeTropa.Tipos;
            if (tipos.Count != 50) f.Add($"son {tipos.Count} tipos y no 50");
            foreach (var t in tipos)
            {
                if (t.Tipo == null || t.Familia == FamiliaDeTropa.Linea || t.Valor <= 0) f.Add($"{t.Nombre}: ficha incompleta");
                if (!RepartoDeTipos.Clases.ContainsKey(t.Clase)) f.Add($"{t.Nombre}: sin conducta");
                if (EquipoDeTropa.MallasDe(t.Clase).All(m => m == null)) f.Add($"{t.Nombre}: sin equipo");
                if (EquipoDeTropa.MallasDe(t.Clase).Where(m => m != null).Sum(m => m.triangles.Length / 3) > 2500) f.Add($"{t.Nombre}: equipo de mas de 2500 triangulos");
            }
            for (var c = ClaseDeTropa.Fusilero; c <= ClaseDeTropa.Obrero; c++)
                if (CatalogoDeTropa.De(c).Tipo != null || CatalogoDeTropa.De(c).Familia != FamiliaDeTropa.Linea) f.Add($"{c}: una clase comun no lleva conducta de tipo");
            return f;
        }

        // Lo que se mide de un tipo: numeros, arma, equipo de armas y como decide. Sin nombre, color, texto ni precio.
        static string FichaEfectiva(FichaDeTropa t, Dictionary<ClaseDeTropa, string> decisiones)
        {
            var a = t.Tipo.Arma;
            return string.Join("|", t.Aguante, t.Rapidez, t.Granadas, t.Rol, string.Join(",", t.Arsenal), t.Tipo.Alcance, t.Tipo.Aviso, a.Dano, a.Rafaga, a.Perdigones, a.Cargador, a.Cadencia, a.Dispersion,
                a.Velocidad, a.Gravedad, a.Radio, a.Recarga, a.VsVehiculo, a.ArcoAlto, decisiones.TryGetValue(t.Clase, out var d) ? d : "?");
        }

        // El cuerpo de Decidir de cada conducta sin nombres, numeros ni textos: queda solo la forma de decidir.
        static Dictionary<ClaseDeTropa, string> ComoDecide(List<string> f)
        {
            var salida = new Dictionary<ClaseDeTropa, string>();
            var palabras = new HashSet<string>("if else return switch case for foreach while break continue var new true false null default bool int float".Split(' '));
            foreach (var p in Directory.GetFiles(CarpetaDeConductas, "*.cs"))
            {
                var s = Regex.Replace(File.ReadAllText(p), @"//.*", "");
                foreach (Match m in Regex.Matches(s, @"\[ConductaDe\(ClaseDeTropa\.(\w+)\)\]"))
                {
                    var clase = (ClaseDeTropa)Enum.Parse(typeof(ClaseDeTropa), m.Groups[1].Value);
                    int fin = s.IndexOf("[ConductaDe(", m.Index + 5, StringComparison.Ordinal), i = s.IndexOf("override bool Decidir(", m.Index, StringComparison.Ordinal);
                    if (i < 0 || (fin > 0 && i > fin)) { f.Add(clase + ": no decide nada propio"); continue; }
                    int a = s.IndexOf('{', i), hondo = 0, b = a;
                    for (; b < s.Length; b++) { if (s[b] == '{') hondo++; else if (s[b] == '}' && --hondo == 0) break; }
                    var cuerpo = Regex.Replace(s.Substring(a, b - a + 1), "\"[^\"]*\"", "\"\"");
                    cuerpo = Regex.Replace(cuerpo, @"\b[A-Za-z_]\w*\b", x => palabras.Contains(x.Value) ? x.Value : "n");
                    salida[clase] = Regex.Replace(cuerpo, @"\s+|\d+(\.\d+)?f?", "");
                }
            }
            return salida;
        }

        // Dos tipos no pueden tener la misma ficha efectiva, ni decidir igual con otros numeros.
        static List<string> CompararTipos(IReadOnlyList<FichaDeTropa> tipos, Dictionary<ClaseDeTropa, string> decisiones)
        {
            var f = new List<string>();
            for (int i = 0; i < tipos.Count; i++)
                for (int j = i + 1; j < tipos.Count; j++)
                {
                    if (FichaEfectiva(tipos[i], decisiones) == FichaEfectiva(tipos[j], decisiones)) f.Add($"{tipos[i].Nombre} y {tipos[j].Nombre}: la misma ficha efectiva");
                    else if (decisiones.TryGetValue(tipos[i].Clase, out var a) && decisiones.TryGetValue(tipos[j].Clase, out var b) && a == b) f.Add($"{tipos[i].Nombre} y {tipos[j].Nombre}: deciden igual");
                }
            return f;
        }

        [Coherencia("UNI-TIPO-DISTINTOS")]
        static List<string> TipoDistintos()
        {
            var f = new List<string>();
            var como = ComoDecide(f);
            f.AddRange(CompararTipos(CatalogoDeTropa.Tipos, como));
            // La prueba sabe distinguir: una copia con otro nombre, color y precio tiene que saltar.
            var o = CatalogoDeTropa.Tipos[0];
            var copia = new FichaDeTropa { Clase = o.Clase, Nombre = "COPIA", Malla = o.Malla, Rol = o.Rol, Arsenal = o.Arsenal, Color = Color.white, Aguante = o.Aguante, Rapidez = o.Rapidez, Granadas = o.Granadas, Valor = 1, Tipo = o.Tipo };
            if (CompararTipos(new[] { o, copia }, como).Count == 0) f.Add("una copia con otro nombre pasa como tipo nuevo");
            return f;
        }

        // Cada tipo, puesto en su arena, hace lo que dice su ficha (HechoDeArena: algo medido, no un estado).
        [Coherencia("UNI-TIPO-CONDUCTA")]
        static List<string> TipoConducta()
        {
            var f = new List<string>();
            foreach (var t in TiposPedidos())
                try
                {
                    bool ok = BancoDeTipos.Correr(t.Clase, t.Clase, out var detalle, out var tardo);
                    Debug.Log($"[Tipos] ARENA {t.Clase} {(ok ? "OK" : "FALLA")} {tardo:0.0}s {detalle}");
                    if (!ok) f.Add($"{t.Nombre}: no cumple lo suyo ({detalle})");
                }
                catch (Exception e) { f.Add($"{t.Nombre}: {e.Message}"); Debug.LogException(e); }
            return f;
        }

        // El mismo escenario con un fusilero comun en su lugar no se cumple: lo logra la conducta, no el escenario.
        [Coherencia("UNI-TIPO-NO-ES-COMUN")]
        static List<string> TipoNoEsComun()
        {
            var f = new List<string>();
            foreach (var t in TiposPedidos())
                foreach (var comun in new[] { ClaseDeTropa.Fusilero, ClaseDeTropa.Medico })
                    try { if (BancoDeTipos.Correr(t.Clase, comun, out var d, out _)) f.Add($"{t.Nombre}: lo mismo hace un {comun} ({d})"); }
                    catch (Exception e) { f.Add($"{t.Nombre} con {comun}: {e.Message}"); }
            return f;
        }

        // Ningun otro tipo cumple lo de este (50 x 49 arenas: solo en la corrida completa).
        [Coherencia("UNI-TIPO-CRUZ")]
        static List<string> TipoCruzados()
        {
            var f = new List<string>();
            int corridas = 0;
            foreach (var t in TiposPedidos())
                foreach (var otro in CatalogoDeTropa.Tipos)
                {
                    if (otro.Clase == t.Clase) continue;
                    corridas++;
                    try { if (BancoDeTipos.Correr(t.Clase, otro.Clase, out var d, out _)) f.Add($"lo de {t.Nombre} tambien lo cumple {otro.Nombre} ({d})"); }
                    catch (Exception e) { f.Add($"{t.Nombre} con {otro.Nombre}: {e.Message}"); }
                }
            Debug.Log($"[Tipos] CRUZ {corridas} arenas, {f.Count} cumplidas por otro");
            return f;
        }

        // Las diez clases de siempre: los mismos numeros que antes de que existieran los tipos.
        [Coherencia("UNI-TIPO-CLASES-DE-SIEMPRE")]
        static List<string> TipoClasesDeSiempre()
        {
            var antes = File.ReadAllText(HuellaDeClases.Archivo).Replace("\r", "").Split('\n');
            var ahora = HuellaDeClases.Texto().Split('\n');
            var f = new List<string>();
            if (antes.Length != ahora.Length) f.Add($"{antes.Length} filas antes y {ahora.Length} ahora");
            for (int i = 0; i < Mathf.Min(antes.Length, ahora.Length); i++) if (antes[i] != ahora[i]) f.Add($"antes [{antes[i]}] ahora [{ahora[i]}]");
            return f;
        }

        // Por la tienda de Dominio (la misma de la Horda y de sus dos bandos): se ofrece, se paga, llega, viste el modelo original y piensa como lo suyo.
        [Coherencia("UNI-TIPO-TIENDA")]
        static List<string> TipoEnLaTienda()
        {
            var f = new List<string>();
            var ofrecidos = new HashSet<TipoDeCompra>();
            var selector = new SelectorDeTienda(TeamId.Player, _ => false);
            for (int i = 0; i < OfertaDeReclutamiento.Familias.Length; i++)
            {
                if (selector.Lista.Count > DominioHud.FilasDeTienda) f.Add($"{selector.Familia}: {selector.Lista.Count} articulos y {DominioHud.FilasDeTienda} filas");
                foreach (var t in selector.Lista) if (!ofrecidos.Add(t)) f.Add($"{t}: en dos familias");
                selector.PasarFamilia(1);
            }
            if (selector.Familia != FamiliaDeTropa.Linea) f.Add("la vuelta de familias no cierra");
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
            {
                var d = DomEscenario();
                try
                {
                    foreach (var t in CatalogoDeTropa.Tipos)
                    {
                        var articulo = CatalogoDeUnidades.De(t.Clase);
                        if (articulo.ToString() != t.Clase.ToString() || CatalogoDeUnidades.Item(articulo).Clase != t.Clase) { f.Add($"{t.Nombre}: el articulo {articulo} es otro"); continue; }
                        if (!ofrecidos.Contains(articulo)) f.Add($"{t.Nombre}: no se ofrece");
                        DomAhorrar(d, bando, t.Valor);
                        int tenia = d.Economia.Creditos(bando);
                        var r = d.Tienda.Comprar(bando, articulo, Vector3.zero);
                        if (r != ResultadoDeCompra.Ok) { f.Add($"{t.Nombre} de {bando}: {r}"); continue; }
                        if (tenia - d.Economia.Creditos(bando) != t.Valor) f.Add($"{t.Nombre}: cobra {tenia - d.Economia.Creditos(bando)} y vale {t.Valor}");
                        DomCorrer(d, CatalogoDeUnidades.SegundosAPie + 0.5f);
                        var u = d.Tienda.Unidades.LastOrDefault(x => x.Tipo == articulo);
                        if (u == null || u.Soldado == null) { f.Add($"{t.Nombre} de {bando}: no llega"); continue; }
                        TipoBienArmado(u.Soldado, t, bando + " en Dominio", f);
                        d.Tienda.Olvidar(u.Soldado);
                        FabricaDeSoldados.Retirar(u.Soldado);
                    }
                }
                finally { d.Liberar(); }
            }
            return f;
        }

        static void TipoBienArmado(Soldier s, FichaDeTropa t, string donde, List<string> f)
        {
            var v = SoldadoDeTipo.De(s);
            if (s.Clase != t.Clase || s.ClassName != t.Nombre) f.Add($"{t.Nombre} {donde}: es {s.ClassName}");
            if (v == null || v.Conducta.GetType() != RepartoDeTipos.Clases[t.Clase] || !ReferenceEquals(s.Brain.Conducta, v.Conducta)) f.Add($"{t.Nombre} {donde}: sin su conducta");
            else if (v.Equipo.Vestido != t.Clase) f.Add($"{t.Nombre} {donde}: lleva el equipo de {v.Equipo.Vestido}");
            // Fuera de Play el soldado nace sin SoldierLook (lo agrega Soldier al arrancar): se le pone para ver con que lo viste el catalogo.
            // Que en Play viste asi de verdad lo mide JugarTipos.
            if (!s.TryGetComponent<SoldierLook>(out var look)) look = s.gameObject.AddComponent<SoldierLook>();
            look.Aplicar();
            var piel = s.GetComponentInChildren<SkinnedMeshRenderer>(true);
            // Por la ruta del recurso y no por la instancia: al vaciar la escena Unity puede volver a cargar la misma malla en otro objeto.
            string viste = piel != null && piel.sharedMesh != null ? UnityEditor.AssetDatabase.GetAssetPath(piel.sharedMesh) : "nada";
            if (!viste.Contains("/Resources/Soldados/Mesh_" + t.Malla + ".") || Array.IndexOf(MallasOriginales, t.Malla) < 0) f.Add($"{t.Nombre} {donde}: viste {viste} y no el modelo original");
            if (piel != null && piel.bones.Any(b => b != null && (b.localScale - Vector3.one).sqrMagnitude > 1e-4f)) f.Add($"{t.Nombre} {donde}: tiene huesos estirados");
        }

        // Por el RTS: el panel del edificio lo ofrece en alguna pagina, se entrena con el boton y sale por la puerta.
        [Coherencia("UNI-TIPO-RTS")]
        static List<string> TipoEnElRts()
        {
            var f = new List<string>();
            UniRts(d =>
            {
                var c = d.gameObject.AddComponent<RtsControles>();
                c.Iniciar(d);
                var b = d.Bando(TeamId.Player);
                foreach (var tipo in new[] { TipoDeEdificio.Cuartel, TipoDeEdificio.Arsenal, TipoDeEdificio.Fabrica })
                    if (d.Buscar(TeamId.Player, tipo) == null) d.CrearEdificio(TeamId.Player, tipo, new RtsIA(d, TeamId.Player, 1).Sitio(tipo, 0f) ?? Vector3.zero, true);
                foreach (var t in CatalogoDeTropa.Tipos)
                {
                    var unidad = RtsCatalogo.De(t.Clase); var ficha = RtsCatalogo.De(unidad);
                    if (unidad.ToString() != t.Clase.ToString() || ficha.Clase != t.Clase) { f.Add($"{t.Nombre}: la unidad {unidad} es otra"); continue; }
                    b.Chatarra = b.Combustible = 9999;
                    var e = d.Buscar(TeamId.Player, ficha.Productor);
                    c.SeleccionarEdificio(e);
                    Comando boton = default;
                    for (int i = 0; i < 12 && boton.Accion == null; i++) { boton = c.Comandos().FirstOrDefault(x => x.Activo && x.Texto.StartsWith(ficha.Nombre + "\n", StringComparison.Ordinal)); if (boton.Accion == null) c.PasarPagina(e.Tipo); }
                    if (boton.Accion == null) { f.Add($"{t.Nombre}: el panel de {ficha.Productor} no lo ofrece"); continue; }
                    int antes = b.Chatarra;
                    boton.Accion();
                    if (e.Cola.Count != 1 || e.Cola[0].Unidad != unidad || antes - b.Chatarra != ficha.Costo.Chatarra) { f.Add($"{t.Nombre}: el boton no lo entrena"); continue; }
                    for (float s = 0f; s < ficha.Segundos + 2f && e.Cola.Count > 0; s += 0.5f) d.Avanzar(0.5f);
                    var u = d.Unidades.LastOrDefault(x => x.Tipo == unidad);
                    if (u == null || u.Soldado == null) { f.Add($"{t.Nombre}: no sale del edificio"); continue; }
                    TipoBienArmado(u.Soldado, t, "en el RTS", f);
                    if (u.Salud.MaxHealth != ficha.Vida) f.Add($"{t.Nombre}: vida {u.Salud.MaxHealth} de {ficha.Vida}");
                    d.Unidades.Remove(u);
                    FabricaDeSoldados.Retirar(u.Soldado);
                }
            });
            return f;
        }

        // En el RTS todo el que ve un rival recibia una orden de ataque, y con ella la conducta propia no decide: el especialista tiene que
        // pelear a su modo, el fusilero como siempre, y la orden de quien juega sigue mandando.
        [Coherencia("UNI-TIPO-RTS-PELEA")]
        static List<string> TipoPeleaEnElRts()
        {
            var f = new List<string>();
            UniRts(d =>
            {
                var aca = d.Mapa.Bases[0] + (-d.Mapa.Bases[0]).normalized * 14f; var hacia = (-d.Mapa.Bases[0]).normalized;
                void Correr(float s) { for (float t = 0f; t < s; t += 0.05f) { Physics.SyncTransforms(); d.Avanzar(0.05f); SP.Ai.WorldSimulationDriver.Step(0.05f); } }
                foreach (var tipo in new[] { TipoDeUnidad.AmetralladorPesado, TipoDeUnidad.ObservadorDeArtilleria, TipoDeUnidad.Morterista })
                {
                    var yo = d.CrearUnidad(TeamId.Player, tipo, aca); var comun = d.CrearUnidad(TeamId.Player, TipoDeUnidad.Fusilero, aca + Vector3.right * 3f);
                    var rival = d.CrearUnidad(TeamId.Enemy, TipoDeUnidad.Fusilero, aca + hacia * 15f);
                    rival.Salud.Initialize(-1, 100000); yo.Salud.Initialize(-1, 100000); comun.Salud.Initialize(-1, 100000);
                    rival.Salud.CapasDeCabeza = 9999;   // un tiro en la cabeza lo mataria al toque y no quedaria con quien pelear
                    d.Ordenar(yo, Orden.AtacarMover, aca + hacia * 20f); d.Ordenar(comun, Orden.AtacarMover, aca + hacia * 20f);
                    d.Mantener(rival);   // caminando se iba de la vista y la prueba dependia del instante en que miraba
                    int enganchado = 0;
                    for (int i = 0; i < 160; i++) { Correr(0.05f); if (comun.Soldado.Brain.GoapAmenaza() == rival.Soldado) enganchado++; }
                    int hechas = SoldadoDeTipo.De(yo.Soldado).Conducta.Decisiones;
                    if (hechas < 60) f.Add($"{tipo}: con un rival a 15 m decidio {hechas} de 160 cuadros");
                    if (!rival.Viva) f.Add($"{tipo}: el rival de la prueba murio, no se midio nada");
                    else if (enganchado < 120) f.Add($"el fusilero comun ya no se engancha solo: {enganchado} de 160 cuadros");
                    d.Atacar(yo, rival);
                    Correr(1f);
                    int antes = SoldadoDeTipo.De(yo.Soldado).Conducta.Decisiones;
                    Correr(1f);
                    if (SoldadoDeTipo.De(yo.Soldado).Conducta.Decisiones != antes) f.Add($"{tipo}: con la orden de atacar de quien juega sigue por la suya");
                    foreach (var u in new[] { yo, comun, rival }) { d.Unidades.Remove(u); FabricaDeSoldados.Retirar(u.Soldado); }
                }
            });
            return f;
        }

        // Los rivales que maneja la maquina tambien los usan: el comandante de Dominio y la IA del RTS los van recorriendo.
        [Coherencia("UNI-TIPO-RIVALES")]
        static List<string> TipoEnLosRivales()
        {
            var f = new List<string>();
            var vistos = new HashSet<ClaseDeTropa>();
            int reclutas = 0, especialistas = 0;
            // De fabrica (sin haber elegido nada) el rival es el de siempre: la dificultad esta calibrada con el.
            if (EspecialistasDelRival.Activos != (PlayerPrefs.GetInt(EspecialistasDelRival.Clave, 0) == 1) || !PlayerPrefs.HasKey(EspecialistasDelRival.Clave) && EspecialistasDelRival.Activos) f.Add("de fabrica el rival trae especialistas");
            foreach (bool con in new[] { false, true })
            {
            reclutas = especialistas = 0;
            var d = DomEscenario();
            try
            {
                EspecialistasDelRival.Forzado = con;
                d.Tienda.Intento += (bando, tipo, r) =>
                {
                    if (bando != TeamId.Enemy || r != ResultadoDeCompra.Ok || CatalogoDeUnidades.Item(tipo).Categoria != CategoriaDeCompra.Soldado) return;
                    reclutas++;
                    if (CatalogoDeUnidades.EsEspecialista(tipo)) { especialistas++; vistos.Add(CatalogoDeUnidades.Item(tipo).Clase); }
                };
                var comandante = d.gameObject.AddComponent<ComandanteIA>();
                comandante.Configurar(TeamId.Enemy, d.Tablero, d.Economia, Enumerable.Range(0, ReglasDeDominio.CantidadDeBanderas).Select(d.PosicionDe).ToArray(), d.Tienda, Dificultad.Actual);
                for (int vuelta = 0; vuelta < (con ? 900 : 60) && vistos.Count < 50; vuelta++)
                {
                    DomAhorrar(d, TeamId.Enemy, 400);
                    comandante.Tick(ComandanteIA.SegundosEntreDecisiones);
                    d.Tienda.Tick(CatalogoDeUnidades.SegundosAPie + 0.1f);
                    for (int i = d.Tienda.Unidades.Count - 1; i >= 0; i--)   // se deja lugar: lo que se mide es que compra
                    {
                        var u = d.Tienda.Unidades[i];
                        if (u.Bando == TeamId.Enemy && u.Soldado != null) { d.Tienda.Olvidar(u.Soldado); FabricaDeSoldados.Retirar(u.Soldado); }
                    }
                }
            }
            finally { EspecialistasDelRival.Forzado = null; d.Liberar(); }
            if (reclutas < 10) f.Add($"el comandante compro {reclutas} reclutas: no se midio nada");
            if (!con && especialistas > 0) f.Add($"apagado, el comandante compro {especialistas} especialistas");
            }
            if (vistos.Count < 50) f.Add($"el comandante de Dominio usa {vistos.Count} de 50 tipos; faltan {string.Join(", ", CatalogoDeTropa.Tipos.Where(t => !vistos.Contains(t.Clase)).Select(t => t.Clase))}");
            if (especialistas * 2 > reclutas) f.Add($"{especialistas} de {reclutas} reclutas son especialistas: tapan a las clases de siempre");
            Debug.Log($"[Tipos] comandante: {especialistas} especialistas de {reclutas} reclutas, {vistos.Count} tipos");
            return f;
        }

        // Con la reserva activa: un cuerpo que fue de un tipo vuelve como clase comun sin nada del anterior, y pasar por los 50 no crea objetos nuevos.
        [Coherencia("UNI-TIPO-RESERVA")]
        static List<string> TipoYReserva()
        {
            var f = new List<string>();
            var d = DomEscenario();
            var dueno = new object();
            try
            {
                ReservaDeSoldados.Activar(dueno);
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    PedidoDeSoldado Pedido(ClaseDeTropa clase) => new PedidoDeSoldado { Prefab = bando == TeamId.Player ? d.prefabAliado : d.prefabEnemigo, Nombre = "Turno", Bando = bando, Clase = clase, Vida = 90, Rumbo = Quaternion.identity, Punto = new Vector3(60f, 0f, 60f) };
                    GameObject cuerpo = null; int piezas = 0, hechos = FabricaDeSoldados.Creados;
                    for (int vuelta = 0; vuelta < 2; vuelta++)
                        foreach (var t in CatalogoDeTropa.Tipos)
                        {
                            var s = FabricaDeSoldados.Crear(Pedido(t.Clase));
                            if (cuerpo == null) cuerpo = s.gameObject; else if (s.gameObject != cuerpo) { f.Add($"{t.Nombre}: no reusa el cuerpo"); cuerpo = s.gameObject; }
                            TipoBienArmado(s, t, "reusado", f);
                            FabricaDeSoldados.Retirar(s);
                            if (SoldadoDeTipo.Activos.Count != 0) { f.Add($"{t.Nombre}: retirado y sigue pensando"); SoldadoDeTipo.Activos.Clear(); }
                            if (vuelta == 0) piezas = cuerpo.GetComponentsInChildren<Transform>(true).Length;
                        }
                    int ahora = cuerpo.GetComponentsInChildren<Transform>(true).Length;
                    if (ahora > piezas) f.Add($"{bando}: el cuerpo paso de {piezas} a {ahora} piezas en la segunda vuelta");

                    UnityEngine.Random.InitState(7);
                    var comun = FabricaDeSoldados.Crear(Pedido(ClaseDeTropa.Fusilero));
                    if (comun.gameObject != cuerpo) f.Add($"{bando}: el fusilero no reusa el cuerpo");
                    ReservaDeSoldados.Desactivar(dueno);
                    UnityEngine.Random.InitState(7);
                    var testigo = FabricaDeSoldados.Crear(Pedido(ClaseDeTropa.Fusilero));
                    ReservaDeSoldados.Activar(dueno);
                    if (SoldadoDeTipo.De(comun) != null || comun.Brain.Conducta != null) f.Add($"{bando}: el fusilero piensa como el tipo anterior");
                    if (comun.GetComponentsInChildren<MeshRenderer>(true).Any(r => r.name == "EquipoDeTipo" && r.enabled)) f.Add($"{bando}: el fusilero lleva equipo del tipo anterior");
                    ReservaCompararCampos(bando, comun, testigo, f);
                    FabricaDeSoldados.Retirar(comun); FabricaDeSoldados.Retirar(testigo);
                }
            }
            finally { ReservaDeSoldados.Desactivar(dueno); d.Liberar(); }
            return f;
        }

        // El cuerpo se retira en plena faena (con sus obras puestas) y el mundo sigue: nada de lo que dejo puede llamar a una conducta ya devuelta.
        [Coherencia("UNI-TIPO-HUERFANAS")]
        static List<string> TipoObrasHuerfanas()
        {
            var f = new List<string>();
            int conObras = 0;
            foreach (var t in CatalogoDeTropa.Tipos)
                foreach (float corte in new[] { 0.5f, 1f })
                {
                    var hecho = BancoDeTipos.HechoDe(t.Clase);
                    UnityEngine.Random.InitState(12345);
                    using (var s = new BancoDeTipos.Sesion())
                    {
                        s.Arena.PonerSujeto(t.Clase);
                        hecho.Montar(s.Arena);
                        const float dt = 0.05f;
                        // Corte a mitad de camino (se mira cuando hay algo puesto) y al cumplir.
                        for (float r = 0f; r < hecho.Segundos; r += dt)
                        {
                            s.Paso(hecho, dt);
                            if (corte < 1f ? ObrasDeTropa.Todas.Count > 0 : hecho.Cumplido(s.Arena)) break;
                        }
                        var conducta = s.Arena.Conducta;
                        if (ObrasDeTropa.Todas.Count > 0) conObras++;
                        SoldadoDeTipo.Quitar(s.Arena.Sujeto);
                        if (ObrasDeTropa.Todas.Any(o => ReferenceEquals(o.Autor, conducta))) f.Add($"{t.Nombre}: su obra sigue despues de soltarla");
                        // La misma conducta, ya puesta en otro: tampoco puede confundirlo.
                        try { for (int i = 0; i < 80; i++) s.Paso(null, dt); }
                        catch (Exception e) { f.Add($"{t.Nombre}: {e.GetType().Name} con el cuerpo retirado @ {e.StackTrace.Split('\n')[0].Trim()}"); }
                    }
                }
            if (conObras < 40) f.Add($"solo {conObras} de 100 cortes tenian algo puesto: la prueba no mira nada");
            return f;
        }

        // Los 50 contra los 50, cayendo, retirandose y cambiando de clase en cualquier momento: ninguna conducta puede romperse con lo que se le muere.
        static int SemillasDeBatalla => int.TryParse(System.Environment.GetEnvironmentVariable("SP_SEMILLAS"), out var n) ? Mathf.Max(6, n) : 6;
        [Coherencia("UNI-TIPO-BATALLA")]
        static List<string> TipoBatalla()
        {
            var f = new List<string>();
            var fallas = new Dictionary<string, int>();
            int decisiones = 0;
            for (int semilla = 1; semilla <= SemillasDeBatalla; semilla++)
                using (var s = new BancoDeTipos.Sesion())
                {
                    UnityEngine.Random.InitState(semilla);
                    var azar = new System.Random(semilla);
                    var tipos = CatalogoDeTropa.Tipos;
                    var gente = new Soldier[tipos.Count * 2];
                    void Poner(int i)
                    {
                        bool propio = i % 2 == 0;
                        if (gente[i] != null) { FabricaDeSoldados.Retirar(gente[i]); if (gente[i] != null) Object.DestroyImmediate(gente[i].gameObject); }
                        gente[i] = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = BancoDeTipos.Prefab(propio ? BancoDeTipos.Aliado : BancoDeTipos.Enemigo), Nombre = "Batalla", Bando = propio ? TeamId.Player : TeamId.Enemy, Clase = tipos[azar.Next(tipos.Count)].Clase, Vida = 100,
                            Punto = new Vector3(azar.Next(-20, 20), 0f, (propio ? -1 : 1) * azar.Next(3, 25)), Rumbo = Quaternion.Euler(0f, propio ? 0f : 180f, 0f) });
                    }
                    for (int i = 0; i < 24; i++) Poner(i);
                    for (int paso = 0; paso < 900; paso++)
                    {
                        try { s.Paso(null, 0.05f); }
                        catch (Exception e) { var donde = e.GetType().Name + " @ " + e.StackTrace.Split('\n').FirstOrDefault(l => l.Contains("SP.")); fallas[donde] = fallas.TryGetValue(donde, out var n) ? n + 1 : 1; }
                        // Cada segundo uno cae de golpe o se retira y entra otro tipo en su lugar.
                        if (paso % 20 == 0) Poner(azar.Next(24));
                        if (paso % 33 == 0) { var x = gente[azar.Next(24)]; if (x != null && x.Health.IsAlive) x.Health.TakeDamage(100000, -1); }
                    }
                    foreach (var v in SoldadoDeTipo.Activos) if (v != null && v.Conducta != null) decisiones += v.Conducta.Decisiones;
                    foreach (var g in gente) if (g != null) { FabricaDeSoldados.Retirar(g); if (g != null) Object.DestroyImmediate(g.gameObject); }
                }
            foreach (var x in fallas) f.Add($"{x.Value} veces {x.Key.Trim()}");
            if (decisiones < 1000) f.Add($"apenas {decisiones} decisiones: no hubo batalla");
            return f;
        }

        // Con un vehiculo rival cerca y ningun soldado a la vista, el cerebro comun le tira al vehiculo sin preguntarle nada a la conducta.
        [Coherencia("UNI-TIPO-VEHICULO")]
        static List<string> TipoFrenteAUnVehiculo()
        {
            var f = new List<string>();
            foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                foreach (var clase in new[] { ClaseDeTropa.CazadorDeTanques, ClaseDeTropa.Mecanico })
                {
                    var d = DomEscenario();
                    try
                    {
                        var otro = bando == TeamId.Player ? TeamId.Enemy : TeamId.Player;
                        var ajeno = d.Tienda.Regalar(otro, TipoDeCompra.VehiculoLigero); var suyo = d.Tienda.Regalar(bando, TipoDeCompra.VehiculoLigero);
                        var aca = d.CuartelDe(bando).transform.position + Vector3.up * 0.6f;
                        ajeno.Vehiculo.transform.position = aca + new Vector3(0f, 0f, 12f); suyo.Vehiculo.transform.position = aca + new Vector3(8f, 0f, 0f);
                        suyo.Vehiculo.Health.TakeDamage(suyo.Vehiculo.Health.MaxHealth / 2, -1);
                        var u = d.Tienda.Regalar(bando, CatalogoDeUnidades.De(clase), null, aca);
                        u.Soldado.Brain.CancelOrder(); u.Soldado.Health.Initialize(-1, 100000);
                        for (int i = 0; i < 80; i++) { Physics.SyncTransforms(); SP.Ai.WorldSimulationDriver.Step(0.05f); }
                        int n = SoldadoDeTipo.De(u.Soldado).Conducta.Decisiones;
                        if (n < 40) f.Add($"{clase} {bando}: con un vehiculo rival a 12 m decidio {n} de 80 cuadros");
                    }
                    finally { d.Liberar(); }
                }
            return f;
        }

        // Con la regla comun de caidos: 10 s tirado sin decidir nada, levantado vuelve a lo suyo con su conducta, y si nadie va muere como cualquiera.
        [Coherencia("UNI-TIPO-CAIDA")]
        static List<string> TipoCaido() => CaiSinDirector(f =>
        {
            var tipos = CatalogoDeTropa.Tipos;
            var a = new Soldier[tipos.Count]; var b = new Soldier[tipos.Count];
            for (int i = 0; i < tipos.Count; i++)
            {
                var bando = i % 2 == 0 ? TeamId.Player : TeamId.Enemy;
                a[i] = CaiSoldado(bando, new Vector3(i * 80f, 0f, 0f), tipos[i].Clase); b[i] = CaiSoldado(bando, new Vector3(i * 80f, 0f, 80f), tipos[i].Clase);
            }
            void Correr(float s) { for (float t = 0f; t < s - 0.001f; t += 0.1f) SP.Ai.WorldSimulationDriver.Step(0.1f); }
            // Un testigo por bando: sin nadie en pie la partida se da por perdida.
            CaiSoldado(TeamId.Player, new Vector3(-400f, 0f, 0f)); CaiSoldado(TeamId.Enemy, new Vector3(-800f, 0f, 0f));
            Correr(1f);
            var antes = new int[tipos.Count];
            for (int i = 0; i < tipos.Count; i++) { a[i].Health.TakeDamage(100000, -1); b[i].Health.TakeDamage(100000, -1); antes[i] = SoldadoDeTipo.De(a[i]).Conducta.Decisiones; }
            Correr(9.5f);
            for (int i = 0; i < tipos.Count; i++)
            {
                if (!SP.Player.Reanimacion.EstaCaido(a[i]) || !SP.Player.Reanimacion.EstaCaido(b[i])) { f.Add($"{tipos[i].Nombre}: a los 9,5 s ya no se lo puede levantar"); continue; }
                if (SoldadoDeTipo.De(a[i]).Conducta.Decisiones != antes[i]) f.Add($"{tipos[i].Nombre}: decide tirado en el piso");
                if (!SP.Player.Reanimacion.Ejecutar(a[i])) f.Add($"{tipos[i].Nombre}: no se levanta");
            }
            Correr(1f);
            for (int i = 0; i < tipos.Count; i++)
            {
                if (!a[i].Health.IsAlive) f.Add($"{tipos[i].Nombre}: levantado y vuelve a caer solo");
                else if (SoldadoDeTipo.De(a[i]) == null || !ReferenceEquals(a[i].Brain.Conducta, SoldadoDeTipo.De(a[i]).Conducta)) f.Add($"{tipos[i].Nombre}: levantado sin su conducta");
                if (!b[i].Health.MuerteDefinitiva) f.Add($"{tipos[i].Nombre}: a los 10,5 s sigue auxiliable");
            }
        });

        // Los 50 jugados en Play por JugarTipos: en su arena, comprados en una partida de Dominio y entrenados en una de RTS, sin excepciones.
        [Coherencia("UNI-TIPO-JUGADO")]
        static List<string> TipoJugado() => JuzgarTiposJugados(File.Exists(JugarTipos.Registro) ? File.ReadAllLines(JugarTipos.Registro) : new string[0], JugarTipos.Huella());

        static List<string> JuzgarTiposJugados(string[] filas, string huella)
        {
            var f = new List<string>();
            if (filas.Length == 0) { f.Add("NO VERIFICADA: no hay partida jugada (JugarTipos.Jugar)"); return f; }
            if (filas[0] != "# huella\t" + huella) { f.Add("NO VERIFICADA: la partida jugada es de otra version de Tropa (JugarTipos.Jugar)"); return f; }
            var datos = filas.Where(l => !l.StartsWith("#")).Select(l => l.Split('\t')).ToList();
            foreach (var donde in JugarTipos.Lugares)
                foreach (var t in CatalogoDeTropa.Tipos)
                {
                    var fila = datos.FirstOrDefault(c => c.Length > 3 && c[0] == donde && c[1] == t.Clase.ToString());
                    if (fila == null) f.Add($"{t.Nombre}: no aparecio en {donde}");
                    else if (fila[2] != "OK") f.Add($"{t.Nombre} en {donde}: {fila[2]} ({fila[3]})");
                }
            foreach (var l in filas.Where(l => l.StartsWith("# excepciones\t") && l != "# excepciones\t0")) f.Add(l.Substring(2));
            foreach (var donde in JugarTipos.Lugares) if (!filas.Contains("# termino\t" + donde)) f.Add("la partida no llego al final en " + donde);
            if (!filas.Any(l => l.StartsWith("# excepciones\t"))) f.Add("el registro no dice si hubo excepciones");
            return f;
        }

        [Coherencia("UNI-TIPO-JUGADO-JUEZ")]
        static List<string> TipoJuezDeLoJugado()
        {
            var f = new List<string>();
            var bien = new List<string> { "# huella\tx" };
            foreach (var donde in JugarTipos.Lugares) foreach (var t in CatalogoDeTropa.Tipos) bien.Add($"{donde}\t{t.Clase}\tOK\t-");
            foreach (var donde in JugarTipos.Lugares) bien.Add("# termino\t" + donde);
            bien.Add("# excepciones\t0");
            if (JuzgarTiposJugados(bien.ToArray(), "x").Count != 0) f.Add("todo jugado y falla");
            if (JuzgarTiposJugados(bien.ToArray(), "y").Count == 0) f.Add("acepta una partida de otra version");
            if (JuzgarTiposJugados(bien.Where((_, i) => i != 60).ToArray(), "x").Count != 1) f.Add("no nota que falta un tipo en un lugar");
            if (JuzgarTiposJugados(bien.Select((l, i) => i == 9 ? l.Replace("OK", "FALLA") : l).ToArray(), "x").Count != 1) f.Add("no nota un tipo que no hizo lo suyo");
            if (JuzgarTiposJugados(bien.Select(l => l.Replace("excepciones\t0", "excepciones\t2")).ToArray(), "x").Count != 1) f.Add("no nota las excepciones");
            if (JuzgarTiposJugados(bien.Where(l => l != "# termino\trts").ToArray(), "x").Count != 1) f.Add("no nota un lugar sin terminar");
            if (JuzgarTiposJugados(bien.Take(bien.Count - 1).ToArray(), "x").Count == 0) f.Add("no nota que se corto antes de terminar");
            return f;
        }

        // El equipo se arma sobre la pose guardada: tiene que ser la de los dos prefabs de hoy.
        [Coherencia("UNI-TIPO-POSE")]
        static List<string> TipoPose()
        {
            var f = new List<string>();
            foreach (var prefab in new[] { BancoDeTipos.Aliado, BancoDeTipos.Enemigo })
            {
                PoseDeReferencia.Interpretar(PoseDeReferenciaHorno.Medir(prefab), out float alto, out var huesos);
                if (Mathf.Abs(alto - PoseDeReferencia.Alto) > 0.01f) f.Add($"{prefab}: mide {alto} y la pose guardada {PoseDeReferencia.Alto}");
                for (int h = 0; h < huesos.Length; h++)
                    for (int k = 0; k < 9; k++)
                        if (Mathf.Abs(huesos[h][k / 3, k % 3] - PoseDeReferencia.DeCuerpoAHueso((Hueso)h)[k / 3, k % 3]) > 0.02f) { f.Add($"{prefab}: {(Hueso)h} gira distinto (correr PoseDeReferenciaHorno.Escribir)"); break; }
            }
            return f;
        }
    }
}
