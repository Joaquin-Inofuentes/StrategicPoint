using System;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Mision;
using SP.Niveles;
using SP.Presentation;
using SP.UI;

namespace SP.Enemigos
{
    // OFICIAL INHIBIDOR: mando y guerra electronica (plan 7.E). Gorra y capote, mochila de radio con antena larga y plato, pistola. Se queda
    // atras; cada EsperaDeRadio llama refuerzos (bengala), mejora la punteria de los suyos a 15 m e interfiere la senal del jugador a 25 m.
    public sealed class EnemigoOficial : EnemigoDeCampo
    {
        public const string Prefijo = "Oficial";
        public const int Vida = 120, TopeSimultaneo = 1;
        public const int RefuerzosPorTanda = 3, TandasMaximas = 4, DanoDePistola = 12;
        public const float EsperaDeRadio = 20f, RadioDeMando = 15f, FactorDePunteria = 0.6f, RadioDeInterferencia = 25f,
            RangoDeVision = 55f, AlcanceDePistola = 40f, DistanciaMinima = 20f, DistanciaMaxima = 38f;
        public static Color Acento => KitDeEnemigo.AcentoMagenta;
        static readonly Color UniformeDeOficial = new Color(0.62f, 0.62f, 0.74f);
        public override int VidaBase => Vida;
        public override SP.Presentation.IconoDeEnemigo Icono => SP.Presentation.IconoDeEnemigo.Antena;
        public static EnemigoOficial Aplicar(Soldier s) => KitDeEnemigo.Convertir<EnemigoOficial>(s, Prefijo, TopeSimultaneo);

        // El director que quiera controlar las tandas lo asigna: (punto, cantidad) => cuantos llegaron. Sin asignar, usa el director de la escena.
        public static Func<Vector3, int, int> Refuerzos;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Refuerzos = null;

        public enum Estado { Reposo, Posicionarse, Radio, Apuntando, Cubierto }
        public Estado EstadoActual { get; private set; } = Estado.Reposo;
        public int Llamadas { get; private set; }

        // -------------------------------------------------------------- aura (lo consultan las armas enemigas y la interferencia de senal)
        static bool Vigente(EnemigoDeCampo e) => e is EnemigoOficial && !e.Muerto && e.Soldado != null && e.Soldado.Health.IsAlive;

        // Dispersion de un tirador enemigo parado en 'punto': < 1 cerca de un oficial vivo.
        public static float FactorDeDispersion(Vector3 punto)
        {
            var vivos = Vivos;
            for (int i = 0; i < vivos.Count; i++)
                if (vivos[i] != null && Vigente(vivos[i]) && (vivos[i].transform.position - punto).sqrMagnitude <= RadioDeMando * RadioDeMando)
                    return FactorDePunteria;
            return 1f;
        }

        // 0 = senal limpia; a menos de RadioDeInterferencia va de 0,4 (borde) a 1 (encima).
        public static float InterferenciaEn(Vector3 punto)
        {
            float peor = 0f;
            var vivos = Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                if (vivos[i] == null || !Vigente(vivos[i])) continue;
                float d = Vector3.Distance(vivos[i].transform.position, punto);
                if (d < RadioDeInterferencia) peor = Mathf.Max(peor, Mathf.Lerp(1f, 0.4f, d / RadioDeInterferencia));
            }
            return peor;
        }

        CuerpoBipedo cuerpo;
        Transform plato, telefono, pistola, anillo;
        readonly Transform[] antena = new Transform[3];
        Renderer baliza, bandaDeGorra, aro, pantalla, fogonazo;
        Resorte golpe, latigo;
        float esperaRadio = 4f, esperaTiro = 2f, cubierto, proximaCobertura, agachado, destello, senala;

        protected override Vector3 TamanoDeColision => new Vector3(0.7f, 1.85f, 0.7f);
        protected override Transform CabezaDelModelo => cuerpo != null ? cuerpo.Cabeza : null;
        protected override float SegundosDeMuerte => 2.4f;

        // -------------------------------------------------------------- modelo
        protected override void ConstruirModelo(Transform raiz)
        {
            var capote = KitDeEnemigo.Material("oficial_capote", new Color(0.31f, 0.33f, 0.40f), 0.2f);
            var piel = KitDeEnemigo.Material("oficial_piel", new Color(0.55f, 0.40f, 0.30f), 0.15f);
            var luz = KitDeEnemigo.Luz(Acento);
            cuerpo = new CuerpoBipedo(raiz, KitDeEnemigo.Oliva, KitDeEnemigo.Caucho, capote, KitDeEnemigo.Caucho, 0.17f);
            var t = cuerpo.Torso; var c = cuerpo.Cabeza;
            KitDeEnemigo.Pieza(t, "Capote", MallaProcedural.Caja(new Vector3(0.44f, 0.58f, 0.28f), 0.06f), capote, new Vector3(0f, 0.34f, 0f));
            KitDeEnemigo.Pieza(cuerpo.Cadera, "Faldon", MallaProcedural.TroncoDeCono(0.34f, 0.24f, 0.56f, 8), capote, new Vector3(0f, -0.2f, -0.02f), escala: new Vector3(1f, 1f, 0.75f));
            KitDeEnemigo.Pieza(t, "Cinto", MallaProcedural.Caja(new Vector3(0.46f, 0.07f, 0.3f), 0.01f), KitDeEnemigo.Caucho, new Vector3(0f, 0.09f, 0f));
            for (int i = -1; i <= 1; i += 2)
            {
                KitDeEnemigo.Pieza(t, "Solapa", MallaProcedural.Cuna(new Vector3(0.11f, 0.2f, 0.05f)), KitDeEnemigo.Acero, new Vector3(0.09f * i, 0.5f, 0.15f), new Vector3(0f, 0f, 20f * i));
                KitDeEnemigo.Pieza(t, "Charretera", MallaProcedural.Caja(new Vector3(0.15f, 0.04f, 0.16f), 0.01f), luz, new Vector3(0.25f * i, 0.63f, 0f));
            }
            // Cabeza y gorra de plato.
            KitDeEnemigo.Pieza(c, "Rostro", MallaProcedural.Caja(new Vector3(0.2f, 0.22f, 0.2f), 0.05f), piel, Vector3.zero);
            KitDeEnemigo.Pieza(c, "Visera", MallaProcedural.Cuna(new Vector3(0.22f, 0.04f, 0.11f)), KitDeEnemigo.Caucho, new Vector3(0f, 0.1f, 0.14f));
            bandaDeGorra = KitDeEnemigo.Pieza(c, "Banda", MallaProcedural.Cilindro(0.135f, 0.045f, 12), luz, new Vector3(0f, 0.13f, 0f));
            KitDeEnemigo.Pieza(c, "Plato de gorra", MallaProcedural.TroncoDeCono(0.135f, 0.2f, 0.09f, 12), capote, new Vector3(0f, 0.2f, 0f));
            // Mochila de radio, plato y antena larga en tres tramos (se dobla al caer).
            KitDeEnemigo.Pieza(t, "Radio", MallaProcedural.Caja(new Vector3(0.38f, 0.46f, 0.22f), 0.035f), KitDeEnemigo.Acero, new Vector3(0f, 0.38f, -0.26f));
            pantalla = KitDeEnemigo.Pieza(t, "Pantalla", MallaProcedural.Caja(new Vector3(0.2f, 0.07f, 0.02f)), luz, new Vector3(0f, 0.45f, -0.38f));
            for (int i = 0; i < 3; i++)
                KitDeEnemigo.Pieza(t, "Perilla", MallaProcedural.Cilindro(0.025f, 0.04f, 6), KitDeEnemigo.Metal, new Vector3(-0.09f + 0.09f * i, 0.3f, -0.385f), new Vector3(90f, 0f, 0f));
            plato = KitDeEnemigo.Nodo(t, "Plato", new Vector3(-0.17f, 0.78f, -0.28f));
            KitDeEnemigo.Pieza(plato, "Soporte", MallaProcedural.Cilindro(0.02f, 0.18f, 6), KitDeEnemigo.Metal, new Vector3(0f, -0.09f, 0f));
            KitDeEnemigo.Pieza(plato, "Disco", MallaProcedural.TroncoDeCono(0.05f, 0.19f, 0.07f, 12), KitDeEnemigo.Metal, Vector3.zero, new Vector3(70f, 0f, 0f));
            KitDeEnemigo.Pieza(plato, "Foco", MallaProcedural.Capsula(0.028f, 0.07f, 6), luz, new Vector3(0f, 0.04f, 0.1f));
            Transform padre = t; var desde = new Vector3(0.14f, 0.6f, -0.3f);
            for (int i = 0; i < 3; i++)
            {
                antena[i] = KitDeEnemigo.Nodo(padre, "Antena" + i, desde);
                KitDeEnemigo.Pieza(antena[i], "Tramo", MallaProcedural.Cilindro(0.022f - 0.005f * i, 0.6f, 5), KitDeEnemigo.Metal, new Vector3(0f, 0.3f, 0f));
                padre = antena[i]; desde = new Vector3(0f, 0.6f, 0f);
            }
            baliza = KitDeEnemigo.Pieza(antena[2], "Baliza", MallaProcedural.Capsula(0.06f, 0.14f, 8), luz, new Vector3(0f, 0.5f, 0f));
            anillo = KitDeEnemigo.Nodo(antena[2], "Ondas", new Vector3(0f, 0.65f, 0f));
            aro = KitDeEnemigo.Pieza(anillo, "Aro", MallaProcedural.Anillo(0.2f, 0.018f, 16), luz, Vector3.zero);
            // Microtelefono en la mano izquierda, pistola en la derecha.
            telefono = KitDeEnemigo.Nodo(cuerpo.Brazos[0].Pie, "Microtelefono", Vector3.zero);
            KitDeEnemigo.Pieza(telefono, "Mango", MallaProcedural.Caja(new Vector3(0.05f, 0.2f, 0.06f), 0.015f), KitDeEnemigo.Caucho, Vector3.zero);
            KitDeEnemigo.Pieza(telefono, "Cable", MallaProcedural.Anillo(0.05f, 0.012f, 10), KitDeEnemigo.Caucho, new Vector3(0f, -0.13f, 0f));
            pistola = KitDeEnemigo.Nodo(cuerpo.Brazos[1].Pie, "Pistola", new Vector3(0f, -0.07f, 0f));
            KitDeEnemigo.Pieza(pistola, "Corredera", MallaProcedural.Caja(new Vector3(0.05f, 0.22f, 0.06f), 0.01f), KitDeEnemigo.Acero, new Vector3(0f, -0.06f, 0f));
            fogonazo = KitDeEnemigo.Pieza(pistola, "Fogonazo", MallaProcedural.TroncoDeCono(0.09f, 0.01f, 0.2f, 6), KitDeEnemigo.Luz(KitDeEnemigo.AcentoAmbar), new Vector3(0f, -0.28f, 0f), new Vector3(180f, 0f, 0f));
            fogonazo.enabled = false;
            SP.Tropa.PielDeSoldado.Vestir(SP.Tropa.NodosDePose.De(cuerpo), SP.Tropa.ClaseDeTropa.Francotirador, SP.Tropa.HornoDeSoldados.Uniforme(UniformeDeOficial), "Capote", "Rostro", "Cinto");
            InterferenciaDeSenal.Asegurar();
        }

        // -------------------------------------------------------------- IA
        float Plano(Vector3 p) { var d = p - transform.position; d.y = 0f; return d.magnitude; }

        protected override void Pensar(float dt)
        {
            esperaRadio -= dt; esperaTiro -= dt; cubierto -= dt; proximaCobertura -= dt;
            Blanco = KitDeEnemigo.BuscarBlanco(transform.position, RangoDeVision);

            if (EstadoActual == Estado.Radio)
            {
                if (Disparar(1.8f)) { Llamar(); EstadoActual = Estado.Reposo; }
                else if (!Avisando) EstadoActual = Estado.Reposo;
                return;
            }
            if (EstadoActual == Estado.Apuntando)
            {
                if (Blanco == null) { CancelarAviso(); EstadoActual = Estado.Reposo; return; }
                Mirar(Blanco.transform.position - transform.position, dt, 300f);
                if (Disparar(0.9f)) { Tirar(); EstadoActual = Estado.Reposo; }
                else if (!Avisando) EstadoActual = Estado.Reposo;
                return;
            }
            if (cubierto > 0f) { EstadoActual = Estado.Cubierto; return; }
            if (Blanco == null) { EstadoActual = Estado.Reposo; return; }

            float dist = Plano(Blanco.transform.position);
            if (esperaRadio <= 0f && Llamadas < TandasMaximas)
            {
                EstadoActual = Estado.Radio; Avisar(SfxKind.RadioOficial);
            }
            else if (esperaTiro <= 0f && dist <= AlcanceDePistola && KitDeEnemigo.LineaLibre(transform.position + Vector3.up * 0.5f, Blanco.transform.position, transform))
            {
                EstadoActual = Estado.Apuntando; Avisar(SfxKind.EmptyClick);
            }
            else if (dist < DistanciaMinima)
            {
                EstadoActual = Estado.Posicionarse;
                Avanzar(transform.position - (Blanco.transform.position - transform.position), 3.4f, dt);
            }
            else if (dist > DistanciaMaxima)
            {
                EstadoActual = Estado.Posicionarse;
                Avanzar(Blanco.transform.position, 2.6f, dt);
            }
            else
            {
                EstadoActual = Estado.Reposo;
                Mirar(Blanco.transform.position - transform.position, dt, 200f);
            }
        }

        void Llamar()
        {
            esperaRadio = EsperaDeRadio;
            Llamadas++;
            senala = 1.4f;
            var punto = transform.position - transform.forward * 8f;
            CB25_Bengala.Lanzar(transform.position + Vector3.up * 2f);
            CB22_HumoTactico.Lanzar(punto, 4f, 10f);   // cortina donde entra la tanda
            Pedir(punto, RefuerzosPorTanda);
        }

        int Pedir(Vector3 punto, int cantidad)
        {
            if (Refuerzos != null) return Refuerzos(punto, cantidad);
            if (!Application.isPlaying) return 0;
            var mision = MisionDirector.Activo ? MisionDirector.Instancia : null;
            var nivel = GuiaDeNivel.Actual as DirectorDeNivelBase;
            if (mision == null && nivel == null) return 0;
            int llegaron = 0;
            for (int i = 0; i < cantidad; i++)
            {
                var pos = punto + transform.right * ((i - (cantidad - 1) * 0.5f) * 2f);
                string nombre = "Enemigo_Oficial" + Llamadas + "_" + (i + 1);
                var s = mision != null ? mision.CrearEnemigo(nombre, pos, transform.eulerAngles.y)
                    : nivel.CrearEnemigo(nombre, pos, transform.eulerAngles.y, destino: Blanco != null ? Blanco.transform.position : (Vector3?)null);
                if (s == null) continue;
                if (mision != null && Blanco != null && s.Brain != null) s.Brain.IssueMoveOrder(Blanco.transform.position);
                llegaron++;
            }
            if (llegaron > 0) AlertQueue.Push("¡EL OFICIAL PIDIO REFUERZOS!", AlertPriority.Alta, 3f);
            return llegaron;
        }

        void Tirar()
        {
            esperaTiro = 2.4f;
            destello = 0.12f;
            if (Application.isPlaying) SP.Mensajeria.Suena.En(SfxKind.Shoot, transform.position + Vector3.up, 0.8f, 1.15f);
            if (Blanco == null || !KitDeEnemigo.LineaLibre(transform.position + Vector3.up * 0.5f, Blanco.transform.position, transform)) return;
            Blanco.Health.TakeDamage(DanoDePistola, Soldado.Id);
        }

        // -------------------------------------------------------------- animacion
        protected override void AlRecibirImpacto(int dano)
        {
            golpe.Impulso(Mathf.Clamp(dano * 7f, 90f, 280f));
            latigo.Impulso(160f);
            // Se cubre (agachado) un momento; la llamada en curso no se corta.
            if (EstadoActual != Estado.Radio && proximaCobertura <= 0f) { cubierto = 1.4f; proximaCobertura = 5f; CancelarAviso(); EstadoActual = Estado.Cubierto; }
        }

        protected override void Animar(float dt)
        {
            bool radio = EstadoActual == Estado.Radio, apunta = EstadoActual == Estado.Apuntando, seCubre = EstadoActual == Estado.Cubierto;
            agachado = Mathf.MoveTowards(agachado, seCubre ? 1f : 0f, 4f * dt);
            cuerpo.Caminar(transform.position, agachado, Reloj, dt);
            cuerpo.BalancearBrazos(Reloj);
            float torso = 4f + 8f * cuerpo.Marcha + 30f * agachado - golpe.Tick(dt);
            float giro = Mathf.Sin(Reloj * 0.5f) * 9f * (1f - cuerpo.Marcha);
            float cabeza = -torso * 0.6f, cabezaLado = Mathf.Sin(Reloj * 0.8f) * 25f * (1f - cuerpo.Marcha);
            senala -= dt;

            if (radio)
            {
                cuerpo.Brazos[0].Pose(-28f, -135f);   // microtelefono al oido
                cuerpo.Brazos[1].Pose(-70f + Mathf.Sin(Reloj * 7f) * 25f, -35f);   // gesticula
                giro = Mathf.Sin(Reloj * 4f) * 12f; cabezaLado = -15f; cabeza += Mathf.Sin(Reloj * 11f) * 4f;
            }
            else if (apunta)
            {
                cuerpo.Brazos[1].Pose(-90f, -3f);
                cuerpo.Brazos[0].Pose(20f, -40f);
                giro = -18f; cabezaLado = 18f;
            }
            else if (senala > 0f)
            {
                cuerpo.Brazos[1].Pose(-105f, -5f);   // senala al frente
            }
            else if (seCubre)
            {
                cuerpo.Brazos[0].Pose(-120f, -100f);   // se sujeta la gorra
                cuerpo.Brazos[1].Pose(-40f, -60f);
            }
            if (destello > 0f)
            {
                destello -= dt;
                cuerpo.Brazos[1].Pose(-112f, -10f);   // retroceso
            }
            fogonazo.enabled = destello > 0f;
            pistola.gameObject.SetActive(!radio);
            telefono.localPosition = radio ? Vector3.zero : new Vector3(0f, -0.05f, 0f);

            cuerpo.Torso.localRotation = Quaternion.Euler(torso, giro, 0f);
            cuerpo.Cabeza.localRotation = Quaternion.Euler(cabeza, cabezaLado, 0f);

            float vaiven = latigo.Tick(dt, 90f, 5f) + Mathf.Sin(Reloj * 3f) * 1.5f + Mathf.Sin(cuerpo.Fase * Mathf.PI * 4f) * 4f * cuerpo.Marcha;
            for (int i = 0; i < 3; i++) antena[i].localRotation = Quaternion.Euler(vaiven * (0.5f + 0.4f * i) - (i == 0 ? torso * 0.8f : 0f), 0f, 0f);
            AnimacionProcedural.Girar(plato, Vector3.up, radio ? 420f : 70f, dt);
            float onda = Mathf.Repeat(Reloj * (radio ? 2.4f : 0.8f), 1f);
            anillo.localScale = Vector3.one * Mathf.Lerp(0.4f, radio ? 3.2f : 1.8f, onda);

            KitDeEnemigo.Iluminar(aro, ColorDeAviso(Acento), (1f - onda) * 5f);
            KitDeEnemigo.Iluminar(baliza, ColorDeAviso(Acento), Avisando ? (Mathf.Repeat(Reloj * 8f, 1f) < 0.5f ? 8f : 1f) : Reloj % 1.2f < 0.25f ? 6f : 1.5f);
            KitDeEnemigo.Iluminar(bandaDeGorra, ColorDeAviso(Acento), apunta ? (Mathf.Repeat(Reloj * 8f, 1f) < 0.5f ? 7f : 1f) : 2f);
            KitDeEnemigo.Iluminar(pantalla, ColorDeAviso(Acento), 1.5f + Mathf.Abs(Mathf.Sin(Reloj * (radio ? 17f : 5f))) * 2f);
        }

        protected override void AlMorir()
        {
            fogonazo.enabled = false;
            aro.enabled = false;
        }

        // Cae de rodillas, se desploma hacia atras y la antena se quiebra tramo por tramo.
        protected override void AnimarMuerte(float dt)
        {
            float rodillas = Mathf.Clamp01(TiempoMuerto / 0.45f);
            float caida = Mathf.Clamp01((TiempoMuerto - 0.35f) / 0.55f);
            cuerpo.Caminar(transform.position, rodillas * 0.9f, 0f, dt);
            for (int i = 0; i < 2; i++) cuerpo.Brazos[i].Pose(-30f * rodillas + 70f * caida * (i == 0 ? 1f : 0.6f), -25f);
            cuerpo.Torso.localRotation = Quaternion.Euler(18f * rodillas * (1f - caida), 0f, 0f);
            cuerpo.Cabeza.localRotation = Quaternion.Euler(20f * rodillas - 40f * caida, 0f, 0f);
            AnimacionProcedural.Desplome(Modelo, Mathf.Max(0f, TiempoMuerto - 0.35f), 0.55f, -82f, Vector3.right, 0.18f);
            for (int i = 0; i < 3; i++)
            {
                float k = Mathf.Clamp01((TiempoMuerto - 0.8f - 0.25f * i) / 0.3f);
                antena[i].localRotation = Quaternion.Euler(k * k * (i == 0 ? 35f : 75f), 0f, k * (i - 1) * 25f);
            }
            float apagado = Mathf.Clamp01(1f - TiempoMuerto / 1.6f);
            float chispa = Mathf.Repeat(TiempoMuerto * 11f, 1f) < 0.5f ? 1f : 0.15f;
            KitDeEnemigo.Iluminar(baliza, ColorDeAviso(Acento), 6f * apagado * chispa);
            KitDeEnemigo.Iluminar(pantalla, ColorDeAviso(Acento), 3f * apagado * chispa);
            KitDeEnemigo.Iluminar(bandaDeGorra, ColorDeAviso(Acento), 2f * apagado);
        }
    }
}
