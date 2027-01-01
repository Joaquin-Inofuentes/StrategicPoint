using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SP.Player;
using SP.Tutorial;

namespace SP.EditorTools
{
    // Fase 6: los gestos y botones de los perfiles tactiles, con toques inventados sobre la logica y leyendo el teclado y el mouse
    // virtuales que el juego lee. El tutorial entero solo con el dedo lo juega JugarTutorialTactil (Play).
    public static partial class ChecksCoherencia
    {
        static void F6Cuadro(MandoDePerfil m, DisposicionTactil d, float ahora, params ToqueTactil[] toques)
        {
            m.Procesar(toques, d, null, ahora);
            EntradaTactilVirtual.Enviar();
            InputSystem.Update();
        }

        [Coherencia("F6-T-GESTOS en la vista desde arriba: SELECCIONAR + otro dedo dibuja el cuadro, un toque ordena, un dedo mueve, dos hacen zoom y nada queda apretado")]
        static List<string> F6Gestos()
        {
            var f = new List<string>();
            EntradaTactilVirtual.Reiniciar();
            try
            {
                EntradaTactilVirtual.Asegurar();
                var d = DisposicionTactil.Calcular(1600f, 720f, new Rect(0f, 0f, 1600f, 720f), 0f);
                foreach (var id in new[] { "tactica", "estrategia" })
                {
                    var p = PerfilTactil.De(id);
                    var m = new MandoDePerfil();
                    m.Acomodar(p, d);
                    var raton = EntradaTactilVirtual.Raton; var kb = EntradaTactilVirtual.Teclado;
                    var sel = new ToqueTactil(1, m.Centro[0]);
                    if (m.Centro[0].x > 300f || m.Centro[0].y > 360f) f.Add(id + ": SELECCIONAR no esta abajo a la izquierda");
                    Vector2 a = new Vector2(600f, 500f), b = new Vector2(900f, 250f);
                    F6Cuadro(m, d, 0f, sel);
                    F6Cuadro(m, d, 0.1f, sel, new ToqueTactil(2, a));
                    if (!raton.leftButton.isPressed || (raton.position.ReadValue() - a).magnitude > 1f) f.Add(id + ": con SELECCIONAR el segundo dedo no empieza el cuadro");
                    F6Cuadro(m, d, 0.2f, sel, new ToqueTactil(2, b));
                    if (!raton.leftButton.isPressed || (raton.position.ReadValue() - b).magnitude > 1f) f.Add(id + ": el cuadro no sigue al dedo");
                    F6Cuadro(m, d, 0.3f, sel);
                    if (raton.leftButton.isPressed) f.Add(id + ": levantar el dedo no cierra el cuadro");
                    F6Cuadro(m, d, 0.4f);
                    // toque = orden (clic derecho: baja un cuadro y sube al siguiente)
                    MandoDePerfil.ToqueEsIzquierdo = null;
                    F6Cuadro(m, d, 1f, new ToqueTactil(3, a));
                    F6Cuadro(m, d, 1.1f);
                    if (!raton.rightButton.isPressed || raton.leftButton.isPressed) f.Add(id + ": un toque no da la orden");
                    F6Cuadro(m, d, 1.2f);
                    if (raton.rightButton.isPressed) f.Add(id + ": la orden queda apretada");
                    // un dedo arrastrando mueve la camara y no ordena
                    F6Cuadro(m, d, 2f, new ToqueTactil(4, a));
                    F6Cuadro(m, d, 2.1f, new ToqueTactil(4, a + new Vector2(-200f, 0f)));
                    bool mueve = p.PanConTeclas ? kb.dKey.isPressed : raton.middleButton.isPressed;
                    if (!mueve || raton.leftButton.isPressed) f.Add(id + ": arrastrar no mueve la camara");
                    F6Cuadro(m, d, 2.2f);
                    F6Cuadro(m, d, 2.3f);
                    if (raton.rightButton.isPressed || raton.middleButton.isPressed || kb.anyKey.isPressed) f.Add(id + ": al soltar el arrastre queda algo apretado o da una orden");
                    // dos dedos: pellizco
                    F6Cuadro(m, d, 3f, new ToqueTactil(5, a), new ToqueTactil(6, b));
                    F6Cuadro(m, d, 3.1f, new ToqueTactil(5, a + new Vector2(-150f, 100f)), new ToqueTactil(6, b + new Vector2(150f, -100f)));
                    if (!(raton.scroll.ReadValue().y > 0f)) f.Add(id + ": abrir dos dedos no acerca");
                    F6Cuadro(m, d, 3.2f);
                    F6Cuadro(m, d, 3.3f);
                    if (raton.rightButton.isPressed || raton.leftButton.isPressed) f.Add(id + ": el pellizco termina dando una orden");
                }
            }
            finally { F6Limpiar(); }
            return f;
        }

        [Coherencia("F6-T-SOLTAR tres dedos (mover, mirar, FUEGO) a la vez; salir del boton, perder el foco o girar la pantalla no dejan nada apretado")]
        static List<string> F6Soltar()
        {
            var f = new List<string>();
            EntradaTactilVirtual.Reiniciar();
            try
            {
                EntradaTactilVirtual.Asegurar();
                var d = DisposicionTactil.Calcular(1600f, 720f, new Rect(0f, 0f, 1600f, 720f), 0f);
                var m = new MandoDePerfil();
                m.Acomodar(PerfilTactil.De("zombi"), d);
                var raton = EntradaTactilVirtual.Raton; var kb = EntradaTactilVirtual.Teclado;
                var stick = new ToqueTactil(1, d.StickCentro);
                var mira = new ToqueTactil(2, new Vector2(900f, 450f));
                var fuego = new ToqueTactil(3, d.Centro[(int)BotonTactil.Disparar]);
                F6Cuadro(m, d, 0f, stick, mira, fuego);
                F6Cuadro(m, d, 0.1f, new ToqueTactil(1, d.StickCentro + Vector2.up * d.StickRadio * 0.7f), new ToqueTactil(2, mira.Pos + new Vector2(40f, 0f)), fuego);
                if (!kb.wKey.isPressed || !raton.leftButton.isPressed || !(raton.delta.ReadValue().x > 0f)) f.Add("tres dedos: no mueven, miran y disparan a la vez");
                // el dedo de FUEGO se va fuera del boton y se levanta ahi
                F6Cuadro(m, d, 0.2f, new ToqueTactil(3, new Vector2(700f, 600f)));
                F6Cuadro(m, d, 0.3f);
                F6Cuadro(m, d, 0.4f);
                if (raton.leftButton.isPressed || kb.anyKey.isPressed) f.Add("soltar fuera del boton deja algo apretado");
                F6Cuadro(m, d, 1f, new ToqueTactil(4, d.StickCentro + Vector2.up * d.StickRadio), new ToqueTactil(5, fuego.Pos));
                m.Soltar(); EntradaTactilVirtual.Soltar(); InputSystem.Update();   // lo que hacen perder el foco y girar la pantalla
                if (raton.leftButton.isPressed || kb.anyKey.isPressed) f.Add("perder el foco deja algo apretado");
            }
            finally { F6Limpiar(); }
            return f;
        }

        [Coherencia("F6-T-TEXTOS en tactil ningun texto del tutorial basico ni de los primeros pasos pide teclas ni mouse, y en computadora no cambia nada")]
        static List<string> F6Textos()
        {
            var f = new List<string>();
            var malo = new System.Text.RegularExpressions.Regex(@"MOUSE|mouse|[Cc]lic|CLIC|\[[A-Z0-9]\]|\bTAB\b|SHIFT|[Tt]ecla|WASD|W A S D");
            foreach (var v in TextosTactiles.Voces) if (malo.IsMatch(v)) f.Add("texto tactil con teclas: " + v);
            // el tutorial completo: cada frase de sus pasos, ya traducida
            foreach (var archivo in new[] { "TutorialManager.cs", "TutorialManager.Simple.cs" })
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(System.IO.File.ReadAllText("Assets/_Project/Scripts/Tutorial/" + archivo), "\"((?:[^\"\\\\]|\\\\.)*)\""))
                {
                    var t = TextosTactiles.Buscar(m.Groups[1].Value);
                    if (m.Groups[1].Value.Length > 12 && malo.IsMatch(m.Groups[1].Value) && malo.IsMatch(t) && m.Groups[1].Value.Contains(" ") && !m.Groups[1].Value.Contains("{") && !m.Groups[1].Value.Contains("Teclas") && !f.Contains("sin traducir: " + t)) f.Add("sin traducir: " + t);
                }
            bool? antes = TextosTactiles.Forzado;
            try
            {
                const string original = "Presioná [TAB] otra vez: volvés a mirar por los ojos de tu soldado.";
                TextosTactiles.Forzado = false;
                if (TextosTactiles.De(original) != original || TextosTactiles.Fichas("Tab RMB") != "Tab RMB") f.Add("en computadora cambia el texto");
                TextosTactiles.Forzado = true;
                if (TextosTactiles.De(original) == original || TextosTactiles.Fichas("Tab RMB") != "VISTA TOCÁ") f.Add("en tactil no cambia el texto");
            }
            finally { TextosTactiles.Forzado = antes; }
            return f;
        }

        static void F6Limpiar()
        {
            EntradaTactilVirtual.Soltar();
            if (EntradaTactilVirtual.Raton != null) InputSystem.RemoveDevice(EntradaTactilVirtual.Raton);
            if (EntradaTactilVirtual.Teclado != null) InputSystem.RemoveDevice(EntradaTactilVirtual.Teclado);
            EntradaTactilVirtual.Reiniciar();
            MandoDePerfil.ToqueEsIzquierdo = null;
        }
    }
}
