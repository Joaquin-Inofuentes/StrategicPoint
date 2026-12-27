using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using SP.Sonido;
using SP.Presentation;

namespace SP.EditorTools
{
    // Audio de los modos nuevos (TOT-AUD-*).
    public static partial class ChecksCoherencia
    {
        const float TechoAud = 0.891f;   // -1 dBFS

        static float[] DatosAud(AudioClip c)
        {
            var d = new float[c.samples * c.channels];
            c.GetData(d, 0);
            return d;
        }

        static void RevisarClipAud(string nombre, AudioClip c, List<string> fallas)
        {
            if (c == null) { fallas.Add(nombre + ": sin clip"); return; }
            var d = DatosAud(c);
            float pico = 0f;
            double suma = 0;
            foreach (var v in d)
            {
                if (float.IsNaN(v) || float.IsInfinity(v)) { fallas.Add(nombre + ": muestras no finitas"); return; }
                pico = Mathf.Max(pico, Mathf.Abs(v));
                suma += v;
            }
            if (pico > TechoAud) fallas.Add($"{nombre}: pico {20f * Mathf.Log10(pico):F2} dBFS");
            if (pico < 0.05f) fallas.Add($"{nombre}: casi mudo (pico {pico:F3})");
            if (Math.Abs(suma / d.Length) > 0.01) fallas.Add($"{nombre}: componente continua {suma / d.Length:F4}");
        }

        // TOT-AUD-CLIPS: cada evento de la tabla tiene clip, sin NaN, pico <= -1 dBFS y duracion dentro de lo declarado.
        [Coherencia("TOT-AUD-CLIPS")]
        public static List<string> AudioTotalClips()
        {
            var fallas = new List<string>();
            foreach (var s in CatalogoTotal.Todos)
            {
                var f = CatalogoTotal.De(s);
                var c = SintesisTotal.Clip(s);
                RevisarClipAud(s.ToString(), c, fallas);
                if (c != null && (c.length < f.Min - 0.001f || c.length > f.Max + 0.001f)) fallas.Add($"{s}: dura {c.length:F3} s, declarado {f.Min}-{f.Max}");
                if (f.Lazo && c != null)
                {
                    var d = DatosAud(c);
                    if (Mathf.Abs(d[0] - d[d.Length - 1]) > 0.05f) fallas.Add($"{s}: salto en la costura del lazo");
                }
            }
            // Sonidos propios de los modulos que se conservan.
            foreach (var id in new[] { "moto", "lancha", "heli" }) RevisarClipAud("motor " + id, SP.Secuencias.Piezas.Motor(id), fallas);
            foreach (var id in new[] { "bocina", "campana", "tren", "viento", "tornado", "rotor" }) RevisarClipAud("ambiente " + id, SP.Ambiente.KitDeAmbiente.Sonido(id), fallas);
            return fallas;
        }

        // Energia en 32 bandas logaritmicas de 60 Hz a 8 kHz (Goertzel sobre ventanas de 1024 muestras).
        static double[] BandasAud(AudioClip c)
        {
            const int n = 1024, bandas = 32;
            var d = DatosAud(c);
            var e = new double[bandas];
            for (int b = 0; b < bandas; b++)
            {
                double f = 60.0 * Math.Pow(8000.0 / 60.0, b / (bandas - 1.0));
                double k = 2.0 * Math.Cos(2.0 * Math.PI * f / c.frequency);
                for (int i0 = 0; i0 + n <= d.Length; i0 += n)
                {
                    double s1 = 0, s2 = 0;
                    for (int i = 0; i < n; i++)
                    {
                        double w = 0.5 - 0.5 * Math.Cos(2.0 * Math.PI * i / (n - 1));
                        double s0 = d[i0 + i] * w + k * s1 - s2;
                        s2 = s1; s1 = s0;
                    }
                    e[b] += s1 * s1 + s2 * s2 - k * s1 * s2;
                }
            }
            return e;
        }

        // TOT-AUD-AVISOS: los avisos de peligro se distinguen entre si. Medida: similitud coseno de los espectros por banda
        // (<= 0,80) o centroides espectrales que difieran 1,35 veces o mas.
        [Coherencia("TOT-AUD-AVISOS")]
        public static List<string> AudioTotalAvisos()
        {
            var fallas = new List<string>();
            var avisos = new Dictionary<string, AudioClip>();
            foreach (var s in CatalogoTotal.Todos) if (CatalogoTotal.De(s).EsAviso) avisos[s.ToString()] = SintesisTotal.Clip(s);
            avisos["AvisoTren(bocina)"] = SP.Ambiente.KitDeAmbiente.Sonido("bocina");
            var nombres = avisos.Keys.ToArray();
            var bandas = nombres.Select(k => BandasAud(avisos[k])).ToArray();
            var centro = bandas.Select(e => Enumerable.Range(0, e.Length).Sum(b => e[b] * 60.0 * Math.Pow(8000.0 / 60.0, b / (e.Length - 1.0))) / e.Sum()).ToArray();
            var informe = new System.Text.StringBuilder();
            for (int i = 0; i < nombres.Length; i++)
            {
                informe.AppendLine($"{nombres[i]}: centroide {centro[i]:F0} Hz");
                for (int j = i + 1; j < nombres.Length; j++)
                {
                    double ab = 0, aa = 0, bb = 0;
                    for (int b = 0; b < bandas[i].Length; b++) { ab += bandas[i][b] * bandas[j][b]; aa += bandas[i][b] * bandas[i][b]; bb += bandas[j][b] * bandas[j][b]; }
                    double cos = ab / Math.Sqrt(aa * bb), razon = Math.Max(centro[i], centro[j]) / Math.Min(centro[i], centro[j]);
                    informe.AppendLine($"  contra {nombres[j]}: coseno {cos:F2}, razon de centroides {razon:F2}");
                    if (cos > 0.80 && razon < 1.35) fallas.Add($"{nombres[i]} / {nombres[j]}: coseno {cos:F2}, razon {razon:F2}");
                }
            }
            Directory.CreateDirectory("Logs/audio_total");
            File.WriteAllText("Logs/audio_total/avisos.txt", informe.ToString());
            return fallas;
        }

        // TOT-AUD-VOCES: nunca mas de Tope voces, tope por sonido, un aviso le gana la voz a un sonido menor.
        [Coherencia("TOT-AUD-VOCES")]
        public static List<string> AudioTotalVoces()
        {
            var fallas = new List<string>();
            var r = new RepartoDeVoces();
            float t = 10f;
            var lista = CatalogoTotal.Todos.Where(s => !CatalogoTotal.De(s).Lazo && !CatalogoTotal.De(s).EsAviso).ToArray();
            for (int vuelta = 0; vuelta < 6; vuelta++, t += 0.2f)
                foreach (var s in lista)
                {
                    r.Pedir(s, t, 5f);
                    if (r.Activas(t) > RepartoDeVoces.Tope) { fallas.Add("supera el tope de voces"); return fallas; }
                    if (r.Activas(s, t) > CatalogoTotal.De(s).Simultaneos) { fallas.Add(s + ": supera su tope"); return fallas; }
                }
            if (r.Activas(t) != RepartoDeVoces.Tope) fallas.Add($"la prueba de saturacion no lleno las voces ({r.Activas(t)})");
            if (r.Pedir(SonidoTotal.AvisoHuracan, t, 3f) < 0) fallas.Add("un aviso no consiguio voz con todas ocupadas");
            var uno = new RepartoDeVoces();
            uno.Pedir(SonidoTotal.AvisoEnemigo, 1f, 0.4f);
            if (uno.Pedir(SonidoTotal.AvisoEnemigo, 1.01f, 0.4f) >= 0) fallas.Add("no respeta el intervalo minimo");
            return fallas;
        }

        // TOT-AUD-EVENTOS: cada evento de modo llega a un sonido de la tabla.
        [Coherencia("TOT-AUD-EVENTOS")]
        public static List<string> AudioTotalEventos()
        {
            var fallas = new List<string>();
            var formas = (SP.Moba.FormaDeHabilidad[])Enum.GetValues(typeof(SP.Moba.FormaDeHabilidad));
            if (formas.Select(SonidosDeMoba.De).Distinct().Count() != formas.Length) fallas.Add("dos formas de habilidad comparten sonido");

            void Espera(string que, Action accion, SonidoTotal s)
            {
                int antes = AudioTotal.Pedidos;
                accion();
                if (AudioTotal.Pedidos == antes || AudioTotal.Ultimo != s) fallas.Add($"{que}: no pidio {s} (ultimo {AudioTotal.Ultimo})");
            }
            void Moba(SP.Moba.TipoDeEvento tipo, SonidoTotal s) => Espera("MOBA " + tipo, () => SonidosDeMoba.Evento(new SP.Moba.Evento { Tipo = tipo }, null, 1f), s);
            Moba(SP.Moba.TipoDeEvento.Rayo, SonidoTotal.MobaRayo);
            Moba(SP.Moba.TipoDeEvento.Salto, SonidoTotal.MobaSalto);
            Moba(SP.Moba.TipoDeEvento.Curacion, SonidoTotal.MobaCuracion);
            Moba(SP.Moba.TipoDeEvento.SubeNivel, SonidoTotal.MobaSubeNivel);   // yo == null == unidad del evento
            Moba(SP.Moba.TipoDeEvento.Anuncio, SonidoTotal.MobaAnuncio);
            Moba(SP.Moba.TipoDeEvento.Muerte, SonidoTotal.MobaCaida);
            Moba(SP.Moba.TipoDeEvento.Aviso, SonidoTotal.AvisoEnemigo);
            Espera("MOBA compra", SonidosDeMoba.Compra, SonidoTotal.MobaCompra);

            var textos = new (string, SonidoTotal)[] { ("Obra lista: Cuartel", SonidoTotal.RtsObraLista), ("Mejora lista: x", SonidoTotal.RtsMejoraLista),
                ("¡Atacan tu base!", SonidoTotal.RtsBaseAtacada), ("Perdido: Cuartel", SonidoTotal.RtsEdificioPerdido), ("No alcanzan los recursos", SonidoTotal.RtsRechazo),
                ("Requiere Arsenal", SonidoTotal.RtsRechazo), ("Falta cupo: construye viviendas", SonidoTotal.RtsRechazo), ("Yacimiento agotado", SonidoTotal.RtsAviso) };
            foreach (var (texto, s) in textos) if (SonidosDeRts.De(texto) != s) fallas.Add($"RTS '{texto}': {SonidosDeRts.De(texto)}");
            Espera("RTS orden", SonidosDeRts.Orden, SonidoTotal.RtsOrden);
            Espera("RTS seleccion", () => SonidosDeRts.Seleccion(2), SonidoTotal.RtsSeleccion);
            Espera("RTS unidad lista", SonidosDeRts.UnidadLista, SonidoTotal.RtsUnidadLista);

            Espera("bandera tomada", () => SonidosDeBandera.Tomada(false), SonidoTotal.BanderaTomada);
            Espera("bandera robada", () => SonidosDeBandera.Tomada(true), SonidoTotal.BanderaRobada);
            Espera("bandera caida", SonidosDeBandera.Caida, SonidoTotal.BanderaCaida);
            Espera("bandera devuelta", SonidosDeBandera.Devuelta, SonidoTotal.BanderaDevuelta);
            Espera("bandera capturada", () => SonidosDeBandera.Capturada(true), SonidoTotal.BanderaCapturada);
            Espera("captura enemiga", () => SonidosDeBandera.Capturada(false), SonidoTotal.BanderaCapturaEnemiga);

            Espera("secuencia: enemigo", () => SonidosDeSecuencia.AvisoEnemigo(false, Vector3.zero), SonidoTotal.AvisoEnemigo);
            Espera("secuencia: cohete", () => SonidosDeSecuencia.AvisoEnemigo(true, Vector3.zero), SonidoTotal.AvisoCohete);
            Espera("huracan", SonidosDeAmbiente.Huracan, SonidoTotal.AvisoHuracan);
            Espera("helicoptero", () => SonidosDeAmbiente.Helicoptero(Vector3.zero), SonidoTotal.AvisoHelicoptero);
            if (SP.Secuencias.Secuencia.TiempoDeAviso < 0.8f) fallas.Add("secuencias: aviso de ataque menor a 0,8 s");
            return fallas;
        }

        // Mezcla fuera de linea: fondo + sonidos de un modo en linea de tiempo, pasada por el limitador real.
        static float[] MezclarAud(AudioClip fondo, float volumenFondo, SonidoTotal[] eventos, float segundos)
        {
            const int hz = SintesisTotal.Hz;
            var m = new float[(int)(segundos * hz)];
            void Sumar(AudioClip c, float en, float v)
            {
                var d = DatosAud(c);
                double paso = (double)c.frequency / hz;
                for (int i = 0, o = (int)(en * hz); o < m.Length && (int)(i * paso) < d.Length; i++, o++) m[o] += d[(int)(i * paso)] * v;
            }
            if (fondo != null) for (float t = 0f; t < segundos; t += fondo.length) Sumar(fondo, t, volumenFondo);
            float v0 = 0.8f * AudioDirector.MargenDeSfx;
            for (int i = 0; 1.5f * i + 1f < segundos - 2f; i++) Sumar(SintesisTotal.Clip(eventos[i % eventos.Length]), 1f + 1.5f * i, v0);
            // Peor caso: todas las voces a la vez.
            for (int i = 0; i < RepartoDeVoces.Tope; i++) Sumar(SintesisTotal.Clip(eventos[i % eventos.Length]), segundos - 2f, v0);
            var nucleo = new LimitadorDeMezcla.Nucleo(hz);
            nucleo.Procesar(m, 1);
            return m;
        }

        static void EscribirWavAud(string ruta, float[] d)
        {
            using var w = new BinaryWriter(File.Create(ruta));
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + d.Length * 2);
            w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)1);
            w.Write(SintesisTotal.Hz); w.Write(SintesisTotal.Hz * 2); w.Write((short)2); w.Write((short)16);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(d.Length * 2);
            foreach (var v in d) w.Write((short)(Mathf.Clamp(v, -1f, 1f) * 32767f));
        }

        // TOT-AUD-MEZCLA: ni con todas las voces a la vez la mezcla de un modo pasa de -1 dBFS. Deja los WAV en Logs/audio_total.
        [Coherencia("TOT-AUD-MEZCLA")]
        public static List<string> AudioTotalMezcla()
        {
            var fallas = new List<string>();
            Directory.CreateDirectory("Logs/audio_total");
            var viento = GenericSfx.Get(SfxKind.AmbienteValleViento);
            SonidoTotal[] Prefijo(params string[] p) => CatalogoTotal.Todos.Where(s => !CatalogoTotal.De(s).Lazo && p.Any(x => s.ToString().StartsWith(x))).ToArray();
            var modos = new (string, AudioClip, float, SonidoTotal[])[]
            {
                ("moba", SintesisTotal.Clip(SonidoTotal.LechoCampo), 1f, Prefijo("Hab", "Moba")),
                ("rts", viento, AmbienteDeBioma.Volumen, Prefijo("Rts")),
                ("bandera", viento, AmbienteDeBioma.Volumen, Prefijo("Bandera")),
                ("secuencias", viento, AmbienteDeBioma.Volumen, Prefijo("AvisoEnemigo", "AvisoCohete", "PuntoDeControl", "Recalentado", "Caida")),
                ("ambiente", viento, AmbienteDeBioma.Volumen, Prefijo("AvisoTornado", "AvisoHuracan", "AvisoHelicoptero", "Interaccion")),
                ("historia", SintesisTotal.Clip(SonidoTotal.LechoSala), 1f, Prefijo("Victoria", "Derrota")),
            };
            foreach (var (nombre, fondo, volumen, eventos) in modos)
            {
                var m = MezclarAud(fondo, volumen, eventos, 30f);
                float pico = 0f;
                foreach (var v in m) pico = Mathf.Max(pico, Mathf.Abs(v));
                if (pico > TechoAud + 0.0005f) fallas.Add($"{nombre}: pico {20f * Mathf.Log10(pico):F2} dBFS");
                EscribirWavAud($"Logs/audio_total/{nombre}.wav", m);
            }
            return fallas;
        }
    }
}
