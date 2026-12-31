using UnityEngine;
using SP.Secuencias;
using SP.Vehicles;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Fase 4, area C (disparo comun): zoom, cursor y desgaste. El recorrido en Play por cada modo es F4RecorridoDisparo.
    public static partial class ChecksCoherencia
    {
        static string F4Zoom<T>() where T : Secuencia => ConMision<T>(s =>
        {
            s.PonerComodidad(true);   // sin el zoom por velocidad de la moto: solo se mide el del clic derecho
            s.Paso(new Control(), DtSec);
            float normal = s.Camara.fieldOfView;
            s.PedirZoom(true);
            for (int i = 0; i < 12; i++) s.Paso(new Control(), DtSec);
            float cerca = s.Camara.fieldOfView, sens = s.FactorDeSensibilidad;
            if (cerca > normal * 0.6f) return $"el zoom no acerca: {normal:0} -> {cerca:0}";
            if (sens > 0.6f) return $"la mira no se frena con zoom ({sens:0.00})";
            s.PedirZoom(false);
            for (int i = 0; i < 12; i++) s.Paso(new Control(), DtSec);
            if (Mathf.Abs(s.Camara.fieldOfView - normal) > 2f) return $"al soltar no vuelve: {s.Camara.fieldOfView:0} de {normal:0}";
            return s.FactorDeSensibilidad == 1f ? null : "sin zoom la sensibilidad no vuelve a 1";
        });

        [Coherencia("F4-DIS-01 moto, lancha y helicoptero: el zoom acerca, frena la mira y vuelve al soltar")]
        static string F4ZoomDeSecuencias() => F4Zoom<MisionMoto>() ?? F4Zoom<MisionLancha>() ?? F4Zoom<MisionArtillero>();

        static string F4Cursor<T>() where T : Secuencia => ConMision<T>(s =>
        {
            int marcas = SP.UI.MarcaDeImpacto.Mostradas;
            bool gastado = false;
            Volar(s, () =>
            {
                foreach (var b in s.Blancos) if (b.Desgaste != null && b.Desgaste.Tramo > 0) gastado = true;
                return s.Hud.Cursor.Destrucciones > 0 && s.Hud.Cursor.Impactos > s.Hud.Cursor.Destrucciones && gastado;
            }, true, 200f);
            var c = s.Hud.Cursor;
            if (c.Destrucciones == 0 || c.Impactos <= c.Destrucciones) return $"{s.Id}: marcas de impacto {c.Impactos}, de destruccion {c.Destrucciones}";
            if (SP.UI.MarcaDeImpacto.Mostradas <= marcas) return s.Id + ": no usa las marcas del modo clasico";
            if (!gastado) return s.Id + ": ningun enemigo dañado muestra desgaste";
            // Fuego sostenido: el arco del cursor se llena y avisa al recalentar.
            for (float t = 0f; t < 20f && !s.Recalentado; t += DtSec) s.Paso(new Control { Disparar = true }, DtSec);
            if (!s.Recalentado) return s.Id + ": el arma no recalienta";
            if (c.Texto != "RECALENTADA" || c.ProgresoDelArco < 0.9f) return $"{s.Id}: el cursor no muestra el recalentamiento ('{c.Texto}', {c.ProgresoDelArco:0.00})";
            s.Herir(70f);
            s.Paso(new Control(), DtSec);
            var propio = s.VehiculoPropio.GetComponent<DesgasteVisual>();
            return propio != null && propio.Tramo >= 2 ? null : s.Id + ": el vehiculo propio dañado no muestra desgaste";
        });

        [Coherencia("F4-DIS-02 moto: impacto, destruccion, recalentamiento y desgaste")]
        static string F4CursorMoto() => F4Cursor<MisionMoto>();
        [Coherencia("F4-DIS-03 lancha: impacto, destruccion, recalentamiento y desgaste")]
        static string F4CursorLancha() => F4Cursor<MisionLancha>();
        [Coherencia("F4-DIS-04 helicoptero: impacto, destruccion, recalentamiento y desgaste")]
        static string F4CursorArtillero() => F4Cursor<MisionArtillero>();

        static string F4Precarga<T>() where T : Secuencia => ConMision<T>(s =>
        {
            var propio = s.VehiculoPropio.GetComponent<DesgasteVisual>();
            if (propio == null || !propio.Armado) return s.Id + ": el vehiculo propio no precarga su desgaste";
            string falta = null; int vistos = 0;
            Volar(s, () =>
            {
                foreach (var b in s.Blancos)
                {
                    if (b.SinDesgaste || b.VidaBase < 4f) continue;
                    vistos++;
                    if (b.Desgaste == null || !b.Desgaste.Armado) falta = b.Tipo;
                }
                return falta != null;
            }, true, 120f);
            if (falta != null) return $"{s.Id}: '{falta}' entra al combate sin el desgaste armado";
            return vistos > 0 ? null : s.Id + ": no aparecio ningun vehiculo enemigo";
        });

        [Coherencia("F4-DIS-08 apuntar y soltar no deja a la vista el cubo pivote del arma")]
        static string F4CuboDelArma()
        {
            var go = new GameObject("Soldado");
            try
            {
                var pivote = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pivote.name = "WeaponVisual"; pivote.transform.SetParent(go.transform, false);
                var modelo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                modelo.name = "RealModel"; modelo.transform.SetParent(pivote.transform, false);
                var cubo = pivote.GetComponent<MeshRenderer>(); var arma = modelo.GetComponent<MeshRenderer>();
                cubo.enabled = false;
                var s = go.AddComponent<SP.Actors.Soldier>();
                s.SetBodyVisible(false, true);
                if (cubo.enabled || !arma.enabled) return $"apuntando: cubo {cubo.enabled}, arma {arma.enabled}";
                s.SetBodyVisible(true);
                return !cubo.enabled && arma.enabled ? null : $"al soltar: cubo {cubo.enabled}, arma {arma.enabled}";
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Coherencia("F4-DIS-07 secuencias: las piezas del desgaste se arman en la carga, no con el primer daño")]
        static string F4PrecargaDeSecuencias() => F4Precarga<MisionMoto>() ?? F4Precarga<MisionLancha>() ?? F4Precarga<MisionArtillero>();

        [Coherencia("F4-DIS-05 desgaste: manchas, humo, chispas y fuego por tramos, sin colisionadores ni basura")]
        static string F4Desgaste()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                go.transform.localScale = new Vector3(2f, 1.2f, 4f);
                var d = DesgasteVisual.De(go.transform);
                d.Poner(1f);
                if (go.transform.childCount != 0) return "sano no deberia crear piezas";
                float[] vida = { 0.65f, 0.45f, 0.28f, 0.1f };
                int m = 0;
                for (int i = 0; i < vida.Length; i++)
                {
                    d.Poner(vida[i]);
                    if (d.Tramo != i + 1) return $"vida {vida[i]}: tramo {d.Tramo}";
                    if (d.Activos("manchas") < m || d.Activos("manchas") == 0) return "las manchas no avanzan";
                    m = d.Activos("manchas");
                    if ((d.Activos("humo") > 0) != (i >= 1) || (d.Activos("chispas") > 0) != (i >= 2) || (d.Activos("llamas") > 0) != (i >= 3))
                        return $"vida {vida[i]}: humo {d.Activos("humo")}, chispas {d.Activos("chispas")}, llamas {d.Activos("llamas")}";
                }
                if (go.GetComponentsInChildren<Collider>(true).Length != 1) return "las piezas del desgaste tienen colisionador";
                var mancha = go.transform.Find(DesgasteVisual.Prefijo + "Mancha");
                if (mancha == null || mancha.GetComponent<MeshFilter>().sharedMesh != go.GetComponent<MeshFilter>().sharedMesh
                    || mancha.GetComponent<MeshRenderer>().sharedMaterial.shader.name != "SP/Hollin") return "las manchas no son la misma malla del casco con hollin";
                d.Animar(0.02f);
                long antes = System.GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 200; i++) d.Animar(0.02f);
                long basura = System.GC.GetAllocatedBytesForCurrentThread() - antes;
                if (basura > 0) return $"animar pide memoria ({basura} bytes en 200 cuadros)";
                d.Poner(0f);
                for (int i = 0; i < 100; i++) d.Animar(0.1f);
                if (d.Activos("llamas") != 0 || d.Activos("humo") == 0) return "la carcasa deberia dejar de arder y seguir humeando";
                if (DesgasteVisual.ParticulasVivas > DesgasteVisual.MaxHumo + DesgasteVisual.MaxFuego + DesgasteVisual.MaxChispas) return "se pasa del tope de particulas";
                d.Poner(1f);
                return d.Activos("manchas") + d.Activos("humo") + d.Activos("llamas") == 0 ? null : "reparado sigue con desgaste";
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Coherencia("F4-DIS-06 zombis en cooperativo: zoom con clic derecho y cursor con municion y marcas")]
        static string F4Zombis()
        {
            Sesion.Reiniciar();
            bool completado = ModoZombi.CapituloCompletado(1);
            var juego = BuilderZombiNivel1.Armar();
            try
            {
                juego.Armar(7);
                juego.Nivel.Automatico = true;
                float normal = juego.Camara.fieldOfView;
                juego.PedirZoom(true);
                for (int i = 0; i < 10; i++) juego.Presentar(0.05f);
                if (juego.Camara.fieldOfView > normal * 0.65f) return $"el zoom no acerca: {normal:0} -> {juego.Camara.fieldOfView:0}";
                juego.PedirZoom(false);
                for (int i = 0; i < 10; i++) juego.Presentar(0.05f);
                if (Mathf.Abs(juego.Camara.fieldOfView - normal) > 1f) return "al soltar no vuelve";
                var c = juego.Hud.Cursor;
                if (c == null || !c.Texto.Contains("/")) return "el cursor no muestra la municion";
                for (float t = 0f; t < 240f && c.Impactos == 0; t += 0.05f) juego.Avanzar(default, 0.05f);
                return c.Impactos > 0 ? null : "los tiros propios no marcan impacto";
            }
            finally
            {
                juego.Nivel.Desarmar();
                Infectado.Vivos.Clear();
                Sesion.Reiniciar();
                if (!completado) { PlayerPrefs.DeleteKey(ModoZombi.ClaveDeCapitulo(1)); PlayerPrefs.Save(); }
            }
        }
    }
}
