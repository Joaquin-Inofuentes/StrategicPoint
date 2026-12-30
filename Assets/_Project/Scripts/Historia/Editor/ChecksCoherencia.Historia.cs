using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Historia;

namespace SP.EditorTools
{
    // Comprobaciones de la historia de la campana militar (COH-HIST-*). Las preferencias que tocan se restauran.
    public static partial class ChecksCoherencia
    {
        static void ConHistoriaLimpia(Action cuerpo)
        {
            var claves = GuionDeCampana.Capitulos.SelectMany(c => new[] { ProgresoDeHistoria.Clave(c, Momento.Antes), ProgresoDeHistoria.Clave(c, Momento.Despues) })
                .Concat(RegistroDeCampana.Claves()).ToArray();
            var previas = claves.Where(PlayerPrefs.HasKey).ToDictionary(k => k, k => PlayerPrefs.GetInt(k));
            try { foreach (var k in claves) PlayerPrefs.DeleteKey(k); cuerpo(); }
            finally
            {
                foreach (var k in claves) { if (previas.TryGetValue(k, out var v)) PlayerPrefs.SetInt(k, v); else PlayerPrefs.DeleteKey(k); }
                PlayerPrefs.Save();
            }
        }

        [Coherencia("COH-HIST-01")]
        static List<string> HistoriaGuionCompleto()
        {
            var fallas = new List<string>();
            var escenas = new HashSet<string>(UnityEditor.EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)));
            var caps = GuionDeCampana.Capitulos;
            if (caps.Length != 12) fallas.Add("se esperan 12 capitulos (prologo, 5 misiones, 3 en vehiculo, 2 de clima y dominio), hay " + caps.Length);
            foreach (var escena in new[] { "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio",
                "Secuencia_Moto", "Secuencia_Lancha", "Secuencia_Artillero", "Amb_Vias", "Amb_Temporal" })
                if (GuionDeCampana.DeEscena(escena) == null) fallas.Add("sin capitulo: " + escena);
            for (int i = 0; i < caps.Length; i++)
            {
                var c = caps[i];
                if (c.Numero != i) fallas.Add(c.Id + ": numero desordenado");
                foreach (var e in c.Escenas) if (!escenas.Contains(e)) fallas.Add(c.Id + ": la escena " + e + " no esta en el build");
                if (c.Antes.Length < 4 || c.Despues.Length < 4) fallas.Add(c.Id + ": escena antes o despues muy corta");
                if (c.Radio.Length < 1 || string.IsNullOrEmpty(c.Diario)) fallas.Add(c.Id + ": sin radio o sin pagina de diario");
            }
            foreach (var l in GuionDeCampana.TodasLasLineas())
            {
                if (string.IsNullOrWhiteSpace(l.Texto) || l.Texto.Length > 170) fallas.Add("linea vacia o larga: " + l.Texto);
                var bajo = l.Texto.ToLowerInvariant();
                if (bajo.Contains("granada") || bajo.Contains("disparo")) fallas.Add("aviso de combate en el dialogo: " + l.Texto);
            }
            foreach (var p in GuionDeCampana.Personajes)
            {
                if (GuionDeCampana.De(p.Id) != p) fallas.Add("personajes desordenados: " + p.Nombre);
                if (GuionDeCampana.TodasLasLineas().Count(l => l.Quien == p.Id) < 3) fallas.Add(p.Nombre + " casi no habla");
                if (string.IsNullOrEmpty(p.Personalidad) || string.IsNullOrEmpty(p.Ficha)) fallas.Add(p.Nombre + " sin personalidad o ficha");
            }
            return fallas;
        }

        [Coherencia("COH-HIST-02")]
        static List<string> HistoriaRetratosDistintos()
        {
            var fallas = new List<string>();
            var todos = GuionDeCampana.Personajes.Select(p => (p, px: Retratos.Pintar(p.Id, Gesto.Quieto).Px)).ToList();
            for (int i = 0; i < todos.Count; i++)
            {
                for (int j = i + 1; j < todos.Count; j++)
                {
                    int distintos = 0;
                    for (int k = 0; k < todos[i].px.Length; k += 7) if (!todos[i].px[k].Equals(todos[j].px[k])) distintos++;
                    if (distintos * 7 < todos[i].px.Length / 5) fallas.Add($"retratos casi iguales: {todos[i].p.Nombre} y {todos[j].p.Nombre}");
                }
                foreach (var g in new[] { Gesto.Hablando, Gesto.Parpadeo })
                    if (Retratos.Pintar(todos[i].p.Id, g).Px.SequenceEqual(todos[i].px)) fallas.Add(todos[i].p.Nombre + ": sin animacion " + g);
            }
            return fallas;
        }

        [Coherencia("COH-HIST-03")]
        static List<string> HistoriaCuandoSalenLasEscenas()
        {
            var fallas = new List<string>();
            ConHistoriaLimpia(() =>
            {
                var tutorial = GuionDeCampana.DeEscena("SC_Tutorial");
                var n1 = GuionDeCampana.DeEscena("SC_Gameplay");
                string Ver(CapituloDeCampana g, string de, string a, bool carga = false) =>
                    string.Join(",", DirectorDeHistoria.Pendientes(g, de, a, carga).Select(x => x.capitulo.Id + ":" + x.momento));
                void Espero(string caso, string salio, string esperado) { if (salio != esperado) fallas.Add($"{caso}: salio '{salio}', esperado '{esperado}'"); }
                Espero("menu a nivel 1", Ver(null, "SC_MainMenu", "SC_Gameplay"), "n1:Antes");
                Espero("reintentar", Ver(null, "SC_Gameplay", "SC_Gameplay"), "");
                Espero("continuar partida", Ver(null, "SC_MainMenu", "SC_Operacion", true), "");
                Espero("volver al menu sin ganar", Ver(null, "SC_Gameplay", "SC_MainMenu"), "");
                Espero("tutorial ganado y nivel 1", Ver(tutorial, "SC_Tutorial", "SC_Gameplay"), "tutorial:Despues,n1:Antes");
                Espero("ganar y reintentar", Ver(n1, "SC_Gameplay", "SC_Gameplay"), "n1:Despues");
                ProgresoDeHistoria.MarcarVisto(n1, Momento.Antes);
                ProgresoDeHistoria.MarcarVisto(n1, Momento.Despues);
                Espero("ya vistas", Ver(n1, "SC_MainMenu", "SC_Gameplay"), "");
                if (!ProgresoDeHistoria.Abierto(n1) || !ProgresoDeHistoria.Disponible(n1, Momento.Despues)) fallas.Add("el diario no abre lo visto");
            });
            if (!ProgresoDeHistoria.EsAutomatico(new[] { "juego" }, true)) fallas.Add("en batch la historia no debe existir");
            if (!ProgresoDeHistoria.EsAutomatico(new[] { "juego", "-bot", "n1" }, false)) fallas.Add("el piloto -bot no debe ver escenas");
            if (ProgresoDeHistoria.EsAutomatico(new[] { "juego" }, false)) fallas.Add("el jugador normal debe ver la historia");
            return fallas;
        }

        [Coherencia("COH-HIST-04")]
        static List<string> HistoriaEscenasSeRecorrenYSeSaltan()
        {
            var fallas = new List<string>();
            foreach (var c in GuionDeCampana.Capitulos)
                foreach (var m in new[] { Momento.Antes, Momento.Despues })
                {
                    int fines = 0;
                    var e = EscenaDeHistoria.Abrir(c, m, () => fines++);
                    e.Tick(0.1f, true, true);
                    if (e.Cerrada || e.Indice != 0) fallas.Add(c.Id + ": hizo caso a la entrada durante la gracia");
                    for (int i = 0; i < 200 && !e.Cerrada; i++) e.Tick(0.5f, true, false);
                    if (!e.Cerrada || e.Saltada || fines != 1) fallas.Add($"{c.Id}/{m}: no termino sola (fines={fines})");
                }
            int n = 0;
            int escenas = 0;
            foreach (var c in GuionDeCampana.Capitulos)
                foreach (var m in new[] { Momento.Antes, Momento.Despues })
                {
                    var otra = EscenaDeHistoria.Abrir(c, m, () => n++);
                    escenas++;
                    otra.Tick(1f, false, false);
                    otra.Tick(0.1f, false, true);
                    if (!otra.Cerrada || !otra.Saltada || n != escenas || EscenaDeHistoria.Activa != null) fallas.Add($"{c.Id}/{m}: saltar no cierra la escena una sola vez");
                }
            // Sin tocar nada, avanza sola.
            var sola = EscenaDeHistoria.Abrir(GuionDeCampana.Capitulos[0], Momento.Antes);
            for (int i = 0; i < 2000 && !sola.Cerrada; i++) sola.Tick(0.2f, false, false);
            if (!sola.Cerrada) fallas.Add("la escena no avanza sola");
            return fallas;
        }

        [Coherencia("COH-HIST-05")]
        static List<string> HistoriaRadioYDiario()
        {
            var fallas = new List<string>();
            var porFase = new Aviso(100f, "cargas", Quien.Kes, "x");
            if (DirectorDeHistoria.Toca(porFase, 500f, 1, 2) || !DirectorDeHistoria.Toca(porFase, 9f, 2, 2)) fallas.Add("el aviso de fase no espera a su fase");
            if (DirectorDeHistoria.Toca(porFase, 500f, 9, -1)) fallas.Add("un aviso de una fase que el nivel no tiene no debe salir");
            var porTiempo = new Aviso(10f, null, Quien.Kes, "x");
            if (DirectorDeHistoria.Toca(porTiempo, 9f, -1, -1) || !DirectorDeHistoria.Toca(porTiempo, 10f, -1, -1)) fallas.Add("el aviso por tiempo sale a destiempo");

            var radio = RadioDeCampo.Crear();
            radio.Decir(GuionDeCampana.Capitulos[0].Radio[0].Linea);
            radio.Decir(GuionDeCampana.Capitulos[1].Radio[0].Linea);
            for (int i = 0; i < 400 && radio.Ocupada; i++) radio.Tick(0.1f);
            if (radio.Ocupada || radio.Dichas != 2) fallas.Add("la radio no dice su cola: " + radio.Dichas);
            UnityEngine.Object.DestroyImmediate(radio.gameObject);

            var menu = new GameObject("Lienzo", typeof(RectTransform));
            var b = DiarioDeHistoria.PonerBoton(menu.transform);
            if (b == null || DiarioDeHistoria.PonerBoton(menu.transform) != b || menu.transform.childCount != 1) fallas.Add("el boton del diario se duplica");
            var diario = DiarioDeHistoria.Abrir();
            for (int i = -1; i < GuionDeCampana.Capitulos.Length; i++) diario.Ver(i);
            diario.Cerrar();
            if (DiarioDeHistoria.Activo != null) fallas.Add("el diario no se cierra");
            UnityEngine.Object.DestroyImmediate(menu);
            return fallas;
        }

        // Alto que pide un texto a su tamano pleno (sin el achique automatico) contra el alto de su caja. 0 o menos: entra.
        static float Desborde(Text t)
        {
            var ajustes = t.GetGenerationSettings(t.rectTransform.rect.size);
            ajustes.resizeTextForBestFit = false;
            ajustes.fontSize = t.resizeTextMaxSize;
            ajustes.verticalOverflow = VerticalWrapMode.Overflow;
            return new TextGenerator().GetPreferredHeight(t.text, ajustes) / t.pixelsPerUnit - t.rectTransform.rect.height;
        }

        static Text Hijo(GameObject raiz, string nombre) => raiz.GetComponentsInChildren<Text>(true).First(t => t.name == nombre);

        // Lienzo de tamano fijo (el de referencia), para medir igual con o sin pantalla.
        static void TamanoFijo(GameObject lienzo, Vector2 tam)
        {
            var escala = lienzo.GetComponent<CanvasScaler>();
            if (escala != null) escala.enabled = false;
            lienzo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
            ((RectTransform)lienzo.transform).sizeDelta = tam;
            Canvas.ForceUpdateCanvases();
        }

        [Coherencia("COH-HIST-06")]
        static List<string> HistoriaLineasEntranEnElSubtitulo()
        {
            var fallas = new List<string>();
            foreach (var c in GuionDeCampana.Capitulos.Concat(GuionDeCampana.Finales))
                foreach (var m in new[] { Momento.Antes, Momento.Despues })
                {
                    if (c.De(m).Length == 0) continue;
                    var e = EscenaDeHistoria.Abrir(c, m);
                    TamanoFijo(e.gameObject, new Vector2(1280f, 720f));
                    for (int i = 0; i < e.Total; i++)
                    {
                        e.IrA(i);
                        Canvas.ForceUpdateCanvases();
                        float d = Desborde(Hijo(e.gameObject, "Texto"));
                        if (d > 0.5f) fallas.Add($"{c.Id}/{m} linea {i + 1}: se pasa {d:0} px del subtitulo");
                    }
                    e.Cerrar(false);
                }
            // Control: la medicion tiene que notar un texto que no entra (si no, la prueba no prueba nada).
            var control = EscenaDeHistoria.Abrir(GuionDeCampana.Capitulos[0], Momento.Antes);
            TamanoFijo(control.gameObject, new Vector2(1280f, 720f));
            var caja = Hijo(control.gameObject, "Texto");
            caja.text = string.Join(" ", Enumerable.Repeat("palabra", 80));
            if (Desborde(caja) <= 0.5f) fallas.Add("la medicion de ancho no detecta un texto que no entra");
            control.Cerrar(false);
            var radio = RadioDeCampo.Crear();
            TamanoFijo(radio.gameObject, RadioDeCampo.Referencia);
            foreach (var c in GuionDeCampana.Capitulos)
                foreach (var a in c.Radio)
                {
                    radio.Fijar(a.Linea);
                    Canvas.ForceUpdateCanvases();
                    foreach (var nombre in new[] { "Texto", "Nombre" })
                    {
                        float d = Desborde(Hijo(radio.gameObject, nombre));
                        if (d > 0.5f) fallas.Add($"{c.Id} radio ({nombre}): se pasa {d:0} px de la tarjeta: {a.Linea.Texto}");
                    }
                }
            UnityEngine.Object.DestroyImmediate(radio.gameObject);
            var diario = DiarioDeHistoria.Abrir();
            TamanoFijo(diario.gameObject, new Vector2(1280f, 720f));
            ConHistoriaLimpia(() =>
            {
                foreach (var c in GuionDeCampana.Capitulos) { ProgresoDeHistoria.MarcarVisto(c, Momento.Antes); ProgresoDeHistoria.MarcarVisto(c, Momento.Despues); }
                for (int i = -1; i < GuionDeCampana.Capitulos.Length; i++)
                {
                    diario.Ver(i);
                    Canvas.ForceUpdateCanvases();
                    foreach (var t in diario.GetComponentsInChildren<Text>(false))
                    {
                        float d = Desborde(t);
                        if (d > 0.5f) fallas.Add($"diario pagina {i}: se pasa {d:0} px: {t.text}");
                    }
                }
            });
            diario.Cerrar();
            return fallas;
        }

        [Coherencia("COH-HIST-07")]
        static List<string> HistoriaElencoEnVariosCapitulos()
        {
            var fallas = new List<string>();
            foreach (var p in GuionDeCampana.Personajes)
            {
                int n = GuionDeCampana.Capitulos.Count(c => c.Antes.Concat(c.Despues).Concat(c.Radio.Select(a => a.Linea)).Any(l => l.Quien == p.Id));
                if (n < 3) fallas.Add($"{p.Nombre} habla en {n} capitulos, se piden 3");
            }
            foreach (var l in GuionDeCampana.TodasLasLineas())
                if (!Enum.IsDefined(typeof(Quien), l.Quien)) fallas.Add("linea sin hablante: " + l.Texto);
            foreach (var c in GuionDeCampana.Capitulos)
                if (c.Antes.Length == 0 || c.Despues.Length == 0) fallas.Add(c.Id + ": sin apertura o sin cierre");
            return fallas;
        }

        [Coherencia("COH-HIST-08")]
        static List<string> HistoriaSaltarDejaElMismoEstado()
        {
            var fallas = new List<string>();
            foreach (var c in GuionDeCampana.Capitulos)
            {
                string Correr(bool saltar)
                {
                    string estado = "";
                    ConHistoriaLimpia(() =>
                    {
                        int fines = 0;
                        var lista = new List<(CapituloDeCampana, Momento)> { (c, Momento.Antes), (c, Momento.Despues) };
                        DirectorDeHistoria.Reproducir(lista, 0, () => fines++);
                        for (int i = 0; i < 4000 && EscenaDeHistoria.Activa != null; i++) EscenaDeHistoria.Activa.Tick(0.5f, false, saltar);
                        estado = $"fines={fines} antes={ProgresoDeHistoria.Visto(c, Momento.Antes)} despues={ProgresoDeHistoria.Visto(c, Momento.Despues)} " +
                            $"abierta={EscenaDeHistoria.Activa != null} diario={ProgresoDeHistoria.Disponible(c, Momento.Despues)}";
                    });
                    return estado;
                }
                string mirada = Correr(false), saltada = Correr(true);
                if (mirada != saltada || !mirada.StartsWith("fines=1 antes=True despues=True")) fallas.Add($"{c.Id}: mirada [{mirada}] saltada [{saltada}]");
            }
            return fallas;
        }

        [Coherencia("COH-HIST-09")]
        static List<string> HistoriaGuardadoRetoma()
        {
            var fallas = new List<string>();
            ConHistoriaLimpia(() =>
            {
                var n1 = GuionDeCampana.DeEscena("SC_Gameplay");
                var lista = DirectorDeHistoria.Pendientes(null, "SC_MainMenu", "SC_Gameplay", false);
                // Cerrar el juego a mitad de la escena: la proxima vez vuelve a salir.
                DirectorDeHistoria.Reproducir(lista, 0, null);
                EscenaDeHistoria.Activa.Cerrar(false);
                if (ProgresoDeHistoria.Visto(n1, Momento.Antes)) fallas.Add("una escena cortada a la mitad quedo como vista");
                if (DirectorDeHistoria.Pendientes(null, "SC_MainMenu", "SC_Gameplay", false).Count != 1) fallas.Add("la escena cortada no vuelve a salir");
                DirectorDeHistoria.Reproducir(lista, 0, null);
                EscenaDeHistoria.Activa.Saltar();
                if (DirectorDeHistoria.Pendientes(null, "SC_MainMenu", "SC_Gameplay", false).Count != 0) fallas.Add("la escena ya vista se repite");
                if (DirectorDeHistoria.Pendientes(null, "SC_MainMenu", "SC_Operacion", true).Count != 0) fallas.Add("CONTINUAR repite la entrada");
            });
            var conPiloto = new[] { "juego", "-bot", "n1", ProgresoDeHistoria.ArgumentoConHistoria };
            if (ProgresoDeHistoria.EsAutomatico(conPiloto, false) || !ProgresoDeHistoria.EsForzada(conPiloto)) fallas.Add("-conhistoria no activa la historia con -bot");
            if (!ProgresoDeHistoria.EsAutomatico(conPiloto, true)) fallas.Add("en batch la historia no debe existir ni con -conhistoria");
            return fallas;
        }

        [Coherencia("TOT-HIS-FINALES")]
        static List<string> HistoriaFinales()
        {
            var fallas = new List<string>();
            var cruce = GuionDeCampana.DeId("dominio");
            var n1 = GuionDeCampana.DeId("n1");
            var n3 = GuionDeCampana.DeId("n3");
            var titulos = new HashSet<string>(); var fondos = new HashSet<Fondo>(); var cierres = new HashSet<string>();
            foreach (var (bajas, derrotas, esperado) in new[]
            {
                (0, 0, FinalDeCampana.NadieAtras), (0, 3, FinalDeCampana.ValleEsperando),
                (1, 2, FinalDeCampana.ATiempoNoEnteros), (1, 3, FinalDeCampana.LoQueCosto),
            })
                ConHistoriaLimpia(() =>
                {
                    // Las dos variables se juntan de capitulos distintos, como al jugar.
                    RegistroDeCampana.Entrar(n1, false);
                    RegistroDeCampana.Victoria(n1, bajas);
                    RegistroDeCampana.Entrar(n3, false);
                    for (int i = 0; i < derrotas; i++) RegistroDeCampana.Derrota(n3);
                    RegistroDeCampana.Victoria(n3, 0);
                    RegistroDeCampana.Entrar(cruce, false);
                    RegistroDeCampana.Victoria(cruce, 5);
                    if (!RegistroDeCampana.HayFinal || RegistroDeCampana.Final != esperado)
                        fallas.Add($"bajas {bajas}, derrotas {derrotas}: salio {RegistroDeCampana.Final}, se esperaba {esperado}");
                    // Tras el cierre del cruce se abre la escena propia de ese final, y recien despues sigue el juego.
                    int fines = 0;
                    DirectorDeHistoria.Reproducir(new List<(CapituloDeCampana, Momento)> { (cruce, Momento.Despues) }, 0, () => fines++);
                    EscenaDeHistoria.Activa.Saltar();
                    var e = EscenaDeHistoria.Activa;
                    if (e == null || e.Capitulo != GuionDeCampana.EscenaFinal(esperado) || fines != 0) { fallas.Add(esperado + ": no abre su escena de final"); e?.Cerrar(false); return; }
                    titulos.Add(e.Capitulo.Titulo); fondos.Add(e.Capitulo.Fondo); cierres.Add(e.Capitulo.Despues[e.Total - 1].Texto);
                    if (e.Total < 5 || e.Capitulo.Despues.Select(l => l.Quien).Distinct().Count() < 4) fallas.Add(esperado + ": escena de final pobre");
                    e.Saltar();
                    if (fines != 1) fallas.Add(esperado + ": el final no devuelve el control una sola vez");
                });
            int n = Enum.GetValues(typeof(FinalDeCampana)).Length;
            if (titulos.Count != n || fondos.Count != n || cierres.Count != n || GuionDeCampana.NombresDeFinal.Length != n)
                fallas.Add($"los finales no son distintos: titulos {titulos.Count}, fondos {fondos.Count}, cierres {cierres.Count}");
            return fallas;
        }

        [Coherencia("TOT-HIS-GUION")]
        static List<string> HistoriaGuionDeLaCampana()
        {
            var fallas = new List<string>();
            foreach (var c in GuionDeCampana.Capitulos)
                if (c.Antes.Length < 4 || c.Despues.Length < 4) fallas.Add(c.Id + ": sin apertura o cierre completos");
            fallas.AddRange(HistoriaElencoEnVariosCapitulos());
            fallas.AddRange(HistoriaLineasEntranEnElSubtitulo());
            // Un aviso atado a una fase solo puede sonar si el nivel define una fase con ese nombre.
            var fuentes = System.IO.Directory.GetFiles("Assets/_Project/Scripts/Niveles", "*.cs").Concat(System.IO.Directory.GetFiles("Assets/_Project/Scripts/Operacion", "*.cs"))
                .Select(System.IO.File.ReadAllText).ToList();
            var nivelDe = new Dictionary<string, string> { { "n3", "class Nivel3" }, { "n4", "class Nivel4" }, { "n5", "class Nivel5" } };
            foreach (var c in GuionDeCampana.Capitulos)
                foreach (var a in c.Radio)
                {
                    if (a.Fase == null) continue;
                    var texto = nivelDe.TryGetValue(c.Id, out var clase) ? fuentes.FirstOrDefault(f => f.Contains(clase)) : null;
                    bool existe = texto != null && (texto.Contains($"AgregarFase(\"{a.Fase}\"") || texto.Contains($"= \"{a.Fase}\";"));
                    if (!existe) fallas.Add($"{c.Id}: el aviso espera la fase '{a.Fase}', que ese nivel no define");
                }
            return fallas;
        }

        [Coherencia("TOT-HIS-SALTAR")]
        static List<string> HistoriaTodaEscenaSeSalta()
        {
            var fallas = new List<string>();
            foreach (var c in GuionDeCampana.Capitulos.Concat(GuionDeCampana.Finales))
                foreach (var m in new[] { Momento.Antes, Momento.Despues })
                {
                    if (c.De(m).Length == 0) continue;
                    string Correr(bool saltar)
                    {
                        string estado = "";
                        ConHistoriaLimpia(() =>
                        {
                            int fines = 0;
                            DirectorDeHistoria.Reproducir(new List<(CapituloDeCampana, Momento)> { (c, m) }, 0, () => fines++);
                            for (int i = 0; i < 4000 && EscenaDeHistoria.Activa != null; i++) EscenaDeHistoria.Activa.Tick(0.5f, false, saltar);
                            estado = $"fines={fines} vista={ProgresoDeHistoria.Visto(c, m)} abierta={EscenaDeHistoria.Activa != null} " +
                                string.Join(",", RegistroDeCampana.Claves().Where(PlayerPrefs.HasKey));
                        });
                        return estado;
                    }
                    string mirada = Correr(false), saltada = Correr(true);
                    if (mirada != saltada || !mirada.StartsWith("fines=1 vista=True abierta=False")) fallas.Add($"{c.Id}/{m}: mirada [{mirada}] saltada [{saltada}]");
                }
            return fallas;
        }

        // Los 12 capitulos en orden. La victoria de cada uno sale del registro que deja RecorridoDeHistoria jugando en Play con
        // pilotos (antes la prueba la marcaba sin jugar); un registro de otra version del codigo no vale.
        [Coherencia("TOT-HIS-CAMPANA")]
        static List<string> HistoriaCampanaDePuntaAPunta()
        {
            var fallas = new List<string>();
            var ganados = new HashSet<string>();
            var lineas = System.IO.File.Exists(RecorridoDeHistoria.Registro) ? System.IO.File.ReadAllLines(RecorridoDeHistoria.Registro) : new string[0];
            if (lineas.Length == 0) fallas.Add("sub17: no hay partida jugada (correr JugarCampana)");
            else if (lineas[0] != "# huella\t" + RecorridoDeHistoria.Huella()) fallas.Add("sub17: la partida registrada es de otra version del codigo (correr JugarCampana)");
            else foreach (var l in lineas.Skip(1)) { var p = l.Split('\t'); if (p.Length > 1 && p[1].StartsWith("VICTORIA")) ganados.Add(p[0]); }
            foreach (var c in GuionDeCampana.Capitulos)
                if (!ganados.Contains(c.Id)) fallas.Add($"sub17: el capitulo {c.Id} no se gano jugando");
            ConHistoriaLimpia(() =>
            {
                var caps = GuionDeCampana.Capitulos;
                var vistas = new List<string>();
                void Pasar(List<(CapituloDeCampana capitulo, Momento momento)> lista)
                {
                    DirectorDeHistoria.Reproducir(lista, 0, null);
                    while (EscenaDeHistoria.Activa != null) { var e = EscenaDeHistoria.Activa; vistas.Add(e.Capitulo.Id + ":" + e.Momento); e.Saltar(); }
                }
                string escena = "SC_MainMenu";
                CapituloDeCampana ganado = null;
                foreach (var c in caps)
                {
                    Pasar(DirectorDeHistoria.Pendientes(ganado, escena, c.Escenas[0], false));
                    escena = c.Escenas[0];
                    RegistroDeCampana.Entrar(c, false);
                    if (RegistroDeCampana.CapituloEnCurso != c.Numero) fallas.Add(c.Id + ": no queda en curso");
                    RegistroDeCampana.Victoria(c, 0);
                    ganado = c;
                }
                Pasar(DirectorDeHistoria.Pendientes(ganado, escena, "SC_MainMenu", false));
                var esperado = caps.SelectMany(c => new[] { c.Id + ":Antes", c.Id + ":Despues" }).Concat(new[] { "final_nadie:Despues" });
                if (!vistas.SequenceEqual(esperado)) fallas.Add("la campana no sale en orden: " + string.Join(" ", vistas));
                var diario = DiarioDeHistoria.Abrir();
                for (int i = 0; i < caps.Length; i++)
                {
                    diario.Ver(i);
                    if (!ProgresoDeHistoria.Disponible(caps[i], Momento.Despues) || !ProgresoDeHistoria.Jugable(caps[i])) fallas.Add(caps[i].Id + ": el diario no lo abre");
                }
                diario.Cerrar();
            });
            return fallas;
        }

        [Coherencia("TOT-HIS-GUARDADO")]
        static List<string> HistoriaGuardaCapituloYAvance()
        {
            var fallas = new List<string>();
            ConHistoriaLimpia(() =>
            {
                var n3 = GuionDeCampana.DeEscena("SC_Nivel3");
                if (RegistroDeCampana.CapituloEnCurso != -1) fallas.Add("sin jugar ya hay capitulo en curso");
                RegistroDeCampana.Entrar(n3, false);
                RegistroDeCampana.MarcarRadio(n3, 0);
                RegistroDeCampana.Derrota(n3);
                // CONTINUAR o reintentar: mismo capitulo, sin repetir la radio y sin perder la cuenta.
                if (!DirectorDeHistoria.Retoma("SC_MainMenu", "SC_Nivel3", true) || !DirectorDeHistoria.Retoma("SC_Nivel3", "SC_Nivel3", false))
                    fallas.Add("continuar o reintentar no retoman");
                RegistroDeCampana.Entrar(n3, true);
                if (RegistroDeCampana.CapituloEnCurso != n3.Numero) fallas.Add("no recuerda el capitulo: " + RegistroDeCampana.CapituloEnCurso);
                if (!RegistroDeCampana.RadioDicha(n3, 0) || RegistroDeCampana.RadioDicha(n3, 1)) fallas.Add("la radio dicha no se retoma bien");
                if (RegistroDeCampana.Derrotas != 1) fallas.Add("se perdio la cuenta de derrotas al retomar");
                var diario = DiarioDeHistoria.Abrir();
                if (diario.Capitulo != n3.Numero) fallas.Add("el diario no abre en el capitulo en curso");
                diario.Cerrar();
                // Empezar de cero desde el menu.
                if (DirectorDeHistoria.Retoma("SC_MainMenu", "SC_Nivel3", false)) fallas.Add("entrar desde el menu no es retomar");
                RegistroDeCampana.Entrar(n3, false);
                if (RegistroDeCampana.RadioDicha(n3, 0) || RegistroDeCampana.Derrotas != 0) fallas.Add("empezar de cero conserva el intento anterior");
            });
            return fallas;
        }
    }
}
