using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("humo", "zombis")]
    public sealed class FamiliaHumo : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaHumo.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            _ => new NubeFumigena()
        };
    }

    // 6: nube de 6 m por 12 s entre el y el blanco: no se puede apuntar a traves; adentro se ve mal.
    public sealed class NubeFumigena : AtaqueZombi
    {
        public override float Alcance => 14f;
        public override float Enfriamiento => 14f;
        public override float Distancia => 7f;

        public override void Iniciar(Vector3 blanco) =>
            Zona(new Zona
            {
                Pos = Suelo(Vector3.Lerp(Pos, blanco, 0.6f)), Radio = 6f, Vida = 12f, Aspecto = Aspecto.Nube, TapaVision = true,
                Estado = EstadoV.Tinta, EstadoSegundos = 0.6f, DanoPorSegundo = Dano, Color = new Color(0.45f, 0.44f, 0.43f)
            });
    }
}
