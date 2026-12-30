using SP.Moba;
using UnityEngine;

namespace SP.Bestiario
{
    // Los campamentos neutrales del MOBA con tipos del bestiario (interfaz SP.Moba.NeutralesMoba). Va con el mismo interruptor que los demas
    // modos de soldados, apagado de fabrica: con el apagado devuelve null y salen los chatarreros de siempre. Alli la simulacion es la del
    // MOBA: el tipo aporta nombre, cuerpo y numeros (segun su tamaño y ataque), no sus rasgos.
    public static class NeutralesDelMoba
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Registrar()
        {
            SP.Moba.NeutralesMoba.Proveedor = Elegir;
            VistaMoba.CuerpoDeNeutral = Cuerpo;
        }

        // Determinista: depende solo del puesto y de cuantas veces aparecio.
        public static NeutralMoba Elegir(int puesto, int aparicion)
        {
            if (!NeutralesDeBestiario.Activo) return null;
            var todos = CatalogoDeEnemigos.Todos;
            int i = ((puesto * 53 + aparicion * 17) % todos.Count + todos.Count) % todos.Count;
            while (!BestiarioEnCampana.Sirve(todos[i])) i = (i + 1) % todos.Count;
            var f = todos[i];
            bool grande = f.Silueta == Silueta.Jorobado || f.Silueta == Silueta.Bola;
            float alcance = InfectadoDeBestiario.Ataques[(int)f.Ataque].Alcance;
            return new NeutralMoba
            {
                Id = f.Id, Nombre = f.Nombre, Cantidad = grande ? 1 : 2,
                Vida = grande ? 900f : 450f, Dano = grande ? 38f : 20f, Alcance = alcance > 3f ? 6f : 2f, Velocidad = 4f, Radio = grande ? 1.2f : 0.8f,
                Oro = grande ? 90f : 45f, Experiencia = grande ? 150 : 75
            };
        }

        static bool Cuerpo(Transform nodo, NeutralMoba n)
        {
            foreach (var f in CatalogoDeEnemigos.Todos)
                if (f.Id == n.Id) { CuerpoDeBestiario.Armar(f, nodo); return true; }
            return false;
        }
    }
}
