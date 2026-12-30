using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Ambiente;
using SP.Combat;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static Health MunecoDeAmbiente(Vector3 donde, TeamId? bando = null)
        {
            var g = new GameObject("muneco");
            g.transform.position = donde;
            var c = g.AddComponent<CapsuleCollider>(); c.height = 1.8f; c.radius = 0.35f; c.center = new Vector3(0f, 0.9f, 0f);
            var h = g.AddComponent<Health>(); h.Initialize(4000000, 100);
            return h;
        }

        static T PeligroDePrueba<T>(System.Action<T> ajustar) where T : Peligro
        {
            var p = new GameObject("peligro").AddComponent<T>();
            p.Manual = true; ajustar(p); p.Asegurar();
            return p;
        }

        static void CorrerPeligro(Peligro p, float segundos)
        {
            for (float t = 0f; t < segundos; t += 1f / 30f) { Physics.SyncTransforms(); p.Paso(1f / 30f); }
        }

        static void LimpiarPeligros()
        {
            foreach (var p in Peligro.Activos.ToList()) if (p != null) Object.DestroyImmediate(p.gameObject);
            Peligro.Activos.Clear();
        }

        [Coherencia("COH-AMB-01 el tren avisa y arrolla solo lo que esta en la via")]
        static string AmbienteTren()
        {
            LimpiarPeligros();
            var tren = PeligroDePrueba<TrenPeligroso>(t => { t.Origen = new Vector3(-60f, 0f, 0f); t.Destino = new Vector3(60f, 0f, 0f); t.Espera = 1f; });
            var en = MunecoDeAmbiente(new Vector3(0f, 0f, 0.3f));
            var fuera = MunecoDeAmbiente(new Vector3(0f, 0f, 4f));
            CorrerPeligro(tren, 1.5f);
            if (tren.Fase != FaseDelTren.Aviso || en.Current != 100 || tren.Aviso(Vector3.zero) == null) return "no aviso antes de pasar";
            CorrerPeligro(tren, 12f);
            if (en.IsAlive) return "no arrollo al que estaba en la via";
            if (fuera.Current != 100) return "dano al que estaba al costado";
            if (tren.Fase == FaseDelTren.Paso || tren.Pasadas != 1) return "no termino de pasar";
            return null;
        }

        [Coherencia("COH-AMB-02 el tornado arrastra hacia el centro y dana en el nucleo")]
        static string AmbienteTornado()
        {
            LimpiarPeligros();
            var t = PeligroDePrueba<Tornado>(x => { });
            var lejos = MunecoDeAmbiente(new Vector3(40f, 0f, 0f));
            var cerca = MunecoDeAmbiente(new Vector3(7f, 0f, 0f));
            CorrerPeligro(t, 8f);
            if (t.DistanciaA(cerca.transform.position) > 4f) return "no arrastro: quedo a " + t.DistanciaA(cerca.transform.position);
            if (cerca.Current >= 100) return "no dano en el nucleo";
            if (lejos.Current != 100 || lejos.transform.position.x != 40f) return "toco al que estaba lejos";
            return null;
        }

        [Coherencia("COH-AMB-03 el huracan empuja al descubierto, no al que esta a cubierto, y desvia balas")]
        static string AmbienteHuracan()
        {
            LimpiarPeligros();
            var h = PeligroDePrueba<Huracan>(x => { x.Objetos = 0; x.Niebla = false; x.Centro = Vector3.zero; x.Direccion = Vector3.right; });
            var suelto = MunecoDeAmbiente(new Vector3(0f, 0f, 0f));
            var tapado = MunecoDeAmbiente(new Vector3(0f, 0f, 10f));
            var pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pared.transform.position = new Vector3(-1.2f, 1f, 10f); pared.transform.localScale = new Vector3(0.5f, 3f, 4f);
            CorrerPeligro(h, h.SegundosDeCalma + h.SegundosDeAviso + 2f);
            if (h.Rafagas < 1) return "sin rafaga";
            if (suelto.transform.position.x < 3f) return "no empujo al descubierto: " + suelto.transform.position.x;
            if (tapado.transform.position.x > 0.1f) return "empujo al que estaba a cubierto";
            if (Viento.DerivaDeBala(Vector3.zero).x <= 50f) return "no desvia balas";
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var bala = go.AddComponent<Projectile>();
            bala.OnSpawn();
            try
            {
                bala.Configure(null, new Vector3(0f, 2f, 0f), Vector3.forward, 1, TeamId.Player, 1);
                for (int i = 0; i < 6; i++) bala.Tick(1f / 60f);
                if (bala.transform.position.x < 0.3f) return "Projectile no se desvio: x=" + bala.transform.position.x;
            }
            finally { bala.OnDespawn(); }
            return null;
        }

        [Coherencia("COH-AMB-04 el helicoptero marca antes de disparar, no apunta a su bando y cae al derribarlo")]
        static string AmbienteHelicoptero()
        {
            LimpiarPeligros();
            var suelo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            suelo.transform.position = new Vector3(0f, -0.5f, 0f); suelo.transform.localScale = new Vector3(100f, 1f, 100f);
            var heli = PeligroDePrueba<HelicopteroDeAtaque>(x => { x.Ancla = Vector3.zero; x.EntreRafagas = 0.5f; });
            var aliado = MunecoDeAmbiente(Vector3.zero);
            aliado.gameObject.AddComponent<SP.Zombis.SupervivienteZombi>().enabled = false;
            if (Afectables.BandoDe(aliado) != Bando.Aliado) return "bando mal resuelto";
            CorrerPeligro(heli, 1f);
            if (heli.Fase != FaseDelHeli.Fijando || heli.TirosHechos != 0) return "no marco antes de disparar: " + heli.Fase;
            CorrerPeligro(heli, 4f);
            if (heli.TirosHechos == 0 || aliado.Current >= aliado.MaxHealth) return "no le pego al blanco quieto";
            int vida = aliado.Current;
            heli.Equipo = Bando.Aliado;
            CorrerPeligro(heli, 6f);
            if (aliado.Current < vida) return "le disparo a su bando";
            heli.Blindado = true; heli.Salud.TakeDamage(5000, 1);
            if (!heli.Salud.IsAlive) return "el blindaje no protege";
            heli.Blindado = false; heli.Salud.TakeDamage(5000, 1);
            CorrerPeligro(heli, 8f);
            return heli.Fase == FaseDelHeli.Destruido ? null : "no cayo: " + heli.Fase;
        }

        [Coherencia("COH-AMB-05 las escenas de ambiente existen y estan en la build")]
        static string AmbienteEscenas()
        {
            foreach (var e in new[] { NivelAmbiente.EscenaDeVias, NivelAmbiente.EscenaDeTemporal })
                if (!EditorBuildSettings.scenes.Any(s => s.enabled && s.path == BuilderAmbiente.Ruta(e)) || !System.IO.File.Exists(BuilderAmbiente.Ruta(e)))
                    return "falta " + e;
            return null;
        }

        [Coherencia("COH-AMB-08 cada peligro avisa al menos 3 s antes de poder danar (R10)")]
        static string AmbienteAvisos()
        {
            LimpiarPeligros();
            const float dt = 1f / 30f;
            var suelo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            suelo.transform.position = new Vector3(0f, -0.5f, 0f); suelo.transform.localScale = new Vector3(100f, 1f, 100f);

            var tren = PeligroDePrueba<TrenPeligroso>(t => { t.Origen = new Vector3(-60f, 0f, 20f); t.Destino = new Vector3(60f, 0f, 20f); t.Espera = 1f; });
            float avisoTren = 0f;
            while (tren.Fase != FaseDelTren.Paso && avisoTren < 20f) { tren.Paso(dt); if (tren.Fase == FaseDelTren.Aviso) avisoTren += dt; }
            LimpiarPeligros();

            var huracan = PeligroDePrueba<Huracan>(x => { x.Objetos = 0; x.Niebla = false; x.Centro = Vector3.zero; });
            float avisoHuracan = 0f;
            while (huracan.Fase != FaseDelHuracan.Rafaga && avisoHuracan < 20f) { huracan.Paso(dt); if (huracan.Fase == FaseDelHuracan.Aviso) avisoHuracan += dt; }
            LimpiarPeligros();

            var heli = PeligroDePrueba<HelicopteroDeAtaque>(x => { x.Ancla = Vector3.zero; x.EntreRafagas = 0.5f; });
            var blanco = MunecoDeAmbiente(Vector3.zero);
            blanco.gameObject.AddComponent<SP.Zombis.SupervivienteZombi>().enabled = false;
            float avisoHeli = 0f;
            while (heli.TirosHechos == 0 && avisoHeli < 20f) { Physics.SyncTransforms(); heli.Paso(dt); if (heli.Fase == FaseDelHeli.Fijando) avisoHeli += dt; }
            LimpiarPeligros();

            var tornado = PeligroDePrueba<Tornado>(x => { });
            var enElNucleo = MunecoDeAmbiente(new Vector3(1f, 0f, 0f));
            float avisoTornado = 0f;
            while (enElNucleo.Current == 100 && avisoTornado < 20f) { Physics.SyncTransforms(); if (tornado.Aviso(enElNucleo.transform.position) == null) break; tornado.Paso(dt); avisoTornado += dt; }
            if (enElNucleo.Current == 100) avisoTornado = 0f;   // sin aviso en pantalla o sin dano: no se pudo medir
            LimpiarPeligros();

            Debug.Log($"[Ambiente] avisos: tren {avisoTren:0.00}s huracan {avisoHuracan:0.00}s helicoptero {avisoHeli:0.00}s tornado {avisoTornado:0.00}s");
            const float minimo = 3f - 2f * dt;
            return avisoTren >= minimo && avisoHuracan >= minimo && avisoHeli >= minimo && avisoTornado >= minimo ? null
                : $"tren {avisoTren:0.00}s, huracan {avisoHuracan:0.00}s, helicoptero {avisoHeli:0.00}s, tornado {avisoTornado:0.00}s";
        }

        [Coherencia("COH-AMB-09 la tormenta de la cuenca: apagada por defecto, empuja afuera, no en el refugio, y desvia el rayo")]
        static string AmbienteTormentaDeCuenca()
        {
            LimpiarPeligros();
            if (PlayerPrefs.GetInt(TormentaDeCuenca.Clave, 0) == 0 && TormentaDeCuenca.Activada) return "activada sin pedirlo";
            var recto = Vector3.forward;
            if (Viento.DesviarTiro(Vector3.zero, recto) != recto) return "sin viento desvio el tiro";
            var nivel = new GameObject("cuenca").AddComponent<SP.Zombis.NivelCuenca>();
            nivel.CentroDelRefugio = new Vector3(0f, 1.05f, 127f); nivel.TamanoDelRefugio = new Vector3(15.4f, 4f, 9.4f);
            var h = TormentaDeCuenca.Crear(nivel, nivel.transform);
            h.RafagasAntesDelOjo = 99;
            var afuera = MunecoDeAmbiente(new Vector3(0f, 0f, 40f));
            var adentro = MunecoDeAmbiente(new Vector3(0f, 0f, 127f));
            CorrerPeligro(h, h.SegundosDeCalma + h.SegundosDeAviso + 2f);
            if (h.Rafagas < 1) return "sin rafaga";
            if (afuera.transform.position.x < 1f) return "no empujo afuera: " + afuera.transform.position.x;
            if ((adentro.transform.position - new Vector3(0f, 0f, 127f)).magnitude > 0.01f) return "empujo dentro del refugio";
            float angulo = Vector3.Angle(recto, Viento.DesviarTiro(new Vector3(0f, 1.6f, 40f), recto));
            if (angulo < 0.5f || angulo > 8f) return "desvio del rayo fuera de rango: " + angulo;
            if (Viento.DesviarTiro(new Vector3(0f, 1.6f, 127f), recto) != recto) return "desvia dentro del refugio";
            LimpiarPeligros();
            Object.DestroyImmediate(nivel.gameObject);
            return null;
        }

        [Coherencia("COH-AMB-10 los peligros en modos viejos: escenas en la build, un interruptor por nivel y la linea de comandos manda")]
        static string AmbienteEnModos()
        {
            LimpiarPeligros();
            foreach (var e in ClimaEnModos.Tabla)
            {
                if (!EditorBuildSettings.scenes.Any(s => s.enabled && System.IO.Path.GetFileNameWithoutExtension(s.path) == e.Escena)) return e.Escena + " no esta en la build";
                if (ClimaEnModos.Activado(e, new[] { ClimaEnModos.Argumento, "no" })) return e.Escena + ": -ambclima no no apaga";
                if (!ClimaEnModos.Activado(e, new[] { ClimaEnModos.Argumento, "si" })) return e.Escena + ": -ambclima si no prende";
                if (!PlayerPrefs.HasKey(ClimaEnModos.Clave(e.Escena)) && ClimaEnModos.Activado(e, new string[0]) != e.Encendido) return e.Escena + ": sin guardar no vale el de la tabla";
                var p = ClimaEnModos.Crear(e.Peligro, null);
                if (p == null || p.GetType().Name.IndexOf(e.Peligro.ToString(), System.StringComparison.Ordinal) < 0) return e.Escena + ": no arma " + e.Peligro;
                Object.DestroyImmediate(p.gameObject);
            }
            LimpiarPeligros();
            return null;
        }

        static string GanarNivel<T>(out T nivel) where T : NivelAmbiente
        {
            LimpiarPeligros();
            nivel = new GameObject("Nivel").AddComponent<T>();
            nivel.Automatico = true;
            nivel.Armar();
            var bot = new BotAmbiente(nivel);
            const float dt = 1f / 30f;
            while (nivel.Estado == EstadoAmbiente.Jugando && nivel.Tiempo < 420f) nivel.Paso(bot.Mandar(dt), dt);
            var p = nivel.Jugador.transform.position;
            Debug.Log($"[Ambiente] {typeof(T).Name}: {nivel.Estado} en {nivel.Tiempo:0}s, bajas {nivel.Bajas}, vida {nivel.Jugador.Salud.Current}, pos {p}, {nivel.TextoDelObjetivo()}");
            return nivel.Estado == EstadoAmbiente.Ganado ? null : $"{nivel.Estado} a los {nivel.Tiempo:0}s en {p}: {nivel.TextoDelObjetivo()}";
        }

        [Coherencia("COH-AMB-06 el nivel de las vias se gana jugando")]
        static string AmbienteNivelVias()
        {
            var f = GanarNivel<NivelVias>(out var n);
            if (f == null && n.Trenes.Sum(t => t.Pasadas) == 0) f = "no paso ningun tren";
            if (f == null && n.Heli.TirosHechos == 0) f = "el helicoptero no disparo";
            if (f == null && (n.MarcasDeLlegada.Count == 0 || n.MarcasDeLlegada.Any(m => m.activeSelf))) f = "las marcas de llegada siguen tapando el cartel de fin";
            if (f == null && (n.Palancas < 2 || !n.CabinaAsegurada)) f = "se gano sin desviar el tren";
            if (f == null && n.Tiempo < 120f) f = $"capitulo demasiado corto: {n.Tiempo:0} s (A10-01: 2 minutos o mas)";
            LimpiarPeligros();
            return f;
        }

        [Coherencia("COH-AMB-07 el nivel del temporal se gana jugando")]
        static string AmbienteNivelTemporal()
        {
            var f = GanarNivel<NivelTemporal>(out var n);
            if (f == null && n.Huracan.Rafagas == 0) f = "no hubo rafagas";
            if (f == null && n.BalasDesviadas == 0) f = "el viento no desvio balas";
            if (f == null && (n.MarcasDeLlegada.Count == 0 || n.MarcasDeLlegada.Any(m => m.activeSelf))) f = "las marcas de llegada siguen tapando el cartel de fin";
            if (f == null && n.Tiempo < 120f) f = $"capitulo demasiado corto: {n.Tiempo:0} s (A10-01: 2 minutos o mas)";
            LimpiarPeligros();
            return f;
        }
    }
}
