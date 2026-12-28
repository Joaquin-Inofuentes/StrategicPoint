namespace SP.Vida.Gente
{
    // Una por familia, en Vista/Familias/Familia_<X>.cs, marcada con [FamiliaVida("<familia>", "civiles")].
    // Vestir arma el objeto de oficio (Hueso.Objeto, origen = punto de agarre; fijar AgarreI/AgarreD), el puesto (Hueso.Puesto, origen en el
    // piso bajo el civil) y las piezas propias. Rutina escribe la postura de la animacion propia (ciclica, t en segundos).
    public abstract class FamiliaCivil
    {
        public abstract void Vestir(CuerpoCivil c);
        public abstract void Rutina(CuerpoCivil c, Pose p, float t);
    }
}
