using UnityEngine;
using UnityEngine.AI;
using SP.Red;

namespace SP.Zombis.Olas
{
    // Bot de la supervivencia: defiende su puesto, reanima, se cura, empuja y dispara. Como 'comprador' (partida automatica) ademas va a
    // los puestos de compra durante la preparacion y usa [E], como lo haria una persona.
    public sealed class BotDeOlas
    {
        const float Vista = 30f;
        public const float LejosConFusil = 12f, TiroLargoConFusil = 18f;
        // Habilidad (los valores de siempre por defecto; los bots novato/medio/experto de la calibracion adaptativa los cambian).
        public float Reaccion = 0.3f, Punteria = 2.0f, Empujones = 4f, Retroceso = 0f;
        public int CurarBajo = 50;

        readonly ArenaDeOlas arena;
        readonly SupervivienteZombi yo;
        readonly System.Random azar;
        readonly NavMeshPath camino;
        readonly Vector3[] esquinas = new Vector3[16];
        int cuantas;
        float proximoCamino, proximaMirada, apuntado, rafaga, pulso, rumbo, trabado;
        Vector3 marca;
        Infectado blanco;

        public BotDeOlas(ArenaDeOlas arena, SupervivienteZombi yo, int semilla)
        {
            this.arena = arena; this.yo = yo; azar = new System.Random(semilla);
            camino = new NavMeshPath();
        }

        // Que conviene comprar ahora (null: nada). Deja ademas 'donde' pararse.
        public bool Compra(out Vector3 donde, out bool sostener)
        {
            sostener = false; donde = default;
            int chapas = arena.Chapas;
            if (yo.Reserva < 120 && chapas >= arena.Precio(FormulaDeOlas.PrecioDeMunicion)) { donde = arena.Municion.position; return true; }
            if (yo.EsSoldado ? yo.Salud.Current < CurarBajo && chapas >= arena.Precio(FormulaDeOlas.PrecioDeBotiquin) : yo.Botiquines == 0 && chapas >= arena.Precio(FormulaDeOlas.PrecioDeBotiquin)) { donde = arena.Botiquin.position; return true; }
            for (int i = 0; i < arena.Barricadas.Count; i++)
            {
                var b = arena.Barricadas[i];
                if (b.Vida >= Barricada.VidaMaxima * 0.85f) continue;
                if (chapas < arena.Precio(b.EnPie ? FormulaDeOlas.PrecioDeArreglo : FormulaDeOlas.PrecioDeBarricada)) continue;
                donde = arena.Entradas[i].position - arena.Entradas[i].forward * 1.2f; return true;
            }
            if (arena.Torreta.Municion < 100 && chapas >= arena.Precio(arena.Torreta.Puesta ? FormulaDeOlas.PrecioDeBalasDeTorreta : FormulaDeOlas.PrecioDeTorreta))
            { donde = arena.PuestoDeTorreta.position; return true; }
            // Con todo comprado y el equipo listo, no se espera el reloj.
            if (arena.Reloj < ArenaDeOlas.SegundosDePreparacion - 6f) { donde = arena.Radio.position; sostener = true; return true; }
            return false;
        }

        // Con el arma de la campana las balas se acaban en plena ola: sin ninguna, va a la caja aunque no sea la preparacion.
        bool SinBalas(out Vector3 donde, out bool sostener)
        {
            donde = arena.Municion.position; sostener = false;
            return yo.EsSoldado && yo.Balas == 0 && yo.Reserva == 0 && arena.Chapas >= arena.Precio(FormulaDeOlas.PrecioDeMunicion);
        }

        public ComandoDeJugador Comando(float dt, bool comprador)
        {
            var c = new ComandoDeJugador { Rumbo = rumbo };
            if (!yo.Vivo) return c;
            Vector3 pos = yo.transform.position;
            proximaMirada -= dt;
            if (proximaMirada <= 0f || (blanco != null && !blanco.Salud.IsAlive)) { Mirar(); proximaMirada = 0.25f; }
            float cerca = blanco != null ? Vector3.Distance(blanco.transform.position, pos) : float.MaxValue;

            Vector3 meta = arena.Puestos[yo.Jugador].position;
            bool moverse = false, usar = false, mantener = false, sinBalas = false;
            c.Pulsos = yo.PulsosDeBot;   // agarrado, forcejea a ritmo de persona (ForcejeoDeAgarre)
            if (yo.EnPie && yo.AgarradoPor == null)
            {
                var caido = arena.CaidoMasCercano(yo);
                if (caido != null && cerca > 3f && !arena.LoAtiendeOtro(caido, yo))
                {
                    if (Vector3.Distance(caido.transform.position, pos) < 1.8f) usar = mantener = true;
                    else { meta = caido.transform.position; moverse = true; }
                }
                else if (comprador && !SP.Bestiario.BestiarioPoligono.Activo && ((sinBalas = SinBalas(out var donde, out bool sostener)) || cerca > 5f && arena.Estado == EstadoDeOlas.Preparacion && Compra(out donde, out sostener)))
                {
                    if (Plano(donde - pos).magnitude > 0.7f) { meta = donde; moverse = true; }
                    else { usar = true; mantener = sostener; }
                }
                else moverse = Plano(meta - pos).magnitude > 1f;
                // Tomar distancia del que se viene encima (0 = no lo hace).
                // Con el arma de la campana (balas con dispersion, no un rayo) de lejos no acierta: en la cola de la ola va a buscar al que queda.
                if (yo.EsSoldado && !usar && !sinBalas && blanco != null && cerca > LejosConFusil && arena.Estado == EstadoDeOlas.Ola && arena.Pendientes == 0 && arena.VivosDeLaOla <= 4)
                { meta = blanco.transform.position; moverse = true; }
                // Y si al que queda no se lo ve (un especial que ronda por afuera del muro), va hacia el hasta tenerlo a la vista:
                // esperandolo en el puesto la ola se quedaba un minuto con un solo infectado vivo.
                else if (yo.EsSoldado && !usar && !sinBalas && blanco == null && arena.Estado == EstadoDeOlas.Ola && arena.Pendientes == 0 && arena.VivosDeLaOla <= 4
                         && ElQueQueda(pos, out var resto))
                { meta = resto; moverse = true; }
                if (!usar && !sinBalas && blanco != null && cerca < Retroceso) { meta = pos + Plano(pos - blanco.transform.position).normalized * 2f; moverse = true; }   // sin balas no retrocede: va a la caja
                if (!yo.EsSoldado && yo.Botiquines > 0 && yo.Salud.Current < CurarBajo && cerca > 5f && !usar) { c.Habilidad = true; moverse = false; }
                if (cerca < 1.7f && azar.NextDouble() < Empujones * dt) c.Empujar = true;
            }

            Vector3 paso = Vector3.zero;
            if (moverse)
            {
                paso = Hacia(meta, dt);
                trabado = (pos - marca).sqrMagnitude < 0.6f ? trabado + dt : 0f;
                if ((pos - marca).sqrMagnitude >= 0.6f) marca = pos;
                if (trabado > 3f) { yo.Teletransportar(new Vector3(meta.x, pos.y, meta.z)); trabado = 0f; cuantas = 0; }
            }
            else trabado = 0f;

            if (blanco != null)
            {
                Vector3 ojos = pos + Vector3.up * (yo.EnPie ? SupervivienteZombi.AlturaDeOjos : -0.2f);
                Vector3 v = blanco.transform.position + Vector3.up * blanco.AlturaDeBlanco - ojos;
                rumbo = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg + (float)(azar.NextDouble() * 2.0 - 1.0) * Punteria;
                c.Elevacion = Mathf.Atan2(v.y, new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg;
                apuntado += dt; rafaga += dt;
                c.Disparar = !(yo.EsSoldado && cerca > TiroLargoConFusil) && apuntado > Reaccion && rafaga % 0.9f < 0.55f && arena.Cegado(yo.Jugador) <= 0f
                    && !(blanco is InfectadoOdre && cerca < InfectadoOdre.RadioDelEstallido) && (SP.Bestiario.BestiarioPoligono.PuedeTirar(blanco) || yo.Jugador == 0 && SP.Bestiario.BestiarioPoligono.ElPilotoTira);
            }
            else
            {
                apuntado = 0f;
                if (paso.sqrMagnitude > 0.01f) rumbo = Mathf.Atan2(paso.x, paso.z) * Mathf.Rad2Deg;
                c.Recargar = yo.Balas < SupervivienteZombi.Cargador / 2;
            }
            c.Rumbo = rumbo;
            var local = Quaternion.Euler(0f, -rumbo, 0f) * paso;
            c.Mover = new Vector2(local.x, local.z);
            if (usar)
            {
                if (mantener) c.Usar = true;
                else { pulso += dt; c.Usar = pulso > 0.45f; if (c.Usar) pulso = 0f; }
            }
            return c;
        }

        static Vector3 Plano(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // El infectado vivo mas cercano, se lo vea o no (para ir a buscarlo en la cola de la ola).
        static bool ElQueQueda(Vector3 pos, out Vector3 donde)
        {
            donde = pos; float mejor = float.MaxValue;
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                var inf = vivos[i];
                if (inf == null || !inf.Salud.IsAlive || inf.Ignorable) continue;
                float d = (inf.transform.position - pos).sqrMagnitude;
                if (d < mejor) { mejor = d; donde = inf.transform.position; }
            }
            return mejor < float.MaxValue;
        }

        // Lo que vale un infectado como blanco (menor = mejor); false si no se le tira. No mira la linea de tiro.
        bool Puntuar(Infectado inf, Vector3 ojos, out float puntaje)
        {
            puntaje = 0f;
            if (inf == null || !inf.Salud.IsAlive || inf.Ignorable && !SP.Bestiario.BestiarioEnOlas.SombraTirable(inf)) return false;
            float d = Vector3.Distance(inf.transform.position, ojos);
            if (d > Vista) return false;
            puntaje = d;
            if (inf is InfectadoAnzuelo a) puntaje = a.Presa != null ? -10f : d * 0.5f;
            else if (inf is InfectadoCampanero) puntaje = d * 0.4f;
            else if (inf is JefeDeOlas) puntaje = d * 0.8f;
            else if (inf is InfectadoZancudo z) puntaje = z.Presa != null ? -10f : d * 0.5f;
            else if (inf is InfectadoOdre) puntaje = d < InfectadoOdre.RadioDelEstallido ? d + 6f : d * 0.6f;
            if (inf.Ignorable) puntaje += 100f;   // primero lo que se ve bien
            return true;
        }

        void Mirar()
        {
            var anterior = blanco; blanco = null;
            float mejor = float.MaxValue;
            Vector3 ojos = yo.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
            // El blanco que ya se tiene sigue, salvo que otro sea claramente mejor (PunteriaDeBot).
            if (Puntuar(anterior, ojos, out float actual) && Vision.Libre(ojos, anterior.transform.position + Vector3.up * anterior.AlturaDeBlanco))
            { blanco = anterior; mejor = PunteriaDeBot.Umbral(actual); }
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                var inf = vivos[i];
                if (inf == anterior || !Puntuar(inf, ojos, out float puntaje)) continue;
                if (puntaje >= mejor || !Vision.Libre(ojos, inf.transform.position + Vector3.up * inf.AlturaDeBlanco)) continue;
                mejor = puntaje; blanco = inf;
            }
        }

        // A que esquina del camino se va. La esquina que ya se alcanzo (a menos de 0,4 m) no se vuelve a buscar: con la regla de antes
        // ("la primera que quede a mas de 0,4 m"), al doblar una esquina cerrada ir a la siguiente alejaba de la anterior, se la volvia
        // a elegir y el rumbo (y la camara de quien lo mira) saltaba entre las dos cuadro por medio.
        public const float RadioDeEsquina = 0.4f, RadioAlRecalcular = 0.6f;
        public static int EsquinaSiguiente(Vector3[] esquinas, int cuantas, Vector3 pos, int siguiente, float radio = RadioDeEsquina)
        {
            if (siguiente < 1) siguiente = 1;
            while (siguiente < cuantas - 1 && Plano(esquinas[siguiente] - pos).sqrMagnitude <= radio * radio) siguiente++;
            return siguiente;
        }

        // La regla vieja, para que la prueba muestre el defecto que tenia.
        public static int EsquinaSinMemoria(Vector3[] esquinas, int cuantas, Vector3 pos)
        {
            for (int i = 1; i < cuantas; i++) if (Plano(esquinas[i] - pos).sqrMagnitude > RadioDeEsquina * RadioDeEsquina) return i;
            return cuantas;
        }

        int siguiente = 1;

        Vector3 Hacia(Vector3 meta, float dt)
        {
            proximoCamino -= dt;
            Vector3 pos = yo.transform.position;
            if (proximoCamino <= 0f || cuantas == 0)
            {
                proximoCamino = 0.4f; cuantas = 0;
                if (NavMesh.SamplePosition(pos, out var a, 2f, NavMesh.AllAreas) && NavMesh.SamplePosition(meta, out var b, 2.5f, NavMesh.AllAreas)
                    && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino)) cuantas = camino.GetCornersNonAlloc(esquinas);
                // El camino nuevo arranca donde esta parado: la esquina que estaba doblando puede quedar apenas afuera del radio.
                siguiente = EsquinaSiguiente(esquinas, cuantas, pos, 1, RadioAlRecalcular);
            }
            siguiente = EsquinaSiguiente(esquinas, cuantas, pos, siguiente);
            if (siguiente < cuantas)
            {
                Vector3 d = Plano(esquinas[siguiente] - pos);
                if (d.sqrMagnitude > RadioDeEsquina * RadioDeEsquina || siguiente < cuantas - 1) return d.normalized;
            }
            return Plano(meta - pos).normalized;
        }
    }
}
