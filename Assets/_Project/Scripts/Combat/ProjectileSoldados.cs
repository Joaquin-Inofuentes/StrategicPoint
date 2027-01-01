using UnityEngine;
using SP.Core;
using SP.Presentation;
using SP.Mensajeria;
using static SP.Combat.Projectile;

namespace SP.Combat
{
    // Impacto contra soldados (cuerpo y cabeza), sus efectos, la supresion y el silbido.
    internal sealed class ProjectileSoldados : ProjectileContexto
    {
        internal ProjectileSoldados(Projectile m) : base(m) { }

        // ------------------------------------------------------------------
        // Item 194: silbido de bala cercana
        // ------------------------------------------------------------------

        // A que distancia del oido pasa a ser "cerca". Tres metros es el
        // radio pedido y es coherente con hitRadius (1): mas ancho y
        // silbaria cualquier bala del tiroteo, mas angosto y solo silbarian
        // las que igual te iban a pegar.
        const float WhizzRadius = 3f;

        // Solo para el camino de respaldo por camara (ver abajo): a la
        // velocidad de un proyectil de mano, en 0.12 s ya recorrio varios
        // metros y salio de la esfera. Sirve para que las balas PROPIAS,
        // que nacen justo encima del jugador, no silben al salir.
        const float WhizzFallbackMinAge = 0.12f;

        static readonly System.Collections.Generic.List<SP.Actors.Soldier> bufferSupresion = new System.Collections.Generic.List<SP.Actors.Soldier>();

        internal void SuprimirCercanos()
        {
            if (!Application.isPlaying || Time.time < proximaSupresion || age < 0.05f) return;
            proximaSupresion = Time.time + 0.08f;
            bufferSupresion.Clear();
            SpatialGrid.QueryInRange(transform.position, RadioDeSupresion, bufferSupresion, predicadoSupresion);
            for (int i = 0; i < bufferSupresion.Count; i++)
            {
                var b = bufferSupresion[i].Brain;
                if (b != null) b.RecibirSupresion(2.5f);
            }
        }

        internal void TryPlayNearMissWhizz()
        {
            if (whizzPlayed) return;
            if (!Application.isPlaying) return;

            // COMO SE SABE QUIEN ES EL POSEIDO SIN ACOPLAR ESTO AL INPUT:
            // PlayerBrain no tiene ningun accesor estatico (hay que buscarlo
            // con FindAnyObjectByType, que es exactamente lo prohibido:
            // esto corre por proyectil y por frame). Pero KillFeedbackDirector
            // SI es un singleton estatico y YA tiene el PlayerBrain cableado
            // desde el constructor de escena, porque lo necesita para saber
            // si una baja fue tuya. Son dos derreferencias de campo, cero
            // barridos, y no le agrega ninguna dependencia nueva al
            // proyecto: SP.Combat ya usa 
            var director = KillFeedbackDirector.Instance;
            var possessed = director != null && director.Brain != null ? director.Brain.Current : null;

            Vector3 earPos;
            if (possessed != null)
            {
                // El silbido es de las balas ENEMIGAS. Las propias, y las
                // de tu escuadra, no producen esa sensacion -- y en un
                // tiroteo con cincuenta aliados sonarian todo el tiempo.
                if (possessed.Team == ownerTeam) return;
                earPos = possessed.transform.position;
            }
            else
            {
                // RESPALDO DOCUMENTADO: sin poseido resuelto (Edit mode, o
                // el director todavia sin construir) se usa la camara como
                // aproximacion de "donde esta el jugador". Es honesto:
                // ahi vive el AudioListener, o sea es literalmente el punto
                // desde el que se escucha.
                //
                // Lo que se PIERDE es el filtro por equipo: sin soldado no
                // hay equipo del jugador contra el cual comparar ownerTeam.
                // Por eso este camino exige ademas una edad minima: en FPS
                // la camara esta encima del soldado poseido y sus propias
                // balas nacen dentro de la esfera de 3 m, asi que sin el
                // gate cada disparo tuyo se silbaria a si mismo.
                var cam = SP.Core.CamaraPrincipal.Actual;
                if (cam == null) return;
                if (age < WhizzFallbackMinAge) return;
                earPos = cam.transform.position;
            }

            // sqrMagnitude y no Distance: esto corre por proyectil y por
            // frame, y la raiz cuadrada no aporta nada para comparar.
            if ((transform.position - earPos).sqrMagnitude > WhizzRadius * WhizzRadius) return;

            whizzPlayed = true;
            // Prioridad BAJA a proposito (item 194): es ambientacion, no
            // informacion accionable. Si el pool esta saturado por disparos
            // e impactos, este es el primero que sobra.
            SP.Mensajeria.Suena.En(SfxKind.BulletWhizz, transform.position, 0.4f, 0.2f);
        }

        // Salpicadura de sangre al impactar un soldado: cubitos chicos que
        // se dispersan y caen con gravedad, igual que el resto de los
        // escombros del juego (chispas de blindaje, restos de explosion).
        // Reusa DebrisPool en vez de armar un pool nuevo -- ya hace
        // exactamente esto (spawn con presupuesto fijo, gravedad, un
        // rebote y encogido al expirar), solo que hasta ahora nadie lo
        // llamaba con un color de sangre.
        static readonly Color ColorSangre = new Color(0.5f, 0.02f, 0.02f);

        // #107/#108: el headshot mortal se tiene que NOTAR: chorro de sangre x3 con piezas mas grandes, destello blanco en la cabeza y un golpe
        // seco y agudo (el ImpactoPesado de siempre con el tono subido).
        internal static void EfectoDeHeadshotMortal(Vector3 punto)
        {
            int cantidad = Random.Range(14, 19);
            for (int i = 0; i < cantidad; i++)
            {
                var dir = Random.insideUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.8f + 0.4f;
                DebrisPool.Spawn(punto, dir.normalized * Random.Range(1.5f, 4.5f), ColorSangre, Random.Range(0.05f, 0.09f), Random.Range(1.2f, 2f));
            }
            Dibuja.Choque.Spawn(punto, Color.white, 0.9f, 0.18f);
            SP.Mensajeria.Suena.En(SfxKind.ImpactoPesado, punto, 0.9f, 1f, PerfilEspacial.Disparo, 1.5f);
        }

        static void SpawnSangre(Vector3 punto)
        {
            int cantidad = Random.Range(4, 7);
            for (int i = 0; i < cantidad; i++)
            {
                // Mismo criterio que el empuje de granada de mas abajo:
                // se fuerza una componente vertical positiva para que la
                // salpicadura salte y caiga, en vez de arrastrarse por el
                // piso si Random.insideUnitSphere sale con Y negativo.
                var dir = Random.insideUnitSphere;
                dir.y = Mathf.Abs(dir.y) * 0.7f + 0.3f;
                var velocidad = dir.normalized * Random.Range(1.2f, 3f);
                float size = Random.Range(0.035f, 0.06f);
                DebrisPool.Spawn(punto, velocidad, ColorSangre, size, Random.Range(1f, 1.6f));
            }
        }

        // Muestrea el segmento recorrido con paso <= hitRadius: asi no
        // hay hueco por el que quepa un soldado, sea cual sea la
        // velocidad. Devuelve tambien DONDE se lo alcanzo, para que el
        // efecto de impacto (y el centro de una explosion) caigan en el
        // punto real y no al final del salto del frame.
        internal SP.Actors.Soldier BuscarBlancoEnElTramo(Vector3 desde, Vector3 hasta, ref Vector3 punto)
        {
            float largo = Vector3.Distance(desde, hasta);
            int pasos = Mathf.Max(1, Mathf.CeilToInt(largo / Mathf.Max(0.05f, hitRadius)));
            // Bug #094: contra enemigos la fase amplia mira mas lejos: la cabeza queda ~1 m ARRIBA del pivote del soldado y con
            // hitRadius (1 m) una bala al casco no lo "veia" cerca. El cuerpo sigue decidiendo con su propio collider.
            float rango = ownerTeam == TeamId.Player || BandosIguales ? Mathf.Max(hitRadius, RangoAmpliadoParaCabeza) : hitRadius;
            var previa = desde;
            for (int i = 1; i <= pasos; i++)
            {
                var muestra = Vector3.Lerp(desde, hasta, i / (float)pasos);
                var s = SpatialGrid.FindNearestInRange(muestra, rango, predicadoObjetivo);
                // La grilla es la fase AMPLIA: dice "hay alguien cerca".
                // Quien decide si le dio es la cabeza o el cuerpo.
                if (s != null)
                {
                    var puntoDeTiro = muestra;
                    if (LeDioAlCuerpo(s, previa, muestra, ref puntoDeTiro)) { punto = puntoDeTiro; return s; }
                }
                previa = muestra;
            }
            return null;
        }

        // Cuanto se sigue el rayo mas alla de la muestra que entro al cuerpo para ver si cruza la cabeza (grosor del soldado).
        const float ProfundidadDelCuerpo = 1.0f;

        internal static void AnunciarHeadshot(Vector3 punto, bool mata)
        {
            HeadshotsDelJugador++;
            // Sonido + pulso; el texto va en pantalla bajo la mira (la etiqueta en el mundo era ilegible a distancia).
            // Bug #095: el golpe del headshot salia 2D (PlayUi2D). Ahora suena 3D en el punto del impacto (la posicion no agrega
            // etiqueta ni pulso: texto null y pulso apagado, igual que antes).
            Feedback.Accion(SfxKind.ImpactoPesado, null, punto,
                new Color(1f, 0.25f, 0.2f), aviso: false, pulso: false, volumen: 0.8f);
            SP.UI.HeadshotPopup.Mostrar(mata);
        }

        // Bug #094: se prueba el TRAMO (previa->muestra), no solo la muestra. Primero la cabeza: si el rayo cruza su caja es
        // impacto Y headshot aunque el cuerpo no se toque (el casco sobresale por encima del collider del cuerpo). Despues el
        // cuerpo como siempre, y ahi nunca es headshot: un tiro al pecho no cruza la caja de la cabeza.
        bool LeDioAlCuerpo(SP.Actors.Soldier victima, Vector3 previa, Vector3 muestra, ref Vector3 punto)
        {
            ultimoImpactoFueCabeza = false;
            if (victima == null) return false;
            if (!BandosIguales && victima.Team == TeamId.Enemy && ownerTeam == TeamId.Player)
            {
                var cabeza = HitboxCabeza.De(victima);
                if (cabeza != null)
                {
                    var dir = muestra - previa;
                    var fin = dir.sqrMagnitude > 0.0001f ? muestra + dir.normalized * ProfundidadDelCuerpo : muestra;
                    if (cabeza.Cruza(previa, fin, HitboxCabeza.MargenDeBala, out var pc)) { ultimoImpactoFueCabeza = true; punto = pc; return true; }
                }
            }
            if (LeDioAlCuerpo(victima, muestra)) return true;
            // El tramo entre las dos muestras, no solo la muestra. Las muestras van cada 1 m (hitRadius) y la bala "toca" a 12 cm:
            // un cuerpo de 0,98 m de ancho (el soldado) siempre queda a tiro de alguna, pero uno angosto no. El infectado mide 0,6 m:
            // entre dos muestras le quedaba un hueco de 16 cm y, con el tirador y el blanco quietos, las muestras caian siempre en el
            // mismo lugar (medido en las arenas: un infectado a 2 m, a la vista, y 250 balas seguidas al piso de atras).
            var cuerpo = victima.GetComponent<Collider>();
            if (cuerpo != null && CruzaElCuerpo(cuerpo, previa, muestra, out var cruce)) { punto = cruce; return true; }
            return false;
        }

        // Donde el tramo previa->muestra entra al cuerpo (false si no lo cruza). Publico para las pruebas.
        internal static bool CruzaElCuerpo(Collider cuerpo, Vector3 previa, Vector3 muestra, out Vector3 punto)
        {
            punto = muestra;
            var d = muestra - previa;
            float largo = d.magnitude;
            if (cuerpo == null || !cuerpo.enabled || largo < 0.0001f) return false;
            if (!cuerpo.Raycast(new Ray(previa, d / largo), out var h, largo)) return false;
            punto = h.point;
            return true;
        }

        bool LeDioAlCuerpo(SP.Actors.Soldier victima, Vector3 punto)
        {
            ultimoImpactoFueCabeza = false;
            if (victima == null) return false;
            var cuerpo = victima.GetComponent<Collider>();
            // Sin collider no hay con que afinar: se conserva el
            // comportamiento viejo en vez de volverlo invulnerable.
            if (cuerpo == null) return true;
            var cercano = cuerpo.PuntoMasCercano(punto);
            if ((cercano - punto).sqrMagnitude > RadioDeBala * RadioDeBala) return false;

            // El headshot ya NO se decide aca (Bug #094): lo resuelve la caja de la cabeza contra el tramo, arriba. Este es solo el
            // cuerpo. (Historia: contra el 18% superior de Collider.bounds, cuyo AABB cachea PhysX y queda viejo si el soldado se
            // movio a mano sin paso de fisica, CUALQUIER tiro al pecho salia headshot el 100% de las veces en la suite headless.)
            return true;
        }
    }
}
