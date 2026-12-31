using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Secuencias;

namespace SP.EditorTools
{
    // Dos defectos que aparecieron juntos con la semilla 876495681 del artillero (el tutorial jugado sortea la semilla en cada corrida):
    //  - el tutorial jugado hacia decidir al piloto una vez cada 0,1 s, y su mira gira lo de 1/30 s por decision: apuntaba a un tercio
    //    de su velocidad y perdia el convoy 23 veces seguidas en el mismo tramo (TOT-TUT-02B roja 1 corrida de 27);
    //  - a su ritmo normal el piloto experto pasa esa semilla sin caer, pero el piloto medio caia 8 veces seguidas en un mismo tramo y
    //    no terminaba nunca: un jugador promedio podia quedar volviendo al mismo punto de control sin fin.
    public static partial class ChecksCoherencia
    {
        // Fase 4: cambio lo que aparece en la mision y la 876495681 dejo de ser dura (0 caidas del piloto medio). La nueva salio de buscar
        // entre 60 al azar con el mismo criterio: experto 0 caidas, medio 5, y decidiendo cada 0,1 s tambien 5. La vieja sigue abajo.
        const int SemillaDura = 566150928;
        static readonly int[] SemillasConCaidasEnElTutorial = { SemillaDura, 876495681, 736202809, 708838221 };

        static (bool termina, int caidas, int seguidas) VolarArtillero(int semilla, bool medio, int pasos, float dt)
        {
            bool termina = false; int caidas = 0, seguidas = 0;
            ConMision<MisionArtillero>(s =>
            {
                if (medio) s.Piloto = Habilidad.Media;
                s.EmpezarConIntro(); s.TerminarCinematica();
                int punto = s.PuntoActual;
                for (float t = 0f; t < 900f && s.Fase != FaseDeSecuencia.Final && s.Fase != FaseDeSecuencia.Completada && s.Caidas < 14; t += dt * pasos)
                {
                    var c = new Control();
                    if (s.Fase == FaseDeSecuencia.Jugando) s.Pilotar(ref c);
                    for (int k = 0; k < pasos; k++)
                    {
                        s.Paso(c, dt);
                        // Lo que queda de racha justo al pasar cada punto de control (debe ser cero).
                        if (s.PuntoActual > punto) { punto = s.PuntoActual; seguidas = Mathf.Max(seguidas, s.CaidasSeguidas); }
                    }
                }
                termina = s.Fase == FaseDeSecuencia.Final || s.Fase == FaseDeSecuencia.Completada;
                caidas = s.Caidas;
                return null;
            }, semilla);
            return (termina, caidas, seguidas);
        }

        [Coherencia("TOT-SEC-RACHA una racha de caidas en el mismo tramo afloja al enemigo y la semilla dura se termina")]
        static List<string> SecuenciasRachaDeCaidas()
        {
            var f = new List<string>();
            for (int k = 0; k <= Secuencia.CaidasSinAlivio; k++)
                if (Secuencia.AlivioPorCaidas(k) != 1f) f.Add($"con {k} caidas seguidas ya afloja ({Secuencia.AlivioPorCaidas(k):0.00}): las dos primeras no deben cambiar nada");
            float tercera = Secuencia.AlivioPorCaidas(Secuencia.CaidasSinAlivio + 1);
            if (tercera >= 1f || tercera < 0.8f) f.Add($"la tercera caida seguida deja el dano en {tercera:0.00} (se espera un alivio chico, entre 0,80 y 1)");
            for (int k = 1; k < 40; k++)
            {
                if (Secuencia.AlivioPorCaidas(k) > Secuencia.AlivioPorCaidas(k - 1)) f.Add($"el alivio retrocede en la caida {k}");
                if (Secuencia.AlivioPorCaidas(k) < 0.5f) f.Add($"con {k} caidas el enemigo pega menos de la mitad ({Secuencia.AlivioPorCaidas(k):0.00})");
            }
            // Jugado: el piloto medio termina la semilla que antes lo dejaba cayendo sin fin, y sigue cayendo (no se regala).
            var medio = VolarArtillero(SemillaDura, true, 1, DtSec);
            Debug.Log($"[Secuencias] racha: artillero semilla {SemillaDura}, piloto medio: termina={medio.termina} caidas={medio.caidas}");
            if (!medio.termina) f.Add($"el piloto medio no termina la semilla {SemillaDura} (caidas {medio.caidas})");
            if (medio.caidas < 2) f.Add($"la semilla {SemillaDura} dejo de costarle al piloto medio (caidas {medio.caidas}): el alivio no debe actuar antes de la tercera caida seguida");
            if (medio.seguidas != 0) f.Add($"al pasar un punto de control la racha no vuelve a cero ({medio.seguidas})");
            if (medio.caidas > 6) f.Add($"el alivio no esta actuando: el piloto medio cae {medio.caidas} veces con la semilla {SemillaDura} (con alivio, 4)");
            // Con la adaptativa encendida el alivio no actua (no se suman dos ayudas); apagada, a la tercera caida seguida si.
            foreach (bool adaptativa in new[] { false, true })
            {
                float alivio = ConAdaptativa(adaptativa, () =>
                {
                    float a = -1f;
                    ConMision<MisionArtillero>(s =>
                    {
                        s.EmpezarConIntro(); s.TerminarCinematica();
                        for (float t = 0f; t < 900f && s.CaidasSeguidas <= Secuencia.CaidasSinAlivio; t += DtSec) s.Paso(new Control(), DtSec);   // sin tocar nada
                        a = s.CaidasSeguidas > Secuencia.CaidasSinAlivio ? s.Alivio : -1f;
                        return null;
                    }, SemillaDura);
                    return a;
                });
                if (alivio < 0f) f.Add("sin tocar nada no se llega a tres caidas seguidas: no se pudo medir el alivio");
                else if (adaptativa && alivio != 1f) f.Add($"con la adaptativa encendida el alivio por racha tambien actua ({alivio:0.00}): son dos ayudas a la vez");
                else if (!adaptativa && alivio >= 1f) f.Add("a la tercera caida seguida el enemigo sigue pegando igual");
            }
            // Las semillas de siempre no cambian: ahi nadie cae tres veces seguidas.
            var normal = VolarArtillero(100, true, 1, DtSec);
            if (!normal.termina || normal.caidas > 2) f.Add($"la semilla 100 cambio para el piloto medio: termina={normal.termina} caidas={normal.caidas}");
            return f;
        }

        [Coherencia("TOT-TUT-VEHICULO-RITMO el tutorial jugado deja decidir al piloto en cada paso de 1/30 s")]
        static List<string> TutorialDeVehiculoARitmo()
        {
            var f = new List<string>();
            float dt = 0.1f / JugarTutoriales.PasosDeVehiculo;
            if (Mathf.Abs(dt - 1f / 30f) > 1e-4f) f.Add($"el tutorial jugado da pasos de {dt:0.000} s; la mira del piloto esta hecha para 1/30 s por decision");
            string codigo = File.ReadAllText("Assets/_Project/Scripts/Tutorial/Modos/Editor/JugarTutoriales.cs");
            if (!codigo.Contains("s.Paso(c, Dt / PasosDeVehiculo)")) f.Add("JugarTutoriales.Vehiculo ya no avanza en pasos de Dt / PasosDeVehiculo");
            if (codigo.Contains("s.Paso(c, Dt * 0.5f); s.Paso(c, Dt * 0.5f);")) f.Add("JugarTutoriales.Vehiculo vuelve a dar dos pasos con una sola decision del piloto");
            foreach (int semilla in SemillasConCaidasEnElTutorial)
            {
                var bien = VolarArtillero(semilla, false, 1, dt);
                Debug.Log($"[Secuencias] tutorial a ritmo: artillero semilla {semilla}: termina={bien.termina} caidas={bien.caidas}");
                if (!bien.termina || bien.caidas > 0) f.Add($"semilla {semilla}: el piloto del tutorial, a su ritmo, no la pasa limpio (termina={bien.termina}, caidas={bien.caidas})");
            }
            // Referencia: la forma vieja (una decision cada dos pasos de 0,05 s) con la semilla dura caia tres veces o mas.
            var vieja = VolarArtillero(SemillaDura, false, 2, 0.05f);
            if (vieja.caidas < 3) f.Add($"la referencia cambio: decidiendo cada 0,1 s la semilla {SemillaDura} ya no hace caer al piloto ({vieja.caidas}); revisar que esta prueba siga midiendo algo");
            return f;
        }
    }
}
