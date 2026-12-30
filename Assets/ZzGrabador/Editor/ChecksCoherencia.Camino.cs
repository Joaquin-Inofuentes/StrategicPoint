using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.EditorTools
{
    // GRAB-CAMINO-01: el piloto de grabacion no gira 180 grados cuadro por medio al seguir su camino (video v9, Operacion).
    //
    // Se simula al piloto a su velocidad real con modo dios (34 m/s corriendo, 5 m/s caminando, 12 cuadros por segundo) sobre
    // tres caminos, con la regla vieja (escrita aca como referencia: esquina alcanzada solo a menos de 0,8 m, siempre corriendo)
    // y con CaminoDelPiloto. La prueba exige que el camino HAGA ir y venir a la regla vieja (si no, no prueba nada) y que con la
    // nueva no haya ninguna media vuelta y se llegue.
    public static partial class ChecksCoherencia
    {
        const float PasoCorriendoDelPiloto = 34f / 12f, PasoCaminandoDelPiloto = 5f / 12f;

        // 'mediasVueltas': cuadros en que se gira mas de 120 grados habiendo girado mas de 120 en el cuadro anterior.
        static void SimularCamino(bool nueva, Vector3[] cs, Vector3 meta, int cuadros, out int mediasVueltas, out float falta, out int llegoEn)
        {
            var pos = cs[0]; int esquina = 1; mediasVueltas = 0; llegoEn = -1;
            var d0 = cs[1] - cs[0]; float rumbo = Mathf.Atan2(d0.x, d0.z) * Mathf.Rad2Deg, giroAntes = 0f;
            for (int i = 0; i < cuadros; i++)
            {
                if (CaminoDelPiloto.DistanciaEnElPlano(meta, pos) <= 2.5f) { llegoEn = i; break; }   // como Grabador.Nivel: a 2,5 m de la meta deja de caminar
                Vector3 sig; bool correr = true;
                if (nueva)
                {
                    esquina = CaminoDelPiloto.Esquina(cs, esquina, pos);
                    if (CaminoDelPiloto.Terminado(cs, esquina, pos)) { sig = meta; correr = CaminoDelPiloto.DistanciaEnElPlano(meta, pos) > PasoCorriendoDelPiloto * CaminoDelPiloto.MargenDePaso; }
                    else { sig = cs[esquina]; correr = CaminoDelPiloto.Correr(cs, esquina, pos, PasoCorriendoDelPiloto); }
                }
                else
                {
                    while (esquina < cs.Length - 1 && CaminoDelPiloto.DistanciaEnElPlano(cs[esquina], pos) < 0.8f) esquina++;
                    sig = cs[esquina];
                }
                var d = sig - pos; d.y = 0f;
                if (d.magnitude <= 0.15f) continue;
                float nuevoRumbo = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, giro = Mathf.DeltaAngle(rumbo, nuevoRumbo);
                if (Mathf.Abs(giro) > 120f && Mathf.Abs(giroAntes) > 120f) mediasVueltas++;
                giroAntes = giro; rumbo = nuevoRumbo;
                pos += d.normalized * (correr ? PasoCorriendoDelPiloto : PasoCaminandoDelPiloto);
            }
            falta = CaminoDelPiloto.DistanciaEnElPlano(meta, pos);
        }

        [Coherencia("GRAB-CAMINO-01")]
        static List<string> GrabCaminoSinMediaVuelta()
        {
            var f = new List<string>();
            Vector3 V(float x, float z) => new Vector3(x, 0f, z);
            const int cuadros = 240;   // 20 s de video

            // A. Esquinas en angulo recto (pasillos del centro de datos, la plaza de la mansion). Corriendo a 2,83 m por cuadro se cae a
            //    1,5 m antes de la primera esquina y a 1,3 m despues: nunca a menos de 0,8.
            var a = new[] { V(0, 0), V(10, 0), V(10, 10), V(1, 10.5f) };
            SimularCamino(false, a, a[3], cuadros, out int mvVieja, out float faltaVieja, out _);
            SimularCamino(true, a, a[3], cuadros, out int mv, out float falta, out int llego);
            if (mvVieja < 100 || faltaVieja < 10f) f.Add($"A: el camino no hace ir y venir a la regla vieja ({mvVieja} medias vueltas, queda a {faltaVieja:0.0} m): no prueba nada");
            if (mv != 0) f.Add($"A: {mv} medias vueltas en {cuadros} cuadros con esquinas en angulo recto (debe ser 0)");
            if (llego < 0) f.Add($"A: no llega en {cuadros} cuadros (queda a {falta:0.0} m)");
            else if (llego > 48) f.Add($"A: tarda {llego} cuadros en 29 m de camino (debe ser 48 o menos: se camina solo el ultimo tramo antes de cada esquina)");

            // B. Curva suave: no se frena, y la esquina que se pasa de largo queda pasada.
            var b = new[] { V(0, 0), V(10, 0), V(20, 3), V(30, 3) };
            SimularCamino(true, b, b[3], cuadros, out mv, out falta, out llego);
            if (mv != 0) f.Add($"B: {mv} medias vueltas en una curva suave (debe ser 0)");
            if (llego < 0 || llego > 16) f.Add($"B: en una curva suave tarda {llego} cuadros (corriendo sin frenar son 11; debe ser 16 o menos)");

            // C. La meta se movio y el camino (se recalcula una vez por segundo) termina 8 m antes: al final del camino se sigue hacia la
            //    meta. La regla vieja volvia a buscar la ultima esquina, ida y vuelta.
            var c = new[] { V(0, 0), V(10, 0) };
            SimularCamino(false, c, V(18, 0), 24, out mvVieja, out _, out _);
            SimularCamino(true, c, V(18, 0), 24, out mv, out falta, out llego);
            if (mvVieja < 10) f.Add($"C: el camino corto no hace ir y venir a la regla vieja ({mvVieja} medias vueltas)");
            if (mv != 0 || llego < 0) f.Add($"C: con la meta mas alla del camino hay {mv} medias vueltas y queda a {falta:0.0} m (debe ser 0 y llegar)");

            // D. Una esquina con las mismas coordenadas en otro piso (escalera de la mansion) no se da por pasada desde abajo.
            var e = new[] { new Vector3(0, 0, 0), new Vector3(10, 0, 0), new Vector3(0, 6.5f, 0), new Vector3(10, 6.5f, 0) };
            if (CaminoDelPiloto.Pasada(e, 2, new Vector3(-1f, 0.8f, 0f))) f.Add("D: una esquina del piso de arriba se da por pasada desde el de abajo");
            if (!CaminoDelPiloto.Pasada(e, 1, new Vector3(11f, 0.8f, 0f))) f.Add("D: una esquina del mismo piso que quedo atras no se da por pasada");

            // El piloto de niveles usa esta regla: se mira el codigo que juega en los clips.
            string ruta = "Assets/ZzGrabador/Grabador.cs";
            if (!File.Exists(ruta)) { f.Add("no esta " + ruta); return f; }
            string s = File.ReadAllText(ruta);
            int i0 = s.IndexOf("IEnumerator Nivel()", StringComparison.Ordinal), i1 = i0 < 0 ? -1 : s.IndexOf("Log($\"Nivel terminado", i0, StringComparison.Ordinal);
            if (i0 < 0 || i1 < 0) { f.Add("no encuentro el piloto de niveles en Grabador.cs"); return f; }
            string nivel = s.Substring(i0, i1 - i0);
            if (!nivel.Contains("CaminoDelPiloto.Esquina(")) f.Add("el piloto de niveles sigue las esquinas sin CaminoDelPiloto");
            if (!nivel.Contains("CaminoDelPiloto.Correr(")) f.Add("el piloto de niveles llega corriendo a las esquinas cerradas");
            if (nivel.Contains("Teclas(caminar, Key.W, Key.LeftShift)")) f.Add("el piloto de niveles corre siempre que camina");
            return f;
        }
    }
}
