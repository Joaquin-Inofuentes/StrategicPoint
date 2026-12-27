using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis
{
    // Siluetas redondeadas para supervivientes e infectados: cambia las cajas del esqueleto comun (que la campana sigue usando igual) por
    // capsulas y arma torso y cabeza con solidos de revolucion.
    public static class SiluetaZombi
    {
        public static void Redondear(CuerpoBipedo cuerpo)
        {
            foreach (var f in cuerpo.Cadera.GetComponentsInChildren<MeshFilter>(true))
            {
                string n = f.name;
                if (n != "Muslo" && n != "Canilla" && n != "Hombro" && n != "Antebrazo" && n != "Mano") continue;
                var t = f.sharedMesh.bounds.size;
                float radio = Mathf.Max(t.x, t.z) * 0.56f;
                f.sharedMesh = MallaProcedural.Capsula(radio, Mathf.Max(t.y + radio, radio * 2f), 8, 2);
            }
        }

        // Cadera, torso en forma de cuna (hombros anchos), hombros, cuello y cabeza redonda.
        public static void Persona(CuerpoBipedo cuerpo, float ancho, Material ropa, Material piel, float panza = 0f)
        {
            float r = ancho * 0.5f;
            var torso = MallaProcedural.Revolucion(10, new Vector2(r * 0.62f, -0.02f), new Vector2(r * (0.66f + panza), 0.18f), new Vector2(r * 0.95f, 0.42f),
                new Vector2(r, 0.52f), new Vector2(r * 0.55f, 0.62f), new Vector2(0.05f, 0.66f));
            KitDeEnemigo.Pieza(cuerpo.Torso, "Pecho", torso, ropa, Vector3.zero, null, new Vector3(1f, 1f, 0.68f));
            KitDeEnemigo.Pieza(cuerpo.Torso, "Pelvis", MallaProcedural.Capsula(r * 0.55f, ancho * 0.92f, 8, 2), ropa, new Vector3(0f, -0.01f, 0f), new Vector3(0f, 0f, 90f));
            KitDeEnemigo.Pieza(cuerpo.Torso, "Cuello", MallaProcedural.Cilindro(0.055f, 0.1f, 8), piel, new Vector3(0f, 0.66f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Cara", MallaProcedural.Capsula(0.12f, 0.29f, 10, 3), piel, new Vector3(0f, 0.04f, 0f));
        }
    }
}
