using System;
using System.Collections.Generic;
using SP.Combat;

namespace SP.Dominio
{
    // DOMINIO (7.H): que se puede comprar, cuanto cuesta y con que topes. Datos y validacion puros.

    public enum TipoDeCompra
    {
        Fusilero, Asalto, Medico, Francotirador,
        Torreta, VehiculoLigero, Blindado,
        ApoyoBengala, ApoyoHumo, ApoyoMortero,
        // Solo el comandante enemigo.
        Dron, Zapador, Mortero, Fogonero, Oficial, Mula
    }

    public enum CategoriaDeCompra { Soldado, Torreta, Vehiculo, Apoyo, Especial }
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
        internal ItemDeCompra(TipoDeCompra tipo, CategoriaDeCompra categoria, string nombre, int costo, int maximo = 0, float entrega = 0f)
        {
            Tipo = tipo;
            Categoria = categoria;
            Nombre = nombre;
            Costo = costo;
            MaximoSimultaneo = maximo;
            SegundosDeEntrega = entrega;
        }

        public TipoDeCompra Tipo { get; }
        public CategoriaDeCompra Categoria { get; }
        public string Nombre { get; }                  // HUD: mayusculas sin tilde
        public int Costo { get; }
        public int MaximoSimultaneo { get; }           // 0 = solo los topes generales
        public float SegundosDeEntrega { get; }        // 0 = sin demora fijada por las reglas
        public bool SoloEnemigo => Categoria == CategoriaDeCompra.Especial;
        public int Tripulantes => Categoria == CategoriaDeCompra.Vehiculo ? CatalogoDeUnidades.TripulantesPorVehiculo : 0;
        public int CupoDeSoldados => Categoria == CategoriaDeCompra.Soldado || Categoria == CategoriaDeCompra.Especial ? 1 : Tripulantes;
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
            new ItemDeCompra(TipoDeCompra.Fusilero, CategoriaDeCompra.Soldado, "FUSILERO", 40, entrega: SegundosAPie),
            new ItemDeCompra(TipoDeCompra.Asalto, CategoriaDeCompra.Soldado, "ASALTO", 60, entrega: SegundosAPie),
            new ItemDeCompra(TipoDeCompra.Medico, CategoriaDeCompra.Soldado, "MEDICO", 80, entrega: SegundosAPie),
            new ItemDeCompra(TipoDeCompra.Francotirador, CategoriaDeCompra.Soldado, "FRANCOTIRADOR", 100, entrega: SegundosAPie),
            new ItemDeCompra(TipoDeCompra.Torreta, CategoriaDeCompra.Torreta, "TORRETA FIJA", 150, maximo: 2),
            new ItemDeCompra(TipoDeCompra.VehiculoLigero, CategoriaDeCompra.Vehiculo, "VEHICULO LIGERO", 220),
            new ItemDeCompra(TipoDeCompra.Blindado, CategoriaDeCompra.Vehiculo, "BLINDADO", 400),
            new ItemDeCompra(TipoDeCompra.ApoyoBengala, CategoriaDeCompra.Apoyo, "BENGALA", 40),
            new ItemDeCompra(TipoDeCompra.ApoyoHumo, CategoriaDeCompra.Apoyo, "HUMO", 60),
            new ItemDeCompra(TipoDeCompra.ApoyoMortero, CategoriaDeCompra.Apoyo, "FUEGO DE MORTERO", 120),
            new ItemDeCompra(TipoDeCompra.Dron, CategoriaDeCompra.Especial, "DRON", 70, maximo: 6),
            new ItemDeCompra(TipoDeCompra.Zapador, CategoriaDeCompra.Especial, "ZAPADOR", 110, maximo: 3),
            new ItemDeCompra(TipoDeCompra.Mortero, CategoriaDeCompra.Especial, "MORTERO", 160, maximo: 2),
            new ItemDeCompra(TipoDeCompra.Fogonero, CategoriaDeCompra.Especial, "FOGONERO", 180, maximo: 2),
            new ItemDeCompra(TipoDeCompra.Oficial, CategoriaDeCompra.Especial, "OFICIAL", 200, maximo: 1),
            new ItemDeCompra(TipoDeCompra.Mula, CategoriaDeCompra.Especial, "MULA", 260, maximo: 2),
        };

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
