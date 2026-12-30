using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Zombis.Olas;

namespace SP.Horda
{
    public enum EspecieDeInfectado { Salado, Corredor, Odre, Campanero, Coloso, Anzuelo, Zancudo }

    // Una fila por infectado. Sumar uno es sumar una fila (y su conducta en EnemigoInfectado solo si hace algo nuevo).
    public sealed class FichaDeInfectado
    {
        public EspecieDeInfectado Especie;
        public string Nombre, Truco;
        public int Vida, Dano, DesdeOla, Paga;
        public float Velocidad, Alcance, Escala, Ancho, Panza;
        public Color Piel, Ropa;
    }

    public static class CatalogoDeInfectados
    {
        static readonly FichaDeInfectado[] fichas =
        {
            new FichaDeInfectado { Especie = EspecieDeInfectado.Salado, Nombre = "Salado", Truco = "Camina derecho hacia el mas cercano.", Vida = 60, Dano = 12, Paga = 2, DesdeOla = 1,
                Velocidad = 3.4f, Alcance = 1.6f, Escala = 1f, Ancho = 0.36f, Piel = new Color(0.55f, 0.60f, 0.52f), Ropa = new Color(0.22f, 0.22f, 0.24f) },
            new FichaDeInfectado { Especie = EspecieDeInfectado.Corredor, Nombre = "Corredor", Truco = "Poca vida y mucha velocidad.", Vida = 35, Dano = 9, Paga = 2, DesdeOla = 2,
                Velocidad = 5.8f, Alcance = 1.5f, Escala = 0.94f, Ancho = 0.28f, Piel = new Color(0.66f, 0.56f, 0.50f), Ropa = new Color(0.36f, 0.16f, 0.13f) },
            new FichaDeInfectado { Especie = EspecieDeInfectado.Odre, Nombre = "Odre", Truco = "Revienta al morir: que no este al lado tuyo.", Vida = 110, Dano = 34, Paga = 8, DesdeOla = 3,
                Velocidad = 2.5f, Alcance = 1.9f, Escala = 1.12f, Ancho = 0.50f, Panza = 0.7f, Piel = new Color(0.62f, 0.66f, 0.36f), Ropa = new Color(0.30f, 0.27f, 0.18f) },
            new FichaDeInfectado { Especie = EspecieDeInfectado.Campanero, Nombre = "Campanero", Truco = "De lejos llama a mas: bajalo primero.", Vida = 90, Dano = 8, Paga = 8, DesdeOla = 4,
                Velocidad = 3f, Alcance = 1.6f, Escala = 1.08f, Ancho = 0.32f, Piel = new Color(0.58f, 0.62f, 0.72f), Ropa = new Color(0.20f, 0.17f, 0.32f) },
            new FichaDeInfectado { Especie = EspecieDeInfectado.Coloso, Nombre = "Coloso", Truco = "Cada cinco olas. Aguanta tres tiros a la cabeza.", Vida = 1200, Dano = 48, Paga = 80, DesdeOla = FormulaDeOlas.CadaCuantoJefe,
                Velocidad = 2.3f, Alcance = 2.6f, Escala = 1.65f, Ancho = 0.52f, Panza = 0.25f, Piel = new Color(0.50f, 0.44f, 0.40f), Ropa = new Color(0.16f, 0.18f, 0.16f) },
            new FichaDeInfectado { Especie = EspecieDeInfectado.Anzuelo, Nombre = "Anzuelo", Truco = "Tira un cable y te arrastra: que un companero le pegue.", Vida = 130, Dano = 7, Paga = 10, DesdeOla = 6,
                Velocidad = 2.8f, Alcance = 1.6f, Escala = 1.06f, Ancho = 0.44f, Piel = new Color(0.50f, 0.52f, 0.58f), Ropa = new Color(0.16f, 0.24f, 0.20f) },
            new FichaDeInfectado { Especie = EspecieDeInfectado.Zancudo, Nombre = "Zancudo", Truco = "Salta encima y no te deja mover: que un companero le pegue.", Vida = 95, Dano = 9, Paga = 10, DesdeOla = 7,
                Velocidad = 4.4f, Alcance = 1.5f, Escala = 1.02f, Ancho = 0.30f, Piel = new Color(0.64f, 0.58f, 0.44f), Ropa = new Color(0.24f, 0.20f, 0.10f) },
        };

        public static IReadOnlyList<FichaDeInfectado> Todas => fichas;
        public static FichaDeInfectado De(EspecieDeInfectado e) => fichas[(int)e];

        public static int VidaEnLaOla(EspecieDeInfectado e, int ola, int equipo, Marea marea = Marea.Ninguna)
        {
            if (e == EspecieDeInfectado.Coloso) return Mathf.RoundToInt(Math.Max(De(e).Vida, FormulaDeOlas.SaludDelJefe(ola, equipo)) * PartidaDeHorda.Dureza(ola));
            return Mathf.RoundToInt(De(e).Vida * PartidaDeHorda.Dureza(ola) * FormulaDeOlas.Salud(ola, equipo, marea) / (float)FormulaDeOlas.Salud(1, equipo, Marea.Ninguna));
        }
    }
}
