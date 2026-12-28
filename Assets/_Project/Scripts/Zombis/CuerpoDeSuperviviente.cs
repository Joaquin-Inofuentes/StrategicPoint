using UnityEngine;
using SP.Enemigos;

namespace SP.Zombis
{
    // Cuerpo visible de cada superviviente (silueta, color, gorro y mochila propios) y sus poses: caminar, apuntar, caido y muerto.
    public sealed class CuerpoDeSuperviviente : MonoBehaviour
    {
        public static readonly Color[] Colores =
        {
            new Color(0.85f, 0.25f, 0.20f),   // Ines: campera roja de paramedica
            new Color(0.80f, 0.55f, 0.12f),   // Tano: chaleco mostaza
            new Color(0.15f, 0.55f, 0.55f),   // Malena: camisa verde agua
            new Color(0.25f, 0.32f, 0.55f),   // Elias: uniforme azul
        };

        static readonly SP.Tropa.ClaseDeTropa[] Clases = { SP.Tropa.ClaseDeTropa.Medico, SP.Tropa.ClaseDeTropa.Fusilero, SP.Tropa.ClaseDeTropa.Explorador, SP.Tropa.ClaseDeTropa.Asalto };

        SupervivienteZombi s;
        CuerpoBipedo cuerpo;
        Transform modelo;
        float reloj;
        public float Gesto;   // 0..1: brazo que acompana lo que dice en una cinematica
        public System.Action<CuerpoBipedo, float> Postura;   // el capitulo pisa la pose (cargar, accionar)

        public void Armar(SupervivienteZombi quien, int indice)
        {
            s = quien;
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", new Vector3(0f, -1.03f, 0f));
            var ropa = KitDeEnemigo.Material("sobreviviente_" + indice, Colores[indice], 0.2f);
            var pantalon = KitDeEnemigo.Material("sobreviviente_pantalon", new Color(0.18f, 0.18f, 0.22f), 0.1f);
            var piel = KitDeEnemigo.Material("sobreviviente_piel", new Color(0.72f, 0.52f, 0.38f), 0.2f);
            cuerpo = new CuerpoBipedo(modelo, pantalon, KitDeEnemigo.Caucho, ropa, piel, 0.14f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, indice == 1 ? 0.46f : 0.38f, ropa, piel);
            var oscuro = KitDeEnemigo.Material("sobreviviente_gorro", new Color(0.12f, 0.1f, 0.09f), 0.1f);
            if (indice == 0) KitDeEnemigo.Pieza(cuerpo.Cabeza, "Gorra", MallaProcedural.Caja(new Vector3(0.24f, 0.09f, 0.3f), 0.03f), ropa, new Vector3(0f, 0.18f, 0.03f));
            if (indice == 1) KitDeEnemigo.Pieza(cuerpo.Cabeza, "Gorro", MallaProcedural.TroncoDeCono(0.14f, 0.1f, 0.14f, 10), oscuro, new Vector3(0f, 0.12f, 0f));
            if (indice == 2) KitDeEnemigo.Pieza(cuerpo.Cabeza, "Sombrero", MallaProcedural.TroncoDeCono(0.24f, 0.22f, 0.04f, 14), oscuro, new Vector3(0f, 0.15f, 0f));
            if (indice == 3) KitDeEnemigo.Pieza(cuerpo.Cabeza, "Casco", MallaProcedural.Caja(new Vector3(0.27f, 0.14f, 0.27f), 0.07f), KitDeEnemigo.Acero, new Vector3(0f, 0.16f, 0f));
            float alto = indice == 2 ? 0.5f : 0.34f;
            KitDeEnemigo.Pieza(cuerpo.Torso, "Mochila", MallaProcedural.Caja(new Vector3(0.3f, alto, 0.16f), 0.05f),
                indice == 0 ? KitDeEnemigo.Material("mochila_medica", new Color(0.9f, 0.9f, 0.88f), 0.2f) : oscuro, new Vector3(0f, 0.34f, -0.2f));
            // Los cuatro son el soldado de siempre con su color; cada uno conserva gorro y mochila.
            SP.Tropa.PielDeSoldado.Vestir(SP.Tropa.NodosDePose.De(cuerpo), Clases[indice], SP.Tropa.HornoDeSoldados.Uniforme(Color.Lerp(Colores[indice], Color.white, 0.35f)),
                "Pecho", "Pelvis", "Cuello", "Cara");
            KitDeEnemigo.Pieza(cuerpo.Torso, "Arma", MallaProcedural.Caja(new Vector3(0.07f, 0.1f, 0.7f), 0.01f), KitDeEnemigo.Acero, new Vector3(0.14f, 0.34f, 0.4f));
        }

        // El jugador local no ve su propio cuerpo.
        public void Mostrar(bool si)
        {
            Visible = si;
            foreach (var r in modelo.GetComponentsInChildren<Renderer>(true)) r.enabled = si;
        }

        public bool Visible { get; private set; } = true;
        public const float DistanciaQueEstorba = 1f, DistanciaQueDejaDeEstorbar = 1.15f;

        // Un compañero pegado a la camara tapaba la pelea varios segundos: mientras esta encima no se dibuja.
        public void DejarVer(Vector3 ojos)
        {
            Vector3 d = transform.position - ojos; d.y = 0f;
            float limite = Visible ? DistanciaQueEstorba : DistanciaQueDejaDeEstorbar;
            bool ver = d.sqrMagnitude >= limite * limite;
            if (ver != Visible) Mostrar(ver);
        }

        void Update() => Animar(Time.deltaTime);

        public void Animar(float dt)
        {
            if (cuerpo == null || s == null || s.Salud == null) return;
            reloj += dt;
            if (!s.EnPie)
            {
                float boca = s.Estado == EstadoDeSuperviviente.Muerto ? -90f : -55f;
                modelo.localRotation = Quaternion.Euler(boca, 0f, 0f);
                modelo.localPosition = new Vector3(0f, -0.82f, 0.35f);
                return;
            }
            modelo.localRotation = Quaternion.identity;
            modelo.localPosition = new Vector3(0f, -1.03f, 0f);
            cuerpo.Caminar(transform.position, s.Curando > 0f ? 0.8f : 0f, reloj, dt);
            cuerpo.Brazos[0].Pose(-75f, -35f);
            cuerpo.Brazos[1].Pose(-55f, -60f);
            if (Gesto > 0f) cuerpo.Brazos[0].Pose(Mathf.Lerp(-75f, -105f + Mathf.Sin(reloj * 4f) * 18f, Gesto), -35f);
            Postura?.Invoke(cuerpo, reloj);
        }
    }
}
