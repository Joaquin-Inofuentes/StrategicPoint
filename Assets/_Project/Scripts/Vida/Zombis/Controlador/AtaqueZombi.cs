using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    public enum Disparador { Cercania, AlSerHerido, AlMorir, Continuo }

    public interface IAtaqueVida
    {
        string Entrega { get; }
        string Efecto { get; }
        float Alcance { get; }
        float Aviso { get; }
        float Enfriamiento { get; }
        bool Puede(float distancia, bool linea);
        void Iniciar(Vector3 blanco);
        void Paso(float dt);
    }

    // Un ataque de PLAN_FASE_VIDA §7. El zombi avisa (Aviso segundos, clip 'atacar') y recien entonces llama a Iniciar.
    public abstract class AtaqueZombi : IAtaqueVida
    {
        public ZombiVida Yo { get; internal set; }
        public FichaZombi Ficha => Yo.Ficha;
        public string Entrega => Ficha.Entrega;
        public string Efecto => Ficha.Efecto;

        public virtual float Alcance => 6f;
        public virtual float Aviso => 0.9f;
        public virtual float Enfriamiento => 5f;
        public virtual Disparador Disparador => Disparador.Cercania;
        public virtual float Distancia => Alcance * 0.75f;       // a que distancia quiere estar para atacar
        public virtual bool NecesitaLinea => true;               // hace falta ver al blanco
        public virtual bool SigueApuntando => false;             // el blanco se actualiza durante el aviso

        protected IReadOnlyList<SupervivienteZombi> Objetivos => Yo.Objetivos;
        protected Transform T => Yo.transform;
        protected Vector3 Pos => Yo.transform.position;
        protected Vector3 Frente => Yo.transform.forward;
        protected Vector3 Boca => Yo.Cuerpo.Cabeza.position + Yo.transform.forward * 0.25f;
        protected int Autor => Yo.Id;
        protected int Dano => Ficha.Dano;

        public virtual bool Puede(float distancia, bool linea) => distancia <= Alcance && (linea || !NecesitaLinea);
        public virtual void AlAvisar(Vector3 blanco) { }         // dibuja el aviso en el piso
        public abstract void Iniciar(Vector3 blanco);
        public virtual void Paso(float dt) { }                   // cada paso mientras vive
        public virtual void AlHerido(int dano) { }
        public virtual void AlMorir() { }
        public virtual void Reiniciar() { }
        public virtual int Mitigar(int dano, Vector3 desde) => dano;
        // true si el ataque maneja el movimiento este paso (carga, salto, cavar...): el zombi no camina por su cuenta.
        public virtual bool Mover(float dt, SupervivienteZombi blanco) => false;
        public virtual float FactorDeVelocidad => 1f;
        public virtual byte Dato => 0;

        // ---------------------------------------------------------------- ayudas
        protected Zona Zona(Zona z) { z.Autor = Autor; return CampoDeEfectos.Agregar(z); }
        protected void Danar(SupervivienteZombi v, int dano) => EstadosDeVictima.Danar(v, dano, Autor);
        protected void Poner(SupervivienteZombi v, EstadoV e, float seg, float mag = 1f, Vector3 punto = default) => EstadosDeVictima.Aplicar(v, e, seg, mag, Autor, punto);

        protected static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }
        protected static float DistPlana(Vector3 a, Vector3 b) => Plano(a - b).magnitude;
        protected Vector3 Suelo(Vector3 p) => new Vector3(p.x, Pos.y, p.z);

        protected SupervivienteZombi MasCercano(Vector3 donde, float radio = float.MaxValue)
        {
            SupervivienteZombi mejor = null; float md = radio;
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var o = Objetivos[i];
                if (o == null || !o.Salud.IsAlive) continue;
                float d = DistPlana(o.transform.position, donde);
                if (d <= md) { md = d; mejor = o; }
            }
            return mejor;
        }
    }
}
