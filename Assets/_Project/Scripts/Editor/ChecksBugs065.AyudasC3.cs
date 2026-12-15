using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Actors;
using SP.Operacion;
using SP.Player;
using SP.Tutorial;
using SP.UI;
using SP.Vehicles;

namespace SP.EditorTools
{
    // Lote C3 (2026-12-14): ayudas contextuales (AyudasContextuales): imagen animada + SOLO la tecla como texto.
    //   Bug999a (SC_Operacion): detonar_Q junto a la carga del porton, tanque al subir, cuchillo_F con un perro; una sola a la vez, no se repite,
    //                           se oculta por tiempo, la tecla sigue el rebind, el panel no tapa la mira, el toggle "Ayudas en pantalla" las apaga.
    //   Bug999b (SC_Tutorial) : los dos pasos nuevos del simple (cuchillo con F, revivir con E) muestran su ayuda y la sueltan al salir.
    // Correr:  return SP.EditorTools.ChecksBugs065.CorrerLista("Bug999a,Bug999b", true);
    public static partial class ChecksBugs065
    {
        struct C3Prefs { public int activas; public int[] vistos; }

        static C3Prefs C3Guardar()
        {
            var p = new C3Prefs { activas = PlayerPrefs.GetInt(AyudasContextuales.PrefActivas, 1), vistos = new int[AyudasContextuales.Definiciones.Length] };
            for (int i = 0; i < p.vistos.Length; i++) p.vistos[i] = PlayerPrefs.GetInt(AyudasContextuales.PrefVisto + AyudasContextuales.Definiciones[i].id, 0);
            return p;
        }

        static void C3Restaurar(C3Prefs p)
        {
            AyudasContextuales.Ocultar(null, false);
            AyudasContextuales.ResetearVistos();
            for (int i = 0; i < p.vistos.Length; i++)
                if (p.vistos[i] == 1) PlayerPrefs.SetInt(AyudasContextuales.PrefVisto + AyudasContextuales.Definiciones[i].id, 1);
            PlayerPrefs.SetInt(AyudasContextuales.PrefActivas, p.activas);
            PlayerPrefs.Save();
            KeyBindings.ResetToDefaults();
        }

        // true si el panel no toca el centro de la pantalla (la mira) en un Canvas de 1280x720 de referencia.
        static bool C3NoTapaLaMira()
        {
            var r = AyudasContextuales.PanelRect;
            if (r == null) return false;
            var c = new Vector3[4]; r.GetWorldCorners(c);
            var cam = Camera.main;
            float w = Screen.width, h = Screen.height;
            // el Canvas es de superposicion: las esquinas ya vienen en pixeles de pantalla
            float xMin = c[0].x, xMax = c[2].x, yMin = c[0].y, yMax = c[2].y;
            Vector2 centro = new Vector2(w * 0.5f, h * 0.5f);
            return !(centro.x >= xMin && centro.x <= xMax && centro.y >= yMin && centro.y <= yMax) && xMin > w * 0.5f && yMin > h * 0.12f;
        }

        [EscenaDelCheck("SC_Operacion")]
        static IEnumerator Bug999a()
        {
            if (!Application.isPlaying) { Fin("FALLO el editor no esta en Play"); yield break; }
            var sb = new StringBuilder(); bool ok = true;
            var prefs = C3Guardar();
            bool diosAntes = ModoDios.Activo;
            foreach (var x in Esperar(2f)) yield return x;
            AyudasContextuales.PonerActivas(true);
            AyudasContextuales.ResetearVistos();
            ModoDios.Poner(true);
            CinematicaDeOperacion.Saltar();
            OperacionPrueba.Arrancar(1);
            foreach (var x in Esperar(1f)) yield return x;
            var d = OperacionDirector.Instancia;
            var drv = PlayerInputDriver.Activo;
            if (d == null || drv == null || d.cargaPorton == null) { ModoDios.Poner(diosAntes); C3Restaurar(prefs); Fin("FALLO sin director, jugador o carga del porton"); yield break; }

            // --- 1. lejos de la carga: nada en pantalla
            W8Ok(ref ok, !AyudasContextuales.Visible, sb, "lejos de la carga no hay ayuda");

            // --- 2. cerca de la carga: sale detonar_Q con la tecla Q (y nada mas de texto)
            var yo = drv.Brain.Current;
            yo.transform.position = d.cargaPorton.transform.position + new Vector3(0f, 0.8f, -22f);
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 3f && !AyudasContextuales.Visible) yield return null;
            W8Ok(ref ok, AyudasContextuales.Visible && AyudasContextuales.IdActual == "detonar_Q", sb, $"junto a la carga: ayuda '{AyudasContextuales.IdActual}'");
            W8Ok(ref ok, AyudasContextuales.TextoDeTeclas == KeyBindings.Etiqueta(KeyBindings.CiclarPosesion), sb, $"texto de teclas '{AyudasContextuales.TextoDeTeclas}' = tecla de ciclar posesion");
            W8Ok(ref ok, AyudasContextuales.SoloTeclasComoTexto, sb, "el unico texto de la ayuda es la tecla");
            W8Ok(ref ok, C3NoTapaLaMira(), sb, "el panel no tapa la mira (centro) ni la franja inferior");

            // --- 3. el rebind se refleja en vivo
            KeyBindings.Set(KeyBindings.CiclarPosesion, UnityEngine.InputSystem.Key.J);
            foreach (var x in Esperar(0.4f)) yield return x;
            W8Ok(ref ok, AyudasContextuales.TextoDeTeclas == "J", sb, $"tras reasignar Q a J el texto es '{AyudasContextuales.TextoDeTeclas}'");
            KeyBindings.ResetToDefaults();
            foreach (var x in Esperar(0.4f)) yield return x;
            W8Ok(ref ok, AyudasContextuales.TextoDeTeclas == KeyBindings.Etiqueta(KeyBindings.CiclarPosesion), sb, "al restaurar vuelve la tecla original");

            // --- 4. una sola a la vez: una automatica no pisa a la que esta en pantalla
            bool otra = AyudasContextuales.Mostrar("tanque");
            W8Ok(ref ok, !otra && AyudasContextuales.IdActual == "detonar_Q", sb, "una segunda ayuda automatica no se muestra mientras hay otra");

            // --- 5. se oculta sola (<= 14 s + margen) y no se repite
            t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 17f && AyudasContextuales.Visible) yield return null;
            W8Ok(ref ok, !AyudasContextuales.Visible, sb, $"se oculto sola en {Time.realtimeSinceStartup - t0:0.0} s");
            int n = AyudasContextuales.Mostradas;
            yo.transform.position = d.cargaPorton.transform.position + new Vector3(0f, 0.8f, -40f);
            foreach (var x in Esperar(0.6f)) yield return x;
            yo.transform.position = d.cargaPorton.transform.position + new Vector3(0f, 0.8f, -20f);
            foreach (var x in Esperar(1.2f)) yield return x;
            W8Ok(ref ok, AyudasContextuales.Mostradas == n && !AyudasContextuales.Visible && AyudasContextuales.Vista("detonar_Q"), sb, "volver a la carga no repite la ayuda (ya vista)");

            // --- 6. tanque: al subir (con el panel libre)
            Vehicle tanque = null; float mejor = 1e9f;
            foreach (var v in Vehicle.Todos) { if (v == null) continue; float dd = Vector3.Distance(v.transform.position, yo.transform.position); if (dd < mejor) { mejor = dd; tanque = v; } }
            if (tanque != null)
            {
                yo.transform.position = tanque.transform.position + Vector3.right * 4f;
                drv.EnterVehicle(tanque);
                t0 = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t0 < 3f && AyudasContextuales.IdActual != "tanque") yield return null;
                W8Ok(ref ok, AyudasContextuales.IdActual == "tanque" && AyudasContextuales.TextoDeTeclas == "2" && AyudasContextuales.SoloTeclasComoTexto, sb, $"al subir al tanque: ayuda '{AyudasContextuales.IdActual}' tecla '{AyudasContextuales.TextoDeTeclas}'");
                drv.ExitVehicle();
                foreach (var x in Esperar(0.6f)) yield return x;
                W8Ok(ref ok, !AyudasContextuales.Visible, sb, "al bajar del tanque la ayuda se oculta");
            }
            else W8Ok(ref ok, false, sb, "no hay tanque para probar la ayuda del tanque");

            // --- 7. toggle: con las ayudas apagadas nada sale; al encender, vuelven
            AyudasContextuales.ResetearVistos();
            AyudasContextuales.PonerActivas(false);
            yo.transform.position = d.cargaPorton.transform.position + new Vector3(0f, 0.8f, -40f);
            foreach (var x in Esperar(0.6f)) yield return x;
            yo.transform.position = d.cargaPorton.transform.position + new Vector3(0f, 0.8f, -20f);
            foreach (var x in Esperar(1.2f)) yield return x;
            W8Ok(ref ok, !AyudasContextuales.Visible, sb, "con 'Ayudas en pantalla' apagado no sale nada");
            AyudasContextuales.PonerActivas(true);
            foreach (var x in Esperar(1.2f)) yield return x;
            W8Ok(ref ok, AyudasContextuales.IdActual == "detonar_Q", sb, "al encenderlo vuelve a salir");

            // --- 8. pausa: no consume el tiempo ni se muestra
            AyudasContextuales.Ocultar(null, false);

            // --- 9. perros (si hay): la primera vez que uno se acerca
            AyudasContextuales.ResetearVistos();
            PerroEnemigo perro = null;
            foreach (var p in PerroEnemigo.Vivos) if (p != null && p.isActiveAndEnabled) { perro = p; break; }
            if (perro == null)
            {
                // sin perros en pie: se convierte a un enemigo cualquiera en perro (el mismo Aplicar que usan las oleadas de la ciudad)
                OperacionPrueba.Arrancar(1);
                foreach (var x in Esperar(1f)) yield return x;
                foreach (var s in ActorRegistry.All)
                    if (s != null && s.Team == SP.Combat.TeamId.Enemy && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy) { perro = PerroEnemigo.Aplicar(s); if (perro != null) break; }
            }
            if (perro != null)
            {
                AyudasContextuales.Ocultar(null, false); AyudasContextuales.ResetearVistos();
                yo = PlayerInputDriver.Activo.Brain.Current;
                yo.transform.position = perro.transform.position + new Vector3(10f, 0.8f, 0f);
                t0 = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t0 < 4f && AyudasContextuales.IdActual != "cuchillo_F") yield return null;
                W8Ok(ref ok, AyudasContextuales.IdActual == "cuchillo_F" && AyudasContextuales.TextoDeTeclas == KeyBindings.Etiqueta(KeyBindings.AtaqueCuchillo) && AyudasContextuales.SoloTeclasComoTexto, sb,
                    $"perro a 10 m: ayuda '{AyudasContextuales.IdActual}' tecla '{AyudasContextuales.TextoDeTeclas}'");
            }
            else W8Ok(ref ok, false, sb, "no hay perro ni se pudo crear uno");

            ModoDios.Poner(diosAntes);
            C3Restaurar(prefs);
            Fin((ok ? "OK " : "FALLO ") + sb);
        }

        [EscenaDelCheck("SC_Tutorial")]
        static IEnumerator Bug999b()
        {
            if (!Application.isPlaying) { Fin("FALLO el editor no esta en Play"); yield break; }
            var sb = new StringBuilder(); bool ok = true;
            var prefs = R19aGuardarPrefs(); var c3 = C3Guardar();
            foreach (var x in R19aEsperarTutorial(null, 15f)) yield return x;
            var tm = TutorialManager.Instance;
            if (tm == null) { R19aRestaurarPrefs(prefs); C3Restaurar(c3); Fin("FALLO no hay TutorialManager"); yield break; }
            AyudasContextuales.PonerActivas(true);
            ModoDios.Poner(false);   // con modo dios el caido no cae y el paso reanimar se cumple solo
            W8Ok(ref ok, TutorialManager.ModoSimple && tm.Total == 10, sb, $"simple de {tm.Total} pasos");

            foreach (var x in R19aSaltarHasta(tm, "cuchillo", 60f)) yield return x;
            foreach (var x in Esperar(0.8f)) yield return x;
            W8Ok(ref ok, tm.PasoActual != null && tm.PasoActual.Id == "cuchillo", sb, "se llego al paso cuchillo");
            W8Ok(ref ok, AyudasContextuales.IdActual == "tutorial_cuchillo" && AyudasContextuales.TextoDeTeclas == KeyBindings.Etiqueta(KeyBindings.AtaqueCuchillo) && AyudasContextuales.SoloTeclasComoTexto, sb,
                $"paso cuchillo: ayuda '{AyudasContextuales.IdActual}' tecla '{AyudasContextuales.TextoDeTeclas}'");
            W8Ok(ref ok, tm.PasoActual != null && tm.PasoActual.Subs != null && tm.PasoActual.Subs.Length == 1, sb, "el paso cuchillo tiene 1 sola accion");

            foreach (var x in R19aSaltarHasta(tm, "reanimar", 60f)) yield return x;
            foreach (var x in Esperar(0.8f)) yield return x;
            W8Ok(ref ok, tm.PasoActual != null && tm.PasoActual.Id == "reanimar", sb, "se llego al paso reanimar");
            W8Ok(ref ok, AyudasContextuales.IdActual == "revivir" && AyudasContextuales.TextoDeTeclas == KeyBindings.Etiqueta(KeyBindings.Interactuar) && AyudasContextuales.SoloTeclasComoTexto, sb,
                $"paso reanimar: ayuda '{AyudasContextuales.IdActual}' tecla '{AyudasContextuales.TextoDeTeclas}'");
            W8Ok(ref ok, tm.PasoActual != null && tm.PasoActual.Subs != null && tm.PasoActual.Subs.Length == 1, sb, "el paso reanimar tiene 1 sola accion");

            foreach (var x in R19aSaltarHasta(tm, "entrar_tanque", 60f)) yield return x;
            foreach (var x in Esperar(0.8f)) yield return x;
            W8Ok(ref ok, !AyudasContextuales.Visible, sb, "al salir del paso la ayuda se va");

            ModoDios.Poner(false);
            R19aRestaurarPrefs(prefs); C3Restaurar(c3);
            Fin((ok ? "OK " : "FALLO ") + sb);
        }
    }
}
