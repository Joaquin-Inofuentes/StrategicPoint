using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;

namespace SP.Vida.Tropa
{
    // Componente del soldado anfitrion: junta ficha, cuerpo (vista) y conducta. Elige el clip y lo mezcla en LateUpdate,
    // despues del Animator y del apoyo de pies de SoldierAnimatorDriver.
    [DefaultExecutionOrder(200)]
    public sealed class SoldadoVivo : MonoBehaviour
    {
        public static readonly List<SoldadoVivo> Activos = new List<SoldadoVivo>(128);
        public const float Fundido = 0.15f;
        public const float DistanciaDeAhorro = 40f, DistanciaInactiva = 110f;

        public Soldier Yo { get; private set; }
        public FichaDeSoldado Ficha { get; private set; }
        public SoldadoVida Conducta { get; private set; }
        public CuerpoDeTropa Cuerpo { get; private set; }

        public string Clip { get; private set; } = Clips.Quieto;
        string clipPrevio = Clips.Quieto;
        float tClip, tPrevio, fundido = 1f, metros;
        string pedido; float pedidoHasta = -1f, reloj, danoHasta = -1f, muertoDesde = -1f;
        public float Velocidad { get; private set; }
        public float Metros => metros;
        Vector3 anterior;
        TextMesh rotulo;
        Transform rotuloDeMinimapa;
        IDisposable suscripcion;
        public static readonly System.Diagnostics.Stopwatch Costo = new System.Diagnostics.Stopwatch();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Activos.Clear();

        public void Iniciar(FichaDeSoldado ficha)
        {
            Ficha = ficha;
            Yo = GetComponent<Soldier>();
            Yo.Bootstrap();
            var look = GetComponent<SoldierLook>();
            if (look == null) look = gameObject.AddComponent<SoldierLook>();
            Conducta = RepartoDeTropa.CrearClase(ficha.Id);
            look.Aplicar();
            if (Cuerpo == null)
            {
                Cuerpo = new CuerpoDeTropa(ficha, transform, GetComponentInChildren<Animator>(true));
            }
            Conducta.Enganchar(this, Yo, ficha);
            if (Yo.Weapon != null) Yo.Weapon.ReponerGranadas(0);   // las granadas genericas del cerebro taparian la conducta del tipo
            if (Yo.Brain != null)
            {
                Yo.Brain.Conducta = Conducta;
                Yo.Brain.ConfigurarAlcances(Mathf.Max(34f, ficha.Alcance + 6f), ficha.Alcance);
            }
            Cuerpo.Equipo.Mostrar(0u);
            anterior = transform.position;
            PonerRotulo();
            suscripcion?.Dispose();
            suscripcion = EventBus.Instance.Subscribe<DamageTakenEvent>(AlDano);
            if (!Activos.Contains(this)) Activos.Add(this);
        }

        void OnEnable() { if (Conducta != null && !Activos.Contains(this)) Activos.Add(this); }
        void OnDisable() => Activos.Remove(this);
        void OnDestroy() { suscripcion?.Dispose(); Activos.Remove(this); }
        public void Soltar()
        {
            suscripcion?.Dispose(); suscripcion = null;
            if (Yo != null && Yo.Brain != null && ReferenceEquals(Yo.Brain.Conducta, Conducta)) Yo.Brain.Conducta = null;
            Activos.Remove(this);
        }

        void AlDano(DamageTakenEvent e)
        {
            if (Yo == null || e.TargetId != Yo.Id) return;
            danoHasta = reloj + 0.5f;
            Conducta.AlRecibirDano(e.Amount, e.AttackerId);
        }

        // La conducta pide un clip; vale mientras lo siga pidiendo.
        public void Pedir(string clip) { pedido = clip; pedidoHasta = reloj + 0.2f; }

        // Lo llama ObrasDeTropa.Tick (camino unico de simulacion: juego y pruebas).
        public void Paso(float dt)
        {
            reloj += dt;
            Conducta.Arma.FactorDeDispersion = ObrasDeTropa.FactorDeDispersion(Yo);
            Conducta.Arma.Tick(dt);
            var p = transform.position;
            var d = p - anterior; d.y = 0f; anterior = p;
            float m = d.magnitude;
            if (m > 2f) m = 0f;
            metros += m;
            Velocidad = Mathf.MoveTowards(Velocidad, dt > 0f ? m / dt : 0f, 20f * dt);
            Cuerpo.Avanzar(m, Velocidad, m > 0.001f ? transform.InverseTransformDirection(d / m) : Vector3.forward, dt);

            string nuevo;
            if (!Yo.Health.IsAlive)
            {
                if (muertoDesde < 0f) { muertoDesde = reloj; Conducta.AlMorir(); }
                nuevo = Clips.Morir;
            }
            else
            {
                muertoDesde = -1f;
                if (reloj < danoHasta) nuevo = Clips.Dano;
                else if (reloj < pedidoHasta && (Velocidad <= 0.3f || pedido == Clips.Atacar)) nuevo = pedido;   // en marcha mandan las piernas
                else if (Velocidad > 3.2f) nuevo = Clips.Correr;
                else if (Velocidad > 0.3f) nuevo = Clips.Caminar;
                else nuevo = Clips.Quieto;
            }
            if (nuevo != Clip) { clipPrevio = Clip; tPrevio = tClip; Clip = nuevo; tClip = 0f; fundido = 0f; }
            tClip += dt;
            fundido = Mathf.Min(1f, fundido + dt / Fundido);
        }

        // Lo que se aplica este cuadro (para pruebas: la pose compuesta, sin rig).
        public PoseSoldado PoseActual()
        {
            var actual = default(PoseSoldado);
            float dur = Cuerpo.Duracion(Clip);
            Cuerpo.Componer(Clip, dur > 0f && Clip != Ficha.ClipPropio ? Mathf.Min(tClip, dur) : Ciclo(Clip, tClip), metros, ref actual);
            if (fundido >= 1f) return actual;
            var previo = default(PoseSoldado);
            Cuerpo.Componer(clipPrevio, Ciclo(clipPrevio, tPrevio), metros, ref previo);
            return PoseSoldado.Mezcla(previo, actual, PoseSoldado.Suave(fundido));
        }

        float Ciclo(string clip, float t)
        {
            float d = Cuerpo.Duracion(clip);
            return d > 0f && (clip == Ficha.ClipPropio || clip == Clips.Atacar) ? Mathf.Repeat(t, d) : t;
        }

        int cuadro;
        void LateUpdate()
        {
            if (Cuerpo == null) return;
            Cuerpo.OcultarArmaDelJuego();
            var cam = CamaraPrincipal.Actual;
            if (rotuloDeMinimapa != null) rotuloDeMinimapa.rotation = Quaternion.Euler(90f, 0f, 0f);
            if (cam != null)
            {
                float d2 = (cam.transform.position - transform.position).sqrMagnitude;
                if (d2 > DistanciaInactiva * DistanciaInactiva) return;
                if (d2 > DistanciaDeAhorro * DistanciaDeAhorro && (++cuadro & 3) != 0) return;   // lejos: 1 de cada 4 cuadros
                if (rotulo != null) rotulo.transform.rotation = cam.transform.rotation;
            }
            Costo.Start();
            var p = PoseActual();
            Cuerpo.Equipo.Mostrar(p.mostrar);
            Cuerpo.Rig.Aplicar(p, 1f);
            Suavizar();
            Costo.Stop();
        }

        // Caminata a velocidad pareja: ahi las piernas salen tal cual las calcula la marcha.
        public bool MarchaEstable => Clip == Clips.Caminar && Cuerpo.CarreraViva < 0.05f && Velocidad < 2.2f && fundido >= 1f;

        // Ninguna articulacion gira mas de ~18 grados por cuadro de 30: los cambios de clip y de apoyo no pegan saltos.
        const float GiroMaximo = 540f;   // grados por segundo
        Quaternion[] previas;
        void Suavizar()
        {
            var huesos = Cuerpo.Huesos;
            if (!Yo.Health.IsAlive) { previas = null; return; }
            bool primera = previas == null;
            if (primera) previas = new Quaternion[huesos.Count];
            float tope = GiroMaximo * Time.deltaTime;
            for (int i = 0; i < huesos.Count; i++)
            {
                var q = primera ? huesos[i].localRotation : Quaternion.RotateTowards(previas[i], huesos[i].localRotation, tope);
                huesos[i].localRotation = q; previas[i] = q;
            }
            Cuerpo.Rig.NoAtravesar();
        }

        void PonerRotulo()
        {
            if (rotulo != null) return;
            var go = new GameObject("Rotulo_" + Ficha.Codigo, typeof(TextMesh));
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 1.3f, 0f);
            rotulo = go.GetComponent<TextMesh>();
            rotulo.font = FuentesBelicas.Para(0);
            go.GetComponent<MeshRenderer>().sharedMaterial = rotulo.font.material;
            rotulo.fontSize = 48; rotulo.characterSize = 0.045f; rotulo.anchor = TextAnchor.LowerCenter;
            uint c = Ficha.Color;
            rotulo.color = new Color(((c >> 16) & 255) / 255f, ((c >> 8) & 255) / 255f, (c & 255) / 255f);
            rotulo.text = Ficha.Codigo;
            // El mismo codigo en el minimapa: texto acostado en la capa que solo ve la camara del minimapa.
            int capa = LayerMask.NameToLayer("Minimap");
            if (capa < 0) return;
            var plano = Instantiate(go, transform);
            plano.name = "Minimapa_" + Ficha.Codigo; plano.layer = capa;
            plano.transform.localPosition = new Vector3(0f, 56f, 1.6f);
            plano.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            plano.GetComponent<TextMesh>().characterSize = 0.16f;
            rotuloDeMinimapa = plano.transform;
        }
    }
}
