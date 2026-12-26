// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Player;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Quién es "el jugador" en StrategicPoint: el soldado que maneja el conductor activo
    /// (<c>PlayerInputDriver.Activo</c>, <c>Player/PlayerInputDriver.Registro.cs:9</c>; <c>Brain</c>, <c>:33</c> de
    /// <c>PlayerInputDriver.cs</c>; <c>PlayerBrain.Current</c>, <c>Player/PlayerBrain.cs:26</c>), el mismo camino que usan
    /// <c>RachaDeBajas</c> y <c>Projectile</c>. Y qué clase de entidad es cada soldado. Sin estado.
    /// </summary>
    public static class SpPlayerLookup
    {
        /// <summary>El soldado del jugador, o null.</summary>
        public static Soldier Possessed()
        {
            PlayerInputDriver driver = PlayerInputDriver.Activo;
            return driver != null && driver.Brain != null ? driver.Brain.Current : null;
        }

        /// <summary>Jugador, enemigo o aliado (bando del juego: <c>Combat/TeamId.cs</c>).</summary>
        public static EntityKind KindOf(Soldier soldier, Soldier player)
        {
            if (soldier == null)
            {
                return EntityKind.Unknown;
            }

            if (soldier == player)
            {
                return EntityKind.Player;
            }

            return soldier.Team == TeamId.Enemy ? EntityKind.Enemy : EntityKind.Ally;
        }
    }
}
