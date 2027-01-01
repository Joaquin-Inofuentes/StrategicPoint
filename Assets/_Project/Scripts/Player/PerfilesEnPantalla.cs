using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SP.Player
{
    // La parte de MandoTactilVista que maneja los perfiles: el del modo y, encima, el agregado (linterna y demas).
    public sealed class PerfilesEnPantalla
    {
        static PerfilesEnPantalla actuales;
        static readonly List<RaycastResult> golpes = new List<RaycastResult>();
        static PointerEventData puntero;
        readonly CapaDePerfil capa, extra;

        public PerfilesEnPantalla(RectTransform lienzo)
        {
            capa = new CapaDePerfil(lienzo, "Perfil");
            extra = new CapaDePerfil(lienzo, "PerfilExtra");
            actuales = this;
        }

        // true mientras la capa tactil manda (en cualquier modo): los textos y voces dicen el control tactil.
        public static bool EsTactil => MandoTactilVista.Forzar || SP.Core.EscalaDeUi.Tactil;

        // El reloj de los gestos (un toque corto no es un arrastre). El grabador de video usa el del juego: cada cuadro le lleva medio segundo real.
        public static bool RelojDelJuego;
        static float Ahora => RelojDelJuego ? Time.time : Time.unscaledTime;

        // Con una ventana del juego abierta (la tienda) los controles se corren: se toca la ventana.
        public static bool HayVentana => SP.Dominio.DominioHud.Activo != null && SP.Dominio.DominioHud.Activo.TiendaAbierta;

        // Donde esta (en pantalla) el boton de perfil con ese rotulo, si se esta mostrando.
        public static Vector2? CentroDe(string rotulo)
        {
            if (actuales == null || MandoTactilVista.Instancia == null || !MandoTactilVista.Instancia.Visible) return null;
            foreach (var c in new[] { actuales.capa, actuales.extra })
            {
                var p = c.Mando.Perfil;
                for (int i = 0; p != null && i < p.Botones.Length; i++)
                    if (p.Botones[i].Rotulo == rotulo) return c.Mando.Centro[i];
            }
            return null;
        }

        // true si en ese punto hay algo de la interfaz del juego que se toca (un boton, una barra): ese toque es suyo.
        public static bool SobreInterfaz(Vector2 pos)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            if (puntero == null) puntero = new PointerEventData(es);
            puntero.position = pos;
            golpes.Clear();
            es.RaycastAll(puntero, golpes);
            for (int i = 0; i < golpes.Count; i++)
            {
                var go = golpes[i].gameObject;
                if (go == null) continue;
                if (ExecuteEvents.GetEventHandler<IPointerClickHandler>(go) != null || ExecuteEvents.GetEventHandler<IPointerDownHandler>(go) != null
                    || ExecuteEvents.GetEventHandler<IDragHandler>(go) != null) return true;
            }
            return false;
        }

        // Devuelve los toques que no son de ningun boton de perfil.
        public IList<ToqueTactil> Procesar(PerfilTactil perfil, PerfilTactil agregado, IList<ToqueTactil> toques, DisposicionTactil d, Func<Vector2, bool> sobreInterfaz)
        {
            capa.Mostrar(true);
            capa.Acomodar(perfil, d);
            IList<ToqueTactil> resto = capa.Mando.Procesar(toques, d, sobreInterfaz, Ahora);
            capa.Pintar();
            extra.Mostrar(agregado != null);
            if (agregado == null) return resto;
            extra.Acomodar(agregado, d);
            // La fila del agregado va un renglon mas abajo que la del perfil.
            extra.Bajar(1.15f * d.Diametro);
            resto = extra.Mando.Procesar(resto, d, sobreInterfaz, Ahora);
            extra.Pintar();
            return resto;
        }

        public void Soltar()
        {
            capa.Mando.Soltar(); extra.Mando.Soltar();
            EntradaTactilVirtual.Soltar();
        }
    }
}
