using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Presentation;
using SP.Zombis;

namespace SP.EditorTools
{
    // Interiores (sub35): "si el jugador esta dentro de una casa o lugar, ocultar el techo (y lo que tape la camara)".
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-INT-01 reglas: bajo techo con la camara arriba se oculta; camara adentro, parado sobre el techo o afuera, no; con histeresis")]
        static List<string> InterioresReglas()
        {
            var f = new List<string>();
            var zona = new Bounds(); zona.SetMinMax(new Vector3(0, 0, 0), new Vector3(10, 3.3f, 8));
            var adentro = new Vector3(5, 0, 4); var arriba = new Vector3(5, 10, -2);
            if (!ReglasDeInteriores.OcultarRegistrado(zona, adentro, true, arriba, false, false)) f.Add("adentro con la camara arriba no se oculta");
            if (ReglasDeInteriores.OcultarRegistrado(zona, adentro, true, new Vector3(5, 2.6f, 2), false, false)) f.Add("se oculta con la camara bajo el techo");
            if (ReglasDeInteriores.OcultarRegistrado(zona, adentro, true, arriba, true, false)) f.Add("se oculta en primera persona");
            if (ReglasDeInteriores.OcultarRegistrado(zona, adentro, false, arriba, false, true)) f.Add("sigue oculto sin soldado");
            if (ReglasDeInteriores.OcultarRegistrado(zona, new Vector3(5, 3.4f, 4), true, arriba, false, false)) f.Add("se oculta parado SOBRE el techo");
            if (ReglasDeInteriores.OcultarRegistrado(zona, new Vector3(-1, 0, 4), true, arriba, false, false)) f.Add("se oculta estando afuera");
            // Histeresis: en el umbral no entra, y una vez adentro hay que alejarse MargenAlSalir para que vuelva.
            var umbral = new Vector3(0.05f, 0, 4);
            if (ReglasDeInteriores.BajoTecho(zona, umbral, false)) f.Add("en el umbral ya cuenta como adentro");
            if (!ReglasDeInteriores.BajoTecho(zona, umbral, true)) f.Add("en el umbral, viniendo de adentro, ya cuenta como afuera");
            if (!ReglasDeInteriores.BajoTecho(zona, new Vector3(-ReglasDeInteriores.MargenAlSalir + 0.05f, 0, 4), true)) f.Add("vuelve antes del margen de salida");
            if (ReglasDeInteriores.BajoTecho(zona, new Vector3(-ReglasDeInteriores.MargenAlSalir - 0.05f, 0, 4), true)) f.Add("no vuelve pasado el margen de salida");
            // Cruzar la puerta ida y vuelta, de a 5 cm: un solo cambio por sentido.
            int cambios = 0; bool o = false;
            for (float x = -2f; x <= 2f; x += 0.05f) { bool n = ReglasDeInteriores.BajoTecho(zona, new Vector3(x, 0, 4), o); if (n != o) cambios++; o = n; }
            for (float x = 2f; x >= -2f; x -= 0.05f) { bool n = ReglasDeInteriores.BajoTecho(zona, new Vector3(x, 0, 4), o); if (n != o) cambios++; o = n; }
            if (cambios != 2) f.Add($"cruzar la puerta ida y vuelta cambia {cambios} veces (2)");
            // Detectado: una pared (nace en el piso) no es techo; una losa sobre la cabeza con la camara arriba si; con la camara abajo no.
            if (ReglasDeInteriores.EsTechoDetectado(0f, 0f, 10f)) f.Add("una pared cuenta como techo");
            if (!ReglasDeInteriores.EsTechoDetectado(3f, 0f, 10f)) f.Add("una losa a 3 m con la camara a 10 m no cuenta");
            if (ReglasDeInteriores.EsTechoDetectado(3f, 0f, 2.6f)) f.Add("una losa a 3 m cuenta con la camara a 2,6 m");
            if (ReglasDeInteriores.Retencion < ReglasDeInteriores.PeriodoDeSondeo * 3f) f.Add("la retencion no cubre tres sondeos");
            return f;
        }

        [Coherencia("COH-INT-02 vista: una pieza pedida por dos motivos vuelve recien con el ultimo y queda exactamente como estaba; no toca colliders")]
        static List<string> InterioresVista()
        {
            var f = new List<string>();
            var a = GameObject.CreatePrimitive(PrimitiveType.Cube); var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                OcultacionDeRenders.SoltarTodo();
                var ra = a.GetComponent<MeshRenderer>(); var rb = b.GetComponent<MeshRenderer>();
                ra.shadowCastingMode = ShadowCastingMode.TwoSided; rb.shadowCastingMode = ShadowCastingMode.Off;
                OcultacionDeRenders.Pedir(ra, OcultacionDeRenders.PorTechoDetectado, true);
                OcultacionDeRenders.Pedir(ra, OcultacionDeRenders.PorPlantaDeMansion, true);
                OcultacionDeRenders.Pedir(rb, OcultacionDeRenders.PorTechoRegistrado, true);
                if (ra.shadowCastingMode != ShadowCastingMode.ShadowsOnly) f.Add("la pieza con sombra no queda en solo-sombra");
                if (!rb.forceRenderingOff || rb.shadowCastingMode != ShadowCastingMode.Off) f.Add("la pieza sin sombra no deja de dibujarse o empieza a dar sombra");
                if (OcultacionDeRenders.SombraOriginal(ra) != ShadowCastingMode.TwoSided) f.Add("no recuerda la sombra original");
                OcultacionDeRenders.Pedir(ra, OcultacionDeRenders.PorTechoDetectado, false);
                if (!OcultacionDeRenders.EstaOculto(ra)) f.Add("vuelve aunque la planta de la mansion la sigue pidiendo");
                OcultacionDeRenders.Pedir(ra, OcultacionDeRenders.PorPlantaDeMansion, false);
                if (OcultacionDeRenders.EstaOculto(ra) || ra.shadowCastingMode != ShadowCastingMode.TwoSided) f.Add("no vuelve a su sombra original");
                OcultacionDeRenders.Soltar(OcultacionDeRenders.PorTechoRegistrado);
                if (rb.forceRenderingOff || OcultacionDeRenders.Ocultos != 0) f.Add("Soltar no devuelve la pieza");
                if (!a.GetComponent<Collider>().enabled || !b.GetComponent<Collider>().enabled || !a.activeSelf) f.Add("toco un collider o apago un objeto");
            }
            finally { OcultacionDeRenders.SoltarTodo(); Object.DestroyImmediate(a); Object.DestroyImmediate(b); }
            return f;
        }

        // Una casa armada a mano: losa con choque, pared, algo apoyado en la losa y un helicoptero (que se mueve) encima.
        [Coherencia("COH-INT-03 controlador: losa y lo que apoya en ella se ocultan con el soldado debajo; la pared y lo que se mueve no; vuelve al salir, al morir y al cambiar de escena")]
        static List<string> InterioresControlador()
        {
            var f = new List<string>();
            var raiz = new GameObject("CasaDePrueba"); raiz.transform.position = new Vector3(700, 0, 700);
            GameObject Caja(string n, Vector3 p, Vector3 t) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; g.transform.SetParent(raiz.transform, false); g.transform.localPosition = p; g.transform.localScale = t; return g; }
            var logica = new Interiores();
            try
            {
                OcultacionDeRenders.SoltarTodo();
                Caja("Piso", new Vector3(0, -0.1f, 0), new Vector3(12, 0.2f, 12));
                var losa = Caja("Losa", new Vector3(0, 3.1f, 0), new Vector3(8, 0.2f, 8)).GetComponent<MeshRenderer>();
                var pared = Caja("Pared", new Vector3(0, 1.5f, -4), new Vector3(8, 3, 0.2f)).GetComponent<MeshRenderer>();
                var tanque = Caja("Tanque", new Vector3(2, 3.7f, 2), new Vector3(1, 1, 1)).GetComponent<MeshRenderer>();
                Object.DestroyImmediate(tanque.GetComponent<Collider>());
                var lejos = Caja("OtraLosa", new Vector3(30, 3.1f, 0), new Vector3(8, 0.2f, 8)).GetComponent<MeshRenderer>();
                var heli = Caja("Helicoptero", new Vector3(0, 9f, 0), new Vector3(3, 1, 3)).GetComponent<MeshRenderer>();
                Physics.SyncTransforms();
                logica.Indexar(raiz.GetComponentsInChildren<MeshRenderer>());
                var pies = raiz.transform.position; var cam = pies + new Vector3(0, 12, -7); var afuera = pies + new Vector3(0, 0, -9);
                int choques = raiz.GetComponentsInChildren<Collider>().Count(c => c.enabled);

                logica.Sondear(pies, true, cam, true, false, 0f);
                if (!OcultacionDeRenders.EstaOculto(losa)) f.Add("la losa no se oculta con el soldado debajo");
                if (!OcultacionDeRenders.EstaOculto(tanque)) f.Add("lo que apoya en la losa queda flotando");
                if (OcultacionDeRenders.EstaOculto(pared)) f.Add("la pared se oculta como si fuera techo");
                if (OcultacionDeRenders.EstaOculto(lejos)) f.Add("se oculta el techo de otra casa");
                // El helicoptero se mueve: a partir de ahi deja de contar y vuelve a verse.
                heli.transform.position += new Vector3(1, 0, 0); Physics.SyncTransforms();
                logica.Sondear(pies, true, cam, true, false, 0.1f);
                logica.Sondear(pies, true, cam, true, false, 0.2f);
                if (OcultacionDeRenders.EstaOculto(heli)) f.Add("algo que se mueve sobre la casa queda oculto");
                // Camara adentro: vuelve tras la retencion.
                var camAdentro = pies + new Vector3(0, 2.4f, -2.6f);
                logica.Sondear(pies, true, camAdentro, true, false, 0.3f);
                if (!OcultacionDeRenders.EstaOculto(losa)) f.Add("la losa parpadea: vuelve antes de la retencion");
                logica.Sondear(pies, true, camAdentro, true, false, 0.3f + ReglasDeInteriores.Retencion + 0.05f);
                if (OcultacionDeRenders.EstaOculto(losa)) f.Add("la losa sigue oculta con la camara adentro");
                // Afuera con la losa entre la camara y el soldado (alero): se oculta por la linea de vista.
                logica.Sondear(pies + new Vector3(0, 0, 4.6f), true, pies + new Vector3(0, 8, -6), true, false, 2f);
                if (!OcultacionDeRenders.EstaOculto(losa)) f.Add("la losa que tapa la linea camara-soldado no se oculta");
                // Salir: todo vuelve.
                logica.Sondear(afuera, true, afuera + new Vector3(0, 12, -7), true, false, 3f);
                logica.Sondear(afuera, true, afuera + new Vector3(0, 12, -7), true, false, 4f);
                if (OcultacionDeRenders.Ocultos != 0) f.Add($"al salir quedan {OcultacionDeRenders.Ocultos} piezas ocultas");
                // Morir o quedarse sin soldado estando adentro.
                logica.Sondear(pies, true, cam, true, false, 5f);
                logica.Sondear(Vector3.zero, false, cam, true, false, 5.1f);
                logica.Sondear(Vector3.zero, false, cam, true, false, 5.2f + ReglasDeInteriores.Retencion);
                if (OcultacionDeRenders.Ocultos != 0) f.Add("sin soldado quedan piezas ocultas");
                // Cambio de escena estando adentro.
                // Lo mismo sin fisica (la mayoria de los techos del juego son decorado sin choque): solo con el indice.
                Object.DestroyImmediate(losa.GetComponent<Collider>()); choques--; Physics.SyncTransforms();
                logica.Sondear(pies, true, cam, true, false, 6f);
                if (!OcultacionDeRenders.EstaOculto(losa) || !OcultacionDeRenders.EstaOculto(tanque)) f.Add("una losa sin collider no se oculta (indice)");
                logica.Sondear(afuera, true, afuera + new Vector3(0, 12, -7), true, false, 6.1f);
                if (!OcultacionDeRenders.EstaOculto(losa)) f.Add("la losa sin collider parpadea al salir");
                logica.Sondear(afuera, true, afuera + new Vector3(0, 12, -7), true, false, 6.9f);
                if (OcultacionDeRenders.Ocultos != 0) f.Add("la losa sin collider no vuelve al salir");
                // Bajo una cubierta ancha que NO se puede quitar (un puente de una sola malla que nace en el piso): lo que hay encima no se toca,
                // porque desaparecerian las barricadas y el puente seguiria tapando (pasaba bajo el puente del nivel 3).
                var puente = Caja("Puente", new Vector3(60, 2f, 0), new Vector3(8, 4, 8));
                Object.DestroyImmediate(puente.GetComponent<Collider>());
                var paso = new GameObject("PasoBajoElPuente"); paso.transform.SetParent(puente.transform, false);
                paso.transform.position = raiz.transform.position + new Vector3(80, 3.1f, 0); paso.transform.localScale = new Vector3(1f, 0.05f, 1f);
                paso.AddComponent<BoxCollider>(); choques++;
                var sacos = Caja("Sacos", new Vector3(80, 3.6f, 0), new Vector3(3, 0.5f, 3)).GetComponent<MeshRenderer>();
                Object.DestroyImmediate(sacos.GetComponent<Collider>());
                Physics.SyncTransforms();
                logica.Indexar(raiz.GetComponentsInChildren<MeshRenderer>());
                var bajoElPuente = pies + new Vector3(80, 0, 0);
                logica.Sondear(bajoElPuente, true, bajoElPuente + new Vector3(0, 12, -7), true, false, 6.95f);
                if (OcultacionDeRenders.Ocultos != 0) f.Add("bajo una cubierta fija se oculta lo que tiene encima (" + OcultacionDeRenders.Ocultos + " piezas)");
                logica.Sondear(pies, true, cam, true, false, 7f);
                if (!OcultacionDeRenders.EstaOculto(losa)) f.Add("despues de rearmar el indice la losa no se oculta");
                logica.Vaciar();
                if (OcultacionDeRenders.Ocultos != 0 || losa.shadowCastingMode != ShadowCastingMode.On || tanque.forceRenderingOff) f.Add("Vaciar (cambio de escena) deja piezas ocultas");
                if (raiz.GetComponentsInChildren<Collider>().Count(c => c.enabled) != choques) f.Add("cambio la cantidad de colliders activos");
            }
            finally { logica.Vaciar(); OcultacionDeRenders.SoltarTodo(); Object.DestroyImmediate(raiz); }
            return f;
        }

        public static readonly string[] EscenasDeSalNegra =
        {
            "Zombis/SC_Zombi_N1", "Zombis/SC_Zombi_N2", "Zombis/SC_Zombi_N3", "Zombis/SC_Zombi_N4", "Zombis/SC_Zombi_N5", "Zombis/SC_Zombi_N6", "Zombis/SC_Zombi_N7",
            "Zombis/SC_ZombiOlas_Estacion", "Zombis/SC_ZombiOlas_Playa", "Zombis/SC_ZombiOlas_Represa"
        };

        // La captura del pedido: la Casa de los Arce (capitulo 1) vista desde arriba con el soldado adentro.
        [Coherencia("COH-INT-04 Sal Negra y olas: cada techo registrado se oculta (con lo que tiene encima) con el soldado adentro, vuelve al salir y no cambia ningun collider")]
        static List<string> InterioresSalNegra()
        {
            var f = new List<string>();
            int total = 0;
            foreach (var nombre in EscenasDeSalNegra)
            {
                InventarioDeInteriores.Abrir("Assets/_Project/Scenes/" + nombre + ".unity");
                var logica = new Interiores();
                try
                {
                    logica.Indexar(Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude));
                    int choques = Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude).Count(c => c.enabled);
                    var chapas = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude).Where(VestuarioZombi.EsChapaDeTecho).ToList();
                    foreach (var chapa in chapas)
                        if (chapa.GetComponent<TechoOcultable>() == null) f.Add($"{nombre}: la chapa {chapa.name} en {chapa.bounds.center} no quedo registrada");
                    foreach (var t in TechoOcultable.Todos.ToArray())
                    {
                        if (!t.ConZona) continue;
                        total++;
                        var z = t.Zona; var pies = new Vector3(z.center.x, z.max.y - 3.2f, z.center.z); var cam = InventarioDeInteriores.CamaraSobre(pies, 3.2f);
                        string donde = $"{nombre} {t.name} ({z.center.x:0}, {z.center.z:0})";
                        logica.Sondear(pies, true, cam, true, false, 0f);
                        if (!t.Oculto) { f.Add(donde + ": no se oculta con el soldado adentro"); continue; }
                        foreach (var r in t.Piezas) if (r != null && !OcultacionDeRenders.EstaOculto(r)) f.Add($"{donde}: la pieza {r.name} se sigue dibujando");
                        // Nada del decorado que queda a la vista puede estar sobre esta chapa (quedaria flotando).
                        logica.Sondear(pies, true, pies + Vector3.up * 1.6f, true, false, 1f);
                        if (t.Oculto) f.Add(donde + ": sigue oculto en primera persona");
                        logica.Sondear(pies, true, cam, true, false, 2f);
                        var fuera = new Vector3(z.min.x - 3f, pies.y, z.center.z);
                        logica.Sondear(fuera, true, InventarioDeInteriores.CamaraSobre(fuera, 3.2f), true, false, 3f);
                        if (t.Oculto) f.Add(donde + ": sigue oculto con el soldado afuera");
                        logica.Sondear(Vector3.zero, false, cam, true, false, 4f);
                        if (OcultacionDeRenders.Ocultos != 0) { f.Add($"{donde}: quedan {OcultacionDeRenders.Ocultos} piezas ocultas"); logica.Vaciar(); }
                    }
                    if (Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude).Count(c => c.enabled) != choques) f.Add(nombre + ": cambio la cantidad de colliders activos");
                }
                finally { logica.Vaciar(); InventarioDeInteriores.Cerrar(); }
            }
            if (total < 8) f.Add($"solo {total} techos registrados entre todos los capitulos (se esperan al menos 8: el capitulo 1 tiene 6)");
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            return f;
        }

        // Excepciones aceptadas del barrido general, con su motivo (escena, pieza). Vacio = ninguna.
        static readonly Dictionary<string, string> InterioresSinResolver = new Dictionary<string, string>();

        [Coherencia("COH-INT-05 todas las escenas de la build: todo techo sobre un lugar donde se puede estar parado se oculta con el soldado debajo y vuelve al salir")]
        static List<string> InterioresTodasLasEscenas()
        {
            var f = new List<string>();
            foreach (var ruta in InventarioDeInteriores.EscenasDeLaBuild())
                foreach (var l in InventarioDeInteriores.Revisar(ruta))
                {
                    if (l.Falla != null) f.Add($"{l.Escena}/{l.Grupo}/{l.Nombre}: {l.Falla.Trim()}");
                    if (l.Como == "NO SE OCULTA" && !InterioresSinResolver.ContainsKey(l.Escena + "/" + l.Nombre))
                        f.Add($"{l.Escena}/{l.Grupo}/{l.Nombre} (a {l.Altura:0.0} m sobre {l.Pies}, {(l.ConChoque ? "con" : "sin")} choque) no se oculta");
                }
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            return f.Count > 40 ? f.Take(40).Append($"... y {f.Count - 40} mas").ToList() : f;
        }
    }
}
