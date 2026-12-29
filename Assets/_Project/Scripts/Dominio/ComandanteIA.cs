using System;
using System.Collections.Generic;
using SP.Combat;
using SP.Tropa;
using SP.Core;
using UnityEngine;

namespace SP.Dominio
{
    // DOMINIO (7.H): comandante enemigo. Misma economia y catalogo que el jugador (mas los especiales). Cada 3 s compra
    // segun su orden de construccion, arma escuadras de 3-4, defiende lo disputado y ataca la bandera adyacente mas debil.
    public class ComandanteIA : MonoBehaviour
    {
        public const float SegundosEntreDecisiones = 3f;
        public const int TamanoDeEscuadra = 4;
        const int MaximoDeComprasPorDecision = 4;

        static readonly TipoDeCompra[] ordenFacil =
        {
            TipoDeCompra.Fusilero, TipoDeCompra.Fusilero, TipoDeCompra.Asalto, TipoDeCompra.Fusilero, TipoDeCompra.Medico,
            TipoDeCompra.VehiculoLigero, TipoDeCompra.Dron, TipoDeCompra.Asalto, TipoDeCompra.Zapador, TipoDeCompra.Torreta
        };
        static readonly TipoDeCompra[] ordenNormal =
        {
            TipoDeCompra.VehiculoLigero, TipoDeCompra.Asalto, TipoDeCompra.Fusilero, TipoDeCompra.Asalto, TipoDeCompra.Medico,
            TipoDeCompra.Blindado, TipoDeCompra.Zapador, TipoDeCompra.Francotirador, TipoDeCompra.Torreta, TipoDeCompra.Dron,
            TipoDeCompra.VehiculoLigero, TipoDeCompra.Mortero, TipoDeCompra.Fogonero, TipoDeCompra.Oficial, TipoDeCompra.Mula
        };
        static readonly TipoDeCompra[] ordenDificil =
        {
            TipoDeCompra.VehiculoLigero, TipoDeCompra.Asalto, TipoDeCompra.Asalto, TipoDeCompra.Blindado, TipoDeCompra.Medico,
            TipoDeCompra.Oficial, TipoDeCompra.Zapador, TipoDeCompra.VehiculoLigero, TipoDeCompra.Fogonero, TipoDeCompra.Torreta,
            TipoDeCompra.Mula, TipoDeCompra.Mortero, TipoDeCompra.Francotirador, TipoDeCompra.Dron, TipoDeCompra.Blindado
        };
        public const float SegundosDeRecuperacion = 30f;   // una bandera recien perdida manda dos escuadras

        // Vecinas de cada bandera, por las distancias del mapa: las dos mas cercanas (con los empates), en los dos sentidos.
        // En Cruce de Caminos da la red de siempre; en Ciudadela Bruma, la suya.
        public const float HolguraDeVecindad = 1.05f;
        int[][] vecinas;

        public static int[][] CalcularVecinas(IReadOnlyList<Vector3> posiciones)
        {
            int n = posiciones.Count;
            var es = new bool[n, n];
            var distancias = new List<float>(n);
            for (int i = 0; i < n; i++)
            {
                distancias.Clear();
                for (int j = 0; j < n; j++) if (j != i) distancias.Add(Vector3.Distance(posiciones[i], posiciones[j]));
                distancias.Sort();
                float tope = distancias[Mathf.Min(1, distancias.Count - 1)] * HolguraDeVecindad;
                for (int j = 0; j < n; j++)
                    if (j != i && Vector3.Distance(posiciones[i], posiciones[j]) <= tope) es[i, j] = es[j, i] = true;
            }
            var salida = new int[n][];
            var lista = new List<int>(n);
            for (int i = 0; i < n; i++)
            {
                lista.Clear();
                for (int j = 0; j < n; j++) if (es[i, j]) lista.Add(j);
                salida[i] = lista.ToArray();
            }
            return salida;
        }

        public sealed class Escuadra
        {
            public readonly List<int> Miembros = new List<int>(TamanoDeEscuadra);
            public int Objetivo = -1;
        }

        public TeamId Bando { get; private set; }
        public IReadOnlyList<Escuadra> Escuadras => escuadras;
        public int Compras { get; private set; }

        Marcador marcador;
        Economia economia;
        Vector3[] banderas;
        ITiendaDeDominio tienda;
        Func<IReadOnlyList<ITropaDeDominio>> tropa;
        TipoDeCompra[] orden = ordenNormal;
        int indice;
        float reloj;

        readonly List<Escuadra> escuadras = new List<Escuadra>();
        readonly Dictionary<int, ITropaDeDominio> porId = new Dictionary<int, ITropaDeDominio>();
        readonly Dictionary<int, int> destino = new Dictionary<int, int>();   // id -> bandera ordenada
        readonly List<int> sobran = new List<int>();
        readonly int[] asignadas = new int[ReglasDeDominio.CantidadDeBanderas];
        readonly float[] perdidaHace = new float[ReglasDeDominio.CantidadDeBanderas];   // segundos que quedan de urgencia
        readonly Dictionary<int, int> guarnicion = new Dictionary<int, int>();         // id -> bandera que no abandona

        // tropa null: las unidades vivas del bando en la escena.
        public void Configurar(TeamId bando, Marcador marcador, Economia economia, Vector3[] posicionesDeBanderas,
            ITiendaDeDominio tienda, NivelDificultad dificultad, Func<IReadOnlyList<ITropaDeDominio>> tropa = null)
        {
            Bando = bando;
            Desenganchar();
            this.marcador = marcador;
            marcador.Neutralizada += AlPerder;
            Array.Clear(perdidaHace, 0, perdidaHace.Length);
            guarnicion.Clear();
            this.economia = economia;
            banderas = posicionesDeBanderas;
            vecinas = CalcularVecinas(banderas);
            this.tienda = tienda;
            if (tropa == null)
            {
                var escena = new TropaDeEscena();
                tropa = () => escena.Listar(bando);
            }
            this.tropa = tropa;
            orden = dificultad == NivelDificultad.Facil ? ordenFacil : dificultad == NivelDificultad.Dificil ? ordenDificil : ordenNormal;
            indice = 0;
            reloj = 0f;
            escuadras.Clear();
            destino.Clear();
        }

        // Defensor de una bandera: no entra en las escuadras y vuelve a ella si se aleja.
        public void Guarnecer(int id, int bandera) => guarnicion[id] = bandera;

        // Neutralizar es siempre sacarsela al otro: si fue el rival, era nuestra. Se decide en el acto.
        void AlPerder(EstadoDeBandera b, TeamId quien)
        {
            if (quien == Bando) return;
            perdidaHace[b.Id] = SegundosDeRecuperacion;
            reloj = 0f;
        }

        void Desenganchar()
        {
            if (marcador != null) marcador.Neutralizada -= AlPerder;
        }

        void OnDestroy() => Desenganchar();

        void Update() => Tick(Time.deltaTime);

        public void Tick(float dt)
        {
            if (marcador == null || marcador.Fase == FaseDePartida.Terminada || dt <= 0f) return;
            for (int i = 0; i < perdidaHace.Length; i++) if (perdidaHace[i] > 0f) perdidaHace[i] -= dt;
            reloj -= dt;
            if (reloj > 0f) return;
            reloj += SegundosEntreDecisiones;
            if (reloj <= 0f) reloj = SegundosEntreDecisiones;
            Comprar();
            Ordenar();
        }

        // ------------------------------------------------------------ compras
        void Comprar()
        {
            if (tienda == null || economia == null) return;
            rechazados.Clear();
            for (int hechas = 0; hechas < MaximoDeComprasPorDecision; hechas++)
            {
                // Lo siguiente del orden que no este frenado por un tope.
                int k = 0;
                var r = ResultadoDeCompra.NoDisponibleParaElBando;
                for (; k < orden.Length; k++)
                {
                    r = Validar(orden[(indice + k) % orden.Length]);
                    if (r == ResultadoDeCompra.Ok || r == ResultadoDeCompra.SinCreditos) break;
                }
                TipoDeCompra tipo;
                if (r == ResultadoDeCompra.Ok) tipo = orden[(indice + k) % orden.Length];
                else
                {
                    // Se ahorra para lo siguiente hasta una reserva; pasada, se gasta en lo mas caro que entre (con los
                    // topes llenos, en apoyos).
                    int falta = r == ResultadoDeCompra.SinCreditos ? CatalogoDeUnidades.Item(orden[(indice + k) % orden.Length]).Costo : 0;
                    float reserva = Mathf.Max(Mathf.Min(falta, 220), 150f + 0.15f * economia.TotalIngresado(Bando));
                    if (economia.Creditos(Bando) <= reserva) return;
                    var alternativa = MejorAlcanzable();
                    if (alternativa == null) return;
                    tipo = alternativa.Value;
                }
                tipo = ConEspecialistas(tipo);
                var hecha = tienda.Comprar(Bando, tipo, PuntoDeCompra(tipo));
                // La tienda puede rechazar lo que las reglas permiten (mortero sin sitio): se saltea y se sigue comprando.
                if (hecha == ResultadoDeCompra.NoDisponibleParaElBando && rechazados.Add(tipo)) continue;
                if (hecha != ResultadoDeCompra.Ok) return;
                if (r == ResultadoDeCompra.Ok) indice = (indice + k + 1) % orden.Length;
                Compras++;
            }
        }

        // Con la opcion prendida, uno de cada tres reclutas de linea es un tipo especializado: los va recorriendo todos, empezando por el que toca.
        public const int UnEspecialistaCada = 3;
        int reclutas, especialista;

        TipoDeCompra ConEspecialistas(TipoDeCompra pedido)
        {
            if (!SP.Tropa.EspecialistasDelRival.Activos || CatalogoDeUnidades.Item(pedido).Categoria != CategoriaDeCompra.Soldado || ++reclutas % UnEspecialistaCada != 0) return pedido;
            var tipos = CatalogoDeTropa.Tipos;
            for (int i = 0; i < 6; i++)   // el que le toca puede ser mas caro que lo que hay: mira los siguientes
            {
                var cual = CatalogoDeUnidades.De(tipos[(especialista + i) * PasoDeEspecialista % tipos.Count].Clase);
                if (Validar(cual) != ResultadoDeCompra.Ok) continue;
                especialista += i + 1;
                return cual;
            }
            return pedido;
        }
        const int PasoDeEspecialista = 7;   // sin divisores comunes con 50: salta de familia en familia y pasa por todos

        readonly HashSet<TipoDeCompra> rechazados = new HashSet<TipoDeCompra>();

        ResultadoDeCompra Validar(TipoDeCompra tipo)
            => rechazados.Contains(tipo) ? ResultadoDeCompra.NoDisponibleParaElBando
                : CatalogoDeUnidades.Validar(tipo, Bando, economia.Creditos(Bando), tienda.Contar(Bando, tipo), marcador.BanderasDe(Bando));

        TipoDeCompra? MejorAlcanzable()
        {
            TipoDeCompra? mejor = null;
            int valor = -1;
            foreach (var item in CatalogoDeUnidades.Todos)
            {
                if (!item.ElijeLaIA || Validar(item.Tipo) != ResultadoDeCompra.Ok) continue;
                // Las tropas antes que los apoyos, que son el sumidero cuando los topes estan llenos.
                int v = item.Costo + (item.Categoria == CategoriaDeCompra.Apoyo ? 0 : 1000);
                if (v > valor) { valor = v; mejor = item.Tipo; }
            }
            return mejor;
        }

        Vector3 PuntoDeCompra(TipoDeCompra tipo)
        {
            var rival = ReglasDeDominio.Rival(Bando);
            var categoria = CatalogoDeUnidades.Item(tipo).Categoria;
            int mejor = ReglasDeDominio.BanderaC;
            float puntaje = float.MinValue;
            for (int i = 0; i < banderas.Length; i++)
            {
                var b = marcador.Banderas[i];
                float p;
                if (categoria == CategoriaDeCompra.Apoyo)
                    p = b.Presencia(rival) * 10f + (b.Dueno == rival ? 3f : 0f) - b.Presencia(Bando) * 20f + b.Valor;
                else if (categoria == CategoriaDeCompra.Torreta)
                    p = b.Dueno == Bando ? b.Valor * 10f + b.Presencia(rival) * 5f : float.MinValue;
                else
                    p = (Amenazada(i) ? 100f : 0f) + (b.Dueno != Bando ? 20f : 0f) + b.Valor;
                if (p > puntaje) { puntaje = p; mejor = i; }
            }
            return banderas[mejor];
        }

        // ------------------------------------------------------------ escuadras y ordenes
        bool Amenazada(int i)
        {
            var b = marcador.Banderas[i];
            var rival = ReglasDeDominio.Rival(Bando);
            return b.Dueno == Bando && (b.Presencia(rival) > 0 || b.Tomando == rival);
        }

        void Ordenar()
        {
            Armar();
            for (int i = 0; i < asignadas.Length; i++) asignadas[i] = 0;

            foreach (var par in guarnicion)
            {
                if (!porId.TryGetValue(par.Key, out var g) || !g.Ociosa) continue;
                var d = g.Posicion - banderas[par.Value];
                d.y = 0f;
                if (d.sqrMagnitude > 16f) g.MoverA(banderas[par.Value] + Quaternion.Euler(0f, par.Key * 97f, 0f) * Vector3.forward * 2.5f);
            }
            // El rival a un paso de tenerlo todo: todas las escuadras contra la mas floja de las suyas.
            var rivalDeTodo = ReglasDeDominio.Rival(Bando);
            if (marcador.BanderasDe(rivalDeTodo) >= ReglasDeDominio.CantidadDeBanderas - 1)
            {
                int blanco = -1;
                float menor = float.MaxValue;
                for (int i = 0; i < banderas.Length; i++)
                {
                    if (marcador.Banderas[i].Dueno != rivalDeTodo) continue;
                    float p = 100f * marcador.Banderas[i].Presencia(rivalDeTodo) + Vector3.Distance(banderas[i], banderas[ReglasDeDominio.BanderaE]);
                    if (p < menor) { menor = p; blanco = i; }
                }
                if (blanco >= 0)
                {
                    foreach (var e in escuadras) e.Objetivo = blanco;
                    Enviar();
                    return;
                }
            }
            // 1) lo que sigue valiendo.
            foreach (var e in escuadras)
            {
                bool vale = e.Objetivo >= 0 && (Amenazada(e.Objetivo) || marcador.Banderas[e.Objetivo].Dueno != Bando);
                if (vale) asignadas[e.Objetivo]++;
                else e.Objetivo = -1;
            }
            // 2) lo disputado: la escuadra mas cercana (aunque estuviera atacando).
            for (int i = 0; i < banderas.Length; i++)
            {
                if (!Amenazada(i) || asignadas[i] > 0) continue;
                Escuadra cerca = null;
                float min = float.MaxValue;
                foreach (var e in escuadras)
                {
                    if (e.Objetivo >= 0 && Amenazada(e.Objetivo)) continue;
                    float d = (Centro(e) - banderas[i]).sqrMagnitude;
                    if (d < min) { min = d; cerca = e; }
                }
                if (cerca == null) break;
                if (cerca.Objetivo >= 0) asignadas[cerca.Objetivo]--;
                cerca.Objetivo = i;
                asignadas[i]++;
            }
            // 2b) lo recien perdido: hasta dos escuadras vuelven por ello.
            for (int i = 0; i < banderas.Length; i++)
            {
                if (perdidaHace[i] <= 0f || marcador.Banderas[i].Dueno == Bando) continue;
                while (asignadas[i] < 2)
                {
                    Escuadra cerca = null;
                    float min = float.MaxValue;
                    foreach (var e in escuadras)
                    {
                        if (e.Objetivo == i || (e.Objetivo >= 0 && Amenazada(e.Objetivo))) continue;
                        float d = (Centro(e) - banderas[i]).sqrMagnitude;
                        if (d < min) { min = d; cerca = e; }
                    }
                    if (cerca == null) break;
                    if (cerca.Objetivo >= 0) asignadas[cerca.Objetivo]--;
                    cerca.Objetivo = i;
                    asignadas[i]++;
                }
            }
            // 3) el resto ataca la adyacente mas debil (con 3 o mas escuadras, la primera guarda una bandera propia).
            for (int k = 0; k < escuadras.Count; k++)
            {
                var e = escuadras[k];
                if (e.Objetivo >= 0) continue;
                int objetivo = k == 0 && escuadras.Count >= 3 ? MejorPropia(e) : MejorAtaque(e);
                if (objetivo < 0) objetivo = MejorPropia(e);
                if (objetivo < 0) objetivo = ReglasDeDominio.BanderaC;
                e.Objetivo = objetivo;
                asignadas[objetivo]++;
            }
            Enviar();
        }

        void Enviar()
        {
            foreach (var e in escuadras)
                for (int m = 0; m < e.Miembros.Count; m++)
                {
                    var u = porId[e.Miembros[m]];
                    bool cambio = !destino.TryGetValue(u.Id, out var anterior) || anterior != e.Objetivo;
                    if (!cambio && !u.Ociosa) continue;
                    destino[u.Id] = e.Objetivo;
                    float radio = u.EsVehiculo ? 5f : 1.5f + m * 0.8f;   // dentro del radio de captura
                    u.MoverA(banderas[e.Objetivo] + Quaternion.Euler(0f, m * 97f + u.Id * 13f, 0f) * Vector3.forward * radio);
                }
        }

        void Armar()
        {
            porId.Clear();
            var unidades = tropa();
            for (int i = 0; i < unidades.Count; i++)
                if (unidades[i].Viva && unidades[i].Libre) porId[unidades[i].Id] = unidades[i];

            sobran.Clear();
            foreach (var id in porId.Keys) if (!guarnicion.ContainsKey(id)) sobran.Add(id);
            for (int k = escuadras.Count - 1; k >= 0; k--)
            {
                var miembros = escuadras[k].Miembros;
                for (int m = miembros.Count - 1; m >= 0; m--)
                {
                    if (porId.ContainsKey(miembros[m]) && !guarnicion.ContainsKey(miembros[m])) sobran.Remove(miembros[m]);
                    else { destino.Remove(miembros[m]); miembros.RemoveAt(m); }
                }
                if (miembros.Count == 0) escuadras.RemoveAt(k);
            }
            sobran.Sort();
            foreach (var id in sobran)
            {
                Escuadra hueco = null;
                foreach (var e in escuadras)
                    if (e.Miembros.Count < TamanoDeEscuadra && (hueco == null || e.Miembros.Count < hueco.Miembros.Count)) hueco = e;
                if (hueco == null) escuadras.Add(hueco = new Escuadra());
                hueco.Miembros.Add(id);
            }
        }

        Vector3 Centro(Escuadra e)
        {
            var suma = Vector3.zero;
            foreach (var id in e.Miembros) suma += porId[id].Posicion;
            return suma / Mathf.Max(1, e.Miembros.Count);
        }

        int MejorAtaque(Escuadra e)
        {
            var rival = ReglasDeDominio.Rival(Bando);
            bool tieneAlguna = marcador.BanderasDe(Bando) > 0;
            var centro = Centro(e);
            int mejor = -1;
            float menor = float.MaxValue;
            for (int i = 0; i < banderas.Length; i++)
            {
                var b = marcador.Banderas[i];
                if (b.Dueno == Bando) continue;
                if (tieneAlguna && !EsAdyacente(i)) continue;
                float p = Vector3.Distance(centro, banderas[i]) + 12f * b.Presencia(rival) - (b.Dueno == rival ? 20f : 0f)
                          - 25f * (b.Valor - 1) + 25f * asignadas[i];
                if (p < menor) { menor = p; mejor = i; }
            }
            return mejor;
        }

        bool EsAdyacente(int i)
        {
            foreach (var v in vecinas[i])
                if (marcador.Banderas[v].Dueno == Bando) return true;
            return false;
        }

        int MejorPropia(Escuadra e)
        {
            var centro = Centro(e);
            int mejor = -1;
            float menor = float.MaxValue;
            for (int i = 0; i < banderas.Length; i++)
            {
                if (marcador.Banderas[i].Dueno != Bando) continue;
                float p = Vector3.Distance(centro, banderas[i]) + 40f * asignadas[i] - 20f * (marcador.Banderas[i].Valor - 1);
                if (p < menor) { menor = p; mejor = i; }
            }
            return mejor;
        }
    }
}
