using UnityEngine;

namespace SP.Enemigos
{
    // Esqueleto comun del ZAPADOR y el OFICIAL: cadera, torso, cabeza, dos piernas de dos huesos y dos brazos. Cada enemigo cuelga sus piezas
    // de estos nodos. Origen del modelo en los pies, frente +Z; angulos sobre X positivos = hacia atras.
    public sealed class CuerpoBipedo
    {
        public const float AlturaDeCadera = 0.9f, Muslo = 0.44f, Pierna = 0.44f, LargoBrazo = 0.3f, LargoAntebrazo = 0.28f, Zancada = 0.45f;

        public Transform Raiz, Cadera, Torso, Cabeza;
        public readonly PataDeDosHuesos[] Patas = new PataDeDosHuesos[2];     // 0 izquierda, 1 derecha
        public readonly PataDeDosHuesos[] Brazos = new PataDeDosHuesos[2];

        Vector3 posicionPrevia;
        bool conPosicion;
        public float Fase { get; private set; }
        public float Marcha { get; private set; }   // 0 = quieto, 1 = caminando

        public CuerpoBipedo(Transform modelo, Material pierna, Material bota, Material manga, Material guante, float grosor)
        {
            Raiz = modelo;
            Cadera = KitDeEnemigo.Nodo(modelo, "Cadera", new Vector3(0f, AlturaDeCadera, 0f));
            Torso = KitDeEnemigo.Nodo(Cadera, "Torso", Vector3.zero);
            Cabeza = KitDeEnemigo.Nodo(Torso, "Cabeza", new Vector3(0f, 0.68f, 0f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var p = Patas[i] = new PataDeDosHuesos(Cadera, i == 0 ? "PiernaI" : "PiernaD", new Vector3(0.13f * lado, 0f, 0f), Muslo, Pierna);
                KitDeEnemigo.Pieza(p.Cadera, "Muslo", MallaProcedural.Caja(new Vector3(grosor, Muslo, grosor), 0.03f), pierna, new Vector3(0f, -Muslo * 0.5f, 0f));
                KitDeEnemigo.Pieza(p.Rodilla, "Canilla", MallaProcedural.Caja(new Vector3(grosor * 0.85f, Pierna, grosor * 0.85f), 0.03f), pierna, new Vector3(0f, -Pierna * 0.5f, 0f));
                KitDeEnemigo.Pieza(p.Pie, "Bota", MallaProcedural.Caja(new Vector3(grosor * 0.95f, 0.1f, 0.27f), 0.025f), bota, new Vector3(0f, 0.03f, 0.05f));
                var b = Brazos[i] = new PataDeDosHuesos(Torso, i == 0 ? "BrazoI" : "BrazoD", new Vector3((grosor + 0.16f) * lado, 0.55f, 0f), LargoBrazo, LargoAntebrazo);
                KitDeEnemigo.Pieza(b.Cadera, "Hombro", MallaProcedural.Caja(new Vector3(grosor * 0.75f, LargoBrazo, grosor * 0.75f), 0.025f), manga, new Vector3(0f, -LargoBrazo * 0.5f, 0f));
                KitDeEnemigo.Pieza(b.Rodilla, "Antebrazo", MallaProcedural.Caja(new Vector3(grosor * 0.65f, LargoAntebrazo, grosor * 0.65f), 0.02f), manga, new Vector3(0f, -LargoAntebrazo * 0.5f, 0f));
                KitDeEnemigo.Pieza(b.Pie, "Mano", MallaProcedural.Caja(new Vector3(0.09f, 0.1f, 0.09f), 0.02f), guante, Vector3.zero);
            }
        }

        // Piernas y altura de la cadera segun lo caminado; 'agachado' 0..1 baja la cadera doblando las rodillas.
        public void Caminar(Vector3 posicion, float agachado, float reloj, float dt)
        {
            float metros = 0f;
            if (conPosicion) { var d = posicion - posicionPrevia; d.y = 0f; metros = Mathf.Min(d.magnitude, 1f); }
            posicionPrevia = posicion; conPosicion = true;
            Fase = Mathf.Repeat(Fase + AnimacionProcedural.AvanceDeZancada(metros, Zancada), 1f);
            Marcha = Mathf.MoveTowards(Marcha, metros > 0.2f * dt ? 1f : 0f, 5f * dt);

            float respiro = Mathf.Sin(reloj * 2.2f) * 0.012f * (1f - Marcha);
            float alto = AlturaDeCadera - agachado * 0.36f + respiro - Mathf.Abs(Mathf.Sin(Fase * Mathf.PI * 2f)) * 0.04f * Marcha;
            Cadera.localPosition = new Vector3(0f, alto, 0f);
            for (int i = 0; i < 2; i++)
            {
                var paso = AnimacionProcedural.Paso(Fase + i * 0.5f, Zancada, 0.16f);
                float abierto = (i == 0 ? 0.14f : -0.12f) * agachado;   // agachado: un pie adelante
                Patas[i].Apoyar(paso.x * Marcha + abierto, -(alto - 0.05f) + paso.y * Marcha);
            }
        }

        // Balanceo natural de los brazos (opuesto a la pierna); despues cada enemigo pisa el que use.
        public void BalancearBrazos(float reloj)
        {
            for (int i = 0; i < 2; i++)
            {
                float s = Mathf.Sin((Fase + i * 0.5f) * Mathf.PI * 2f) * 30f * Marcha + Mathf.Sin(reloj * 1.7f + i * 2f) * 2.5f;
                Brazos[i].Pose(s, -18f);
            }
        }
    }
}
