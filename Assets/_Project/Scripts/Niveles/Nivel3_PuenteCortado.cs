using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Efectos;
using SP.Enemigos;
using SP.Player;
using SP.Presentation;
using SP.UI;
using SP.Vehicles;

namespace SP.Niveles
{
    // N3 PUENTE CORTADO (plan de coherencia 7.G). Fases: avanzar por el camino embarrado, romper la barricada,
    // tomar el puesto del oficial que cuida el cable del detonador, desactivar las 3 cargas del puente antes de que vuele y asegurar la otra orilla hasta que llegue la columna.
    // Los enemigos entran por fase en los marcadores M_Aparicion_<zona>_<n> del plano.
    public sealed class Nivel3_PuenteCortado : DirectorDeNivelBase
    {
        public const int Cargas = 3;
        public const float SegundosParaDesactivar = 150f, SegundosPorCarga = 3f;
        public const float SegundosDeColumna = 55f, RadioDeUso = 4.5f, DistanciaSeguraDeAparicion = 25f;
        // A01 (puntos 8 y 9): tramo del puesto de mando, y en la otra orilla cada baja adelanta la columna.
        public const float SegundosParaCortarElCable = 3f, SegundosMenosPorBaja = 2f, EsperaEntreOleadasSinEnemigos = 3f;

        // Las asigna el plano.
        public Vehicle blindado;
        public ObstacleMarker barricada;
        public Transform[] cargas;
        public ZonaDeObjetivo zonaCamino;

        // Sustituibles por las comprobaciones (sin jugador ni teclado).
        public Func<Soldier> Jugador = () => PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.Brain != null ? PlayerInputDriver.Activo.Brain.Current : null;
        public Func<bool> Usando = () => KeyBindings.IsPressed(KeyBindings.Interactuar);

        public int CargasDesactivadas { get; private set; }
        public float TiempoDeColumna { get; private set; }
        public bool PuenteVolado { get; private set; }
        public bool CableCortado { get; private set; }
        public Soldier OficialDelPuesto { get; private set; }
        float usoDeCable;

        protected override string ClaveDeNivel => "N3";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel3;

        float[] avance = new float[0];
        bool[] desactivada = new bool[0];
        float usoDeBarricada;
        bool barroPuesto, enCargas, caminoPoblado, avisoDeMinas;
        LineRenderer circulo;
        Oleadas contraataque;
        readonly List<int> zonasDeBarro = new List<int>();
        static MaterialPropertyBlock bloque;

        protected override void DefinirFases()
        {
            CargasDesactivadas = 0; TiempoDeColumna = 0f; PuenteVolado = false; usoDeBarricada = 0f; enCargas = false; contraataque = null; caminoPoblado = false; avisoDeMinas = false;
            if (barricada != null) barricada.SinDemolicion = true;
            CableCortado = false; OficialDelPuesto = null; usoDeCable = 0f; refuerzoDelPuesto = false;
            for (int i = 0; i < 2; i++) { morteros[i] = null; sabotaje[i] = 0f; }
            int n = cargas != null ? cargas.Length : 0;
            avance = new float[n];
            desactivada = new bool[n];

            var f1 = AgregarFase("avanzar", "ESCOLTÁ EL BLINDADO: SI LO PERDÉS, PERDÉS LA MISIÓN", () => Punto("M_Obj_1"), _ => TickCamino());
            f1.alRestaurar = () => { };

            // A01 (punto 9): tramos de combate en los flancos, con los especiales que ya existen.
            FaseDeAsalto("flanco", "LIMPIÁ LA BATERÍA DEL FLANCO ESTE ANTES DE ROMPER LA BARRICADA", new Vector3(24f, 0f, -62f),
                new[] { Especial.Ninguno, Especial.Ninguno, Especial.Zapador, Especial.Ninguno },
                new[] { Especial.Dron, Especial.Ninguno, Especial.Dron, Especial.Ninguno },
                new[] { Especial.Oficial, Especial.Fogonero, Especial.Ninguno, Especial.Ninguno, Especial.Ninguno });

            FaseDeAsalto("camino_oeste", "LIMPIÁ LA GRANJA DEL OESTE: CUBRE EL CAMINO DEL BLINDADO", new Vector3(-24f, 0f, -52f),
                new[] { Especial.Ninguno, Especial.Ninguno, Especial.Fogonero, Especial.Ninguno },
                new[] { Especial.Zapador, Especial.Dron, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Ninguno, Especial.Ninguno, Especial.Oficial, Especial.Ninguno });

            var f2 = AgregarFase("barricada", "ROMPÉ LA BARRICADA: EMBESTILA CON EL BLINDADO O MANTENÉ [E]", () => Punto("M_Obj_2"), TickBarricada);
            f2.alEntrar = EntrarEnBarricada;
            f2.alForzar = RomperBarricada;

            var mando = AgregarFase("puesto", "BAJÁ AL OFICIAL Y CORTÁ EL CABLE DEL DETONADOR CON [E]", PuntoDelPuesto, TickPuesto);
            mando.alEntrar = EntrarEnPuesto;
            mando.alForzar = () =>
            {
                if (Vivo(OficialDelPuesto)) OficialDelPuesto.Health.AplicarDanoDeGuion(OficialDelPuesto.Health.Current);
                CortarCable();
            };

            FaseDeAsalto("deposito", "TOMÁ EL DEPÓSITO DE EXPLOSIVOS DEL ESTE: AHÍ GUARDAN EL DETONADOR DE REPUESTO", new Vector3(26f, 0f, -8f),
                new[] { Especial.Ninguno, Especial.Zapador, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Fogonero, Especial.Ninguno, Especial.Dron, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Ninguno, Especial.Ninguno, Especial.Ninguno, Especial.Oficial });

            var f3 = AgregarFase("cargas", "TOMÁ EL PUENTE: DESACTIVÁ LAS 3 CARGAS CON [E]", PuntoDeCarga, TickCargas);
            f3.alEntrar = EntrarEnPuente;
            f3.alForzar = () => { for (int i = 0; i < avance.Length; i++) Desactivar(i); };
            f3.limite = SegundosParaDesactivar;
            f3.motivoAlAgotar = "EL PUENTE VOLO POR LOS AIRES";

            var baterias = AgregarFase("morteros", "CALLÁ LOS 2 MORTEROS DE LA OTRA ORILLA: BAJÁ AL OPERADOR O USÁ [E]", PuntoDeMortero, TickMorteros);
            baterias.alEntrar = EntrarEnMorteros;
            baterias.alForzar = () => { for (int i = 0; i < 2; i++) Silenciar(i); };

            FaseDeAsalto("casa_oeste", "LIMPIÁ EL PUESTO DEL OESTE: DESDE AHÍ GUÍAN AL TANQUE", new Vector3(-28f, 0f, 62f),
                new[] { Especial.Ninguno, Especial.Ninguno, Especial.Dron, Especial.Ninguno },
                new[] { Especial.Fogonero, Especial.Ninguno, Especial.Zapador, Especial.Ninguno },
                new[] { Especial.Oficial, Especial.Ninguno, Especial.Dron, Especial.Ninguno, Especial.Ninguno });
            FaseDeAsalto("casa_este", "LIMPIÁ EL PUESTO DEL ESTE Y DEJÁ EL CAMINO LIBRE PARA LA COLUMNA", new Vector3(28f, 0f, 76f),
                new[] { Especial.Ninguno, Especial.Dron, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Ninguno, Especial.Fogonero, Especial.Ninguno },
                new[] { Especial.Ninguno, Especial.Zapador, Especial.Dron, Especial.Ninguno, Especial.Oficial });

            FaseDeAsalto("orilla", "BARRÉ LAS TRINCHERAS DEL CENTRO DE LA ORILLA", new Vector3(2f, 0f, 58f),
                new[] { Especial.Ninguno, Especial.Dron, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Zapador, Especial.Ninguno, Especial.Fogonero, Especial.Ninguno },
                new[] { Especial.Mula, Especial.Ninguno, Especial.Ninguno, Especial.Dron, Especial.Ninguno });
            FaseDeAsalto("tanque", "ROMPÉ LA ESCOLTA DEL TANQUE EN EL CAMINO NORTE", new Vector3(0f, 0f, 86f),
                new[] { Especial.Ninguno, Especial.Zapador, Especial.Ninguno, Especial.Ninguno },
                new[] { Especial.Fogonero, Especial.Ninguno, Especial.Dron, Especial.Ninguno },
                new[] { Especial.Oficial, Especial.Mula, Especial.Ninguno, Especial.Ninguno, Especial.Ninguno });

            var f4 = AgregarFase("asegurar", "ASEGURÁ LA OTRA ORILLA HASTA QUE LLEGUE LA COLUMNA", () => Punto("M_Obj_4"), TickAsegurar);
            f4.alEntrar = EntrarEnOrilla;
            f4.alForzar = () => contraataque?.Cancelar();
        }

        public override void Tick(float dt)
        {
            base.Tick(dt);
            if (Terminado)
            {
                if (!Victoria && enCargas && !PuenteVolado && CargasDesactivadas < avance.Length) Volar();
                return;
            }
            PonerBarro();
            if (blindado != null && blindado.IsDestroyed) Perder("PERDISTE EL BLINDADO: SIN ÉL NO SE CRUZA");
        }

        protected override void CompletarPunto(PuntoDeControlDeNivel.Punto punto)
        {
            if (blindado == null) return;
            punto.posicionDelVehiculo = blindado.transform.position;
            punto.rotacionDelVehiculo = blindado.transform.rotation;
        }

        protected override void AlReanudar(PuntoDeControlDeNivel.Punto punto)
        {
            if (blindado != null && punto.posicionDelVehiculo != Vector3.zero)
                blindado.transform.SetPositionAndRotation(punto.posicionDelVehiculo, punto.rotacionDelVehiculo);
            Physics.SyncTransforms();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            foreach (var id in zonasDeBarro) InfluenciaDeCampo.Quitar(id);
            zonasDeBarro.Clear();
            barroPuesto = false;
            AvisoUnico.Fijo("nivel_accion", null);
        }

        // El camino frena (zonas permanentes mientras viva el nivel). Se ponen en el primer Tick, con los efectos ya armados.
        void PonerBarro()
        {
            if (barroPuesto) return;
            barroPuesto = true;
            foreach (var m in Serie("M_Barro_")) zonasDeBarro.Add(InfluenciaDeCampo.Agregar(TipoDeInfluencia.Barro, m.position, 4f, 0f));
            foreach (var m in Serie("M_Charco_")) CB08_Charcos.AgregarSitio(m.position, 1.8f);
        }

        // -------------------------------------------------------------- fase 1: camino
        bool TickCamino()
        {
            // Los enemigos entran cuando se cierra el briefing (o el jugador se adelanta): no se pelea con el cartel encima.
            if (!caminoPoblado && Despertar(-85f)) EntrarEnCamino();
            var j = Jugador != null ? Jugador() : null;
            if (!avisoDeMinas && j != null && j.transform.position.z > -82f)
            {
                avisoDeMinas = true;
                Avisar("MINAS ADELANTE: PASÁ POR EL SENDERO DEL OESTE", 4f);
            }
            if (zonaCamino == null) return false;
            if (blindado == null) return zonaCamino.HayAliado;
            return DistanciaPlana(blindado.transform.position, zonaCamino.transform.position) <= zonaCamino.radio + 4f
                   && (zonaCamino.HayAliado || blindado.Driver != null);
        }

        void EntrarEnCamino()
        {
            caminoPoblado = true;
            var minas = Serie("M_Mina_");
            for (int i = 0; i < minas.Count; i++) MinaDeZapador.Crear(minas[i].position, -1);   // -2 y -3 son codigos de vehiculo enemigo y no danaban a todos
            for (int i = 0; i < 4; i++) Aparecer("Enemigo_Camino_" + (i + 1), "camino", i);
            EnemigoZapador.Aplicar(Aparecer("Enemigo_Camino_Zapador", "camino", 4));
            for (int i = 0; i < 2; i++) EnemigoDron.Aplicar(Aparecer("Enemigo_Camino_Dron_" + (i + 1), "dron", i));
        }

        // -------------------------------------------------------------- fase 2: barricada
        void EntrarEnBarricada()
        {
            usoDeBarricada = 0f;
            for (int i = 0; i < 3; i++) Aparecer("Enemigo_Barricada_" + (i + 1), "barricada", i);
            EnemigoDron.Aplicar(Aparecer("Enemigo_Barricada_Dron", "barricada", 3));
        }

        bool TickBarricada(float dt)
        {
            if (barricada == null || barricada.IsCollapsed) return Despejada();
            var j = Jugador != null ? Jugador() : null;
            if (j == null) return false;
            // Paso lateral: la infanteria puede rodearla.
            if (j.transform.position.z > barricada.transform.position.z + 4f) return Despejada();
            bool cerca = DistanciaPlana(j.transform.position, Punto("M_Obj_2")) <= RadioDeUso;
            usoDeBarricada = Progreso(usoDeBarricada, dt, cerca && Usando != null && Usando());
            Accion(cerca, "MANTENÉ [E] PARA VOLAR LA BARRICADA", usoDeBarricada);
            if (usoDeBarricada < SegundosPorCarga) return false;
            RomperBarricada();
            return Despejada();
        }

        void RomperBarricada()
        {
            if (barricada != null && !barricada.IsCollapsed) barricada.Demoler(barricada.transform.position - Vector3.forward * 2f);
        }

        static bool Despejada()
        {
            AvisoUnico.Fijo("nivel_accion", null);
            return true;
        }

        // -------------------------------------------------------------- puesto de mando (orilla sur)
        // En el flanco oeste, entre la barricada y el rio (hay que desviarse): el cable del detonador y el oficial que lo cuida.
        Vector3 PuntoDelCable() => Punto("M_Obj_3") + DesvioDelPuesto;
        public static readonly Vector3 DesvioDelPuesto = new Vector3(-26f, 0f, -15f);
        bool refuerzoDelPuesto;
        readonly Soldier[] morteros = new Soldier[2];
        readonly float[] sabotaje = new float[2];
        public const float SegundosParaSabotear = 3f;
        public int MorterosSilenciados { get { int n = 0; for (int i = 0; i < morteros.Length; i++) if (!Vivo(morteros[i])) n++; return n; } }
        Vector3 PuntoDelPuesto() => Vivo(OficialDelPuesto) ? OficialDelPuesto.transform.position : PuntoDelCable();

        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive;

        void EntrarEnPuesto()
        {
            var p = PuntoDelCable();
            OficialDelPuesto = CrearEnemigo("Enemigo_Puesto_Oficial", p + new Vector3(0f, 0f, 3f));
            EnemigoOficial.Aplicar(OficialDelPuesto);
            EnemigoFogonero.Aplicar(CrearEnemigo("Enemigo_Puesto_Fogonero", p + new Vector3(-6f, 0f, 1f)));
            CrearEnemigo("Enemigo_Puesto_Guardia_1", p + new Vector3(6f, 0f, 2f));
            CrearEnemigo("Enemigo_Puesto_Guardia_2", p + new Vector3(3f, 0f, 6f));
            EnemigoDron.Aplicar(CrearEnemigo("Enemigo_Puesto_Dron", p + new Vector3(-4f, 0f, 7f)));
        }

        bool TickPuesto(float dt)
        {
            if (CableCortado) return Despejada();
            // Al caer el oficial baja un pelotón desde el puente a recuperar el puesto.
            if (!refuerzoDelPuesto && !Vivo(OficialDelPuesto))
            {
                refuerzoDelPuesto = true;
                for (int i = 0; i < 4; i++) CrearEnemigo("Enemigo_Puesto_Refuerzo_" + (i + 1), Punto("M_Obj_3") + new Vector3(-6f + i * 3f, 0f, -2f), destino: PuntoDelCable());
                Avisar("BAJAN DEL PUENTE A RECUPERAR EL PUESTO", 3f);
            }
            var j = Jugador != null ? Jugador() : null;
            bool cerca = j != null && DistanciaPlana(j.transform.position, PuntoDelCable()) <= RadioDeUso;
            bool usando = cerca && !Vivo(OficialDelPuesto) && Usando != null && Usando();
            if (usando) SP.Operacion.UiDeInteraccion.Marcar();
            usoDeCable = Progreso(usoDeCable, dt, usando);
            Accion(cerca, Vivo(OficialDelPuesto) ? "PRIMERO BAJÁ AL OFICIAL" : "MANTENÉ [E] PARA CORTAR EL CABLE", usoDeCable);
            if (usoDeCable < SegundosParaCortarElCable) return false;
            CortarCable();
            return Despejada();
        }

        void CortarCable()
        {
            if (CableCortado) return;
            CableCortado = true;
            Avisar("CABLE CORTADO: AHORA DESACTIVÁ LAS CARGAS", 3f);
            GameLog.Line("[Nivel] N3: cable del detonador cortado");
        }

        // -------------------------------------------------------------- fase 3: puente
        void EntrarEnPuente()
        {
            enCargas = true;
            Avisar("TANQUE AL NORTE: USÁ EL BLINDADO", 4f);
            EnemigoMortero.Aplicar(AparecerEn("Enemigo_Puente_Mortero", "M_Mortero_1"));
            for (int i = 0; i < 4; i++) Aparecer("Enemigo_Puente_" + (i + 1), "rio", i);
        }

        Vector3 PuntoDeCarga()
        {
            for (int i = 0; i < desactivada.Length; i++)
                if (!desactivada[i] && cargas[i] != null) return cargas[i].position;
            return Punto("M_Obj_3");
        }

        bool TickCargas(float dt)
        {
            var j = Jugador != null ? Jugador() : null;
            bool usando = Usando != null && Usando();
            int cercana = -1;
            for (int i = 0; i < avance.Length; i++)
            {
                if (desactivada[i] || cargas[i] == null) continue;
                bool cerca = j != null && DistanciaPlana(j.transform.position, cargas[i].position) <= RadioDeUso;
                if (cerca) cercana = i;
                if (cerca && usando) SP.Operacion.UiDeInteraccion.Marcar();
                avance[i] = Progreso(avance[i], dt, cerca && usando);
                if (avance[i] >= SegundosPorCarga) Desactivar(i);
            }
            Accion(cercana >= 0 && !desactivada[cercana], "MANTENÉ [E] PARA DESACTIVAR LA CARGA", cercana >= 0 ? avance[cercana] : 0f);
            return CargasDesactivadas >= avance.Length;
        }

        void Desactivar(int i)
        {
            if (desactivada[i]) return;
            desactivada[i] = true;
            CargasDesactivadas++;
            Pintar(cargas[i], new Color(0.2f, 0.9f, 0.35f));
            Avisar($"CARGA DESACTIVADA {CargasDesactivadas}/{avance.Length}", 2.5f);
            GameLog.Line($"[Nivel] N3: carga {i + 1} desactivada ({CargasDesactivadas}/{avance.Length})");
        }

        void Volar()
        {
            PuenteVolado = true;
            AvisoUnico.Fijo("nivel_accion", null);
            for (int i = 0; i < cargas.Length; i++)
            {
                if (cargas[i] == null) continue;
                CB24_Mortero.Impactar(cargas[i].position);
            }
            SP.Mensajeria.Suena.En(SfxKind.VoladuraPuente, Punto("M_Obj_3"), 1f);
        }

        // -------------------------------------------------------------- morteros de la otra orilla (antes de asegurarla)
        void EntrarEnMorteros()
        {
            enCargas = false;
            AvisoUnico.Fijo("nivel_accion", null);
            // Una bateria de dos morteros repartida en los flancos (junto a las casas): hay que cruzar la orilla para callarla.
            for (int i = 0; i < 2; i++)
            {
                sabotaje[i] = 0f;
                morteros[i] = CrearEnemigo("Enemigo_Bateria_" + (i + 1), PosicionesDeLaBateria[i]);
                EnemigoMortero.Aplicar(morteros[i]);
            }
        }

        public static readonly Vector3[] PosicionesDeLaBateria = { new Vector3(-26f, 0f, 63f), new Vector3(26f, 0f, 74f) };

        Vector3 PuntoDeMortero()
        {
            var j = Jugador != null ? Jugador() : null;
            var desde = j != null ? j.transform.position : Punto("M_Obj_3");
            var mejor = Punto("M_Obj_4"); float d = float.MaxValue;
            for (int i = 0; i < 2; i++)
            {
                if (!Vivo(morteros[i])) continue;
                float m = DistanciaPlana(morteros[i].transform.position, desde);
                if (m < d) { d = m; mejor = morteros[i].transform.position; }
            }
            return mejor;
        }

        bool TickMorteros(float dt)
        {
            var j = Jugador != null ? Jugador() : null;
            bool usando = Usando != null && Usando();
            int cercano = -1;
            for (int i = 0; i < 2; i++)
            {
                if (!Vivo(morteros[i])) continue;
                bool cerca = j != null && DistanciaPlana(j.transform.position, morteros[i].transform.position) <= RadioDeUso;
                if (cerca) cercano = i;
                if (cerca && usando) SP.Operacion.UiDeInteraccion.Marcar();
                sabotaje[i] = Progreso(sabotaje[i], dt, cerca && usando);
                if (sabotaje[i] >= SegundosParaSabotear) Silenciar(i);
            }
            Accion(cercano >= 0 && Vivo(morteros[cercano]), "MANTENÉ [E] PARA SABOTEAR EL MORTERO", cercano >= 0 ? sabotaje[cercano] : 0f);
            if (MorterosSilenciados < 2) return false;
            return Despejada();
        }

        void Silenciar(int i)
        {
            var s = morteros[i];
            if (Vivo(s)) s.Health.AplicarDanoDeGuion(s.Health.Current);
            GameLog.Line($"[Nivel] N3: mortero {i + 1} silenciado");
        }

        // -------------------------------------------------------------- fase 4: otra orilla
        void EntrarEnOrilla()
        {
            enCargas = false;
            AvisoUnico.Fijo("nivel_accion", null);
            TiempoDeColumna = 0f;
            DibujarZona();
            contraataque = new Oleadas(new[] { new Oleada(3f, 5, 1.2f, "norte"), new Oleada(16f, 6, 1.2f, "norte"), new Oleada(10f, 3, 1.2f, "norte"), new Oleada(8f, 3, 1.2f, "norte") }, CrearDeOleada, 17)   // 5 + 6 + 3 + 3: el tope es el total, o el ultimo no sale si no muere nadie (00:00 eterno)
            { EsperaSinEnemigos = EsperaEntreOleadasSinEnemigos };
        }

        // El circulo de la zona que hay que sostener.
        void DibujarZona()
        {
            if (!Application.isPlaying || zonaFinal == null) return;
            var go = new GameObject("CirculoDeZona");
            go.transform.SetParent(transform, false);
            circulo = go.AddComponent<LineRenderer>();
            circulo.material = SafeMaterial.CreateLinea(Color.white);
            circulo.widthMultiplier = 0.25f;
            circulo.loop = true;
            circulo.useWorldSpace = true;
            circulo.positionCount = 48;
            for (int i = 0; i < 48; i++)
            {
                float a = i * Mathf.PI * 2f / 48f;
                var p = zonaFinal.transform.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * zonaFinal.radio;
                if (UnityEngine.AI.NavMesh.SamplePosition(p, out var hit, 3f, UnityEngine.AI.NavMesh.AllAreas)) p.y = hit.position.y;
                circulo.SetPosition(i, p + Vector3.up * 0.2f);
            }
        }

        // La segunda oleada la encabezan el Oficial (pide refuerzos) y un Fogonero.
        Soldier CrearDeOleada(Oleada o, int numero)
        {
            bool especial = numero == 5 || numero == 6;
            var s = Aparecer("Enemigo_Contraataque_" + (numero + 1), o.Zona, numero, especial ? (Vector3?)null : Punto("M_Obj_4"));
            if (numero == 5) EnemigoOficial.Aplicar(s);
            else if (numero == 6) EnemigoFogonero.Aplicar(s);
            return s;
        }

        bool TickAsegurar(float dt)
        {
            contraataque?.Tick(dt);
            bool dentro = zonaFinal != null && zonaFinal.HayAliado;
            if (dentro) TiempoDeColumna += dt;
            float resta = ColumnaEn(TiempoDeColumna, contraataque != null ? contraataque.Creados - contraataque.Vivos : 0);
            AvisoUnico.Fijo("nivel_reloj", dentro ? "COLUMNA EN " + ProgresoDeNiveles.Formato(Mathf.Ceil(resta)) + " · CADA BAJA LA APURA"
                                                  : "VOLVÉ A LA ZONA: RELOJ DETENIDO");
            if (circulo != null) circulo.startColor = circulo.endColor = dentro ? new Color(0.35f, 1f, 0.5f) : new Color(1f, 0.35f, 0.25f);
            if (resta > 0f || contraataque == null || !contraataque.TodasLanzadas) return false;
            if (circulo != null) Destroy(circulo.gameObject);
            CB25_Bengala.Lanzar(Punto("M_Obj_4") + Vector3.up * 2f);
            Avisar("LLEGO LA COLUMNA: EL PUENTE ES NUESTRO", 4f);
            return true;
        }

        // Segundos que faltan: el tiempo sostenido en la zona mas lo que adelantan las bajas del contraataque.
        public static float ColumnaEn(float sostenido, int bajas) => Mathf.Max(0f, SegundosDeColumna - sostenido - bajas * SegundosMenosPorBaja);

        // -------------------------------------------------------------- ayudas
        // Sin destino se queda defendiendo su puesto (los enemigos del kit traen su propia conducta).
        Soldier Aparecer(string nombre, string zona, int indice, Vector3? destino = null)
        {
            var puestos = Serie("M_Aparicion_" + zona + "_");
            if (puestos.Count == 0) return null;
            var m = Seguro(puestos, indice % puestos.Count);
            return CrearEnemigo(nombre, m.position, m.eulerAngles.y, destino: destino);
        }

        Soldier AparecerEn(string nombre, string marcador)
        {
            var m = Marcador(marcador);
            return m != null ? CrearEnemigo(nombre, m.position, m.eulerAngles.y) : null;
        }

        // Nadie aparece encima del jugador y a la vista: si el puesto que toca esta asi, se usa el mas lejano.
        Transform Seguro(List<Transform> puestos, int i)
        {
            var j = Jugador != null ? Jugador() : null;
            if (j == null || !Expuesto(puestos[i].position, j.transform.position)) return puestos[i];
            var mejor = puestos[i];
            float lejos = DistanciaPlana(mejor.position, j.transform.position);
            foreach (var p in puestos)
            {
                float d = DistanciaPlana(p.position, j.transform.position);
                if (d > lejos) { lejos = d; mejor = p; }
            }
            return mejor;
        }

        public static bool Expuesto(Vector3 aparicion, Vector3 jugador)
            => DistanciaPlana(aparicion, jugador) < DistanciaSeguraDeAparicion
               && !Physics.Linecast(jugador + Vector3.up * 0.7f, new Vector3(aparicion.x, 1.5f, aparicion.z), ~0, QueryTriggerInteraction.Ignore);

        // Marcadores numerados desde 1 (M_Mina_1, M_Mina_2, ...).
        public List<Transform> Serie(string prefijo)
        {
            var lista = new List<Transform>();
            for (int i = 1; ; i++)
            {
                var m = Marcador(prefijo + i);
                if (m == null) return lista;
                lista.Add(m);
            }
        }

        Vector3 Punto(string marcador)
        {
            var m = Marcador(marcador);
            return m != null ? m.position : transform.position;
        }

        static float DistanciaPlana(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

        // Soltar [E] un momento no borra lo avanzado: retrocede de a poco.
        static float Progreso(float actual, float dt, bool usando) => usando ? actual + dt : Mathf.Max(0f, actual - dt * 0.5f);

        void Accion(bool visible, string texto, float avanzado)
        {
            AccionEnPantalla = visible;
            if (visible) SP.Operacion.UiDeInteraccion.MarcarObjetivo();
            AvisoUnico.Fijo("nivel_accion", visible ? texto + (avanzado > 0f ? $" {Mathf.Min(100, Mathf.RoundToInt(avanzado / SegundosPorCarga * 100f))}%" : "") : null);
        }

        static void Pintar(Transform t, Color c)
        {
            var r = t != null ? t.GetComponentInChildren<Renderer>() : null;
            if (r == null) return;
            if (bloque == null) bloque = new MaterialPropertyBlock();
            r.GetPropertyBlock(bloque);
            bloque.SetColor("_BaseColor", c);
            r.SetPropertyBlock(bloque);
        }
    }
}
