using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Mision;

namespace SP.EditorTools
{
    // n1 de la campana se perdia a veces en la fase Escapar: el civil rescatado quedaba parado contra un objeto y nadie lo movia.
    public static partial class ChecksCoherencia
    {
        // Auditoria A17 (alto 2): al civil trabado se lo corria 3 m de golpe aunque el jugador lo estuviera mirando, y sin camino por la
        // malla, en linea recta. La regla y la mirada de la camara, ejecutadas (camara y pared de verdad).
        [Coherencia("TOT-MIS-CIVIL-A-LA-VISTA")]
        static List<string> CivilALaVista()
        {
            var f = new List<string>();
            if (VigiaDeRezago.Decidir(true, true, false) != VigiaDeRezago.Remedio.RepetirLaOrden) f.Add("a la vista del jugador se lo corre de golpe");
            if (VigiaDeRezago.Decidir(false, false, false) != VigiaDeRezago.Remedio.RepetirLaOrden) f.Add("sin camino por la malla se lo corre igual");
            if (VigiaDeRezago.Decidir(false, true, false) != VigiaDeRezago.Remedio.Correr) f.Add("fuera de la vista y con camino no se lo corre: el trabado se queda trabado");
            if (VigiaDeRezago.Decidir(false, true, true) != VigiaDeRezago.Remedio.Nada || VigiaDeRezago.Decidir(true, false, true) != VigiaDeRezago.Remedio.Nada)
                f.Add("caido o subido a un vehiculo se lo mueve igual");

            var camGo = new GameObject("camara_de_prueba"); GameObject pared = null;
            try
            {
                var cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 60f; cam.aspect = 16f / 9f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 200f;
                camGo.transform.SetPositionAndRotation(new Vector3(500f, 301.5f, 500f), Quaternion.identity);   // lejos de todo lo de la escena abierta
                Vector3 delante = new Vector3(500f, 301f, 512f), detras = new Vector3(500f, 301f, 488f), alCostado = new Vector3(540f, 301f, 505f);
                Physics.SyncTransforms();
                if (!VigiaDeRezago.LoVe(cam, delante)) f.Add("un punto a 12 m, delante y sin nada en el medio, figura como no visto");
                if (VigiaDeRezago.LoVe(cam, detras)) f.Add("un punto a la espalda de la camara figura como visto");
                if (VigiaDeRezago.LoVe(cam, alCostado)) f.Add("un punto fuera del cuadro figura como visto");
                if (VigiaDeRezago.LoVe(null, delante)) f.Add("sin camara figura como visto");
                pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pared.transform.position = new Vector3(500f, 301f, 506f); pared.transform.localScale = new Vector3(8f, 6f, 0.4f);
                Physics.SyncTransforms();
                if (VigiaDeRezago.LoVe(cam, delante)) f.Add("con una pared en el medio el punto figura como visto");
                // El propio cuerpo no tapa: un obstaculo pegado al punto (a menos del margen) no cuenta.
                pared.transform.position = new Vector3(500f, 301f, 511.5f); pared.transform.localScale = new Vector3(0.6f, 1.8f, 0.6f);
                Physics.SyncTransforms();
                if (!VigiaDeRezago.LoVe(cam, delante)) f.Add("el cuerpo que se mira tapa su propio punto");
            }
            finally
            {
                Object.DestroyImmediate(camGo);
                if (pared != null) Object.DestroyImmediate(pared);
            }

            string codigo = File.ReadAllText("Assets/_Project/Scripts/Mision/MisionDirector.cs");
            if (!codigo.Contains("VigiaDeRezago.Decidir(aLaVista, hayCamino, conMotivo)")) f.Add("DestrabarCivil no decide con la regla");
            if (codigo.Contains("Vector3.MoveTowards(desde, hacia, VigiaDeRezago.Corrida)")) f.Add("DestrabarCivil conserva la recta de respaldo");
            return f;
        }

        [Coherencia("TOT-MIS-CIVIL-TRABADO el civil que sigue y no avanza se corre por el camino; el que avanza o esta cerca, no")]
        static List<string> CivilTrabado()
        {
            var f = new List<string>();
            const float dt = 0.1f;
            Vector3 lejos = new Vector3(0f, 0f, 20f), civil = Vector3.zero;

            // Quieto y lejos: avisa justo al cumplir la ventana, y de nuevo una ventana despues (no en cada cuadro).
            var v = new VigiaDeRezago();
            int avisos = 0; float primero = -1f, segundo = -1f;
            for (int i = 1; i <= 200; i++)
                if (v.Tick(civil, lejos, dt)) { avisos++; if (primero < 0f) primero = i * dt; else if (segundo < 0f) segundo = i * dt; }
            if (primero < VigiaDeRezago.Segundos || primero > VigiaDeRezago.Segundos + 0.3f) f.Add($"quieto y lejos: el primer aviso llega a los {primero:0.0} s (se espera a los {VigiaDeRezago.Segundos:0})");
            if (segundo - primero < VigiaDeRezago.Segundos - 0.2f) f.Add($"el segundo aviso llega {segundo - primero:0.0} s despues del primero: avisa de mas");
            if (avisos != 3) f.Add($"en 20 s quieto y lejos avisa {avisos} veces (se esperan 3)");

            // Vibra en el lugar (menos que el radio de quieto): sigue contando como trabado.
            v = new VigiaDeRezago(); avisos = 0;
            for (int i = 1; i <= 100; i++) if (v.Tick(new Vector3(Mathf.Sin(i) * 0.2f, 0f, 0f), lejos, dt)) avisos++;
            if (avisos == 0) f.Add("vibrando 0,2 m en el lugar durante 10 s no avisa");

            // Camina despacio (0,5 m/s): avanza, no esta trabado.
            v = new VigiaDeRezago(); avisos = 0;
            for (int i = 1; i <= 200; i++) if (v.Tick(new Vector3(0f, 0f, i * dt * 0.5f - 60f), lejos, dt)) avisos++;
            if (avisos != 0) f.Add($"caminando a 0,5 m/s avisa {avisos} veces");

            // Quieto pero junto al jugador: es estar con el, no trabado.
            v = new VigiaDeRezago(); avisos = 0;
            for (int i = 1; i <= 200; i++) if (v.Tick(civil, new Vector3(0f, 0f, VigiaDeRezago.DistanciaMinima - 0.5f), dt)) avisos++;
            if (avisos != 0) f.Add($"quieto a {VigiaDeRezago.DistanciaMinima - 0.5f:0.0} m del jugador avisa {avisos} veces");

            // Quieto 5 s, se mueve 2 m, quieto 5 s: la cuenta vuelve a empezar.
            v = new VigiaDeRezago(); avisos = 0;
            for (int i = 1; i <= 50; i++) if (v.Tick(civil, lejos, dt)) avisos++;
            for (int i = 1; i <= 50; i++) if (v.Tick(new Vector3(2f, 0f, 0f), lejos, dt)) avisos++;
            if (avisos != 0) f.Add("dos tramos de 5 s separados por un avance de 2 m cuentan como uno de 10");

            // El punto a 3 m por el camino dobla la esquina; un camino mas corto termina en su final.
            var ruta = new[] { Vector3.zero, new Vector3(2f, 0f, 0f), new Vector3(2f, 0f, 5f) };
            var p = VigiaDeRezago.PuntoEnLaRuta(ruta, 3f);
            if (Vector3.Distance(p, new Vector3(2f, 0f, 1f)) > 0.01f) f.Add($"a 3 m por un camino con esquina a los 2 m da {p} (se espera (2, 0, 1))");
            p = VigiaDeRezago.PuntoEnLaRuta(ruta, 30f);
            if (Vector3.Distance(p, ruta[2]) > 0.01f) f.Add($"mas alla del final del camino da {p}");

            // La mision lo usa en el escape, despues de dar la orden de seguir.
            string codigo = File.ReadAllText("Assets/_Project/Scripts/Mision/MisionDirector.cs");
            int escapar = codigo.IndexOf("void TickEscapar(float dt)", System.StringComparison.Ordinal);
            int seguir = escapar < 0 ? -1 : codigo.IndexOf("SeguirAlJugador();", escapar, System.StringComparison.Ordinal);
            int destrabar = seguir < 0 ? -1 : codigo.IndexOf("DestrabarCivil(dt);", seguir, System.StringComparison.Ordinal);
            if (destrabar < 0 || destrabar - seguir > 80) f.Add("TickEscapar no llama a DestrabarCivil despues de SeguirAlJugador");
            if (!codigo.Contains("rezagoDelCivil.Tick(")) f.Add("DestrabarCivil no consulta al vigia");
            return f;
        }
    }
}
