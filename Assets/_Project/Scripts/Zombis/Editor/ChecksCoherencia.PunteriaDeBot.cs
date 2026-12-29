using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Zombis;

namespace SP.EditorTools
{
    // ZOM-PUNTERIA-01: los bots de Sal Negra y de las olas no van y vienen entre dos infectados parejos ni tiemblan cuadro a cuadro
    // (pedido del usuario al ver el video v8). Cada situacion se corre con la regla vieja, escrita aca como referencia, y con la
    // nueva: la situacion tiene que hacer oscilar a la vieja y no a la nueva.
    public static partial class ChecksCoherencia
    {
        [Coherencia("ZOM-PUNTERIA-01")]
        static List<string> ZomPunteriaDeBot()
        {
            var f = new List<string>();

            // 1. Dos infectados parejos cuyo puntaje se cruza en cada mirada (una mirada cada 0,25 s; 40 miradas = 10 s).
            int actual = 0, cambios = 0, viejo = 0, cambiosViejos = 0;
            for (int i = 0; i < 40; i++)
            {
                float p0 = 10f + (i % 2 == 0 ? 0f : 0.6f), p1 = 10.3f;
                int mejorViejo = p0 <= p1 ? 0 : 1; if (i > 0 && mejorViejo != viejo) cambiosViejos++; viejo = mejorViejo;
                float pActual = actual == 0 ? p0 : p1, pOtro = actual == 0 ? p1 : p0;
                if (PunteriaDeBot.Desplaza(pOtro, pActual)) { actual = 1 - actual; cambios++; }
            }
            if (cambiosViejos < 30) f.Add($"la situacion no hace oscilar a la regla vieja ({cambiosViejos} cambios en 40 miradas): no prueba nada");
            if (cambios != 0) f.Add($"entre dos infectados parejos el bot cambia de blanco {cambios} veces en 10 s (debe ser 0)");

            // 2. Uno claramente mejor si desplaza; una presa agarrada (prioridad) desplaza a cualquiera y no la desplaza otra igual.
            if (!PunteriaDeBot.Desplaza(4f, 10f)) f.Add("un infectado a 4 m no desplaza al blanco que esta a 10 m");
            if (PunteriaDeBot.Desplaza(8f, 10f)) f.Add("un infectado apenas mas cerca (8 contra 10) desplaza al blanco");
            if (!PunteriaDeBot.Desplaza(-10f, 3f)) f.Add("el que tiene agarrado a un companero no desplaza al blanco comun");
            if (PunteriaDeBot.Desplaza(-10f, -10f)) f.Add("entre dos prioridades iguales el bot cambia de blanco");
            if (PunteriaDeBot.Desplaza(3f, -10f)) f.Add("un blanco comun desplaza al que tiene agarrado a un companero");

            // 3. El error de punteria se sostiene: en 20 s de video (12 cuadros por segundo) cambia unas 67 veces, no 239.
            var azar = new System.Random(7); var e = new PunteriaDeBot.Error();
            int renovaciones = 0; float antes = float.NaN, maximo = 0f; const float amplitud = 2f, dt = 1f / 12f;
            for (int i = 0; i < 240; i++)
            {
                float v = e.Dar(azar.NextDouble(), amplitud, dt);
                if (!float.IsNaN(antes) && !Mathf.Approximately(v, antes)) renovaciones++;
                antes = v; maximo = Mathf.Max(maximo, Mathf.Abs(v));
            }
            if (renovaciones > 85) f.Add($"el error de punteria cambia {renovaciones} veces en 240 cuadros (tiembla; debe ser a lo sumo cada {PunteriaDeBot.CadaCuanto:0.0} s)");
            if (renovaciones < 30) f.Add($"el error de punteria casi no se renueva ({renovaciones} veces en 20 s): el bot tiraria siempre desviado igual");
            if (maximo > amplitud + 0.001f) f.Add($"el error de punteria llega a {maximo:0.00} grados con {amplitud:0.0} de amplitud");
            if (maximo < amplitud * 0.6f) f.Add($"el error de punteria no pasa de {maximo:0.00} grados con {amplitud:0.0} de amplitud: el bot quedo mas preciso que antes");

            // 4. Los dos bots usan la regla (se mira el codigo que juega).
            foreach (var ruta in new[] { "Assets/_Project/Scripts/Zombis/BotZombi.cs", "Assets/_Project/Scripts/Zombis/Olas/BotDeOlas.cs" })
            {
                if (!File.Exists(ruta)) { f.Add("no esta " + ruta); continue; }
                string s = File.ReadAllText(ruta); string n = Path.GetFileNameWithoutExtension(ruta);
                if (!s.Contains("PunteriaDeBot.Umbral(")) f.Add(n + ": elige blanco sin preferir al que ya tiene");
                if (!s.Contains("errorDePunteria.Dar(azar.NextDouble()")) f.Add(n + ": no sostiene el error de punteria");
                if (s.Contains("(azar.NextDouble() * 2.0 - 1.0) *")) f.Add(n + ": vuelve a sortear el error de punteria en cada cuadro");
            }
            return f;
        }
    }
}
