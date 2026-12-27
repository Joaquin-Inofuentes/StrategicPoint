using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-ZOM-80 la salmuera tapa el centro, deja claras las franjas del HUD y dice que pasa")]
        static string ZombisSalmuera()
        {
            if (Salmuera.Alfa(0.5f) < 0.9f) return "el centro se ve: " + Salmuera.Alfa(0.5f);
            foreach (float v in new[] { 0.02f, 0.08f, 0.93f, 0.98f })
                if (Salmuera.Alfa(v) > 0.2f) return $"tapa el HUD en v={v}: {Salmuera.Alfa(v)}";
            var raiz = new GameObject("raiz", typeof(RectTransform), typeof(Canvas));
            try
            {
                var s = new Salmuera(raiz.transform);
                s.Poner(4.2f);
                var t = raiz.GetComponentInChildren<Text>();
                if (t == null || !t.enabled || !t.text.Contains("SALMUERA") || !t.text.Contains("5 s") || !t.text.Contains("[V]")) return "aviso: " + (t != null ? t.text : "sin texto");
                s.Poner(0f);
                return t.enabled ? "el aviso quedo puesto" : null;
            }
            finally { Object.DestroyImmediate(raiz); }
        }

        [Coherencia("COH-ZOM-81 manteniendo empujar la ceguera dura un tercio")]
        static string ZombisLimpiarse()
        {
            try
            {
                Sesion.Reiniciar();
                float Cuanto(bool limpia)
                {
                    Sesion.Actual.EnviarComando(0, new ComandoDeJugador { Empujar = limpia });
                    float queda = InfectadoOdre.SegundosCegado, t = 0f;
                    while (queda > 0f && t < 20f) { queda = Salmuera.Secar(queda, 0.05f, 0); t += 0.05f; }
                    return t;
                }
                float sin = Cuanto(false), con = Cuanto(true);
                Debug.Log($"[Zombis] ceguera: {sin:0.00} s sin limpiarse, {con:0.00} s limpiandose");
                return Mathf.Abs(sin - InfectadoOdre.SegundosCegado) < 0.1f && Mathf.Abs(con - InfectadoOdre.SegundosCegado / Salmuera.AceleraAlLimpiarse) < 0.1f ? null : $"sin {sin} con {con}";
            }
            finally { Sesion.Reiniciar(); }
        }

        [Coherencia("COH-ZOM-82 marcadores: caido fuera de la vista al borde de su lado, especial con direccion y distancia")]
        static string ZombisMarcadores()
        {
            var camara = new GameObject("camara").AddComponent<Camera>();
            camara.fieldOfView = 75f; camara.aspect = 16f / 9f;
            var raiz = new GameObject("raiz", typeof(RectTransform), typeof(Canvas));
            var equipo = new List<SupervivienteZombi>();
            var especiales = new List<Infectado>();
            try
            {
                var c = camara.transform;
                foreach (var (mundo, rumbo) in new[] { (new Vector3(0, 0, 8), "DELANTE"), (new Vector3(8, 0, 0), "A LA DERECHA"), (new Vector3(-8, 0, 0), "A LA IZQUIERDA"), (new Vector3(0, 0, -8), "DETRAS") })
                    if (MarcadoresZombi.Rumbo(c, mundo) != rumbo) return $"rumbo de {mundo}: {MarcadoresZombi.Rumbo(c, mundo)}";
                var p = MarcadoresZombi.Proyectar(c, 75f, 16f / 9f, new Vector3(0f, 0f, 10f), out bool fuera);
                if (fuera || Vector2.Distance(p, new Vector2(0.5f, 0.5f)) > 0.01f) return "al frente: " + p;
                p = MarcadoresZombi.Proyectar(c, 75f, 16f / 9f, new Vector3(30f, 0f, 2f), out fuera);
                if (!fuera || p.x < 0.89f) return "a la derecha: " + p;
                p = MarcadoresZombi.Proyectar(c, 75f, 16f / 9f, new Vector3(-3f, 0f, -5f), out fuera);
                if (!fuera || p.x > 0.11f) return "atras a la izquierda: " + p;

                for (int i = 0; i < 2; i++)
                {
                    var go = new GameObject("s" + i);
                    go.AddComponent<CharacterController>();
                    var s = go.AddComponent<SupervivienteZombi>();
                    s.Jugador = i; s.Nombre = NivelZombi.Nombres[i]; s.SeLevantaSolo = false; s.Preparar();
                    equipo.Add(s);
                }
                equipo[1].Teletransportar(new Vector3(9f, 0f, 1f));
                var m = new MarcadoresZombi(raiz.transform);
                m.Refrescar(camara, equipo, equipo[0], especiales);
                if (m.Visibles != 0) return "marco a uno en pie";
                Sesion.Reiniciar();
                equipo[1].Salud.TakeDamage(1000, -1);
                equipo[1].Paso(0.1f);
                var odre = Infectado.Crear<InfectadoOdre>(null, 1, "Odre");
                odre.Aparecer(new Vector3(0f, 0f, -12f));
                especiales.Add(odre);
                m.Refrescar(camara, equipo, equipo[0], especiales);
                if (m.Visibles != 2) return "marcas: " + m.Visibles;
                if (!m.TextoDe(0).Contains("TANO CAIDO") || !m.TextoDe(0).Contains("9 m")) return "caido: " + m.TextoDe(0);
                if (!m.TextoDe(1).Contains("ODRE DETRAS") || !m.TextoDe(1).Contains("12 m")) return "especial: " + m.TextoDe(1);
                odre.transform.position = new Vector3(0f, 0f, 12f);
                m.Refrescar(camara, equipo, equipo[0], especiales);
                if (m.Visibles != 1) return "aviso de un especial que se ve";
                odre.transform.position = new Vector3(0f, 0f, -40f);
                m.Refrescar(camara, equipo, equipo[0], especiales);
                return m.Visibles == 1 ? null : "aviso de un especial lejano";
            }
            finally
            {
                foreach (var e in especiales) Object.DestroyImmediate(e.gameObject);
                foreach (var s in equipo) Object.DestroyImmediate(s.gameObject);
                Object.DestroyImmediate(raiz); Object.DestroyImmediate(camara.gameObject);
                Infectado.Vivos.Clear(); Sesion.Reiniciar();
            }
        }

        [Coherencia("COH-ZOM-83 un objetivo de dos lineas no pasa del borde y la pista queda debajo")]
        static string ZombisObjetivo()
        {
            var camara = new GameObject("camara").AddComponent<Camera>();
            var hud = HudZombi.Crear(camara);
            try
            {
                hud.PonerObjetivo("EL MOJÓN: abran un hidrante cuando lo tengan cerca y disparen mientras está mojado (El Mojón 100% · seco: mójenlo, y no dejen que los arrincone contra la sala de bombas)", "PISTA · prueba");
                Canvas.ForceUpdateCanvases();
                Text objetivo = null, pista = null;
                foreach (var t in hud.GetComponentsInChildren<Text>(true)) { if (t.text.StartsWith("EL MOJÓN")) objetivo = t; if (t.text.StartsWith("PISTA")) pista = t; }
                float alto = objetivo.preferredHeight;
                float arriba = objetivo.rectTransform.anchoredPosition.y, abajoDelObjetivo = arriba - alto, arribaDeLaPista = pista.rectTransform.anchoredPosition.y;
                if (alto < 40f) return "no llego a dos lineas: " + alto;
                if (objetivo.rectTransform.pivot.y != 1f || arriba > -12f) return "sin margen arriba: " + arriba;
                return arribaDeLaPista <= abajoDelObjetivo ? null : $"la pista pisa el objetivo: {arribaDeLaPista} > {abajoDelObjetivo}";
            }
            finally { Object.DestroyImmediate(hud.gameObject); Object.DestroyImmediate(camara.gameObject); }
        }

        [Coherencia("COH-ZOM-84 de cerca los carteles se achican y los altos bajan a la vista; de lejos no cambian")]
        static string ZombisCarteles() =>
            VestuarioZombi.AlturaDeCartel(3.1f, 1.65f, 10f) == 3.1f && VestuarioZombi.AlturaDeCartel(1.5f, 1.65f, 1f) == 1.5f && Mathf.Abs(VestuarioZombi.AlturaDeCartel(3.1f, 1.65f, 1.3f) - 2.196f) < 0.01f
            && VestuarioZombi.EscalaDeCartel(10f) == 1f && VestuarioZombi.EscalaDeCartel(0.5f) == VestuarioZombi.CartelMinimo && Mathf.Abs(VestuarioZombi.EscalaDeCartel(1.4f) - 0.5f) < 0.01f
                ? null : "escala de cartel";

        [Coherencia("COH-ZOM-87 un bot herido que carga algo no se frena para curarse (no puede)")]
        static string ZombisCargarHerido() => EnCapitulo(6, (juego, n) =>
        {
            n.Automatico = true;
            n.Empezar();
            n.ForzarPuzle(); n.ForzarPuzle();   // del refugio a la bateria
            var c = (NivelCuenca)n;
            c.Director.Activo = false; c.Horda.RetirarTodos(); Infectado.Vivos.Clear();
            var a = n.Supervivientes[0]; var b = n.Supervivientes[1];
            a.Teletransportar(c.Bateria.position + Vector3.back + Vector3.up); b.Teletransportar(c.Bateria.position + Vector3.forward + Vector3.up);
            c.Carga.Tomar(a); c.Carga.Tomar(b);
            if (c.Carga.Portadores != 2) return "no la tomaron los dos";
            a.DarBotiquin(); a.Salud.TakeDamage(70, -1);
            var antes = a.transform.position;
            for (int i = 0; i < 40; i++) n.Paso(0.05f);
            float anduvo = Vector3.Distance(a.transform.position, antes);
            return anduvo > 1f ? null : "el que carga herido no camina: " + anduvo;
        });

        [Coherencia("COH-ZOM-85 un compañero encima de la camara no se dibuja y vuelve al apartarse")]
        static string ZombisCompaneroEncima()
        {
            var go = new GameObject("s");
            try
            {
                go.AddComponent<CharacterController>();
                var s = go.AddComponent<SupervivienteZombi>();
                s.Preparar();
                var c = go.AddComponent<CuerpoDeSuperviviente>();
                c.Armar(s, 1);
                bool Se() { foreach (var r in go.GetComponentsInChildren<Renderer>(true)) if (r.enabled) return true; return false; }
                c.DejarVer(go.transform.position + new Vector3(0f, 0.6f, 0.7f));
                if (Se() || c.Visible) return "a 0,7 m se sigue dibujando";
                c.DejarVer(go.transform.position + new Vector3(0f, 0.6f, 1.08f));
                if (Se()) return "parpadea en el borde";
                c.DejarVer(go.transform.position + new Vector3(0f, 0.6f, 2f));
                return Se() && c.Visible ? null : "no volvio a dibujarse";
            }
            finally { Object.DestroyImmediate(go); Sesion.Reiniciar(); }
        }

        [Coherencia("COH-ZOM-86 con el mensaje grande no quedan cartel ni aviso encima")]
        static string ZombisUnMensaje()
        {
            var camara = new GameObject("camara").AddComponent<Camera>();
            var hud = HudZombi.Crear(camara);
            try
            {
                hud.Cartel("prueba");
                Text cartel = null;
                foreach (var t in hud.GetComponentsInChildren<Text>(true)) if (t.text == "prueba") cartel = t;
                hud.Grande("EL GRUPO CAYO");
                if (cartel.enabled) return "el cartel sigue debajo del mensaje grande";
                hud.Grande("");
                return cartel.enabled ? null : "el cartel no volvio";
            }
            finally { Object.DestroyImmediate(hud.gameObject); Object.DestroyImmediate(camara.gameObject); }
        }
    }
}
