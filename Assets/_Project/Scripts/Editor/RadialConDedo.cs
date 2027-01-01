using System.Collections;
using System.Reflection;
using UnityEngine;
using SP.Player;
using SP.UI;
using static SP.EditorTools.DedosDePrueba;
using static SP.EditorTools.CorredorDePrueba;

namespace SP.EditorTools
{
    // El menu radial manejado con un dedo, para las pruebas en Play.
    public static class RadialConDedo
    {
        static PlayerInputDriver Mando => PlayerInputDriver.Activo;
        static IEnumerator Real(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }

        static Vector2 Cursor_(MenuDeOrdenes m) => (Vector2)typeof(MenuDeOrdenes).GetField("virtualPos", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(m);

        // El radial con el dedo: se mantiene ÓRDENES y se arrastra desde ahi hasta la categoria y despues hasta la opcion.
        public static IEnumerator Radial(int categoria, int opcion)
        {
            var boton = PerfilesEnPantalla.CentroDe("ÓRDENES");
            if (boton == null) { yield return Cuadros(5); yield break; }
            var p = boton.Value;
            int id = Apoyar(p); yield return Real(0.4f); yield return Cuadros(3);
            var menu = Mando.OrdenesMenu;
            if (!menu.Abierto) { Dato($"el radial no abre ({categoria},{opcion})"); Levantar(id, p); yield return Cuadros(6); yield break; }
            float ganancia = 2f;   // px de dedo por unidad del cursor del radial; se corrige sola
            bool listo = false; float angulo = -1f;
            IEnumerator Ir(float grados, float radio)
            {
                var meta = new Vector2(Mathf.Sin(grados * Mathf.Deg2Rad), Mathf.Cos(grados * Mathf.Deg2Rad)) * radio;
                for (int i = 0; i < 12; i++)
                {
                    var antes = Cursor_(menu);
                    var falta = meta - antes;
                    if (falta.magnitude < 8f) yield break;
                    var paso = falta * ganancia;
                    p += paso; Mover(id, p); yield return Cuadros(2);
                    float movido = (Cursor_(menu) - antes).magnitude;
                    if (movido > 1f) ganancia = Mathf.Clamp(paso.magnitude / movido, 0.05f, 10f);
                }
            }
            for (float a = 0f; a < 360f && angulo < 0f; a += 18f)
            {
                yield return Ir(a, 110f);
                if (menu.Seleccion == categoria) angulo = a;
            }
            var vistas = new System.Collections.Generic.SortedSet<int>(); float radioVisto = 0f;
            if (angulo >= 0f)
                // Se barre de a poco y se vuelve por el arco: un salto de un lado al otro cruza el centro y pierde la categoria.
                foreach (var desvio in new[] { 0f, 8f, 16f, 24f, 32f, 40f, 48f, 56f, 64f, 72f, 80f, 88f, 96f, 64f, 32f, 0f, -8f, -16f, -24f, -32f, -40f, -48f, -56f, -64f, -72f, -80f, -88f, -96f })
                {
                    if (listo) break;
                    yield return Ir(angulo + desvio, 250f);
                    if (menu.Sub >= 0) vistas.Add(menu.Sub);
                    radioVisto = Mathf.Max(radioVisto, Cursor_(menu).magnitude);
                    listo = menu.Seleccion == categoria && menu.Sub == opcion;
                }
            if (!listo) Dato($"radial: no se llega a categoria {categoria} opcion {opcion} (angulo {angulo}, radio {radioVisto:0}, opciones vistas {string.Join(",", vistas)}, categorias {string.Join(",", menu.CategoriasVisibles)}, opciones visibles {string.Join(",", (System.Collections.Generic.List<int>)typeof(MenuDeOrdenes).GetField("opcionesActuales", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(menu))})");
            if (listo) Dato($"radial: suelta en {menu.Seleccion}/{menu.Sub} abierto {menu.Abierto} afuera {menu.EnAnilloExterior}");
            Levantar(id, p); yield return Cuadros(10);
        }
    }
}
