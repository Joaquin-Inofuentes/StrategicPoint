using System;
using System.Collections.Generic;
using SP.Combat;
using SP.Tropa;

namespace SP.Dominio
{
    // DOMINIO (7.H): que se puede comprar, cuanto cuesta y con que topes. Datos y validacion puros.

    public enum TipoDeCompra
    {
        Fusilero, Asalto, Medico, Francotirador,
        Torreta, VehiculoLigero, Blindado,
        ApoyoBengala, ApoyoHumo, ApoyoMortero,
        // Solo el comandante enemigo.
        Dron, Zapador, Mortero, Fogonero, Oficial, Mula,
        // Se agregan al final: el numero es el indice del catalogo.
        Explorador, Ametrallador, Escopetero, Granadero,
        EscuadraPatrulla, EscuadraAsalto, EscuadraApoyo, EscuadraCaza,
        LigeroReforzado, BlindadoPesado
    }

    public enum CategoriaDeCompra { Soldado, Torreta, Vehiculo, Apoyo, Especial, Escuadra }
    public enum TipoDeBaja { Infanteria, Especial, Vehiculo }
    public enum ResultadoDeCompra { Ok, SinCreditos, TopeDeSoldados, TopeDeVehiculos, TopeDelTipo, SinBanderaPropia, NoDisponibleParaElBando }

    // Lo que el bando tiene en el momento de comprar (vivo + en camino).
    public struct ConteoDeTropa
    {
        public int Soldados;    // incluye tripulantes y enemigos especiales
        public int Vehiculos;   // ligeros + blindados
        public int DelTipo;     // unidades del mismo TipoDeCompra (para los topes propios)
        public int TopeExtraDeSoldados, TopeExtraDeVehiculos;   // ventaja del rival segun la dificultad
    }

    public sealed class ItemDeCompra
    {
        internal ItemDeCompra(TipoDeCompra tipo, CategoriaDeCompra categoria, string nombre, int costo, int maximo = 0, float entrega = 0f,
            ClaseDeTropa clase = ClaseDeTropa.SinDefinir, TipoDeCompra[] integrantes = null, bool elijeLaIA = true)
        {
            Tipo = tipo;
            Categoria = categoria;
            Nombre = nombre;
            Costo = costo;
            MaximoSimultaneo = maximo;
            SegundosDeEntrega = entrega;
            Clase = clase;
            Integrantes = integrantes ?? Array.Empty<TipoDeCompra>();
            ElijeLaIA = elijeLaIA;
        }

        public ClaseDeTropa Clase { get; }                              // que soldado es (SinDefinir: no es infanteria)
        public IReadOnlyList<TipoDeCompra> Integrantes { get; }         // escuadras: a quienes trae
        public bool ElijeLaIA { get; }                                  // false: el comandante rival no lo compra por su cuenta
        public string QueHace { get; internal set; } = "";

        public TipoDeCompra Tipo { get; }
        public CategoriaDeCompra Categoria { get; }
        public string Nombre { get; }                  // HUD: mayusculas sin tilde
        public int Costo { get; }
        public int MaximoSimultaneo { get; }           // 0 = solo los topes generales
        public float SegundosDeEntrega { get; }        // 0 = sin demora fijada por las reglas
        public bool SoloEnemigo => Categoria == CategoriaDeCompra.Especial;
        public int Tripulantes => Categoria == CategoriaDeCompra.Vehiculo ? CatalogoDeUnidades.TripulantesPorVehiculo : 0;
        public int CupoDeSoldados => Categoria == CategoriaDeCompra.Escuadra ? Integrantes.Count : Categoria == CategoriaDeCompra.Soldado || Categoria == CategoriaDeCompra.Especial ? 1 : Tripulantes;
        public int CupoDeVehiculos => Categoria == CategoriaDeCompra.Vehiculo ? 1 : 0;
        public bool RequiereBanderaPropia => Categoria == CategoriaDeCompra.Torreta;
        public TipoDeBaja Baja => Categoria == CategoriaDeCompra.Vehiculo ? TipoDeBaja.Vehiculo
            : Categoria == CategoriaDeCompra.Especial ? TipoDeBaja.Especial : TipoDeBaja.Infanteria;
    }

    public static class CatalogoDeUnidades
    {
        public const int TripulantesPorVehiculo = 2;
        public const int SoldadosSinBanderas = 8, SoldadosPorBandera = 2;
        public const int TopeDeSoldados = SoldadosSinBanderas + SoldadosPorBandera * ReglasDeDominio.CantidadDeBanderas;   // con las 5
        public const int TopeDeVehiculos = 4;                                                                             // con las 5

        // A mas banderas, mas tropa y mas vehiculos (pedido del usuario).
        public static int TopeDeSoldadosCon(int banderas) => SoldadosSinBanderas + SoldadosPorBandera * Math.Clamp(banderas, 0, ReglasDeDominio.CantidadDeBanderas);
        public static int TopeDeVehiculosCon(int banderas) => Math.Min(TopeDeVehiculos, 1 + (Math.Max(0, banderas) + 1) / 2);
        public const float SegundosAPie = 4f;

        // En el orden de TipoDeCompra. Topes de los especiales: los de 7.E.
        static readonly ItemDeCompra[] items =
        {
            new ItemDeCompra(TipoDeCompra.Fusilero, CategoriaDeCompra.Soldado, "FUSILERO", 40, entrega: SegundosAPie, clase: ClaseDeTropa.Fusilero),
            new ItemDeCompra(TipoDeCompra.Asalto, CategoriaDeCompra.Soldado, "ASALTO", 60, entrega: SegundosAPie, clase: ClaseDeTropa.Asalto),
            new ItemDeCompra(TipoDeCompra.Medico, CategoriaDeCompra.Soldado, "MEDICO", 80, entrega: SegundosAPie, clase: ClaseDeTropa.Medico),
            new ItemDeCompra(TipoDeCompra.Francotirador, CategoriaDeCompra.Soldado, "FRANCOTIRADOR", 100, entrega: SegundosAPie, clase: ClaseDeTropa.Francotirador),
            new ItemDeCompra(TipoDeCompra.Torreta, CategoriaDeCompra.Torreta, "TORRETA FIJA", 150, maximo: 2) { QueHace = "Defensa fija. Requiere una bandera propia." },
            new ItemDeCompra(TipoDeCompra.VehiculoLigero, CategoriaDeCompra.Vehiculo, "VEHICULO LIGERO", 220) { QueHace = "Rapido, con dos tripulantes (ocupan cupo de tropa)." },
            new ItemDeCompra(TipoDeCompra.Blindado, CategoriaDeCompra.Vehiculo, "BLINDADO", 400) { QueHace = "Canon y ametralladora, con dos tripulantes (ocupan cupo de tropa)." },
            new ItemDeCompra(TipoDeCompra.ApoyoBengala, CategoriaDeCompra.Apoyo, "BENGALA", 40) { QueHace = "Apoyo: ilumina la zona." },
            new ItemDeCompra(TipoDeCompra.ApoyoHumo, CategoriaDeCompra.Apoyo, "HUMO", 60) { QueHace = "Apoyo: cortina de humo para cruzar." },
            new ItemDeCompra(TipoDeCompra.ApoyoMortero, CategoriaDeCompra.Apoyo, "FUEGO DE MORTERO", 120) { QueHace = "Apoyo: fuego de mortero sobre el destino." },
            new ItemDeCompra(TipoDeCompra.Dron, CategoriaDeCompra.Especial, "DRON", 70, maximo: 6),
            new ItemDeCompra(TipoDeCompra.Zapador, CategoriaDeCompra.Especial, "ZAPADOR", 110, maximo: 3),
            new ItemDeCompra(TipoDeCompra.Mortero, CategoriaDeCompra.Especial, "MORTERO", 160, maximo: 2),
            new ItemDeCompra(TipoDeCompra.Fogonero, CategoriaDeCompra.Especial, "FOGONERO", 180, maximo: 2),
            new ItemDeCompra(TipoDeCompra.Oficial, CategoriaDeCompra.Especial, "OFICIAL", 200, maximo: 1),
            new ItemDeCompra(TipoDeCompra.Mula, CategoriaDeCompra.Especial, "MULA", 260, maximo: 2),
            new ItemDeCompra(TipoDeCompra.Explorador, CategoriaDeCompra.Soldado, "EXPLORADOR", 55, entrega: SegundosAPie, clase: ClaseDeTropa.Explorador),
            new ItemDeCompra(TipoDeCompra.Ametrallador, CategoriaDeCompra.Soldado, "AMETRALLADOR", 90, entrega: SegundosAPie, clase: ClaseDeTropa.Ametrallador),
            new ItemDeCompra(TipoDeCompra.Escopetero, CategoriaDeCompra.Soldado, "ESCOPETERO", 65, entrega: SegundosAPie, clase: ClaseDeTropa.Escopetero),
            new ItemDeCompra(TipoDeCompra.Granadero, CategoriaDeCompra.Soldado, "GRANADERO", 110, entrega: SegundosAPie, clase: ClaseDeTropa.Granadero),
            Escuadra(TipoDeCompra.EscuadraPatrulla, "PATRULLA", 120, TipoDeCompra.Fusilero, TipoDeCompra.Fusilero, TipoDeCompra.Explorador),
            Escuadra(TipoDeCompra.EscuadraAsalto, "ESCUADRA DE ASALTO", 185, TipoDeCompra.Asalto, TipoDeCompra.Escopetero, TipoDeCompra.Medico),
            Escuadra(TipoDeCompra.EscuadraApoyo, "ESCUADRA DE APOYO", 190, TipoDeCompra.Ametrallador, TipoDeCompra.Fusilero, TipoDeCompra.Medico),
            Escuadra(TipoDeCompra.EscuadraCaza, "ESCUADRA DE CAZA", 235, TipoDeCompra.Francotirador, TipoDeCompra.Granadero, TipoDeCompra.Explorador),
            new ItemDeCompra(TipoDeCompra.LigeroReforzado, CategoriaDeCompra.Vehiculo, "LIGERO REFORZADO", 300, elijeLaIA: false)
                { QueHace = "Ligero con chapa extra: menos veloz, aguanta mas." },
            new ItemDeCompra(TipoDeCompra.BlindadoPesado, CategoriaDeCompra.Vehiculo, "BLINDADO PESADO", 560, maximo: 1, elijeLaIA: false)
                { QueHace = "El que mas aguanta, lento. Uno por bando." },
        };

        static ItemDeCompra Escuadra(TipoDeCompra tipo, string nombre, int costo, params TipoDeCompra[] integrantes)
            => new ItemDeCompra(tipo, CategoriaDeCompra.Escuadra, nombre, costo, entrega: SegundosAPie, integrantes: integrantes, elijeLaIA: false);

        // Lo que se lee al elegir el articulo.
        public static string QueHace(TipoDeCompra tipo)
        {
            var it = Item(tipo);
            if (it.Categoria == CategoriaDeCompra.Escuadra)
            {
                var partes = new string[it.Integrantes.Count];
                for (int i = 0; i < partes.Length; i++) partes[i] = Item(it.Integrantes[i]).Nombre.ToLowerInvariant();
                return "Llegan juntos: " + string.Join(", ", partes) + ".";
            }
            return it.Clase != ClaseDeTropa.SinDefinir ? CatalogoDeTropa.De(it.Clase).QueHace : it.QueHace;
        }

        public static IReadOnlyList<ItemDeCompra> Todos => items;
        public static ItemDeCompra Item(TipoDeCompra tipo) => items[(int)tipo];
        public static bool DisponiblePara(TipoDeCompra tipo, TeamId bando) => !Item(tipo).SoloEnemigo || bando == TeamId.Enemy;

        public static ResultadoDeCompra Validar(TipoDeCompra tipo, TeamId bando, int creditos, ConteoDeTropa tropa, int banderasPropias)
        {
            var it = Item(tipo);
            if (!DisponiblePara(tipo, bando)) return ResultadoDeCompra.NoDisponibleParaElBando;
            if (it.RequiereBanderaPropia && banderasPropias <= 0) return ResultadoDeCompra.SinBanderaPropia;
            if (it.CupoDeVehiculos > 0 && tropa.Vehiculos + it.CupoDeVehiculos > TopeDeVehiculosCon(banderasPropias) + tropa.TopeExtraDeVehiculos) return ResultadoDeCompra.TopeDeVehiculos;
            if (it.CupoDeSoldados > 0 && tropa.Soldados + it.CupoDeSoldados > TopeDeSoldadosCon(banderasPropias) + tropa.TopeExtraDeSoldados) return ResultadoDeCompra.TopeDeSoldados;
            if (it.MaximoSimultaneo > 0 && tropa.DelTipo >= it.MaximoSimultaneo) return ResultadoDeCompra.TopeDelTipo;
            if (creditos < it.Costo) return ResultadoDeCompra.SinCreditos;
            return ResultadoDeCompra.Ok;
        }
    }
}
