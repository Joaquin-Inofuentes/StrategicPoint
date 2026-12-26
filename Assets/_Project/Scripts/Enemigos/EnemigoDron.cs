using UnityEngine;
using SP.Actors;
using SP.Efectos;
using SP.Presentation;

namespace SP.Enemigos
{
    // DRON "AVISPA": kamikaze volador (plan 7.E). Vuela sin NavMesh (direccion + rayos), mueve su transform.
    //   PATRULLA  sube a 6 m y da vueltas alrededor de donde aparecio.
    //   ALERTA    ve a un blanco: se planta, lo encara y pita cada vez mas rapido (aviso >= 1,2 s).
    //   PICADA    se lanza contra el blanco y estalla a 3,5 m (radio 4 m) o al chocar.
    //   CAIDA     derribado: cae en espiral humeante y estalla donde toca el piso (contrajuego: mas lejos de 4 m no dana).
    public sealed class EnemigoDron : EnemigoDeCampo
    {
        public enum Fase { Patrulla, Alerta, Picada, Caida, Estallado }

        public const string Prefijo = "Dron";
        public const int Vida = 40, TopeSimultaneo = 6;
        public const int Dano = 60;
        public const float AlturaDeVuelo = 6f, RangoDeDeteccion = 35f, RadioDeExplosion = 4f, DistanciaDeDetonacion = 3.5f;
        public const float SegundosDeAlerta = 1.2f, VelocidadDePatrulla = 3f, VelocidadDePicada = 12f, RadioDeRonda = 6f;
        const float SegundosMaximosDePicada = 6f;
        static readonly Vector3 CentroDelCuerpo = new Vector3(0f, SoldierMotor.PivoteSobrePiso, 0f);

        public static Color Acento => KitDeEnemigo.AcentoRojo;
        public override int VidaBase => Vida;
        public override SP.Presentation.IconoDeEnemigo Icono => SP.Presentation.IconoDeEnemigo.Helice;
        protected override Vector3 TamanoDeColision => new Vector3(0.95f, 0.45f, 0.95f);
        protected override float AlturaDeColision => SoldierMotor.PivoteSobrePiso - 0.225f;   // la caja queda centrada en el pivote
        protected override float SegundosDeMuerte => 4f;

        public Fase Estado { get; private set; } = Fase.Patrulla;
        public int Explosiones { get; private set; }
        public Vector3 PuntoDeEstallido { get; private set; }

        public static EnemigoDron Aplicar(Soldier s) => KitDeEnemigo.Convertir<EnemigoDron>(s, Prefijo, TopeSimultaneo);

        Transform cuerpo, carga;
        readonly Transform[] helices = new Transform[4];
        Renderer ojo, baliza, punta;
        Light luz;
        Renderer aroDePicada;
        Vector3 casa, velocidad;
        float suelo, proximoSuelo, angulo, desdeFase, proximoPitido, proximoZumbido, proximoHumo, caidaVertical;
        Resorte alabeo, cabeceo, pendulo;
        Oscilador flotacion;
        static readonly RaycastHit[] golpes = new RaycastHit[12];

        // -------------------------------------------------------------- modelo
        protected override void ConstruirModelo(Transform raiz)
        {
            casa = transform.position;
            suelo = transform.position.y - SoldierMotor.PivoteSobrePiso;
            angulo = (Soldado.Id % 12) * 30f * Mathf.Deg2Rad;

            var acero = KitDeEnemigo.Acero; var metal = KitDeEnemigo.Metal; var oliva = KitDeEnemigo.Oliva; var goma = KitDeEnemigo.Caucho;
            var rojo = KitDeEnemigo.Luz(Acento);

            cuerpo = KitDeEnemigo.Nodo(raiz, "Cuerpo", CentroDelCuerpo);
            KitDeEnemigo.Pieza(cuerpo, "Fuselaje", MallaProcedural.Capsula(0.14f, 0.52f, 8), acero, Vector3.zero, new Vector3(90f, 0f, 0f));
            KitDeEnemigo.Pieza(cuerpo, "Caparazon", MallaProcedural.Cupula(0.13f, 8, 2), oliva, new Vector3(0f, 0.08f, -0.02f), null, new Vector3(1f, 0.8f, 1.35f));
            KitDeEnemigo.Pieza(cuerpo, "AroDelOjo", MallaProcedural.Anillo(0.085f, 0.03f, 12), metal, new Vector3(0f, 0f, 0.265f), new Vector3(90f, 0f, 0f));
            ojo = KitDeEnemigo.Pieza(cuerpo, "Ojo", MallaProcedural.Cupula(0.075f, 10, 3), rojo, new Vector3(0f, 0f, 0.245f), new Vector3(90f, 0f, 0f));
            KitDeEnemigo.Pieza(cuerpo, "Cola", MallaProcedural.Cuna(new Vector3(0.04f, 0.16f, 0.16f)), oliva, new Vector3(0f, 0.08f, -0.3f), new Vector3(0f, 180f, 0f));

            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -1f : 1f, z = i < 2 ? 1f : -1f;
                var extremo = new Vector3(x * 0.4f, 0.03f, z * 0.38f);
                float yaw = Mathf.Atan2(extremo.x, extremo.z) * Mathf.Rad2Deg;
                KitDeEnemigo.Pieza(cuerpo, "Brazo" + i, MallaProcedural.Caja(new Vector3(0.06f, 0.04f, 0.46f), 0.012f), metal, extremo * 0.55f, new Vector3(0f, yaw, 0f));
                KitDeEnemigo.Pieza(cuerpo, "Motor" + i, MallaProcedural.TroncoDeCono(0.06f, 0.045f, 0.1f, 8), acero, extremo + Vector3.up * 0.02f);
                KitDeEnemigo.Pieza(cuerpo, "Protector" + i, MallaProcedural.Anillo(0.22f, 0.025f, 14), metal, extremo + Vector3.up * 0.08f);
                helices[i] = KitDeEnemigo.Nodo(cuerpo, "Helice" + i, extremo + Vector3.up * 0.09f, new Vector3(0f, i * 45f, 0f));
                KitDeEnemigo.Pieza(helices[i], "PalaA", MallaProcedural.Caja(new Vector3(0.39f, 0.008f, 0.045f)), goma, Vector3.zero);
                KitDeEnemigo.Pieza(helices[i], "PalaB", MallaProcedural.Caja(new Vector3(0.045f, 0.008f, 0.39f)), goma, Vector3.zero);
            }

            for (int i = -1; i <= 1; i += 2)
            {
                KitDeEnemigo.Pieza(cuerpo, "Patin" + i, MallaProcedural.Caja(new Vector3(0.025f, 0.025f, 0.4f)), goma, new Vector3(i * 0.17f, -0.22f, 0f));
                KitDeEnemigo.Pieza(cuerpo, "Puntal" + i, MallaProcedural.Caja(new Vector3(0.022f, 0.17f, 0.022f)), metal, new Vector3(i * 0.14f, -0.14f, 0f), new Vector3(0f, 0f, i * 22f));
            }

            carga = KitDeEnemigo.Nodo(cuerpo, "Carga", new Vector3(0f, -0.12f, 0f));
            KitDeEnemigo.Pieza(carga, "Explosivo", MallaProcedural.Caja(new Vector3(0.17f, 0.13f, 0.24f), 0.03f), oliva, new Vector3(0f, -0.13f, 0f));
            KitDeEnemigo.Pieza(carga, "CintaA", MallaProcedural.Caja(new Vector3(0.18f, 0.14f, 0.025f)), goma, new Vector3(0f, -0.13f, 0.06f));
            KitDeEnemigo.Pieza(carga, "CintaB", MallaProcedural.Caja(new Vector3(0.18f, 0.14f, 0.025f)), goma, new Vector3(0f, -0.13f, -0.06f));
            KitDeEnemigo.Pieza(carga, "Cable", MallaProcedural.Cilindro(0.008f, 0.1f, 5), goma, new Vector3(0f, -0.04f, 0f));
            baliza = KitDeEnemigo.Pieza(carga, "Baliza", MallaProcedural.Cupula(0.035f, 8, 2), rojo, new Vector3(0f, -0.195f, 0f), new Vector3(180f, 0f, 0f));

            KitDeEnemigo.Pieza(cuerpo, "Antena", MallaProcedural.Cilindro(0.008f, 0.22f, 5), metal, new Vector3(0f, 0.27f, -0.14f), new Vector3(-20f, 0f, 0f));
            punta = KitDeEnemigo.Pieza(cuerpo, "PuntaDeAntena", MallaProcedural.Caja(Vector3.one * 0.035f, 0.01f), rojo, new Vector3(0f, 0.375f, -0.178f));

            luz = KitDeEnemigo.Nodo(cuerpo, "Luz", new Vector3(0f, -0.05f, 0.4f)).gameObject.AddComponent<Light>();
            luz.type = LightType.Point; luz.color = Acento; luz.range = 4f; luz.intensity = 1.2f; luz.shadows = LightShadows.None;

            // Contra el cielo de noche mide menos de un metro: disco rojo fijo en la panza y aro en el piso durante la picada.
            KitDeEnemigo.Pieza(cuerpo, "LuzDeVientre", MallaProcedural.Anillo(0.13f, 0.045f, 14), rojo, new Vector3(0f, -0.11f, 0f));
            aroDePicada = KitDeEnemigo.Pieza(raiz, "AroDePicada", MallaProcedural.Anillo(0.9f, 0.09f, 24), rojo, Vector3.zero);
            aroDePicada.enabled = false;
        }

        // -------------------------------------------------------------- logica
        protected override void Pensar(float dt)
        {
            desdeFase += dt;
            MedirSuelo();
            switch (Estado)
            {
                case Fase.Patrulla:
                {
                    // Dominio: lo mandan a un punto y la ronda se muda hacia alli (sale del cuartel).
                    if (DestinoDeMarcha.HasValue)
                        casa = Vector3.MoveTowards(casa, new Vector3(DestinoDeMarcha.Value.x, casa.y, DestinoDeMarcha.Value.z), VelocidadDePatrulla * dt);
                    angulo += VelocidadDePatrulla / RadioDeRonda * dt;
                    var meta = casa + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * RadioDeRonda;
                    meta.y = suelo + AlturaDeVuelo;
                    Volar(meta, VelocidadDePatrulla, dt);
                    Mirar(velocidad, dt, 220f);
                    if (transform.position.y < suelo + AlturaDeVuelo - 2f) break;   // primero despega
                    var visto = KitDeEnemigo.BuscarBlanco(transform.position, RangoDeDeteccion);
                    if (visto != null && Ve(visto)) { Blanco = visto; Cambiar(Fase.Alerta); }
                    break;
                }
                case Fase.Alerta:
                {
                    if (!Vivo(Blanco) || !Ve(Blanco)) { CancelarAviso(); Cambiar(Fase.Patrulla); break; }
                    Avisar(SfxKind.DronPitido);
                    velocidad = Vector3.MoveTowards(velocidad, Vector3.zero, 12f * dt);
                    Mover(velocidad * dt);
                    Mirar(Blanco.transform.position - transform.position, dt, 360f);
                    Pitar(Mathf.Lerp(0.35f, 0.12f, desdeFase / SegundosDeAlerta));
                    if (Disparar(SegundosDeAlerta)) Cambiar(Fase.Picada);
                    break;
                }
                case Fase.Picada:
                {
                    if (!Vivo(Blanco)) { Blanco = null; Cambiar(Fase.Patrulla); break; }
                    var haciaEl = Blanco.transform.position - transform.position;
                    if (haciaEl.magnitude <= DistanciaDeDetonacion || desdeFase >= SegundosMaximosDePicada) { Estallar(Soldado.Id); break; }
                    velocidad = Vector3.MoveTowards(velocidad, haciaEl.normalized * VelocidadDePicada, 24f * dt);
                    Mirar(haciaEl, dt, 540f);
                    Pitar(0.1f);
                    var paso = velocidad * dt;
                    // no pasarse del punto de detonacion en un cuadro largo
                    float tope = haciaEl.magnitude - DistanciaDeDetonacion * 0.9f;
                    if (paso.magnitude > tope) paso = paso.normalized * tope;
                    if (Choca(transform.position, paso, out var golpe)) { transform.position = golpe; Estallar(Soldado.Id); }
                    else transform.position += paso;
                    break;
                }
            }
            if (Estado != Fase.Estallado && Application.isPlaying && Reloj >= proximoZumbido)
            {
                proximoZumbido = Reloj + 0.9f;
                AudioDirector.PlayAt(SfxKind.DronZumbido, transform.position, 0.45f, 0.4f);
            }
        }

        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && !s.Encarcelado;
        bool Ve(Soldier s) => KitDeEnemigo.LineaLibre(transform.position, s.transform.position + Vector3.up * 0.4f, transform);
        void Cambiar(Fase f) { Estado = f; desdeFase = 0f; }

        void Pitar(float cada)
        {
            if (!Application.isPlaying || Reloj < proximoPitido) return;
            proximoPitido = Reloj + cada;
            AudioDirector.PlayAt(SfxKind.DronPitido, transform.position, 0.7f, 1f);
        }

        void MedirSuelo()
        {
            if (Reloj < proximoSuelo) return;
            proximoSuelo = Reloj + 0.25f;
            int n = Physics.RaycastNonAlloc(transform.position, Vector3.down, golpes, 40f, ~0, QueryTriggerInteraction.Ignore);
            float mejor = float.MaxValue;
            for (int i = 0; i < n; i++)
                if (golpes[i].distance < mejor && Solido(golpes[i].collider)) { mejor = golpes[i].distance; suelo = golpes[i].point.y; }
        }

        bool Solido(Collider c) => !c.transform.IsChildOf(transform) && c.GetComponentInParent<Soldier>() == null;

        bool Choca(Vector3 desde, Vector3 paso, out Vector3 punto)
        {
            punto = desde;
            float largo = paso.magnitude;
            if (largo < 0.0001f) return false;
            int n = Physics.RaycastNonAlloc(desde, paso / largo, golpes, largo + 0.4f, ~0, QueryTriggerInteraction.Ignore);
            float mejor = float.MaxValue;
            for (int i = 0; i < n; i++)
                if (golpes[i].distance < mejor && Solido(golpes[i].collider)) { mejor = golpes[i].distance; punto = desde + paso / largo * Mathf.Max(0f, golpes[i].distance - 0.35f); }
            return mejor < float.MaxValue;
        }

        void Volar(Vector3 meta, float rapidez, float dt)
        {
            var d = meta - transform.position;
            var deseada = Vector3.ClampMagnitude(d * 1.5f, rapidez);
            deseada.y = Mathf.Clamp(d.y * 1.5f, -4f, 4f);
            velocidad = Vector3.MoveTowards(velocidad, deseada, 9f * dt);
            Mover(velocidad * dt);
        }

        // Con un obstaculo delante sube para pasarlo por arriba.
        void Mover(Vector3 paso)
        {
            if (Choca(transform.position, paso, out _)) { velocidad = Vector3.up * 3f; paso = Vector3.up * paso.magnitude; }
            transform.position += paso;
        }

        void Estallar(int atacanteId)
        {
            if (Estado == Fase.Estallado) return;
            Cambiar(Fase.Estallado);
            Explosiones++;
            var centro = transform.position;
            PuntoDeEstallido = centro;
            KitDeEnemigo.DanarEnRadio(centro, RadioDeExplosion, Dano, atacanteId);
            InfluenciaDeCampo.Explosion(centro, RadioDeExplosion);
            if (Application.isPlaying)
            {
                ImpactFx.SpawnExplosion(centro, RadioDeExplosion * 0.7f, centro.y - suelo < 1.5f);
                AudioDirector.PlayAt(SfxKind.Explosion, centro, 0.8f, 1f);
            }
            if (Modelo != null) Modelo.gameObject.SetActive(false);
            var vida = Soldado.Health;
            if (vida.IsAlive) vida.AplicarDanoDeGuion(vida.Current);
        }

        // -------------------------------------------------------------- animacion
        protected override void Animar(float dt)
        {
            float giro = Estado == Fase.Picada ? 3200f : 2200f;
            for (int i = 0; i < helices.Length; i++) AnimacionProcedural.Girar(helices[i], Vector3.up, i == 0 || i == 3 ? giro : -giro, dt);

            flotacion.Avanzar(dt * 1.3f);
            float tiemblo = Estado == Fase.Alerta ? Mathf.Sin(Reloj * 70f) * 0.02f : 0f;
            cuerpo.localPosition = CentroDelCuerpo + new Vector3(tiemblo, flotacion.Seno() * (Estado == Fase.Picada ? 0.01f : 0.07f), 0f);

            var local = transform.InverseTransformDirection(velocidad);
            float horizontal = new Vector2(local.x, local.z).magnitude;
            float picada = Estado == Fase.Picada ? Mathf.Atan2(-local.y, Mathf.Max(0.1f, horizontal)) * Mathf.Rad2Deg : local.z * 4f;
            if (Estado == Fase.Alerta) picada = -16f;   // se encabrita antes de lanzarse
            cabeceo.Tick(dt, 90f, 10f);
            alabeo.Tick(dt, 90f, 7f);
            var meta = Quaternion.Euler(Mathf.Clamp(picada, -25f, 70f) + cabeceo.Valor, 0f, -local.x * 6f - (Estado == Fase.Patrulla ? 8f : 0f) + alabeo.Valor);
            cuerpo.localRotation = Quaternion.Slerp(cuerpo.localRotation, meta, 1f - Mathf.Exp(-10f * dt));

            pendulo.Impulso(-local.z * 40f * dt);
            carga.localRotation = Quaternion.Euler(pendulo.Tick(dt, 40f, 2.5f) + flotacion.Seno(0.25f) * 5f, 0f, -alabeo.Valor * 0.5f);

            bool atacando = Avisando || Estado == Fase.Picada;
            float ritmo = Estado == Fase.Picada ? 14f : Avisando ? 4f + desdeFase * 8f : 1f;
            bool prendida = Mathf.Repeat(Reloj * ritmo, 1f) < 0.5f;
            KitDeEnemigo.Iluminar(baliza, Acento, prendida ? 4f : 0.2f);
            KitDeEnemigo.Iluminar(punta, Acento, prendida ? 0.2f : 3f);
            KitDeEnemigo.Iluminar(ojo, Acento, atacando ? (prendida ? 6f : 2f) : 2.5f);
            luz.intensity = atacando ? (prendida ? 4f : 1f) : 1.2f;
            luz.range = atacando ? 7f : 4f;
            aroDePicada.enabled = atacando;
            if (atacando) aroDePicada.transform.SetPositionAndRotation(new Vector3(transform.position.x, suelo + 0.08f, transform.position.z), Quaternion.identity);
        }

        protected override void AlRecibirImpacto(int dano)
        {
            float lado = (Ataques + Avisos + dano) % 2 == 0 ? 1f : -1f;
            alabeo.Impulso(lado * Mathf.Min(500f, 120f + dano * 8f));
            cabeceo.Impulso(-200f);
            velocidad += Vector3.down * 1.5f;
        }

        protected override void AlMorir()
        {
            if (Estado == Fase.Estallado) return;
            Cambiar(Fase.Caida);
            caidaVertical = 0f;
        }

        protected override void AnimarMuerte(float dt)
        {
            aroDePicada.enabled = false;
            if (Estado != Fase.Caida) return;
            MedirSuelo();
            for (int i = 1; i < helices.Length; i++)   // un rotor queda trabado
                AnimacionProcedural.Girar(helices[i], Vector3.up, Mathf.Lerp(1800f, 300f, TiempoMuerto), dt);
            cuerpo.localRotation *= Quaternion.Euler(0f, 0f, 70f * dt);
            bool prendida = Mathf.Repeat((Reloj) * 17f, 1f) < 0.5f;
            KitDeEnemigo.Iluminar(ojo, Acento, prendida ? 4f : 0f);
            luz.intensity = prendida ? 3f : 0f;
            if (Application.isPlaying && Reloj >= proximoHumo)
            {
                proximoHumo = Reloj + 0.06f;
                SpriteFx.Lanzar("smoke_02", transform.position, new Color(0.18f, 0.17f, 0.17f, 0.75f), 0.25f, 1.1f, 1f, 40f, Vector3.up * 0.6f, 1f, 1);
            }
            // el pivote baja hasta que el fuselaje toca el piso
            if (AnimacionProcedural.CaidaEnEspiral(transform, ref caidaVertical, TiempoMuerto, suelo - SoldierMotor.PivoteSobrePiso + 0.2f, dt))
                Estallar(-1);
        }

        protected override void AlLiberar()
        {
            if (luz != null) luz.enabled = false;
        }
    }
}
