using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;
using G = SP.Operacion.MansionGeometria;

namespace SP.Operacion
{
    // Lo unico del director que usa el rescate de rezagados. Lo implementa un adaptador anidado en OperacionDirector.Compuertas.cs.
    interface IOperacionRezagados
    {
        Transform Heli { get; }
        Transform HeliAterrizaje { get; }
        bool MandoActivo { get; }
        bool EstaEnElCampanario(Soldier a);
        bool EncerradoTrasCompuerta(Soldier a, Soldier yo);
    }

    // La red de seguridad de la mansion: acerca al jugador (o al helicoptero) al aliado que quedo atras.
    sealed class RezagadosDeLaMansion
    {
        readonly IOperacionRezagados m;

        internal RezagadosDeLaMansion(IOperacionRezagados m) { this.m = m; }

        Transform heli => m.Heli;
        Transform heliAterrizaje => m.HeliAterrizaje;
        bool EstaEnElCampanario(Soldier a) => m.EstaEnElCampanario(a);
        bool EncerradoTrasCompuerta(Soldier a, Soldier yo) => m.EncerradoTrasCompuerta(a, yo);
        static List<Soldier> AliadosAEvacuar(bool soloVivos) => OperacionDirector.AliadosAEvacuar(soloVivos);
        static void ColocarEnElPiso(Transform t, Vector3 piso) => OperacionDirector.ColocarEnElPiso(t, piso);

        internal readonly Dictionary<int, float> rezagadosDePiso = new Dictionary<int, float>();
        float proximoRescateDePiso;
        public int AliadosReubicadosDePiso { get; internal set; }

        public int AliadosLiberadosDeCompuerta { get; internal set; }
        public int AliadosTraidosAlCambiarDePiso { get; internal set; }
        internal int pisoDeCortesia = -1; internal float cortesiaDesde = -1f;

        // Pone al aliado 'atras' m detras del jugador (y 'lado' m al costado), sobre el NavMesh del piso del jugador.
        void TraerAliadoAlJugador(Soldier a, Soldier yo, float atras, float lado)
        {
            var f = yo.transform.forward; f.y = 0f; if (f.sqrMagnitude < 0.01f) f = Vector3.forward; f.Normalize();
            var d = yo.transform.position - f * atras + Vector3.Cross(Vector3.up, f) * lado;
            d.y = yo.transform.position.y - SP.Actors.SoldierMotor.PivoteSobrePiso;
            ColocarEnElPiso(a.transform, d);
            a.Brain.CancelOrder(); a.Brain.ReactivarNavegacion();
        }

        internal void TraerAliadosAlPisoNuevo(Soldier yo)
        {
            if (yo == null || pisoDeCortesia < 1) return;
            if (G.EnTorre(yo.transform.position, out _, 0.8f) || G.NivelDe(yo.transform.position) < pisoDeCortesia) { cortesiaDesde = -1f; return; }
            if (cortesiaDesde < 0f) { cortesiaDesde = Time.time; return; }
            if (Time.time - cortesiaDesde < OperacionDirector.SegundosDeCortesiaDePiso) return;
            int n = 0;
            foreach (var a in AliadosAEvacuar(true))
            {
                if (a == null || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy || a.Brain == null || a.Brain.IsPossessedByPlayer || a == yo) continue;
                if (G.NivelDe(a.transform.position) >= pisoDeCortesia && !G.EnTorre(a.transform.position, out _, 0.8f)) continue;
                TraerAliadoAlJugador(a, yo, 3f, (n % 2 == 0 ? 1f : -1f) * (0.8f + 0.5f * (n / 2)));
                n++; AliadosTraidosAlCambiarDePiso++; rezagadosDePiso.Remove(a.Id);
                GameLog.Line($"[Operacion] {a.DisplayName} no habia pasado al piso {pisoDeCortesia}: reaparece detras del jugador");
            }
            pisoDeCortesia = -1;
        }

        internal void RescatarAliadosDeOtroPiso(Soldier yo)
        {
            if (yo == null || Time.time < proximoRescateDePiso) return;
            proximoRescateDePiso = Time.time + 1f;
            foreach (var a in AliadosAEvacuar(true))
            {
                if (a == null || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy || a.Brain == null || a.Brain.IsPossessedByPlayer || a == yo) continue;
                // Con el mando tactico las unidades obedecen al operador de la radio (que se queda abajo): la que sube al campanario a proposito, o va
                // camino de otro lado por orden, no esta "trabada en otro piso". Traerla de vuelta a los pocos segundos deshacia la orden (#101i:
                // Vega subia a 6,5 m y reaparecia en el piso de la plaza).
                if (m.MandoActivo && (a.Brain.TieneOrden || EstaEnElCampanario(a))) { rezagadosDePiso.Remove(a.Id); continue; }
                bool encerrado = EncerradoTrasCompuerta(a, yo);
                bool lejos = encerrado || Mathf.Abs(a.transform.position.y - yo.transform.position.y) > OperacionDirector.DiferenciaDePisoParaRezago || OperacionDirector.Plano(a.transform.position, yo.transform.position).magnitude > OperacionDirector.DistanciaDeRezago;
                if (!lejos) { rezagadosDePiso.Remove(a.Id); continue; }
                rezagadosDePiso.TryGetValue(a.Id, out float t);
                t += 1f;
                if (t < (encerrado ? OperacionDirector.SegundosDeRezagoEnReja : OperacionDirector.SegundosDeRezagoDePiso)) { rezagadosDePiso[a.Id] = t; continue; }
                rezagadosDePiso.Remove(a.Id);
                if (encerrado)
                {
                    TraerAliadoAlJugador(a, yo, 3f, 0.8f * ((a.Id % 3) - 1));
                    AliadosLiberadosDeCompuerta++;
                    GameLog.Line($"[Operacion] {a.DisplayName} estaba encerrado tras una reja: reaparece detras del jugador");
                    continue;
                }
                float ang = UnityEngine.Random.value * Mathf.PI * 2f, r = UnityEngine.Random.Range(2f, 4f);
                var destino = new Vector3(yo.transform.position.x + Mathf.Cos(ang) * r, yo.transform.position.y - SP.Actors.SoldierMotor.PivoteSobrePiso, yo.transform.position.z + Mathf.Sin(ang) * r);
                ColocarEnElPiso(a.transform, destino);
                a.Brain.CancelOrder(); a.Brain.ReactivarNavegacion();
                AliadosReubicadosDePiso++;
                GameLog.Line($"[Operacion] {a.DisplayName} estaba trabado en otro piso/lejos: reaparece junto al jugador");
            }
        }

        internal readonly Dictionary<int, float> rezagadosDelHeli = new Dictionary<int, float>();
        internal float proximaAyudaAlHeli;
        public int AliadosAyudadosAlHeli { get; internal set; }

        internal void AyudarALaEscuadraAlHeli()
        {
            if (heli == null || Time.time < proximaAyudaAlHeli) return;
            proximaAyudaAlHeli = Time.time + 1.5f;
            // El helicoptero de rescate espera en el aire (pad + 16 m): la altura del techo es la del helipad, no la del helicoptero.
            float techo = heliAterrizaje != null ? heliAterrizaje.position.y : heli.position.y;
            if (techo < 10f) return;   // el helicoptero no esta en la azotea: nada que subir
            foreach (var a in AliadosAEvacuar(false))
            {
                if (a == null || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy || a.Brain == null || a.Brain.IsPossessedByPlayer) continue;
                // #395 ("se trabo no avanza"): ya en el techo pero parado contra un parapeto/mueble lejos del heli: tambien se lo acerca (a los 12 s).
                bool enElTecho = a.transform.position.y >= techo - 4f;
                if (enElTecho && OperacionDirector.Plano(a.transform.position, heli.position).magnitude <= OperacionDirector.RadioDeLaZonaDeSubida - 1f) { rezagadosDelHeli.Remove(a.Id); continue; }
                rezagadosDelHeli.TryGetValue(a.Id, out float t);
                t += 1.5f;
                if (t < (enElTecho ? OperacionDirector.SegundosDeRezagoEnElTecho : OperacionDirector.SegundosDeRezagoAlHeli)) { rezagadosDelHeli[a.Id] = t; continue; }
                rezagadosDelHeli.Remove(a.Id);
                float ang = UnityEngine.Random.value * Mathf.PI * 2f, r = UnityEngine.Random.Range(3.5f, 7f);
                var destino = new Vector3(heli.position.x + Mathf.Cos(ang) * r, techo - 0.3f, heli.position.z + Mathf.Sin(ang) * r);
                if (UnityEngine.AI.NavMesh.SamplePosition(destino, out var h, 3f, UnityEngine.AI.NavMesh.AllAreas)) destino = h.position;
                ColocarEnElPiso(a.transform, destino);
                a.Brain.CancelOrder(); a.Brain.ReactivarNavegacion();
                AliadosAyudadosAlHeli++;
                GameLog.Line($"[Operacion] Extraccion: {a.DisplayName} no llegaba a la azotea, se lo acerca al helicoptero");
            }
        }
    }
}
