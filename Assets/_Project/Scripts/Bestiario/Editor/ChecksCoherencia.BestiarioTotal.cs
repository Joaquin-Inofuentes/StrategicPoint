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
        static readonly Vector3 Columna = new Vector3(2.5f, 0f, 3.5f);   // unico reparo de la arena, igual para los dos bots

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
        // 'responde': aplica la respuesta declarada. 'camina': hace una ronda fija (pisa lo que quede en el piso). Si no, quieto de frente.
        // 'remate': a los 6 s los tres caen de golpe (una granada), para ver lo que hacen al morir aun los que un solo tirador no llega a matar.
        static Resultado Combate(FichaDeEnemigo f, float distancia, bool responde, bool camina = false, bool remate = false)
        {
            var r = new Resultado();
            using (var s = new Sala(raiz =>
            {
                Obstaculo(raiz, Columna + Vector3.up * 1.5f, new Vector3(1.2f, 3f, 1.2f));
                Obstaculo(raiz, new Vector3(-1f, 0.55f, 5.5f), new Vector3(5f, 1.1f, 0.4f));
            }))
            {
                var o = s.Superviviente(Vector3.zero);
                var propios = new List<InfectadoDeBestiario>();
                for (int k = 0; k < 3; k++) propios.Add(s.Bicho(f, new Vector3((k - 1) * 2.2f, 0f, distancia + (k == 1 ? 0f : 1.5f))));
                for (int k = 0; k < 2; k++)
                {
                    var comun = Infectado.Crear(s.Raiz, 400 + k);
                    comun.Aparecer(new Vector3(k == 0 ? -3.5f : 3.5f, 0f, distancia + 3f));
                }
                int crias = 0, paso = 0;
                float agarrado = 0f;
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
                    var blanco = Blanco(o, propios);
                    if (blanco != null)
                    {
                        var v = blanco.transform.position - o.transform.position; v.y = 0f;
                        if (v.sqrMagnitude > 0.01f) o.transform.rotation = Quaternion.LookRotation(v);
                    }
                    if (responde && o.AgarradoPor == null) o.Arrastrar(Respuesta(f, o, blanco, propios) * (SupervivienteZombi.Velocidad * PasoDeArena));
                    else if (camina && o.AgarradoPor == null)
                    {
                        var hacia = Ronda[paso % Ronda.Length] - o.transform.position; hacia.y = 0f;
                        if (hacia.magnitude < 0.4f) paso++;
                        else o.Arrastrar(hacia.normalized * (SupervivienteZombi.Velocidad * 0.6f * PasoDeArena));
                    }
                    // "Un compañero lo suelta pegandole fuerte": la respuesta declarada contra el cable.
                    agarrado = o.AgarradoPor != null ? agarrado + PasoDeArena : 0f;
                    if (responde && agarrado > 0.8f) { o.AgarradoPor.Salud.TakeDamage(o.AgarradoPor.Mitigar(SupervivienteZombi.DanoPorTiro, o.transform.position), -1); agarrado -= DisparoCada; }
                    recarga -= PasoDeArena;
                    // Rafagas de 4 s con 2,5 s de pausa: sin pausa no se veria nada de lo que depende de dejar descansar.
                    if (blanco != null && recarga <= 0f && t % 6.5f < 4f)
                    {
                        recarga = DisparoCada;
                        var ojos = o.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
                        if (Vision.Libre(ojos, blanco.transform.position + Vector3.up * blanco.AlturaDeBlanco)) blanco.Salud.TakeDamage(blanco.Mitigar(SupervivienteZombi.DanoPorTiro, ojos), -1);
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

        // El mas cercano de los que se pueden tirar; el que tiene agarrado al tirador o levanta/cura a los otros va primero.
        static Infectado Blanco(SupervivienteZombi o, List<InfectadoDeBestiario> propios)
        {
            if (o.AgarradoPor != null && o.AgarradoPor.Salud.IsAlive) return o.AgarradoPor;
            Infectado mejor = null; float md = float.MaxValue;
            foreach (var z in Infectado.Vivos)
            {
                if (!z.Salud.IsAlive || z.Ignorable) continue;
                float d = (z.transform.position - o.transform.position).sqrMagnitude;
                if (d < md) { md = d; mejor = z; }
            }
            return mejor;
        }

        // Hacia donde caminar aplicando los counters declarados por sus modulos (TextosDeModulo).
        static Vector3 Respuesta(FichaDeEnemigo f, SupervivienteZombi o, Infectado blanco, List<InfectadoDeBestiario> propios)
        {
            Vector3 pos = o.transform.position, ir = Vector3.zero;
            // Salir de lo marcado, de los charcos, telas y minas, y de la trayectoria de lo que vuela.
            foreach (var p in CampoDePeligros.Activos)
            {
                Vector3 d = pos - p.Pos; d.y = 0f;
                if (p.Tipo == TipoDePeligro.Proyectil)
                {
                    Vector3 lado = Vector3.Cross(Vector3.up, p.Vel.normalized);
                    if (d.magnitude < 6f) ir += lado * (Vector3.Dot(d, lado) >= 0f ? 2f : -2f);
                }
                else if (d.magnitude < p.Radio + 0.8f) ir += (d.sqrMagnitude > 0.01f ? d.normalized : Vector3.right) * 3f;
            }
            if (blanco == null) return Vector3.ClampMagnitude(ir, 1f);
            Vector3 a = pos - blanco.transform.position; a.y = 0f;
            float dist = a.magnitude;
            Vector3 lejos = dist > 0.01f ? a / dist : Vector3.back, costado = Vector3.Cross(Vector3.up, lejos);
            // Distancia que pide la respuesta: lejos de lo que pega de cerca; cerca de lo que de lejos no se deja tirar.
            var ataque = InfectadoDeBestiario.Ataques[(int)f.Ataque];
            float quiere = ataque.Alcance <= 3f || f.Ataque == Ataque.Estalla ? 7f : f.Ataque == Ataque.Rocia || f.Ataque == Ataque.Grito ? ataque.Alcance + 1.5f : 8f;
            if (f.Locomocion == Locomocion.Fijo && (f.Ataque == Ataque.Rocia || f.Ataque == Ataque.Grito)) quiere = ataque.Alcance * 2f + 1.5f;   // de sitio fijo pegan al doble
            if (f.Defensa == Defensa.Lejania) quiere = Mathf.Min(quiere, 8.5f);
            if (f.Defensa == Defensa.Sigilo) quiere = Mathf.Min(quiere, 6.5f);
            if (f.Defensa == Defensa.Espinas) quiere = Mathf.Max(quiere, 5f);
            if (dist < quiere - 0.5f) ir += lejos * 1.5f;
            else if (dist > quiere + 1.5f) ir -= lejos;
            // Coraza de frente y nuca: se rodea. Grito y rayo: al costado / detras de la columna. Saltos y embestidas: paso al costado.
            if (f.Defensa == Defensa.Frente || f.Defensa == Defensa.Nuca || f.Ataque == Ataque.Grito) ir += costado * 1.5f;
            var cargando = f.Ataque == Ataque.Rayo || f.Ataque == Ataque.Cable ? propios.FirstOrDefault(z => z.Salud.IsAlive && z.Amague > 0f) : null;
            if (cargando != null)   // cortar la linea de vista del que este cargando, sea o no el blanco
            {
                Vector3 detras = Columna + (Columna - cargando.transform.position).normalized * 1.4f - pos; detras.y = 0f;
                if (detras.magnitude > 0.3f) ir += detras.normalized * 3f; else return Vector3.ClampMagnitude(ir, 0.2f);
            }
            if (f.Locomocion == Locomocion.Embiste || f.Locomocion == Locomocion.Salta || f.Locomocion == Locomocion.Rueda || f.Ataque == Ataque.Escupe || f.Ataque == Ataque.Lluvia || f.Habilidad == Habilidad.Mina) ir += costado;
            // No quedar arrinconado: al acercarse al borde, volver hacia el centro por el costado.
            Vector3 borde = new Vector3(pos.x, 0f, pos.z);
            if (borde.magnitude > 20f) ir += (-borde.normalized + Vector3.Cross(Vector3.up, borde.normalized)) * 2f;
            return Vector3.ClampMagnitude(ir, 1f);
        }

        static FichaDeEnemigo Sin(FichaDeEnemigo f, int casilla) => new FichaDeEnemigo
        {
            Indice = f.Indice, Id = f.Id, Nombre = f.Nombre, Lema = f.Lema, Paleta = f.Paleta, Silueta = f.Silueta, Adorno = f.Adorno,
            Locomocion = casilla == 0 ? Locomocion.Camina : f.Locomocion, Ataque = casilla == 1 ? Ataque.Zarpa : f.Ataque,
            Defensa = casilla == 2 ? Defensa.Nada : f.Defensa, Habilidad = casilla == 3 ? Habilidad.Ninguna : f.Habilidad, Muerte = casilla == 4 ? Muerte.Cae : f.Muerte
        };

        static readonly float[] Distancias = { 3f, 9f, 16f };
        static readonly string[] Casillas = { "movimiento", "ataque", "defensa", "habilidad", "muerte" };

        static string Rasgo(FichaDeEnemigo f)
        {
            var usa = new[] { f.Locomocion != Locomocion.Camina, f.Ataque != Ataque.Zarpa, f.Defensa != Defensa.Nada, f.Habilidad != Habilidad.Ninguna, f.Muerte != Muerte.Cae };
            if (!usa.Any(x => x)) return "sin rasgo propio";
            var arenas = Distancias.SelectMany(d => new[] { (d, false, false), (d, true, false), (d, true, true) }).ToArray();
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

        static string SinRespuesta(FichaDeEnemigo f)
        {
            int quieto = 0, responde = 0;
            foreach (var d in Distancias) { quieto += Combate(f, d, false).Dano; responde += Combate(f, d, true).Dano; }
            if (quieto == 0) return "no llega a lastimar al que dispara quieto";
            return responde <= quieto * 0.75f ? null : $"la respuesta no alcanza ({responde} contra {quieto})";
        }

        const string ArchivoDeConteo = "Assets/_Project/Resources/Bestiario/conteo.txt";
        const string HojaDeSiluetas = "Docs/FASE_TOTAL/bestiario_siluetas.png";

        // Los motivos por los que cada tipo no pasa cada criterio (null: pasa). Se mide una sola vez por corrida: son varios miles de arenas.
        static string[][] medicion;
        static List<SiluetasEnMascara.Mascara> mascaras;

        static string[][] Medicion()
        {
            if (medicion != null) return medicion;
            var t = CatalogoDeEnemigos.Todos;
            mascaras = SiluetasEnMascara.Todas();
            var voces = new HashSet<string>();
            var m = new string[t.Count][];
            foreach (var f in t)
            {
                var casi = t.FirstOrDefault(o => o != f && (o.Locomocion != f.Locomocion ? 1 : 0) + (o.Ataque != f.Ataque ? 1 : 0) + (o.Defensa != f.Defensa ? 1 : 0)
                    + (o.Habilidad != f.Habilidad ? 1 : 0) + (o.Muerte != f.Muerte ? 1 : 0) < 2);
                var igual = t.FirstOrDefault(o => o != f && SiluetasEnMascara.SeConfunden(mascaras[f.Indice], mascaras[o.Indice]));
                bool voz = voces.Add(f.Silueta + " " + Voces.Altura(f));
                m[f.Indice] = new[]
                {
                    casi != null ? "casi igual a " + casi.Id : null,
                    Rasgo(f),
                    SinRespuesta(f),
                    igual != null ? "se confunde con " + igual.Id : !voz || t.Count(o => o.Nombre == f.Nombre) > 1 ? "nombre o voz repetidos" : null
                };
            }
            return medicion = m;
        }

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

        [Coherencia("TOT-BES-RESPUESTA D3: aplicar la respuesta declarada baja el daño recibido un 25 % o mas")]
        static List<string> TotRespuesta() => Fallan(2);

        [Coherencia("TOT-BES-SILUETA D4: silueta distinguible (frente y perfil, 64x64), nombre unico y voz propia")]
        static List<string> TotSilueta()
        {
            var f = Fallan(3);
            // Hoja: 14 familias de 8; cada tipo, frente (blanco) y perfil (celeste).
            const int L = SiluetasEnMascara.Lado, Ancho = L * 2 + 8, Alto = L + 8;
            var hoja = new Texture2D(Ancho * 8, Alto * 14, TextureFormat.RGB24, false);
            var fondo = new Color32[hoja.width * hoja.height];
            for (int i = 0; i < fondo.Length; i++) fondo[i] = new Color32(24, 28, 38, 255);
            hoja.SetPixels32(fondo);
            for (int i = 0; i < mascaras.Count; i++)
            {
                int x0 = i % 8 * Ancho + 2, y0 = (13 - i / 8) * Alto + 4;
                for (int p = 0; p < L * L; p++)
                {
                    if (mascaras[i].Frente[p]) hoja.SetPixel(x0 + p % L, y0 + p / L, Color.white);
                    if (mascaras[i].Perfil[p]) hoja.SetPixel(x0 + L + 2 + p % L, y0 + p / L, new Color(0.45f, 0.8f, 1f));
                }
            }
            File.WriteAllBytes(HojaDeSiluetas, hoja.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(hoja);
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
                Debug.Log($"[Bestiario] tope: {maximo} bestias y {peligros} peligros a la vez; {apariciones.Count} apariciones con {usadas.Count} cuerpos armados");
                return mal;
            }
            finally { BestiarioEnOlas.Activo = false; CampoDePeligros.Limpiar(); ReservaDeBestias.Vaciar(); }
        }
    }
}
