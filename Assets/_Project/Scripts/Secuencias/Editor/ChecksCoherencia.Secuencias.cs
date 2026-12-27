using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Secuencias;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        const float DtSec = 1f / 30f;

        static string ConMision<T>(System.Func<T, string> prueba) where T : Secuencia
        {
            var go = new GameObject("Mision");
            string clave = null;
            int antes = 0;
            try
            {
                var s = go.AddComponent<T>();
                clave = "sp_secuencia_" + s.Id;
                antes = PlayerPrefs.GetInt(clave, 0);
                s.Automatico = true;
                s.Armar();
                return prueba(s);
            }
            finally
            {
                Object.DestroyImmediate(go);
                if (clave != null) { if (antes == 0) PlayerPrefs.DeleteKey(clave); else PlayerPrefs.SetInt(clave, antes); PlayerPrefs.Save(); }
            }
        }

        static void Volar(Secuencia s, System.Func<bool> hasta, bool piloto, float tope = 400f)
        {
            for (float t = 0f; t < tope && !hasta(); t += DtSec)
            {
                var c = new Control();
                if (piloto) s.Pilotar(ref c);
                s.Paso(c, DtSec);
            }
        }

        static string Completa<T>(int bajasMinimas) where T : Secuencia => ConMision<T>(s =>
        {
            s.EmpezarConIntro();
            Volar(s, () => s.Fase == FaseDeSecuencia.Jugando, false, 60f);
            if (s.Fase != FaseDeSecuencia.Jugando) return "la cinematica de entrada no termina";
            Volar(s, () => s.Fase == FaseDeSecuencia.Completada || s.Caidas >= 5, true);
            string resumen = $"tiempo={s.Tiempo:0}s bajas={s.Bajas} caidas={s.Caidas} dano={s.DanoRecibido:0} avance={s.Avance:0} escolta={s.Escoltado:0}";
            Debug.Log("[Secuencias] " + s.Id + " " + resumen);
            if (s.Fase != FaseDeSecuencia.Completada) return "el piloto no la termina: " + resumen;
            if (s.Caidas > 1) return "demasiado dura para el piloto: " + resumen;
            if (s.PuntoActual != s.PuntosDeControl.Length) return "no paso los puntos de control";
            if (s.Bajas < bajasMinimas) return "casi no hay combate: " + resumen;
            if (s.Tiempo < 60f || s.Tiempo > 240f) return "duracion fuera de rango: " + resumen;
            return null;
        });

        [Coherencia("COH-SEC-01 moto: el piloto automatico la termina con cinematicas y puntos de control")]
        static string SecuenciaMoto() => Completa<MisionMoto>(12);

        [Coherencia("COH-SEC-02 lancha: el piloto automatico la termina y hunde la barcaza")]
        static string SecuenciaLancha() => Completa<MisionLancha>(10);

        [Coherencia("COH-SEC-03 artillero: el piloto automatico la termina y salva el convoy")]
        static string SecuenciaArtillero() => Completa<MisionArtillero>(20);

        static string Castiga<T>() where T : Secuencia => ConMision<T>(s =>
        {
            Volar(s, () => s.Caidas > 0 || s.Fase == FaseDeSecuencia.Final, false, 250f);
            return s.Caidas > 0 ? null : $"sin tocar nada no se pierde (vida {s.Vida:0}, avance {s.Avance:0})";
        });

        [Coherencia("COH-SEC-04 sin jugar (ni esquivar ni tirar) las tres se pierden")]
        static List<string> SecuenciasCastigan() =>
            new[] { Castiga<MisionMoto>(), Castiga<MisionLancha>(), Castiga<MisionArtillero>() }.Where(x => x != null).ToList();

        static string Reintenta<T>() where T : Secuencia => ConMision<T>(s =>
        {
            float punto = s.PuntosDeControl[0];
            Volar(s, () => s.Avance >= punto + 120f, true, 120f);
            if (s.PuntoActual < 1) return s.Id + ": no llega al primer punto";
            s.Herir(1000f);
            Volar(s, () => s.Fase == FaseDeSecuencia.Caido, false, 1f);
            if (s.Fase != FaseDeSecuencia.Caido) return s.Id + ": no cae";
            Volar(s, () => s.Fase == FaseDeSecuencia.Jugando, false, 6f);
            if (s.Vida < 99f || Mathf.Abs(s.Avance - punto) > 1f) return $"{s.Id}: no vuelve al punto (vida {s.Vida:0}, avance {s.Avance:0})";
            if (s.Blancos.Any(b => b.Vivo && b.Tipo != "mina")) return s.Id + ": quedan enemigos viejos";
            Volar(s, () => s.Fase == FaseDeSecuencia.Completada || s.Caidas >= 5, true);
            return s.Fase == FaseDeSecuencia.Completada ? null : s.Id + ": tras reintentar no se puede terminar";
        });

        [Coherencia("COH-SEC-05 al caer se vuelve al punto de control y se puede terminar")]
        static List<string> SecuenciasReintentan() =>
            new[] { Reintenta<MisionMoto>(), Reintenta<MisionLancha>(), Reintenta<MisionArtillero>() }.Where(x => x != null).ToList();

        [Coherencia("COH-SEC-06 escenas en la build y boton con las tres misiones en el menu")]
        static List<string> SecuenciasEnElMenu()
        {
            var fallas = new List<string>();
            for (int i = 0; i < Catalogo.Escenas.Length; i++)
                if (!File.Exists(BuilderSecuencias.Ruta(i)) || !EditorBuildSettings.scenes.Any(e => e.enabled && e.path == BuilderSecuencias.Ruta(i))) fallas.Add("falta la escena " + Catalogo.Escenas[i]);
            var lienzo = new GameObject("Lienzo", typeof(RectTransform));
            var modelo = new GameObject("PlayButton", typeof(RectTransform), typeof(Image), typeof(Button)).GetComponent<Button>();
            modelo.transform.SetParent(lienzo.transform, false);
            ((RectTransform)modelo.transform).sizeDelta = new Vector2(300f, 58f);
            var boton = MenuDeSecuencias.Agregar(lienzo.transform, modelo);
            var panel = MenuDeSecuencias.Abrir(lienzo.transform, boton);
            foreach (var escena in Catalogo.Escenas) if (panel.transform.Find(escena) == null) fallas.Add("sin boton " + escena);
            Object.DestroyImmediate(lienzo);
            return fallas;
        }
    }
}
