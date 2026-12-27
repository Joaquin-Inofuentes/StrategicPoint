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

        [Coherencia("TOT-DDA-CONVERGE")]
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

        [Coherencia("TOT-DDA-CAMBIO")]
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
                if (Adaptacion.Cantidad > 0.76f || Adaptacion.Ayuda < 1.34f || Dificultad.Cantidad(20) != 15) return $"encendida no aplica: {Adaptacion.Actual}, oleada {Dificultad.Cantidad(20)}";
                Adaptacion.Activada = false;
                if (Dificultad.Cantidad(20) != 20 || Adaptacion.Ayuda != 1f || Adaptacion.Agresividad != 1f || Adaptacion.Punteria != 1f || Adaptacion.Cantidad != 1f || Adaptacion.Dano != 1f)
                    return "apagada sigue tocando la dificultad fija";
                return null;
            }
            finally
            {
                Adaptacion.ForzadaEnBatch = false; Adaptacion.Reiniciar();
                if (tenia) PlayerPrefs.SetInt(Adaptacion.Clave, previo); else PlayerPrefs.DeleteKey(Adaptacion.Clave);
                DificultadAdaptativa.Habilitada = habilitada; Dificultad.Activa = activaPrevia; Dificultad.Forzada = nivelPrevio;
            }
        }

        // Encuentro simulado: escuadra contra tandas. Bot = punteria, cobertura y segundos de reaccion. Las cinco palancas entran como en el juego.
        struct Bot { public string Nombre; public float Punteria, Cobertura; public int Reaccion; }
        static readonly Bot[] Bots =
        {
            new Bot { Nombre = "novato", Punteria = 0.25f, Cobertura = 0.3f, Reaccion = 2 },
            new Bot { Nombre = "medio", Punteria = 0.35f, Cobertura = 0.45f, Reaccion = 2 },
            new Bot { Nombre = "experto", Punteria = 0.55f, Cobertura = 0.7f, Reaccion = 1 },
        };

        sealed class Partida
        {
            public float VidaAlTerminar, Ganados, MayorCambioDeSentidoPorMinuto;
            public bool EnLimites = true;
            public readonly List<float> Niveles = new List<float>();
        }

        static Partida Encuentros(Bot bot, bool adaptativa, int semilla)
        {
            var azar = new System.Random(semilla);
            float Entre(float a, float b) => a + (b - a) * (float)azar.NextDouble();
            var c = new ControladorAdaptativo();
            var p = new Partida();
            float vida = 1f, nivelDeCantidad = 0f, sumaVida = 0f, dano = 0f, proxima = 10f;
            int muestras = 0, caidas = 0, tiros = 0, aciertos = 0, t = 0, sinDano = 0, perdidos = 0, direccion = 0;
            var giros = new List<int>();
            const int Total = 16, Descartados = 6;

            bool Paso(int vivos, bool dispara)
            {
                var f = adaptativa ? ControladorAdaptativo.De(c.Nivel) : Factores.Neutros;
                float golpe = vivos > 0 ? Mathf.Min(vivos, 5f * f.Agresividad) * 0.008f * (1f - bot.Cobertura) * f.Dano * f.Punteria * Entre(0.6f, 1.4f) : 0f;
                vida -= golpe; dano += golpe; t++;
                sinDano = golpe > 0f ? 0 : sinDano + 1;
                bool cayo = vida <= 0f;
                if (cayo) caidas++;
                sumaVida += Mathf.Max(0f, vida); muestras++;
                if (dispara) { tiros += 8; for (int i = 0; i < 8; i++) if (azar.NextDouble() < bot.Punteria) aciertos++; }
                if (t >= proxima)
                {
                    if (adaptativa && (tiros > 0 || sinDano < 10))
                    {
                        float antes = c.Nivel;
                        float cambio = c.Evaluar(new Muestra { Vida = sumaVida / muestras, Caidas = caidas, Tiros = tiros, Aciertos = aciertos, SegundosSinDano = sinDano, Recursos = -1f, DanoPorMinuto = dano * 60f / muestras });
                        if (Mathf.Abs(c.Nivel) > 1f || Mathf.Abs(cambio) > ControladorAdaptativo.PasoMaximo + 1e-4f) p.EnLimites = false;
                        if (!Mathf.Approximately(c.Nivel, antes))
                        {
                            int d = c.Nivel > antes ? 1 : -1;
                            if (direccion != 0 && d != direccion) giros.Add(t);
                            direccion = d;
                        }
                        p.Niveles.Add(c.Nivel);
                    }
                    sumaVida = dano = 0f; muestras = caidas = tiros = aciertos = 0; proxima = t + 10;
                }
                return cayo;
            }

            for (int e = 0; e < Total; e++)
            {
                vida = Mathf.Min(1f, vida + 0.5f * (adaptativa ? ControladorAdaptativo.De(c.Nivel).Ayuda : 1f));
                for (int i = 0; i < 12; i++) Paso(0, false);
                nivelDeCantidad = c.Nivel;
                float quedan = Mathf.RoundToInt(10 * (adaptativa ? ControladorAdaptativo.De(nivelDeCantidad).Cantidad : 1f));
                bool perdio = false;
                for (int s = 1; quedan > 0f && !perdio; s++)
                {
                    bool dispara = s > bot.Reaccion;
                    if (dispara) quedan -= bot.Punteria * 1.5f * Entre(0.7f, 1.3f);
                    perdio = Paso(Mathf.CeilToInt(Mathf.Max(0f, quedan)), dispara);
                }
                if (perdio) perdidos++;
                if (e >= Descartados) p.VidaAlTerminar += Mathf.Max(0f, vida) / (Total - Descartados);
                if (perdio) vida = 1f;
            }
            p.Ganados = (float)(Total - perdidos) / Total;
            foreach (int g in giros) p.MayorCambioDeSentidoPorMinuto = Mathf.Max(p.MayorCambioDeSentidoPorMinuto, giros.FindAll(x => x >= g && x < g + 60).Count);
            return p;
        }

        static List<Partida> Diez(Bot bot, bool adaptativa)
        {
            var l = new List<Partida>();
            for (int s = 0; s < 10; s++) l.Add(Encuentros(bot, adaptativa, s));
            float vida = 0f, ganados = 0f; foreach (var p in l) { vida += p.VidaAlTerminar / 10f; ganados += p.Ganados / 10f; }
            Debug.Log($"[Adaptativa] simulado {bot.Nombre} {(adaptativa ? "prendida" : "apagada")}: vida al terminar {vida:0.00}, encuentros ganados {ganados * 100f:0}%, en banda {l.FindAll(p => p.VidaAlTerminar >= 0.35f && p.VidaAlTerminar <= 0.75f).Count}/10");
            return l;
        }

        static float Media(List<Partida> l, System.Func<Partida, float> f) { float s = 0f; foreach (var p in l) s += f(p); return s / l.Count; }

        [Coherencia("TOT-DDA-ACERCA")]
        static string DificultadAdaptativaAcerca()
        {
            float sin = Media(Diez(Bots[2], false), p => p.VidaAlTerminar) - Media(Diez(Bots[0], false), p => p.VidaAlTerminar);
            float con = Media(Diez(Bots[2], true), p => p.VidaAlTerminar) - Media(Diez(Bots[0], true), p => p.VidaAlTerminar);
            Debug.Log($"[Adaptativa] distancia novato-experto: {sin:0.00} apagada, {con:0.00} prendida");
            return Mathf.Abs(con) <= 0.6f * sin ? null : $"solo se acerca de {sin:0.00} a {con:0.00}";
        }

        [Coherencia("TOT-DDA-BANDA")]
        static string DificultadAdaptativaBanda()
        {
            var fallas = "";
            foreach (var bot in Bots)
            {
                int dentro = Diez(bot, true).FindAll(p => p.VidaAlTerminar >= 0.35f && p.VidaAlTerminar <= 0.75f).Count;
                if (dentro < 8) fallas += $"{bot.Nombre}: {dentro}/10 en banda; ";
            }
            return fallas;
        }

        [Coherencia("TOT-DDA-ESTABLE")]
        static string DificultadAdaptativaEstable()
        {
            var fallas = "";
            foreach (var bot in Bots)
                foreach (var p in Diez(bot, true))
                {
                    if (!p.EnLimites) fallas += $"{bot.Nombre}: fuera de limites o paso; ";
                    if (p.MayorCambioDeSentidoPorMinuto > 2f) fallas += $"{bot.Nombre}: {p.MayorCambioDeSentidoPorMinuto} cambios de sentido en un minuto; ";
                }
            return fallas;
        }

        [Coherencia("TOT-DDA-JUSTA")]
        static string DificultadAdaptativaJusta()
        {
            float sin = Media(Diez(Bots[2], false), p => p.Ganados), con = Media(Diez(Bots[2], true), p => p.Ganados);
            return con >= sin - 0.1f ? null : $"el experto pasa de ganar {sin * 100f:0}% a {con * 100f:0}%";
        }
    }
}
