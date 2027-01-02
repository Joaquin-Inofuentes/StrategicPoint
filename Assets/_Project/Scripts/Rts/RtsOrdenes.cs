using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Ai;
using SP.Combat;
using SP.Player;
using SP.Vehicles;

namespace SP.Rts
{
    // Ordenes, obreros, produccion y torretas.
    public partial class RtsDirector
    {
        const float SegundosDeRestos = 6f, AlcanceDeObra = 1.9f;

        // ------------------------------------------------------------ ordenes
        public void Detener(RtsUnidad u)
        {
            if (EsCopia) { PedirDeUnidad(C.Detener, u); return; }
            u.Orden = Orden.Quieto; u.Objetivo = null; u.Obra = null; u.Veta = null; u.Destino = u.Posicion;
            if (u.Soldado != null && u.Soldado.Brain != null) { u.Soldado.Brain.Quieto = false; u.Soldado.Brain.CancelOrder(); }
            u.CerebroDeVehiculo?.Stop();
        }

        public void Mantener(RtsUnidad u)
        {
            if (EsCopia) { PedirDeUnidad(C.Mantener, u); return; }
            Detener(u);
            u.Orden = Orden.Mantener;
            if (u.Soldado != null && u.Soldado.Brain != null) u.Soldado.Brain.Quieto = true;
        }

        void Caminar(RtsUnidad u, Vector3 p)
        {
            if (u.CerebroDeVehiculo != null) { u.CerebroDeVehiculo.IssueMoveOrder(p); return; }
            var b = u.Soldado != null ? u.Soldado.Brain : null;
            if (b == null) return;
            if (NavMesh.SamplePosition(p, out var hit, 5f, NavMesh.AllAreas)) p = hit.position;
            b.Quieto = false;
            b.IssueMoveOrder(p);
        }

        public void Ordenar(RtsUnidad u, Orden orden, Vector3 p)
        {
            if (EsCopia) { OrdenarGrupo(new[] { u }, orden, p); return; }
            p.x = Mathf.Clamp(p.x, -RtsMapa.Medio + 1f, RtsMapa.Medio - 1f); p.z = Mathf.Clamp(p.z, -RtsMapa.Medio + 1f, RtsMapa.Medio - 1f); p.y = 0f;
            u.Orden = orden; u.Objetivo = null; u.Obra = null; u.Veta = null;
            u.Origen = u.Posicion; u.Destino = p; u.PatrullasCumplidas = 0; u.RelojDeReorden = 1f;
            Caminar(u, p);
        }

        // Reparte la seleccion en formacion alrededor del punto (la de siempre: OrderService).
        public void OrdenarGrupo(IReadOnlyList<RtsUnidad> grupo, Orden orden, Vector3 p)
        {
            if (grupo.Count == 0) return;
            if (EsCopia) { PedirGrupo(grupo, orden, p); return; }
            bool hayVehiculos = false;
            foreach (var u in grupo) hayVehiculos |= u.Vehiculo != null;
            var puntos = OrderService.FormationPoints(p, Vector3.forward, grupo.Count, FormationKind.Cuadricula, hayVehiculos ? 4f : 1.8f);
            for (int i = 0; i < grupo.Count; i++) Ordenar(grupo[i], orden, puntos[i]);
        }

        public void Atacar(RtsUnidad u, RtsEntidad objetivo)
        {
            if (objetivo == null || objetivo.Bando == u.Bando) return;
            if (EsCopia) { PedirAtaque(u, objetivo); return; }
            Detener(u);
            u.Orden = Orden.Atacar; u.Objetivo = objetivo; u.Destino = objetivo.Posicion; u.RelojDeReorden = 0f;
        }

        public void Recolectar(RtsUnidad u, RtsYacimiento veta)
        {
            if (u.Tipo != TipoDeUnidad.Obrero || veta == null) return;
            if (EsCopia) { PedirRecoleccion(u, veta); return; }
            u.Orden = Orden.Recolectar; u.Veta = veta; u.Obra = null; u.Objetivo = null; u.Reloj = 0f;
            Caminar(u, u.Carga > 0 ? u.Posicion : Junto(veta.Posicion, u.Posicion, 2.2f));
        }

        public void Levantar(RtsUnidad u, RtsEdificio obra)
        {
            if (u.Tipo != TipoDeUnidad.Obrero || obra == null || obra.Bando != u.Bando) return;
            if (EsCopia) { PedirObra(u, obra); return; }
            u.Orden = Orden.Construir; u.Obra = obra; u.Objetivo = null;
            Caminar(u, Junto(obra.Posicion, u.Posicion, obra.Radio + 1f));
        }

        static Vector3 Junto(Vector3 centro, Vector3 desde, float radio)
        {
            var d = desde - centro; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) d = Vector3.back;
            var p = centro + d.normalized * radio; p.y = 0f;
            return p;
        }

        static float Plano(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static bool Ocioso(RtsUnidad u) => u.CerebroDeVehiculo != null ? !u.CerebroDeVehiculo.HasOrder
            : u.Soldado.Brain != null && u.Soldado.Brain.State != AiState.MovingToOrder;

        // ------------------------------------------------------------ unidades
        void TickUnidad(RtsUnidad u, float dt)
        {
            if (Combate != null && Combate.Lleva(u, dt)) return;   // en combate: cobertura y fuego propios
            if (!u.Viva) { Enterrar(u, dt); return; }
            u.RelojDeReorden += dt; u.RelojDeDisparo -= dt;
            switch (u.Orden)
            {
                case Orden.Recolectar: TickRecolectar(u, dt); break;
                case Orden.Construir: TickObra(u, dt); break;
                case Orden.Mover:
                    if (Plano(u.Posicion, u.Destino) < u.Radio + 1f) u.Orden = Orden.Quieto;
                    else if (Ocioso(u) && u.RelojDeReorden > 1.5f) { u.RelojDeReorden = 0f; Caminar(u, u.Destino); }
                    break;
                case Orden.Atacar: TickAtacar(u, dt); break;
                case Orden.AtacarMover:
                case Orden.Patrullar:
                    if (Pelear(u)) break;
                    if (Plano(u.Posicion, u.Destino) < u.Radio + 2f)
                    {
                        if (u.Orden == Orden.AtacarMover) { u.Orden = Orden.Quieto; break; }
                        var vuelta = u.Origen; u.Origen = u.Destino; u.Destino = vuelta; u.PatrullasCumplidas++;
                        u.RelojDeReorden = 0f; Caminar(u, u.Destino);
                    }
                    else if (Ocioso(u) && u.RelojDeReorden > 1.5f) { u.RelojDeReorden = 0f; Caminar(u, u.Destino); }
                    break;
                default:
                    if (Acudir(u)) break;
                    if (u.Tipo != TipoDeUnidad.Obrero) Pelear(u, u.Orden == Orden.Mantener);
                    break;
            }
        }

        // Los soldados enemigos los pelea el cerebro de siempre; vehiculos y edificios, este codigo. True si esta ocupado peleando.
        bool Pelear(RtsUnidad u, bool sinMoverse = false)
        {
            if (u.Tipo == TipoDeUnidad.Obrero) return false;
            var f = u.Ficha;
            var enemigo = UnidadEnemiga(u.Bando, u.Posicion, f.Vision);
            if (enemigo != null && enemigo.Soldado != null)
            {
                if (u.CerebroDeVehiculo != null)
                {
                    if (Plano(u.Posicion, enemigo.Posicion) <= f.Alcance) { u.CerebroDeVehiculo.Stop(); return true; }
                    return false;
                }
                var cerebro = u.Soldado.Brain;
                // Un especialista pelea a su modo: se lo suelta de la marcha en vez de darle la orden de ataque, que lo dejaria peleando como un fusilero.
                var tipo = sinMoverse ? null : SP.Tropa.Tipos.SoldadoDeTipo.De(u.Soldado);
                if (tipo != null)
                {
                    if (cerebro.State == AiState.MovingToOrder && u.RelojDeReorden > 0.5f) { u.RelojDeReorden = 0f; cerebro.CancelOrder(); return true; }
                    // Mientras no hace nada propio pelea como todos, pero sin orden: con ella su conducta quedaba afuera hasta que muriera el blanco.
                    if (!tipo.Conducta.PeleaASuModo && cerebro.GoapAmenaza() == null) cerebro.GoapAtacar(enemigo.Soldado);
                    return true;
                }
                if (cerebro != null && !sinMoverse && (cerebro.State == AiState.MovingToOrder || cerebro.State == AiState.Patrol || cerebro.State == AiState.Idle))
                    cerebro.IssueAttackOrder(enemigo.Soldado);
                return true;
            }
            RtsEntidad duro = enemigo != null && Plano(u.Posicion, enemigo.Posicion) <= f.Alcance ? enemigo : (RtsEntidad)EdificioEnemigo(u.Bando, u.Posicion, f.Alcance);
            if (duro == null) return false;
            if (u.CerebroDeVehiculo != null) u.CerebroDeVehiculo.Stop();
            else if (u.Soldado.Brain != null && u.Soldado.Brain.State == AiState.MovingToOrder) u.Soldado.Brain.CancelOrder();
            Golpear(u, duro);
            u.RelojDeReorden = 1.2f;   // al quedarse sin blanco retoma la marcha enseguida
            return true;
        }

        void TickAtacar(RtsUnidad u, float dt)
        {
            var o = u.Objetivo;
            if (o == null || !o.Viva) { u.Orden = Orden.Quieto; u.Objetivo = null; Detener(u); return; }
            float d = Plano(u.Posicion, o.Posicion) - (o is RtsEdificio ? o.Radio : 0f);
            var soldado = o is RtsUnidad ou ? ou.Soldado : null;
            if (soldado != null && u.Soldado != null && u.Soldado.Brain != null)
            {
                if (u.Soldado.Brain.State != AiState.MovingToAttackOrder && u.Soldado.Brain.State != AiState.Attack && u.RelojDeReorden > 0.5f)
                { u.RelojDeReorden = 0f; u.Soldado.Brain.IssueAttackOrder(soldado); }
                return;
            }
            if (d <= u.Ficha.Alcance * 0.9f)
            {
                if (u.CerebroDeVehiculo != null) u.CerebroDeVehiculo.Stop();
                else if (u.Soldado.Brain != null && u.Soldado.Brain.State == AiState.MovingToOrder) u.Soldado.Brain.CancelOrder();
                if (soldado == null) Golpear(u, o);
            }
            else if (u.RelojDeReorden > 1f) { u.RelojDeReorden = 0f; Caminar(u, Junto(o.Posicion, u.Posicion, o.Radio + u.Ficha.Alcance * 0.6f)); }
        }

        // Dano directo a un edificio o a un vehiculo, con trazadora de adorno (dano 0).
        void Golpear(RtsUnidad u, RtsEntidad o)
        {
            if (u.RelojDeDisparo > 0f || o.Salud == null) return;
            var f = u.Ficha;
            u.RelojDeDisparo = f.Cadencia;
            var b = Bando(u.Bando);
            float dano = f.DanoAEdificios * (o is RtsEdificio && b.Tiene(Mejora.Asedio) ? 1f + RtsCatalogo.BonoDeAsedio : 1f);
            var hacia = o.Posicion - u.Posicion; hacia.y = 0f;
            if (u.Soldado != null && hacia.sqrMagnitude > 0.1f) u.Soldado.transform.rotation = Quaternion.LookRotation(hacia);
            if (o is RtsEdificio) dano *= b.FactorDeDano;   // en las unidades ya va en su FactorDeDano
            int quien = u.Soldado != null ? u.Soldado.Id : -1, cuanto = Mathf.Max(1, Mathf.RoundToInt(dano));
            // Al vehiculo por su propia puerta: por la vida sola llegaba a 0 sin explotar, seguia "vivo" y todos le tiraban para siempre.
            if (o is RtsUnidad blanco && blanco.Vehiculo != null) blanco.Vehiculo.TakeDamage(cuanto, quien);
            else o.Salud.TakeDamage(cuanto, quien);
            if (Pool != null)
            {
                var boca = u.Posicion + Vector3.up * (u.Vehiculo != null ? 1.6f : 0.4f) + hacia.normalized * (u.Radio + 0.4f);
                Anotar(boca, o.Posicion + Vector3.up * 0.6f - hacia.normalized * o.Radio, u.Bando, u.Vehiculo != null && !u.Ficha.Ligero);
                Pool.Spawn(boca, (o.Posicion + Vector3.up - boca).normalized, u.Soldado != null ? u.Soldado.Id : -1, u.Bando, 0);
                if (u.Vehiculo != null && !u.Ficha.Ligero)
                    SP.Efectos.CB24_Mortero.Impactar(o.Posicion + Vector3.up * 0.6f - hacia.normalized * o.Radio);
            }
        }

        RtsUnidad UnidadDe(SP.Actors.Soldier s)
        {
            for (int i = 0; i < Unidades.Count; i++) if (Unidades[i].Soldado == s) return Unidades[i];   // sin lambda: se llama por cada retiro
            return null;
        }

        // Murio de verdad y paso la despedida.
        void RetirarCuerpo(SP.Actors.Soldier s)
        {
            var u = UnidadDe(s);
            if (u != null) Unidades.Remove(u);
            SP.Tropa.FabricaDeSoldados.Retirar(s);
        }

        // Un medico la reanimo dentro de los 10 s.
        void AlLevantar(SP.Actors.Soldier s)
        {
            var u = UnidadDe(s);
            if (u == null) return;
            u.SegundosCaida = 0f;
            Bando(u.Bando).UnidadesPerdidas--;
            Bando(Rival(u.Bando)).Bajas--;
            if (u.Marca != null) u.Marca.SetActive(true);
            Detener(u);
        }

        void Enterrar(RtsUnidad u, float dt)
        {
            if (u.SegundosCaida == 0f)
            {
                Bando(u.Bando).UnidadesPerdidas++;
                Bando(Rival(u.Bando)).Bajas++;
                if (u.Marca != null) u.Marca.SetActive(false);
                if (u.Anillo != null) u.Anillo.SetActive(false);
                foreach (var s in u.Tripulacion) if (s != null) SP.Tropa.FabricaDeSoldados.Retirar(s);   // vuelven a la reserva
                if (u.Vehiculo != null) u.CerebroDeVehiculo?.Stop();
                if (u.Soldado != null) Caidas.Caer(u.Soldado);
            }
            u.SegundosCaida += dt;
            if (u.Soldado != null) return;   // lo lleva CaidasDeTropa
            if (u.SegundosCaida < SegundosDeRestos && u.Raiz != null) return;
            if (u.Vehiculo == null || !SP.Tropa.ReservaDeVehiculos.Devolver(u.Vehiculo))
            {
                if (u.Vehiculo != null) { u.Vehiculo.LiberarMateriales(); Vehicle.Todos.Remove(u.Vehiculo); }
                if (u.Raiz != null) RtsMundo.Quitar(u.Raiz.gameObject);
            }
            Unidades.Remove(u);
        }

        void TickRecolectar(RtsUnidad u, float dt)
        {
            var b = Bando(u.Bando);
            if (u.Carga >= b.Carga || (u.Carga > 0 && (u.Veta == null || u.Veta.Agotado)))
            {
                var deposito = Entrega(u.Bando, u.Posicion);
                if (deposito == null) return;
                if (Plano(u.Posicion, deposito.Posicion) < deposito.Radio + AlcanceDeObra)
                {
                    b.Ingresar(u.TipoDeCarga, u.Carga);
                    u.Carga = 0;
                    if (u.Veta != null && !u.Veta.Agotado) { u.RelojDeReorden = 0f; Caminar(u, Junto(u.Veta.Posicion, u.Posicion, 2.2f)); }
                }
                else if (Ocioso(u) || u.RelojDeReorden > 8f) { u.RelojDeReorden = 0f; Caminar(u, Junto(deposito.Posicion, u.Posicion, deposito.Radio + 0.9f)); }
                return;
            }
            if (u.Veta == null || u.Veta.Agotado)
            {
                u.Veta = VetaCercana(u.Posicion, u.Veta?.Tipo, 30f) ?? VetaCercana(u.Posicion, null);
                if (u.Veta == null) { u.Orden = Orden.Quieto; return; }
            }
            if (Plano(u.Posicion, u.Veta.Posicion) < 3.4f)
            {
                u.Reloj += dt;
                if (u.Reloj < RtsCatalogo.SegundosDeExtraccion) return;
                u.Reloj = 0f;
                int n = Mathf.Min(b.Carga, u.Veta.Cantidad);
                u.Veta.Cantidad -= n;
                u.TipoDeCarga = u.Veta.Tipo;
                u.Carga = n;
                u.RelojDeReorden = 99f;
                if (u.Veta.Agotado && u.Veta.Objeto != null) { u.Veta.Objeto.SetActive(false); Avisar(u.Bando, "Yacimiento agotado"); }
            }
            else if (Ocioso(u) || u.RelojDeReorden > 8f) { u.RelojDeReorden = 0f; Caminar(u, Junto(u.Veta.Posicion, u.Posicion, 2.2f)); }
        }

        void TickObra(RtsUnidad u, float dt)
        {
            var e = u.Obra;
            if (e == null || !e.Viva || (e.Listo && e.Salud.Current >= e.Salud.MaxHealth))
            {
                u.Obra = null; u.Orden = Orden.Quieto;
                Recolectar(u, VetaCercana(u.Posicion, TipoDeRecurso.Chatarra, 40f) ?? VetaCercana(u.Posicion, null));
                return;
            }
            if (Plano(u.Posicion, e.Posicion) > e.Radio + AlcanceDeObra)
            {
                if (Ocioso(u) || u.RelojDeReorden > 8f) { u.RelojDeReorden = 0f; Caminar(u, Junto(e.Posicion, u.Posicion, e.Radio + 1f)); }
                return;
            }
            float parte = dt / e.Ficha.Segundos;
            if (!e.Listo)
            {
                e.Avance = Mathf.Min(1f, e.Avance + parte);
                e.Modelo.localScale = new Vector3(1f, Mathf.Max(0.15f, e.Avance), 1f);
                if (e.Listo) { Avisar(e.Bando, "Obra lista: " + e.Ficha.Nombre); SP.Vfx.VfxModos.ObraLista(e.Posicion, e.Radio); }
            }
            e.Salud.Heal(Mathf.Max(1, Mathf.RoundToInt(e.Salud.MaxHealth * parte * 0.8f)));
            e.VidaVista = e.Salud.Current;
        }

        // ------------------------------------------------------------ edificios
        public bool Entrenar(RtsEdificio e, TipoDeUnidad tipo)
        {
            var f = RtsCatalogo.De(tipo);
            if (e == null || !e.Viva || !e.Listo || f.Productor != e.Tipo || e.Cola.Count >= RtsCatalogo.ColaMaxima) return false;
            if (f.Requiere.HasValue && !TieneEdificio(e.Bando, f.Requiere.Value)) { Avisar(e.Bando, "Requiere " + RtsCatalogo.De(f.Requiere.Value).Nombre); return false; }
            if (CupoUsado(e.Bando) + f.Cupo > CupoTotal(e.Bando)) { Avisar(e.Bando, "Falta cupo: construye viviendas"); return false; }
            if (EsCopia) { PedirEntrenar(e, tipo); return true; }
            if (!Bando(e.Bando).Cobrar(f.Costo)) { Avisar(e.Bando, "No alcanzan los recursos"); return false; }
            e.Cola.Add(new EnCola { Unidad = tipo, Resta = f.Segundos, Total = f.Segundos });
            return true;
        }

        // El comandante lo pregunta en cada reaccion: la pregunta "que edificios tiene este bando" se arma una vez.
        readonly System.Func<TipoDeEdificio, bool>[] tieneDe = new System.Func<TipoDeEdificio, bool>[2];
        System.Func<TipoDeEdificio, bool> TieneDe(TeamId b)
        {
            if (tieneDe[(int)b] == null) { var bando = b; tieneDe[(int)b] = t => TieneEdificio(bando, t); }
            return tieneDe[(int)b];
        }

        public bool Investigar(RtsEdificio e, Mejora m)
        {
            if (e == null || !e.Viva || !e.Listo || e.Tipo != TipoDeEdificio.Arsenal || e.Cola.Count >= RtsCatalogo.ColaMaxima) return false;
            var b = Bando(e.Bando);
            if (!b.PuedeInvestigar(m, TieneDe(e.Bando))) return false;
            if (EsCopia) { PedirInvestigar(e, m); return true; }
            var f = RtsCatalogo.De(m);
            b.Cobrar(f.Costo);
            b.EnCurso.Add(m);
            e.Cola.Add(new EnCola { EsMejora = true, Mejora = m, Resta = f.Segundos, Total = f.Segundos });
            return true;
        }

        public void CancelarUltimo(RtsEdificio e)
        {
            if (e == null || e.Cola.Count == 0) return;
            if (EsCopia) { PedirCancelar(e); return; }
            var c = e.Cola[e.Cola.Count - 1];
            e.Cola.RemoveAt(e.Cola.Count - 1);
            Bando(e.Bando).Devolver(c.EsMejora ? RtsCatalogo.De(c.Mejora).Costo : RtsCatalogo.De(c.Unidad).Costo);
            if (c.EsMejora) Bando(e.Bando).EnCurso.Remove(c.Mejora);
        }

        void TickEdificios(float dt)
        {
            for (int i = Edificios.Count - 1; i >= 0; i--)
            {
                var e = Edificios[i];
                if (!e.Viva) { Derrumbar(e); continue; }
                if (e.Salud.Current < e.VidaVista)
                {
                    e.UltimoGolpe = Tiempo;
                    if (e.Bando == Vista && Tiempo >= proximoAvisoDeAtaque) { proximoAvisoDeAtaque = Tiempo + 12f; Avisar(e.Bando, "¡Atacan tu base!"); }
                }
                e.VidaVista = e.Salud.Current;
                if (!e.Listo) continue;
                if (e.Tipo == TipoDeEdificio.Torreta) TickTorreta(e, dt);
                if (e.Cola.Count == 0) continue;
                var c = e.Cola[0];
                c.Resta -= dt;
                if (c.Resta > 0f) { e.Cola[0] = c; continue; }
                e.Cola.RemoveAt(0);
                if (c.EsMejora)
                {
                    var b = Bando(e.Bando);
                    b.EnCurso.Remove(c.Mejora); b.Hechas.Add(c.Mejora);
                    Avisar(e.Bando, "Mejora lista: " + RtsCatalogo.De(c.Mejora).Nombre);
                }
                else Salir(e, c.Unidad);
            }
        }

        void Salir(RtsEdificio e, TipoDeUnidad tipo)
        {
            var d = e.Reunion - e.Posicion; d.y = 0f;
            var lateral = Vector3.Cross(Vector3.up, d.normalized);
            var u = CrearUnidad(e.Bando, tipo, e.Posicion + d.normalized * (e.Radio + 2f) + lateral * UnityEngine.Random.Range(-1.5f, 1.5f));
            if (u == null) return;
            if (e.Bando == Vista) SP.Mensajeria.Suena.Rts.UnidadLista();
            if (tipo == TipoDeUnidad.Obrero) Recolectar(u, VetaCercana(e.Reunion, TipoDeRecurso.Chatarra, 14f) ?? VetaCercana(u.Posicion, null));
            else Ordenar(u, Orden.AtacarMover, e.Reunion + new Vector3(UnityEngine.Random.Range(-3f, 3f), 0f, UnityEngine.Random.Range(-3f, 3f)));
        }

        void TickTorreta(RtsEdificio e, float dt)
        {
            e.RelojDeDisparo -= dt;
            var o = UnidadEnemiga(e.Bando, e.Posicion, RtsCatalogo.AlcanceDeTorreta);
            if (o == null || e.Cabezal == null) return;
            var d = o.Posicion - e.Cabezal.position;
            e.Cabezal.rotation = Quaternion.LookRotation(new Vector3(d.x, 0f, d.z));
            if (e.RelojDeDisparo > 0f || Pool == null) return;
            e.RelojDeDisparo = RtsCatalogo.CadenciaDeTorreta;
            var boca = e.Cabezal.position + e.Cabezal.forward * 2.1f;
            var hacia = (o.Posicion + Vector3.up * 0.2f - boca).normalized;
            SP.Mensajeria.Suena.Rts.Torreta(boca);
            Anotar(boca, o.Posicion + Vector3.up * 0.2f, e.Bando, false);
            Pool.Spawn(boca, hacia, -1, e.Bando, Mathf.RoundToInt(RtsCatalogo.DanoDeTorreta * (o.Soldado != null ? 1f : 0.6f)));
        }

        void Derrumbar(RtsEdificio e)
        {
            Edificios.Remove(e);
            SP.Vfx.VfxModos.Derrumbe(e.Posicion, e.Radio);
            foreach (var c in e.Cola) if (c.EsMejora) Bando(e.Bando).EnCurso.Remove(c.Mejora);
            Bando(e.Bando).EdificiosPerdidos++;
            Avisar(e.Bando, "Perdido: " + e.Ficha.Nombre);
            if (e.Raiz == null) return;
            if (Application.isPlaying) SP.Efectos.CB24_Mortero.Impactar(e.Posicion + Vector3.up);
            RtsMundo.Quitar(e.Raiz.gameObject);
        }

        // Los pedidos de red van aparte: una lambda que captura parametros pide memoria al entrar al metodo, aunque no haya red.
        void PedirDeUnidad(C que, RtsUnidad u) => Pedir(que, w => Escribir(w, new[] { u }));
        void PedirGrupo(IReadOnlyList<RtsUnidad> grupo, Orden orden, Vector3 p) => Pedir(C.Grupo, w => { Escribir(w, grupo); w.Write((byte)orden); Punto(w, p); });
        void PedirAtaque(RtsUnidad u, RtsEntidad objetivo) => Pedir(C.Atacar, w => { Escribir(w, new[] { u }); w.Write(objetivo is RtsEdificio); w.Write(objetivo is RtsEdificio x ? x.Numero : Numero((RtsUnidad)objetivo)); });
        void PedirRecoleccion(RtsUnidad u, RtsYacimiento veta) => Pedir(C.Recolectar, w => { Escribir(w, new[] { u }); w.Write((byte)Yacimientos.IndexOf(veta)); });
        void PedirObra(RtsUnidad u, RtsEdificio obra) => Pedir(C.Levantar, w => { Escribir(w, new[] { u }); w.Write(obra.Numero); });
        void PedirEntrenar(RtsEdificio e, TipoDeUnidad tipo) => Pedir(C.Entrenar, w => { w.Write(e.Numero); w.Write((byte)tipo); });
        void PedirInvestigar(RtsEdificio e, Mejora m) => Pedir(C.Investigar, w => { w.Write(e.Numero); w.Write((byte)m); });
        static void PedirCancelar(RtsEdificio e) => Pedir(C.Cancelar, w => w.Write(e.Numero));
    }
}
