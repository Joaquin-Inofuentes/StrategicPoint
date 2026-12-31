using System.Collections.Generic;
using SP.Ambiente;
using SP.Combat;
using SP.Core;
using UnityEngine;

namespace SP.Vida.Fauna
{
    // CONTROLADOR: conducta segun la firma de la ficha. Estados: quieto, actividad, caminando, huyendo, congelado, embistiendo, volando,
    // sumergido, enroscado, amenazando, ignorando, atacando, herido, muerto.
    public sealed class AnimalVida : MonoBehaviour, IConductaVida, IMedible, IConBando
    {
        public const float Mezcla = 0.15f, OidoDeDisparo = 30f, SegundosDeSusto = 4f;

        public FichaAnimal Ficha { get; private set; }
        public CuerpoAnimal Cuerpo { get; private set; }
        public Health Vida { get; private set; }
        public Bando Bando => Bando.Neutral;
        public string Estado { get; private set; } = "quieto";
        public string Clip { get; private set; } = SP.Vida.Clips.Quieto;
        public float SegundosEnClip { get; private set; }
        public float MetrosTotales { get; private set; }
        public float AlturaDeVuelo { get; private set; }
        public float NivelDelAgua = float.NegativeInfinity;   // los acuaticos nadan a esta altura (volumen de agua)
        public bool Autonomo = true;       // rutina propia (false = la prueba da las ordenes)
        public bool Manual;                // true = nadie llama Update: la prueba llama Paso
        public AnimalVida Lider; public Vector3 Puesto;       // grupos: los seguidores van detras del lider
        public float DanoHecho { get; private set; }

        float metrosClip, reloj, susto, herido, atacando, espera, muerto, velVert;
        Vector3 origenSusto, destino, base_;
        bool hayDestino, corriendo, golpeDado;
        Health blanco;
        CapsuleCollider capsula;
        System.Random azar;
        int cuadro;
        float ultimaVida;

        public void Montar(FichaAnimal f, CuerpoAnimal cuerpo)
        {
            Ficha = f; Cuerpo = cuerpo;
            capsula = gameObject.AddComponent<CapsuleCollider>();
            bool largo = cuerpo.Largo > cuerpo.Alto;
            float radio = Mathf.Max(0.05f, Mathf.Min(cuerpo.Alto, largo ? cuerpo.Largo : cuerpo.Alto) * 0.3f);
            capsula.direction = largo ? 2 : 1;
            capsula.radius = radio;
            capsula.height = Mathf.Max(radio * 2f, largo ? cuerpo.Largo * 0.85f : cuerpo.Alto);
            capsula.center = new Vector3(0f, Mathf.Max(radio, cuerpo.Alto * 0.5f), 0f);
            Vida = gameObject.AddComponent<Health>();
        }

        public void Reiniciar_(int id)
        {
            Vida.Initialize(id, Ficha.Vida);
            ultimaVida = Ficha.Vida;
            azar = new System.Random(Ficha.Semilla * 397 ^ id);
            Estado = "quieto"; Clip = SP.Vida.Clips.Quieto; SegundosEnClip = 0f; MetrosTotales = 0f; metrosClip = 0f; DanoHecho = 0f;
            susto = herido = atacando = muerto = velVert = AlturaDeVuelo = 0f; hayDestino = false; blanco = null; Lider = null; espera = 1f;
            capsula.enabled = true; base_ = transform.position;
            Cuerpo.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
        }

        // Dano en los modos de soldados. La capsula de la fauna de paisaje esta apagada a proposito (ni el apuntado ni la IA la ven), asi que
        // las balas de Combat/ no la tocan: aca se cruza por cuenta propia el ultimo tiro, el cuchillo y las explosiones, y se usa Health como con
        // cualquiera. Los zombis sin escuadra siguen por FaunaDeNivel.Tiro (sus supervivientes no son Soldier y no publican estos avisos).
        public const float AlcanceDeBala = 120f, DanoDeExplosion = 200f, AlcanceDeCuchillo = 2.2f;
        public const int DanoDeCuchillo = 55;
        System.IDisposable oido, filo;
        void OnEnable()
        {
            oido = EventBus.Instance.Subscribe<ShotFiredEvent>(AlDisparo);
            filo = EventBus.Instance.Subscribe<MeleeAttackEvent>(AlCuchillo);
            Projectile.AlExplotar += AlExplotar;
        }
        void OnDisable() { oido?.Dispose(); filo?.Dispose(); oido = filo = null; Projectile.AlExplotar -= AlExplotar; }

        void AlDisparo(ShotFiredEvent e)
        {
            var quien = ActorRegistry.FindById(e.ShooterId);
            if (quien == null) return;
            var p = quien.transform.position;
            if (SP.Ambiente.Oido.Llega(transform.position, p, OidoDeDisparo)) Estimular(Estimulo.Disparo, p, 1f);
            var arma = quien.Weapon;
            if (arma == null) return;
            var spec = WeaponCatalog.Get(arma.CurrentWeaponKind);
            if (spec.ExplosionRadius > 0f) return;   // cohetes: lo cobra la explosion
            if (!Cruza(arma.UltimaBoca, arma.UltimaDireccion, AlcanceDeBala, out var punto) || Tapado(arma.UltimaBoca, punto)) return;
            origenSusto = p;
            Vida.TakeDamage(spec.Damage * Mathf.Max(1, spec.Pellets / 2), e.ShooterId);   // de una perdigonada pega la mitad
        }

        void AlCuchillo(MeleeAttackEvent e)
        {
            var quien = ActorRegistry.FindById(e.AttackerId);
            if (quien == null) return;
            var desde = quien.transform.position;
            if (!Cruza(desde, quien.transform.forward, AlcanceDeCuchillo, out _)) return;
            origenSusto = desde;
            Vida.TakeDamage(DanoDeCuchillo, e.AttackerId);
        }

        void AlExplotar(Vector3 punto, float radio, SP.Presentation.TipoDeExplosion tipo)
        {
            if (Vida == null || !Vida.IsAlive || radio <= 0f) return;
            float d = Mathf.Max(0f, Vector3.Distance(punto, transform.TransformPoint(capsula.center)) - capsula.radius);
            if (d > radio) return;
            origenSusto = punto;
            Vida.TakeDamage(Mathf.RoundToInt(DanoDeExplosion * (1f - 0.75f * d / radio)), -1);
        }

        // El tramo del tiro contra la capsula (aunque este apagada): distancia entre los dos segmentos.
        public bool Cruza(Vector3 desde, Vector3 direccion, float alcance, out Vector3 punto)
        {
            punto = desde;
            if (Vida == null || !Vida.IsAlive || capsula == null) return false;
            var centro = transform.TransformPoint(capsula.center);
            var eje = transform.TransformDirection(capsula.direction == 2 ? Vector3.forward : Vector3.up) * Mathf.Max(0f, capsula.height * 0.5f - capsula.radius);
            var dir = direccion.normalized;
            float mejor = float.MaxValue;
            for (int i = 0; i <= 8; i++)   // nueve puntos del eje alcanzan: el radio es mayor que la separacion
            {
                var q = centro + eje * (i / 4f - 1f);
                float k = Mathf.Clamp(Vector3.Dot(q - desde, dir), 0f, alcance);
                float d = (desde + dir * k - q).magnitude;
                if (d < mejor) { mejor = d; punto = desde + dir * k; }
            }
            return mejor <= capsula.radius;
        }

        static readonly RaycastHit[] paredes = new RaycastHit[16];
        static bool Tapado(Vector3 desde, Vector3 hasta)
        {
            var d = hasta - desde;
            int n = Physics.RaycastNonAlloc(desde, d.normalized, paredes, d.magnitude, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (paredes[i].collider.GetComponentInParent<AnimalVida>() == null && NavService.BlocksMovement(paredes[i].collider)) return true;
            return false;
        }

        public void Estimular(Estimulo que, Vector3 origen, float intensidad)
        {
            if (Vida == null || !Vida.IsAlive) return;
            origenSusto = origen;
            if (Ficha.Reaccion == "ignora" && que != Estimulo.Dano) { if (susto <= 0f) Estado = "ignorando"; susto = SegundosDeSusto * 0.5f; return; }
            susto = SegundosDeSusto * Mathf.Clamp(intensidad, 0.25f, 2f);
        }

        // ordenes de la rutina y de la prueba
        public void IrA(Vector3 punto, bool corre) { destino = punto; hayDestino = true; corriendo = corre; }
        public void Parar() { hayDestino = false; }
        public void Calmar() { susto = 0f; hayDestino = false; atacando = 0f; }
        public void Atacar(Health objetivo)
        {
            if (!Vida.IsAlive || atacando > 0f) return;
            blanco = objetivo; atacando = CuerpoAnimal.SegundosDeAtaque; golpeDado = false; hayDestino = false;
        }
        public float Alcance => Mathf.Max(0.6f, Cuerpo.Largo * 0.75f) + 0.3f;

        // Fauna de paisaje: lejos de la camara avanza 1 de cada 'Salto' cuadros, con el tiempo acumulado (cuesta la tercera parte).
        public const float CercaDeLaCamara = 8f;
        public int Salto = 1;
        float pendiente;

        void Update()
        {
            if (Manual) return;
            pendiente += Time.deltaTime;
            if (Salto > 1 && (Time.frameCount + Vida.ActorId) % Salto != 0)
            {
                var cam = CamaraPrincipal.Actual;
                if (cam == null || (cam.transform.position - transform.position).sqrMagnitude > CercaDeLaCamara * CercaDeLaCamara) return;
            }
            Paso(pendiente);
            pendiente = 0f;
        }

        // Invitado de un cooperativo: el lugar, la vida y el clip vienen del anfitrion; aca solo se anima (con Manual prendido).
        public void MostrarReplica(string clip, float avance, float dt)
        {
            if (clip != Clip) { Clip = clip; SegundosEnClip = 0f; metrosClip = 0f; } else SegundosEnClip += dt;
            if (clip == SP.Vida.Clips.Morir) capsula.enabled = false;
            metrosClip += avance; MetrosTotales += avance;
            Cuerpo.Posar(Clip, SegundosEnClip, metrosClip);
        }

        public void Paso(float dt)
        {
            if (Ficha == null || dt <= 0f) return;
            reloj += dt;
            float metros = 0f;
            string clip = SP.Vida.Clips.Quieto;

            if (!Vida.IsAlive)
            {
                clip = SP.Vida.Clips.Morir; Estado = "muerto"; muerto += dt; capsula.enabled = false; susto = atacando = herido = 0f;
                // lo que volaba o nadaba cae al fondo
                if (transform.position.y > base_.y + 0.001f) { velVert -= 9.8f * dt; var q = transform.position; q.y = Mathf.Max(base_.y, q.y + velVert * dt); transform.position = q; AlturaDeVuelo = q.y - base_.y; }
            }
            else
            {
                if (Vida.Current < ultimaVida) { herido = CuerpoAnimal.SegundosDeDano; if (Autonomo) Estimular(Estimulo.Dano, origenSusto, 1f); }
                ultimaVida = Vida.Current;
                if (herido > 0f) { herido -= dt; clip = SP.Vida.Clips.Dano; Estado = "herido"; }
                else if (atacando > 0f) clip = Atacando(dt);
                else if (susto > 0f) clip = Asustado(dt, ref metros);
                else clip = Rutina(dt, ref metros);
                Altura(dt, clip);
            }

            if (clip != Clip) { Clip = clip; SegundosEnClip = 0f; metrosClip = 0f; }
            else { SegundosEnClip += dt; }
            metrosClip += metros; MetrosTotales += metros;
            if (PosarAhora())
            {
                float t = clip == SP.Vida.Clips.Quieto || clip == Ficha.ClipPropio || clip == CuerpoAnimal.Reaccion ? reloj : SegundosEnClip;
                // 612 grados por segundo como mucho (20,4 por cuadro a 30 cps); atacar, dano y morir van sin tope
                Cuerpo.MaxGiro = clip == SP.Vida.Clips.Atacar || clip == SP.Vida.Clips.Dano || clip == SP.Vida.Clips.Morir ? 180f : 612f * dt;
                Cuerpo.Mezclar(clip, t, metrosClip, SegundosEnClip >= Mezcla ? 1f : Mathf.Clamp01(dt / (Mezcla - SegundosEnClip + dt)));
            }
        }

        // a mas de 40 m se posa 1 de cada 4 cuadros; a mas de 90 m no se posa
        bool PosarAhora()
        {
            cuadro++;
            var cam = CamaraPrincipal.Actual;
            if (cam == null || Manual) return true;
            float d = (cam.transform.position - transform.position).sqrMagnitude;
            if (d > 90f * 90f) return false;
            return d < 40f * 40f || cuadro % 4 == 0 || !Vida.IsAlive && muerto < 2f;
        }

        string Atacando(float dt)
        {
            Estado = "atacando";
            atacando -= dt;
            if (blanco != null)
            {
                Girar(blanco.transform.position - transform.position, dt);
                if (!golpeDado && CuerpoAnimal.SegundosDeAtaque - atacando >= CuerpoAnimal.SegundosDeAviso + 0.1f)
                {
                    golpeDado = true;
                    var d = blanco.transform.position - transform.position; d.y = 0f;
                    if (d.magnitude <= Alcance + 0.6f && blanco.IsAlive && Ficha.Dano > 0)
                    {
                        int antes = blanco.Current;
                        blanco.TakeDamage(Ficha.Dano, Vida.ActorId);
                        DanoHecho += antes - blanco.Current;
                    }
                }
            }
            return SP.Vida.Clips.Atacar;
        }

        string Asustado(float dt, ref float metros)
        {
            susto -= dt;
            var lejos = transform.position - origenSusto; lejos.y = 0f;
            if (lejos.sqrMagnitude < 0.01f) lejos = -transform.forward;
            switch (Ficha.Reaccion)
            {
                case "huye":
                    Estado = "huyendo";
                    metros = Avanzar(lejos.normalized, Ficha.VelCorre, dt); return SP.Vida.Clips.Correr;
                case "vuela":
                    Estado = "volando";
                    metros = Avanzar(lejos.normalized, Ficha.VelCorre, dt); return SP.Vida.Clips.Correr;
                case "embiste":
                    Estado = "embistiendo";
                    if (susto > SegundosDeSusto - 0.9f) { Girar(-lejos, dt); return CuerpoAnimal.Reaccion; }
                    if (lejos.magnitude > Alcance) { metros = Avanzar(-lejos.normalized, Ficha.VelCorre, dt); return SP.Vida.Clips.Correr; }
                    return CuerpoAnimal.Reaccion;
                case "ataca": Estado = "amenazando"; Girar(-lejos, dt); return CuerpoAnimal.Reaccion;
                case "congela": Estado = "congelado"; return CuerpoAnimal.Reaccion;
                case "sumerge": Estado = "sumergido"; return CuerpoAnimal.Reaccion;
                case "enrosca": Estado = "enroscado"; return CuerpoAnimal.Reaccion;
                default: Estado = "ignorando"; return Rutina(dt, ref metros, true);
            }
        }

        string Rutina(float dt, ref float metros, bool ignorando = false)
        {
            if (Autonomo)
            {
                espera -= dt;
                if (Lider != null && Lider.Vida.IsAlive && Lider != this)
                {
                    var q = Lider.transform.TransformPoint(Puesto) - transform.position; q.y = 0f;
                    if (q.sqrMagnitude > 1.5f * 1.5f) IrA(Lider.transform.TransformPoint(Puesto), q.sqrMagnitude > 36f);
                }
                else if (espera <= 0f && !hayDestino)
                {
                    int que = azar.Next(3);
                    espera = 3f + (float)azar.NextDouble() * 5f;
                    if (que == 0) { var v = new Vector3((float)azar.NextDouble() * 2f - 1f, 0f, (float)azar.NextDouble() * 2f - 1f) * 7f; IrA(base_ + v, false); Estado = "caminando"; }
                    else Estado = que == 1 ? "actividad" : "quieto";
                }
            }
            if (hayDestino)
            {
                var d = destino - transform.position; d.y = 0f;
                float vel = corriendo ? Ficha.VelCorre : Ficha.VelPaso;
                if (d.magnitude < Mathf.Max(0.08f, vel * dt * 1.5f)) { hayDestino = false; if (Autonomo) Estado = "quieto"; }
                else
                {
                    if (!ignorando) Estado = corriendo ? "corriendo" : "caminando";
                    metros = Avanzar(d.normalized, vel, dt);
                    return corriendo ? SP.Vida.Clips.Correr : SP.Vida.Clips.Caminar;
                }
            }
            if (!ignorando && !Autonomo) Estado = "quieto";
            return Estado == "actividad" ? Ficha.ClipPropio : SP.Vida.Clips.Quieto;
        }

        void Girar(Vector3 hacia, float dt)
        {
            hacia.y = 0f;
            if (hacia.sqrMagnitude < 1e-6f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(hacia), 420f * dt);
        }

        float Avanzar(Vector3 dir, float vel, float dt)
        {
            Girar(dir, dt);
            if (Vector3.Angle(transform.forward, dir) > 25f) return 0f;   // primero se orienta: los apoyos no patinan de costado
            var antes = transform.position;
            var p = antes + transform.forward * vel * dt;
            if (AlturaDeVuelo < 0.3f && !Ficha.Acuatico && Afectables.SobreLaMalla(antes) && !Afectables.SobreLaMalla(p))
            { transform.rotation *= Quaternion.Euler(0f, 90f * dt * 4f, 0f); return 0f; }
            transform.position = p;
            return vel * dt;
        }

        // Aves que huyen volando suben; los nadadores van a la altura del agua.
        void Altura(float dt, string clip)
        {
            float quiero = 0f;
            bool vuela = Ficha.Reaccion == "vuela" && susto > 0f || Ficha.Volador && clip == SP.Vida.Clips.Correr;
            if (vuela) quiero = 2.5f;
            else if (Ficha.Acuatico && !float.IsNegativeInfinity(NivelDelAgua)) quiero = Mathf.Max(0f, NivelDelAgua - base_.y - (Estado == "sumergido" ? 0.8f : 0f));
            AlturaDeVuelo = Mathf.MoveTowards(AlturaDeVuelo, quiero, 2.5f * dt);
            var q = transform.position; q.y = base_.y + AlturaDeVuelo; transform.position = q;
        }

        public void Medir(IDictionary<string, float> salida)
        {
            salida["velPaso"] = Ficha.VelPaso; salida["velCorre"] = Ficha.VelCorre; salida["vida"] = Vida.MaxHealth;
            salida["dano"] = Ficha.Dano; salida["metros"] = MetrosTotales; salida["danoHecho"] = DanoHecho;
        }

        public static string EstadoDeReaccion(string reaccion)
        {
            switch (reaccion)
            {
                case "huye": return "huyendo";
                case "vuela": return "volando";
                case "embiste": return "embistiendo";
                case "ataca": return "amenazando";
                case "congela": return "congelado";
                case "sumerge": return "sumergido";
                case "enrosca": return "enroscado";
                default: return "ignorando";
            }
        }
    }
}
