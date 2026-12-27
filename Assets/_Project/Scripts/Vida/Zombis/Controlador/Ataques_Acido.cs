using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("acido", "zombis")]
    public sealed class FamiliaAcido : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaAcido.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            _ => new EscupirAcido()
        };
    }

    // 1: bola en arco que deja un charco de 3 m por 6 s y deja la proteccion rota.
    public sealed class EscupirAcido : AtaqueZombi
    {
        public override float Alcance => 11f;
        public override float Enfriamiento => 7f;
        public override float Distancia => 8f;

        public override void Iniciar(Vector3 blanco)
        {
            const float Vuelo = 0.8f, G = 12f;
            var desde = Boca;
            var meta = new Vector3(blanco.x, CampoDeEfectos.Piso, blanco.z);
            CampoDeEfectos.Lanzar(new Tiro
            {
                Pos = desde, Vel = CampoDeEfectos.Arco(desde, meta, Vuelo, G), Gravedad = G, Autor = Autor, Radio = 0.7f,
                AlChocar = (t, v) => Zona(new Zona { Pos = new Vector3(t.Pos.x, CampoDeEfectos.Piso, t.Pos.z), Radio = 3f, Vida = 6f, DanoPorSegundo = Dano, Estado = EstadoV.Vulnerable, EstadoMag = 0.5f, EstadoSegundos = 3f, Color = new Color(0.55f, 1f, 0.1f) })
            }, CuerpoPlaga.Esfera(0.22f), new Color(0.55f, 1f, 0.1f));
        }
    }
}
