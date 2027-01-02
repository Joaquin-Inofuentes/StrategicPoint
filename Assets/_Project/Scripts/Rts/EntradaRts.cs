using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace SP.Rts
{
    // Teclado y raton. Llaman a los mismos metodos publicos de RtsControles que usa la prueba automatica.
    public sealed class EntradaRts
    {
        readonly RtsControles c;
        Vector2 inicioDeArrastre;
        bool arrastrando;
        float ultimoClic;

        public EntradaRts(RtsControles controles) { c = controles; }

        RtsDirector Director => c.Director;

        static bool Ctrl(Keyboard kb) => kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed || kb.leftCommandKey.isPressed || kb.rightCommandKey.isPressed;
        static bool Shift(Keyboard kb) => kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;

        public void Teclado(Keyboard kb)
        {
            // Esc lo lee la pausa comun, que antes de pausar le pregunta a AtrasAntesDePausar (orden en curso, arbol).
            if (c.Pausado || Director.Terminada) return;
            // Con Ctrl no hay letras: Ctrl+W cierra la pestana del navegador.
            bool ctrl = Ctrl(kb);
            Camara(kb, ctrl);
            // Fase 4 (A5): el modificador tactico del juego es [G] mantenida.
            bool guardar = SP.Player.KeyBindings.ModificadorTactico, shift = Shift(kb);
            for (int i = 1; i <= 9; i++)
                if (kb[Key.Digit1 + i - 1].wasPressedThisFrame)
                {
                    // Con [G] y sin nada elegido no se pisa el grupo guardado.
                    if (guardar) { if (c.Seleccion.Count > 0) c.GuardarGrupo(i); }
                    else c.SeleccionarGrupo(i, shift);
                }
            if (kb.spaceKey.wasPressedThisFrame) c.Foco = Director.Mapa.Bases[(int)Director.Vista];
            if (kb.f1Key.wasPressedThisFrame) c.SeleccionarObreroLibre();
            if (kb.f2Key.wasPressedThisFrame) c.SeleccionarEjercito();
            if (ctrl) return;
            if (kb.tKey.wasPressedThisFrame) c.AlternarArbol();
            if (guardar) return;   // con [G] apretada una letra no da ordenes sin querer
            foreach (var x in c.Comandos())
                if (x.Tecla != Key.None && kb[x.Tecla].wasPressedThisFrame) { x.Accion(); break; }
        }

        void Camara(Keyboard kb, bool ctrl)
        {
            float v = c.Distancia * 1.1f * Time.unscaledDeltaTime;
            if (kb.leftArrowKey.isPressed || (!ctrl && kb.aKey.isPressed)) c.Foco.x -= v;
            if (kb.rightArrowKey.isPressed || (!ctrl && kb.dKey.isPressed)) c.Foco.x += v;
            if (kb.upArrowKey.isPressed || (!ctrl && kb.wKey.isPressed)) c.Foco.z += v;
            if (kb.downArrowKey.isPressed || (!ctrl && kb.sKey.isPressed)) c.Foco.z -= v;
        }

        public void Raton(Mouse m, Keyboard kb)
        {
            var p = m.position.ReadValue();
            bool sobreHud = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            c.SecuenciaDeTeclado = Ctrl(kb) || Shift(kb);
            Vista(m, p);
            if (EnElMinimapa(m, p)) return;
            if (c.Modo == ModoDeClic.Construir && c.Suelo(p, out var g)) c.MoverFantasma(g);
            if (m.rightButton.wasPressedThisFrame && !sobreHud)
            {
                if (c.Modo != ModoDeClic.Normal) { c.Cancelar(); return; }
                if (c.Suelo(p, out var punto)) c.OrdenEn(punto, c.EntidadEn(p), c.VetaEn(punto));
                return;
            }
            if (m.leftButton.wasPressedThisFrame && !sobreHud)
            {
                if (c.Modo != ModoDeClic.Normal) { ClicConModo(p, kb); return; }
                arrastrando = true;
                inicioDeArrastre = p;
            }
            if (arrastrando && m.leftButton.wasReleasedThisFrame) Soltar(p, kb);
            else if (arrastrando) c.Hud.Recuadro(inicioDeArrastre, p);
        }

        void Vista(Mouse m, Vector2 p)
        {
            float rueda = m.scroll.ReadValue().y;
            if (Mathf.Abs(rueda) > 0.01f && !c.Hud.SobreLaLista(p)) c.Distancia = Mathf.Clamp(c.Distancia - Mathf.Sign(rueda) * 4f, 20f, 70f);
            if (m.middleButton.isPressed) { var d = m.delta.ReadValue() * (c.Distancia / 700f); c.Foco -= new Vector3(d.x, 0f, d.y); }
            else if (Application.isFocused && !Application.isEditor && !arrastrando && !SP.Player.PerfilesEnPantalla.EsTactil)
            {
                float v = c.Distancia * 1.1f * Time.unscaledDeltaTime;
                if (p.x <= 2f) c.Foco.x -= v; else if (p.x >= Screen.width - 3f) c.Foco.x += v;
                if (p.y <= 2f) c.Foco.z -= v; else if (p.y >= Screen.height - 3f) c.Foco.z += v;
            }
        }

        // true si el minimapa se quedo con el raton.
        bool EnElMinimapa(Mouse m, Vector2 p)
        {
            if (!c.Hud.EnMinimapa(p, out var enMapa)) return false;
            if (m.leftButton.isPressed && !arrastrando)
            {
                if (c.Modo == ModoDeClic.AtacarMover || c.Modo == ModoDeClic.Patrullar) { if (m.leftButton.wasPressedThisFrame) c.OrdenEn(enMapa, null, null); }
                else c.Foco = enMapa;
            }
            if (m.rightButton.wasPressedThisFrame) c.OrdenEn(enMapa, null, null);
            return !arrastrando;
        }

        void ClicConModo(Vector2 p, Keyboard kb)
        {
            if (!c.Suelo(p, out var punto)) return;
            if (c.Modo == ModoDeClic.Construir) c.Colocar(punto, Shift(kb));
            else if (c.Modo == ModoDeClic.Reunion) { c.OrdenEn(punto, null, null); c.Cancelar(); }
            else c.OrdenEn(punto, c.EntidadEn(p), null);
        }

        void Soltar(Vector2 p, Keyboard kb)
        {
            arrastrando = false;
            c.Hud.Recuadro(null, null);
            bool sumar = Shift(kb);
            if (Vector2.Distance(p, inicioDeArrastre) > 8f) { c.SeleccionarRecuadro(inicioDeArrastre, p, sumar); return; }
            var mio = Director.Vista;
            var e = c.EntidadEn(p);
            bool doble = Time.unscaledTime - ultimoClic < 0.35f;
            ultimoClic = Time.unscaledTime;
            // Ctrl (o Shift) + clic en el suelo o en un enemigo: otro punto de la secuencia.
            if (c.SecuenciaDeTeclado && c.Seleccion.Count > 0 && (e == null || e.Bando != mio))
            {
                if (c.Suelo(p, out var punto)) c.OrdenEn(punto, e, c.VetaEn(punto));
                return;
            }
            if (e is RtsUnidad u && u.Bando == mio)
            {
                if (doble) c.SeleccionarIguales(u.Tipo, sumar);
                else c.Seleccionar(new[] { u }, sumar);
            }
            else if (e is RtsEdificio ed && ed.Bando == mio) c.SeleccionarEdificio(ed);
            else if (!sumar) c.Seleccionar(new RtsUnidad[0]);
        }
    }
}
