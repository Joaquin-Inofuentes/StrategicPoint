using System;

namespace SP.Rts
{
    public enum PasoDeTutorialRts { Seleccionar, Mover, Atacar, Listo }

    // Los tres pasos y cuando se cumple cada uno. Sin Unity: las comprobaciones lo recorren solo.
    public sealed class ModeloDeTutorialRts
    {
        // Generoso: con el dedo no se acierta al centro.
        public const float RadioDeMarca = 6f;

        public PasoDeTutorialRts Paso { get; private set; }
        public bool Salteado { get; private set; }
        public event Action<PasoDeTutorialRts> Avanzo;

        readonly float marcaX, marcaZ;
        bool destruido;

        public ModeloDeTutorialRts(float marcaX, float marcaZ) { this.marcaX = marcaX; this.marcaZ = marcaZ; }

        public void Seleccion(int unidades)
        {
            if (Paso == PasoDeTutorialRts.Seleccionar && unidades > 0) Pasar(PasoDeTutorialRts.Mover);
        }

        public void Orden(float x, float z, bool ataque)
        {
            if (Paso != PasoDeTutorialRts.Mover || ataque) return;
            float dx = x - marcaX, dz = z - marcaZ;
            if (dx * dx + dz * dz <= RadioDeMarca * RadioDeMarca) Pasar(PasoDeTutorialRts.Atacar);
        }

        // Si lo rompieron antes de tiempo se recuerda: el paso 3 se cumple al llegar y nadie queda trabado.
        public void Destruido()
        {
            destruido = true;
            if (Paso == PasoDeTutorialRts.Atacar) Pasar(PasoDeTutorialRts.Listo);
        }

        public void Saltar()
        {
            if (Paso == PasoDeTutorialRts.Listo) return;
            Salteado = true;
            Pasar(PasoDeTutorialRts.Listo);
        }

        void Pasar(PasoDeTutorialRts p)
        {
            Paso = p;
            Avanzo?.Invoke(p);
            if (p == PasoDeTutorialRts.Atacar && destruido) Pasar(PasoDeTutorialRts.Listo);
        }
    }
}
