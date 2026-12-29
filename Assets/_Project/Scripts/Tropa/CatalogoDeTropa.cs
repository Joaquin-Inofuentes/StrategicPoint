using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Combat;
using SP.Tropa.Tipos;

namespace SP.Tropa
{
    // Los 50 tipos en manos del rival (Dominio y RTS). De fabrica no: la dificultad de esos modos esta calibrada con las clases de siempre
    // y no se volvio a medir con especialistas. Quien quiera los prende en el menu del modo.
    public static class EspecialistasDelRival
    {
        public const string Clave = "sp_rival_especialistas";
        public static bool? Forzado;   // pruebas y recorridos: no tocan lo que eligio quien juega
        public static bool Activos
        {
            get => Forzado ?? UnityEngine.PlayerPrefs.GetInt(Clave, 0) == 1;
            set { UnityEngine.PlayerPrefs.SetInt(Clave, value ? 1 : 0); UnityEngine.PlayerPrefs.Save(); }
        }
        public static string Texto => "RIVAL CON ESPECIALISTAS: " + (Activos ? "SI" : "NO");
    }

    // Clases de infanteria del juego. Se agregan al final: el numero viaja por la red y se guarda en partidas.
    public enum ClaseDeTropa : byte
    {
        SinDefinir, Fusilero, Asalto, Medico, Francotirador, Explorador, Ametrallador, Escopetero, Granadero, Miliciano, Obrero,
        // Tipos especializados (CatalogoDeTropa.Tipos), por familia.
        AmetralladorPesado, Morterista, Antitanque, GranaderoRotativo, ObservadorDeArtilleria, FusileroDeSalto, GranaderoDeMano,
        Brechero, TiradorDesignado, AmetralladorLigero, LanzacohetesMultiple, Rastreador, TiradorDeNido, Telemetrista,
        ComandoNocturno, Paracaidista, Machetero, Minador, Desminador, Demoledor, Fortificador,
        Mecanico, Lanzallamas, Paramedico, Camillero, Municionero, Radiooperador, Abastecedor,
        Teniente, Sargento, Abanderado, PoliciaMilitar, Mensajero, OperadorDeDron, EscuderoDePaves,
        GuiaDePerro, Descontaminador, CazadorDeTanques, GuardiaDeElite, Interrogador, Tanquista, PilotoDerribado,
        ArtilleroDeAfuste, LanzadorDeCarga, VecinoArmado, Guerrillero, Mercenario, Saboteador, Centinela,
        Recluta
    }

    // Linea: las clases de siempre. Las demas agrupan a los tipos especializados en la tienda y en los edificios del RTS.
    public enum FamiliaDeTropa { Linea, Apoyo, Asalto, Reconocimiento, Ingenieros, Sanidad, Mando, Especiales, Tripulaciones, Irregulares }

    // Animaciones del soldado original que un tipo usa para lo suyo.
    public enum GestoDeTropa { Ninguno, Apuntar, Arrodillarse, Tajar }

    // Con que paleta del trimsheet se viste. El bando rival usa siempre la suya (rojo oxido).
    public enum PaletaDeTropa { Comun, Asalto, Medico, Francotirador, Enemigo, Pesado, Escudero, Civil }

    // Una clase = una fila. Los modos (Dominio, Bandera, RTS, campana) ponen precio y cupo; lo que ES el soldado esta aca.
    public sealed class FichaDeTropa
    {
        public ClaseDeTropa Clase;
        public string Nombre;                 // HUD: mayusculas sin tilde
        public string Malla;                  // Resources/Soldados/Mesh_<Malla>: solo los modelos originales
        public RoleType Rol;
        public WeaponKind[] Arsenal;          // ranuras 1, 2, 3
        public WeaponKind[] ArsenalRival;     // null = el mismo
        public PaletaDeTropa Paleta;
        public Color Color;                   // marca sobre la cabeza
        public float Aguante = 1f, Rapidez = 1f;
        public int Granadas = WeaponHolder.GranadasMaximas;
        public string QueHace;
        public FamiliaDeTropa Familia;        // Linea por omision
        public int Valor;                     // tipos especializados: cuanto vale uno (Dominio lo cobra tal cual, el RTS lo reparte)
        public FichaDeTipo Tipo;              // null = clase comun, sin conducta propia

        public WeaponKind[] ArsenalPara(TeamId bando) => bando == TeamId.Enemy && ArsenalRival != null ? ArsenalRival : Arsenal;
    }

    // Lo que solo tienen los tipos especializados.
    public sealed class FichaDeTipo
    {
        public float Alcance;                 // m a los que hace lo suyo
        public float Aviso;                   // s de anticipacion antes del golpe
        public GestoDeTropa Gesto;            // animacion de su habilidad
        public EspecDeArma Arma;              // como tira cuando manda su conducta
    }

    // Unica fuente de las clases de soldado. Sumar una clase es sumar una fila.
    public static partial class CatalogoDeTropa
    {
        static readonly FichaDeTropa[] comunes =
        {
            new FichaDeTropa { Clase = ClaseDeTropa.Fusilero, Nombre = "FUSILERO", Malla = "Fusilero", Rol = RoleType.Assault,
                Arsenal = new[] { WeaponKind.Rifle, WeaponKind.Pistol }, Color = new Color(0.55f, 0.8f, 1f),
                QueHace = "Soldado base: barato y polivalente." },
            new FichaDeTropa { Clase = ClaseDeTropa.Asalto, Nombre = "ASALTO", Malla = "Asalto", Rol = RoleType.Assault, Paleta = PaletaDeTropa.Asalto,
                Arsenal = new[] { WeaponKind.Rifle, WeaponKind.Pistol, WeaponKind.Rocket }, ArsenalRival = new[] { WeaponKind.Heavy, WeaponKind.Pistol },
                Color = new Color(1f, 0.55f, 0.2f), QueHace = "Fusil y lanzacohetes: frena vehiculos y toma posiciones." },
            new FichaDeTropa { Clase = ClaseDeTropa.Medico, Nombre = "MEDICO", Malla = "Medico", Rol = RoleType.Medic, Paleta = PaletaDeTropa.Medico,
                Arsenal = new[] { WeaponKind.Rifle, WeaponKind.Pistol }, Color = new Color(0.45f, 1f, 0.5f),
                QueHace = "Cura a los cercanos y levanta caidos." },
            new FichaDeTropa { Clase = ClaseDeTropa.Francotirador, Nombre = "FRANCOTIRADOR", Malla = "Francotirador", Rol = RoleType.Sniper, Paleta = PaletaDeTropa.Francotirador,
                Arsenal = new[] { WeaponKind.Sniper, WeaponKind.Pistol }, Color = new Color(0.7f, 0.8f, 1f),
                QueHace = "Tira de muy lejos; fragil de cerca." },
            new FichaDeTropa { Clase = ClaseDeTropa.Explorador, Nombre = "EXPLORADOR", Malla = "Flanqueador", Rol = RoleType.Assault, Paleta = PaletaDeTropa.Francotirador,
                Arsenal = new[] { WeaponKind.Smg, WeaponKind.Pistol }, Color = new Color(0.3f, 0.9f, 0.85f), Aguante = 0.8f, Rapidez = 1.2f,
                QueHace = "El mas veloz: llega primero, aguanta menos." },
            new FichaDeTropa { Clase = ClaseDeTropa.Ametrallador, Nombre = "AMETRALLADOR", Malla = "Asalto", Rol = RoleType.Assault, Paleta = PaletaDeTropa.Comun,
                Arsenal = new[] { WeaponKind.Heavy, WeaponKind.Pistol }, Color = new Color(0.95f, 0.8f, 0.35f), Aguante = 1.25f, Rapidez = 0.88f,
                QueHace = "Fuego sostenido: fija al enemigo, camina lento." },
            new FichaDeTropa { Clase = ClaseDeTropa.Escopetero, Nombre = "ESCOPETERO", Malla = "Asalto", Rol = RoleType.Assault, Paleta = PaletaDeTropa.Asalto,
                Arsenal = new[] { WeaponKind.Shotgun, WeaponKind.Pistol }, Color = new Color(1f, 0.45f, 0.35f), Aguante = 1.15f, Rapidez = 1.05f,
                QueHace = "Demoledor a corta distancia; inutil de lejos." },
            new FichaDeTropa { Clase = ClaseDeTropa.Granadero, Nombre = "GRANADERO", Malla = "Fusilero", Rol = RoleType.Assault,
                Arsenal = new[] { WeaponKind.Rocket, WeaponKind.Pistol }, Color = new Color(0.85f, 0.6f, 1f), Rapidez = 0.94f,
                QueHace = "Lanzacohetes de entrada: blindados y grupos." },
            new FichaDeTropa { Clase = ClaseDeTropa.Miliciano, Nombre = "MILICIANO", Malla = "Fusilero", Rol = RoleType.Assault,
                Arsenal = new[] { WeaponKind.Smg }, Color = new Color(0.75f, 0.85f, 0.7f), Aguante = 0.65f, Granadas = 1,
                QueHace = "Voluntario: el mas barato y el menos entrenado." },
            new FichaDeTropa { Clase = ClaseDeTropa.Obrero, Nombre = "OBRERO", Malla = "Fusilero", Rol = RoleType.Assault,
                Arsenal = new[] { WeaponKind.Pistol }, Color = new Color(1f, 0.5f, 0.05f), Granadas = 0,
                QueHace = "Construye, repara y junta recursos." },
        };

        static FichaDeTropa[] todas;
        static FichaDeTropa[] fichas
        {
            get
            {
                if (todas != null) return todas;
                var l = new FichaDeTropa[comunes.Length + tipos.Length];
                comunes.CopyTo(l, 0); tipos.CopyTo(l, comunes.Length);
                return todas = l;
            }
        }

        public const int Comunes = (int)ClaseDeTropa.Obrero;   // las que habia antes de los tipos
        public static IReadOnlyList<FichaDeTropa> Todas => fichas;
        public static IReadOnlyList<FichaDeTropa> Tipos => tipos;
        public static bool Existe(ClaseDeTropa c) => c != ClaseDeTropa.SinDefinir && (int)c <= fichas.Length;
        public static FichaDeTropa De(ClaseDeTropa c) =>
            Existe(c) ? fichas[(int)c - 1] : throw new ArgumentOutOfRangeException(nameof(c), c, "clase de tropa sin ficha");
    }
}
