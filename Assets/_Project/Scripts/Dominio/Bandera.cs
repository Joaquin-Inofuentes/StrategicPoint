using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Vehicles;

namespace SP.Dominio
{
    // DOMINIO (7.H): bandera capturable en la escena. Solo mide presencia y muestra su estado: las reglas viven en Marcador.
    public class Bandera : MonoBehaviour
    {
        public const float AlturaDeCaptura = 4f;

        public int id;
        public float radio = ReglasDeDominio.RadioDeCaptura;
        public Renderer zocalo;     // disco del pie: toma el color del dueno (lo pone el plano)

        public EstadoDeBandera Estado { get; private set; }
        public char Letra => ReglasDeDominio.Letra(id);
        public Vector3 Posicion => transform.position;
        public TeamId? Dueno => Estado != null ? Estado.Dueno : null;
        public float Progreso01 => Estado != null ? Estado.Progreso / ReglasDeDominio.ProgresoMaximo : 0f;

        bool izada;
        TeamId? duenoMostrado, aspiranteMostrado;
        float progresoMostrado = -1f;
        static MaterialPropertyBlock bloque;

        public void Enlazar(EstadoDeBandera estado)
        {
            Estado = estado;
            izada = false;
            progresoMostrado = -1f;
        }

        public bool Contiene(Vector3 p)
        {
            var d = p - transform.position;
            return Mathf.Abs(d.y) <= AlturaDeCaptura && d.x * d.x + d.z * d.z <= radio * radio;
        }

        // Soldado vivo a pie = 1, vehiculo tripulado = 2. Los montados cuentan solo por su vehiculo.
        public void Medir(out int jugador, out int enemigo)
        {
            jugador = 0; enemigo = 0;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Role == RoleType.Civilian || s.Encarcelado || !s.gameObject.activeInHierarchy || s.Health == null || !s.Health.IsAlive) continue;
                if (s.Brain != null && s.Brain.MontadoEnVehiculo) continue;
                if (!Contiene(s.transform.position)) continue;
                if (s.Team == TeamId.Player) jugador += ReglasDeDominio.PresenciaSoldado;
                else enemigo += ReglasDeDominio.PresenciaSoldado;
            }
            var vehiculos = Vehicle.Todos;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                var v = vehiculos[i];
                if (v == null || v.IsDestroyed || !Contiene(v.transform.position)) continue;
                var tripulante = TripulanteVivo(v);
                if (tripulante == null) continue;
                if (tripulante.Team == TeamId.Player) jugador += ReglasDeDominio.PresenciaVehiculo;
                else enemigo += ReglasDeDominio.PresenciaVehiculo;
            }
        }

        static Soldier TripulanteVivo(Vehicle v)
        {
            foreach (var rol in v.AllSeatRoles)
            {
                var s = v.SoldierInSeat(rol);
                if (s != null && s.Health != null && s.Health.IsAlive) return s;
            }
            return null;
        }

        // CB-34 (tela, anillo y columna de luz) mas el zocalo, que se ve aunque los efectos esten apagados.
        public void Mostrar()
        {
            if (Estado == null || radio <= 0f) return;   // radio 0: puesto sin captura (bandera transportable), no se dibuja
            float progreso = Progreso01;
            if (!izada && Application.isPlaying) { CB34_Bandera.Crear(transform, id); izada = true; progresoMostrado = -1f; }
            if (Estado.Dueno == duenoMostrado && Estado.Aspirante == aspiranteMostrado && Mathf.Abs(progreso - progresoMostrado) < 0.02f) return;
            duenoMostrado = Estado.Dueno; aspiranteMostrado = Estado.Aspirante; progresoMostrado = progreso;
            CB34_Bandera.Estado(id, Estado.Dueno, progreso);
            Pintar(ColorDe(Estado.Dueno));
        }

        // Lenguaje de luz (D2): cian aliado, rojo enemigo, ambar objetivo sin dueno.
        public static Color ColorDe(TeamId? bando) => bando == null ? new Color(1f, 0.7f, 0.1f)
            : bando == TeamId.Player ? new Color(0.15f, 0.75f, 0.85f) : new Color(0.85f, 0.14f, 0.1f);

        void Pintar(Color c)
        {
            if (zocalo == null) return;
            if (bloque == null) bloque = new MaterialPropertyBlock();
            zocalo.GetPropertyBlock(bloque);
            bloque.SetColor("_BaseColor", c);
            bloque.SetColor("_Color", c);
            zocalo.SetPropertyBlock(bloque);
        }
    }
}
