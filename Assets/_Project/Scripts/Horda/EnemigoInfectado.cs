using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Presentation;
using SP.Zombis;

namespace SP.Horda
{
    // Un infectado es un soldado enemigo con otro cuerpo y otra cabeza, como el Fogonero o el Dron: las balas, las granadas, el cuchillo, la
    // mira de tus aliados, el minimapa y los conteos de la campana lo tratan igual que a cualquier rival.
    public sealed partial class EnemigoInfectado : EnemigoDeCampo
    {
        public const string Prefijo = "Infectado";
        public const float Vista = 400f, RadioDelEstallido = 4.2f, Separacion = 0.95f, SegundosEntreGritos = 14f, DistanciaDeGrito = 24f, SegundosDeGrito = 1.6f;
        public const int LlamaElCampanero = 4, CapasDelColoso = 3;

        public EspecieDeInfectado Especie { get; private set; }
        public FichaDeInfectado Ficha => CatalogoDeInfectados.De(Especie);
        public int Gritos { get; private set; }
        public float Fuerza = 1f, Prisa = 1f;     // lo que sube con las olas
        public Action<EnemigoInfectado> AlGritar;

        static readonly List<EnemigoInfectado> activos = new List<EnemigoInfectado>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => activos.Clear();

        int vida;
        float espera, proximoGrito = 3f, empujon;
        CuerpoBipedo cuerpo;

        public override int VidaBase => vida > 0 ? vida : Ficha.Vida;
        public override IconoDeEnemigo Icono => IconoDeEnemigo.Mina;
        protected override Vector3 TamanoDeColision => new Vector3(0.6f, 1.75f, 0.6f) * Ficha.Escala;
        protected override Transform CabezaDelModelo => cuerpo?.Cabeza;
        protected override float SegundosDeMuerte => 1.2f;

        static string NombreDe(EspecieDeInfectado especie, int id) => Prefijo + "_" + especie + "_" + id;

        // Vuelve de la reserva: lo propio de cada vida que la foto no trae.
        protected override void AlRearmar()
        {
            espera = 0f; proximoGrito = 3f; empujon = 0f; Gritos = 0;
            if (Especie == EspecieDeInfectado.Coloso) Soldado.Health.CapasDeCabeza = CapasDelColoso;
        }

        // vidaDeLaOla: 0 = la de su ficha.
        public static EnemigoInfectado Aplicar(Soldier s, EspecieDeInfectado especie, int vidaDeLaOla = 0)
        {
            if (!KitDeEnemigo.PuedeConvertir(s)) return null;
            s.gameObject.name = NombreDe(especie, s.Id);
            var e = s.gameObject.AddComponent<EnemigoInfectado>();
            e.Especie = especie; e.vida = vidaDeLaOla;
            e.Registrar();
            if (!Application.isPlaying) e.Montar();
            return e;
        }

        // Alta comun de las olas y de la campaña.
        public static EnemigoInfectado Nacer(GameObject prefab, Transform padre, string nombre, EspecieDeInfectado especie, int vidaFinal, Vector3 punto, Vector3 hacia)
        {
            var s = SP.Tropa.FabricaDeSoldados.Crear(new SP.Tropa.PedidoDeSoldado
            {
                Prefab = prefab, Padre = padre, Nombre = nombre, Bando = TeamId.Enemy, Rol = RoleType.Enemy, Vida = CatalogoDeInfectados.De(especie).Vida, Punto = punto,
                Rumbo = Quaternion.LookRotation(hacia.sqrMagnitude > 0.01f ? hacia.normalized : Vector3.forward), RadioDeMalla = 4f,
                Especial = 1 + (int)especie,
            });
            // De la reserva sale ya convertido (misma especie): solo se le pone la vida de esta ola y se lo vuelve a presentar.
            if (s != null && s.TryGetComponent<EnemigoInfectado>(out var usado))
            {
                s.gameObject.name = NombreDe(especie, s.Id);
                usado.vida = vidaFinal;
                usado.Rearmar();
                return usado;
            }
            var i = Aplicar(s, especie, vidaFinal);
            if (i == null) { SP.Tropa.FabricaDeSoldados.Retirar(s); return null; }
            i.PrefabDeReserva = prefab; i.ClaseDeReserva = 1 + (int)especie;
            i.FotoParaLaReserva();   // fuera de Play ya se monto en Aplicar; en Play la foto se toma al montarse
            return i;
        }

        void OnEnable() { if (!activos.Contains(this)) activos.Add(this); }
        void OnDisable() { activos.Remove(this); Soltar(); }

        protected override void ConstruirModelo(Transform raiz)
        {
            var f = Ficha;
            var piel = KitDeEnemigo.Material("infectado_piel_" + f.Especie, f.Piel, 0.2f, 0f, f.Piel * 0.28f);   // un brillo leve: de noche se tienen que ver
            var ropa = KitDeEnemigo.Material("infectado_ropa_" + f.Especie, f.Ropa, 0.1f, 0f, f.Ropa * 0.22f);
            cuerpo = Infectado.ArmarCuerpo(raiz, ropa, piel, f.Ancho, f.Panza);
            raiz.localScale = Vector3.one * f.Escala;
            // Ojos encendidos y boca abierta: de noche es lo primero que se ve.
            var ojo = KitDeEnemigo.Luz(new Color(1f, 0.35f, 0.12f));
            for (int i = -1; i <= 1; i += 2)
                KitDeEnemigo.Pieza(cuerpo.Cabeza, "Ojo" + i, MallaProcedural.Capsula(0.024f, 0.05f, 6), ojo, new Vector3(i * 0.05f, 0.08f, 0.112f), new Vector3(0f, 0f, 90f));
            KitDeEnemigo.Pieza(cuerpo.Cabeza, "Boca", MallaProcedural.Caja(new Vector3(0.085f, 0.06f, 0.03f), 0.012f), KitDeEnemigo.Caucho, new Vector3(0f, -0.02f, 0.112f));
            cuerpo.Torso.localRotation = Quaternion.Euler(f.Especie == EspecieDeInfectado.Corredor ? 30f : 18f, 0f, f.Especie == EspecieDeInfectado.Campanero ? 0f : 5f);
            if (f.Especie == EspecieDeInfectado.Campanero)
                KitDeEnemigo.Pieza(cuerpo.Torso, "Campana", MallaProcedural.TroncoDeCono(0.16f, 0.07f, 0.24f, 10), KitDeEnemigo.Metal, new Vector3(0f, 0.3f, 0.2f));
            if (f.Especie == EspecieDeInfectado.Odre)
                KitDeEnemigo.Pieza(cuerpo.Torso, "Bolsa", MallaProcedural.Capsula(0.24f, 0.55f, 10), KitDeEnemigo.Luz(new Color(0.65f, 0.8f, 0.2f)), new Vector3(0f, 0.3f, 0.14f));
            if (f.Especie == EspecieDeInfectado.Anzuelo) ArmarCable();
            if (f.Especie == EspecieDeInfectado.Coloso) Soldado.Health.CapasDeCabeza = CapasDelColoso;
        }

        // -------------------------------------------------------------- conducta
        protected override void Pensar(float dt)
        {
            espera -= dt; empujon -= dt;
            AvanzarReloj(dt);
            if (Agarra && ConAgarre(dt)) return;
            Blanco = KitDeEnemigo.BuscarBlanco(transform.position, Vista, false);
            if (Blanco == null) { CancelarAviso(); return; }
            var hacia = Blanco.transform.position - transform.position;
            float alto = Mathf.Abs(hacia.y); hacia.y = 0f;
            float d = hacia.magnitude;
            if (Especie == EspecieDeInfectado.Campanero && Llamar(hacia, d, dt)) return;
            var f = Ficha;
            if (d <= f.Alcance && alto < 1.6f * f.Escala)
            {
                Mirar(hacia, dt);
                if (Avisando) { if (Disparar()) Golpear(); }
                else if (espera <= 0f) Avisar(SfxKind.KnifeSwing, 0.6f);
                Separarse(dt);
                return;
            }
            if (SP.Red.CampanaEnRed.SoyInvitado) { CancelarAviso(); return; }   // copia: camina y pega el del anfitrion; aca solo se ve el brazo levantado
            // El que ya levanto el brazo termina el golpe aunque te corras: el paso al costado lo esquiva.
            if (Avisando) { if (Disparar()) Golpear(); return; }
            Avanzar(Blanco.transform.position, f.Velocidad * Prisa * (empujon > 0f ? 0.3f : 1f), dt, 540f);
            Separarse(dt);
        }

        void Golpear()
        {
            espera = 0.5f;
            var d = Blanco.transform.position - transform.position; d.y = 0f;
            if (d.magnitude > Ficha.Alcance * 1.25f) return;
            Blanco.Health.TakeDamage(Mathf.RoundToInt(Ficha.Dano * Fuerza), Soldado.Id);
        }

        // Se planta lejos y llama. Con alguien encima pelea como los demas.
        bool Llamar(Vector3 hacia, float d, float dt)
        {
            proximoGrito -= dt;
            if (d < 7f || d > DistanciaDeGrito) { return false; }
            Mirar(hacia, dt);
            if (Avisando) { if (Disparar(SegundosDeGrito)) { Gritos++; proximoGrito = SegundosEntreGritos; AlGritar?.Invoke(this); } return true; }
            if (proximoGrito > 0f) return true;
            Avisar(SfxKind.EnemySpotted, 1f);
            return true;
        }

        void Separarse(float dt)
        {
            if (SP.Red.CampanaEnRed.SoyInvitado) return;
            Vector3 empuje = Vector3.zero;
            for (int i = 0; i < activos.Count; i++)
            {
                var o = activos[i];
                if (o == this || o == null || o.Muerto) continue;
                var v = transform.position - o.transform.position; v.y = 0f;
                float radio = Separacion * (Ficha.Escala + o.Ficha.Escala) * 0.5f, m2 = v.sqrMagnitude;
                if (m2 >= radio * radio) continue;
                float m = Mathf.Sqrt(m2);
                var dir = m > 0.01f ? v / m : Quaternion.Euler(0f, Soldado.Id * 137.5f, 0f) * Vector3.forward;
                empuje += dir * ((radio - m) / radio);
            }
            if (empuje.sqrMagnitude < 0.0001f || Soldado.Motor == null) return;
            Soldado.Motor.Move(Vector3.ClampMagnitude(empuje, 1f), dt);
        }

        protected override void AlRecibirImpacto(int dano) { if (Especie != EspecieDeInfectado.Coloso) empujon = 0.25f; }

        // El odre revienta: castiga a quien este cerca, propio o infectado.
        protected override void AlMorir()
        {
            Soltar();
            if (Especie != EspecieDeInfectado.Odre) return;
            var centro = transform.position;
            var todos = ActorRegistry.All;
            for (int i = todos.Count - 1; i >= 0; i--)
            {
                var s = todos[i];
                if (s == null || s == Soldado || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if ((s.transform.position - centro).sqrMagnitude > RadioDelEstallido * RadioDelEstallido) continue;
                if (KitDeEnemigo.LineaLibre(centro, s.transform.position, transform)) s.Health.TakeDamage(Ficha.Dano, -1);
            }
            if (!Application.isPlaying) return;
            SP.Mensajeria.Dibuja.Zona.Explosion(centro, 0.8f);
            SP.Mensajeria.Suena.En(SfxKind.ImpactoPesado, centro, 1f, 0.8f);
        }

        // -------------------------------------------------------------- cuerpo
        protected override void Animar(float dt)
        {
            if (cuerpo == null) return;
            AnimarAgarre();
            cuerpo.Caminar(transform.position, 0.15f, Reloj, dt);
            float golpe = Avisando ? Mathf.Clamp01((Reloj - InicioDelAviso) / KitDeEnemigo.AvisoMinimo) : 0f;
            for (int i = 0; i < 2; i++)
                cuerpo.Brazos[i].Pose(-70f - 75f * golpe + Mathf.Sin(Reloj * 5f + i * 3f + Soldado.Id) * 10f, -15f);
        }
    }
}
