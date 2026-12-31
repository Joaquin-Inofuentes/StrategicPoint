using System.Collections;
using UnityEngine;
using SP.Galerias;
using SP.Presentation;
using SP.UI.Modos;

// -bot galerias (sub22): menu -> MODOS -> GALERIAS -> cada galeria ~40 s mostrando familias distintas -> volver.
public partial class Grabador
{
    IEnumerator Galerias()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "SC_MainMenu") UnityEngine.SceneManagement.SceneManager.LoadScene("SC_MainMenu");
        yield return Espera(3f);
        // [fase 3, sub40] Los modos se abren con JUGAR (el boton MODOS ya no esta a la vista); la pregunta del tutorial se da por contestada.
        if (!SP.UI.Inicio.PreguntaDeTutorial.Respondida) PlayerPrefs.SetString(SP.UI.Inicio.PreguntaDeTutorial.Clave, SP.UI.Inicio.PreguntaDeTutorial.RespuestaNo);
        yield return Tocar(ConNombre("PlayButton"), "JUGAR", 1f, 2f);
        yield return Tocar(ConNombre("Modo_galerias"), "GALERIAS", 1.5f, 3f);
        var lista = ListaDeGalerias.Todas;
        for (int g = 0; g < lista.Count; g++)
        {
            string clave = lista[g].Clave;
            yield return Tocar(ConNombre("Galeria_" + clave), "galeria " + clave, 1f, 0.5f);
            float tope = Time.time + 30f;
            while ((VisorDeGaleria.Actual == null || VisorDeGaleria.Actual.Exhibidor == null) && Time.time < tope) yield return null;
            var v = VisorDeGaleria.Actual;
            if (v == null) { Debug.LogError("[BOT] galerias: no abrio " + clave); yield break; }
            Log($"Galeria {clave}: {v.TextoDeTitulo}");
            yield return Muestra(v, clave);
            v.Volver();
            // La carga del menu pasa por SC_Loading y no tarda siempre lo mismo: se espera a que GALERIAS este de nuevo abierta.
            tope = Time.time + 30f;
            while ((PantallaDeGalerias.Actual == null || !PantallaDeGalerias.Actual.gameObject.activeInHierarchy) && Time.time < tope) yield return null;
            yield return Espera(1.5f);
        }
        yield return Tocar(ConNombre(PantallaDeGalerias.NombreDeVolver), "VOLVER de galerias", 0.7f, 2f);
        Log("Recorrido de galerias terminado");
    }

    // 8 elementos de familias distintas, unos 5 s cada uno, probando lo que se pueda y girando la camara.
    IEnumerator Muestra(VisorDeGaleria v, string clave)
    {
        var familias = Familias(v.Exhibidor, clave);
        foreach (var (familia, elemento) in familias)
        {
            v.Ir(familia, elemento);
            Log($"{clave}: {v.FamiliaActual} / {v.EntradaActual.Nombre}");
            var e = v.Exhibidor;
            int acciones = e.Acciones.Count;
            float desde = Time.time, dura = 5f, proxima = 0.6f;
            int cual = 0;
            if (e is ExhibidorDePiezas && e.Acciones.Count > 0 && e.Acciones[0].StartsWith("ABORDAR")) { dura = 7f; }
            while (Time.time - desde < dura)
            {
                float t = Time.time - desde;
                v.Orbitar(18f * Time.deltaTime, 0f);
                if (e.Conducible) e.Conducir(1f, t > 4f ? 0.7f : 0f, Time.deltaTime);
                if (t >= proxima && acciones > 0)
                {
                    proxima = t + (clave == "piezas" ? 0.5f : 1.3f);
                    if (e.Acciones[0].StartsWith("ABORDAR")) { if (cual == 0) v.Hacer(0); else if (acciones > 1) v.Hacer(1); }
                    else if (clave == "piezas") v.Hacer(0);
                    else if (clave == "plaga") v.Hacer(new[] { 1, 3, 4, 5 }[cual % 4]);
                    else if (clave == "animales") v.Hacer(new[] { 1, 3, 4, 6 }[cual % 4]);
                    else if (clave == "civiles") v.Hacer(new[] { 1, 2, 3, 5 }[cual % 4]);
                    else v.Hacer(0);
                    cual++;
                }
                yield return null;
            }
        }
    }

    static System.Collections.Generic.List<(int, int)> Familias(Exhibidor e, string clave)
    {
        var r = new System.Collections.Generic.List<(int, int)>();
        int n = e.Familias.Count;
        // Piezas: se buscan un arma, un vehiculo y un mecanismo para que se vean funcionando.
        if (clave == "piezas")
        {
            string[] pedidas = { "fusiles_batalla", "antiaereos", "semiorugas", "terminales", "barriles", "minas_antipersona" };
            foreach (var p in pedidas)
                for (int i = 0; i < n; i++) if (e.Familias[i] == p) { r.Add((i, 0)); break; }
        }
        for (int k = 0; k < 8 && r.Count < 7; k++) r.Add((k * n / 8, k % 3));
        return r;
    }
}
