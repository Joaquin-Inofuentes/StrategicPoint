using System;
using System.Collections;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Player;
using static SP.EditorTools.DedosDePrueba;
using static SP.EditorTools.CorredorDePrueba;

namespace SP.EditorTools
{
    // Fase 6: unos 30 segundos de juego por modo solo con toques (mover, mirar, disparar y la accion del modo) y la tabla de lo que anduvo.
    //   XVFB=1 Tools/Linux/unity_cola.sh modosjugados -executeMethod SP.EditorTools.JugarModosTactil.Correr   (SIN -quit)
    public static class JugarModosTactil
    {
        static readonly string[] Escenas =
        {
            "SC_Gameplay", "SC_Operacion", "SC_Dominio", "Estandarte/SC_Bandera_Rio", "Moba/SC_Moba", "Secuencias/Secuencia_Moto",
            "Secuencias/Secuencia_Lancha", "Secuencias/Secuencia_Artillero", "Zombis/SC_Zombi_N1", "Zombis/SC_ZombiOlas_Playa",
            "Zombis/SC_Zombi_Desfile", "Galerias/SC_Galeria",
        };

        public static void Correr() => Lanzar("Assets/_Project/Scenes/" + Escenas[0] + ".unity", typeof(JugarModosTactil).FullName, nameof(Jugar), "modos_jugados");

        static PlayerInputDriver Mando => PlayerInputDriver.Activo;
        static MandoTactilVista Vista => MandoTactilVista.Instancia;
        static DisposicionTactil D => Vista.Redisponer();
        static Transform Camara => CamaraPrincipal.Actual != null ? CamaraPrincipal.Actual.transform : null;
        static bool Hay(string rotulo) => PerfilesEnPantalla.CentroDe(rotulo) != null;

        // El punto del boton "de siempre": el del perfil con ese rotulo o, a pie, el de la grilla.
        static Vector2? Donde(string rotulo)
        {
            var p = PerfilesEnPantalla.CentroDe(rotulo);
            if (p != null) return p;
            int i = Array.IndexOf(MandoTactil.Rotulos, rotulo);
            return i >= 0 && MandoTactil.Activo ? D.Centro[i] : (Vector2?)null;
        }

        static int Balas() => Mando != null && Mando.Brain != null && Mando.Brain.Current != null ? Mando.Brain.Current.Weapon.CurrentAmmo : -1;

        static IEnumerator Jugar()
        {
            SinTeclado();
            foreach (var escena in Escenas)
            {
                string nombre = escena.Substring(escena.LastIndexOf('/') + 1);
                if (escena != Escenas[0]) EditorSceneManager.LoadSceneInPlayMode("Assets/_Project/Scenes/" + escena + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
                yield return Cuadros(5);
                MandoTactilVista.Asegurar(); Time.timeScale = 1f;
                yield return Cuadros(90);
                var moba = UnityEngine.Object.FindAnyObjectByType<SP.Moba.JuegoMoba>();
                if (moba != null && moba.Sim == null) { moba.Jugar(); yield return Cuadros(60); }
                // cinematicas: SALTAR mantenido o SIGUIENTE, como haria una persona
                for (int i = 0; i < 12 && (Hay("SIGUIENTE") || (Hay("SALTAR") && !Hay("FUEGO"))); i++)
                {
                    var s = PerfilesEnPantalla.CentroDe("SALTAR");
                    if (s != null) { int f = Apoyar(s.Value); yield return Cuadros(75); Levantar(f, s.Value); }
                    var n = PerfilesEnPantalla.CentroDe("SIGUIENTE");
                    if (n != null) yield return Tocar(n.Value);
                    yield return Cuadros(20);
                }
                yield return Cuadros(60);
                if (Vista == null || !Vista.Visible) { Anotar(false, $"{nombre}: sin controles tactiles en pantalla"); yield return Foto(Salida, nombre); continue; }

                var secuencia = UnityEngine.Object.FindAnyObjectByType<SP.Secuencias.Secuencia>();
                bool gestos = PerfilTactil.DelModo != null && PerfilTactil.DelModo.Gestos;
                float movio = 0f, miro = 0f, disparo = 0f, inicio = Time.time;
                int vueltas = 0;
                while (Time.time - inicio < 30f && vueltas < 12)
                {
                    vueltas++;
                    var cam = Camara; if (cam == null || !Vista.Visible) { yield return Cuadros(30); continue; }
                    var d = D;
                    // mover: stick (o, mirando desde arriba, un toque y un arrastre)
                    var p0 = cam.position; var h0 = moba != null && moba.Yo != null ? moba.Yo.Pos : Vector2.zero;
                    var dir = new[] { Vector2.up, Vector2.left, Vector2.right, Vector2.down }[vueltas % 4];
                    if (!gestos)
                    {
                        int f = Apoyar(d.StickCentro); yield return Cuadros(2); Mover(f, d.StickCentro + dir * d.StickRadio * 0.9f); yield return Cuadros(40); Levantar(f, d.StickCentro); yield return Cuadros(3);
                    }
                    else
                    {
                        yield return Tocar(new Vector2(d.Ancho * 0.6f, d.Alto * 0.6f)); yield return Cuadros(30);
                        if (moba != null && moba.Yo != null) movio = Mathf.Max(movio, Vector2.Distance(h0, moba.Yo.Pos));
                    }
                    movio = Mathf.Max(movio, Vector3.Distance(p0, cam.position));
                    // mirar (o mover la camara)
                    var r0 = cam.rotation; var p1 = cam.position;
                    var a = new Vector2(d.Ancho * 0.6f, d.Alto * 0.55f); var b = a + new Vector2(vueltas % 2 == 0 ? 20f : -20f, 4f) * d.PixelesPorMm;
                    int g = Apoyar(a); yield return Cuadros(2); Mover(g, Vector2.Lerp(a, b, 0.5f)); yield return Cuadros(3); Mover(g, b); yield return Cuadros(6); Levantar(g, b); yield return Cuadros(3);
                    miro = Mathf.Max(miro, Quaternion.Angle(r0, cam.rotation), Vector3.Distance(p1, cam.position) * 10f);
                    // disparar / atacar
                    var fuego = Donde("FUEGO") ?? Donde("ATACAR") ?? Donde("1");
                    if (fuego != null)
                    {
                        int balas = Balas(); float calor = secuencia != null ? secuencia.Calor : 0f;
                        int h = Apoyar(fuego.Value); yield return Cuadros(12);
                        if (secuencia != null) disparo = Mathf.Max(disparo, secuencia.Calor - calor);
                        yield return Cuadros(12); Levantar(h, fuego.Value); yield return Cuadros(4);
                        if (balas >= 0 && Balas() >= 0 && Balas() < balas) disparo = Mathf.Max(disparo, balas - Balas());
                        if (Balas() == 0) { var rec = Donde("RECARGA"); if (rec != null) yield return Tocar(rec.Value); }
                    }
                }
                // la accion propia del modo
                string accion = "";
                if (Hay("VISTA") && Mando != null)
                {
                    var modo = Mando.Rig.Mode;
                    yield return Tocar(PerfilesEnPantalla.CentroDe("VISTA").Value); yield return Cuadros(60);
                    accion = $"VISTA {(Mando.Rig.Mode != modo ? "cambia" : "NO cambia")}";
                    if (Hay("VISTA")) yield return Tocar(PerfilesEnPantalla.CentroDe("VISTA").Value);
                    yield return Cuadros(60);
                }
                else foreach (var rotulo in new[] { "SALTAR", "TIENDA", "RECARGA" })
                    if (Hay(rotulo)) { yield return Tocar(PerfilesEnPantalla.CentroDe(rotulo).Value); yield return Cuadros(30); accion += rotulo + " tocado "; }
                var texto = $"{nombre} [{(PerfilTactil.DelModo != null ? PerfilTactil.DelModo.Id : "campaña")}] {Time.time - inicio:0}s: mover {movio:0.0} | mirar {miro:0} | disparar {(Donde("FUEGO") != null || Donde("ATACAR") != null ? disparo.ToString("0.0") : "no tiene")} | {accion}";
                bool quieto = nombre.Contains("Desfile");
                Anotar(quieto || (movio > 0.3f || miro > 3f), texto);
                yield return Foto(Salida, nombre);
            }
        }
    }
}
