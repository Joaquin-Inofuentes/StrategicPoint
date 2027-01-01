using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Actors;
using SP.Combat;
using SP.Dominio;
using SP.Player;
using static SP.EditorTools.DedosDePrueba;
using static SP.EditorTools.CorredorDePrueba;

namespace SP.EditorTools
{
    // Fase 6: en Captura de puestos, solo con toques: el radial con ÓRDENES, "que me siga" (ÓRDENES mantenido sobre una unidad) y comprar.
    //   XVFB=1 Tools/Linux/unity_cola.sh domtactil -executeMethod SP.EditorTools.JugarDominioTactil.Correr   (SIN -quit)
    public static class JugarDominioTactil
    {
        public static void Correr() => Lanzar("Assets/_Project/Scenes/SC_Dominio.unity", typeof(JugarDominioTactil).FullName, nameof(Jugar), "dominio_tactil");

        static PlayerInputDriver Mando => PlayerInputDriver.Activo;

        static Button BotonDe(string nombre) =>
            UnityEngine.Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).FirstOrDefault(b => b.name.StartsWith(nombre, StringComparison.Ordinal));

        static Vector2 EnPantalla(Component c)
        {
            var rt = (RectTransform)c.transform;
            var lienzo = c.GetComponentInParent<Canvas>().rootCanvas;
            var centro = rt.TransformPoint(rt.rect.center);
            return lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? (Vector2)centro : RectTransformUtility.WorldToScreenPoint(lienzo.worldCamera, centro);
        }

        static IEnumerator Jugar()
        {
            SinTeclado();
            float t0 = Time.realtimeSinceStartup + 60f;
            while ((Mando == null || Mando.Brain.Current == null) && Time.realtimeSinceStartup < t0) yield return null;
            if (Mando == null) { Anotar(false, "Captura de puestos no arranco"); yield break; }
            yield return Cuadros(60);
            var director = UnityEngine.Object.FindAnyObjectByType<DominioDirector>();
            var mando = UnityEngine.Object.FindAnyObjectByType<MandoDeDominio>();
            var hud = UnityEngine.Object.FindAnyObjectByType<DominioHud>();

            // ---- radial: ÓRDENES mantenido y arrastrando desde el mismo boton
            var ordenes = PerfilesEnPantalla.CentroDe("ÓRDENES");
            Anotar(ordenes != null, "hay boton ÓRDENES");
            if (ordenes == null) yield break;
            int d = Apoyar(ordenes.Value);
            float fin = Time.realtimeSinceStartup + 1f;
            while (Time.realtimeSinceStartup < fin) yield return null;   // mantener se mide en tiempo real
            Anotar(Mando.RadialAbierto, "mantener ÓRDENES abre el radial");
            var p = ordenes.Value;
            bool categoria = false, opcion = false;
            foreach (var dir in new[] { new Vector2(0f, -1f), new Vector2(-1f, -0.3f) })
            {
                for (int i = 0; i < 25 && !opcion; i++)
                {
                    p += dir * 14f; Mover(d, p); yield return Cuadros(2);
                    if (Mando.OrdenesMenu.Seleccion >= 0) categoria = true;
                    if (Mando.OrdenesMenu.Sub >= 0) opcion = true;
                }
                if (opcion) break;
            }
            yield return DedosDePrueba.Foto(Salida, "radial");
            Anotar(categoria && opcion, $"arrastrar desde ÓRDENES elige categoria ({categoria}) y opcion ({opcion})");
            Levantar(d, p); yield return Cuadros(8);
            Anotar(!Mando.RadialAbierto, "al levantar el dedo el radial ejecuta y se cierra");

            // ---- que me siga
            var yo = Mando.Brain.Current;
            var aliado = UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
                .Where(s => s != yo && s.Team == yo.Team && s.Health.IsAlive && s.Role != RoleType.Civilian)
                .OrderBy(s => (s.transform.position - yo.transform.position).sqrMagnitude).FirstOrDefault();
            if (aliado == null) Anotar(false, "no hay unidad propia para pedirle que siga");
            else
            {
                var antes = mando.ConductaDe(aliado);
                bool cambio = false;
                for (int intento = 0; intento < 4 && !cambio; intento++)
                {
                    yield return Mirar(aliado.transform.position + Vector3.up * 0.3f, 14);
                    int q = Apoyar(PerfilesEnPantalla.CentroDe("ÓRDENES").Value);
                    fin = Time.realtimeSinceStartup + 1f;
                    while (Time.realtimeSinceStartup < fin) yield return null;
                    Levantar(q, Vector2.zero); yield return Cuadros(8);
                    cambio = mando.ConductaDe(aliado) != antes;
                }
                Anotar(cambio, $"ÓRDENES mantenido sobre {aliado.DisplayName}: {antes} -> {mando.ConductaDe(aliado)}");
            }

            // ---- compras
            director.Economia.Subsidiar(yo.Team, 2000);
            var abrir = BotonDe("TIENDA");
            Anotar(abrir != null, "hay boton TIENDA");
            if (abrir == null) yield break;
            yield return Tocar(EnPantalla(abrir));
            yield return Cuadros(8);
            Anotar(hud.TiendaAbierta, "tocar TIENDA abre la tienda");
            var articulo = BotonDe("Articulo0");
            if (articulo == null) { Anotar(false, "no hay articulos"); yield break; }
            int saldo = director.Economia.Creditos(yo.Team);
            ResultadoDeCompra? resultado = null;
            mando.Comprado += (tipo, r) => resultado = r;
            yield return Foto(Salida, "tienda");
            yield return Tocar(EnPantalla(articulo));
            yield return Cuadros(8);
            Anotar(resultado == ResultadoDeCompra.Ok && director.Economia.Creditos(yo.Team) < saldo, $"tocar un articulo compra ({resultado}, creditos {saldo} -> {director.Economia.Creditos(yo.Team)})");
        }
    }
}
