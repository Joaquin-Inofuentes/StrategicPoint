using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Vehicles;
using SP.Presentation;

namespace SP.Player
{
    // Disposiciones posibles de un lote de destinos. Vive AFUERA de
    // OrderService (que es una clase estatica) para que el driver de input
    // pueda nombrarla directo como FormationKind.Linea sin prefijo.
    public enum FormationKind
    {
        Cuadricula, // anillos concentricos: la disposicion historica, y el default
        Linea,      // una sola fila perpendicular al frente
        Cuna,       // V con la punta adelante
        Columna     // fila india sobre el eje del frente
    }

    // Traduce un punto o un objetivo en una orden real sobre el AiBrain
    // del soldado elegido. No decide combate, solo entrega la orden.
    public static class OrderService
    {
        // El soldado que el jugador esta manejando A MANO ahora mismo, con
        // WASD en primera persona. En RTS vale null: alli el jugador no
        // maneja a nadie con las teclas y ordenarle a tu propio soldado es
        // legitimo (por eso IssueMoveOrder apaga IsPossessedByPlayer).
        //
        // En FPS esa misma linea era el bug reportado ("que jamas se mueva
        // solo el soldado seleccionado actual en FPS"): con la escuadra
        // entera seleccionada -- que es lo que deja [T], o volver de RTS --
        // un click derecho al piso te sacaba el control de tu propio cuerpo
        // y la IA se lo llevaba caminando. Medido en SC_Gameplay: de
        // (2.5, 4.0) a (25.1, 12.7), 24 metros sin tocar una tecla.
        public static Soldier ManejadoAMano;

        // Una sola definicion de "a este no se le ordena", para que ninguna
        // de las entradas de orden pueda olvidarsela.
        public static bool LoManejaElJugador(Soldier s)
        {
            if (s != null && SP.Operacion.MandoTactico.EsOperadorDeRadio(s)) return true;   // WP10 (#101): el de la radio no recibe ordenes
            if (SP.Red.CampanaEnRed.EsDeOtroJugador(s)) return true;   // en red: lo maneja otra persona
            return s != null && ManejadoAMano != null && ReferenceEquals(s, ManejadoAMano);
        }

        // WP10 (#101): el tutorial del mando se entera de que se ordeno atacar a un vehiculo (selection, vehiculo).
        public static event System.Action<IReadOnlyList<Soldier>, Vehicle> AtaqueAVehiculoOrdenado;

        // #117: cuantas veces se rechazo una orden por ser el destinatario el operador de la radio (para los checks) y el ultimo texto.
        public static int RechazosPorOcupado { get; private set; }
        public static string UltimoRechazoPorOcupado { get; private set; } = "";
        static float ultimoAvisoOcupado = -10f;
        public const string TextoOcupadoEnLaRadio = "ESTA OCUPADO EN LA RADIO";

        static void AvisarOcupado(Soldier s)
        {
            RechazosPorOcupado++;
            UltimoRechazoPorOcupado = (NombreCorto(s) + " " + TextoOcupadoEnLaRadio).Trim();
            if (Time.unscaledTime - ultimoAvisoOcupado < 0.6f) return;
            ultimoAvisoOcupado = Time.unscaledTime;
            SP.UI.AlertQueue.Push(UltimoRechazoPorOcupado, SP.UI.AlertPriority.Alta, 2.2f);
            if (s != null) Feedback.Accion(SfxKind.EmptyClick, UltimoRechazoPorOcupado, s.transform.position, Feedback.Warn, aviso: false, pulso: true, volumen: 0.5f);
            PlayRejectSound();
        }

        static List<Soldier> AliveOnly(IEnumerable<Soldier> selection, bool avisar = false)
        {
            var list = new List<Soldier>();
            if (selection == null) return list;
            foreach (var s in selection)
            {
                if (s == null || s.Health == null || !s.Health.IsAlive) continue;
                if (avisar && SP.Operacion.MandoTactico.EsOperadorDeRadio(s)) { AvisarOcupado(s); continue; }
                // Se filtra ACA y no en cada orden para que el conteo del
                // lote sea honesto: si dice "3 soldados" tienen que moverse
                // tres, y las posiciones de la formacion se reparten entre
                // los que de verdad la reciben.
                if (LoManejaElJugador(s)) continue;
                list.Add(s);
            }
            return list;
        }

        public static Soldier FindNearestFreeAlly(Vector3 point, TeamId team, Soldier exclude)
        {
            return ActorRegistry.FindNearest(point, s =>
                s.Health.IsAlive && s.Team == team && s != exclude && s.Role != RoleType.Civilian && !SP.Red.CampanaEnRed.EsDeOtroJugador(s));
        }

        // Del plan del usuario: "Si los aliados los 2 estan en un tanque no
        // funciona lo de T y se rompe con lo del FPS click derecho" -- y
        // tambien "Dar orden de bajarse".
        //
        // Medido: con dos aliados montados y la escuadra entera
        // seleccionada, [T] les dejaba el estado en MovingToOrder MIENTRAS
        // seguian sentados adentro (RoleOf != null). O sea una orden
        // aceptada, con su sonido y su marca en el piso, que no podia
        // cumplirse: el pasajero no camina.
        //
        // La orden de ir a un punto ahora BAJA al pasajero primero. Es lo
        // que espera cualquiera que juegue un RTS -- mandar a alguien a una
        // posicion implica que se baje -- y de paso es la orden de bajarse
        // que pedia el plan, sin inventar una tecla nueva.
        public static void BajarSiVaMontado(Soldier soldier)
        {
            if (soldier == null) return;
            // Filtro barato PRIMERO. Esto corre una vez por soldado y por
            // orden: con la escuadra entera seleccionada serian tantos
            // barridos de escena como soldados, por cada click derecho, y
            // este proyecto ya pago ese precio antes (los proyectiles
            // buscando soldados uno por uno). Vehicle.Mount apaga el
            // AiBrain y Dismount lo vuelve a prender, asi que un cerebro
            // apagado es la señal de "va montado" -- una lectura de campo
            // en vez de recorrer la escena.
            var cerebro = soldier.Brain;
            if (cerebro == null || cerebro.enabled) return;

            SP.Core.WorldSystemsRegistry.EnsurePopulated();
            foreach (var v in SP.Core.WorldSystemsRegistry.Vehicles)
            {
                if (v == null || v.RoleOf(soldier) == null) continue;
                v.Dismount(soldier);
                GameLog.Line($"{soldier.DisplayName} se baja del vehiculo para cumplir la orden");
                return;
            }
        }

        // Item 62: "IR ALLI" ya no acepta cualquier punto. Si hay malla de navegacion cerca del soldado y el punto pedido
        // queda a mas de 3 m de ella (adentro de un muro, fuera del mapa), la orden se rechaza con aviso; si queda cerca
        // se ajusta al punto caminable mas proximo. Sin malla en la escena no se puede validar y se acepta como antes.
        public const float RadioDeAjusteDePunto = 3f;
        public static bool PuntoAlcanzable(Vector3 desde, Vector3 punto, out Vector3 ajustado)
        {
            ajustado = punto;
            if (!UnityEngine.AI.NavMesh.SamplePosition(desde, out _, 4f, UnityEngine.AI.NavMesh.AllAreas)) return true;
            if (!UnityEngine.AI.NavMesh.SamplePosition(punto, out var h, RadioDeAjusteDePunto, UnityEngine.AI.NavMesh.AllAreas)) return false;
            var plano = new Vector3(h.position.x - punto.x, 0f, h.position.z - punto.z);
            if (plano.magnitude > 0.3f) ajustado = new Vector3(h.position.x, punto.y, h.position.z);
            return true;
        }

        // Devuelve true si la orden se dio (false: lo maneja el jugador o el punto es inaccesible); el lote lo usa para no sonar a exito.
        public static bool IssueMoveOrder(Soldier soldier, Vector3 point, bool queued = false)
        {
            // Cierre por si alguna ruta suelta (la lista del roster, un
            // atajo) apunta al soldado que el jugador tiene en las manos.
            if (LoManejaElJugador(soldier)) return false;
            if (!PuntoAlcanzable(soldier.transform.position, point, out var alcanzable))
            {
                SP.UI.AlertQueue.Push("PUNTO INACCESIBLE", SP.UI.AlertPriority.Media, 1.5f);
                return false;
            }
            point = alcanzable;
            BajarSiVaMontado(soldier);
            var brain = soldier.GetComponent<AiBrain>();
            // Una orden explícita manda igual aunque el soldado sea el que
            // estás poseyendo: en RTS no lo estás manejando con WASD, así
            // que "IsPossessedByPlayer" no debería frenar a la IA acá (antes
            // seleccionar tu propio soldado y darle "ir ahí" no hacía nada).
            if (brain != null) brain.IsPossessedByPlayer = false;
            brain?.IssueMoveOrder(point, queued);
            EventBus.Instance.Publish(new MoveOrderIssuedEvent(soldier.Id, point));
            int index = queued && brain != null ? brain.QueuedOrderCount : 0;
            SP.Mensajeria.Dibuja.Marca.Spawn(point, OrderMarkerFx.MoveColor, index);
            return true;
        }

        // El jugador manda a un aliado a TOMAR COBERTURA en un punto de
        // cobertura: camina, se agacha y se queda (ver AiBrain.IssueCoverOrder).
        // Feedback: marcador celeste en el piso, tono + voz de acuse y linea de
        // log; al llegar, AiBrain avisa de nuevo ("EN COBERTURA").
        public static bool IssueCoverOrder(Soldier soldier, Vector3 point, Collider owner)
        {
            if (soldier == null || soldier.Health == null || !soldier.Health.IsAlive) return false;
            if (LoManejaElJugador(soldier)) return false;
            BajarSiVaMontado(soldier);
            var brain = soldier.GetComponent<AiBrain>();
            if (brain == null) return false;
            brain.IsPossessedByPlayer = false;
            brain.IssueCoverOrder(point, owner);
            EventBus.Instance.Publish(new MoveOrderIssuedEvent(soldier.Id, point));
            SP.Mensajeria.Dibuja.Marca.Spawn(point, Feedback.Cover, 0);
            AnnounceBatch(new List<Soldier> { soldier }, $"{soldier.DisplayName} va a cubrirse en {point}");
            SP.Presentation.Feedback.Accion(SfxKind.CoverTake, $"{soldier.DisplayName.ToUpperInvariant()} → COBERTURA",
                point, SP.Presentation.Feedback.Cover, aviso: true, pulso: false, volumen: 0.4f);
            return true;
        }

        // Separacion minima entre destinos de un mismo lote: por debajo de
        // esto los cubos se solapan visiblemente.
        const float FormationSpacing = 1.8f;

        // Sobrecarga historica: todos los llamadores que ya existian
        // pedian la unica disposicion que habia. Delega en Cuadricula
        // pasando FormationSpacing EXPLICITAMENTE (y no el default de la
        // firma nueva, que es 2) para que el resultado siga siendo
        // exactamente el mismo de antes.
        public static Vector3[] FormationPoints(Vector3 center, int count)
        {
            return FormationPoints(center, Vector3.forward, count, FormationKind.Cuadricula, FormationSpacing);
        }

        // Igual que la sobrecarga de 2 argumentos (Cuadricula fija), pero
        // dejando elegir la formacion real -- para la vista previa fantasma
        // en RTS, que necesita mostrar la MISMA formacion que despues emite
        // la orden real.
        public static Vector3[] FormationPoints(Vector3 center, Vector3 forward, int count, FormationKind kind)
        {
            return FormationPoints(center, forward, count, kind, FormationSpacing);
        }

        // Funcion PURA: mismas entradas, mismas salidas, sin tocar escena
        // ni registro ni tiempo. Es la unica via de verificacion objetiva
        // de la geometria de las formaciones sin entrar en Play mode, asi
        // que no puede depender de nada del runtime.
        public static Vector3[] FormationPoints(Vector3 center, Vector3 forward, int count, FormationKind kind, float spacing = 2f)
        {
            if (count <= 0) return new Vector3[0];
            if (spacing <= 0f) spacing = FormationSpacing;

            // El frente lo va a mandar el arrastre del mouse: puede venir
            // sin normalizar, con componente vertical, o directamente en
            // cero si el jugador solo hizo click sin arrastrar. Se aplana
            // al plano XZ y se cae a "norte" cuando no dice nada, porque
            // normalizar un vector cero devuelve cero y toda la formacion
            // colapsaria sobre el centro.
            var fwd = new Vector3(forward.x, 0f, forward.z);
            fwd = fwd.sqrMagnitude < 0.0001f ? Vector3.forward : fwd.normalized;
            // Perpendicular a la derecha del frente: Cross(up, fwd).
            var right = new Vector3(fwd.z, 0f, -fwd.x);

            var points = new Vector3[count];
            switch (kind)
            {
                case FormationKind.Linea:
                    // Todos a la MISMA profundidad, repartidos a los
                    // costados y centrados en el punto pedido: el centro
                    // de la linea cae donde el jugador hizo click, no su
                    // extremo izquierdo.
                    for (int i = 0; i < count; i++)
                        points[i] = center + right * ((i - (count - 1) * 0.5f) * spacing);
                    break;

                case FormationKind.Cuna:
                    // V con la punta adelante: el primero es la punta y
                    // cada uno de los siguientes se abre un escalon hacia
                    // un costado (alternando) y otro hacia atras.
                    points[0] = center;
                    for (int i = 1; i < count; i++)
                    {
                        int rank = (i + 1) / 2;
                        float side = (i % 2 == 1) ? -1f : 1f;
                        points[i] = center + right * (side * rank * spacing) - fwd * (rank * spacing);
                    }
                    break;

                case FormationKind.Columna:
                    // Fila india sobre el eje del frente: el primero
                    // adelante, en el punto pedido, y cada uno detras del
                    // anterior.
                    for (int i = 0; i < count; i++)
                        points[i] = center - fwd * (i * spacing);
                    break;

                default:
                    FillConcentricRings(points, center, spacing);
                    break;
            }
            return points;
        }

        // Disposicion historica (Cuadricula). Antes todos iban exactamente
        // al mismo punto y terminaban superpuestos en una sola coordenada:
        // anillos concentricos alrededor del punto pedido, el primero se
        // queda en el centro y los siguientes se reparten en circulos de
        // radio creciente. El cuerpo es el de siempre, movido tal cual a
        // un helper para no cambiar ni un decimal del default.
        static void FillConcentricRings(Vector3[] points, Vector3 center, float spacing)
        {
            int count = points.Length;
            if (count > 0) points[0] = center;

            int assigned = 1;
            int ring = 1;
            while (assigned < count)
            {
                float radius = ring * spacing;
                // Cuantos caben en este anillo sin violar la separacion
                // minima entre vecinos del propio anillo.
                int capacity = Mathf.Max(1, Mathf.FloorToInt(2f * Mathf.PI * radius / spacing));
                int take = Mathf.Min(capacity, count - assigned);
                for (int i = 0; i < take; i++)
                {
                    float a = (float)i / take * Mathf.PI * 2f;
                    points[assigned + i] = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                }
                assigned += take;
                ring++;
            }
        }

        // Funcion PURA: desviacion estandar (poblacional) de las
        // distancias de cada posicion al centroide del conjunto. Es la
        // medida objetiva de "que tan desparramada esta la escuadra", y el
        // criterio de aceptacion de RegroupSelection: si reagrupar sirve,
        // este numero baja. Se mide en el plano XZ porque la altura no es
        // dispersion tactica (todos caminan sobre el mismo piso) y solo
        // ensuciaria la comparacion.
        public static float SpreadOf(IReadOnlyList<Vector3> positions)
        {
            if (positions == null || positions.Count == 0) return 0f;

            // Acumuladores en double: con cincuenta unidades y coordenadas
            // de mundo grandes, la suma de cuadrados en float pierde
            // precision suficiente como para que dos mediciones parecidas
            // se ordenen al reves, que es justo lo que se quiere comparar.
            double cx = 0.0, cz = 0.0;
            for (int i = 0; i < positions.Count; i++)
            {
                cx += positions[i].x;
                cz += positions[i].z;
            }
            cx /= positions.Count;
            cz /= positions.Count;

            double sum = 0.0, sumSq = 0.0;
            for (int i = 0; i < positions.Count; i++)
            {
                double dx = positions[i].x - cx;
                double dz = positions[i].z - cz;
                double d = System.Math.Sqrt(dx * dx + dz * dz);
                sum += d;
                sumSq += d * d;
            }

            double mean = sum / positions.Count;
            double variance = sumSq / positions.Count - mean * mean;
            // Con todos a la misma distancia del centroide la resta da un
            // negativo minusculo por redondeo y Sqrt devolveria NaN.
            if (variance < 0.0) variance = 0.0;
            return (float)System.Math.Sqrt(variance);
        }

        // Un destino no es valido si cae encima de un obstaculo: el
        // soldado camina hasta el borde y se queda trabado ahi para
        // siempre, sin que nada avise que la orden no se pudo cumplir.
        // Media caja de sondeo alrededor del destino: el cuerpo del soldado
        // mide 0.9 de lado, mas un margen para no dejarlo pegado a la cara.
        const float RadioDeSondeo = 0.55f;
        // El sondeo va de 0.4 a 1.4 de alto: por ENCIMA del piso (que
        // tambien es un collider solido) y dentro del cuerpo de cualquier
        // cosa parada sobre el. A ras del suelo daria "todo bloqueado".
        const float AlturaDeSondeo = 0.9f;
        const float MediaAlturaDeSondeo = 0.5f;
        static readonly Collider[] BufferDestino = new Collider[16];

        // Bug #196 ("quiero que no pase eso de destino bloqueado, que vayan a los alrededores"): si el punto cae sobre un solido, se busca el
        // lugar libre MAS CERCANO (anillos de 1,5 a 12 m, 16 direcciones, sobre la malla de navegacion) y la orden va ahi.
        public static bool TryResolveDestination(Vector3 point, out Vector3 resuelto)
        {
            resuelto = point;
            if (IsValidDestination(point)) return true;
            for (float r = 1.5f; r <= 12f; r += 1.5f)
            {
                for (int k = 0; k < 16; k++)
                {
                    float a = k * Mathf.PI * 2f / 16f;
                    var c = point + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                    if (UnityEngine.AI.NavMesh.SamplePosition(c, out var h, 1.2f, UnityEngine.AI.NavMesh.AllAreas) && IsValidDestination(h.position))
                    { resuelto = h.position; return true; }
                }
            }
            return false;
        }

        public static bool IsValidDestination(Vector3 point)
        {
            // ANTES SOLO MIRABA LOS ObstacleMarker, o sea los cuatro cubos
            // de cobertura, y por distancia a su origen. No sabia nada del
            // Muro, ni de los arboles, ni de las barricadas, ni de los
            // barriles: todos los solidos que de verdad frenan a un
            // soldado quedaban fuera del chequeo, asi que el aviso
            // "DESTINO BLOQUEADO" no saltaba casi nunca y la orden se
            // emitia igual contra una pared.
            //
            // Ahora se pregunta a la fisica con la MISMA definicion de
            // pared que usan el motor, el proyectil y la linea de tiro.
            var centro = new Vector3(point.x, AlturaDeSondeo, point.z);
            var extension = new Vector3(RadioDeSondeo, MediaAlturaDeSondeo, RadioDeSondeo);
            int n = Physics.OverlapBoxNonAlloc(centro, extension, BufferDestino,
                                               Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (SP.Core.NavService.BlocksMovement(BufferDestino[i])) return false;

            return true;
        }

        // OJO: esto corre UNA VEZ POR SOLDADO. Aca NO va PlayOrderSound()
        // (ver el comentario de AnnounceBatch): con la escuadra entera
        // seleccionada serian cincuenta tonos superpuestos. El sonido de
        // la orden de ataque lo pone IssueAttackOrderForSelection.
        public static void IssueAttackOrder(Soldier soldier, Soldier enemy)
        {
            var brain = soldier.GetComponent<AiBrain>();
            // BUG REAL ("ATACAR con Q no hacia nada"): a diferencia de
            // IssueMoveOrder e IssueCoverOrder, esta orden nunca bajaba
            // IsPossessedByPlayer. AiBrain.Tick() se corta en la primera
            // linea si IsPossessedByPlayer es true, asi que cualquier
            // soldado que hubiera sido poseido antes (y por lo que sea
            // siguiera con la bandera en true) aceptaba la orden -- target
            // fijado, estado en MovingToAttackOrder, marcador en el piso,
            // el aviso sonaba -- pero su IA nunca corria un solo tick y el
            // soldado se quedaba quieto para siempre.
            if (brain != null) brain.IsPossessedByPlayer = false;
            brain?.IssueAttackOrder(enemy);
            SP.Mensajeria.Dibuja.Marca.Spawn(enemy.transform.position, OrderMarkerFx.AttackColor);
        }

        // Version de LOTE de la orden de ataque: existia el equivalente
        // suelto en el driver de input (un foreach sobre la seleccion) que
        // no sonaba ni acusaba recibo, asi que atacar era la unica orden
        // sin confirmacion sonora. Recorre la seleccion y suena UNA vez.
        public static void IssueAttackOrderForSelection(IEnumerable<Soldier> selection, Soldier enemy)
        {
            if (selection == null || enemy == null) return;
            var list = AliveOnly(selection, true);
            if (list.Count == 0) return;

            for (int i = 0; i < list.Count; i++) IssueAttackOrder(list[i], enemy);
            DianaDeObjetivo.Mostrar(enemy);   // bug #096: diana sobre el blanco mientras alguien lo ataque

            AnnounceBatch(list, $"Se dio la orden de atacar a {enemy.DisplayName}");
        }

        // Bug #069/#071: ordenar atacar un VEHICULO enemigo (la camioneta no tiene tripulacion: no es un Soldier). Los aliados a pie le
        // disparan y el de ASALTO saca el lanzacohetes (AiBrain.TickAtaqueAVehiculo). Devuelve a cuantos se les dio la orden.
        public static int IssueAttackVehicleOrderForSelection(IEnumerable<Soldier> selection, Vehicle vehiculo)
        {
            if (selection == null || vehiculo == null || !vehiculo.Hostil(TeamId.Player)) return 0;
            var list = AliveOnly(selection, true);
            if (list.Count == 0) return 0;
            int n = 0;
            for (int i = 0; i < list.Count; i++)
            {
                var brain = list[i].GetComponent<AiBrain>();
                if (brain == null) continue;
                brain.IsPossessedByPlayer = false;
                brain.IssueAttackVehicleOrder(vehiculo);
                n++;
            }
            if (n == 0) return 0;
            SP.Mensajeria.Dibuja.Marca.Spawn(vehiculo.transform.position, OrderMarkerFx.AttackColor);
            AnnounceBatch(list, $"Se dio la orden de atacar al vehiculo {vehiculo.name.Replace("(Clone)", "")}");
            AtaqueAVehiculoOrdenado?.Invoke(list, vehiculo);
            return n;
        }

        public static void IssueMoveOrderForSelection(IEnumerable<Soldier> selection, Vector3 point, bool queued = false)
        {
            // Sin frente pedido, el de siempre: Cuadricula es simetrica,
            // asi que la direccion no cambia nada del resultado historico.
            IssueFormationOrderForSelection(selection, point, Vector3.forward, FormationKind.Cuadricula, queued);
        }

        // El frente de la formacion es un parametro real: quien llama pasa
        // el centro y la direccion (por ejemplo, la del arrastre del mouse
        // desde donde se apreto hasta donde se solto) y la formacion sale
        // rotada hacia ahi. Este metodo NO lee input: recibe centro y
        // direccion ya resueltos, para que el cableado de teclas y mouse
        // quede del lado del driver.
        public static void IssueFormationOrderForSelection(IEnumerable<Soldier> selection, Vector3 center, Vector3 forward, FormationKind kind = FormationKind.Cuadricula, bool queued = false)
        {
            var list = AliveOnly(selection, true);
            if (list.Count == 0) return;

            // Se pasa FormationSpacing y no el default de la firma pura:
            // 1.8 es la separacion minima real por debajo de la cual los
            // cubos de este juego se solapan visiblemente.
            var spots = FormationPoints(center, forward, list.Count, kind, FormationSpacing);
            int aceptadas = 0;
            for (int i = 0; i < list.Count; i++) if (IssueMoveOrder(list[i], spots[i], queued)) aceptadas++;
            // Gap de feedback: si NINGUN punto era alcanzable, no suena el tono de exito (ya salio el aviso PUNTO INACCESIBLE): suena el de rechazo.
            if (aceptadas == 0) { PlayRejectSound(); return; }

            AnnounceBatch(list, (list.Count == 1 ? "Se dio la orden de ir a una posicion a 1 soldado" : $"Se dio la orden de ir a una posicion a {list.Count} soldados")
                + $" (centro {center.x:0.0},{center.z:0.0} · {kind}{(queued ? " · encolada" : "")})");
        }

        // Cierre comun de TODA orden de lote: un solo sonido, una linea de
        // log y el destello de los que efectivamente la recibieron.
        static void AnnounceBatch(List<Soldier> list, string logLine)
        {
            // El sonido de orden pertenece al LOTE, no a cada soldado: con
            // uno por soldado, cincuenta seleccionados serian cincuenta
            // tonos superpuestos. Por eso se reproduce aca (que conoce el
            // lote entero) y nunca dentro de IssueMoveOrder /
            // IssueAttackOrder / IssueMountOrder, que corren una vez por
            // soldado.
            PlayOrderSound();
            // Pedido explicito: una voz de acuse militar ("Accepted" /
            // "Positive" / "Yes" / "Ready", elegida al azar por GenericSfx)
            // ademas del tono de confirmacion -- mismo canal 2D y misma
            // granularidad por LOTE que el tono, pero por su propio canal
            // de mezcla (Voice) para que se pueda subir/bajar aparte.
            SP.Mensajeria.Suena.Voz(SfxKind.OrderBark, 0.4f, 0.85f);
            // 221: el lote es exactamente la granularidad correcta para el
            // historial -- una entrada por orden dada, no una por soldado.
            OrderHistory.Record(logLine, list != null ? list.Count : 0);
            SP.Core.SesionLog.Orden(logLine, list);

            // Antes decia siempre lo mismo sin importar si eran uno o
            // diez soldados: si la seleccion no era la esperada, no habia
            // forma de darse cuenta hasta ver a quien realmente se movio.
            GameLog.Line(logLine);

            // Destello del anillo de los que efectivamente recibieron la
            // orden: el sonido unico no dice QUIENES la recibieron, y si
            // la seleccion no era la esperada no habia forma de notarlo.
            EventBus.Instance.Publish(new OrderAcknowledgedEvent(list.ConvertAll(s => s.Id).ToArray()));
        }

        // Confirmacion de orden: canal Ui y 2D.
        //
        // La version anterior hacia AudioSource.PlayClipAtPoint en
        // cam.transform.position, es decir un sonido POSICIONAL puesto
        // exactamente encima del oyente para simular uno plano. Eso es un
        // 2D mal hecho: pagaba atenuacion, panorama y rolloff para que
        // dieran neutro, y quedaba a merced de donde estuviera la camara
        // ese frame (en vista RTS la camara se mueve sola). Una
        // confirmacion de orden no ocurre en ningun lugar del mundo: la
        // emite la interfaz, no la escena. Va por el canal Ui, que ademas
        // le da al jugador un volumen propio, separado del de efectos.
        //
        // Prioridad alta: es acuse de recibo de algo que el jugador acaba
        // de pedir. Si se lo come el limite de voces, el juego parece que
        // ignoro la orden. Ademas el canal Ui tiene reserva propia (6
        // voces), asi que no compite contra el tiroteo.
        static void PlayUi(SfxKind kind, float volume, float priority)
        {
            // La suite headless corre en Edit mode. AudioDirector lo vuelve
            // a chequear; salir antes evita hasta generar el clip.
            if (!Application.isPlaying) return;
            // Si no hay director todavia, PlayUi2D devuelve false en
            // silencio en vez de tirar.
            SP.Mensajeria.Suena.Ui(kind, volume, priority);
        }

        static void PlayOrderSound() => PlayUi(SfxKind.Order, 0.5f, 0.9f);

        // El "no" mecanico va todavia mas arriba que la confirmacion: es la
        // UNICA senal de que la accion se rechazo. Perderla deja al jugador
        // creyendo que el juego no registro el click.
        public static void PlayRejectSound() => PlayUi(SfxKind.EmptyClick, 0.6f, 0.95f);

        // "Que me sigan": normalmente leader es Brain.Current (el soldado
        // poseido). No entra en el patron de a-un-punto-fijo del resto:
        // no hay OrderMarkerFx.Spawn por soldado porque el destino se
        // mueve con el lider, un cubo fijo en el piso mentiria apenas
        // caminara un paso.
        // silencioso: sin cartel ni sonido (el medico que va hacia un herido no "te sigue"; antes el pedido de curacion
        // re-emitia esta orden cada frame y el "X TE SIGUE" sonaba en bucle: bug #039).
        public static void IssueFollowOrder(Soldier soldier, Soldier leader, Vector3 formationOffsetLocal = default, float forzarSegundos = 0f, bool silencioso = false)
        {
            if (LoManejaElJugador(soldier)) return;
            var brain = soldier.GetComponent<AiBrain>();
            if (brain != null) brain.IsPossessedByPlayer = false;
            brain?.IssueFollowOrder(leader, formationOffsetLocal, forzarSegundos);
            if (silencioso) return;
            // Marca sobre el aliado que recibe la orden (el destino se mueve
            // con el lider, asi que no hay marcador fijo en el piso).
            SP.Presentation.Feedback.Accion(SfxKind.FollowCall, $"{soldier.DisplayName.ToUpperInvariant()} TE SIGUE",
                soldier.transform.position, SP.Presentation.Feedback.Ok, aviso: false, pulso: true, volumen: 0.35f);
        }

        // Texto del cartel agrupado: "KES TE SIGUE", "KES Y DOC TE SIGUEN", "KES, DOC Y VEGA TE SIGUEN".
        // "Soldado_3_Doc" -> "DOC" (los soldados del nivel se llaman Soldado_N_Nombre).
        public static string NombreCorto(Soldier s)
        {
            string n = s.DisplayName ?? s.name;
            if (n.StartsWith("Soldado_")) { int i = n.LastIndexOf('_'); if (i >= 0 && i < n.Length - 1) n = n.Substring(i + 1); }
            return n.ToUpperInvariant();
        }

        public static string TextoDeSeguimiento(IList<Soldier> soldados)
        {
            var nombres = new List<string>();
            foreach (var s in soldados) if (s != null) nombres.Add(NombreCorto(s));
            if (nombres.Count == 0) return "";
            if (nombres.Count == 1) return nombres[0] + " TE SIGUE";
            string ultimo = nombres[nombres.Count - 1];
            nombres.RemoveAt(nombres.Count - 1);
            return string.Join(", ", nombres) + " Y " + ultimo + " TE SIGUEN";
        }

        static void AvisoDeSeguimiento(IList<Soldier> soldados)
        {
            if (soldados == null || soldados.Count == 0) return;
            var centro = Vector3.zero; int n = 0;
            foreach (var s in soldados) if (s != null) { centro += s.transform.position; n++; }
            if (n == 0) return;
            centro /= n;
            SP.Presentation.Feedback.Accion(SfxKind.FollowCall, TextoDeSeguimiento(soldados), centro, SP.Presentation.Feedback.Ok,
                aviso: false, pulso: true, volumen: 0.35f);
        }

        // BUG REAL ("los aliados se solapan al seguirme"): esto llamaba a
        // IssueFollowOrder para cada soldado con el MISMO lider y sin
        // ranura -- todos terminaban persiguiendo el mismo punto (el
        // lider) al mismo followStopDistance, o sea el mismo circulo, y
        // se apilaban unos sobre otros. Se le dio una ranura por soldado
        // para separarlos (ronda 13).
        //
        // BUG REAL NUEVO reportado jugando ("los aliados deberian ir a mis
        // lados, visibles, no que desde el inicio vengan detras"): la ranura
        // que se repartia era una cuña con la PUNTA justo detras del lider
        // (x=0, z=-1,1) y el resto todavia mas atras -- en la camara sobre
        // el hombro del jugador el primer aliado quedaba tapado por su
        // propio cuerpo, invisible mientras caminaba. Esta es la formacion
        // que de verdad se usa en partida real: MisionDirector le da esta
        // orden a la escuadra completa apenas arranca la mision (ver su
        // comentario "que me sigan primero"), y tambien el atajo [Y] /
        // el radial "seguir". Ahora es una FILA al costado: el primer par
        // de aliados va EXACTO a la par del lider (misma profundidad), y
        // solo si hay mas de dos (escuadras mas grandes) los siguientes se
        // escalonan hacia atras para no pisar a la fila de adelante --
        // mismo criterio que AiBrain.Tactica.ComenzarSeguirAlJugador (el
        // disparador automatico por distancia) para que las dos vias de
        // "seguime" se vean identicas.
        const float FollowLateral = 1.3f;    // separacion al costado del lider
        const float FollowSpacing = 0.65f;   // ronda 13 (punto 4): cuanto se cae hacia atras cada fila extra. Sigue siendo mas del doble del radio de un soldado (~0,4 m) entre ranuras vecinas

        public static void IssueFollowOrderForSelection(IEnumerable<Soldier> selection, Soldier leader, float forzarSegundos = 0f)
        {
            if (selection == null || leader == null) return;
            var list = new List<Soldier>(selection);
            list.RemoveAll(s => s == null || s == leader);   // un null reventaba en IssueFollowOrder (soldier.GetComponent)
            if (list.Count == 0) return;

            var ranuras = new Vector3[list.Count];
            for (int i = 0; i < list.Count; i++)
            {
                int row = (i / 2) + 1;
                float sign = (i % 2 == 0) ? 1f : -1f;
                ranuras[i] = new Vector3(sign * row * FollowLateral, 0f, -(row - 1) * FollowSpacing);
            }

            // #105: una sola etiqueta para todos ("KES Y DOC TE SIGUEN") en vez de un cartel por aliado, que se superponian.
            for (int i = 0; i < list.Count; i++)
                IssueFollowOrder(list[i], leader, ranuras[i], forzarSegundos, silencioso: true);
            AvisoDeSeguimiento(list);

            SP.Mensajeria.Dibuja.Marca.Spawn(leader.transform.position, OrderMarkerFx.FollowColor);
            AnnounceBatch(list, list.Count == 1 ? "Se dio la orden de seguir a 1 soldado" : $"Se dio la orden de seguir a {list.Count} soldados");
        }

        public static void IssueMountOrder(Soldier soldier, Vehicle vehicle)
        {
            if (soldier == null || vehicle == null || !vehicle.PuedeAbordar(soldier)) return;   // ronda 13 (punto 12)
            var brain = soldier.GetComponent<AiBrain>();
            brain?.IssueMountOrder(vehicle);
            SP.Mensajeria.Dibuja.Marca.Spawn(vehicle.transform.position, OrderMarkerFx.MountColor);
        }

        public static void IssueMountOrderForSelection(IEnumerable<Soldier> selection, Vehicle vehicle)
        {
            if (vehicle == null || vehicle.Bando == TeamId.Enemy) return;   // ronda 13 (punto 12)
            var list = AliveOnly(selection);
            if (list.Count == 0) return;

            for (int i = 0; i < list.Count; i++) IssueMountOrder(list[i], vehicle);

            AnnounceBatch(list, "Se dio la orden de ir al auto");
        }

        // Reagrupa a los seleccionados VIVOS alrededor de su propio
        // centroide. Devuelve los destinos emitidos (array vacio si no
        // quedaba nadie vivo) justamente para poder comparar
        // SpreadOf(posiciones de antes) contra SpreadOf(destinos) sin
        // entrar en Play mode: ese es el criterio de aceptacion medible,
        // la desviacion estandar de las distancias al centroide tiene que
        // bajar.
        public static Vector3[] RegroupSelection(IEnumerable<Soldier> selection, FormationKind kind = FormationKind.Cuadricula)
        {
            if (selection == null) return new Vector3[0];

            // Solo los VIVOS: un caido seguiria pesando en el centroide y
            // arrastraria a toda la escuadra hacia el lugar donde murio.
            var alive = new List<Soldier>();
            foreach (var s in selection)
                if (s != null && s.Health != null && s.Health.IsAlive) alive.Add(s);
            if (alive.Count == 0) return new Vector3[0];

            Vector3 centroid = Vector3.zero;
            Vector3 facing = Vector3.zero;
            for (int i = 0; i < alive.Count; i++)
            {
                centroid += alive[i].transform.position;
                // Frente promedio de la escuadra: para Cuadricula da lo
                // mismo (es simetrica) pero Linea, Cuna y Columna sin un
                // frente sensato saldrian siempre mirando al norte.
                facing += alive[i].transform.forward;
            }
            centroid /= alive.Count;

            var spots = FormationPoints(centroid, facing, alive.Count, kind, FormationSpacing);

            // Asignacion codiciosa: cada punto se lo lleva el soldado vivo
            // libre mas cercano. Sin esto manda el orden de la seleccion y
            // la escuadra se cruza entera para reagruparse. Es O(n^2) UNA
            // vez por orden -- no por soldado ni por frame: con cincuenta
            // son 2500 comparaciones de distancia en el frame de la tecla.
            var taken = new bool[alive.Count];
            for (int j = 0; j < spots.Length; j++)
            {
                int best = -1;
                float bestSqr = float.MaxValue;
                for (int i = 0; i < alive.Count; i++)
                {
                    if (taken[i]) continue;
                    float sqr = (alive[i].transform.position - spots[j]).sqrMagnitude;
                    if (sqr < bestSqr) { bestSqr = sqr; best = i; }
                }
                if (best < 0) continue;
                taken[best] = true;
                IssueMoveOrder(alive[best], spots[j]);
            }

            AnnounceBatch(alive, alive.Count == 1 ? "Se reagrupo a 1 soldado" : $"Se reagrupo a {alive.Count} soldados");
            return spots;
        }

        // Cuanto se aleja cada soldado al retirarse.
        public const float RetreatDistance = 15f;

        // Horizonte de amenaza de la busqueda por grilla. Cubre de sobra
        // el rango de alerta del juego (30) y el de la torreta (40); si no
        // hay nadie adentro se cae al barrido lineal del registro.
        const float RetreatThreatRange = 60f;

        // INTERPRETACION ACOTADA DE "RETIRADA" -- decision de diseno
        // explicita. El proyecto no tiene NINGUN concepto de "punto
        // seguro": no hay datos de cobertura, ni zonas, ni un spawn propio
        // marcado como refugio (ObstacleMarker es un obstaculo que BLOQUEA
        // el paso, no una cobertura detras de la cual parapetarse).
        // Inventar un sistema de coberturas seria diseno nuevo, no esta
        // orden. Asi que "retirarse" se define como lo unico que el mundo
        // actual permite definir sin ambiguedad: cada soldado se aleja en
        // linea recta del enemigo vivo mas cercano, una distancia fija, y
        // el destino se acota a los limites del mapa. El dia que existan
        // coberturas, este metodo es el unico lugar a cambiar.
        //
        // mapHalfExtent: el unico limite de mapa del proyecto vive en
        // CameraRig como campo serializado PRIVADO (mapHalfExtent = 90) y
        // no lo expone ninguna API, asi que se recibe como parametro con
        // ese mismo valor por defecto en vez de espiarlo por reflexion.
        // mapHalfExtent <= 0 (el default) significa "usa el terreno real".
        // Antes el default era 90, un cuadrado centrado en el origen que no
        // se parece al piso de esta escena (58 x 160, centrado en 4.4/57.7):
        // una retirada podia mandar a la escuadra hasta x=-90, sesenta
        // metros fuera del terreno, a caminar sobre el vacio.
        public static void IssueRetreatOrderForSelection(IEnumerable<Soldier> selection, float distance = RetreatDistance, float mapHalfExtent = 0f)
        {
            if (selection == null) return;

            // Tenia su propia copia del filtro de vivos, que se quedaba
            // afuera de cualquier regla nueva: ahora usa la de todos.
            var list = AliveOnly(selection, true);
            if (list.Count == 0) return;

            for (int i = 0; i < list.Count; i++)
            {
                var soldier = list[i];
                var pos = soldier.transform.position;

                // Se reusan las busquedas que YA existen en vez de barrer
                // la escena de nuevo: primero la acotada por grilla (mira
                // solo las celdas vecinas) y, solo si no hay nadie en el
                // horizonte de amenaza, el barrido lineal del registro.
                // Nada de FindObjectsByType por soldado.
                var enemy = ActorRegistry.FindNearestEnemyInRange(pos, soldier.Team, RetreatThreatRange);
                if (enemy == null)
                    enemy = ActorRegistry.FindNearest(pos, e => e.Health != null && e.Health.IsAlive && e.Team != soldier.Team);

                // Sin ningun enemigo vivo no hay de que huir: retroceder
                // "hacia atras del enemigo" no esta definido, asi que se
                // retira de espaldas a su propio frente, que es la unica
                // direccion con sentido disponible.
                Vector3 away = enemy != null ? pos - enemy.transform.position : -soldier.transform.forward;
                away.y = 0f;
                // Exactamente encima del enemigo la resta da cero y
                // normalized devolveria (0,0,0): la orden seria "quedate
                // donde estas", justo lo contrario de retirarse.
                away = away.sqrMagnitude < 0.0001f ? Vector3.forward : away.normalized;

                Vector3 dest = pos + away * distance;
                if (mapHalfExtent > 0f)
                {
                    dest.x = Mathf.Clamp(dest.x, -mapHalfExtent, mapHalfExtent);
                    dest.z = Mathf.Clamp(dest.z, -mapHalfExtent, mapHalfExtent);
                }
                else if (SP.Core.NavService.TryArea(out var limites))
                {
                    dest.x = Mathf.Clamp(dest.x, limites.min.x, limites.max.x);
                    dest.z = Mathf.Clamp(dest.z, limites.min.z, limites.max.z);
                }
                IssueMoveOrder(soldier, dest);
            }

            AnnounceBatch(list, list.Count == 1 ? "Se dio la orden de retirada a 1 soldado" : $"Se dio la orden de retirada a {list.Count} soldados");
        }
    }
}
