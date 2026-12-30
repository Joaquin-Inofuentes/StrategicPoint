using System.Collections.Generic;
using UnityEngine;

namespace SP.Moba
{
    public enum FaseDeTren { Espera, Aviso, Paso }

    // Lo propio de este modo: el tren que parte el mapa con horario, el convoy que se disputa en las vias, los bultos que
    // cortan el paso y el relevo entre heroes del mismo equipo.
    public sealed partial class SimMoba
    {
        public const float PrimerTren = 40f, EntreTrenes = 45f, AvisoDeTren = 4f, VelocidadDeTren = 45f, LargoDeTren = 46f;
        public const float PrimerConvoy = 100f, EntreConvoyes = 140f, SegundosDeEscolta = 14f, RadioDeEscolta = 9f, EsperaDeRelevo = 8f;

        public FaseDeTren Tren { get; private set; }
        public float TrenCabeza { get; private set; }      // metros recorridos desde la punta de entrada
        public int TrenSentido { get; private set; } = 1;  // 1: entra por arriba a la izquierda; -1: por abajo a la derecha
        public float ProximoTren { get; private set; } = PrimerTren;
        public int Arrollados { get; private set; }
        public int Pasadas { get; private set; }
        public float AvisadoEn { get; private set; } = -99f;
        public bool TrenCerca => Tren != FaseDeTren.Espera;

        public bool ConvoyActivo { get; private set; }
        public float ConvoyAvance { get; private set; }    // -1 en el muelle de Aurora, 1 en el de Ceniza
        public float ProximoConvoy { get; private set; } = PrimerConvoy;
        public readonly int[] Convoyes = new int[2];
        readonly bool[] refuerzos = new bool[2];
        public Vector2 ConvoyPos => Vector2.Lerp(MapaMoba.Muelles[0], MapaMoba.Muelles[1], (ConvoyAvance + 1f) * 0.5f);

        public readonly List<Obstaculo> Obstaculos = new List<Obstaculo>(32);
        public readonly float[] Revelado = new float[2];
        public float ProximoRelevo { get; private set; }
        readonly HashSet<Unidad> yaArrollados = new HashSet<Unidad>();

        public const string AvisoPublico = "tren";   // las senales del tren se ven aunque no haya nadie cerca

        void Cruce(float dt) { PasoDeTren(dt); PasoDeConvoy(dt); }

        public bool AdelantarTren()
        {
            if (Tren != FaseDeTren.Espera) return false;
            ProximoTren = Tiempo;
            return true;
        }

        void PasoDeTren(float dt)
        {
            switch (Tren)
            {
                case FaseDeTren.Espera:
                    if (Tiempo < ProximoTren) return;
                    Tren = FaseDeTren.Aviso; AvisadoEn = Tiempo; ProximoTren = Tiempo + AvisoDeTren;
                    Anunciar("Viene el tren", Bando.Neutral);
                    for (int c = 0; c < MapaMoba.Carriles; c++) Emitir(TipoDeEvento.Aviso, MapaMoba.Cruce(c), new Color(1f, 0.2f, 0.1f), 4f, texto: AvisoPublico);
                    return;
                case FaseDeTren.Aviso:
                    if (Tiempo < ProximoTren) return;
                    Tren = FaseDeTren.Paso; TrenCabeza = 0f; yaArrollados.Clear(); Pasadas++;
                    Descargar();
                    return;
            }
            TrenCabeza += VelocidadDeTren * dt;
            float largoDeVia = MapaMoba.LargoDeVia;
            for (int i = Unidades.Count - 1; i >= 0; i--)
            {
                var u = Unidades[i];
                if (!u.Viva || u.EsEstructura || yaArrollados.Contains(u) || MapaMoba.DistanciaAVia(u.Pos) > MapaMoba.MedioAnchoDeVia + u.Radio * 0.5f) continue;
                float s = MapaMoba.EnLaVia(u.Pos);
                if (TrenSentido < 0) s = largoDeVia - s;
                if (s > TrenCabeza || s < TrenCabeza - LargoDeTren) continue;
                yaArrollados.Add(u);
                Arrollados++;
                Emitir(TipoDeEvento.Golpe, u.Pos, new Color(1f, 0.8f, 0.3f), 2f, u.Pos);
                u.Pos = MapaMoba.Sacar(u.Pos + MapaMoba.FueraDeLaVia(u.Pos) * (MapaMoba.MedioAnchoDeVia + u.Radio - MapaMoba.DistanciaAVia(u.Pos)), u.Radio);
                if (u is UnidadHeroe h)
                {
                    h.UltimoDano = Tiempo; h.Regresando = 0f; h.Camino = null;
                    h.Vida -= h.VidaMax * 0.45f; h.Aturdido = Mathf.Max(h.Aturdido, 1f);
                    if (h.Vida <= 0f) Matar(h, null);
                }
                else Matar(u, null);
            }
            if (TrenCabeza - LargoDeTren > largoDeVia) { Tren = FaseDeTren.Espera; TrenSentido = -TrenSentido; ProximoTren = Tiempo + EntreTrenes - AvisoDeTren; }
        }

        // El convoy entregado: el tren siguiente baja refuerzos de ese bando en los dos cruces, ya del lado rival.
        void Descargar()
        {
            float crece = 1f + Tiempo / 60f * 0.055f;
            for (int b = 0; b < 2; b++)
            {
                if (!refuerzos[b]) continue;
                refuerzos[b] = false;
                var bando = (Bando)b;
                for (int c = 0; c < MapaMoba.Carriles; c++)
                {
                    var ruta = MapaMoba.Ruta(c, bando);
                    Vector2 cruce = MapaMoba.Cruce(c), lado = MapaMoba.FueraDeLaVia(MapaMoba.Bases[1 - b]);
                    int punto = 1;
                    float avanzado = MapaMoba.Avance(c, bando, cruce + lado * 6f);
                    while (punto < ruta.Length - 1 && MapaMoba.Avance(c, bando, ruta[punto]) <= avanzado) punto++;
                    for (int i = 0; i < 4; i++) NuevaTropa(bando, c, i < 3 ? 0 : 2, cruce + lado * (6f + i), ruta, punto, crece);
                }
                Anunciar(Frase("El tren descargo refuerzos de ", DatosMoba.NombresDeBando[b]), bando);
            }
        }

        void PasoDeConvoy(float dt)
        {
            if (!ConvoyActivo)
            {
                if (Tiempo < ProximoConvoy) return;
                ConvoyActivo = true; ConvoyAvance = 0f;
                Anunciar("Llego un convoy al cruce", Bando.Neutral);
                return;
            }
            int a = 0, c = 0;
            Vector2 p = ConvoyPos;
            foreach (var h in Heroes)
                if (h.Viva && (h.Pos - p).sqrMagnitude < RadioDeEscolta * RadioDeEscolta) { if (h.Bando == Bando.Aurora) a++; else c++; }
            if (a == c) return;
            ConvoyAvance += (a > c ? -1f : 1f) * dt / SegundosDeEscolta;
            if (Mathf.Abs(ConvoyAvance) < 1f) return;
            var bando = ConvoyAvance < 0f ? Bando.Aurora : Bando.Ceniza;
            ConvoyActivo = false; ProximoConvoy = Tiempo + EntreConvoyes;
            Convoyes[(int)bando]++; refuerzos[(int)bando] = true;
            foreach (var h in Heroes) if (h.Bando == bando) { Cobrar(h, 150f); Experiencia(h, 180); }
            Anunciar(Frase(DatosMoba.NombresDeBando[(int)bando], " se llevo el convoy"), bando);
        }

        // Los bultos, barreras y cercos corren hacia afuera a los que no son del bando que los puso.
        void Cortar()
        {
            for (int i = Obstaculos.Count - 1; i >= 0; i--)
            {
                var o = Obstaculos[i];
                if (Tiempo >= o.Vence) { Obstaculos.RemoveAt(i); obstaculosLibres.Push(o); continue; }
                foreach (var u in Unidades)
                {
                    if (!u.Viva || u.EsEstructura || u.Bando == o.Bando) continue;
                    Vector2 d = u.Pos - o.Pos;
                    float min = o.Radio + u.Radio, d2 = d.sqrMagnitude;
                    if (d2 >= min * min) continue;
                    float l = Mathf.Sqrt(d2);
                    u.Pos = MapaMoba.Sacar(o.Pos + (l < 0.01f ? Vector2.right : d / l) * min, u.Radio);
                }
            }
        }

        // Los bots en facil no miran las senales.
        bool CuidaLaVia(Unidad u) => u.Tipo == TipoDeUnidad.Tropa || u.Tipo == TipoDeUnidad.Monstruo
            || (u is UnidadHeroe h && h.Bot.Activo && Dificultades[(int)h.Bando] != Dificultad.Facil);

        // ------------------------------------------------------------ relevo
        public bool PuedeRelevar(UnidadHeroe de, UnidadHeroe a)
            => de != null && a != null && a != de && a.Viva && a.Bando == de.Bando && Tiempo >= ProximoRelevo && !Ganador.HasValue;

        // La persona pasa a manejar a otro heroe de su equipo. Vida, nivel, enfriamientos y objetos quedan como estaban;
        // el que deja sigue solo con su planificador.
        public bool Relevar(UnidadHeroe de, UnidadHeroe a)
        {
            if (!PuedeRelevar(de, a) || !a.Bot.Activo) return false;   // en red, al otro lo puede manejar una persona
            de.ElijeSusRangos = false;
            de.Bot.Tomar();
            RepartirPuntos(de);
            a.Bot.Activo = false; a.ElijeSusRangos = true; a.Orden = Orden.Nada; a.Camino = null; a.Objetivo = null;
            ProximoRelevo = Tiempo + EsperaDeRelevo;
            Relevos++;
            return true;
        }
    }
}
