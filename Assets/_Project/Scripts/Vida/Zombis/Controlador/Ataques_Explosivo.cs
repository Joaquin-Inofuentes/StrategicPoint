using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("explosivo", "zombis")]
    public sealed class FamiliaExplosivo : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaExplosivo.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            _ => new Kamikaze()
        };
    }

    // 11: corre, se hincha y estalla en 4 m; empuja y tambien lastima a la horda. Muerto antes, no estalla.
    public sealed class Kamikaze : AtaqueZombi
    {
        public override float Alcance => 2.8f;
        public override float Distancia => 1.5f;
        public override float Aviso => 1f;
        public override float Enfriamiento => 30f;

        public override void Iniciar(Vector3 blanco)
        {
            var z = Zona(new Zona { Pos = Pos, Radio = 4f, Vida = 0.3f, Dano = Dano, AEnemigos = true, Aspecto = Aspecto.Fuego, Color = new Color(1f, 0.4f, 0.05f) });
            z.AlAlcanzar = (zona, v) => { var d = Plano(v.transform.position - zona.Pos).normalized; v.Arrastrar(d * 1.8f); Poner(v, EstadoV.Derribado, 0.7f); };
            SP.Vfx.Vfx.Explosion(Pos + Vector3.up, 1.6f);
            Yo.Salud.TakeDamage(100000, Autor);
        }
    }
}
