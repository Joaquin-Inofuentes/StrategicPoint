namespace SP.Vida.Tropa
{
    // La parte visible de una familia: el equipo de cada tipo, como lo lleva, su animacion propia y como ataca.
    // Todo determinista: la misma ficha y el mismo tiempo dan la misma pose. No consulta fisica ni el juego.
    public abstract class FamiliaDeVista
    {
        // Equipo que cambia la silueta (con el cuerpo en la pose de referencia, parado).
        public abstract void Equipar(FichaDeSoldado f, Equipo e);

        // Como lleva el equipo: se aplica sobre quieto/caminar/correr (normalmente brazos y torso).
        public virtual void Porte(FichaDeSoldado f, float t, float metros, ref PoseSoldado p) { }

        // Animacion caracteristica del tipo (ficha.ClipPropio). Duracion 0 = ciclica.
        public abstract float DuracionPropio(FichaDeSoldado f);
        public abstract void Propio(FichaDeSoldado f, float t, ref PoseSoldado p);

        // Ataque: anticipacion (>= ficha.Aviso), golpe y recuperacion. Por omision: encara el arma, dos culatazos y baja.
        public virtual float DuracionAtaque(FichaDeSoldado f) => f.Aviso + 0.6f;
        public virtual void Atacar(FichaDeSoldado f, float t, ref PoseSoldado p)
        {
            float subir = PoseSoldado.Suave(t / UnityEngine.Mathf.Max(0.1f, f.Aviso));
            float golpe = t > f.Aviso ? UnityEngine.Mathf.Max(0f, PoseSoldado.Onda(t - f.Aviso, 5f)) * UnityEngine.Mathf.Clamp01((DuracionAtaque(f) - t) * 4f) : 0f;
            Encarar(ref p, subir, golpe);
        }

        // Fusil a la cara con retroceso.
        public static void Encarar(ref PoseSoldado p, float subir, float golpe)
        {
            p.torsoX += 8f * subir - 7f * golpe;
            p.torsoY += 18f * subir;
            p.cabezaY += -14f * subir;
            p.manoD.Poner(0.09f, -0.02f, 0.13f - 0.03f * golpe, subir);
            p.manoI.Poner(0.02f, 0.0f, 0.27f - 0.03f * golpe, subir);
        }
    }
}
