using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Ambiente;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Gente
{
    // Puntos donde refugiarse o esconderse, marcados por el nivel (o el banco).
    public static class RefugiosCiviles
    {
        public static readonly List<Vector3> Puntos = new List<Vector3>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Puntos.Clear();
        public static bool MasCercano(Vector3 desde, float maximo, out Vector3 p)
        {
            p = default; float mejor = maximo * maximo;
            foreach (var q in Puntos) { float d = (q - desde).sqrMagnitude; if (d < mejor) { mejor = d; p = q; } }
            return mejor < maximo * maximo;
        }
    }

    // Matar civiles se registra; no cambia reglas de mision.
    public static class RegistroCivil
    {
        public static int Muertes { get; private set; }
        public static event System.Action<string> Murio;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Muertes = 0; Murio = null; }
        public static void Anotar(string id) { Muertes++; GameLog.Line("CIVIL MUERTO " + id); Murio?.Invoke(id); }
    }

    public sealed class CivilVida : MonoBehaviour, IConductaVida, IMedible, IConBando
    {
        public const float SegundosDeCalma = 9f, Oido = 40f, Mezcla = 0.18f, MezclaDeCarrera = 0.45f;
        public float DuracionDeMezcla { get; private set; } = Mezcla;
        public static readonly List<CivilVida> Vivos = new List<CivilVida>();
        // Otros heridos a los que un socorrista puede acudir (el banco registra su maniqui).
        public static readonly List<Health> Heridos = new List<Health>();
        static int siguienteActor = 700000;

        public FichaCivil Ficha { get; private set; }
        public CuerpoCivil Cuerpo { get; private set; }
        public Health Salud { get; private set; }
        public Bando Bando => Bando.Neutral;
        public string Estado { get; private set; } = "rutina";
        public string ClipActual => clip;
        public float TiempoDeClip => tClip;
        public float Metros => metros;
        public bool AutoPaso = true;
        public bool Ambulante = true;      // alterna rutina en el puesto con paseos
        public Vector3 Puesto;
        public Quaternion GiroDelPuesto = Quaternion.identity;
        public Vector3[] Ruta;             // paseo desde el puesto
        public float UltimoEstimulo { get; private set; } = -100f;
        public int AvisosDados { get; private set; }

        CapsuleCollider capsula;
        string clip = Clips.Quieto;
        float tClip, sinPosar, metros, mezclando, reloj, tEstado, proximoPaseo = 14f;
        Vector3 destino, amenaza;
        bool hayDestino, avisado;
        float velocidad;
        int vidaPrevia, tramo, cuadro;
        NavMeshPath camino; readonly Vector3[] esquinas = new Vector3[16]; int nEsquinas, esquina;
        Health objetivoSocorro;

        public static CivilVida Montar(GameObject raiz, CuerpoCivil cuerpo)
        {
            var c = raiz.AddComponent<CivilVida>();
            c.Cuerpo = cuerpo; c.Ficha = cuerpo.Ficha;
            c.Salud = raiz.AddComponent<Health>();
            c.capsula = raiz.AddComponent<CapsuleCollider>();
            c.capsula.radius = cuerpo.Radio; c.capsula.height = cuerpo.Alto; c.capsula.center = new Vector3(0f, cuerpo.Alto * 0.5f, 0f);
            c.camino = new NavMeshPath();   // con el civil: creado en su primer paseo, pedia memoria en plena partida
            c.Reiniciar(raiz.transform.position, raiz.transform.rotation);
            return c;
        }

        public void Reiniciar(Vector3 pos, Quaternion giro)
        {
            transform.SetPositionAndRotation(pos, giro);
            Puesto = pos; GiroDelPuesto = giro; Ruta = null;
            Salud.Initialize(siguienteActor++, 60); vidaPrevia = Salud.Current;
            capsula.enabled = true;
            Estado = "rutina"; clip = Ficha.ClipPropio; tClip = 0f; sinPosar = 0f; metros = 0f; mezclando = 0f; tEstado = 0f; reloj = 0f;
            hayDestino = false; avisado = false; AvisosDados = 0; UltimoEstimulo = -100f; tramo = 0; proximoPaseo = 10f + Ficha.Semilla % 12;
            Cuerpo.Posar(clip, 0f, 0f); Cuerpo.OlvidarGiro(); Cuerpo.LimitarGiro(0f);
        }

        void OnEnable() { if (!Vivos.Contains(this)) Vivos.Add(this); }
        void OnDisable() => Vivos.Remove(this);
        void Update() { if (AutoPaso) Paso(Time.deltaTime); }

        void Poner(string estado, string nuevoClip)
        {
            if (Estado != estado) { Estado = estado; tEstado = 0f; }
            if (nuevoClip != clip)
            {
                Cuerpo.Guardar();
                DuracionDeMezcla = nuevoClip == Clips.Correr || clip == Clips.Correr || nuevoClip == Clips.Dano ? MezclaDeCarrera : Mezcla;
                clip = nuevoClip; tClip = 0f; mezclando = DuracionDeMezcla;
            }
        }

        // Orden externa (banco o guion): pone estado y clip sin estimulo.
        public void Ordenar(string estado, string nuevoClip) { hayDestino = false; UltimoEstimulo = reloj; Poner(estado, nuevoClip); }

        public void Estimular(Estimulo que, Vector3 origen, float intensidad)
        {
            if (Estado == "muerto") return;
            // Un grito ajeno no desvia a quien ya esta reaccionando a lo que vio.
            if (que == Estimulo.Llamado && Estado != "rutina" && Estado != "caminar") return;
            UltimoEstimulo = reloj; amenaza = origen;
            if (Estado == "rutina" || Estado == "caminar" || Estado == "volver") Reaccionar(que != Estimulo.Llamado);
        }

        void Reaccionar(bool puedeAvisar)
        {
            hayDestino = false;
            switch (Ficha.Reaccion)
            {
                case "corre":
                    {
                        if (!RefugiosCiviles.MasCercano(transform.position, 45f, out var r))
                        {
                            var huir = transform.position - amenaza; huir.y = 0f;
                            if (huir.sqrMagnitude < 0.1f) huir = -transform.forward;
                            r = transform.position + huir.normalized * 18f;
                        }
                        Ir(r, Ficha.VelocidadCorrer); Poner("huir", Clips.Correr);
                        break;
                    }
                case "tirado": Poner("tirado", CuerpoCivil.Tirado); break;
                case "congela": Poner("congelado", CuerpoCivil.Congelado); break;
                case "manos": Poner("manos", CuerpoCivil.Manos); break;
                case "filma": Poner("filmar", CuerpoCivil.Filmar); break;
                case "grita":
                    Poner("gritar", CuerpoCivil.Gritar);
                    if (puedeAvisar && !avisado)
                    {
                        avisado = true;
                        foreach (var o in Vivos)
                            if (o != this && (o.transform.position - transform.position).sqrMagnitude < 15f * 15f) { o.Estimular(Estimulo.Llamado, amenaza, 1f); AvisosDados++; }
                    }
                    break;
                case "esconde":
                    {
                        if (RefugiosCiviles.MasCercano(transform.position, 30f, out var r)) { Ir(r, Ficha.VelocidadCaminar * 0.8f); Poner("a_esconderse", CuerpoCivil.Agachado); }
                        else Poner("esconder", CuerpoCivil.Esconder);
                        break;
                    }
                case "socorre":
                    {
                        objetivoSocorro = BuscarHerido();
                        if (objetivoSocorro != null)
                        {
                            var p = objetivoSocorro.transform.position; var d = transform.position - p; d.y = 0f;
                            Ir(p + d.normalized * 0.6f, Ficha.VelocidadCorrer * 0.75f); Poner("a_socorrer", Clips.Correr);
                        }
                        else Poner("socorrer", CuerpoCivil.Socorrer);
                        break;
                    }
            }
        }

        Health BuscarHerido()
        {
            Health mejor = null; float md = 25f * 25f;
            foreach (var h in Heridos) Probar(h);
            foreach (var o in Vivos) if (o != this) Probar(o.Salud);
            void Probar(Health h)
            {
                if (h == null || !h.IsAlive || h.Current >= h.MaxHealth) return;
                float d = (h.transform.position - transform.position).sqrMagnitude;
                if (d < md) { md = d; mejor = h; }
            }
            return mejor;
        }

        // Camino por la NavMesh si la hay; si no, en linea recta.
        public void Ir(Vector3 p, float vel)
        {
            destino = p; velocidad = vel; hayDestino = true; nEsquinas = 0; esquina = 1;
            if (camino == null) camino = new NavMeshPath();
            if (NavMesh.SamplePosition(transform.position, out var a, 1.5f, NavMesh.AllAreas) && NavMesh.SamplePosition(p, out var b, 3f, NavMesh.AllAreas)
                && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino) && camino.status != NavMeshPathStatus.PathInvalid)
                nEsquinas = camino.GetCornersNonAlloc(esquinas);
        }

        // true = llego
        bool Avanzar(float dt)
        {
            if (!hayDestino) return true;
            var meta = nEsquinas > 1 && esquina < nEsquinas ? esquinas[esquina] : destino;
            var pos = transform.position;
            var d = meta - pos; d.y = 0f;
            float falta = d.magnitude, paso = velocidad * dt;
            if (falta > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), 540f * dt);
            float avance = Mathf.Min(paso, falta);
            if (falta > 1e-4f) pos += d / falta * avance;
            if (nEsquinas > 1) pos.y = Mathf.MoveTowards(pos.y, meta.y - 0.0f, 2f * dt);
            transform.position = pos;
            metros += avance;
            if (falta > paso + 0.02f) return false;
            if (nEsquinas > 1 && esquina < nEsquinas - 1) { esquina++; return false; }
            hayDestino = false; return true;
        }

        public void Paso(float dt)
        {
            if (dt <= 0f) return;
            reloj += dt; tClip += dt; tEstado += dt;

            if (Estado != "muerto" && !Salud.IsAlive)
            {
                Poner("muerto", Clips.Morir); hayDestino = false; RegistroCivil.Anotar(Ficha.Id);
            }
            else if (Estado != "muerto" && Salud.Current < vidaPrevia)
            {
                UltimoEstimulo = reloj; hayDestino = false; amenaza = transform.position + transform.forward * 3f;
                Poner("herido", Clips.Dano); tEstado = 0f; tClip = 0f;
            }
            vidaPrevia = Salud.Current;
            bool calma = reloj - UltimoEstimulo > SegundosDeCalma;

            switch (Estado)
            {
                case "muerto":
                    if (tEstado > CuerpoCivil.DuracionMorir) capsula.enabled = false;
                    break;
                case "herido":
                    if (tEstado >= CuerpoCivil.DuracionDano) { Estado = "rutina"; Reaccionar(true); }
                    break;
                case "rutina":
                    Poner("rutina", Ficha.ClipPropio);
                    if (Ambulante && Ruta != null && Ruta.Length > 0 && tEstado > proximoPaseo)
                    { tramo = 0; Ir(Ruta[0], Ficha.VelocidadCaminar); Poner("caminar", Clips.Caminar); }
                    else transform.rotation = Quaternion.RotateTowards(transform.rotation, GiroDelPuesto, 180f * dt);
                    break;
                case "caminar":
                    if (Avanzar(dt))
                    {
                        tramo++;
                        if (Ruta != null && tramo < Ruta.Length) Ir(Ruta[tramo], Ficha.VelocidadCaminar);
                        else if (Ruta != null && tramo == Ruta.Length) Ir(Puesto, Ficha.VelocidadCaminar);
                        else Poner("rutina", Ficha.ClipPropio);
                    }
                    break;
                case "volver":
                    if (Avanzar(dt)) Poner("rutina", Ficha.ClipPropio);
                    break;
                case "huir": if (Avanzar(dt)) Poner("refugio", CuerpoCivil.Esconder); break;
                case "a_esconderse": if (Avanzar(dt)) Poner("esconder", CuerpoCivil.Esconder); break;
                case "a_socorrer":
                    if (Avanzar(dt)) Poner("socorrer", CuerpoCivil.Socorrer);
                    break;
                case "socorrer":
                    if (objetivoSocorro != null) Mirar(objetivoSocorro.transform.position, dt);
                    break;
                case "filmar": Mirar(amenaza, dt); break;
            }
            if (calma && Estado != "rutina" && Estado != "caminar" && Estado != "volver" && Estado != "muerto" && Estado != "herido")
            {
                avisado = false;
                if ((transform.position - Puesto).sqrMagnitude > 0.25f) { Ir(Puesto, Ficha.VelocidadCaminar); Poner("volver", Clips.Caminar); }
                else Poner("rutina", Ficha.ClipPropio);
            }
            Animar(dt);
        }

        // Invitado de un cooperativo: el lugar, la vida y el clip vienen del anfitrion; aca solo se anima (con AutoPaso apagado).
        public void MostrarReplica(string nuevoClip, float avance, float dt)
        {
            Poner(nuevoClip == Clips.Morir ? "muerto" : "replica", nuevoClip);
            if (Estado == "muerto") capsula.enabled = false;
            tClip += dt; tEstado += dt; metros += avance;
            Animar(dt);
        }

        void Mirar(Vector3 p, float dt)
        {
            var d = p - transform.position; d.y = 0f;
            if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), 360f * dt);
        }

        void Animar(float dt)
        {
            if (mezclando > 0f) mezclando -= dt;
            // Lejos de la camara se posa 1 de cada 4 cuadros.
            var cam = CamaraPrincipal.Actual;
            cuadro++; sinPosar += dt;
            if (mezclando <= 0f && cam != null && (cam.transform.position - transform.position).sqrMagnitude > 40f * 40f && (cuadro + Ficha.Semilla) % 4 != 0) return;
            if (mezclando > 0f) { Cuerpo.Restaurar(); Cuerpo.Mezclar(clip, tClip, metros, 1f - mezclando / DuracionDeMezcla); }
            else Cuerpo.Posar(clip, tClip, metros);
            Cuerpo.LimitarGiro(560f * sinPosar); sinPosar = 0f;
        }

        public void Medir(IDictionary<string, float> salida)
        {
            salida["velocidad_caminar"] = Ficha.VelocidadCaminar;
            salida["velocidad_correr"] = Ficha.VelocidadCorrer;
            salida["metros"] = metros;
            salida["vida"] = Salud.Current;
            salida["avisos"] = AvisosDados;
        }
    }
}
