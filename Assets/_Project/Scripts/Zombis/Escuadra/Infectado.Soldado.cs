using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Tropa;

namespace SP.Zombis
{
    // Con la escuadra de campana, cada infectado lleva adentro un soldado rival que solo presta el blanco: vida, bando y volumen. Asi las balas, las
    // granadas, el cuchillo, la mira de tus companeros, el minimapa y los conteos lo tratan como a cualquier enemigo. La conducta es la de siempre.
    public partial class Infectado
    {
        public static bool ComoSoldados;      // lo prende SalNegraDirector mientras dura el capitulo

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarModo() => ComoSoldados = false;

        public Soldier Anfitrion { get; private set; }

        void Encarnar(string nombre)
        {
            var forma = GetComponent<CapsuleCollider>();
            Anfitrion = FabricaDeSoldados.Anfitrion(transform, SP.Horda.EnemigoInfectado.Prefijo + "_" + nombre, TeamId.Enemy, VidaInicial, forma);
            forma.enabled = false;
            Salud = Anfitrion.Health;
            Salud.FiltroDeDano = (dano, atacante, cabeza) =>
            {
                Alerta = true;
                var quien = ActorRegistry.FindById(atacante);
                return Mitigar(dano, quien != null ? quien.transform.position : transform.position + transform.forward);
            };
            // Un tiro en la cabeza tumba al infectado comun; a los especiales les duele el doble, como con las armas viejas.
            if (VidaInicial > VidaMaxima) Salud.CapasDeCabeza = int.MaxValue;
            if (cuerpo != null) KitDeEnemigo.UsarCabeza(Anfitrion, cuerpo.Cabeza);
            ActorRegistry.Unregister(Anfitrion);   // nace guardado: entra al registro cuando aparece
        }

        // El infectado de Sal Negra que lleva a este soldado (null: es un enemigo comun).
        public static Infectado De(Soldier s) => s != null && s.Weapon == null && s.transform.parent != null && s.transform.parent.TryGetComponent<Infectado>(out var i) ? i : null;

        protected void Solido(bool si)
        {
            if (Anfitrion != null) Anfitrion.GetComponent<Collider>().enabled = si;
            else GetComponent<Collider>().enabled = si;
        }

        void Alistar(bool si)
        {
            if (Anfitrion == null) return;
            if (si) ActorRegistry.Register(Anfitrion); else ActorRegistry.Unregister(Anfitrion);
        }
    }
}
