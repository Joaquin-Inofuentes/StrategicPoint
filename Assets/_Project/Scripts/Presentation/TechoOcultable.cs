using System.Collections.Generic;
using UnityEngine;

namespace SP.Presentation
{
    // TECHO REGISTRADO. Nacio con el bug #289 (el techo de la sala del centro de datos no tiene que tapar la vista tactica) y ahora es la marca
    // comun de "esto es un techo" para todos los modos: no decide nada por si mismo, lo evalua ControladorDeInteriores (un solo sondeo para todos).
    //   * Sin zona (como el del centro de datos): se oculta con la vista tactica o con la camara por encima de 8,6 m.
    //   * Con zona (Definir): se oculta cuando el soldado que maneja el jugador esta dentro de la zona y la camara mira desde arriba del techo.
    // Ocultar = dejar de dibujarlo (OcultacionDeRenders): el collider y la sombra quedan.
    public sealed class TechoOcultable : MonoBehaviour
    {
        public const float AlturaDeCamaraParaOcultar = ReglasDeInteriores.AlturaDeVistaAlta;
        public static readonly List<TechoOcultable> Todos = new List<TechoOcultable>();

        [SerializeField] bool conZona;
        [SerializeField] Bounds zona;          // del piso a la cara de abajo del techo, en mundo
        [SerializeField] Renderer[] piezas;    // si no se dan, los MeshRenderer de este objeto y sus hijos
        public bool Oculto { get; private set; }
        public bool ConZona => conZona;
        public Bounds Zona => zona;
        public Renderer[] Piezas { get { if (piezas == null || piezas.Length == 0) piezas = GetComponentsInChildren<MeshRenderer>(true); return piezas; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Todos.Clear(); }

        public void Definir(Bounds zonaInterior, Renderer[] deEsteTecho)
        {
            conZona = true; zona = zonaInterior;
            if (deEsteTecho != null && deEsteTecho.Length > 0) piezas = deEsteTecho;
        }

        void OnEnable() { Registrar(this); }
        void OnDisable() { Olvidar(this); }

        public static void Registrar(TechoOcultable t) { if (t != null && !Todos.Contains(t)) Todos.Add(t); }
        public static void Olvidar(TechoOcultable t) { if (t == null) return; t.Aplicar(false); Todos.Remove(t); }

        public void Aplicar(bool ocultar)
        {
            if (ocultar == Oculto) return;
            Oculto = ocultar;
            var p = Piezas;
            for (int i = 0; i < p.Length; i++) OcultacionDeRenders.Pedir(p[i], OcultacionDeRenders.PorTechoRegistrado, ocultar);
        }
    }
}
