using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using SP.Galerias;
using SP.UI.Modos;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("TOT-GAL-ESCENA la escena de galerias esta en Build Settings y hay tarjeta GALERIAS en MODOS")]
        static List<string> GalEscena()
        {
            var f = new List<string>();
            if (!EditorBuildSettings.scenes.Any(s => s.enabled && s.path == VisorDeGaleria.RutaDeEscena)) f.Add("falta en Build Settings: " + VisorDeGaleria.RutaDeEscena);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(VisorDeGaleria.RutaDeEscena) == null) f.Add("no existe la escena");
            var tarjeta = CatalogoDeModos.Todos.FirstOrDefault(m => m.Id == "galerias");
            if (tarjeta == null || !tarjeta.Escenas.Contains(VisorDeGaleria.Escena)) f.Add("MODOS no tiene la tarjeta GALERIAS");
            return f;
        }

        [Coherencia("TOT-GAL-CONTEO el numero de cada galeria es el de su catalogo")]
        static List<string> GalConteo()
        {
            var f = new List<string>();
            var lienzo = new GameObject("LienzoGal", typeof(RectTransform), typeof(Canvas));
            var panel = PantallaDeGalerias.Abrir(lienzo.transform);
            var lista = ListaDeGalerias.Todas;
            if (lista.Count < 6 || panel.Tarjetas.Count != lista.Count) f.Add($"tarjetas: {panel.Tarjetas.Count} de {lista.Count}");
            for (int i = 0; i < lista.Count; i++)
            {
                var e = lista[i];
                if (e.CuentaDelCatalogo <= 0 || e.Cuenta != e.CuentaDelCatalogo) f.Add($"{e.Clave}: {e.Cuenta} recorribles, catalogo {e.CuentaDelCatalogo}");
                int suma = e.Familias.Sum(x => e.De(x).Count);
                if (suma != e.CuentaDelCatalogo) f.Add($"{e.Clave}: las familias suman {suma}");
                if (i < panel.Tarjetas.Count && !panel.Tarjetas[i].GetComponentsInChildren<Text>().Any(t => t.text.StartsWith(e.CuentaDelCatalogo + " ")))
                    f.Add($"{e.Clave}: la tarjeta no muestra {e.CuentaDelCatalogo}");
                UnityEngine.Debug.Log($"[Galerias] {e.Clave}: {e.Cuenta} elementos, {e.Distintos} distintos, {e.Familias.Count} familias");
            }
            Object.DestroyImmediate(lienzo);
            return f;
        }

        [Coherencia("TOT-GAL-OCULTOS los zombis en rediseno no se muestran y vaciar la lista los devuelve")]
        static List<string> GalOcultos()
        {
            var f = new List<string>();
            var antes = ExhibidorDePlaga.Ocultos.ToList();
            var todos = SP.Vida.Plaga.FabricaZombi.Fichas.Todos;
            var con = new ExhibidorDePlaga();
            var vistos = con.Familias.SelectMany(x => con.De(x)).Select(x => todos.First(z => z.Id == x.Id).Codigo).ToList();
            foreach (var c in antes)
            {
                if (!todos.Any(z => z.Codigo == c)) f.Add("codigo oculto que no existe: " + c);
                if (vistos.Contains(c)) f.Add("se muestra " + c);
            }
            try
            {
                ExhibidorDePlaga.Ocultos.Clear();
                if (new ExhibidorDePlaga().Cuenta != todos.Count) f.Add("con la lista vacia no vuelven todos");
            }
            finally { foreach (var c in antes) ExhibidorDePlaga.Ocultos.Add(c); }
            return f;
        }

        [Coherencia("TOT-GAL-OPCION las galerias vienen encendidas y se apagan en CONTENIDO")]
        static List<string> GalOpcion()
        {
            var f = new List<string>();
            int? previa = PlayerPrefs.HasKey(ListaDeGalerias.Preferencia) ? PlayerPrefs.GetInt(ListaDeGalerias.Preferencia) : (int?)null;
            var panel = new GameObject("Ajustes", typeof(RectTransform));
            try
            {
                PlayerPrefs.DeleteKey(ListaDeGalerias.Preferencia);
                if (!ListaDeGalerias.Activas) f.Add("no vienen encendidas");
                SP.UI.PanelAjustesExtra.Preparar(panel);
                var b = SP.Core.BuscarHijo.Ruta(panel.transform, SP.UI.PanelAjustesExtra.BotonGalerias)?.GetComponent<Button>();
                if (b == null) f.Add("falta el interruptor en CONTENIDO");
                else
                {
                    b.onClick.Invoke();
                    if (ListaDeGalerias.Activas) f.Add("el interruptor no apaga");
                    b.onClick.Invoke();
                    if (!ListaDeGalerias.Activas) f.Add("el interruptor no vuelve a encender");
                }
            }
            finally
            {
                if (previa.HasValue) PlayerPrefs.SetInt(ListaDeGalerias.Preferencia, previa.Value); else PlayerPrefs.DeleteKey(ListaDeGalerias.Preferencia);
                Object.DestroyImmediate(panel);
            }
            return f;
        }

        // 20 elementos de 5 familias repartidas, probando todas las acciones. Costo: p95 de un Paso <= 16 ms.
        static List<string> GalRecorrer(string clave)
        {
            var f = new List<string>();
            var errores = new List<string>();
            Application.LogCallback oir = (m, pila, tipo) =>
            {
                if (tipo == LogType.Exception || tipo == LogType.Error || tipo == LogType.Assert) errores.Add(m.Split('\n')[0]);
            };
            Application.logMessageReceived += oir;
            var go = new GameObject("GaleriaDePrueba");
            var tiempos = new List<double>();
            var mostrar = new List<double>();
            int vistos = 0;
            try
            {
                VisorDeGaleria.Pedida = clave;
                var visor = go.AddComponent<VisorDeGaleria>();
                visor.Armar();
                var e = visor.Exhibidor;
                if (e.Clave != clave) f.Add("abrio " + e.Clave);
                int nf = e.Familias.Count;
                var reloj = new Stopwatch();
                for (int k = 0; k < 5 && k < nf; k++)
                {
                    int familia = k * nf / 5;
                    for (int i = 0; i < 4; i++)
                    {
                        reloj.Restart();
                        visor.Ir(familia, i);
                        mostrar.Add(reloj.Elapsed.TotalMilliseconds);
                        vistos++;
                        if (string.IsNullOrEmpty(visor.EntradaActual.Nombre)) f.Add("sin nombre: " + visor.EntradaActual.Id);
                        if (e.Clave != "efectos" && (e.Objeto == null || Exhibidor.Medir(e.Objeto, default).size == Vector3.zero)) f.Add("no se ve: " + visor.EntradaActual.Id);
                        for (int a = 0; a < Mathf.Max(1, e.Acciones.Count); a++)
                        {
                            if (e.Acciones.Count > 0) visor.Hacer(a);
                            for (int p = 0; p < 10; p++)
                            {
                                reloj.Restart();
                                e.Paso(1f / 30f);
                                tiempos.Add(reloj.Elapsed.TotalMilliseconds);
                            }
                        }
                    }
                }
                if (vistos < 20) f.Add("solo " + vistos + " elementos");
                e.Limpiar();
                if (e.Objeto != null) f.Add("queda el objeto en exhibicion");
                if (SP.Vehicles.Vehicle.Todos.Any(v => v != null && v.transform.IsChildOf(go.transform))) f.Add("queda un vehiculo registrado");
                if (SP.Core.ActorRegistry.All.Any(s => s != null && s.transform.IsChildOf(go.transform))) f.Add("queda un soldado registrado");
            }
            finally
            {
                Application.logMessageReceived -= oir;
                Object.DestroyImmediate(go);
                VisorDeGaleria.Pedida = "efectos";
            }
            tiempos.Sort();
            double p95 = tiempos.Count > 0 ? tiempos[(int)(tiempos.Count * 0.95f)] : 0;
            UnityEngine.Debug.Log($"[Galerias] {clave}: {vistos} elementos, p95 de Paso {p95:0.00} ms, mostrar peor {(mostrar.Count > 0 ? mostrar.Max() : 0):0} ms");
            if (p95 > 16) f.Add($"p95 de Paso {p95:0.0} ms > 16 ms");
            if (errores.Count > 0) f.Add($"{errores.Count} errores, el primero: {errores[0]}");
            return f;
        }

        [Coherencia("TOT-GAL-EFECTOS recorre 20 efectos de 5 familias")] static List<string> GalEfectos() => GalRecorrer("efectos");
        [Coherencia("TOT-GAL-GEOMETRIA recorre 20 piezas de escenario de 5 familias")] static List<string> GalGeometria() => GalRecorrer("geometria");
        [Coherencia("TOT-GAL-PIEZAS recorre 20 piezas de 5 familias y las prueba")] static List<string> GalPiezas() => GalRecorrer("piezas");
        [Coherencia("TOT-GAL-PLAGA recorre 20 zombis de 5 familias")] static List<string> GalPlaga() => GalRecorrer("plaga");
        [Coherencia("TOT-GAL-ANIMALES recorre 20 animales de 5 familias")] static List<string> GalAnimales() => GalRecorrer("animales");

        [Coherencia("TOT-GAL-CIVILES recorre 20 civiles de 5 familias")] static List<string> GalCiviles() => GalRecorrer("civiles");

        [Coherencia("TOT-GAL-MENORES la galeria de civiles no ofrece herir ni matar a ningun menor")]
        static List<string> GalMenores()
        {
            var f = new List<string>();
            var raiz = new GameObject("GaleriaDePrueba");
            try
            {
                var e = new ExhibidorDeCiviles();
                e.Entrar(raiz.transform);
                int menores = 0;
                foreach (var ficha in SP.Vida.Gente.CargaCiviles.Catalogo.Todos.Where(ExhibidorDeCiviles.EsMenor))
                {
                    menores++;
                    e.Mostrar(ficha.Id);
                    if (e.Acciones.Any(a => a == "HERIRLO" || a == "MATARLO")) f.Add(ficha.Codigo + ": ofrece herir o matar");
                    for (int a = 0; a < 9; a++) e.Hacer(a);
                    e.Paso(1f / 30f);
                    if (e.Civil.Salud.Current < e.Civil.Salud.MaxHealth) f.Add(ficha.Codigo + ": quedo herido");
                }
                if (menores == 0) f.Add("no se encontro ningun menor en el catalogo");
                UnityEngine.Debug.Log($"[Galerias] civiles menores revisados: {menores}");
                e.Limpiar();
            }
            finally { Object.DestroyImmediate(raiz); }
            return f;
        }

        [Coherencia("TOT-GAL-PROBAR un arma dana el blanco, un vehiculo se aborda y anda, un mecanismo se acciona")]
        static List<string> GalProbar()
        {
            var f = new List<string>();
            var go = new GameObject("GaleriaDePrueba");
            try
            {
                VisorDeGaleria.Pedida = "piezas";
                var visor = go.AddComponent<VisorDeGaleria>();
                visor.Armar();
                var e = (ExhibidorDePiezas)visor.Exhibidor;
                bool arma = false, vehiculo = false, cosa = false;
                for (int fam = 0; fam < e.Familias.Count && !(arma && vehiculo && cosa); fam++)
                {
                    var primera = SP.Mil.Piezas.Modelo.CatalogoDePiezas.Actual.Buscar(e.De(e.Familias[fam])[0].Id);
                    if (!arma && primera.Clase == SP.Mil.Piezas.Modelo.ClaseDePieza.Arma && primera.Texto("modo", "semi") == "auto")
                    {
                        arma = true; visor.Ir(fam, 0);
                        float antes = e.VidaDelBlanco;
                        for (int i = 0; i < 90; i++) { if (i % 10 == 0) visor.Hacer(0); Physics.SyncTransforms(); e.Paso(1f / 60f); }
                        if (e.Disparos == 0 || e.VidaDelBlanco >= antes) f.Add($"{primera.Id}: {e.Disparos} disparos, blanco {antes} -> {e.VidaDelBlanco}");
                    }
                    if (!vehiculo && primera.Clase == SP.Mil.Piezas.Modelo.ClaseDePieza.Vehiculo && primera.Texto("traccion", "ruedas") == "ruedas")
                    {
                        vehiculo = true; visor.Ir(fam, 0);
                        visor.Hacer(0);
                        if (!e.Conducible) f.Add(primera.Id + ": no se pudo abordar");
                        var antes = e.Objeto.transform.position;
                        for (int i = 0; i < 60; i++) e.Conducir(1f, 0f, 1f / 30f);
                        if (Vector3.Distance(antes, e.Objeto.transform.position) < 1f) f.Add($"{primera.Id}: no anda ({Vector3.Distance(antes, e.Objeto.transform.position):0.00} m)");
                        visor.Hacer(0);
                        if (e.Conducible) f.Add(primera.Id + ": no se pudo bajar");
                    }
                    if (!cosa && primera.Clase == SP.Mil.Piezas.Modelo.ClaseDePieza.Interactuable)
                    {
                        cosa = true; visor.Ir(fam, 0);
                        visor.Hacer(0);
                        if (!e.Aviso.StartsWith("ACCIONADO")) f.Add(primera.Id + ": " + e.Aviso);
                    }
                }
                if (!arma || !vehiculo || !cosa) f.Add($"faltan casos: arma {arma}, vehiculo {vehiculo}, mecanismo {cosa}");
                e.Limpiar();
            }
            finally { Object.DestroyImmediate(go); VisorDeGaleria.Pedida = "efectos"; }
            return f;
        }
    }
}
