using UnityEngine;
using UnityEngine.AI;
using SP.Red;

namespace SP.Zombis
{
    // Bot superviviente: llena el mismo ComandoDeJugador que una persona. Sigue al lider, dispara, empuja, reanima, se cura y ayuda al
    // agarrado. Como 'lider' (partida automatica) ademas va al objetivo del nivel y lo usa.
    public sealed class BotZombi
    {
        public const float Vista = 28f, Reaccion = 0.3f, CadaMirada = 0.25f;
        public float Error = 2f, TiempoDeReaccion = Reaccion, Rafaga = 0.55f, Empujones = 4f;

        // Para un bot que juega desde otra maquina: frena al llegar segun la demora de ida y vuelta, y no puede teletransportarse.
        public float Demora;
        public bool SinAtajos;

        readonly NivelZombi nivel;
        readonly SupervivienteZombi yo;
        readonly System.Random azar;
        readonly NavMeshPath camino = new NavMeshPath();
        readonly Vector3[] esquinas = new Vector3[24];
        int cuantas;
        float proximoCamino, proximaMirada, apuntado, rafaga, pulso, trabado, rumbo;
        Infectado blanco;
        // El que hace de persona lleva la camara: gira a velocidad humana, no suelta lo que esta usando para mirar otra cosa ni al blanco porque
        // un pilar lo tape un instante. Sin esto la camara saltaba entre dos rumbos cuadro por medio (video v8, capitulo 3).
        public const float GiroDePersona = 420f, DeFrente = 12f, EnLaMira = 8f, SegundosDePelea = 0.6f, SegundosSinVerlo = 0.5f;
        public const float SegundosSinDarle = 5f, SegundosIgnorado = 6f, EsperaParaGirar = 0.45f, SegundosDeError = 0.3f;
        float pelea, sinVerlo, sinBlanco, sinDarle, ignorarHasta, reloj, hastaLaEsquina, error, restaDelError;
        int vidaDelBlanco, esquina;
        Infectado ignorado, medido;
        bool usando;
        float usoReciente;
        Vector3 loQueUsaba, metaDelCamino;

        // Al que ve detras de una reja y no le entra ningun tiro lo deja un rato y sigue camino: se quedaba clavado tirandole.
        void DejarAlInalcanzable(float dt)
        {
            reloj += dt;
            if (blanco == null || blanco != medido || blanco.Salud.Current < vidaDelBlanco) { medido = blanco; sinDarle = 0f; }
            if (blanco == null) return;
            vidaDelBlanco = blanco.Salud.Current;
            if ((sinDarle += dt) < SegundosSinDarle) return;
            ignorado = blanco; ignorarHasta = reloj + SegundosIgnorado; blanco = medido = null; sinDarle = 0f; proximaMirada = 0f;
        }
        bool Persona => SinAtajos;
        Vector3 marca;

        public BotZombi(NivelZombi nivel, SupervivienteZombi yo, int semilla)
        {
            this.nivel = nivel; this.yo = yo; azar = new System.Random(semilla);
            camino = new NavMeshPath();
        }

        public ComandoDeJugador Comando(float dt, bool lider)
        {
            var c = new ComandoDeJugador { Rumbo = rumbo };
            if (!yo.Vivo) return c;
            Vector3 pos = yo.transform.position;
            proximaMirada -= dt;
            if (proximaMirada <= 0f || (blanco != null && !blanco.Salud.IsAlive)) { Mirar(); proximaMirada = CadaMirada; }
            if (Persona && yo.EnPie && !yo.Cargando && !usando) DejarAlInalcanzable(dt);
            float cerca = blanco != null ? Vector3.Distance(blanco.transform.position, pos) : float.MaxValue;
            pelea = cerca <= 2f ? SegundosDePelea : pelea - dt;   // a 2 m justos no duda entre pelear y usar
            bool encima = cerca <= 2f || (Persona && pelea > 0f);
            float holgura = Persona && usando ? 0.3f : 0f;        // ya lo esta usando: un paso no lo saca de lugar

            Vector3 meta = pos;
            bool moverse = false, usar = false, mantener = false;
            Vector3 mira = default;
            c.Pulsos = yo.PulsosDeBot;   // agarrado, forcejea a ritmo de persona (ForcejeoDeAgarre)
            if (yo.EnPie && yo.AgarradoPor == null)
            {
                var caido = nivel.CaidoMasCercano(yo);
                if (caido != null && cerca > 3.5f && Mathf.Abs(caido.transform.position.y - pos.y) < 2.5f && Vector3.Distance(caido.transform.position, pos) < 35f && !nivel.LoAtiendeOtro(caido, yo))
                {
                    if (Vector3.Distance(caido.transform.position, pos) < 1.8f) usar = mantener = true;
                    else { meta = caido.transform.position; moverse = true; }
                }
                else if (lider)
                {
                    if (nivel.Objetivo(yo, out var destino, out bool usarlo, out float radio, out bool sostener, out Vector3 mirarA))
                    {
                        // El que hace de persona se mueve con el cuerpo de la campana: con 1,3 m frenaba 10 cm afuera del alcance de la puerta.
                        if (SinAtajos && nivel.Fase == FaseDelNivel.Refugio) radio = Mathf.Min(radio, 1f);
                        if (Vector3.Distance(Plano(destino), Plano(pos)) > radio + holgura) { meta = destino; moverse = cerca > 5f || blanco is InfectadoMojon; }
                        else if (usarlo && (!encima || blanco is InfectadoMojon || nivel.Fase == FaseDelNivel.Refugio))   // apretados contra la puerta no se la abria nunca
                            { usar = true; mantener = sostener; mira = mirarA; }
                    }
                }
                else if (nivel.ObjetivoDeAyudante(yo, out var puesto, out float cercaDe, out Vector3 haciaDonde))
                {
                    if (Vector3.Distance(Plano(puesto), Plano(pos)) > cercaDe) { meta = puesto; moverse = cerca > 3f; }
                    else if (cerca > 2f) { usar = mantener = true; mira = haciaDonde; }
                    if (trabado > 3f && !SinAtajos) { yo.Teletransportar(puesto + Vector3.up * 0.2f); trabado = 0f; cuantas = 0; }
                }
                else
                {
                    var guia = nivel.Lider();
                    if (guia != null && guia != yo)
                    {
                        int k = yo.Jugador;
                        Vector3 sitio = guia.transform.position + Quaternion.Euler(0f, guia.transform.eulerAngles.y, 0f) * new Vector3(k == 1 ? -1.4f : k == 2 ? 1.4f : 0f, 0f, k == 3 ? -2.8f : -1.8f);
                        float d = Vector3.Distance(Plano(guia.transform.position), Plano(pos));
                        // Adentro del refugio final todos entran.
                        if (nivel.HayQueRefugiarse && !nivel.EnElRefugio(pos)) { meta = nivel.LugarEnElRefugio(k); moverse = true; }
                        else if (d > 3.2f && !nivel.HayQueRefugiarse) { meta = d > 6f ? guia.transform.position : sitio; moverse = true; }
                        if (!SinAtajos && (d > 30f || (d > 12f && trabado > 4f))) { yo.Teletransportar(guia.transform.position - guia.transform.forward * 1.2f); trabado = 0f; cuantas = 0; }
                    }
                }
                // Con un bulto en las manos no se puede curar: antes se quedaba parado intentandolo y el capitulo 6 no terminaba.
                if (yo.Botiquines > 0 && yo.Salud.Current < yo.Salud.MaxHealth / 2 && cerca > 7f && !usar && !yo.Cargando) { c.Habilidad = true; moverse = false; }
                if (cerca < 1.7f && azar.NextDouble() < Empujones * dt) c.Empujar = true;
            }

            Vector3 paso = Vector3.zero;
            if (moverse)
            {
                paso = Hacia(meta, dt);
                trabado = (pos - marca).sqrMagnitude < 0.6f ? trabado + dt : 0f;
                if ((pos - marca).sqrMagnitude >= 0.6f) marca = pos;
                if (lider && !SinAtajos && trabado > 3f && cuantas > 1) { yo.Teletransportar(esquinas[1] + Vector3.up * 1.05f); trabado = 0f; cuantas = 0; }
            }
            else trabado = 0f;

            float quiere = rumbo;
            if (blanco != null)
            {
                Vector3 ojos = pos + Vector3.up * (yo.EnPie ? SupervivienteZombi.AlturaDeOjos : -0.2f);
                Vector3 v = blanco.transform.position + Vector3.up * blanco.AlturaDeBlanco - ojos;
                // Un sorteo por cuadro siempre. El que lleva la camara sostiene el error 0,3 s: cada cuadro era un temblor en pantalla.
                float sorteo = (float)(azar.NextDouble() * 2.0 - 1.0);
                if (!Persona || (restaDelError -= dt) <= 0f) { error = sorteo; restaDelError = SegundosDeError; }
                quiere = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg + error * Error;
                c.Elevacion = Mathf.Atan2(v.y, new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg;
                apuntado += dt; rafaga += dt; sinBlanco = 0f;
                c.Disparar = apuntado > TiempoDeReaccion && rafaga % 0.9f < Rafaga && (!mantener || cerca < 6f) && nivel.Cegado(yo.Jugador) <= 0f
                    && !(blanco is InfectadoOdre && cerca < InfectadoOdre.RadioDelEstallido) && sinVerlo <= 0f;
            }
            else
            {
                apuntado = 0f;
                sinBlanco += dt;   // recien lo perdio de vista: camina de costado un momento antes de darse vuelta
                if (paso.sqrMagnitude > 0.01f && (!Persona || sinBlanco > EsperaParaGirar)) quiere = Mathf.Atan2(paso.x, paso.z) * Mathf.Rad2Deg;
                c.Recargar = yo.Balas < SupervivienteZombi.Cargador / 2;
            }
            bool miraLoQueUsa = usar && mira != default;
            // Entre toque y toque el puesto se apaga un instante: sigue mirandolo.
            usoReciente = miraLoQueUsa ? EsperaParaGirar : usoReciente - dt;
            if (miraLoQueUsa) loQueUsaba = mira;
            if (Persona && (miraLoQueUsa || (usoReciente > 0f && !moverse && !encima))) { Vector3 v = loQueUsaba - pos; quiere = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; c.Disparar = false; }
            rumbo = Persona ? Mathf.MoveTowardsAngle(rumbo, quiere, GiroDePersona * dt) : quiere;
            float falta = Mathf.Abs(Mathf.DeltaAngle(rumbo, quiere));
            if (Persona && falta > EnLaMira) c.Disparar = false;
            usando = miraLoQueUsa;
            c.Rumbo = rumbo;
            var local = Quaternion.Euler(0f, -rumbo, 0f) * paso;
            c.Mover = new Vector2(local.x, local.z);
            // Un paso no pasa de largo la esquina: si no, al cuadro siguiente volvia, y asi sin parar.
            if (Persona && moverse && yo.EsSoldado) c.Mover *= Mathf.Clamp01(hastaLaEsquina / Mathf.Max(0.001f, yo.Cuerpo.Motor.MoveSpeed * dt));
            if (Demora > 0f && moverse) c.Mover *= Mathf.Clamp(Vector3.Distance(Plano(meta), Plano(pos)) / (SupervivienteZombi.Velocidad * Demora), 0.2f, 1f);

            if (usar)
            {
                if (mantener) c.Usar = true;
                else { pulso += dt; c.Usar = pulso > 0.45f && !(Persona && miraLoQueUsa && falta > DeFrente); if (c.Usar) pulso = 0f; }
                // Al usar algo se lo mira: entre dos cosas pegadas gana la que se tiene enfrente.
                if (Persona && miraLoQueUsa) { c.Usar &= falta <= DeFrente; c.Mover = Vector2.zero; }   // primero de frente, despues la mano
                else if (mira != default && c.Usar)
                {
                    Vector3 v = mira - pos;
                    c.Rumbo = rumbo = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
                    c.Disparar = false; c.Mover = Vector2.zero;
                }
            }
            return c;
        }

        static Vector3 Plano(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // Lo que vale un infectado como blanco (menor = mejor); false si no se le tira. No mira la linea de tiro.
        bool Puntuar(Infectado inf, Vector3 ojos, out float puntaje)
        {
            puntaje = 0f;
            if (inf == null || !inf.Salud.IsAlive || inf.Ignorable || (inf == ignorado && reloj < ignorarHasta)) return false;
            float d = Vector3.Distance(inf.transform.position, ojos);
            if (d > Vista || (!inf.Alerta && d > 14f)) return false;
            puntaje = d;
            if (inf is InfectadoAnzuelo a) puntaje = a.Presa != null ? -10f : d * 0.5f;
            else if (inf is InfectadoCampanero) puntaje = d * 0.4f;
            else if (inf is InfectadoZancudo z) puntaje = z.Presa != null ? -10f : d * 0.5f;
            else if (inf is InfectadoOdre) puntaje = d < InfectadoOdre.RadioDelEstallido ? d + 6f : d * 0.6f;
            return true;
        }

        void Mirar()
        {
            var anterior = blanco; blanco = null;
            float mejor = float.MaxValue;
            Vector3 ojos = yo.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
            // El blanco que ya se tiene sigue, salvo que otro sea claramente mejor (PunteriaDeBot).
            if (Puntuar(anterior, ojos, out float actual) && Vision.Libre(ojos, anterior.transform.position + Vector3.up * anterior.AlturaDeBlanco))
            { blanco = anterior; mejor = PunteriaDeBot.Umbral(actual); sinVerlo = 0f; }
            else if (Persona && anterior != null && Puntuar(anterior, ojos, out actual) && (sinVerlo += CadaMirada) <= SegundosSinVerlo) { blanco = anterior; mejor = PunteriaDeBot.Umbral(actual); }
            else sinVerlo = 0f;
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                var inf = vivos[i];
                if (inf == anterior || !Puntuar(inf, ojos, out float puntaje)) continue;
                if (puntaje >= mejor || !Vision.Libre(ojos, inf.transform.position + Vector3.up * inf.AlturaDeBlanco)) continue;
                mejor = puntaje; blanco = inf; sinVerlo = 0f;
            }
        }

        Vector3 Hacia(Vector3 meta, float dt)
        {
            proximoCamino -= dt;
            Vector3 pos = yo.transform.position;
            if (proximoCamino <= 0f || cuantas == 0 || (Persona && (meta - metaDelCamino).sqrMagnitude > 0.25f))   // otro destino: no sigue por el camino viejo
            {
                metaDelCamino = meta;
                proximoCamino = 0.4f; cuantas = 0; esquina = 1;
                if (NavMesh.SamplePosition(pos, out var a, 2f, NavMesh.AllAreas) && NavMesh.SamplePosition(meta, out var b, 2.5f, NavMesh.AllAreas)
                    && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino)) cuantas = camino.GetCornersNonAlloc(esquinas);
            }
            // La esquina ya pasada no vuelve a contar. El que frena justo en ella llega hasta 15 cm: doblando a 40 se quedaba contra el marco de una
            // puerta. Si asi no avanza, prueba un rato de la otra manera.
            float llego = Persona && trabado % 3f < 1.5f ? 0.15f : 0.4f;
            for (int i = Persona ? esquina : 1; i < cuantas; i++)
            {
                Vector3 d = Plano(esquinas[i] - pos);
                if (d.sqrMagnitude > llego * llego) { esquina = i; hastaLaEsquina = d.magnitude; return d.normalized; }
            }
            hastaLaEsquina = Plano(meta - pos).magnitude;
            return Plano(meta - pos).normalized;
        }
    }
}
