using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Core;
using SP.Enemigos;
using SP.Presentation;

namespace SP.Horda
{
    // Los que agarran: el Anzuelo tira un cable de lejos y arrastra; el Zancudo salta encima. La presa no camina ni tira hasta que un companero les
    // pega, o hasta que se cansan: quedarse solo no puede ser una condena.
    public sealed partial class EnemigoInfectado
    {
        public const float SegundosDeAgarre = 5f, RecargaDeAgarre = 9f, AvisoDeAgarre = 1.1f, SegundosDeSalto = 0.55f, VelocidadDeArrastre = 2.6f;
        public const float AgarreMinimo = 4f, AlcanceDelCable = 16f, AlcanceDelSalto = 11f;
        public const int DanoParaSoltar = 30;

        public Soldier Presa { get; private set; }
        public Action<EnemigoInfectado, Soldier> AlAgarrar;
        bool Agarra => Especie == EspecieDeInfectado.Anzuelo || Especie == EspecieDeInfectado.Zancudo;

        static readonly HashSet<Soldier> presas = new HashSet<Soldier>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarPresas() { presas.Clear(); gracia.Clear(); reloj = 0f; cuadroDelReloj = -1; }

        // Forcejeo: la misma regla y la misma vista que en Sal Negra y las arenas (SP.Zombis.ForcejeoDeAgarre). Si la presa es el soldado
        // que maneja la persona, cuentan sus pulsaciones; si no, forcejea a ritmo de persona. Recien soltado, un instante nadie lo agarra.
        public SP.Zombis.ForcejeoDeAgarre Forcejeo;
        public static int Zafadas { get; private set; }
        static readonly Dictionary<Soldier, float> gracia = new Dictionary<Soldier, float>();
        static float reloj;
        static int cuadroDelReloj = -1;
        // Un solo reloj para la gracia de todos: avanza una vez por cuadro (fuera de Play, con cada paso: ahi los cuadros no corren).
        static void AvanzarReloj(float dt)
        {
            if (Application.isPlaying && Time.frameCount == cuadroDelReloj) return;
            cuadroDelReloj = Time.frameCount; reloj += dt;
        }
        byte pulsoVisto;
        static bool EnGracia(Soldier s) => gracia.TryGetValue(s, out float hasta) && reloj < hasta;
        public static bool DeLaPersona(Soldier s) => s != null && s.Brain != null && s.Brain.IsPossessedByPlayer;

        // True: se solto forcejeando.
        bool Forcejear(float dt)
        {
            int n;
            if (DeLaPersona(Presa))
            {
                byte c = SP.Zombis.MandoDeForcejeo.Cuenta;
                n = unchecked((byte)(c - pulsoVisto)); pulsoVisto = c;
            }
            else n = SP.Zombis.ForcejeoDeAgarre.PulsosDeBot(Forcejeo.Tiempo + dt) - SP.Zombis.ForcejeoDeAgarre.PulsosDeBot(Forcejeo.Tiempo);
            bool libre = Forcejeo.Paso(dt, n);
            if (DeLaPersona(Presa) && !libre) SP.Zombis.VistaDeForcejeo.Mostrar(Forcejeo.Barra);
            if (!libre) return false;
            gracia[Presa] = reloj + SP.Zombis.ForcejeoDeAgarre.Gracia;
            Zafadas++;
            Soltar();
            return true;
        }

        float recargaDeAgarre = 0.4f, llevaAgarrado, mordida, vuelo;
        int vidaAlAgarrar;
        Vector3 desdeDondeSalta, dondeCae;
        Soldier mira;
        LineRenderer cable;
        Transform punta;

        // True: este cuadro lo uso para agarrar (o ya tiene a alguien).
        bool ConAgarre(float dt)
        {
            if (Presa != null) { Sostener(dt); return true; }
            if (vuelo > 0f) { Volar(dt); return true; }
            recargaDeAgarre -= dt;
            if (Blanco == null || !Sirve(Blanco)) Blanco = KitDeEnemigo.BuscarBlanco(transform.position, Vista);
            if (Blanco == null || recargaDeAgarre > 0f || !Sirve(Blanco)) return false;
            var hacia = Blanco.transform.position - transform.position; hacia.y = 0f;
            float d = hacia.magnitude, tope = Especie == EspecieDeInfectado.Anzuelo ? AlcanceDelCable : AlcanceDelSalto;
            if (d < AgarreMinimo || d > tope || !KitDeEnemigo.LineaLibre(transform.position + Vector3.up * 0.6f, Blanco.transform.position, transform)) { if (Avisando) CancelarAviso(); return false; }
            Mirar(hacia, dt, 540f);
            if (!Avisando) { Avisar(SfxKind.EnemySpotted, 0.9f); return true; }
            if (!Disparar(AvisoDeAgarre)) return true;
            mira = Blanco;
            // La gracia de recien soltado se mira al agarrar, no al elegir: el aviso se ve igual, pero el cable (o el salto) falla.
            if (Especie == EspecieDeInfectado.Anzuelo) { if (EnGracia(mira)) recargaDeAgarre = 2f; else Agarrar(mira); return true; }
            if (!NavMesh.SamplePosition(mira.transform.position, out var piso, 2f, NavMesh.AllAreas)) { recargaDeAgarre = 2f; return true; }
            desdeDondeSalta = transform.position; dondeCae = new Vector3(piso.position.x, transform.position.y + piso.position.y - Pies(transform.position).y, piso.position.z);
            vuelo = 0.0001f;
            return true;
        }

        static Vector3 Pies(Vector3 p) => p - Vector3.up * SoldierMotor.PivoteSobrePiso;

        // A quien maneja otra persona en red no se lo agarra: su maquina decide como se mueve.
        static bool Sirve(Soldier s) => s != null && s.Health.IsAlive && s.Motor != null && !presas.Contains(s) && !SP.Red.CampanaEnRed.EsDeOtroJugador(s);

        void Volar(float dt)
        {
            vuelo += dt;
            float k = Mathf.Clamp01(vuelo / SegundosDeSalto);
            transform.position = Vector3.Lerp(desdeDondeSalta, dondeCae, k) + Vector3.up * (2.2f * 4f * k * (1f - k));
            if (k < 1f) return;
            vuelo = 0f; recargaDeAgarre = 3f;
            if (mira != null && Sirve(mira) && !EnGracia(mira) && Plano(mira.transform.position - transform.position) < 1.7f) Agarrar(mira);   // el que se corrio a tiempo, zafo
        }

        static float Plano(Vector3 v) { v.y = 0f; return v.magnitude; }

        public void Agarrar(Soldier s)
        {
            if (!Sirve(s)) return;
            Presa = s; presas.Add(s);
            Forcejeo.Empezar(); pulsoVisto = SP.Zombis.MandoDeForcejeo.Cuenta;
            llevaAgarrado = 0f; mordida = 0.5f; vidaAlAgarrar = Soldado.Health.Current;
            s.Motor.Atado = true;
            if (s.Weapon != null) s.Weapon.Trabada = true;
            AlAgarrar?.Invoke(this, s);
        }

        public void Soltar()
        {
            if (cable != null) cable.enabled = false;
            if (Presa == null) { if (!ReferenceEquals(Presa, null)) { presas.Remove(Presa); Presa = null; } return; }
            Presa.Motor.Atado = false;
            if (Presa.Weapon != null) Presa.Weapon.Trabada = false;
            presas.Remove(Presa);
            Presa = null; recargaDeAgarre = RecargaDeAgarre;
        }

        void Sostener(float dt)
        {
            llevaAgarrado += dt;
            if (!Presa.Health.IsAlive || !Presa.gameObject.activeInHierarchy || Soldado.Health.Current <= vidaAlAgarrar - DanoParaSoltar || llevaAgarrado >= SegundosDeAgarre) { Soltar(); return; }
            if (Forcejear(dt)) return;
            var d = transform.position - Presa.transform.position; d.y = 0f;
            Mirar(-d, dt, 720f);
            if (d.magnitude > 1.5f && NavMesh.SamplePosition(Pies(Presa.transform.position) + d.normalized * (VelocidadDeArrastre * dt), out var h, 0.6f, NavMesh.AllAreas))
                Presa.transform.position = new Vector3(h.position.x, h.position.y + SoldierMotor.PivoteSobrePiso, h.position.z);
            mordida -= dt;
            if (mordida > 0f) return;
            mordida = 1f;
            Presa.Health.TakeDamage(Mathf.RoundToInt(Ficha.Dano * Fuerza), Soldado.Id);
            if (Presa != null && !Presa.Health.IsAlive) Soltar();
        }

        void ArmarCable()
        {
            var sal = KitDeEnemigo.Material("anzuelo_cristal", new Color(0.55f, 0.85f, 0.95f), 0.9f, 0f, new Color(0.15f, 0.5f, 0.7f));
            KitDeEnemigo.Pieza(cuerpo.Torso, "Carrete", MallaProcedural.TroncoDeCono(0.18f, 0.18f, 0.16f, 8), sal, new Vector3(0.34f, 0.45f, -0.05f), new Vector3(0f, 0f, 90f));
            punta = KitDeEnemigo.Nodo(cuerpo.Torso, "Punta", new Vector3(0.32f, 0.3f, 0.4f));
            KitDeEnemigo.Pieza(punta, "Gancho", MallaProcedural.TroncoDeCono(0.09f, 0.005f, 0.35f, 4), sal, Vector3.zero, new Vector3(90f, 0f, 0f));
            cable = punta.gameObject.AddComponent<LineRenderer>();
            cable.sharedMaterial = sal; cable.widthMultiplier = 0.06f; cable.positionCount = 2; cable.enabled = false;
        }

        void AnimarAgarre()
        {
            if (cable == null) return;
            cable.enabled = Presa != null;
            if (Presa == null) return;
            cable.SetPosition(0, punta.position); cable.SetPosition(1, Presa.transform.position + Vector3.up * 0.2f);
        }
    }
}
