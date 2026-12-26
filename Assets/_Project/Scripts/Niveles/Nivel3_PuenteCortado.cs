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
    // desactivar las 3 cargas del puente antes de que vuele y asegurar la otra orilla hasta que llegue la columna.
    // Los enemigos entran por fase en los marcadores M_Aparicion_<zona>_<n> del plano.
    public sealed class Nivel3_PuenteCortado : DirectorDeNivelBase
    {
        public const int Cargas = 3;
        public const float SegundosParaDesactivar = 150f, SegundosPorCarga = 3f;
        public const float SegundosDeColumna = 75f, RadioDeUso = 4.5f, DistanciaSeguraDeAparicion = 25f;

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

        protected override string ClaveDeNivel => "N3";
        protected override int IdDeProgreso => ProgresoDeNiveles.IdNivel3;

        float[] avance = new float[0];
        bool[] desactivada = new bool[0];
        float usoDeBarricada;
        bool barroPuesto, enCargas;
        Oleadas contraataque;
        readonly List<int> zonasDeBarro = new List<int>();
        static MaterialPropertyBlock bloque;

        protected override void DefinirFases()
        {
            CargasDesactivadas = 0; TiempoDeColumna = 0f; PuenteVolado = false; usoDeBarricada = 0f; enCargas = false; contraataque = null;
            int n = cargas != null ? cargas.Length : 0;
            avance = new float[n];
            desactivada = new bool[n];

            var f1 = AgregarFase("avanzar", "AVANZA POR EL CAMINO EMBARRADO CON EL BLINDADO", () => Punto("M_Obj_1"), _ => zonaCamino != null && zonaCamino.HayAliado);
            f1.alEntrar = EntrarEnCamino;

            var f2 = AgregarFase("barricada", "ROMPE LA BARRICADA: EMBISTELA CON EL BLINDADO O MANTEN [E]", () => Punto("M_Obj_2"), TickBarricada);
            f2.alEntrar = EntrarEnBarricada;
            f2.alForzar = RomperBarricada;

            var f3 = AgregarFase("cargas", "TOMA EL PUENTE: DESACTIVA LAS 3 CARGAS CON [E]", PuntoDeCarga, TickCargas);
            f3.alEntrar = EntrarEnPuente;
            f3.alForzar = () => { for (int i = 0; i < avance.Length; i++) Desactivar(i); };
            f3.limite = SegundosParaDesactivar;
            f3.motivoAlAgotar = "EL PUENTE VOLO POR LOS AIRES";

            var f4 = AgregarFase("asegurar", "ASEGURA LA OTRA ORILLA HASTA QUE LLEGUE LA COLUMNA", () => Punto("M_Obj_4"), TickAsegurar);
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
            if (blindado != null && blindado.IsDestroyed) Perder("PERDISTE EL BLINDADO");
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
        void EntrarEnCamino()
        {
            var minas = Serie("M_Mina_");
            for (int i = 0; i < minas.Count; i++) MinaDeZapador.Crear(minas[i].position, -(i + 1));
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
            Accion(cerca, "MANTEN [E] PARA VOLAR LA BARRICADA", usoDeBarricada);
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

        // -------------------------------------------------------------- fase 3: puente
        void EntrarEnPuente()
        {
            enCargas = true;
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
                avance[i] = Progreso(avance[i], dt, cerca && usando);
                if (avance[i] >= SegundosPorCarga) Desactivar(i);
            }
            Accion(cercana >= 0 && !desactivada[cercana], "MANTEN [E] PARA DESACTIVAR LA CARGA", cercana >= 0 ? avance[cercana] : 0f);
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
            AudioDirector.PlayAt(SfxKind.VoladuraPuente, Punto("M_Obj_3"), 1f);
        }

        // -------------------------------------------------------------- fase 4: otra orilla
        void EntrarEnOrilla()
        {
            enCargas = false;
            AvisoUnico.Fijo("nivel_accion", null);
            TiempoDeColumna = 0f;
            EnemigoMortero.Aplicar(AparecerEn("Enemigo_Orilla_Mortero", "M_Mortero_2"));
            contraataque = new Oleadas(new[] { new Oleada(3f, 5, 1.2f, "norte"), new Oleada(22f, 6, 1.2f, "norte") }, CrearDeOleada, 10);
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
            if (zonaFinal != null && zonaFinal.HayAliado) TiempoDeColumna += dt;
            float resta = Mathf.Max(0f, SegundosDeColumna - TiempoDeColumna);
            AvisoUnico.Fijo("nivel_reloj", "LA COLUMNA LLEGA EN " + ProgresoDeNiveles.Formato(Mathf.Ceil(resta)));
            if (resta > 0f || contraataque == null || !contraataque.TodasLanzadas) return false;
            CB25_Bengala.Lanzar(Punto("M_Obj_4") + Vector3.up * 2f);
            Avisar("LLEGO LA COLUMNA: EL PUENTE ES NUESTRO", 4f);
            return true;
        }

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
