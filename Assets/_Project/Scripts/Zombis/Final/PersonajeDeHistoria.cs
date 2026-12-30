using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis
{
    // Personaje que solo actua en las cinematicas (Vera, Lanz): camina, saluda y habla con el brazo.
    public sealed class PersonajeDeHistoria
    {
        public readonly Transform Raiz;
        readonly CuerpoBipedo cuerpo;
        float reloj;

        public PersonajeDeHistoria(Transform padre, string nombre, Color ropaDe, bool saco, Color pelo)
        {
            Raiz = KitDeEnemigo.Nodo(padre, nombre, Vector3.zero);
            var ropa = KitDeEnemigo.Material("historia_" + nombre, ropaDe, 0.25f);
            var pantalon = KitDeEnemigo.Material("sobreviviente_pantalon", new Color(0.18f, 0.18f, 0.22f), 0.1f);
            var piel = KitDeEnemigo.Material("sobreviviente_piel", new Color(0.72f, 0.52f, 0.38f), 0.2f);
            var cabello = KitDeEnemigo.Material("historia_pelo_" + nombre, pelo, 0.2f);
            cuerpo = new CuerpoBipedo(Raiz, pantalon, KitDeEnemigo.Caucho, ropa, piel, 0.13f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, 0.38f, ropa, piel);
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Pelo", MallaProcedural.Capsula(0.135f, 0.2f, 10, 3), cabello, new Vector3(0f, 0.12f, -0.025f));
            SP.Tropa.PielDeSoldado.Vestir(SP.Tropa.NodosDePose.De(cuerpo), SP.Tropa.ClaseDeTropa.Explorador, SP.Tropa.HornoDeSoldados.Uniforme(Color.Lerp(ropaDe, Color.white, 0.35f)),
                "Pecho", "Pelvis", "Cuello", "Cara");
            if (saco) KitDeEnemigo.Pieza(cuerpo.Torso, "Faldon", MallaProcedural.TroncoDeCono(0.25f, 0.18f, 0.5f, 9), ropa, new Vector3(0f, -0.14f, 0f));
            else
            {
                // Vera: auriculares de operadora.
                KitDeEnemigo.Pieza(cuerpo.Cabeza, "Vincha", MallaProcedural.Anillo(0.15f, 0.025f, 14), KitDeEnemigo.Caucho, new Vector3(0f, 0.08f, 0f), new Vector3(90f, 0f, 0f));
                KitDeEnemigo.Pieza(cuerpo.Cabeza, "Rodete", MallaProcedural.Capsula(0.07f, 0.16f, 8, 3), cabello, new Vector3(0f, 0.14f, -0.15f));
            }
        }

        public void Poner(Vector3 pos, float rumbo, float gesto, float dt)
        {
            reloj += dt;
            Raiz.SetPositionAndRotation(pos, Quaternion.Euler(0f, rumbo, 0f));
            cuerpo.Caminar(pos, 0f, reloj, dt);
            cuerpo.BalancearBrazos(reloj);
            if (gesto > 0f)
            {
                cuerpo.Brazos[1].Pose(Mathf.Lerp(0f, -95f + Mathf.Sin(reloj * 3.5f) * 22f, gesto), -45f);
                cuerpo.Cabeza.localRotation = Quaternion.Euler(Mathf.Sin(reloj * 2.3f) * 5f, Mathf.Sin(reloj * 1.4f) * 9f, 0f);
            }
        }
    }
}
