using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Player;
using SP.Presentation;
using SP.Tutorial;
using SP.UI;
using SP.Vehicles;

namespace SP.Operacion
{
    // Fase 2 (PUESTOS, WP9a #082/#097): MURALLA DE CONTENCION. Una sola capa transversal (z -170) con dos bunkers en los flancos; solo el ASALTO
    // coloca la carga de cada uno (CargaExplosiva), arde la mecha de 20 s mientras sale el contraataque (4 enemigos la primera carga, 6 y una
    // camioneta la segunda) y el bunker vuela. Con los dos volados el porton blindado se hunde y empieza el Centro de Datos. El orden es libre.
    public partial class OperacionDirector
    {
        public const int TotalDePuestos = 2;
        public const int ContraatacantesPrimera = 4, ContraatacantesSegunda = 6;

        int plantadas;                                       // cargas colocadas hasta ahora (la 1.a manda 4 enemigos, la 2.a manda 6 y una camioneta)
        readonly List<OperacionAuto> camionetasDePuestos = new List<OperacionAuto>();
        public int ContraatacantesActivados { get; private set; }
        public int CamionetasDePuestosCreadas { get; private set; }

        void SuscribirPuestos()
        {
            if (puestos == null) return;
            foreach (var p in puestos)
            {
                if (!Activa(p)) continue;
                p.carga.AlPlantar -= AlPlantarCarga; p.carga.AlPlantar += AlPlantarCarga;
                p.carga.AlExplotar -= AlExplotarCarga; p.carga.AlExplotar += AlExplotarCarga;
                p.carga.Habilitado = true;
            }
        }

        void DesuscribirPuestos()
        {
            if (puestos == null) return;
            foreach (var p in puestos)
            {
                if (p == null || p.carga == null) continue;
                p.carga.AlPlantar -= AlPlantarCarga;
                p.carga.AlExplotar -= AlExplotarCarga;
            }
        }

        int IndiceDeCarga(CargaExplosiva c)
        {
            if (puestos != null) for (int i = 0; i < puestos.Length; i++) if (puestos[i] != null && puestos[i].carga == c) return i;
            return -1;
        }

        // Etapa B del rediseño (Bruneval): UNA sola carga, en el porton blindado. Los bunkers son la defensa y ya no llevan carga:
        // una carga cuenta solo si su objeto sigue activo en la escena.
        static bool Activa(PuestoDeVoladura p) => p != null && p.carga != null && p.carga.gameObject.activeInHierarchy;

        public int CargasRequeridas
        {
            get { int n = 0; if (puestos != null) foreach (var p in puestos) if (Activa(p)) n++; return Mathf.Max(1, n); }
        }

        public int ContarVolados()
        {
            int n = 0;
            if (puestos != null) foreach (var p in puestos) if (p != null && p.carga != null && p.carga.EstaVolada) n++;
            return n;
        }

        // Los 12 guardias de los puestos a cubierto: 5 por bunker + 2 de la trinchera. Los 3 del corredor se atrincheran aparte (no hace falta matarlos).
        public List<Soldier> GuardiasDeLosPuestos()
        {
            var l = new List<Soldier>();
            if (puestos != null) foreach (var p in puestos) if (p != null && p.guardias != null) l.AddRange(p.guardias);
            if (soldadosDeTrinchera != null) l.AddRange(soldadosDeTrinchera);
            l.RemoveAll(s => s == null);
            return l;
        }

        List<Soldier> GuardiasDeLaMuralla()
        {
            var l = GuardiasDeLosPuestos();
            if (soldadosDelCorredor != null) foreach (var s in soldadosDelCorredor) if (s != null) l.Add(s);
            return l;
        }

        // La baliza marca el punto de carga que sigue sin colocar mas cercano a la escuadra.
        void BalizaDelPuesto()
        {
            PuestoDeVoladura mejor = null; float md = float.MaxValue;
            var yo = Poseido();
            var desde = yo != null ? yo.transform.position : transform.position;
            if (puestos != null)
                foreach (var p in puestos)
                {
                    if (!Activa(p) || p.carga.EstaPlantada) continue;
                    float d = Plano(desde, p.carga.transform.position).sqrMagnitude;
                    if (d < md) { md = d; mejor = p; }
                }
            if (mejor == null) { if (baliza != null) { baliza.Quitar(); baliza = null; } return; }
            PonerBaliza(mejor.carga.Titulo, new Color(1f, 0.82f, 0.3f), mejor.carga.transform.position, null, 2.6f);
            if (baliza != null) baliza.OcultarAnillo();   // bug #288: sin el circulo amarillo en el piso
        }

        // ---- 2. puestos ----
        float proximaBaliza;

        void TickPuestos()
        {
            int volados = ContarVolados();
            PuestoActual = volados;
            // Con el contexto cambiante (se coloca, se vuela, la escuadra se mueve) la baliza se refresca cada segundo.
            if (Time.time >= proximaBaliza) { proximaBaliza = Time.time + 1f; BalizaDelPuesto(); }

            float prog = 0f;
            string det = "";
            float menorMecha = float.MaxValue; string ladoMecha = null;
            int req = CargasRequeridas, k = 0;
            for (int i = 0; i < puestos.Length; i++)
            {
                var p = puestos[i];
                var c = p.carga;
                if (!Activa(p)) continue;
                float f = c.EstaVolada ? 1f : c.Situacion == CargaExplosiva.Estado.Ardiendo ? 0.5f + 0.5f * (1f - Mathf.Clamp01(c.MechaRestante / c.segundosDeMecha)) : 0.5f * c.Progreso01;
                prog += f / req;
                det += (k++ > 0 ? " · " : "") + $"Carga del {Capital(c.lado)}: {c.TextoDeEstado}";
                if (c.Situacion == CargaExplosiva.Estado.Ardiendo && c.MechaRestante < menorMecha) { menorMecha = c.MechaRestante; ladoMecha = c.lado; }
            }
            det += " · solo el ASALTO coloca la carga [E]";
            if (hud != null)
            {
                hud.Objetivo(TituloObjetivo(2, "VOLAR EL PORTÓN BLINDADO"), det, prog, new Color(1f, 0.82f, 0.3f));
                if (ladoMecha != null)
                {
                    bool urgente = menorMecha <= CargaExplosiva.SegundosDeAdvertencia;
                    hud.Timer("MECHA · " + ladoMecha, Mathf.Max(0, Mathf.CeilToInt(menorMecha)), urgente ? new Color(1f, 0.3f, 0.2f) : new Color(1f, 0.85f, 0.4f));
                }
                else hud.OcultarTimer();
            }
        }

        // ---- Contraataque mientras arde la mecha ----
        void AlPlantarCarga(CargaExplosiva c)
        {
            int i = IndiceDeCarga(c);
            if (i < 0) return;
            var p = puestos[i];
            int orden = plantadas++;                         // 0 = la primera carga
            // La carga unica del porton despierta a las DOS reservas (una por bunker) y manda una camioneta por el flanco del puesto que la tiene.
            int cantidad = MitadDeLaCantidad(SP.Core.Dificultad.Cantidad(ContraatacantesSegunda));   // C2: segun la dificultad (tope: los de la reserva del bunker)
            foreach (var otro in puestos) if (otro != null) LanzarContraataque(otro, cantidad, c.transform.position);
            LanzarCamionetaDePuesto(p);
            BalizaDelPuesto();
            SesionLog.Evento($"{c.Titulo} colocada (orden {orden + 1}): contraataque de {cantidad} por bunker y una camioneta");
        }

        void LanzarContraataque(PuestoDeVoladura p, int cantidad, Vector3 meta)
        {
            if (p.contraataque == null || p.contraataque.soldados == null) return;
            var elegidos = new List<Soldier>();
            foreach (var s in p.contraataque.soldados)
            {
                if (elegidos.Count >= cantidad) break;
                if (s == null || s.gameObject.activeSelf || s.Health == null || !s.Health.IsAlive) continue;
                elegidos.Add(s);
            }
            var ola = new OleadaDeReserva
            {
                aviso = $"¡CONTRAATAQUE POR LA PUERTA DEL CUARTEL DE RESERVA DEL PUESTO {p.lado}!\nAGUANTA HASTA QUE EXPLOTE LA CARGA",
                soldados = elegidos.ToArray(),
                destino = null,
            };
            // Bug #158 ("aparecieron de la nada, quiero que aparezcan de un lugar logico"): salen del cuartel de reserva pegado al bunker, y su
            // porton se levanta a la vista antes de que salgan.
            StartCoroutine(AbrirPuertaYSalir(p, ola, meta));
            ContraatacantesActivados += elegidos.Count;
            GameLog.Line($"[Operacion] contraataque del puesto {p.lado}: {elegidos.Count} enemigos");
        }

        IEnumerator AbrirPuertaYSalir(PuestoDeVoladura p, OleadaDeReserva ola, Vector3 meta)
        {
            if (p.puerta != null)
            {
                var t = p.puerta;
                var ini = t.position;
                float alto = Mathf.Max(0.5f, t.lossyScale.y);
                AudioDirector.PlayAt(SfxKind.VehicleHit, ini, 0.8f, 0.6f);
                float k = 0f; bool salieron = false;
                while (k < 1f)
                {
                    k += Time.deltaTime / 1.0f;
                    t.position = ini + Vector3.up * (alto * 0.97f) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k));
                    if (!salieron && k >= 0.55f) { salieron = true; Activar(ola, meta); }
                    yield return null;
                }
                t.gameObject.SetActive(false);
                t.position = ini;
                if (!salieron) Activar(ola, meta);
            }
            else Activar(ola, meta);
        }

        void LanzarCamionetaDePuesto(PuestoDeVoladura p)
        {
            if (autoPlantilla == null || p.salidaCamioneta == null || p.paradaCamioneta == null) return;
            var hacia = p.paradaCamioneta.position - p.salidaCamioneta.position; hacia.y = 0f;
            var rot = hacia.sqrMagnitude > 0.01f ? Quaternion.LookRotation(hacia.normalized, Vector3.up) : Quaternion.identity;
            var salida = BuscarLugarParaCamioneta(new Vector3(p.salidaCamioneta.position.x, 0.6f, p.salidaCamioneta.position.z), rot);
            var parada = BuscarLugarParaCamioneta(new Vector3(p.paradaCamioneta.position.x, 0.6f, p.paradaCamioneta.position.z), rot);
            var go = InstanciarCamioneta(salida, rot);
            go.name = "Camioneta_Puesto_" + p.lado + "_" + (++CamionetasDePuestosCreadas);
            var a = go.GetComponent<OperacionAuto>();
            if (a != null) { a.ConfigurarAsalto(parada); camionetasDePuestos.Add(a); }
            AlertQueue.Push("¡UNA CAMIONETA DE ASALTO POR LA ZONA DE APROXIMACION!", AlertPriority.Alta, 3f);
            GameLog.Line($"[Operacion] camioneta de asalto del puesto {p.lado}");
        }

        public int CamionetasDePuestosVivas { get { int n = 0; foreach (var a in camionetasDePuestos) if (a != null && !a.Muerto) n++; return n; } }

        void LimpiarCamionetasDePuestos()
        {
            foreach (var a in camionetasDePuestos) if (a != null && !a.Muerto) Destroy(a.gameObject);
            camionetasDePuestos.Clear();
        }

        // ---- El bunker voló ----
        void AlExplotarCarga(CargaExplosiva c)
        {
            int i = IndiceDeCarga(c);
            if (i < 0) return;
            var p = puestos[i];
            p.volado = true;
            int volados = ContarVolados();
            PuestoActual = volados;
            AlertQueue.Push($"PUESTO {p.lado} VOLADO", AlertPriority.Alta, 2.5f);
            if (hud != null) hud.Aviso($"PUESTO {p.lado} VOLADO", 2.5f);
            SesionLog.Evento($"Puesto {p.lado} volado ({volados}/{CargasRequeridas})");
            if (volados < CargasRequeridas) { SonarObjetivoCumplido(); BalizaDelPuesto(); return; }
            // La carga del porton: la muralla cae (el porton blindado se hunde) y sigue el Centro de Datos.
            if (portonBlindado != null && portonBlindado.activeSelf) StartCoroutine(VoladuraDelPortonBlindado(c.transform.position));
            LimpiarCamionetasDePuestos();
            EntrarFase(FaseOperacion.CentroDeDatos);
            if (hud != null) hud.Aviso("¡LA MURALLA CAYÓ!\nAL CENTRO DE DATOS", 3.4f);
            StartCoroutine(AvisoDiferido("CENTRO DE DATOS\nUN SOLDADO INTERACTUA 30 s · LOS DEMAS DEFIENDEN", 3.6f));
        }

        public const float SegundosDeLaCinematicaDelPorton = 4f;

        // Bug #309: el portón blindado vuela (hojas que se abren y se rompen) con una cinematica de 4 s; el bloqueo invisible y el
        // NavMesh se liberan a los 1,2 s, como antes con Hundir(). Sin arte (escena vieja) cae al hundimiento de siempre.
        IEnumerator VoladuraDelPortonBlindado(Vector3 origenCarga)
        {
            var arte = FindFirstObjectByType<PortonBlindadoAnimado>();
            var cine = arte != null ? CineDeHuida.Abrir(true) : null;
            if (arte == null || cine == null || cine.Camara == null)
            {
                CineDeHuida.Cancelar();
                if (arte != null) arte.Volar();
                yield return Hundir(portonBlindado);
                yield break;
            }
            arte.Volar();
            var c = portonBlindado.transform.position;
            var n = portonBlindado.transform.forward; n.y = 0f; n.Normalize();
            if (Vector3.Dot(origenCarga - c, n) < 0f) n = -n;
            var lado = portonBlindado.transform.right; lado.y = 0f; lado.Normalize();
            var p0 = c + n * 13f + lado * 8f + Vector3.up * 5f;   // de costado y mas alto: el humo de la carga (entre la camara y el porton) no tapa los primeros 0,5 s
            var p1 = p0 - n * 1.5f;
            var mira = c + Vector3.up * 1.5f;
            bool liberado = false;
            float t = 0f;
            while (t < SegundosDeLaCinematicaDelPorton)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / SegundosDeLaCinematicaDelPorton);
                var pos = Vector3.Lerp(p0, p1, k * k * (3f - 2f * k));
                cine.PonerCamara(pos, Quaternion.LookRotation(mira - pos, Vector3.up), 50f);
                cine.Barras(Mathf.Clamp01(t / 0.5f) * Mathf.Clamp01((SegundosDeLaCinematicaDelPorton - t) / 0.4f));
                cine.Subtitulo("¡PORTÓN VOLADO!", Mathf.Clamp01((t - 1f) / 0.4f) * Mathf.Clamp01((3.2f - t) / 0.4f));
                if (!liberado && t >= PortonBlindadoAnimado.SegundosDeApertura)
                {
                    liberado = true;
                    portonBlindado.SetActive(false);
                    NavService.Invalidate();
                    NavMeshViva.Solicitar();
                    Coberturas.Registrar();
                }
                yield return null;
            }
            CineDeHuida.Cancelar();
        }

        IEnumerator AvisoDiferido(string texto, float segundos)
        {
            float t0 = Time.unscaledTime;
            while (Time.unscaledTime - t0 < segundos) yield return null;
            if (hud != null && Fase == FaseOperacion.CentroDeDatos) hud.Aviso(texto, 4f);
        }

        // ---- Saltos de fase y restauracion ----
        void DejarPuestoVolado(PuestoDeVoladura p)
        {
            if (p == null) return;
            p.volado = true;
            if (p.carga != null) p.carga.VolarYa();
            if (p.guardias != null) foreach (var g in p.guardias) if (g != null) g.gameObject.SetActive(false);
            if (p.contraataque != null && p.contraataque.soldados != null) foreach (var g in p.contraataque.soldados) if (g != null) g.gameObject.SetActive(false);
            if (p.puerta != null) p.puerta.gameObject.SetActive(false);
        }

        // Todo lo que queda de la muralla cuando se pasa a un objetivo posterior: porton abajo, trinchera y corredor sin guardias, sin camionetas.
        void ApagarMuralla()
        {
            if (portonBlindado != null) portonBlindado.SetActive(false);
            var arteDelPorton = FindFirstObjectByType<PortonBlindadoAnimado>();
            if (arteDelPorton != null) arteDelPorton.DejarAbierto();
            if (soldadosDeTrinchera != null) foreach (var s in soldadosDeTrinchera) if (s != null) s.gameObject.SetActive(false);
            if (soldadosDelCorredor != null) foreach (var s in soldadosDelCorredor) if (s != null) s.gameObject.SetActive(false);
            LimpiarCamionetasDePuestos();
        }

        // ---- HUD: los pasos de la operacion ----
        public static readonly string[] PasosCortos =
        {
            "INFILTRAR EL CUARTEL", "VOLAR EL PORTÓN BLINDADO", "CENTRO DE DATOS", "EL BLINDADO", "LA CIUDAD", "EXTRACCIÓN",
        };

        // Lista compacta bajo el objetivo: ✓ hechos, ▶ el actual, • pendientes. [V] la pliega a una linea. Se llama cada frame (el HUD no reconstruye si no cambio nada).
        void ActualizarPasos()
        {
            if (hud == null || CinematicaDeOperacion.IntroActiva) return;
            if (Fase == FaseOperacion.Victoria || Fase == FaseOperacion.Derrota) { hud.Pasos(null, 0); return; }
            hud.Pasos(PasosCortos, Indice(Fase));
        }

        // La cinematica inicial termino (o se salto): el cartel de arranque que la cinematica tapaba.
        public void AlTerminarIntro()
        {
            if (Fase == FaseOperacion.Infiltrar) Aviso("OPERACION CUARTEL\nINFILTRATE Y VOLÁ EL PORTÓN NORTE CON LA CARGA");
            ProgramarAutoguardado("fin cinemática de apertura", 0.6f);   // P10 (#120)
        }
    }
}
