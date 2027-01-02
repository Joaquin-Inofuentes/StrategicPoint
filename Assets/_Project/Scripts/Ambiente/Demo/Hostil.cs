using UnityEngine;
using SP.Combat;
using SP.Enemigos;

namespace SP.Ambiente
{
    // Saqueador de los niveles de demostracion: avanza hasta tener linea de tiro y dispara. Los peligros lo afectan igual que al jugador.
    [RequireComponent(typeof(Health), typeof(CharacterController))]
    public sealed class Hostil : MonoBehaviour, IConBando
    {
        public const int PrimerId = 3600000, VidaMaxima = 56, Dano = 6;
        public const float Velocidad = 2.8f, Alcance = 17f, AlcanceDeAlerta = 30f, EntreTiros = 1.5f;
        public Bando Bando => Bando.Enemigo;
        public Health Salud { get; private set; }

        CharacterController control;
        CuerpoBipedo cuerpo;
        Transform modelo;
        LineRenderer trazo;
        float espera, trazoHasta, reloj, desvio, muerto, vertical;
        int lado = 1;
        System.Random azar;

        public static Hostil Crear(Transform padre, int indice, Vector3 donde)
        {
            var go = new GameObject("Saqueador" + indice);
            go.transform.SetParent(padre, false);
            go.transform.position = donde;
            var h = go.AddComponent<Hostil>();
            h.Armar(indice);
            return h;
        }

        void Armar(int indice)
        {
            control = GetComponent<CharacterController>();
            control.height = 1.8f; control.radius = 0.35f; control.center = new Vector3(0f, 0.9f, 0f);
            Afectables.Refrescar(control);
            Salud = GetComponent<Health>();
            Salud.Initialize(PrimerId + indice, VidaMaxima);
            azar = new System.Random(indice * 31 + 3);
            espera = 1f + (indice % 4) * 0.3f;
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var ropa = KitDeAmbiente.Solido("saq_ropa", new Color(0.3f, 0.16f, 0.1f));
            var piel = KitDeAmbiente.Solido("saq_piel", new Color(0.62f, 0.46f, 0.34f));
            var negro = KitDeAmbiente.Solido("negro", new Color(0.05f, 0.05f, 0.05f));
            var naranja = KitDeAmbiente.Solido("saq_panuelo", new Color(0.95f, 0.4f, 0.05f), 0.3f, 0f, new Color(0.4f, 0.12f, 0f));
            cuerpo = new CuerpoBipedo(modelo, negro, negro, ropa, negro, 0.14f);
            KitDeEnemigo.Pieza(cuerpo.Torso, "Pecho", MallaProcedural.Caja(new Vector3(0.46f, 0.55f, 0.27f), 0.06f), ropa, new Vector3(0f, 0.32f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Cara", MallaProcedural.Caja(new Vector3(0.24f, 0.26f, 0.24f), 0.07f), piel, Vector3.zero);
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Panuelo", MallaProcedural.Caja(new Vector3(0.27f, 0.11f, 0.27f), 0.03f), naranja, new Vector3(0f, -0.07f, 0f));
            cuerpo.Brazos[0].Pose(-75f, -35f); cuerpo.Brazos[1].Pose(-55f, -60f);   // arma cruzada al frente
            if (AspectoDeAmbiente.Arma(cuerpo.Torso, WeaponKind.Rifle, new Vector3(0.14f, 0.34f, 0.36f)) == null)
                KitDeEnemigo.Pieza(cuerpo.Torso, "Fusil", MallaProcedural.Caja(new Vector3(0.07f, 0.1f, 0.85f), 0.02f), negro, new Vector3(0.18f, 0.32f, 0.38f));
            AspectoDeAmbiente.VestirSaqueador(cuerpo);
            var t = new GameObject("Trazo"); t.transform.SetParent(transform, false);
            trazo = t.AddComponent<LineRenderer>();
            trazo.sharedMaterial = KitDeAmbiente.Solido("trazo_saq", Color.black, 0f, 0f, new Color(3.5f, 0.5f, 0.1f));
            trazo.widthMultiplier = 0.03f; trazo.positionCount = 2; trazo.enabled = false;
        }

        public void Paso(JugadorAmbiente jugador, float dt)
        {
            reloj += dt;
            if (trazo.enabled && (trazoHasta -= dt) <= 0f) trazo.enabled = false;
            if (!Salud.IsAlive)
            {
                if (muerto == 0f) { control.enabled = false; trazo.enabled = false; }
                muerto += dt;
                modelo.localRotation = Quaternion.Euler(-90f * Mathf.Clamp01(muerto * 3f), 0f, 0f);
                if (muerto > 6f) gameObject.SetActive(false);
                return;
            }
            var d = jugador.transform.position - transform.position; d.y = 0f;
            float dist = d.magnitude;
            vertical = control.isGrounded ? -2f : vertical + Physics.gravity.y * dt;
            var mover = Vector3.zero;
            float alerta = AlcanceDeAlerta * Peligro.FactorDeOido(transform.position);   // con la tormenta oyen menos
            bool ve = jugador.Salud.IsAlive && dist < alerta && Afectables.Despejado(transform.position + Vector3.up * 1.4f, jugador.Ojos, transform);
            if (jugador.Salud.IsAlive && dist < alerta && (dist > Alcance || !ve))
            {
                mover = d.normalized;
                if (desvio > 0f) { desvio -= dt; mover = Vector3.Cross(Vector3.up, mover) * lado; }
            }
            var antes = transform.position;
            control.Move((mover * Velocidad + Vector3.up * vertical) * dt);
            var paso = transform.position - antes; paso.y = 0f;
            if (mover != Vector3.zero && desvio <= 0f && paso.magnitude < Velocidad * dt * 0.35f) { desvio = 1.1f; lado = azar.Next(2) == 0 ? -1 : 1; }
            if (dist < alerta && d != Vector3.zero) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), 360f * dt);
            cuerpo.Caminar(transform.position, 0f, reloj, dt);

            espera -= dt;
            if (ve && dist <= Alcance + 1f && espera <= 0f)
            {
                espera = EntreTiros + (float)azar.NextDouble() * 0.6f;
                bool viento = Viento.En(transform.position).magnitude > 8f;
                bool acierta = azar.NextDouble() < (viento ? 0.18f : 0.42f);
                var boca = transform.position + Vector3.up * 1.25f + transform.forward * 0.85f;
                var meta = jugador.Ojos + Vector3.down * 0.4f;
                if (!acierta) meta += transform.right * ((float)azar.NextDouble() * 3f - 1.5f) + Vector3.up * 0.4f;
                trazo.SetPosition(0, boca); trazo.SetPosition(1, meta); trazo.enabled = true; trazoHasta = 0.07f;
                KitDeAmbiente.SonarEn("disparo", boca, 0.5f);
                if (acierta) jugador.Salud.TakeDamage(Dano, Salud.ActorId);
            }
        }
    }
}
