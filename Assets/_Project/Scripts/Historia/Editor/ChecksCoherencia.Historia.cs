using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Historia;

namespace SP.EditorTools
{
    // Comprobaciones de la historia de la campana militar (COH-HIST-*). Las preferencias que tocan se restauran.
    public static partial class ChecksCoherencia
    {
        static void ConHistoriaLimpia(Action cuerpo)
        {
            var claves = GuionDeCampana.Capitulos.SelectMany(c => new[] { ProgresoDeHistoria.Clave(c, Momento.Antes), ProgresoDeHistoria.Clave(c, Momento.Despues) }).ToArray();
            var previas = claves.ToDictionary(k => k, k => PlayerPrefs.GetInt(k, 0));
            try { foreach (var k in claves) PlayerPrefs.DeleteKey(k); cuerpo(); }
            finally { foreach (var k in claves) { if (previas[k] != 0) PlayerPrefs.SetInt(k, previas[k]); else PlayerPrefs.DeleteKey(k); } PlayerPrefs.Save(); }
        }

        [Coherencia("COH-HIST-01")]
        static List<string> HistoriaGuionCompleto()
        {
            var fallas = new List<string>();
            var escenas = new HashSet<string>(UnityEditor.EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)));
            var caps = GuionDeCampana.Capitulos;
            if (caps.Length != 7) fallas.Add("se esperan 7 capitulos (prologo, 1 a 5 y dominio), hay " + caps.Length);
            foreach (var escena in new[] { "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5", "SC_Dominio" })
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
            var otra = EscenaDeHistoria.Abrir(GuionDeCampana.Capitulos[0], Momento.Antes, () => n++);
            otra.Tick(1f, false, false);
            otra.Tick(0.1f, false, true);
            if (!otra.Cerrada || !otra.Saltada || n != 1 || EscenaDeHistoria.Activa != null) fallas.Add("saltar no cierra la escena una sola vez");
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
            var porFase = new Aviso(100f, 2, Quien.Kes, "x");
            if (DirectorDeHistoria.Toca(porFase, 500f, 1) || !DirectorDeHistoria.Toca(porFase, 9f, 2)) fallas.Add("el aviso de fase no espera a su fase");
            var porTiempo = new Aviso(10f, -1, Quien.Kes, "x");
            if (DirectorDeHistoria.Toca(porTiempo, 9f, -1) || !DirectorDeHistoria.Toca(porTiempo, 10f, -1)) fallas.Add("el aviso por tiempo sale a destiempo");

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
    }
}
