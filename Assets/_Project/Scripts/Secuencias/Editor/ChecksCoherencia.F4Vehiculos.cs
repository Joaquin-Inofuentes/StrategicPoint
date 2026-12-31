using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Secuencias;

namespace SP.EditorTools
{
    // Fase 4, areas D (lancha) y E (helicoptero): una comprobacion por cada enemigo o peligro nuevo. Cada una mira lo mismo: que se
    // anuncie antes de pegar, que quieto pegue, que moviendose se esquive y que se pueda bajar.
    public static partial class ChecksCoherencia
    {
        // Avanza con lo que diga 'mando' hasta que se cumpla o pasen los segundos. True si se cumplio.
        static bool F4Pasar(Secuencia s, System.Func<Control> mando, System.Func<bool> hasta, float segundos)
        {
            for (float t = 0f; t < segundos; t += DtSec)
            {
                if (hasta()) return true;
                s.Paso(mando(), DtSec);
                if (s.Fase != FaseDeSecuencia.Jugando) return hasta();
            }
            return hasta();
        }

        static Control F4Quieto() => new Control();
        static Control F4HaciaX(MisionLancha s, float x) => new Control { Lado = Mathf.Clamp((x - s.Lateral) * 2f, -1f, 1f) };
        static Control F4Piloto(Secuencia s) { var c = new Control(); s.Pilotar(ref c); c.Disparar = false; return c; }
        static Blanco F4Buscar(Secuencia s, string tipo) => s.Blancos.FirstOrDefault(b => b.Vivo && b.Tipo == tipo);

        [Coherencia("F4-VEH-TRAMOS la lancha tiene los tramos a la mitad (450 m en vez de 900) y el bot medio la gana en menos tiempo")]
        static List<string> F4Tramos()
        {
            var f = new List<string>();
            ConMision<MisionLancha>(s =>
            {
                float antes = 0f;
                foreach (float p in s.PuntosDeControl.Append(s.Meta)) { if (Mathf.Abs(p - antes - 450f) > 1f) f.Add($"tramo de {p - antes:0} m"); antes = p; }
                return null;
            });
            var c = JugarMedio<MisionLancha>(101);
            if (!c.Gana || c.Tiempo < 110f || c.Tiempo > 240f) f.Add($"gana={c.Gana} tiempo={c.Tiempo:0}s");
            return f;
        }

        [Coherencia("F4-VEH-BOMBAS una bomba reventada por un tiro, un tiburon o el casco dana a las lanchas enemigas cercanas y no a las lejanas")]
        static List<string> F4Bombas()
        {
            var f = new List<string>();
            foreach (string causa in new[] { "tiro", "tiburon", "casco" })
                ConMision<MisionLancha>(s =>
                {
                    s.Traer("escolta"); s.Traer("escolta lejos");
                    F4Pasar(s, () => F4Piloto(s), () => false, 5f);   // que cada una llegue a su distancia
                    var cerca = s.Blancos.Where(b => b.Tipo == "escolta").OrderBy(b => b.T.position.z).First(); var lejos = s.Blancos.Where(b => b.Tipo == "escolta").OrderBy(b => b.T.position.z).Last();
                    float vida = cerca.Vida, vidaLejos = lejos.Vida;
                    var donde = cerca.Posicion;
                    Blanco bomba;
                    if (causa == "casco")
                    {
                        // La bomba delante de la proa y la escolta pegada a ella.
                        bomba = s.SoltarBomba(s.Avance + 4f, s.Lateral);
                        cerca.Mover = null; cerca.T.position = bomba.T.position + new Vector3(3f, 0f, 3f);
                        float antes = s.DanoRecibido;
                        F4Pasar(s, F4Quieto, () => !bomba.Vivo, 2f);
                        if (s.DanoRecibido - antes < 20f) f.Add("chocar la bomba no me dana");
                    }
                    else
                    {
                        bomba = s.SoltarBomba(donde.z - 4f, donde.x - MisionLancha.Centro(donde.z - 4f));
                        if (causa == "tiro") s.Destruir(bomba);
                        else
                        {
                            s.Traer("tiburon");
                            var t = F4Buscar(s, "tiburon");
                            cerca.Mover = null; bomba.Mover = null; bomba.T.position = donde + new Vector3(0f, -1f, -4f);
                            t.Mover += (yo, dt) => { };
                            F4Pasar(s, F4Quieto, () => { if (bomba.Vivo && t.Vivo) bomba.T.position = new Vector3(t.T.position.x, 0.2f, t.T.position.z); cerca.T.position = bomba.T.position + new Vector3(3f, 0f, 3f); return !bomba.Vivo; }, 1f);
                            if (s.BombasMordidas != 1) f.Add("el tiburon no revienta la bomba");
                        }
                    }
                    if (bomba.Vivo) f.Add(causa + ": la bomba no explota");
                    if (cerca.Vida >= vida) f.Add($"{causa}: la lancha enemiga de al lado no recibe dano ({vida:0} -> {cerca.Vida:0})");
                    if (lejos.Vida < vidaLejos) f.Add(causa + ": tambien dana a la que esta lejos");
                    if (s.EnemigosPorBomba < 1) f.Add(causa + ": no la cuenta");
                    return null;
                });
            ConMision<MisionLancha>(s =>
            {
                s.Traer("bombardera");
                var b = F4Buscar(s, "bombardera");
                float aviso = 0f; bool titila = false;
                F4Pasar(s, F4Quieto, () =>
                {
                    if (((Transform)b.Dato).localScale.x > 0.9f) { titila = true; aviso += DtSec; }
                    return s.Blancos.Any(x => x.Tipo == "bomba");
                }, 12f);
                if (!s.Blancos.Any(x => x.Tipo == "bomba")) f.Add("la bombardera no suelta bombas");
                if (!titila || aviso < 0.7f) f.Add($"suelta sin avisar (baliza {aviso:0.0}s)");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-TIBURON la aleta ronda, avisa y embiste por tu linea: quieto muerde, corriendose no, y se lo puede bajar")]
        static List<string> F4Tiburon()
        {
            var f = new List<string>();
            foreach (bool esquiva in new[] { false, true })
                ConMision<MisionLancha>(s =>
                {
                    s.Traer("tiburon");
                    var t = F4Buscar(s, "tiburon");
                    if (t.T.GetComponentsInChildren<Renderer>().Length < 3) f.Add("el tiburon no tiene cuerpo");
                    float aviso = 0f, linea = 0f;
                    F4Pasar(s, () =>
                    {
                        if (t.P == 1f) { aviso += DtSec; linea = t.V.y; }
                        return esquiva && t.P >= 1f ? new Control { Lado = linea > 0f ? -1f : 1f } : F4HaciaX(s, 0f);
                    }, () => !t.Vivo, 12f);
                    if (s.Embestidas != 1) f.Add("no embiste");
                    if (aviso < 0.9f) f.Add($"avisa solo {aviso:0.00}s antes");
                    if (esquiva && s.Mordidas > 0) f.Add("corriendose igual muerde");
                    if (!esquiva && s.Mordidas != 1) f.Add($"quieto no muerde ({s.Mordidas})");
                    return null;
                });
            ConMision<MisionLancha>(s =>
            {
                s.Traer("tiburon");
                var t = F4Buscar(s, "tiburon");
                F4Pasar(s, () => { var c = new Control(); s.Pilotar(ref c); return c; }, () => !t.Vivo, 12f);
                if (s.Embestidas > 0 && s.Mordidas > 0) f.Add("el piloto experto ni lo baja ni lo esquiva");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-OLAS la de frente frena, la cruzada empuja de costado, se ven venir y siempre queda un paso libre")]
        static List<string> F4Olas()
        {
            var f = new List<string>();
            foreach (string cual in new[] { "ola de frente", "ola cruzada" })
                foreach (bool porElPaso in new[] { false, true })
                    ConMision<MisionLancha>(s =>
                    {
                        s.Traer(cual);
                        var o = s.Olas.First(x => x.Activa);
                        if (o.Z - s.Avance < 60f) f.Add(cual + ": aparece encima");
                        // La ola de prueba tapa la derecha (centro +4,5): el paso queda a la izquierda.
                        float destino = porElPaso ? -8.5f : o.X, v0 = 0f, vMin = 99f, antes = s.Avance;
                        if (!F4Pasar(s, () => { v0 = (s.Avance - antes) / DtSec; antes = s.Avance; return F4HaciaX(s, destino); }, () => o.Pego, 8f)) { f.Add(cual + ": no llega nunca"); return null; }
                        float lat = s.Lateral, corrido = 0f; antes = s.Avance;
                        F4Pasar(s, F4Quieto, () => { if (s.Avance > antes) vMin = Mathf.Min(vMin, (s.Avance - antes) / DtSec); antes = s.Avance; corrido = Mathf.Max(corrido, (s.Lateral - lat) * o.Lado); return false; }, 1.2f);
                        if (porElPaso) { if (s.OlasSufridas > 0) f.Add(cual + ": por el paso libre tambien pega"); return null; }
                        if (s.OlasSufridas != 1) f.Add(cual + ": de lleno no pega");
                        if (cual == "ola de frente" && vMin > v0 * 0.6f) f.Add($"la de frente casi no frena ({v0:0.0} -> {vMin:0.0} m/s)");
                        if (cual == "ola cruzada" && corrido < 3f) f.Add($"la cruzada casi no empuja ({corrido:0.0} m)");
                        return null;
                    });
            return f;
        }

        [Coherencia("F4-VEH-CURVAS el rio tiene curvas cerradas senalizadas que tiran la lancha hacia afuera")]
        static List<string> F4Curvas()
        {
            var f = new List<string>();
            ConMision<MisionLancha>(s =>
            {
                if (s.Curvas.Count < 5) f.Add($"solo {s.Curvas.Count} curvas cerradas");
                int flechas = s.transform.Find("Mundo").Cast<Transform>().Count(t => t.name == "Flecha");
                if (flechas < s.Curvas.Count * 3) f.Add($"{flechas} flechas para {s.Curvas.Count} curvas");
                // Fuera de las tormentas: adentro manda el viento.
                var libres = s.Curvas.Where(z => MisionLancha.Tormentas.All(t => z < t.x - 40f || z > t.y + 40f)).ToArray();
                if (libres.Length < 3) { f.Add($"solo {libres.Length} curvas fuera de las tormentas"); return null; }
                float curva = libres[0];
                if (!Llegar(s, curva - 25f)) { f.Add("no llega a la primera curva"); return null; }
                float afuera = -Mathf.Sign(MisionLancha.Curvatura(curva));
                F4Pasar(s, () => F4HaciaX(s, 0f), () => s.Avance > curva - 12f, 3f);
                float lat = s.Lateral, corrido = 0f;
                F4Pasar(s, F4Quieto, () => { corrido = Mathf.Max(corrido, (s.Lateral - lat) * afuera); return s.Avance > curva + 15f; }, 3f);
                if (corrido < 0.6f) f.Add($"sin timon la curva no saca la lancha ({corrido:0.0} m)");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-ROCAS rocas y escombros: siempre hay paso, chocar dana una vez y frena, y los escombros se rompen a tiros")]
        static List<string> F4Rocas()
        {
            var f = new List<string>();
            for (int semilla = 100; semilla < 110; semilla++)
                ConMision<MisionLancha>(s =>
                {
                    if (s.Rocas.Count < 15) f.Add($"semilla {semilla}: solo {s.Rocas.Count} rocas");
                    foreach (var r in s.Rocas)
                    {
                        float libre = Mathf.Max(r.X - r.Radio - 0.9f + 11f, 11f - (r.X + r.Radio + 0.9f));
                        if (libre < 8f) f.Add($"semilla {semilla}: roca en {r.Z:0} deja {libre:0.0} m");
                        if (s.Minas.Any(m => Mathf.Abs(m.Z - r.Z) < 9f)) f.Add($"semilla {semilla}: roca en {r.Z:0} pegada a una mina");
                    }
                    return null;
                }, semilla);
            ConMision<MisionLancha>(s =>
            {
                var r = s.Rocas[0];
                if (!Llegar(s, r.Z - 45f)) { f.Add("no llega a la roca"); return null; }
                if (!F4Pasar(s, () => F4HaciaX(s, r.X), () => r.Tocada, 5f)) { f.Add("yendo derecho no la choca"); return null; }
                int choques = s.Choques;
                F4Pasar(s, () => F4HaciaX(s, r.X), () => s.Avance > r.Z + 5f, 3f);
                if (s.Choques > choques) f.Add("la misma roca pega dos veces");
                return null;
            });
            ConMision<MisionLancha>(s =>
            {
                s.Traer("escombros");
                var e = F4Buscar(s, "escombro");
                if (e.T.GetComponentsInChildren<Renderer>().Length == 0) f.Add("el escombro no se ve");
                s.Paso(new Control(), DtSec);
                for (int i = 0; i < 5; i++) e.Vida -= 1f;
                if (e.Vida > 0f) f.Add("hacen falta mas de 5 tiros para romper un escombro");
                e.Vida = 5f;
                if (!F4Pasar(s, () => F4HaciaX(s, e.X), () => !e.Vivo, 8f) || s.Choques < 1) f.Add("pasar por arriba de un escombro no pega");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-TORMENTAS tres tormentas en el rio, cada una con rafagas avisadas, y ningun objeto se crea en la partida")]
        static List<string> F4Tormentas()
        {
            var f = new List<string>();
            if (MisionLancha.Tormentas.Length < 3) f.Add("menos de tres tormentas");
            ConMision<MisionLancha>(s =>
            {
                int objetos = s.GetComponentsInChildren<Transform>(true).Length;
                var avisadas = new bool[MisionLancha.Tormentas.Length];
                var antes = SP.Ambiente.FaseDelHuracan.Calma;
                Volar(s, () =>
                {
                    var h = s.Huracan;
                    var fase = h != null ? h.Fase : SP.Ambiente.FaseDelHuracan.Calma;
                    if (fase == SP.Ambiente.FaseDelHuracan.Rafaga && antes != fase)
                    {
                        if (antes != SP.Ambiente.FaseDelHuracan.Aviso) f.Add($"rafaga sin aviso en {s.Avance:0}");
                        for (int i = 0; i < avisadas.Length; i++) if (s.Avance >= MisionLancha.Tormentas[i].x && s.Avance <= MisionLancha.Tormentas[i].y) avisadas[i] = true;
                    }
                    antes = fase;
                    return s.Avance > MisionLancha.Tormentas[MisionLancha.Tormentas.Length - 1].y || s.Caidas > 2;
                }, true);
                for (int i = 0; i < avisadas.Length; i++) if (!avisadas[i]) f.Add($"la tormenta {i + 1} no tiene rafagas");
                int ahora = s.GetComponentsInChildren<Transform>(true).Length;
                if (ahora > objetos) f.Add($"se crearon {ahora - objetos} objetos en plena partida");
                return null;
            });
            return f;
        }

        static List<string> F4Variedad<T>(string[] tipos) where T : Secuencia
        {
            var f = new List<string>();
            for (int semilla = 100; semilla < 105; semilla++)
                ConMision<T>(s =>
                {
                    int objetos = s.GetComponentsInChildren<Transform>(true).Length;
                    var vistos = new HashSet<string>();
                    Volar(s, () =>
                    {
                        foreach (var b in s.Blancos) vistos.Add(b.Tipo);
                        if (s is MisionLancha l) foreach (var o in l.Olas) if (o.Activa) vistos.Add(o.Lado == 0f ? "ola de frente" : "ola cruzada");
                        return s.Fase == FaseDeSecuencia.Final || s.Caidas >= 5;
                    }, true);
                    foreach (var t in tipos) if (!vistos.Contains(t)) f.Add($"{s.Id} semilla {semilla}: no aparece {t}");
                    if (s is MisionArtillero a && a.LadosVistos != 63) f.Add($"semilla {semilla}: los drones no llegan de los seis lados ({System.Convert.ToString(a.LadosVistos, 2)})");
                    int ahora = s.GetComponentsInChildren<Transform>(true).Length;
                    if (ahora > objetos) f.Add($"{s.Id} semilla {semilla}: {ahora - objetos} objetos creados en plena partida");
                    return null;
                }, semilla);
            return f;
        }

        [Coherencia("F4-VEH-VARIEDAD en cada partida aparece todo lo nuevo, sin crear objetos despues de cargar")]
        static List<string> F4VariedadDeVehiculos() =>
            F4Variedad<MisionLancha>(new[] { "escolta", "nido", "mina", "bomba", "bombardera", "tiburon", "escombro", "ola de frente", "ola cruzada", "urraca" })
            .Concat(F4Variedad<MisionArtillero>(new[] { "camioneta", "puesto", "cohete", "dron", "suicida", "moto", "camion bomba", "carguero", "locomotora", "rival" })).ToList();

        [Coherencia("F4-VEH-TREN el tren de carga llega con gente, frena al quedarse sin nadie, queda atras y vuelve el mismo tren cargado")]
        static List<string> F4TrenDeCarga()
        {
            var f = new List<string>();
            ConMision<MisionArtillero>(s =>
            {
                s.Traer("tren de carga");
                var c = s.Carga;
                var loco = c.Loco; var vagon = c.Vagones[0];
                if (c.Z > s.Avance - 60f) f.Add("aparece encima en vez de llegar por la via");
                if (s.GenteEnElTren < 4) f.Add($"trae {s.GenteEnElTren} enemigos");
                int salidas = c.Salidas;
                if (!F4Pasar(s, F4Quieto, () => c.Fase == FaseDeCarga.AlLado, 20f)) { f.Add("no alcanza al convoy"); return null; }
                foreach (var b in c.Gente)
                    if (Mathf.Abs(b.T.position.x - MisionArtillero.Centro(b.T.position.z) - MisionArtillero.Via) > 2.5f || b.T.position.y < 0.8f) { f.Add("la gente no va sobre los vagones"); break; }
                F4Pasar(s, () => F4Piloto(s), () => false, 5f);
                if (c.Fase != FaseDeCarga.AlLado) f.Add("frena con gente arriba");
                foreach (var b in c.Gente.ToArray()) s.Destruir(b);
                s.Paso(new Control(), DtSec);
                if (c.Fase != FaseDeCarga.Frena || c.Frenadas != 1) f.Add("sin nadie arriba no frena");
                float v = c.V, atras = c.Z - s.Avance;
                F4Pasar(s, () => F4Piloto(s), () => false, 3f);
                if (c.V > v - 5f || c.Z - s.Avance > atras - 8f) f.Add($"no frena o no queda atras ({v:0.0} -> {c.V:0.0} m/s, {atras:0} -> {c.Z - s.Avance:0} m)");
                if (!loco.gameObject.activeSelf) f.Add("desaparece de golpe al frenar");
                if (!F4Pasar(s, () => { var m = new Control(); s.Pilotar(ref m); return m; }, () => c.Fase == FaseDeCarga.Lejos, 40f)) { f.Add("no se guarda para la proxima"); return null; }
                s.Traer("tren de carga");
                if (c.Salidas != salidas + 1 || c.Loco != loco || c.Vagones[0] != vagon || !loco.gameObject.activeSelf || s.GenteEnElTren < 4) f.Add("no vuelve el mismo tren cargado");
                return null;
            });
            ConMision<MisionArtillero>(s =>
            {
                // Jugada de verdad por el piloto: sale las tres veces del recorrido y casi siempre lo frena.
                Volar(s, () => s.Fase == FaseDeSecuencia.Final || s.Caidas >= 3, true);
                if (s.Carga.Salidas < 3) f.Add($"en la mision sale {s.Carga.Salidas} veces");
                if (s.Carga.Frenadas < 2) f.Add($"el piloto experto lo frena {s.Carga.Frenadas} veces");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-MOTOS llegan en grupo desde atras, zigzaguean y caen con pocos tiros")]
        static List<string> F4Motos()
        {
            var f = new List<string>();
            ConMision<MisionArtillero>(s =>
            {
                s.Traer("motos");
                var motos = s.Blancos.Where(b => b.Tipo == "moto").ToArray();
                if (motos.Length < 3) f.Add($"llegan {motos.Length}");
                if (motos.Any(m => m.T.position.z > s.Avance - 60f)) f.Add("aparecen encima");
                if (motos.Any(m => m.Vida > 6f)) f.Add("aguantan demasiado");
                if (motos.Any(m => m.T.GetComponentsInChildren<Renderer>().Length < 4)) f.Add("sin moto o sin piloto");
                float min = 99f, max = -99f; bool llego = false;
                F4Pasar(s, F4Quieto, () =>
                {
                    var m = motos[0]; if (!m.Vivo) return true;
                    float x = m.T.position.x - MisionArtillero.Centro(m.T.position.z);
                    min = Mathf.Min(min, x); max = Mathf.Max(max, x);
                    llego |= Mathf.Abs(m.T.position.z - s.Avance) < 45f;
                    return false;
                }, 14f);
                if (!llego) f.Add("no alcanzan al convoy");
                if (max - min < 5f) f.Add($"no zigzaguean ({max - min:0.0} m)");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-CAMION-BOMBA tarda en llegar, si llega lo paga el convoy y si revienta antes arrastra a los de al lado")]
        static List<string> F4CamionBomba()
        {
            var f = new List<string>();
            ConMision<MisionArtillero>(s =>
            {
                s.Traer("camion bomba");
                var b = F4Buscar(s, "camion bomba");
                float t = 0f, antes = s.Escoltado;
                F4Pasar(s, F4Quieto, () => { t += DtSec; if (b.Vivo) antes = s.Escoltado; return !b.Vivo; }, 25f);
                if (s.CamionesBombaQueLlegaron != 1) f.Add("sin tirarle no llega");
                if (t < 6f) f.Add($"llega en {t:0.0}s: no da tiempo");
                if (antes - s.Escoltado < 12f) f.Add($"el convoy casi no lo siente ({antes:0} -> {s.Escoltado:0})");
                return null;
            });
            ConMision<MisionArtillero>(s =>
            {
                s.Traer("camion bomba"); s.Traer("motos");
                var b = F4Buscar(s, "camion bomba"); var m = F4Buscar(s, "moto");
                float convoy = s.Escoltado;
                m.T.position = b.T.position + new Vector3(4f, 0f, 0f);
                s.Destruir(b);
                if (m.Vivo) f.Add("la explosion no alcanza a la moto de al lado");
                if (s.Escoltado < convoy) f.Add("reventarlo lejos igual dana al convoy");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-DRONES entran por los seis lados, no tiran hasta plantarse a la vista y todos quedan dentro del arco del arma")]
        static List<string> F4Drones()
        {
            var f = new List<string>();
            ConMision<MisionArtillero>(s =>
            {
                var entradas = new Dictionary<int, Vector3>();   // por lado: el recorrido tambien trae tandas y corre el turno
                for (int n = 0; n < 14 && entradas.Count < 6; n++)
                {
                    foreach (var viejo in s.Blancos.Where(b => b.Vivo).ToArray()) s.Destruir(viejo);
                    s.Paso(new Control(), DtSec);
                    s.Traer("drones");
                    var d = F4Buscar(s, "dron");
                    int lado = s.UltimoLado;
                    entradas[lado] = ((d.T.position - s.Camara.transform.position).normalized);
                    bool pronto = false;
                    F4Pasar(s, F4Quieto, () => { foreach (var b in s.Blancos.ToArray()) if (b.Vivo && b != d) s.Destruir(b); if (d.Vivo && d.Aviso >= 0f && Vector3.Distance(d.V, new Vector3(-22f, -4f, -8f)) > 12f) pronto = true; return !d.Vivo || Vector3.Distance(d.V, new Vector3(-22f, -4f, -8f)) < 1f; }, 12f);
                    if (pronto) f.Add($"lado {lado}: tira antes de estar a la vista");
                    var v = d.T.position - s.Camara.transform.position;
                    float r = Mathf.DeltaAngle(-90f, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg), e = Mathf.Asin(v.normalized.y) * Mathf.Rad2Deg;
                    if (Mathf.Abs(r) > 68f || e < -58f || e > 8f) f.Add($"lado {lado}: queda fuera del arco ({r:0}, {e:0})");
                    if (s.Fase != FaseDeSecuencia.Jugando) break;
                }
                foreach (int i in entradas.Keys)
                    foreach (int j in entradas.Keys)
                        if (i < j && Vector3.Angle(entradas[i], entradas[j]) < 25f) f.Add($"las entradas {i} y {j} son casi la misma");
                if (s.LadosVistos != 63) f.Add("faltan lados: " + System.Convert.ToString(s.LadosVistos, 2));
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-SUICIDA titila antes de tirarse: quieto pega, corriendose no, y se lo puede bajar en el aire")]
        static List<string> F4Suicida()
        {
            var f = new List<string>();
            foreach (bool esquiva in new[] { false, true })
                ConMision<MisionArtillero>(s =>
                {
                    s.Traer("suicida");
                    var d = F4Buscar(s, "suicida");
                    float aviso = 0f, antes = 0f, golpe = 0f; bool enVuelo = false;
                    F4Pasar(s, () =>
                    {
                        if (d.Q == 1f && d.X >= 0f) aviso += DtSec;
                        enVuelo |= d.Q == 2f;
                        antes = s.DanoRecibido;
                        return esquiva && d.Q == 2f ? new Control { Lado = 1f, Marcha = 1f } : F4Quieto();
                    }, () => { if (!d.Vivo) golpe = s.DanoRecibido - antes; return !d.Vivo; }, 15f);
                    if (!enVuelo) f.Add("no se tira");
                    if (aviso < 1f) f.Add($"titila {aviso:0.0}s antes de tirarse");
                    if (!esquiva && golpe < 15f) f.Add($"quieto no pega ({golpe:0})");
                    if (esquiva && golpe > 0f) f.Add($"corriendose pega igual ({golpe:0})");
                    if (d.VidaBase > 4f) f.Add("aguanta demasiado para bajarlo en el aire");
                    return null;
                });
            return f;
        }

        static Control F4Apuntar(Secuencia s, Vector3 a, bool tira)
        {
            var v = a - s.Camara.transform.position;
            float frente = s is MisionArtillero ? -90f : 0f;
            return new Control { Rumbo = Mathf.DeltaAngle(frente, Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg), Elevacion = Mathf.Asin(v.normalized.y) * Mathf.Rad2Deg, Disparar = tira };
        }

        static int F4Gasto(Transform t) => SP.Vehicles.DesgasteVisual.De(t).Tramo;

        // Con el clic derecho apretado y la mira encima: se ve mas grande, sigue en la mira y al soltar vuelve.
        static string F4ZoomSobre(Secuencia s, string que, System.Func<Blanco> cual)
        {
            // Hasta tenerlo quieto en la mira, sin zoom.
            if (!F4Pasar(s, () => F4Apuntar(s, cual().Posicion, false), () => s.EnLaMira(out _) == cual(), 6f)) return que + ": no se lo puede apuntar";
            float normal = s.Camara.fieldOfView;
            s.PedirZoom(true);
            int enMira = 0, cuadros = 0;
            F4Pasar(s, () => F4Apuntar(s, cual().Posicion, false), () => { if (s.Zoom01 > 0.95f) { cuadros++; if (s.EnLaMira(out _) != null) enMira++; } return cuadros >= 15; }, 3f);
            float cerca = s.Camara.fieldOfView;
            var p = s.Camara.WorldToViewportPoint(cual().Posicion);
            s.PedirZoom(false);
            F4Pasar(s, () => F4Apuntar(s, cual().Posicion, false), () => false, 0.6f);
            if (cerca > normal * 0.6f) return $"{que}: el zoom no acerca ({normal:0} -> {cerca:0})";
            if (enMira < cuadros * 0.7f || cuadros < 15) return $"{que}: con zoom se pierde de la mira ({enMira} de {cuadros} cuadros)";
            if (p.z < 0f || Mathf.Abs(p.x - 0.5f) > 0.2f || Mathf.Abs(p.y - 0.5f) > 0.25f) return $"{que}: con zoom queda corrido en pantalla ({p.x:0.00}, {p.y:0.00})";
            return Mathf.Abs(s.Camara.fieldOfView - normal) > 2f ? $"{que}: al soltar no vuelve ({s.Camara.fieldOfView:0} de {normal:0})" : null;
        }

        [Coherencia("F4-VEH-ZOOM con el zoom se sigue apuntando al tiburon y a la gente del tren, y al soltar vuelve")]
        static List<string> F4ZoomDeVehiculos()
        {
            var f = new List<string>();
            void Ver(string x) { if (x != null) f.Add(x); }
            ConMision<MisionLancha>(s => { s.Traer("tiburon"); var t = F4Buscar(s, "tiburon"); Ver(F4ZoomSobre(s, "tiburon", () => t)); return null; });
            ConMision<MisionArtillero>(s =>
            {
                s.Traer("tren de carga");
                F4Pasar(s, () => F4Piloto(s), () => s.Carga.Fase == FaseDeCarga.AlLado, 20f);
                Ver(F4ZoomSobre(s, "tren", () => s.Carga.Gente.First(b => b.Vivo)));
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-MARCAS a tiros o con una bomba, cada enemigo nuevo marca impacto y destruccion en el cursor")]
        static List<string> F4Marcas()
        {
            var f = new List<string>();
            void ATiros<T>(string traer, string tipo) where T : Secuencia => ConMision<T>(s =>
            {
                if (s is MisionLancha l) l.Traer(traer); else ((MisionArtillero)(Secuencia)s).Traer(traer);
                var b = F4Buscar(s, tipo);
                int impactos = s.Hud.Cursor.Impactos, bajas = s.Hud.Cursor.Destrucciones;
                bool cayo = F4Pasar(s, () => F4Apuntar(s, b.Posicion, b.Edad > 0.5f), () => !b.Vivo || b.Vida <= 0f, 20f);
                if (!cayo) f.Add(tipo + ": a tiros no cae");
                if (s.Hud.Cursor.Impactos <= impactos) f.Add(tipo + ": los tiros no marcan impacto");
                if (s.Hud.Cursor.Destrucciones <= bajas) f.Add(tipo + ": no marca la destruccion");
                return null;
            });
            ATiros<MisionLancha>("tiburon", "tiburon"); ATiros<MisionLancha>("bombardera", "bombardera"); ATiros<MisionLancha>("escombros", "escombro");
            ATiros<MisionArtillero>("motos", "moto"); ATiros<MisionArtillero>("camion bomba", "camion bomba"); ATiros<MisionArtillero>("drones", "dron");
            ATiros<MisionArtillero>("suicida", "suicida"); ATiros<MisionArtillero>("tren de carga", "carguero");
            ConMision<MisionLancha>(s =>
            {
                s.Traer("escolta"); s.Paso(new Control(), DtSec);
                var e = F4Buscar(s, "escolta");
                e.Mover = null;
                var bomba = s.SoltarBomba(e.T.position.z - 3f, e.T.position.x - MisionLancha.Centro(e.T.position.z - 3f));
                int impactos = s.Hud.Cursor.Impactos, bajas = s.Hud.Cursor.Destrucciones;
                s.Destruir(bomba);
                if (e.Vivo) f.Add("la bomba no hunde a la escolta de al lado");
                if (s.Hud.Cursor.Destrucciones <= bajas || s.Hud.Cursor.Impactos <= impactos) f.Add("la escolta hundida por la bomba no marca");
                return null;
            });
            return f;
        }

        [Coherencia("F4-VEH-DESGASTE lanchas, convoy y trenes se ven cada vez mas golpeados y vuelven sanos al reponerse")]
        static List<string> F4DesgasteDeVehiculos()
        {
            var f = new List<string>();
            ConMision<MisionLancha>(s =>
            {
                s.Traer("bombardera"); s.Traer("escolta"); s.Paso(new Control(), DtSec);
                foreach (var tipo in new[] { "bombardera", "escolta" })
                {
                    var b = F4Buscar(s, tipo);
                    if (F4Gasto(b.T) != 0) f.Add(tipo + ": arranca golpeada");
                    b.Vida = b.VidaBase * 0.5f; s.Paso(new Control(), DtSec); int medio = F4Gasto(b.T);
                    b.Vida = b.VidaBase * 0.1f; s.Paso(new Control(), DtSec);
                    if (medio < 1 || F4Gasto(b.T) <= medio) f.Add($"{tipo}: no se desgasta de a poco ({medio} -> {F4Gasto(b.T)})");
                }
                if (F4Gasto(s.VehiculoPropio) != 0) f.Add("la lancha propia arranca golpeada");
                s.Herir(70f); s.Paso(new Control(), DtSec);
                if (F4Gasto(s.VehiculoPropio) < 2) f.Add("la lancha propia no muestra el dano");
                s.Herir(1000f);
                F4Pasar(s, F4Quieto, () => false, 0.1f);
                Volar(s, () => s.Fase == FaseDeSecuencia.Jugando, false, 6f);
                if (F4Gasto(s.VehiculoPropio) != 0) f.Add("al volver al control sigue golpeada");
                return null;
            });
            ConMision<MisionArtillero>(s =>
            {
                if (s.VehiculoEscoltado == null || F4Gasto(s.VehiculoEscoltado) != 0) f.Add("el convoy arranca golpeado");
                // El piloto esquiva pero no tira: los camiones bomba llegan y el helicoptero sigue en el aire.
                for (int i = 0; i < 4 && s.Escoltado >= 50f; i++) { s.Traer("camion bomba"); F4Pasar(s, () => F4Piloto(s), () => s.Escoltado < 50f, 12f); }
                if (s.Escoltado < 50f && F4Gasto(s.VehiculoEscoltado) < 2) f.Add($"el convoy con {s.Escoltado:0} de vida se ve sano");
                if (s.Escoltado >= 50f) f.Add("no se pudo medir el convoy");
                return null;
            });
            ConMision<MisionArtillero>(s =>
            {
                s.Traer("tren de carga");
                F4Pasar(s, () => F4Piloto(s), () => s.Carga.Fase == FaseDeCarga.AlLado, 20f);
                var v = s.Carga.Vagones[0];
                var gente = s.Carga.Gente.Where(b => b.P == 0f).ToArray();
                int sano = F4Gasto(v);
                s.Destruir(gente[0]); s.Paso(new Control(), DtSec); int uno = F4Gasto(v);
                s.Destruir(gente[1]); s.Paso(new Control(), DtSec); int vacio = F4Gasto(v);
                if (sano != 0 || uno <= sano || vacio <= uno) f.Add($"el vagon de carga no se desgasta de a poco ({sano}, {uno}, {vacio})");
                return null;
            });
            ConMision<MisionArtillero>(s =>
            {
                if (!Llegar(s, MisionArtillero.SalidaDelTren + 20f) || s.Locomotora == null) { f.Add("no sale el tren blindado"); return null; }
                var l = s.Locomotora;
                l.Vida = l.VidaBase * 0.3f; s.Paso(new Control(), DtSec);
                if (F4Gasto(l.T) < 3) f.Add("la locomotora blindada no muestra el dano");
                return null;
            });
            return f;
        }
    }
}
