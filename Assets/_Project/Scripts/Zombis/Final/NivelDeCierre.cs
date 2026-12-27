using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis
{
    // Base de los capitulos 6 y 7: personajes de cinematica, poses de trabajo de los supervivientes y sus especiales.
    public abstract class NivelDeCierre : NivelDePuzles
    {
        public Transform[] Emboscadas;
        readonly Dictionary<string, PersonajeDeHistoria> personajes = new Dictionary<string, PersonajeDeHistoria>();

        // 0 = sin pose especial, 1 = cargando entre dos, 2 = bombeando, 3 = girando un volante.
        protected virtual int Trabajo(SupervivienteZombi s) => 0;

        protected void VestirPosturas()
        {
            foreach (var s in Supervivientes)
            {
                var quien = s;
                s.GetComponent<CuerpoDeSuperviviente>().Postura = (cuerpo, reloj) => Posar(cuerpo, Trabajo(quien), reloj);
            }
        }

        static void Posar(CuerpoBipedo c, int trabajo, float reloj)
        {
            if (trabajo == 0) { c.Torso.localRotation = Quaternion.identity; return; }
            float v = Mathf.Sin(reloj * 6f), w = Mathf.Cos(reloj * 6f);
            c.Torso.localRotation = Quaternion.Euler(trabajo == 1 ? 14f : trabajo == 2 ? 18f + v * 14f : 8f, trabajo == 3 ? v * 12f : 0f, 0f);
            for (int i = 0; i < 2; i++)
            {
                if (trabajo == 1) c.Brazos[i].Pose(-35f, -25f);
                else if (trabajo == 2) c.Brazos[i].Pose(-70f + v * 35f, -30f - v * 20f);
                else c.Brazos[i].Pose(-85f + (i == 0 ? v : -v) * 35f, -25f + w * 20f);
            }
        }

        protected PersonajeDeHistoria Personaje(string nombre, Color ropa, bool saco, Color pelo)
        {
            if (!personajes.TryGetValue(nombre, out var p)) personajes[nombre] = p = new PersonajeDeHistoria(transform, nombre, ropa, saco, pelo);
            return p;
        }

        protected PersonajeDeHistoria Vera => Personaje("Vera", new Color(0.30f, 0.45f, 0.24f), false, new Color(0.30f, 0.16f, 0.08f));
        protected PersonajeDeHistoria Lanz => Personaje("Lanz", new Color(0.62f, 0.56f, 0.45f), true, new Color(0.7f, 0.7f, 0.72f));

        public override void FinDeCinematica(bool final)
        {
            foreach (var p in personajes.Values) { if (Application.isPlaying) Destroy(p.Raiz.gameObject); else DestroyImmediate(p.Raiz.gameObject); }
            personajes.Clear();
            base.FinDeCinematica(final);
        }

        public override void CrearEspecialAlAzar(System.Random azar, Vector3 donde)
        {
            int n = azar.Next(20);
            if (n < 6) CrearZancudo(donde); else if (n < 11) CrearOdre(donde); else if (n < 15) CrearAnzuelo(donde); else CrearCampanero(donde);
        }
    }
}
