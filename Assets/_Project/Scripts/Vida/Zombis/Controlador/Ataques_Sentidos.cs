using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("sentidos", "zombis")]
    public sealed class FamiliaSentidos : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaSentidos.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            _ => new DestelloCegador()
        };
    }

    // 38: destello: enceguece 3,5 s a quien lo estaba mirando.
    public sealed class DestelloCegador : AtaqueZombi
    {
        public override float Alcance => 10f;
        public override float Enfriamiento => 9f;
        public override float Aviso => 1.1f;

        public override void AlAvisar(Vector3 blanco) => SP.Vfx.Vfx.AvisoCircular(Pos, Alcance, Aviso, new Color(1f, 0.98f, 0.75f));

        public override void Iniciar(Vector3 blanco)
        {
            SP.Vfx.Vfx.Explosion(Boca, 0.7f);
            for (int i = 0; i < Objetivos.Count; i++)
            {
                var v = Objetivos[i];
                if (v == null || !v.Salud.IsAlive || DistPlana(v.transform.position, Pos) > Alcance || !Vision.Libre(Boca, v.transform.position + Vector3.up * 0.6f)) continue;
                if (Vector3.Dot(Plano(v.transform.forward).normalized, Plano(Pos - v.transform.position).normalized) < 0.3f) continue;   // mirando a otro lado no afecta
                Danar(v, Dano);
                Poner(v, EstadoV.Cegado, 3.5f);
            }
        }
    }
}
