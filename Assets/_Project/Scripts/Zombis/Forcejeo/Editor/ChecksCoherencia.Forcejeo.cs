using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Bestiario;
using SP.Core;
using SP.Horda;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // FORCEJEO-*: agarrado por un zombi, pulsar rapido llena una barra y suelta. Una sola regla (ForcejeoDeAgarre) y una sola vista
    // (VistaDeForcejeo) en el motor viejo, Sal Negra y las arenas con la escuadra, las bestias que agarran y Horda.
    public static partial class ChecksCoherencia
    {
        const float PasoDeForcejeo = 1f / 60f;

        // La regla sola, sin Unity: se llena pulsando rapido, se vacia si no, y los umbrales pedidos (6 a 8 por segundo: 1,5 a 3 s).
        [Coherencia("FORCEJEO-REGLA")]
        static List<string> ForcejeoRegla()
        {
            var f = new List<string>();
            float a6 = ForcejeoDeAgarre.SegundosParaSoltarse(6f), a7 = ForcejeoDeAgarre.SegundosParaSoltarse(7f), a8 = ForcejeoDeAgarre.SegundosParaSoltarse(8f);
            foreach (var (ritmo, s) in new[] { (6f, a6), (7f, a7), (8f, a8) })
                if (s < 1.5f || s > 3f) f.Add($"a {ritmo} pulsaciones por segundo se suelta en {s:0.00} s (va de 1,5 a 3)");
            if (!(a8 < a7 && a7 < a6)) f.Add("pulsar mas rapido no suelta antes");
            foreach (float ritmo in new[] { 0f, 1f, 2f, 3f })
                if (ForcejeoDeAgarre.SegundosParaSoltarse(ritmo, 60f) >= 0f) f.Add($"a {ritmo} por segundo se suelta igual: {ForcejeoDeAgarre.SegundosParaSoltarse(ritmo, 60f):0.0} s");
            float a4 = ForcejeoDeAgarre.SegundosParaSoltarse(4f, 60f);
            if (a4 >= 0f && a4 < 8f) f.Add($"a 4 por segundo (lento) se suelta en {a4:0.0} s");
            // Dejar de pulsar la vacia; vacia, cuenta el tiempo sin forcejear.
            var r = new ForcejeoDeAgarre(); r.Empezar();
            for (int i = 0; i < 6; i++) r.Paso(0.01f, 1);
            if (r.Barra < 0.6f || r.Barra >= 1f) f.Add($"seis pulsaciones dejan la barra en {r.Barra:0.00}");
            float antes = r.Barra; r.Paso(0.5f, 0);
            if (r.Barra >= antes) f.Add("sin pulsar la barra no baja");
            for (int i = 0; i < 300; i++) r.Paso(PasoDeForcejeo, 0);
            if (r.Barra != 0f || r.Vacia < 2f) f.Add($"sin pulsar 5 s: barra {r.Barra:0.00}, vacia {r.Vacia:0.0} s");
            if (r.Paso(PasoDeForcejeo, 1) || r.Vacia != 0f) f.Add("una pulsacion no saca de 'vacia' (o suelta)");
            // Una rafaga atrasada no la llena de golpe; negativos no restan.
            r.Empezar(); r.Paso(PasoDeForcejeo, 200);
            if (r.Barra > ForcejeoDeAgarre.PulsosPorPaso * ForcejeoDeAgarre.PorPulso + 0.001f) f.Add("un paso con 200 pulsaciones llena la barra");
            r.Empezar(); r.Paso(PasoDeForcejeo, -5);
            if (r.Barra != 0f) f.Add("pulsaciones negativas mueven la barra");
            // Llena: avisa una vez y queda en 1.
            r.Empezar(); bool libre = false;
            for (int i = 0; i < 20 && !libre; i++) libre = r.Paso(0f, 1);
            if (!libre || r.Barra != 1f || r.Pulsos != 8) f.Add($"ocho pulsaciones seguidas no la llenan (barra {r.Barra:0.00}, pulsos {r.Pulsos})");
            // El bot: reacciona, pulsa a ritmo de persona y se suelta solo, mas lento que una persona apurada.
            r.Empezar(); float tBot = -1f;
            for (float t = 0f; t < 20f && tBot < 0f; t += PasoDeForcejeo)
                if (r.Paso(PasoDeForcejeo, ForcejeoDeAgarre.PulsosDeBot(r.Tiempo + PasoDeForcejeo) - ForcejeoDeAgarre.PulsosDeBot(r.Tiempo))) tBot = r.Tiempo;
            if (tBot < a6 || tBot > 6f) f.Add($"el bot se suelta solo en {tBot:0.00} s (va entre {a6:0.0} y 6)");
            if (ForcejeoDeAgarre.PulsosDeBot(ForcejeoDeAgarre.ReaccionDeBot * 0.5f) != 0) f.Add("el bot pulsa antes de reaccionar");
            if (ForcejeoDeAgarre.Gracia < 1f) f.Add("sin instante de gracia");
            // Por la red viajan dos bits: el contador modulo 4, sin tocar el resto del comando.
            for (int p = 0; p < 9; p++)
            {
                var c = new ComandoDeJugador { Pulsos = (byte)p, Empujar = p % 2 == 0, SinLuz = p % 3 == 0, Disparar = true, Rumbo = 90f };
                var m = new MemoryStream();
                SesionEnRed.Escribir(new BinaryWriter(m), c);
                m.Position = 0;
                var d = SesionEnRed.LeerComando(new BinaryReader(m));
                if (d.Pulsos != (p & 3) || d.Empujar != c.Empujar || d.SinLuz != c.SinLuz || !d.Disparar || d.Recargar || d.Usar || d.Habilidad) f.Add($"el comando no viaja bien con {p} pulsaciones");
            }
            GameLog.Line($"[Forcejeo] medido: 6/s {a6:0.00} s, 7/s {a7:0.00} s, 8/s {a8:0.00} s, 4/s {a4:0.00} s, bot {tBot:0.00} s");
            return f;
        }

        // Lo comun a los modos de SupervivienteZombi: con 'agarrar' ya hecho (s.AgarradoPor == z), recorre sin pulsar, pulsando, gracia, vista y caida.
        // 'paso' avanza al superviviente y al que agarra un dt con el contador de pulsaciones dado.
        static void ForcejeoDeSuperviviente(string modo, SupervivienteZombi s, Infectado z, System.Func<bool> agarrar, System.Func<bool> presaDelQueAgarra, System.Action<byte, float> paso, List<string> f)
        {
            VistaDeForcejeo.Ocultar();
            if (!agarrar() || s.AgarradoPor != z) { f.Add(modo + ": no agarra"); return; }
            byte cuenta = 0;
            int vida = s.Salud.Current;
            // 1) Sin pulsar: sigue agarrado, lastimado, con la barra vacia y la vista en pantalla.
            for (float t = 0f; t < 3f; t += PasoDeForcejeo) { paso(cuenta, PasoDeForcejeo); VistaDeForcejeo.Seguir(s, PasoDeForcejeo); s.Salud.Heal(1); }
            if (s.AgarradoPor != z) { f.Add(modo + ": sin pulsar se suelta solo en 3 s"); return; }
            if (s.Forcejeo.Barra != 0f || s.Forcejeo.Vacia < 2.5f) f.Add($"{modo}: sin pulsar la barra esta en {s.Forcejeo.Barra:0.00}");
            if (!VistaDeForcejeo.ALaVista) f.Add(modo + ": agarrado no aparece la vista");
            // 2) Pulsando a 7 por segundo: la barra sube, la vista la sigue, y se suelta entre 1,5 y 3 s.
            float debe = 0f, tardo = -1f, maxVista = 0f;
            for (float t = 0f; t < 6f && tardo < 0f; t += PasoDeForcejeo)
            {
                debe += 7f * PasoDeForcejeo; if (debe >= 1f) { debe -= 1f; cuenta++; }
                paso(cuenta, PasoDeForcejeo);
                if (VistaDeForcejeo.Seguir(s, PasoDeForcejeo)) maxVista = Mathf.Max(maxVista, VistaDeForcejeo.BarraMostrada);
                if (s.AgarradoPor == null) tardo = t + PasoDeForcejeo;
            }
            if (tardo < 1.5f || tardo > 3f) { f.Add($"{modo}: a 7 por segundo se suelta en {tardo:0.00} s (va de 1,5 a 3)"); return; }
            if (maxVista < 0.8f) f.Add($"{modo}: la vista no siguio la barra (llego a {maxVista:0.00})");
            if (VistaDeForcejeo.ALaVista) f.Add(modo + ": suelto, la vista sigue en pantalla");
            if (s.Zafadas != 1) f.Add(modo + ": no cuenta la zafada");
            paso(cuenta, PasoDeForcejeo);
            if (presaDelQueAgarra()) f.Add(modo + ": el superviviente se solto pero el que agarra lo sigue teniendo");
            // 3) Gracia: recien suelto nadie lo agarra; despues si.
            if (s.Agarrable || s.GraciaDeAgarre <= 0f) f.Add(modo + ": sin instante de gracia al soltarse");
            for (float t = 0f; t < ForcejeoDeAgarre.Gracia - 0.2f; t += PasoDeForcejeo) paso(cuenta, PasoDeForcejeo);
            if (s.AgarradoPor != null) f.Add(modo + ": lo reagarran dentro de la gracia");
            for (float t = 0f; t < 0.4f; t += PasoDeForcejeo) paso(cuenta, PasoDeForcejeo);
            if (!s.Agarrable && s.AgarradoPor == null) f.Add(modo + ": la gracia no termina");
            // 4) El que no es persona (el contador de bot): se suelta solo, mas lento.
            if (s.AgarradoPor == null) { z.Empujar(s.transform.position); s.Agarrado(z); }
            float solo = -1f;
            for (float t = 0f; t < 8f && solo < 0f; t += PasoDeForcejeo) { paso(s.PulsosDeBot, PasoDeForcejeo); s.Salud.Heal(1); if (s.AgarradoPor == null) solo = t; }
            if (solo < 3f || solo > 6f) f.Add($"{modo}: el que no maneja una persona se suelta en {solo:0.00} s (va de 3 a 6)");
            // 5) Nunca colgado: agarrado y caido, queda libre y la vista se va.
            for (float t = 0f; t < ForcejeoDeAgarre.Gracia + 0.2f; t += PasoDeForcejeo) paso(s.PulsosDeBot, PasoDeForcejeo);
            z.Empujar(s.transform.position); s.Agarrado(z);
            VistaDeForcejeo.Seguir(s, PasoDeForcejeo);
            if (!VistaDeForcejeo.ALaVista) f.Add(modo + ": reagarrado no vuelve la vista");
            s.Salud.TakeDamage(100000, -1);
            paso(s.PulsosDeBot, PasoDeForcejeo); paso(s.PulsosDeBot, PasoDeForcejeo);
            VistaDeForcejeo.Seguir(s, PasoDeForcejeo);
            if (s.AgarradoPor != null || s.EnPie) f.Add(modo + ": caido sigue agarrado");
            if (VistaDeForcejeo.ALaVista) f.Add(modo + ": caido, la vista sigue en pantalla");
            if (s.Salud.Current >= vida && vida <= 0) f.Add(modo + ": vida rara");
            VistaDeForcejeo.Ocultar();
        }

        static void CerrarVistaDeForcejeo()
        {
            VistaDeForcejeo.ForzarTactil = false;
            if (VistaDeForcejeo.Actual != null) Object.DestroyImmediate(VistaDeForcejeo.Actual.gameObject);
        }

        // Motor viejo (el de la red): el Anzuelo agarra de verdad y la persona se suelta forcejeando.
        [Coherencia("FORCEJEO-MOTOR-VIEJO")]
        static List<string> ForcejeoMotorViejo()
        {
            var f = new List<string>();
            string r = ConCapitulo((juego, n) =>
            {
                var yo = n.Supervivientes[0];
                n.Abrir(n.PuertaInicio, true);
                for (int i = 0; i < 4; i++) n.Supervivientes[i].Teletransportar(new Vector3(-1.5f + i, 1.05f, 30f));
                Physics.SyncTransforms();
                var objetivos = new List<SupervivienteZombi> { yo };
                var a = n.CrearAnzuelo(new Vector3(0f, 0f, 40f));
                ForcejeoDeSuperviviente("motor viejo", yo, a,
                    () => { for (int i = 0; i < 80 && a.Presa == null; i++) { a.Paso(0.05f, objetivos); Physics.SyncTransforms(); } return a.Presa == yo; },
                    () => a.Presa != null,
                    (cuenta, dt) => { Sesion.Actual.EnviarComando(0, new ComandoDeJugador { Rumbo = yo.transform.eulerAngles.y, Pulsos = cuenta }); yo.Paso(dt); a.Paso(dt, objetivos); Physics.SyncTransforms(); }, f);
                return null;
            });
            if (r != null) f.Add(r);
            CerrarVistaDeForcejeo();
            return f;
        }

        // Sal Negra con la escuadra: Anzuelo y Zancudo. Agarrado no camina ni tira; suelto, vuelve a poder.
        [Coherencia("FORCEJEO-SALNEGRA")]
        static List<string> ForcejeoSalNegra()
        {
            var todo = new List<string>();
            foreach (bool zancudo in new[] { false, true })
                todo.AddRange(SalConCapitulo((n, f) =>
                {
                    var s = n.Supervivientes[0];
                    var objetivos = new List<SupervivienteZombi> { s };
                    // El mismo lugar donde las pruebas de siempre los hacen agarrar: el pasillo de salida, con la puerta abierta.
                    n.Abrir(n.PuertaInicio, true);
                    for (int i = 0; i < 4; i++) n.Supervivientes[i].Teletransportar(new Vector3(-1.5f + i * 0.9f, 1.05f, 30f - (i > 0 ? 8f : 0f)));
                    Physics.SyncTransforms();
                    Infectado z = zancudo ? n.CrearZancudo(new Vector3(s.transform.position.x, 0f, 39f)) : (Infectado)n.CrearAnzuelo(new Vector3(s.transform.position.x, 0f, 40f));
                    string modo = zancudo ? "Sal Negra, Zancudo" : "Sal Negra, Anzuelo";
                    bool atado = false, trabada = false;
                    ForcejeoDeSuperviviente(modo, s, z,
                        () =>
                        {
                            for (int i = 0; i < 200 && s.AgarradoPor != z; i++) { z.Paso(0.05f, objetivos); Physics.SyncTransforms(); }
                            if (s.AgarradoPor != z) { z.Empujar(s.transform.position); s.Agarrado(z); f.Add(modo + ": no llego a agarrar por las suyas (se lo agarro a mano)"); }
                            s.Paso(0.05f);
                            atado = s.Cuerpo.Motor.Atado; trabada = s.Cuerpo.Weapon.Trabada;
                            return true;
                        },
                        () => zancudo ? ((InfectadoZancudo)z).Presa != null : ((InfectadoAnzuelo)z).Presa != null,
                        (cuenta, dt) => { Sesion.Actual.EnviarComando(s.Jugador, new ComandoDeJugador { Rumbo = s.transform.eulerAngles.y, Pulsos = cuenta }); s.Paso(dt); z.Paso(dt, objetivos); Physics.SyncTransforms(); }, f);
                    if (!atado || !trabada) f.Add(modo + ": agarrado camina o tira");
                    if (s.Cuerpo.Motor.Atado || s.AgarradoPor != null) f.Add(modo + ": al final queda atado");
                }));
            CerrarVistaDeForcejeo();
            return todo;
        }

        // Arenas de olas con la escuadra: el companero agarrado forcejea solo (MandoDeOlas) y la persona con sus pulsaciones.
        [Coherencia("FORCEJEO-OLAS")]
        static List<string> ForcejeoOlas()
        {
            var r = OlasConEscuadra((a, mando, f) =>
            {
                var yo = a.Supervivientes[0];
                var z = Infectado.Crear<InfectadoAnzuelo>(a.transform, 950, "AnzueloDePrueba");
                z.Aparecer(yo.transform.position + Vector3.forward * 8f);
                var objetivos = new List<SupervivienteZombi> { yo };
                ForcejeoDeSuperviviente("olas", yo, z,
                    () => { for (int i = 0; i < 200 && yo.AgarradoPor != z; i++) { z.Paso(0.05f, objetivos); Physics.SyncTransforms(); } if (yo.AgarradoPor != z) { z.Empujar(yo.transform.position); yo.Agarrado(z); } return true; },
                    () => z.Presa != null,
                    (cuenta, dt) => { Sesion.Actual.EnviarComando(yo.Jugador, new ComandoDeJugador { Rumbo = yo.transform.eulerAngles.y, Pulsos = cuenta }); yo.Paso(dt); z.Paso(dt, objetivos); Physics.SyncTransforms(); }, f);
                // El companero de verdad: su mando manda el contador de bot y se suelta sin que nadie lo ayude.
                var otro = a.Supervivientes[1];
                var z2 = Infectado.Crear<InfectadoAnzuelo>(a.transform, 951, "AnzueloDePrueba2");
                z2.Aparecer(otro.transform.position + Vector3.forward * 8f);
                otro.Agarrado(z2);
                float solo = -1f;
                for (float t = 0f; t < 8f && solo < 0f; t += PasoDeForcejeo)
                {
                    Sesion.Actual.EnviarComando(otro.Jugador, mando.Companero(1, otro, PasoDeForcejeo));
                    otro.Paso(PasoDeForcejeo); otro.Salud.Heal(1);
                    if (otro.AgarradoPor == null) solo = t;
                }
                if (solo < 3f || solo > 6f) f.Add($"olas: el companero agarrado se suelta solo en {solo:0.00} s (va de 3 a 6)");
            });
            CerrarVistaDeForcejeo();
            return r;
        }

        // Bestiario: la bestia del cable agarra, la persona se suelta forcejeando y la bestia queda sin presa.
        [Coherencia("FORCEJEO-BESTIARIO")]
        static List<string> ForcejeoBestiario()
        {
            var f = new List<string>();
            using (var sala = new Sala())
            {
                var o = sala.Superviviente(Vector3.zero);
                var z = sala.Bicho(Prueba(Locomocion.Fijo, Ataque.Cable), new Vector3(0f, 0f, 7f));
                ForcejeoDeSuperviviente("bestiario", o, z,
                    () => { for (int i = 0; i < 150 && o.AgarradoPor != z; i++) sala.Paso(); return o.AgarradoPor == z; },
                    () => z.Presa != null,
                    (cuenta, dt) => { Sesion.Actual.EnviarComando(o.Jugador, new ComandoDeJugador { Rumbo = 180f, Pulsos = cuenta }); o.Paso(dt); z.Paso(dt, sala.Objetivos); Physics.SyncTransforms(); }, f);
            }
            CerrarVistaDeForcejeo();
            return f;
        }

        // La Plaga: el que abraza (ataque 32) agarra con el mismo AgarradoPor, asi que vale la misma regla.
        [Coherencia("FORCEJEO-PLAGA")]
        static List<string> ForcejeoPlaga()
        {
            var f = new List<string>();
            using (var sala = new Sala())
            {
                var o = sala.Superviviente(Vector3.zero);
                var ficha = SP.Vida.Plaga.FabricaZombi.Fichas.Todos.First(x => x.Ataque == 32);
                var z = SP.Vida.Plaga.ZombiVida.Crear(sala.Raiz, ficha, 0);
                z.Aparecer(new Vector3(0f, 0f, 4f));
                Physics.SyncTransforms();
                ForcejeoDeSuperviviente("plaga", o, z,
                    () => { for (int i = 0; i < 400 && o.AgarradoPor != z; i++) { z.Paso(0.05f, sala.Objetivos); Physics.SyncTransforms(); } return o.AgarradoPor == z; },
                    () => o.AgarradoPor != null,
                    (cuenta, dt) => { Sesion.Actual.EnviarComando(o.Jugador, new ComandoDeJugador { Rumbo = 180f, Pulsos = cuenta }); o.Paso(dt); z.Paso(dt, sala.Objetivos); Physics.SyncTransforms(); }, f);
            }
            CerrarVistaDeForcejeo();
            return f;
        }

        // Horda (soldados de la campana): la misma regla. El que no maneja la persona se suelta solo a ritmo de bot; el de la persona,
        // con sus pulsaciones, y mientras tanto la vista esta en pantalla. Recien suelto, no lo eligen de nuevo.
        [Coherencia("FORCEJEO-HORDA")]
        static List<string> ForcejeoHorda()
        {
            var f = new List<string>();
            HordaDirector d = null;
            try
            {
                d = HorMontar();
                var yo = HorPropios()[0];
                foreach (var otro in HorPropios()) if (otro != yo) otro.gameObject.SetActive(false);
                yo.Health.Initialize(yo.Id, 5000);
                Vector3? sitio = null;
                for (int a = 0; a < 360 && sitio == null; a += 15)
                {
                    var p = yo.transform.position + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 9f;
                    if (UnityEngine.AI.NavMesh.SamplePosition(p, out var h, 1f, UnityEngine.AI.NavMesh.AllAreas) && SP.Enemigos.KitDeEnemigo.LineaLibre(h.position + Vector3.up * 1.4f, yo.transform.position)) sitio = h.position;
                }
                if (sitio == null || !d.Aparecer(EspecieDeInfectado.Anzuelo, sitio.Value)) { f.Add("el Anzuelo no nace"); return f; }
                var z = ActorRegistry.All.Select(s => s != null ? s.GetComponent<EnemigoInfectado>() : null).Last(x => x != null && x.Especie == EspecieDeInfectado.Anzuelo);
                void Paso() { z.Tick(PasoDeForcejeo); Physics.SyncTransforms(); }
                // a) No es de la persona: forcejea a ritmo de bot y se suelta solo antes del limite de siempre.
                int zafadas = EnemigoInfectado.Zafadas;
                z.Agarrar(yo);
                if (z.Presa != yo) { f.Add("no agarra"); return f; }
                float solo = -1f;
                for (float t = 0f; t < 8f && solo < 0f; t += PasoDeForcejeo) { Paso(); if (z.Presa == null) solo = t; }
                if (EnemigoInfectado.Zafadas != zafadas + 1 || solo < 3f || solo >= EnemigoInfectado.SegundosDeAgarre) f.Add($"el que no maneja la persona no se suelta forcejeando (a los {solo:0.00} s, zafadas {EnemigoInfectado.Zafadas - zafadas})");
                if (yo.Motor.Atado || yo.Weapon.Trabada) f.Add("suelto, sigue atado");
                if (VistaDeForcejeo.ALaVista) f.Add("la vista aparece por un soldado que no maneja la persona");
                // b) Gracia: recien suelto no lo vuelve a elegir (aunque la recarga del que agarra estuviera lista).
                for (float t = 0f; t < ForcejeoDeAgarre.Gracia - 0.2f; t += PasoDeForcejeo) Paso();
                if (z.Presa != null) f.Add("lo reagarra dentro de la gracia");
                // c) De la persona: sin pulsar no sube; pulsando se suelta en 1,5 a 3 s, con la vista en pantalla mientras dura.
                bool poseido = yo.Brain.IsPossessedByPlayer;
                try
                {
                    yo.Brain.IsPossessedByPlayer = true;
                    z.Agarrar(yo);
                    if (z.Presa != yo) { f.Add("no agarra al de la persona"); return f; }
                    for (float t = 0f; t < 2f; t += PasoDeForcejeo) Paso();
                    if (z.Presa != yo || z.Forcejeo.Barra != 0f) f.Add($"la persona sin pulsar: presa {(z.Presa != null)}, barra {z.Forcejeo.Barra:0.00}");
                    if (!VistaDeForcejeo.ALaVista) f.Add("agarrada la persona no aparece la vista");
                    float debe = 0f, tardo = -1f;
                    for (float t = 0f; t < 2.9f && tardo < 0f; t += PasoDeForcejeo)
                    {
                        debe += 7f * PasoDeForcejeo; if (debe >= 1f) { debe -= 1f; MandoDeForcejeo.Pulso(); }
                        Paso();
                        if (z.Presa == null) tardo = t;
                    }
                    if (tardo < 1.5f || tardo > 3f) f.Add($"la persona a 7 por segundo se suelta en {tardo:0.00} s (va de 1,5 a 3)");
                    if (EnemigoInfectado.Zafadas != zafadas + 2) f.Add("no cuenta la zafada de la persona");
                    VistaDeForcejeo.Ocultar();
                    if (VistaDeForcejeo.ALaVista) f.Add("suelto, la vista sigue");
                    // d) Nunca colgado: muerto el que agarra, queda libre.
                    for (float t = 0f; t < ForcejeoDeAgarre.Gracia + 0.2f; t += PasoDeForcejeo) Paso();
                    z.Agarrar(yo); z.Soldado.Health.TakeDamage(99999, yo.Id); z.Tick(0.05f);
                    if (yo.Motor.Atado || yo.Weapon.Trabada) f.Add("muerto el que agarra, sigue atado");
                }
                finally { yo.Brain.IsPossessedByPlayer = poseido; }
            }
            finally { HorCerrar(d); CerrarVistaDeForcejeo(); }
            return f;
        }

        // La vista sola: aparece al pedirla, se va sola, la tecla parpadea rapido, y el boton tactil sale solo si hay pantalla tactil.
        [Coherencia("FORCEJEO-VISTA")]
        static List<string> ForcejeoVista()
        {
            var f = new List<string>();
            try
            {
                VistaDeForcejeo.ForzarTactil = false;
                VistaDeForcejeo.Mostrar(0.4f);
                var v = VistaDeForcejeo.Actual;
                if (v == null || !VistaDeForcejeo.ALaVista) { f.Add("pedida, no aparece"); return f; }
                if (Mathf.Abs(VistaDeForcejeo.BarraMostrada - 0.4f) > 0.001f) f.Add("no muestra la barra pedida");
                var relleno = v.GetComponentsInChildren<UnityEngine.UI.Image>(true).First(i => i.name == "Relleno");
                float ancho = relleno.rectTransform.sizeDelta.x;
                VistaDeForcejeo.Mostrar(0.8f);
                if (relleno.rectTransform.sizeDelta.x < ancho * 1.9f) f.Add("el relleno no crece con la barra");
                var textos = v.GetComponentsInChildren<UnityEngine.UI.Text>(true);
                string tecla = MandoDeForcejeo.NombreDeLaTecla;
                if (tecla != "F") f.Add("la tecla por defecto no es [F]: " + tecla);
                if (!textos.Any(t => t.text == tecla)) f.Add("no dibuja la tecla " + tecla);
                if (!textos.Any(t => t.text.Contains("APRETÁ [" + tecla + "]"))) f.Add("el cartel no dice que tecla apretar");
                if (textos.Any(t => t.font == null)) f.Add("texto sin fuente");
                bool tactilReal = UnityEngine.InputSystem.Touchscreen.current != null;
                if (VistaDeForcejeo.BotonALaVista != tactilReal) f.Add("sin pantalla tactil aparece el boton (o con ella no)");
                VistaDeForcejeo.ForzarTactil = true; VistaDeForcejeo.Mostrar(0.8f);
                if (!VistaDeForcejeo.BotonALaVista) f.Add("con pantalla tactil no aparece el boton");
                var boton = v.GetComponentsInChildren<RectTransform>(true).First(t => t.name == "BotonDeForcejeo");
                if (boton.sizeDelta.x < 160f || boton.sizeDelta.y < 160f) f.Add("el boton tactil es chico");
                // Parpadeo: entre 8 y 12 cambios de oscura a clara por segundo.
                int cambios = 0; bool antes = VistaDeForcejeo.Encendida(0f);
                for (float t = 0f; t < 1f; t += 0.001f) { bool e = VistaDeForcejeo.Encendida(t); if (e && !antes) cambios++; antes = e; }
                if (cambios < 8 || cambios > 12) f.Add($"la tecla parpadea {cambios} veces por segundo (va de 8 a 12)");
                // La API publica del mando tactil.
                byte c0 = MandoDeForcejeo.Cuenta; MandoDeForcejeo.Pulso(); MandoDeForcejeo.Pulso();
                if (unchecked((byte)(MandoDeForcejeo.Cuenta - c0)) != 2) f.Add("Pulso() no suma al contador");
                VistaDeForcejeo.Ocultar();
                if (VistaDeForcejeo.ALaVista || VistaDeForcejeo.BotonALaVista) f.Add("ocultada, sigue en pantalla");
            }
            finally { CerrarVistaDeForcejeo(); }
            return f;
        }
    }
}
