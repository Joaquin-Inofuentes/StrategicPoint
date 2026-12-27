using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    [FamiliaVida("agarre", "zombis")]
    public sealed class FamiliaAgarre : FamiliaZombi
    {
        public override CuerpoPlaga Armar(FichaZombi f, Transform padre) => VistaAgarre.Armar(f, padre);
        public override AtaqueZombi CrearAtaque(FichaZombi f) => f.Ataque switch
        {
            _ => new LenguaEstranguladora()
        };
    }

    // 31: la lengua atrapa a 10 m: inmoviliza, desarma y ahorca. La punta es un blanco: a tiros se corta.
    public sealed class LenguaEstranguladora : AtaqueZombi
    {
        ObjetoPlaga punta;
        SupervivienteZombi presa;
        LineRenderer linea;
        float resto;

        public override float Alcance => 10f;
        public override float Enfriamiento => 8f;
        public override float Distancia => 8f;

        public override void Iniciar(Vector3 blanco)
        {
            var v = MasCercano(blanco, 1.2f);
            if (v == null || !Vision.Libre(Pos + Vector3.up, v.transform.position)) return;
            presa = v; resto = 0f; v.Agarrado(Yo);
            punta = ObjetoPlaga.Crear(Suelo(v.transform.position + Plano(Pos - v.transform.position).normalized * 0.8f), 60, 0.3f, CuerpoPlaga.Esfera(0.22f), new Color(0.9f, 0.2f, 0.4f), 6f, Autor);
            punta.AlTerminar = (o, roto) => Soltar();
            if (Application.isPlaying)
            {
                if (linea == null)
                {
                    linea = new GameObject("Lengua").AddComponent<LineRenderer>();
                    linea.sharedMaterial = SP.Enemigos.KitDeEnemigo.Luz(new Color(0.9f, 0.2f, 0.4f)); linea.widthMultiplier = 0.12f; linea.positionCount = 2;
                }
                linea.enabled = true;
            }
        }

        public override void Paso(float dt)
        {
            if (presa == null) return;
            if (!Yo.Salud.IsAlive || !presa.Salud.IsAlive || punta == null) { Soltar(); return; }
            Poner(presa, EstadoV.Pegado, 0.2f);
            Poner(presa, EstadoV.Desarmado, 0.2f);
            resto += Dano * dt; int d = (int)resto; if (d > 0) { resto -= d; Danar(presa, d); }
            if (linea != null) { linea.SetPosition(0, Boca); linea.SetPosition(1, presa.transform.position); }
        }

        void Soltar()
        {
            if (presa != null) presa.Soltado(Yo);
            presa = null;
            if (punta != null) punta.Terminar();
            punta = null;
            if (linea != null) linea.enabled = false;
        }

        public override void AlMorir() => Soltar();
        public override void Reiniciar() => Soltar();
    }
}
