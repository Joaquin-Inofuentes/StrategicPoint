using System.Collections.Generic;
using UnityEngine;

namespace SP.Moba
{
    public enum Orden { Nada, Mover, Atacar, Avanzar }

    public class Unidad
    {
        public int Id;
        public Bando Bando;
        public TipoDeUnidad Tipo;
        public Vector2 Pos, Mira = Vector2.up;
        public float Vida, VidaMax, Ataque, Alcance, Periodo, Velocidad, Armadura, Radio = 0.6f;
        public float ProximoAtaque, Aturdido, Inmovilizado, Lento, LentoFuerza, Escudo, EscudoTiempo;
        public float QuemaPorSegundo, QuemaTiempo, Marcado;
        public Unidad Quemador;
        public bool Viva = true;
        public Unidad Objetivo;

        public float Fraccion => VidaMax > 0f ? Vida / VidaMax : 0f;

        // Al reusar una unidad caida: todo como recien creada (TOT-MOBA-TOPE lo compara campo por campo).
        public void Reiniciar()
        {
            Id = 0; Bando = default; Tipo = default; Pos = default; Mira = Vector2.up;
            Vida = VidaMax = Ataque = Alcance = Periodo = Velocidad = Armadura = 0f; Radio = 0.6f;
            ProximoAtaque = Aturdido = Inmovilizado = Lento = LentoFuerza = Escudo = EscudoTiempo = 0f;
            QuemaPorSegundo = QuemaTiempo = Marcado = 0f; Quemador = null; Viva = true; Objetivo = null;
            Carril = -1; Nivel = Punto = Clase = 0; Ruta = null; Guarida = default; Neutral = null; Campo = 0; Vence = Rampa = 0f; Dueno = null;
        }
        public bool EsEstructura => Tipo == TipoDeUnidad.Torre || Tipo == TipoDeUnidad.Nucleo;

        // Torres: carril y nivel (0 exterior). Tropa: carril, ruta y punto siguiente. Monstruo: guarida. Ingenio: vence.
        public int Carril = -1, Nivel, Punto, Clase;
        public Vector2[] Ruta;
        public Vector2 Guarida;
        public NeutralMoba Neutral;     // solo en los de campamento
        public int Campo;
        public float Vence, Rampa;
        public UnidadHeroe Dueno;
    }

    public sealed class Mejoras
    {
        public float Tiempo, Velocidad, Cadencia, Fuerza, Armadura, Alcance;
    }

    public sealed class UnidadHeroe : Unidad
    {
        public int Indice;                       // en DatosMoba.Heroes
        public Heroe Datos => DatosMoba.Heroes[Indice];
        public float Mana, ManaMax, Poder, Robo, Recarga, RegenMana;
        public int NivelDeHeroe = 1, Experiencia, Bajas, Muertes, Asistencias, Ultimos, Racha;
        public float Oro = 500f, OroTotal = 500f, Reaparece, Regresando, DanoAHeroes, DanoAEstructuras, Curado;
        public readonly float[] Esperas = new float[4];
        public readonly int[] Rangos = new int[4];
        public readonly List<int> Objetos = new List<int>();
        public readonly Mejoras Bono = new Mejoras();
        public readonly Dictionary<UnidadHeroe, float> Agresores = new Dictionary<UnidadHeroe, float>();
        public float AgredioAHeroe = -99f, UltimoDano = -99f;
        public NeutralMoba Ventaja;              // la ultima ganada en un campamento
        public float VentajaHasta;
        public bool ElijeSusRangos;              // lo maneja una persona: los puntos de habilidad quedan libres hasta que elija

        public Orden Orden;
        public Vector2 Destino;
        public List<Vector2> Camino;                          // null: hay que recalcular
        public readonly List<Vector2> Pasos = new List<Vector2>(48);   // la lista que se reusa para Camino
        public float CaminoHecho = -99f;
        public BotMoba Bot;

        public string Nombre => Datos.Nombre;
        public int ParaSubir => 120 + 90 * (NivelDeHeroe - 1);
    }

    public sealed class Proyectil
    {
        public Vector2 Pos, Dir;
        public float Velocidad, Resta, Radio, Dano;
        public Unidad Origen, Sigue;             // Sigue != null: ataque basico o proyectil teledirigido
        public Habilidad Habilidad;
        public Bando Bando;
        public readonly HashSet<Unidad> Tocados = new HashSet<Unidad>();
        public bool Muerto;
        public int Serie;                        // cambia cada vez que se reusa (la vista lo sigue con esto)

        public void Reiniciar()
        {
            Pos = Dir = default; Velocidad = Resta = Radio = Dano = 0f; Origen = Sigue = null; Habilidad = null; Bando = default; Muerto = false;
            Tocados.Clear(); Serie++;
        }
    }

    public sealed class Zona
    {
        public Vector2 Pos;
        public float Radio, Demora, Dura, Cada, Proximo, Dano;
        public Unidad Origen;
        public Habilidad Habilidad;
        public Bando Bando;
        public bool Trampa, Muerta;
        public int Serie;

        public void Reiniciar()
        {
            Pos = default; Radio = Demora = Dura = Cada = Proximo = Dano = 0f; Origen = null; Habilidad = null; Bando = default; Trampa = Muerta = false; Serie++;
        }
    }

    // Corta el paso de los que no son de su bando.
    public sealed class Obstaculo
    {
        public Vector2 Pos;
        public float Radio, Vence;
        public Bando Bando;
    }

    public enum TipoDeEvento { Golpe, Area, Rayo, Muerte, SubeNivel, Curacion, Salto, Anuncio, Disparo, Aviso }

    public struct Evento
    {
        public TipoDeEvento Tipo;
        public Vector2 A, B;
        public float Radio;
        public Color Color;
        public string Texto;
        public Unidad Unidad;
    }
}
