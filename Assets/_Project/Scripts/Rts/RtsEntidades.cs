using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Vehicles;

namespace SP.Rts
{
    public abstract class RtsEntidad
    {
        public TeamId Bando;
        public Transform Raiz;
        public Health Salud;
        public float Radio = 0.8f;
        public GameObject Marca, Anillo;     // marca de bando y anillo de seleccion
        public bool Oculta;                  // tapada por la niebla del que mira
        // El rombo grande de los vehiculos tapa la vista desde arriba: aqui el bando lo marca el anillo.
        // sub06: leer Transform.name crea una cadena cada vez (9 KB por cuadro con la niebla): se averigua una vez por dibujo.
        static readonly System.Collections.Generic.Dictionary<Renderer, bool> rombos = new System.Collections.Generic.Dictionary<Renderer, bool>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void OlvidarRombos() => rombos.Clear();
        protected virtual bool ConRombo => false;
        bool EsRombo(Renderer r)
        {
            if (!ConRombo) return false;   // soldados y edificios no tienen: ni se leen nombres
            if (rombos.TryGetValue(r, out var es)) return es;
            for (var t = r.transform; t != null && t != Raiz; t = t.parent) if (t.name == "RomboTanque") { es = true; break; }
            return rombos[r] = es;
        }
        public Vector3 Posicion => Raiz != null ? Raiz.position : Vector3.zero;
        public virtual bool Viva => Raiz != null && Salud != null && Salud.IsAlive;
        public abstract string Nombre { get; }

        static readonly System.Collections.Generic.List<Renderer> dibujos = new System.Collections.Generic.List<Renderer>(64);

        // forceRenderingOff no pisa el 'enabled' que manejan el soldado, el vehiculo o el vestuario.
        public void Ocultar(bool oculta)
        {
            Oculta = oculta;
            if (Raiz == null) return;
            Raiz.GetComponentsInChildren(true, dibujos);   // sub06: lista reusada (era un arreglo nuevo por entidad cada 0,3 s)
            foreach (var r in dibujos) r.forceRenderingOff = oculta || EsRombo(r);
        }
    }

    public enum Orden { Quieto, Mover, AtacarMover, Patrullar, Mantener, Atacar, Recolectar, Construir }

    public sealed class RtsUnidad : RtsEntidad
    {
        public TipoDeUnidad Tipo;
        public Soldier Soldado;
        public Vehicle Vehiculo;
        public VehicleBrain CerebroDeVehiculo;
        public readonly List<Soldier> Tripulacion = new List<Soldier>(2);

        public Orden Orden = Orden.Quieto;
        public Vector3 Destino, Origen;          // Origen: el otro extremo de la patrulla
        public RtsEntidad Objetivo;
        public RtsYacimiento Veta;
        public RtsEdificio Obra;
        public int Carga;
        public TipoDeRecurso TipoDeCarga;
        public float Reloj, RelojDeDisparo, RelojDeReorden, SegundosCaida;
        public int PatrullasCumplidas;
        public bool Adentro;                     // metida en un vehiculo o edificio (Guarniciones): no cuenta como viva

        protected override bool ConRombo => Vehiculo != null;
        public FichaDeUnidad Ficha => RtsCatalogo.De(Tipo);
        public override string Nombre => Ficha.Nombre;
        public override bool Viva => !Adentro && (Vehiculo != null ? !Vehiculo.IsDestroyed : base.Viva);
    }

    public struct EnCola { public bool EsMejora; public TipoDeUnidad Unidad; public Mejora Mejora; public float Resta, Total; }

    public sealed class RtsEdificio : RtsEntidad
    {
        public TipoDeEdificio Tipo;
        public int Numero;                       // el mismo en todas las maquinas
        public float Avance;                     // 0..1 de la obra
        public Transform Modelo, Cabezal;
        public Vector3 Reunion;
        public readonly List<EnCola> Cola = new List<EnCola>();
        public float RelojDeDisparo, UltimoGolpe = -99f;
        public int VidaVista;

        public bool Listo => Avance >= 1f;
        public FichaDeEdificio Ficha => RtsCatalogo.De(Tipo);
        public override string Nombre => Ficha.Nombre;
    }

    public sealed class RtsYacimiento
    {
        public TipoDeRecurso Tipo;
        public int Cantidad;
        public Vector3 Posicion;
        public GameObject Objeto;
        public bool Agotado => Cantidad <= 0;
    }
}
