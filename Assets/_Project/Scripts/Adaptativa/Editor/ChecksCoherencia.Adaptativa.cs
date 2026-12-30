using System.Collections.Generic;
using System.Text;
using UnityEngine;
using SP.Adaptativa;
using SP.Core;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Jugador simulado: mas cantidad, agresividad y punteria le hacen mas dano; la ayuda se lo reduce. 'habilidad' 0..1.
        sealed class JugadorSimulado
        {
            public float Habilidad, Vida = 1f, SinDano;
            readonly System.Random azar;
            readonly float ruido;
            public JugadorSimulado(float habilidad, float ruido, int semilla) { Habilidad = habilidad; this.ruido = ruido; azar = new System.Random(semilla); }
            float Ruido() => ((float)azar.NextDouble() * 2f - 1f) * ruido;

            public Muestra Jugar(Factores f)
            {
                float presion = f.Cantidad * f.Agresividad * f.Punteria / f.Ayuda;
                float dano = Mathf.Max(0f, 0.9f * presion * (1f - Habilidad) + Ruido());
                int caidas = 0;
                float fin = Vida - dano + 0.35f;   // cura entre combates
                if (fin <= 0f) { caidas = 1; fin = 1f; }
                float media = Mathf.Clamp01((Vida + Mathf.Clamp01(Vida - dano)) * 0.5f);
                Vida = Mathf.Clamp01(fin);
                SinDano = dano < 0.05f ? SinDano + 10f : 0f;
                return new Muestra
                {
                    Vida = media, Caidas = caidas, Tiros = 40, Aciertos = Mathf.RoundToInt(40 * Mathf.Clamp01(0.05f + 0.45f * Habilidad + Ruido() * 0.3f)),
                    SegundosSinDano = SinDano, Recursos = Mathf.Clamp01(0.2f + 0.6f * Habilidad),
                };
            }
        }

        static List<float> Simular(ControladorAdaptativo c, JugadorSimulado j, int periodos)
        {
            var niveles = new List<float>();
            for (int i = 0; i < periodos; i++) { c.Evaluar(j.Jugar(ControladorAdaptativo.De(c.Nivel))); niveles.Add(c.Nivel); }
            return niveles;
        }

        [Coherencia("TOT-DDA-MODELO-CONVERGE")]
        static string DificultadAdaptativaConverge()
        {
            var fallas = new StringBuilder();
            var finales = new List<float>();
            foreach (float habilidad in new[] { 0.15f, 0.4f, 0.55f, 0.7f, 0.95f })
                foreach (float ruido in new[] { 0f, 0.1f })
                    foreach (int semilla in new[] { 1, 7, 23 })
                    {
                        var c = new ControladorAdaptativo();
                        var n = Simular(c, new JugadorSimulado(habilidad, ruido, semilla), 240);
                        float min = 1f, max = -1f, media = 0f, recorrido = 0f, pasoMayor = 0f, paso = 0f;
                        int giros = 0, direccion = 0;
                        for (int i = 0; i < n.Count; i++)
                        {
                            paso = n[i] - (i > 0 ? n[i - 1] : 0f);
                            pasoMayor = Mathf.Max(pasoMayor, Mathf.Abs(paso));
                            if (i < n.Count - 80) continue;
                            min = Mathf.Min(min, n[i]); max = Mathf.Max(max, n[i]); media += n[i] / 80f; recorrido += Mathf.Abs(paso);
                            if (Mathf.Abs(paso) > 0.001f) { int d = paso > 0f ? 1 : -1; if (direccion != 0 && d != direccion) giros++; direccion = d; }
                        }
                        string caso = $"habilidad {habilidad} ruido {ruido} semilla {semilla}";
                        if (pasoMayor > ControladorAdaptativo.PasoMaximo + 1e-4f) fallas.Append($"{caso}: paso {pasoMayor}; ");
                        if (min < -1f || max > 1f) fallas.Append($"{caso}: fuera de limites; ");
                        if (max - min > 0.3f) fallas.Append($"{caso}: oscila entre {min:0.00} y {max:0.00}; ");
                        if (recorrido > 1.2f || giros > 12) fallas.Append($"{caso}: no se asienta (recorrido {recorrido:0.00}, {giros} giros); ");
                        if (ruido == 0f && semilla == 1) { finales.Add(media); Debug.Log($"[Adaptativa] simulado {caso}: nivel {media:0.00} [{min:0.00}, {max:0.00}] en los ultimos 80 periodos"); }
                        else Debug.Log($"[Adaptativa] simulado {caso}: nivel {media:0.00} [{min:0.00}, {max:0.00}] recorrido {recorrido:0.00} giros {giros}");
                    }
            for (int i = 1; i < finales.Count; i++) if (finales[i] < finales[i - 1] - 0.05f) fallas.Append($"a mas habilidad menos nivel ({finales[i - 1]:0.00} -> {finales[i]:0.00}); ");
            if (finales[0] > -0.2f) fallas.Append($"al jugador flojo no le baja ({finales[0]:0.00}); ");
            if (finales[finales.Count - 1] < 0.5f) fallas.Append($"al jugador fuerte no le sube ({finales[finales.Count - 1]:0.00}); ");
            return fallas.ToString();
        }

        [Coherencia("TOT-DDA-MODELO-CAMBIO")]
        static string DificultadAdaptativaSigueAlJugador()
        {
            var c = new ControladorAdaptativo();
            var j = new JugadorSimulado(0.9f, 0f, 3);
            Simular(c, j, 120);
            float fuerte = c.Nivel;
            j.Habilidad = 0.2f;
            var n = Simular(c, j, 120);
            if (fuerte < 0.4f || c.Nivel > -0.2f) return $"no sigue el cambio: {fuerte:0.00} -> {c.Nivel:0.00}";
            if (n[2] < fuerte - 3f * ControladorAdaptativo.PasoMaximo - 1e-4f) return "salto brusco al cambiar el jugador";
            return null;
        }

        [Coherencia("TOT-DDA-APAGADA")]
        static string DificultadAdaptativaApagada()
        {
            bool tenia = PlayerPrefs.HasKey(Adaptacion.Clave); int previo = PlayerPrefs.GetInt(Adaptacion.Clave, 1);
            bool activaPrevia = Dificultad.Activa, habilitada = DificultadAdaptativa.Habilitada;
            var nivelPrevio = Dificultad.Forzada;
            try
            {
                Dificultad.Activa = true; Dificultad.Forzada = NivelDificultad.Medio;
                Adaptacion.ForzadaEnBatch = true; Adaptacion.Activada = true;
                var mal = new Muestra { Vida = 0.05f, Caidas = 2, Tiros = 30, Aciertos = 1, Recursos = 0f };
                for (int i = 0; i < 40; i++) Adaptacion.Evaluar("prueba", mal);
                if (Adaptacion.Cantidad != 1f) return "la cantidad cambio en medio de la pelea";
                Adaptacion.EntreEncuentros();
                if (Adaptacion.Cantidad > 0.78f || Adaptacion.Ayuda < 1.3f || Dificultad.Cantidad(20) != 15) return $"encendida no aplica: {Adaptacion.Actual}, oleada {Dificultad.Cantidad(20)}";
                Adaptacion.Activada = false;
                if (Dificultad.Cantidad(20) != 20 || Adaptacion.Ayuda != 1f || Adaptacion.Agresividad != 1f || Adaptacion.Punteria != 1f || Adaptacion.Cantidad != 1f || Adaptacion.Dano != 1f)
                    return "apagada sigue tocando la dificultad fija";
                return null;
            }
            finally
            {
                Adaptacion.ForzadaEnBatch = false; Adaptacion.Reiniciar();
                if (tenia) PlayerPrefs.SetInt(Adaptacion.Clave, previo); else PlayerPrefs.DeleteKey(Adaptacion.Clave);
                Adaptacion.OlvidarAjuste();
                DificultadAdaptativa.Habilitada = habilitada; Dificultad.Activa = activaPrevia; Dificultad.Forzada = nivelPrevio;
            }
        }
    }
}
