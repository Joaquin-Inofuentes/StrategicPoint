// VFXFinal · WP-13 · contrato v2-SP
using System.Collections.Generic;
using global::SP.Presentation;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Lo que el adaptador de destruibles le pasa a la sonda de fuego (anexo D SP, 4: "los objetos cercanos a
    /// explosiones recientes"):
    /// <list type="bullet">
    /// <item>Barriles golpeados: un <c>ObstacleMarker</c> explosivo se enciende en su primer golpe
    /// (<c>Presentation/ObstacleMarker.cs:170</c>, <c>Encender</c> en <c>:373</c>) y estalla <c>demoraExplosion</c>
    /// después (<c>Estallar</c>, <c>:388</c>, que apaga <c>EstaEncendido</c> antes de derrumbarlo). La sonda sigue su
    /// <c>EstaEncendido</c> (<c>:32</c>) sólo mientras está en esta lista.</item>
    /// <item>Vegetación derrumbada por una explosión: el contagio del juego (<c>ContagiarAVegetacionVecina</c>, cuenta
    /// <c>ContagiosVegetales</c>, <c>:274</c>) tira árboles y arbustos vecinos con <c>Demoler</c>; la sonda arma con
    /// ellos un fuego de área y sus contagios.</item>
    /// </list>
    /// Sin estáticos; vive en el contexto del ámbito.
    /// </summary>
    public sealed class SpFireWatch
    {
        private readonly List<SpFireBarrel> _barrels = new List<SpFireBarrel>(8);
        private readonly List<ObstacleMarker> _vegetation = new List<ObstacleMarker>(8);
        private readonly HashSet<ObstacleMarker> _burned = new HashSet<ObstacleMarker>();

        /// <summary>Barriles sin explosivo que pueden arder a la vez (G4, PED-G3-14).</summary>
        public const int MaxVisualBarrels = 6;

        /// <summary>Barriles encendidos (o por encenderse) que se siguen.</summary>
        public int BarrelCount => _barrels.Count;

        /// <summary>Vegetación caída por explosión, pendiente de pasar a la sonda.</summary>
        public int VegetationCount => _vegetation.Count;

        public SpFireBarrel BarrelAt(int index) => _barrels[index];

        public ObstacleMarker VegetationAt(int index) => _vegetation[index];

        /// <summary>Empieza a seguir un barril golpeado (una vez).</summary>
        public void WatchBarrel(ObstacleMarker marker, float now)
        {
            if (marker != null && marker.EsExplosivo && IndexOf(marker) < 0)
            {
                _barrels.Add(new SpFireBarrel(marker, now));
            }
        }

        public void ForgetBarrelAt(int index) => _barrels.RemoveAt(index);

        /// <summary>Prende a la vista un barril que el juego no hace estallar (una sola vez cada uno).</summary>
        public void WatchVisualBarrel(ObstacleMarker marker, float now)
        {
            if (!SpVisualFuel.IsInertBarrel(marker) || _burned.Contains(marker) || IndexOf(marker) >= 0)
            {
                return;
            }

            int visual = 0;
            for (int i = 0; i < _barrels.Count; i++)
            {
                visual += _barrels[i].Visual ? 1 : 0;
            }

            if (visual < MaxVisualBarrels)
            {
                _burned.Add(marker);
                _barrels.Add(new SpFireBarrel(marker, now, true));
            }
        }

        /// <summary>true si esa planta ya ardió; la anota si no.</summary>
        public bool MarkBurned(ObstacleMarker marker) => !_burned.Add(marker);

        public bool HasBurned(ObstacleMarker marker) => _burned.Contains(marker);

        /// <summary>
        /// true si el derrumbe de este barril es su estallido: lo seguíamos (lo golpearon y se encendió) y ya no está
        /// encendido (<c>Estallar</c> lo apaga antes de <c>ExplodeAt</c> y del derrumbe). Si se derrumba encendido (a
        /// balazos o demolido), no estalla: el juego descarta el estallido de un barril ya derrumbado (<c>:391</c>).
        /// </summary>
        public bool IsBarrelBlast(ObstacleMarker marker)
        {
            return marker != null && marker.EsExplosivo && !marker.EstaEncendido && IndexOf(marker) >= 0;
        }

        /// <summary>Anota vegetación derrumbada en plena explosión (árbol o arbusto del terreno).</summary>
        public void NoteVegetation(ObstacleMarker marker)
        {
            if (marker != null && !_vegetation.Contains(marker) && IsVegetation(marker))
            {
                _vegetation.Add(marker);
            }
        }

        public void ClearVegetation() => _vegetation.Clear();

        public void Clear()
        {
            _barrels.Clear();
            _vegetation.Clear();
            _burned.Clear();
        }

        private int IndexOf(ObstacleMarker marker)
        {
            for (int i = 0; i < _barrels.Count; i++)
            {
                if (ReferenceEquals(_barrels[i].Marker, marker))
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool IsVegetation(ObstacleMarker marker)
        {
            return SpVisualFuel.IsVegetation(marker);
        }
    }
}
