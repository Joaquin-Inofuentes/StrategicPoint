using System.Linq;
using UnityEngine;
using SP.Core;

namespace SP.UI.Modos
{
    // Lista unica de modos de la pantalla de seleccion: que boton o metodo abre cada uno y si ya se probo o se completo.
    public sealed class Modo
    {
        public string Id, Nombre, Descripcion;
        public string Boton;       // boton original del menu principal que se recoge y se "toca" (null = lo abre un metodo)
        public string[] Escenas;   // escenas que abre, para las pruebas
        public Color Color;
    }

    public static class CatalogoDeModos
    {
        public const string PrefAbierto = "sp_modo_abierto_", PrefGanado = "sp_modo_ganado_";

        static Modo[] todos;
        public static Modo[] Todos => todos ?? (todos = Armar());

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => todos = null;

        static Modo[] Armar()
        {
            Modo M(string id, string nombre, string descripcion, string boton, Color color, params string[] escenas)
                => new Modo { Id = id, Nombre = nombre, Descripcion = descripcion, Boton = boton, Color = color, Escenas = escenas };
            var zombis = Enumerable.Range(1, SP.Zombis.ModoZombi.CantidadDeCapitulos).Select(SP.Zombis.ModoZombi.Escena).ToArray();
            var olas = SP.Zombis.Olas.MenuDeOlas.Arenas.Select(SP.Zombis.Olas.MenuDeOlas.Escena).ToArray();
            return new[]
            {
                M("campana", "CAMPANA", "Cumpli las misiones de tu escuadra, nivel por nivel.", null, new Color(0.25f, 0.45f, 0.28f),
                    "SC_Tutorial", "SC_Gameplay", "SC_Operacion", "SC_Nivel3", "SC_Nivel4", "SC_Nivel5"),
                M("libreta", "LA LIBRETA", "Cinco actos y 45 misiones inspiradas en guerras reales.", null, new Color(0.40f, 0.31f, 0.17f), SP.Campana.Libreta.Mapas),
                M("zombis", "ZOMBIS", "Sobrevivi la noche capitulo a capitulo o aguanta las olas.", "ZombiButton", new Color(0.46f, 0.2f, 0.17f), zombis.Concat(olas).ToArray()),
                M("cooperativo", "COOPERATIVO", "Arma una sala y juga la campana zombi con otros.", null, new Color(0.45f, 0.28f, 0.2f), zombis[0]),
                M("bandera", "CAPTURA LA BANDERA", "Roba su bandera y traela a tu base.", null, new Color(0.5f, 0.38f, 0.14f), SP.Estandarte.AjustesDeBandera.Escenas),
                M("puestos", "CAPTURA DE PUESTOS", "Toma puestos, suma puntos y compra refuerzos.", null, new Color(0.42f, 0.28f, 0.47f), "SC_Dominio", "SC_DominioBruma"),
                M("moba", "CRUCE DE VIAS", "Elegi un heroe y derriba las torres rivales.", "MobaButton", new Color(0.3f, 0.21f, 0.47f), SP.Moba.JuegoMoba.Escena),
                M("rts", "ESTRATEGIA RTS", "Construi la base, junta recursos y destrui al rival.", "RtsButton", new Color(0.14f, 0.32f, 0.28f), SP.Rts.RtsDirector.Escena),
                M("vehiculos", "EN VEHICULO", "Maneja la moto o dispara desde la lancha y el helicoptero.", "SecuenciasButton", new Color(0.17f, 0.29f, 0.39f), SP.Secuencias.Catalogo.Escenas),
                M("catastrofes", "CATASTROFES", "Escapa de trenes, tornados y huracanes.", "AmbienteButton", new Color(0.13f, 0.3f, 0.37f),
                    SP.Ambiente.NivelAmbiente.EscenaDeVias, SP.Ambiente.NivelAmbiente.EscenaDeTemporal),
                M("historia", "DIARIO DE HISTORIA", "Relee los capitulos y conoce a los personajes.", "DiarioButton", new Color(0.33f, 0.27f, 0.13f)),
                M("bestiario", "BESTIARIO", "Mira los enemigos y sus trucos antes de enfrentarlos.", null, new Color(0.24f, 0.28f, 0.36f), SP.Bestiario.DesfileDeBestiario.Escena),
                M("galerias", "GALERIAS", "Recorre y proba efectos, piezas, zombis y animales.", null, new Color(0.34f, 0.24f, 0.42f), SP.Galerias.VisorDeGaleria.Escena),
            };
        }

        public static bool Nuevo(string id) => PlayerPrefs.GetInt(PrefAbierto + id, 0) == 0 && !Completado(id);
        public static void MarcarAbierto(string id) { PlayerPrefs.SetInt(PrefAbierto + id, 1); PlayerPrefs.Save(); }
        public static void MarcarGanado(string id) { PlayerPrefs.SetInt(PrefGanado + id, 1); PlayerPrefs.Save(); }

        // Los modos sin progreso propio guardado (MOBA, RTS, catastrofes) usan la marca que dejan sus pantallas de fin.
        public static bool Completado(string id)
        {
            switch (id)
            {
                case "campana": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdNivel5);
                case "libreta": return SP.Campana.MisionActiva.Hecha(SP.Campana.Libreta.Por(SP.Campana.Libreta.Misiones.Count - 1));
                case "zombis": return SP.Zombis.ModoZombi.CapituloCompletado(SP.Zombis.ModoZombi.CantidadDeCapitulos);
                case "bandera": return ProgresoDeNiveles.EstaCompleto(SP.Estandarte.AjustesDeBandera.IdDeProgreso);
                case "puestos": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdDominio) || ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdBruma);
                case "vehiculos": return Enumerable.Range(0, SP.Secuencias.Catalogo.Escenas.Length).All(SP.Secuencias.Catalogo.Completada);
                default: return PlayerPrefs.GetInt(PrefGanado + id, 0) != 0;
            }
        }
    }
}
