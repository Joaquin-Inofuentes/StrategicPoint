using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis.Olas
{
    // Barricada que tapa una entrada: los infectados no la pasan y la van rompiendo. No tiene collider (los supervivientes la saltan y
    // se dispara por encima). forward local = hacia afuera de la arena.
    public sealed partial class Barricada
    {
        public const float VidaMaxima = 500f, DanoPorInfectado = 4f, DanoDelJefe = 40f, MedioAncho = 2.35f, MedioFondo = 0.7f;

        public readonly Transform Lugar;
        public float Vida { get; private set; }
        public bool EnPie => Vida > 0f;
        readonly Transform modelo;

        public Barricada(Transform lugar)
        {
            Lugar = lugar;
            modelo = KitDeEnemigo.Nodo(lugar, "Barricada", Vector3.zero);
            var madera = KitDeEnemigo.Material("olas_madera", new Color(0.45f, 0.3f, 0.16f), 0.15f);
            var hierro = KitDeEnemigo.Material("olas_hierro", new Color(0.25f, 0.27f, 0.3f), 0.5f);
            for (int i = 0; i < 3; i++)
                KitDeEnemigo.Pieza(modelo, "Tabla" + i, MallaProcedural.Caja(new Vector3(4.3f, 0.22f, 0.1f), 0.02f), madera,
                    new Vector3(0f, 0.3f + 0.34f * i, 0f), new Vector3(0f, 0f, (i - 1) * 3f));
            for (int i = 0; i < 4; i++)
                KitDeEnemigo.Pieza(modelo, "Poste" + i, MallaProcedural.Caja(new Vector3(0.14f, 1.15f, 0.14f), 0.02f), hierro, new Vector3(-1.95f + 1.3f * i, 0.57f, -0.1f));
            modelo.gameObject.SetActive(false);
        }

        public void Levantar() { Vida = VidaMaxima; Dibujar(); }

        // Si 'inf' esta metido en la barricada, lo devuelve al lado del que venia y le cobra el golpe.
        public bool Frenar(Infectado inf, float dano)
        {
            if (!EnPie || !inf.Salud.IsAlive) return false;
            Vector3 p = Lugar.InverseTransformPoint(inf.transform.position);
            if (Mathf.Abs(p.x) > MedioAncho || Mathf.Abs(p.z) >= MedioFondo) return false;
            p.z = p.z < -0.3f ? -MedioFondo : MedioFondo;
            inf.transform.position = Lugar.TransformPoint(p);
            Vida = Mathf.Max(0f, Vida - dano);
            Dibujar();
            return true;
        }

        void Dibujar()
        {
            modelo.gameObject.SetActive(EnPie);
            modelo.localScale = new Vector3(1f, 0.4f + 0.6f * Vida / VidaMaxima, 1f);
        }
    }

    // Torreta: dispara sola al infectado mas cercano a la vista mientras le queden balas.
    public sealed partial class Torreta
    {
        public const int Balas = 150, Dano = 20, IdDeAtacante = SupervivienteZombi.PrimerId + 10;
        public const float Alcance = 18f, Cadencia = 0.3f;

        public readonly Transform Lugar;
        public bool Puesta { get; private set; }
        public int Municion { get; private set; }
        public System.Action<Vector3, Vector3> AlDisparar;
        readonly Transform modelo, cabeza;
        float enfriando;

        public Torreta(Transform lugar)
        {
            Lugar = lugar;
            modelo = KitDeEnemigo.Nodo(lugar, "Torreta", Vector3.zero);
            KitDeEnemigo.Pieza(modelo, "Pie", MallaProcedural.TroncoDeCono(0.45f, 0.18f, 1.1f, 8), KitDeEnemigo.Acero, new Vector3(0f, 0.55f, 0f));
            cabeza = KitDeEnemigo.Nodo(modelo, "Cabeza", new Vector3(0f, 1.3f, 0f));
            KitDeEnemigo.Pieza(cabeza, "Caja", MallaProcedural.Caja(new Vector3(0.34f, 0.3f, 0.5f), 0.04f),
                KitDeEnemigo.Material("olas_torreta", new Color(0.8f, 0.55f, 0.1f), 0.4f), Vector3.zero);
            KitDeEnemigo.Pieza(cabeza, "Canon", MallaProcedural.TroncoDeCono(0.04f, 0.04f, 0.6f, 8), KitDeEnemigo.Metal, new Vector3(0f, 0f, 0.5f), new Vector3(90f, 0f, 0f));
            modelo.gameObject.SetActive(false);
        }

        public void Cargar() { Puesta = true; Municion = Balas; modelo.gameObject.SetActive(true); }

        public void Paso(float dt)
        {
            enfriando -= dt;
            if (!Puesta || Municion <= 0 || enfriando > 0f) return;
            Vector3 boca = Lugar.position + Vector3.up * 1.3f;
            Infectado mejor = null;
            float md = Alcance * Alcance;
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                if (!vivos[i].Salud.IsAlive) continue;
                float d = (vivos[i].transform.position - Lugar.position).sqrMagnitude;
                if (d >= md || !Vision.Libre(boca, vivos[i].transform.position + Vector3.up)) continue;
                md = d; mejor = vivos[i];
            }
            if (mejor == null) return;
            enfriando = Cadencia; Municion--;
            Vector3 blanco = mejor.transform.position + Vector3.up;
            cabeza.rotation = Quaternion.LookRotation(blanco - boca);
            mejor.Salud.TakeDamage(Dano, IdDeAtacante);
            AlDisparar?.Invoke(boca + cabeza.forward * 0.8f, blanco);
        }
    }

    // Jefe de cada quinta ola: un salado enorme que aguanta muchisimo, rompe barricadas y pega fuerte.
    public sealed class JefeDeOlas : Infectado
    {
        public const float AlcanceDelMazazo = 2.2f, EntreMazazos = 2f;
        public const int Mazazo = 18;
        public int VidaDeJefe = 1400;
        float mazazo;

        public override int VidaInicial => VidaDeJefe;
        public override float Rapidez => 2.4f;

        protected override void ArmarModelo(int indice)
        {
            base.ArmarModelo(indice);
            modelo.localScale = new Vector3(1.9f, 1.75f, 1.9f);
            var c = GetComponent<CapsuleCollider>();
            c.center = new Vector3(0f, 1.6f, 0f); c.height = 3.2f; c.radius = 0.6f;
            var sal = KitDeEnemigo.Material("salado_sal", new Color(0.92f, 0.90f, 0.86f), 0.75f);
            var cristal = MallaProcedural.TroncoDeCono(0.12f, 0.008f, 0.6f, 5);
            for (int i = 0; i < 2; i++)
                KitDeEnemigo.Pieza(cuerpo.Torso, "Hombrera" + i, cristal, sal, new Vector3(i == 0 ? -0.28f : 0.28f, 0.7f, -0.05f), new Vector3(-20f, 0f, i == 0 ? 35f : -35f));
        }

        public override void Empujar(Vector3 desde) { Alerta = true; }   // no se lo mueve

        public override void Paso(float dt, System.Collections.Generic.IReadOnlyList<SupervivienteZombi> objetivos)
        {
            base.Paso(dt, objetivos);
            if (!Salud.IsAlive) return;
            mazazo -= dt;
            var o = Cercano(objetivos);
            if (o == null || mazazo > 0f) return;
            Vector3 d = o.transform.position - transform.position; d.y = 0f;
            if (d.sqrMagnitude > AlcanceDelMazazo * AlcanceDelMazazo) return;
            o.Salud.TakeDamage(Mazazo, Id);
            mazazo = EntreMazazos;
        }
    }
}
