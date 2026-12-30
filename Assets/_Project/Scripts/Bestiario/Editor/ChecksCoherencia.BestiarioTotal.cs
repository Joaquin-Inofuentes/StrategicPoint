using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
using SP.Bestiario;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Conteo oficial (PLAN_FASE_TOTAL §5.2): un tipo cuenta si pasa las cuatro pruebas; el resto son variantes.
    //  D1 firma: difiere en 2 o mas de las 5 casillas de la de cualquier otro.
    //  D2 rasgo: cada casilla que no es la comun cambia el combate (la misma arena con y sin ella da otra cosa). Sin ningun rasgo, no pasa.
    //  D3 respuesta: un bot que aplica la respuesta declarada recibe 25 % menos daño que uno quieto que dispara de frente.
    //  D4 silueta (SiluetasEnMascara) y ademas nombre unico y voz propia dentro de la familia.
    public static partial class ChecksCoherencia
    {
        const float PasoDeArena = 0.1f, DisparoCada = 0.3f, SegundosDeArena = 75f;
        // Juegos de arenas. Con SELECCION a SELECCION4 se eligen respuestas y mecanicas. El conteo oficial (D2 y D3) sale de la arena del
        // segundo juez (ChecksCoherencia.BestiarioJuez2.cs), que no se usa para elegir nada; VALIDACION es la anterior y ya no decide. Una validacion ya vista pasa a
        // seleccion (2 fue validacion y dio 100 de 112; 3 dio 88 de 112; 4 dio 105 de 112); la siguiente queda fijada en un commit anterior a medirla.
        sealed class Juego
        {
            public float[] Distancias; public float Lado; public int Semilla;
            public Vector2 Pilar = new Vector2(2.5f, 3.5f), Barrera = new Vector2(-1f, 5.5f);   // (x, z); x se espeja con Lado
        }
        static readonly Juego Seleccion = new Juego { Distancias = new[] { 3f, 9f, 16f }, Lado = 1f, Semilla = 0 };
        static readonly Juego Seleccion2 = new Juego { Distancias = new[] { 6f, 11f, 17f }, Lado = -1f, Semilla = 41 };
        static readonly Juego Seleccion3 = new Juego { Distancias = new[] { 5f, 12f, 15f }, Lado = -1f, Semilla = 97, Pilar = new Vector2(3f, 2.5f), Barrera = new Vector2(-0.5f, 7f) };
        static readonly Juego Seleccion4 = new Juego { Distancias = new[] { 4f, 10f, 18f }, Lado = 1f, Semilla = 173, Pilar = new Vector2(2f, 4.5f), Barrera = new Vector2(-2f, 6f) };
        static readonly Juego Validacion = new Juego { Distancias = new[] { 4.5f, 8f, 13.5f }, Lado = -1f, Semilla = 251, Pilar = new Vector2(3f, 4.5f), Barrera = new Vector2(-1.5f, 6.5f) };
        static Juego juego = Seleccion;
        static Vector3 Columna => new Vector3(juego.Pilar.x * juego.Lado, 0f, juego.Pilar.y);   // el reparo de la arena, igual para los dos bots

        struct Resultado
        {
            public int Dano, Bajas, Crias;
            public float Fin, Recorrido, Arrastre, Llegada;
            public bool DifiereEn(Medida m, Resultado o)
            {
                switch (m)
                {
                    case Medida.Dano: return Dano != o.Dano;
                    case Medida.Tiempo: return Mathf.Abs(Fin - o.Fin) > 0.25f;
                    case Medida.Llegada: return Mathf.Abs(Llegada - o.Llegada) > 0.25f;
                    case Medida.Bajas: return Bajas != o.Bajas;
                    case Medida.Recorrido: return Mathf.Abs(Recorrido - o.Recorrido) > 0.5f;
                    default: return Mathf.Abs(Arrastre - o.Arrastre) > 0.5f;
                }
            }
        }

        static void Obstaculo(Transform raiz, Vector3 centro, Vector3 medidas)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.transform.SetParent(raiz, false); c.transform.position = centro; c.transform.localScale = medidas;
        }

        static readonly Vector3[] Ronda = { new Vector3(3.5f, 0f, 3.5f), new Vector3(0f, 0f, 8f), new Vector3(-3.5f, 0f, 3.5f), Vector3.zero };

        // Tres iguales y dos salados comunes (la horda que reciben las auras) contra un tirador, con una barricada baja en el medio y una columna.
        // D3: el bot camina una ronda y dispara de frente; con 'responde' ejecuta ademas las jugadas declaradas por la ficha.
        // D2: quieto de frente, o 'camina' (ronda fija, pisa lo que quede en el piso).
        // 'remate': a los 6 s los tres caen de golpe (una granada), para ver lo que hacen al morir aun los que un solo tirador no llega a matar.
        static Resultado Combate(FichaDeEnemigo f, float distancia, bool responde, bool camina = false, bool remate = false, bool deFrenteYAndando = false)
        {
            var r = new Resultado();
            using (var s = new Sala(raiz =>
            {
                Obstaculo(raiz, Columna + Vector3.up * 1.5f, new Vector3(1.2f, 3f, 1.2f));
                Obstaculo(raiz, new Vector3(juego.Barrera.x * juego.Lado, 0.55f, juego.Barrera.y), new Vector3(5f, 1.1f, 0.4f));
            }))
            {
                s.Semilla = juego.Semilla;
                var o = s.Superviviente(Vector3.zero);
                var propios = new List<InfectadoDeBestiario>();
                for (int k = 0; k < 3; k++) propios.Add(s.Bicho(f, new Vector3((k - 1) * 2.2f, 0f, distancia + (k == 1 ? 0f : 1.5f))));
                for (int k = 0; k < 2; k++)
                {
                    var comun = Infectado.Crear(s.Raiz, 400 + k);
                    comun.Aparecer(new Vector3(k == 0 ? -3.5f : 3.5f, 0f, distancia + 3f));
                }
                int crias = 0, paso = 0;
                float agarrado = 0f, empujon = 0f;
                int tiros = 0;
                // Las jugadas declaradas por la ficha (solo el que responde).
                var que = Tactica.Nada;
                float lejos = 0f, cerca = float.MaxValue;
                if (responde)
                    foreach (var m in f.Maniobras)
                    {
                        que |= m.Que;
                        if ((m.Que & Tactica.Lejos) != 0) lejos = Mathf.Max(lejos, m.Metros);
                        if ((m.Que & Tactica.Cerca) != 0) cerca = Mathf.Min(cerca, m.Metros);
                    }
                CampoDePeligros.AlPedirCrias = (donde, n) =>
                {
                    for (int k = 0; k < n && crias < 30; k++, crias++)
                    {
                        var c = Infectado.Crear(s.Raiz, 500 + crias);
                        c.Aparecer(donde + new Vector3(k % 2 == 0 ? 0.8f : -0.8f, 0f, 0.3f));
                    }
                };
                var previas = new Dictionary<int, Vector3>();   // por id: los del tipo
                var antesDelJugador = o.transform.position;
                r.Llegada = SegundosDeArena;
                var enPie = new HashSet<int>();   // para contar caidas: el que se levanta y vuelve a caer cuenta dos
                float recarga = 0.5f, t = 0f;
                for (; t < SegundosDeArena; t += PasoDeArena)
                {
                    var blanco = Blanco(o, propios, que, tiros);
                    if (blanco != null)
                    {
                        var v = blanco.transform.position - o.transform.position; v.y = 0f;
                        if (v.sqrMagnitude > 0.01f) o.transform.rotation = Quaternion.LookRotation(v);
                    }
                    if (deFrenteYAndando)
                    {
                        // Los dos caminan la misma ronda, a la velocidad del jugador y sin mirar al enemigo; la respuesta la cambia solo cuando declara algo.
                        if (o.AgarradoPor == null)
                        {
                            var hacia = Vector3.Scale(Ronda[paso % Ronda.Length], new Vector3(juego.Lado, 1f, 1f)) - o.transform.position; hacia.y = 0f;
                            if (hacia.magnitude < 0.4f) paso++;
                            var jugada = responde ? Respuesta(f, o, blanco, propios, que, lejos, cerca) : Vector3.zero;
                            var dir = jugada.sqrMagnitude > 0.01f ? Vector3.ClampMagnitude(jugada, 1f) : hacia.normalized;
                            o.Arrastrar(dir * (SupervivienteZombi.Velocidad * PasoDeArena));
                        }
                        empujon -= PasoDeArena;
                        if ((que & Tactica.Empujar) != 0 && empujon <= 0f && blanco != null && blanco.Salud.IsAlive
                            && Vector3.ProjectOnPlane(blanco.transform.position - o.transform.position, Vector3.up).magnitude < Empujon)
                        { blanco.Empujar(o.transform.position); empujon = SupervivienteZombi.SegundosEntreEmpujones; }
                    }
                    else if (camina && o.AgarradoPor == null)
                    {
                        var hacia = Vector3.Scale(Ronda[paso % Ronda.Length], new Vector3(juego.Lado, 1f, 1f)) - o.transform.position; hacia.y = 0f;
                        if (hacia.magnitude < 0.4f) paso++;
                        else o.Arrastrar(hacia.normalized * (SupervivienteZombi.Velocidad * 0.6f * PasoDeArena));
                    }
                    // "Que un compañero le pegue fuerte": la jugada declarada contra el cable.
                    agarrado = o.AgarradoPor != null ? agarrado + PasoDeArena : 0f;
                    if ((que & Tactica.Companero) != 0 && agarrado > 0.8f) { o.AgarradoPor.Salud.TakeDamage(o.AgarradoPor.Mitigar(SupervivienteZombi.DanoPorTiro, o.transform.position), -1); agarrado -= DisparoCada; }
                    recarga -= PasoDeArena;
                    // Rafagas de 4 s con 2,5 s de pausa (sin pausa no se veria lo que depende de dejar descansar), salvo que la jugada pida otra cosa.
                    bool dispara = (que & Tactica.SinPausa) != 0 || t % 6.5f < 4f;
                    if (blanco != null && (que & Tactica.EsperarCerca) != 0 && Vector3.Distance(blanco.transform.position, o.transform.position) > 10f) dispara = false;
                    if (blanco != null && recarga <= 0f && dispara)
                    {
                        recarga = (que & Tactica.Espaciado) != 0 ? InfectadoDeBestiario.SegundosCerrado + 0.05f : DisparoCada;
                        var ojos = o.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
                        if (Vision.Libre(ojos, blanco.transform.position + Vector3.up * blanco.AlturaDeBlanco)) { blanco.Salud.TakeDamage(blanco.Mitigar(SupervivienteZombi.DanoPorTiro, ojos), -1); tiros++; }
                    }
                    if (remate && t >= 6f) { remate = false; foreach (var z in propios) if (z.Salud.IsAlive) z.Salud.TakeDamage(z.Salud.Current, -1); }
                    s.Paso(PasoDeArena);
                    if (s.Dano > 0 && r.Llegada >= SegundosDeArena) r.Llegada = t;
                    r.Arrastre += Vector3.Distance(antesDelJugador, o.transform.position); antesDelJugador = o.transform.position;
                    foreach (var z in Infectado.Vivos)
                    {
                        if (z.Salud.IsAlive) enPie.Add(z.Id); else if (enPie.Remove(z.Id)) r.Bajas++;
                        if (!(z is InfectadoDeBestiario)) continue;
                        if (previas.TryGetValue(z.Id, out var antes)) r.Recorrido += Vector3.Distance(antes, z.transform.position);
                        previas[z.Id] = z.transform.position;
                    }
                    if (Infectado.Vivos.All(z => !z.Salud.IsAlive && !(z is InfectadoDeBestiario b && b.PorVolver)) && CampoDePeligros.Activos.All(p => p.Tipo == TipoDePeligro.Mina)) break;
                }
                r.Dano = s.Dano; r.Fin = t; r.Crias = crias;
            }
            return r;
        }

        // El mas cercano de los que se pueden tirar (y el que lo tiene agarrado, primero). Con jugadas declaradas, a quien elegir antes o despues.
        static Infectado Blanco(SupervivienteZombi o, List<InfectadoDeBestiario> propios, Tactica que, int tiros)
        {
            if (o.AgarradoPor != null && o.AgarradoPor.Salud.IsAlive) return o.AgarradoPor;
            Infectado mejor = null; float md = float.MaxValue;
            foreach (var z in Infectado.Vivos)
            {
                bool sombra = (que & Tactica.Sombras) != 0 && BestiarioEnOlas.SombraTirable(z);
                if (!z.Salud.IsAlive || z.Ignorable && !sombra) continue;
                float d = (z.transform.position - o.transform.position).magnitude;
                bool propio = z is InfectadoDeBestiario;
                if (propio && (que & Tactica.Primero) != 0) d -= 100f;
                if (propio && (que & Tactica.Ultimo) != 0) d += 100f;
                if ((que & Tactica.Repartir) != 0) d += ((z.Id + tiros) % 3) * 50f;
                if (d < md) { md = d; mejor = z; }
            }
            return mejor;
        }

        const float Empujon = 1.7f;

        // Hacia donde lleva la respuesta (cero: nada que hacer ahora, sigue la ronda). SOLO las jugadas que declara la ficha (FichaDeEnemigo.Maniobras).
        static Vector3 Respuesta(FichaDeEnemigo f, SupervivienteZombi o, Infectado blanco, List<InfectadoDeBestiario> propios, Tactica que, float lejos, float cerca)
        {
            bool Usa(Tactica t) => (que & t) != 0;
            Vector3 pos = o.transform.position, ir = Vector3.zero;
            foreach (var p in CampoDePeligros.Activos)
            {
                Vector3 d = pos - p.Pos; d.y = 0f;
                bool sale = p.Tipo == TipoDePeligro.Marca && Usa(Tactica.SalirDeMarcas) || (p.Tipo == TipoDePeligro.Charco || p.Tipo == TipoDePeligro.Fuego) && Usa(Tactica.SalirDeCharcos)
                    || p.Tipo == TipoDePeligro.Telarana && Usa(Tactica.SalirDeTelas) || p.Tipo == TipoDePeligro.Mina && Usa(Tactica.EvitarMinas);
                if (sale && d.magnitude < p.Radio + 0.8f) ir += (d.sqrMagnitude > 0.01f ? d.normalized : Vector3.right) * 3f;
            }
            var avisando = propios.FirstOrDefault(z => z.Salud.IsAlive && z.Preparando);
            if (blanco != null)
            {
                Vector3 a = pos - blanco.transform.position; a.y = 0f;
                float dist = a.magnitude;
                Vector3 fuera = dist > 0.01f ? a / dist : Vector3.back, costado = Vector3.Cross(Vector3.up, fuera);
                if (Usa(Tactica.Lejos) && dist < lejos) ir += fuera * 1.5f;
                if (Usa(Tactica.Cerca) && dist > cerca) ir -= fuera * 1.5f;
                if (Usa(Tactica.Rodear)) ir += costado * 1.5f;
                if (Usa(Tactica.Costado)) ir += costado;
                if (Usa(Tactica.CostadoAlPreparar) && avisando != null) ir += costado * 2f;
                if (Usa(Tactica.AtrasAlPreparar) && avisando != null) ir += fuera * 3f;
                if (Usa(Tactica.LejosAlRematar) && blanco.Salud.Current <= SupervivienteZombi.DanoPorTiro && dist < 8f) ir += fuera * 3f;
            }
            var cubrirse = Usa(Tactica.Cubrirse) ? avisando : null;
            if (cubrirse == null && Usa(Tactica.CubrirseAlRematar) && blanco != null && blanco.Salud.Current <= SupervivienteZombi.DanoPorTiro) cubrirse = blanco as InfectadoDeBestiario;
            if (cubrirse != null)
            {
                Vector3 detras = Columna + (Columna - cubrirse.transform.position).normalized * 1.4f - pos; detras.y = 0f;
                if (detras.magnitude > 0.3f) ir += detras.normalized * 3f;
            }
            if (new Vector3(pos.x, 0f, pos.z).magnitude > 20f) ir += new Vector3(-pos.x, 0f, -pos.z).normalized * 2f;   // no quedar arrinconado
            return ir;
        }

        // A02-12: los numeros son de cada ficha y mandan en la bestia de verdad (antes salian de la silueta).
        [Coherencia("TOT-BES-FICHA cada tipo declara vida, velocidad, dano, tope, costo y voz, y la bestia los usa")]
        static List<string> TotBesFicha()
        {
            var f = new List<string>();
            foreach (var t in CatalogoDeEnemigos.Todos)
                if (t.VidaPropia < 20 || t.VidaPropia > 600 || t.VelocidadPropia < 1f || t.VelocidadPropia > 8f || t.DanoPropio < 1 || t.DanoPropio > 60
                    || t.TopePropio < 1 || t.TopePropio > 4 || t.CostoPropio < 1 || t.CostoPropio > 3 || t.TonoPropio < 40f || t.TonoPropio > 1200f)
                    f.Add($"{t.Id}: vida {t.VidaPropia}, velocidad {t.VelocidadPropia}, dano {t.DanoPropio}, tope {t.TopePropio}, costo {t.CostoPropio}, voz {t.TonoPropio}");
            // Dos iguales salvo los numeros: si la bestia no los leyera, saldrian identicas.
            var padre = new GameObject("FichaDePrueba").transform;
            try
            {
                FichaDeEnemigo Copia() => Sin(CatalogoDeEnemigos.Todos[0], -1);
                var floja = Copia(); var fuerte = Copia();
                floja.VidaPropia = 50; fuerte.VidaPropia = 200; floja.VelocidadPropia = 2f; fuerte.VelocidadPropia = 4f; floja.DanoPropio = 5; fuerte.DanoPropio = 15;
                var a = InfectadoDeBestiario.Crear(padre, floja, 1); var b = InfectadoDeBestiario.Crear(padre, fuerte, 2);
                a.Aparecer(Vector3.zero); b.Aparecer(Vector3.right * 5f);
                if (a.Salud.MaxHealth != 50 || b.Salud.MaxHealth != 200) f.Add($"la vida no es la de la ficha: {a.Salud.MaxHealth} y {b.Salud.MaxHealth}");
                if (!Mathf.Approximately(b.Rapidez, a.Rapidez * 2f)) f.Add($"la velocidad no es la de la ficha: {a.Rapidez} y {b.Rapidez}");
                if (a.DanoDeAtaque != 5 || b.DanoDeAtaque != 15) f.Add($"el dano no es el de la ficha: {a.DanoDeAtaque} y {b.DanoDeAtaque}");
            }
            finally { UnityEngine.Object.DestroyImmediate(padre.gameObject); }
            return f;
        }

        static FichaDeEnemigo Sin(FichaDeEnemigo f, int casilla) => new FichaDeEnemigo
        {
            Indice = f.Indice, Id = f.Id, Nombre = f.Nombre, Lema = f.Lema, Paleta = f.Paleta, Silueta = f.Silueta, Adorno = f.Adorno,
            Locomocion = casilla == 0 ? Locomocion.Camina : f.Locomocion, Ataque = casilla == 1 ? Ataque.Zarpa : f.Ataque,
            Defensa = casilla == 2 ? Defensa.Nada : f.Defensa, Habilidad = casilla == 3 ? Habilidad.Ninguna : f.Habilidad, Muerte = casilla == 4 ? Muerte.Cae : f.Muerte
        };

        static readonly string[] Casillas = { "movimiento", "ataque", "defensa", "habilidad", "muerte" };

        static string Rasgo(FichaDeEnemigo f)
        {
            var usa = new[] { f.Locomocion != Locomocion.Camina, f.Ataque != Ataque.Zarpa, f.Defensa != Defensa.Nada, f.Habilidad != Habilidad.Ninguna, f.Muerte != Muerte.Cae };
            if (!usa.Any(x => x)) return "sin rasgo propio";
            var arenas = juego.Distancias.SelectMany(d => new[] { (d, false, false), (d, true, false), (d, true, true) }).ToArray();
            var con = arenas.Select(a => Combate(f, a.d, false, a.Item2, a.Item3)).ToArray();
            var mudas = new List<string>();
            for (int c = 0; c < 5; c++)
            {
                if (!usa[c]) continue;
                var medida = c == 0 ? MedidasDeRasgo.Locomocion[(int)f.Locomocion] : c == 1 ? MedidasDeRasgo.Ataque[(int)f.Ataque]
                    : c == 2 ? MedidasDeRasgo.Defensa[(int)f.Defensa] : c == 3 ? MedidasDeRasgo.Habilidad[(int)f.Habilidad] : MedidasDeRasgo.Muerte[(int)f.Muerte];
                bool cambia = false;
                for (int k = 0; k < arenas.Length && !cambia; k++) cambia = Combate(Sin(f, c), arenas[k].d, false, arenas[k].Item2, arenas[k].Item3).DifiereEn(medida, con[k]);
                if (!cambia) mudas.Add($"{Casillas[c]} ({medida})");
            }
            return mudas.Count == 0 ? null : "no se nota: " + string.Join(", ", mudas);
        }

        // Fraccion del daño que queda al aplicar la respuesta (0,75 o menos pasa). Negativo: el de referencia no recibio daño.
        static (float razon, int con, int sin) Responder(FichaDeEnemigo f, Juego en)
        {
            juego = en;
            int deFrente = 0, responde = 0;
            foreach (var d in en.Distancias) { deFrente += Combate(f, d, false, deFrenteYAndando: true).Dano; responde += Combate(f, d, true, deFrenteYAndando: true).Dano; }
            juego = Seleccion;
            return (deFrente == 0 ? -1f : (float)responde / deFrente, responde, deFrente);
        }

        static string SinRespuesta((float razon, int con, int sin) r) => r.razon < 0f ? "no llega a lastimar al que dispara de frente"
            : r.razon <= 0.75f ? null : $"la respuesta no alcanza ({r.con} contra {r.sin})";

        const string ArchivoDeConteo = "Assets/_Project/Resources/Bestiario/conteo.txt";

        // Los motivos por los que cada tipo no pasa cada criterio (null: pasa). Se mide una sola vez por corrida: son varios miles de arenas.
        static string[][] medicion;
        static ((float razon, int con, int sin) seleccion, (float razon, int con, int sin) validacion)[] respuestas;
        static List<SiluetasEnMascara.Mascara> mascaras;

        static string[][] Medicion()
        {
            if (medicion != null) return medicion;
            var t = CatalogoDeEnemigos.Todos;
            mascaras = SiluetasEnMascara.Todas();
            var voces = new HashSet<string>();
            var m = new string[t.Count][];
            respuestas = t.Select(f => (Responder(f, Seleccion), Responder(f, Juez2))).ToArray();   // oficial: la arena del segundo juez (BestiarioJuez2.cs)
            foreach (var f in t)
            {
                var casi = t.FirstOrDefault(o => o != f && (o.Locomocion != f.Locomocion ? 1 : 0) + (o.Ataque != f.Ataque ? 1 : 0) + (o.Defensa != f.Defensa ? 1 : 0)
                    + (o.Habilidad != f.Habilidad ? 1 : 0) + (o.Muerte != f.Muerte ? 1 : 0) < 2);
                var igual = t.FirstOrDefault(o => o != f && SiluetasEnMascara.SeConfunden(mascaras[f.Indice], mascaras[o.Indice]));
                bool voz = voces.Add(f.Silueta + " " + Voces.Altura(f));
                m[f.Indice] = new[]
                {
                    casi != null ? "casi igual a " + casi.Id : null,
                    RasgoEn(f, Juez2),
                    f.FuegoDirecto ? null : SinRespuesta(respuestas[f.Indice].validacion),
                    igual != null ? "se confunde con " + igual.Id : !voz || t.Count(o => o.Nombre == f.Nombre) > 1 ? "nombre o voz repetidos" : null
                };
            }
            return medicion = m;
        }

        static string RasgoEn(FichaDeEnemigo f, Juego en) { juego = en; try { return Rasgo(f); } finally { juego = Seleccion; } }

        static List<string> Fallan(int criterio) => CatalogoDeEnemigos.Todos.Where(f => Medicion()[f.Indice][criterio] != null)
            .Select(f => f.Id + ": " + Medicion()[f.Indice][criterio]).ToList();

        [Coherencia("TOT-BES-FIRMA D1: la firma de cada tipo difiere en 2 casillas o mas de la de cualquier otro")]
        static List<string> TotFirma() => Fallan(0);

        // Una comprobacion por rasgo (PLAN §5.2): cada mecanica base tiene que mover su medida declarada en algun tipo que la use. Los tipos
        // en los que un rasgo no se nota no hacen fallar esta prueba: son variantes y las lista (y descuenta) TOT-BES-CONTEO.
        [Coherencia("TOT-BES-RASGO D2: cada mecanica base cambia su medida declarada en un combate (con y sin ella)")]
        static List<string> TotRasgo()
        {
            var t = CatalogoDeEnemigos.Todos;
            var f = new List<string>();
            void Ver(string nombre, IEnumerable<IGrouping<string, FichaDeEnemigo>> grupos)
            {
                foreach (var g in grupos)
                    if (g.All(x => { var m = Medicion()[x.Indice][1]; return m != null && m.Contains(nombre + " ("); })) f.Add($"{nombre} {g.Key}: no se nota en ninguno de sus {g.Count()} tipos");
            }
            Ver("movimiento", t.Where(x => x.Locomocion != Locomocion.Camina).GroupBy(x => x.Locomocion.ToString()));
            Ver("ataque", t.Where(x => x.Ataque != Ataque.Zarpa).GroupBy(x => x.Ataque.ToString()));
            Ver("defensa", t.Where(x => x.Defensa != Defensa.Nada).GroupBy(x => x.Defensa.ToString()));
            Ver("habilidad", t.Where(x => x.Habilidad != Habilidad.Ninguna).GroupBy(x => x.Habilidad.ToString()));
            Ver("muerte", t.Where(x => x.Muerte != Muerte.Cae).GroupBy(x => x.Muerte.ToString()));
            return f;
        }

        [Coherencia("TOT-BES-RESPUESTA D3: aplicar la respuesta declarada baja el daño recibido un 25 % o mas; «fuego directo», 15 % como mucho")]
        static List<string> TotRespuesta()
        {
            var f = Fallan(2);
            var t = CatalogoDeEnemigos.Todos;
            int directos = t.Count(x => x.FuegoDirecto);
            Debug.Log($"[Bestiario] fuego directo: {directos} de {t.Count}");
            if (directos > t.Count * 0.15f) f.Add($"«fuego directo» en {directos} de {t.Count}: pasa del 15 %");
            return f;
        }

        [Coherencia("TOT-BES-SILUETA D4: silueta distinguible (frente y perfil, 64x64), nombre unico y voz propia")]
        static List<string> TotSilueta()
        {
            var f = Fallan(3);
            SiluetasEnMascara.Hoja(mascaras, "Logs/bestiario_siluetas.png");   // la versionada, solo con BuilderBestiario.Hoja
            return f;
        }

        [Coherencia("TOT-BES-CONTEO el numero que muestra la pantalla es el medido (tipos que pasan D1-D4; el resto, variantes)")]
        static string TotConteo()
        {
            var t = CatalogoDeEnemigos.Todos;
            var cuerpo = new StringBuilder();
            int distintos = 0;
            var fallan = new int[4];
            foreach (var f in t)
            {
                var motivos = new List<string>();
                for (int c = 0; c < 4; c++) if (Medicion()[f.Indice][c] != null) { motivos.Add($"D{c + 1} {Medicion()[f.Indice][c]}"); fallan[c]++; }
                if (motivos.Count == 0) distintos++;
                else cuerpo.Append("variante ").Append(f.Id).Append(": ").Append(string.Join("; ", motivos)).Append('\n');
            }
            var texto = "# Lo escribe TOT-BES-CONTEO con -escribirConteo. No editar a mano.\n" + $"distintos={distintos}\ntotal={t.Count}\n" + $"# fallan D1={fallan[0]} D2={fallan[1]} D3={fallan[2]} D4={fallan[3]}\n" + cuerpo;
            Debug.Log("[Bestiario] conteo\n" + texto);
            var tabla = new StringBuilder("id\tnombre\tjugadas\tconsejo\tseleccion\tvalidacion\n");
            string Baja((float razon, int con, int sin) r) => r.razon < 0f ? "sin daño de referencia" : $"{(1f - r.razon) * 100f:0}% ({r.con}/{r.sin})";
            foreach (var f in t)
                tabla.Append(f.Id).Append('\t').Append(f.Nombre).Append('\t').Append(string.Join(" + ", f.Maniobras.Where(x => x.Que != Tactica.Nada).Select(x => x.Que + (x.Metros > 0f ? " " + x.Metros + " m" : "")).Distinct()))
                    .Append('\t').Append(f.Counter).Append('\t').Append(Baja(respuestas[f.Indice].seleccion)).Append('\t').Append(Baja(respuestas[f.Indice].validacion)).Append('\n');
            File.WriteAllText("Logs/bestiario_respuestas.tsv", tabla.ToString());
            Debug.Log($"[Bestiario] D3 en seleccion pasan {respuestas.Count(r => r.seleccion.razon >= 0f && r.seleccion.razon <= 0.75f)}, en validacion {respuestas.Count(r => r.validacion.razon >= 0f && r.validacion.razon <= 0.75f)}");
            if (Environment.GetCommandLineArgs().Contains("-escribirConteo"))
            {
                File.WriteAllText(ArchivoDeConteo, texto);
                UnityEditor.AssetDatabase.ImportAsset(ArchivoDeConteo);
            }
            if (!File.Exists(ArchivoDeConteo)) return "falta " + ArchivoDeConteo;
            return File.ReadAllText(ArchivoDeConteo).Replace("\r", "") == texto ? null : $"medido {distintos} distintos; el archivo dice otra cosa (correr con -escribirConteo y revisar)";
        }

        [Coherencia("TOT-BES-AVISO todo ataque y todo peligro avisa 0,8 s o mas antes de lastimar")]
        static List<string> TotAviso()
        {
            var f = new List<string>();
            float minimo = SP.Enemigos.KitDeEnemigo.AvisoMinimo;
            foreach (Ataque a in Enum.GetValues(typeof(Ataque)))
                if (InfectadoDeBestiario.Ataques[(int)a].Aviso < minimo - 0.001f) f.Add($"{a}: {InfectadoDeBestiario.Ataques[(int)a].Aviso:0.0} s");
            // En la arena: nadie recibe daño antes de 0,8 s, ni de un ataque ni de lo que deja un bicho al morir.
            foreach (var x in CatalogoDeEnemigos.Todos)
                foreach (bool muerto in new[] { false, true })
                    using (var s = new Sala())
                    {
                        s.Superviviente(Vector3.zero);
                        var z = s.Bicho(x, new Vector3(0f, 0f, 1.3f));
                        if (muerto) z.Salud.TakeDamage(z.Salud.Current, -1);
                        float t = 0f;
                        for (; t < 1.5f && s.Dano == 0; t += 0.05f) s.Paso(0.05f);
                        if (s.Dano > 0 && t < minimo - 0.001f) f.Add($"{x.Id}{(muerto ? " al morir" : "")}: daño a los {t:0.00} s");
                    }
            return f;
        }

        [Coherencia("TOT-BES-POLIGONO se elige un tipo y se lo enfrenta: aparece, vuelve al morir, sin olas y sin que la escuadra caiga")]
        static string TotPoligono()
        {
            var elegido = CatalogoDeEnemigos.Todos[8];
            BestiarioPoligono.Ficha = elegido;
            try
            {
                return ConArena("Estacion", a =>
                {
                    a.Automatico = true;
                    InfectadoDeBestiario Vivo() => a.Especiales.OfType<InfectadoDeBestiario>().FirstOrDefault(b => b.Salud.IsAlive);
                    void Correr(float seg) { for (float t = 0f; t < seg; t += 0.05f) a.Paso(0.05f); }
                    Correr(8f);
                    var z = Vivo();
                    if (z == null || z.Ficha != elegido) return "no aparecio el elegido";
                    if (z.Salud.Current != z.Salud.MaxHealth) return "los compañeros le tiraron";
                    z.Salud.TakeDamage(z.Salud.Current, -1);
                    Correr(BestiarioPoligono.Regreso + 3f);
                    if (Vivo() == null) return "no volvio";
                    Correr(60f);
                    if (a.Ola != 0 || a.Estado != EstadoDeOlas.Preparacion) return "corrieron las olas";
                    return a.Supervivientes.All(s => s.Vivo) ? null : "cayo la escuadra";
                });
            }
            finally { BestiarioPoligono.Ficha = null; CampoDePeligros.Limpiar(); ReservaDeBestias.Vaciar(); }
        }

        [Coherencia("TOT-BES-TOPE ningun tipo supera su tope de vivos, ni las bestias ni los peligros el total")]
        static string TotTope()
        {
            BestiarioEnOlas.Activo = true;
            try
            {
                for (int i = 0; i < CampoDePeligros.Tope * 2; i++) CampoDePeligros.Crear(TipoDePeligro.Mina, Vector3.zero, 1f, 30f, 1, -1, Color.white);
                if (CampoDePeligros.Activos.Count != CampoDePeligros.Tope) return "peligros " + CampoDePeligros.Activos.Count;
                CampoDePeligros.Limpiar();
                string mal = null;
                int maximo = 0, peligros = 0;
                var usadas = new HashSet<InfectadoDeBestiario>();
                var apariciones = new HashSet<int>();
                ConArena("Estacion", a =>
                {
                    a.Automatico = true;
                    while (a.Superadas < 6 && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 1500f && mal == null)
                    {
                        a.Paso(0.05f);
                        int vivas = BestiarioEnOlas.Vivas(a.Especiales);
                        maximo = Mathf.Max(maximo, vivas); peligros = Mathf.Max(peligros, CampoDePeligros.Activos.Count);
                        if (vivas > BestiarioEnOlas.Tope) mal = "bestias a la vez " + vivas;
                        foreach (var e in a.Especiales)
                            if (e is InfectadoDeBestiario b)
                            {
                                usadas.Add(b); apariciones.Add(b.Id);
                                if (b.Salud.IsAlive && BestiarioEnOlas.Vivas(a.Especiales, b.Ficha.Id) > b.Ficha.TopeSimultaneo) mal = "de " + b.Ficha.Id + " hay mas que su tope";
                            }
                    }
                    return null;
                });
                // PLAN §13: 40 livianos (la horda) mas 16 (los especiales, donde van las bestias). Forzando las dos listas al maximo.
                ConArena("Estacion", a =>
                {
                    for (int i = 0; i < 100; i++) a.Horda.Aparecer(a.Apariciones[i % a.Apariciones.Length].position);
                    if (a.Horda.EnUso.Count > HordaZombi.Tope || HordaZombi.Tope > 40) mal = "horda " + a.Horda.EnUso.Count;
                    typeof(ArenaDeOlas).GetProperty("Estado").SetValue(a, EstadoDeOlas.Ola);
                    typeof(ArenaDeOlas).GetProperty("Ola").SetValue(a, 12);
                    var porSalir = typeof(ArenaDeOlas).GetField("bestiasPendientes", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    porSalir.SetValue(a, 60);
                    foreach (var s in a.Supervivientes) s.Salud.Invulnerable = true;
                    a.Automatico = false;
                    int topeHorda = a.Horda.EnUso.Count, topeEspeciales = 0, topeBestias = 0;
                    for (float t = 0f; t < 90f && mal == null; t += 0.1f)
                    {
                        a.Paso(0.1f);
                        int especiales = a.Especiales.Count(e => e.Salud.IsAlive);
                        topeHorda = Mathf.Max(topeHorda, a.Horda.EnUso.Count); topeEspeciales = Mathf.Max(topeEspeciales, especiales); topeBestias = Mathf.Max(topeBestias, BestiarioEnOlas.Vivas(a.Especiales));
                        if (BestiarioEnOlas.Vivas(a.Especiales) > BestiarioEnOlas.Tope || especiales > 16 || a.Horda.EnUso.Count > 40)
                            mal = $"en el maximo: horda {a.Horda.EnUso.Count}, especiales {especiales}, bestias {BestiarioEnOlas.Vivas(a.Especiales)}";
                    }
                    Debug.Log($"[Bestiario] maximo forzado: horda {topeHorda}, especiales {topeEspeciales}, bestias {topeBestias}");
                    if (topeBestias < 3) mal = "la prueba de maximo no llego a juntar bestias: " + topeBestias;
                    return null;
                });
                Debug.Log($"[Bestiario] tope: {maximo} bestias y {peligros} peligros a la vez; {apariciones.Count} apariciones con {usadas.Count} cuerpos armados");
                return mal;
            }
            finally { BestiarioEnOlas.Activo = false; CampoDePeligros.Limpiar(); ReservaDeBestias.Vaciar(); }
        }
    }
}
