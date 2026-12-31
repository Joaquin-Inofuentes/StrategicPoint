using UnityEngine;
using SP.Combat;
using SP.Enemigos;

namespace SP.Ambiente
{
    public enum FaseDelTren { Espera, Aviso, Paso }

    // Tren sobre vias entre Origen y Destino: avisa con barreras de luces rojas, bocina y franja en el piso, pasa y arrolla todo
    // lo que tenga vida en su recorrido. Las vias y la senalizacion se arman solas; colocarlo es poner Origen, Destino y tiempos.
    public sealed class TrenPeligroso : Peligro
    {
        public Vector3 Origen = new Vector3(-100f, 0f, 0f), Destino = new Vector3(100f, 0f, 0f);
        public float Cruce = 0.5f;                  // fraccion del recorrido donde esta el paso de peatones (barreras)
        public float Velocidad = 34f, Espera = 7f, SegundosDeAviso = 3.5f, Desfase;
        public int Vagones = 6, Dano = 500;
        public const float LargoDeVagon = 9f, Ancho = 2.8f, Separacion = 0.7f;

        public FaseDelTren Fase { get; private set; }
        public float Avance { get; private set; }     // metros recorridos por la trompa
        public int Arrollados { get; private set; }
        public int Pasadas { get; private set; }
        public bool Peligroso => Fase != FaseDelTren.Espera;
        public float Largo => (Destino - Origen).magnitude;
        public float SegundosHastaElPaso => Fase == FaseDelTren.Espera ? Espera - reloj + SegundosDeAviso : Fase == FaseDelTren.Aviso ? SegundosDeAviso - reloj : 0f;
        public float LargoDelTren => (Vagones + 1) * (LargoDeVagon + Separacion);

        Transform tren;
        Renderer[] focos;
        Renderer franja;
        Light[] luces;
        Vector3 dir;
        float reloj;
        AudioSource bocina, campana, rodar;

        protected override void Armar()
        {
            dir = (Destino - Origen).normalized;
            var giro = Quaternion.LookRotation(dir);
            var lado = giro * Vector3.right;
            var vias = KitDeEnemigo.Nodo(transform, "Vias", Vector3.zero);
            var balasto = KitDeAmbiente.Solido("balasto", new Color(0.23f, 0.21f, 0.19f));
            var riel = KitDeAmbiente.Solido("riel", new Color(0.55f, 0.56f, 0.6f), 0.75f, 0.85f);
            var durmiente = KitDeAmbiente.Solido("durmiente", new Color(0.17f, 0.1f, 0.06f));
            float largo = Largo;
            void Tira(string n, float x, float y, Vector3 tam, Material m)
            {
                var g = KitDeEnemigo.Pieza(vias, n, MallaProcedural.Caja(tam), m, Vector3.zero);
                g.transform.SetPositionAndRotation(Origen + dir * (largo * 0.5f) + lado * x + Vector3.up * y, giro);
            }
            Tira("Balasto", 0f, 0.02f, new Vector3(3.6f, 0.04f, largo), balasto);
            Tira("RielI", -0.72f, 0.14f, new Vector3(0.09f, 0.14f, largo), riel);
            Tira("RielD", 0.72f, 0.14f, new Vector3(0.09f, 0.14f, largo), riel);
            var tabla = MallaProcedural.Caja(new Vector3(2.3f, 0.08f, 0.28f));
            for (float z = 0.5f; z < largo; z += 0.85f)
                KitDeEnemigo.Pieza(vias, "Durmiente", tabla, durmiente, Vector3.zero).transform.SetPositionAndRotation(Origen + dir * z + Vector3.up * 0.07f, giro);
            KitDeAmbiente.Combinar(vias);

            var paso = Vector3.Lerp(Origen, Destino, Cruce);
            var rayas = KitDeAmbiente.Sombreado("Haz", new Color(1f, 0.15f, 0.05f, 0.35f));
            var f = KitDeEnemigo.Pieza(transform, "Franja", MallaProcedural.Caja(new Vector3(3.2f, 0.02f, 30f)), rayas, Vector3.zero);
            f.transform.SetPositionAndRotation(paso + Vector3.up * 0.2f, giro);
            franja = f; franja.enabled = false;

            var poste = KitDeAmbiente.Solido("poste", new Color(0.85f, 0.82f, 0.75f));
            var negro = KitDeAmbiente.Solido("negro", new Color(0.05f, 0.05f, 0.05f));
            focos = new Renderer[8]; luces = new Light[2];
            for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1f : 1f;
                var barrera = KitDeEnemigo.Nodo(transform, "Senal" + i, Vector3.zero);
                barrera.SetPositionAndRotation(paso + lado * (3.3f * s) + dir * (4.5f * s), giro);
                KitDeAmbiente.Caja(barrera, "Poste", new Vector3(0f, 1.3f, 0f), new Vector3(0.18f, 2.6f, 0.18f), poste, true);
                KitDeAmbiente.Caja(barrera, "Aspa1", new Vector3(0f, 2.75f, 0f), new Vector3(0.1f, 0.18f, 1.3f), poste, false, new Vector3(40f, 0f, 0f));
                KitDeAmbiente.Caja(barrera, "Aspa2", new Vector3(0f, 2.75f, 0f), new Vector3(0.1f, 0.18f, 1.3f), poste, false, new Vector3(-40f, 0f, 0f));
                KitDeAmbiente.Caja(barrera, "Tablero", new Vector3(0f, 2.1f, 0f), new Vector3(0.14f, 0.4f, 0.9f), negro, false);
                for (int j = 0; j < 4; j++)
                    focos[i * 4 + j] = KitDeEnemigo.Pieza(barrera, "Foco", MallaProcedural.Cupula(0.14f, 10, 3), KitDeAmbiente.Solido("foco", new Color(0.35f, 0.02f, 0.02f), 0.6f, 0f, Color.black),
                        new Vector3(j < 2 ? -0.1f : 0.1f, 2.1f, j % 2 == 0 ? -0.24f : 0.24f), new Vector3(0f, 0f, j < 2 ? 90f : -90f));
                var l = new GameObject("Roja").AddComponent<Light>();
                l.transform.SetParent(barrera, false); l.transform.localPosition = new Vector3(0f, 2.3f, 0f);
                l.type = LightType.Point; l.color = new Color(1f, 0.1f, 0.05f); l.range = 12f; l.intensity = 4f; l.enabled = false;
                luces[i] = l;
                if (i == 0) campana = KitDeAmbiente.Fuente(barrera, "campana", true, 45f, 0.8f);
            }
            if (Application.isPlaying) campana.Stop();

            ArmarTren();
            reloj = -Desfase;
            tren.gameObject.SetActive(false);
        }

        void ArmarTren()
        {
            tren = KitDeEnemigo.Nodo(transform, "Tren", Vector3.zero);
            tren.rotation = Quaternion.LookRotation(dir);
            var rojo = KitDeAmbiente.Solido("loco", new Color(0.5f, 0.09f, 0.06f), 0.5f, 0.3f);
            var gris = KitDeAmbiente.Solido("chasis", new Color(0.12f, 0.12f, 0.13f), 0.3f, 0.4f);
            var amarillo = KitDeAmbiente.Solido("franja", new Color(0.95f, 0.7f, 0.05f), 0.4f);
            var vidrio = KitDeAmbiente.Solido("vidrio", new Color(0.1f, 0.15f, 0.2f), 0.9f, 0.6f, new Color(0.5f, 0.45f, 0.25f));
            var carga = new[] { KitDeAmbiente.Solido("carga0", new Color(0.12f, 0.27f, 0.36f), 0.35f, 0.3f), KitDeAmbiente.Solido("carga1", new Color(0.36f, 0.2f, 0.1f), 0.35f, 0.3f), KitDeAmbiente.Solido("carga2", new Color(0.2f, 0.3f, 0.18f), 0.35f, 0.3f) };
            var rueda = MallaProcedural.Cilindro(0.48f, 0.2f, 12);
            for (int v = 0; v <= Vagones; v++)
            {
                var g = KitDeEnemigo.Nodo(tren, "Vagon" + v, new Vector3(0f, 0f, -v * (LargoDeVagon + Separacion) - LargoDeVagon * 0.5f));
                var cuerpo = g.gameObject.AddComponent<BoxCollider>();
                cuerpo.center = new Vector3(0f, 2.1f, 0f); cuerpo.size = new Vector3(Ancho, 3.2f, LargoDeVagon);
                KitDeAmbiente.Caja(g, "Chasis", new Vector3(0f, 0.95f, 0f), new Vector3(2.5f, 0.35f, LargoDeVagon), gris, false);
                if (v == 0)
                {
                    KitDeAmbiente.Caja(g, "Morro", new Vector3(0f, 1.95f, 1.4f), new Vector3(2.4f, 1.7f, 5.8f), rojo, false);
                    KitDeAmbiente.Caja(g, "Cabina", new Vector3(0f, 2.55f, -2.9f), new Vector3(2.8f, 2.9f, 2.8f), rojo, false);
                    KitDeAmbiente.Caja(g, "Ventanas", new Vector3(0f, 3.25f, -2.9f), new Vector3(2.84f, 0.8f, 2.2f), vidrio, false);
                    KitDeAmbiente.Caja(g, "Banda", new Vector3(0f, 1.45f, 0f), new Vector3(2.82f, 0.28f, LargoDeVagon - 0.4f), amarillo, false);
                    KitDeAmbiente.Caja(g, "Quitapiedras", new Vector3(0f, 0.6f, 4.75f), new Vector3(2.8f, 0.7f, 0.5f), amarillo, false, new Vector3(-25f, 0f, 0f));
                    KitDeEnemigo.Pieza(g, "Chimenea", MallaProcedural.TroncoDeCono(0.3f, 0.45f, 1f, 10), gris, new Vector3(0f, 3.2f, 2.4f));
                    var faro = KitDeEnemigo.Pieza(g, "Faro", MallaProcedural.Cupula(0.3f), KitDeAmbiente.Solido("faro", Color.white, 0.8f, 0f, Color.white * 4f), new Vector3(0f, 2.3f, 4.35f), new Vector3(90f, 0f, 0f));
                    var l = new GameObject("Haz").AddComponent<Light>();
                    l.transform.SetParent(faro.transform.parent, false); l.transform.localPosition = new Vector3(0f, 2.3f, 4.6f);
                    l.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);
                    l.type = LightType.Spot; l.range = 55f; l.spotAngle = 38f; l.intensity = 30f; l.color = new Color(1f, 0.95f, 0.8f);
                    var cono = KitDeEnemigo.Pieza(g, "Resplandor", MallasDeAmbiente.Embudo(16f, h => 0.3f + 2.2f * h, 16, 2), KitDeAmbiente.Sombreado("Haz", new Color(1f, 0.93f, 0.7f, 0.12f)), new Vector3(0f, 2.3f, 4.5f), new Vector3(92f, 0f, 0f));
                    cono.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    bocina = KitDeAmbiente.Fuente(g, "bocina", false, 220f);
                    rodar = KitDeAmbiente.Fuente(g, "tren", true, 90f);
                }
                else
                {
                    KitDeAmbiente.Caja(g, "Carga", new Vector3(0f, 2.4f, 0f), new Vector3(Ancho, 2.55f, LargoDeVagon - 0.5f), carga[v % 3], false);
                    for (int k = -3; k <= 3; k++) KitDeAmbiente.Caja(g, "Nervio", new Vector3(0f, 2.4f, k * 1.2f), new Vector3(Ancho + 0.08f, 2.4f, 0.12f), gris, false);
                }
                for (int i = 0; i < 4; i++)
                    KitDeEnemigo.Pieza(g, "Rueda", rueda, gris, new Vector3(i < 2 ? -0.82f : 0.62f, 0.66f, (i % 2 == 0 ? -1f : 1f) * 3.1f), new Vector3(0f, 0f, -90f));
                KitDeAmbiente.Combinar(g);
            }
        }

        // Punto dentro de la franja que ocupa el tren (con margen).
        public bool SobreLaVia(Vector3 p, float margen = 0.4f)
        {
            var d = p - Origen; d.y = 0f;
            var e = (Destino - Origen).normalized;
            float a = Vector3.Dot(d, e);
            return a > -margen && a < Largo + margen && (d - e * a).magnitude < Ancho * 0.5f + margen;
        }

        public override string Aviso(Vector3 p)
        {
            if (!Peligroso) return null;
            var d = p - Vector3.Lerp(Origen, Destino, Cruce);
            var e = (Destino - Origen).normalized;
            return (d - e * Vector3.Dot(d, e)).magnitude < 9f && Mathf.Abs(Vector3.Dot(d, e)) < 30f ? "¡TREN! SALÍ DE LA VIA" : null;
        }

        protected override void Avanzar(float dt)
        {
            reloj += dt;
            if (Fase == FaseDelTren.Espera && reloj >= Espera)
            {
                Fase = FaseDelTren.Aviso; reloj -= Espera;   // el sobrante pasa a la fase siguiente: el horario no se corre
                if (Application.isPlaying) { campana.Play(); KitDeAmbiente.SonarEn("bocina", Vector3.Lerp(Origen, Destino, Cruce), 0.9f); }
            }
            else if (Fase == FaseDelTren.Aviso && reloj >= SegundosDeAviso)
            {
                Fase = FaseDelTren.Paso; reloj -= SegundosDeAviso; Avance = 0f; Pasadas++;
                tren.gameObject.SetActive(true);
                tren.position = Origen;
                if (Application.isPlaying) { bocina.Play(); rodar.Play(); }
            }
            else if (Fase == FaseDelTren.Paso)
            {
                float antes = Avance;
                Avance = Velocidad * reloj;
                tren.position = Origen + dir * Avance;
                SP.Vfx.VfxModos.Tren(tren);
                Arrollar(antes, Avance);
                Sacudida.Sumar(Origen + dir * Mathf.Clamp(Vector3.Dot(Sacudida.Oyente - Origen, dir), Avance - LargoDelTren, Avance), 0.55f, 18f);
                if (Avance - LargoDelTren > Largo)
                {
                    Fase = FaseDelTren.Espera; reloj -= (Largo + LargoDelTren) / Velocidad;
                    tren.gameObject.SetActive(false);
                    if (Application.isPlaying) campana.Stop();
                }
            }
            bool alerta = Fase != FaseDelTren.Espera;
            bool alterna = Mathf.Repeat(Time.time * 2.4f, 1f) < 0.5f;
            for (int i = 0; i < focos.Length; i++)
                KitDeEnemigo.Iluminar(focos[i], new Color(1f, 0.05f, 0.02f), alerta && (i % 2 == 0) == alterna ? 7f : 0f);
            foreach (var l in luces) l.enabled = alerta && Application.isPlaying;
            franja.enabled = Fase == FaseDelTren.Aviso && alterna;
        }

        // Barre el tramo recorrido desde el ultimo paso: a 34 m/s no se puede saltear a nadie.
        void Arrollar(float antes, float ahora)
        {
            float cola = Mathf.Max(0f, antes - LargoDelTren), punta = Mathf.Min(Largo, ahora);
            if (punta <= cola) return;
            var centro = Origen + dir * ((cola + punta) * 0.5f) + Vector3.up * 2f;
            var lado = Vector3.Cross(Vector3.up, dir);
            foreach (var h in Afectables.EnCaja(centro, new Vector3(Ancho * 0.5f, 1.9f, (punta - cola) * 0.5f), Quaternion.LookRotation(dir), alcanzados))
            {
                Danar(h, Dano); Arrollados++;
                KitDeAmbiente.Estallido(Afectables.CentroDe(h), new Color(0.7f, 0.6f, 0.45f, 0.9f), 30, 9f, 0.35f, 0.7f);
                // Al costado: el cuerpo no queda dentro del tren.
                float s = Vector3.Dot(h.transform.position - Origen, lado) >= 0f ? 1f : -1f;
                Afectables.Mover(h, lado * (s * 2.2f));
            }
        }
    }
}
