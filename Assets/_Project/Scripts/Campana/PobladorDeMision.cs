using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Core;
using SP.Vfx;
using SP.Vida.Fauna;
using SP.Vida.Gente;

namespace SP.Campana
{
    // Que vive en cada paisaje. Datos: agregar un paisaje es agregar una fila. Fauna del lugar que huye o ignora, y solo gente adulta.
    public sealed class PoblacionDePaisaje
    {
        public string[] Familias = System.Array.Empty<string>();   // de civiles
        public string[] Animales = System.Array.Empty<string>();
        public AmbienteVfx DeDia, DeNoche;
        public int Gente, Fauna, Columnas;                         // columnas de humo a lo lejos

        public static PoblacionDePaisaje De(Paisaje p)
        {
            switch (p)
            {
                case Paisaje.Selva: return new PoblacionDePaisaje { Familias = new[] { "campo" }, Gente = 10, Fauna = 8, Columnas = 1, DeDia = AmbienteVfx.Hojas, DeNoche = AmbienteVfx.Luciernagas,
                    Animales = new[] { "bovidos-04", "corral-02", "simios-05", "cerdos-02" } };
                // En la turba no hay pueblo cerca: ovejas, liebres y caranchos.
                case Paisaje.Turba: return new PoblacionDePaisaje { Fauna = 10, Columnas = 1, DeDia = AmbienteVfx.NieblaBaja, DeNoche = AmbienteVfx.NieblaBaja,
                    Animales = new[] { "caprinos-04", "caprinos-04", "liebres-01", "rapaces-06" } };
                case Paisaje.Desierto: return new PoblacionDePaisaje { Familias = new[] { "campo", "obreros" }, Gente = 8, Fauna = 8, Columnas = 2, DeDia = AmbienteVfx.PolvoEnSuspension, DeNoche = AmbienteVfx.PolvoEnSuspension,
                    Animales = new[] { "camelidos-01", "caprinos-06", "caprinos-06", "roedores-06" } };
                case Paisaje.Ciudad: return new PoblacionDePaisaje { Familias = new[] { "calle", "comerciantes", "oficina", "ancianos" }, Gente = 14, Fauna = 6, Columnas = 2, DeDia = AmbienteVfx.Ceniza, DeNoche = AmbienteVfx.Ceniza,
                    Animales = new[] { "gatos-01", "pajaros-02", "corvidos-02" } };
                default: return new PoblacionDePaisaje { Familias = new[] { "campo", "ancianos", "comerciantes" }, Gente = 12, Fauna = 8, Columnas = 1, DeDia = AmbienteVfx.Polen, DeNoche = AmbienteVfx.Luciernagas,
                    Animales = new[] { "equidos-04", "caprinos-05", "corral-02", "corvidos-01" } };
            }
        }

        // Los vecinos que pueden aparecer en este paisaje: es la lista que usa el poblador y la que revisan las pruebas.
        public List<FichaCivil> Vecinos(IEnumerable<FichaCivil> todos)
        {
            var l = new List<FichaCivil>();
            foreach (var f in todos) if (EsAdulto(f) && System.Array.IndexOf(Familias, f.Familia) >= 0) l.Add(f);
            return l;
        }

        public static bool EsAdulto(FichaCivil f) => f.Edad != "nino" && f.Edad != "adolescente";
    }

    // Puebla el mapa de la mision con lo que ya existe (civiles, fauna y efectos). Es escenografia: no cuenta para ningun objetivo.
    // La gente espera detras de la base propia, del lado opuesto al frente; la fauna, a los costados.
    public sealed class PobladorDeMision : MonoBehaviour
    {
        public const float DistanciaMinima = 9f, RadioDeActividad = 70f;
        const float CadaRevision = 0.5f, CadaHumo = 0.3f;

        MisionDeActo mision;
        LugaresDeMapa lugares;
        PoblacionDePaisaje receta;
        readonly List<CivilVida> gente = new List<CivilVida>();
        readonly List<AnimalVida> fauna = new List<AnimalVida>();
        readonly List<Vector3> humos = new List<Vector3>();
        float revisar, humear;
        int ambiente;

        public IReadOnlyList<CivilVida> Gente => gente;
        public IReadOnlyList<AnimalVida> Fauna => fauna;

        public void Configurar(MisionDeActo m, LugaresDeMapa l) { mision = m; lugares = l; receta = PoblacionDePaisaje.De(m.Paisaje); }

        System.Collections.IEnumerator Start()
        {
            yield return null; yield return null;   // la escuadra ya esta parada
            var azar = new System.Random(mision.Numero * 7919 + 17);
            // En co-op los seres los crea y los mueve el anfitrion; el humo y el aire son de cada maquina.
            if (SP.Red.Sesion.TengoAutoridad) foreach (var paso in Poblar(azar)) yield return paso;   // de a uno por cuadro: sin tiron al arrancar
            GameLog.Line($"[Campana] {mision.Id}: {gente.Count} vecinos y {fauna.Count} animales");
            Humear(azar);
            Ambientar();
        }

        // Cada paso crea a lo sumo un ser.
        public IEnumerable<object> Poblar(System.Random azar)
        {
            Vector3 casa = lugares.En(Lugar.Base), frente = lugares.En(Lugar.Frente);
            var atras = casa - frente; atras.y = 0f; atras = atras.sqrMagnitude > 1f ? atras.normalized : Vector3.back;
            foreach (var _ in SumarGente(azar, casa, atras)) yield return null;
            foreach (var _ in SumarFauna(azar, casa, frente)) yield return null;
        }

        IEnumerable<object> SumarGente(System.Random azar, Vector3 casa, Vector3 atras)
        {
            if (receta.Gente == 0) yield break;
            var fabrica = new FabricaCiviles();
            var fichas = receta.Vecinos(fabrica.Catalogo.Todos);
            if (fichas.Count == 0) yield break;
            RefugiosCiviles.Puntos.Clear();
            int salto = azar.Next(fichas.Count);
            for (int i = 0; i < receta.Gente * 6 && gente.Count < receta.Gente; i++)
            {
                var hacia = Quaternion.Euler(0f, Entre(azar, -100f, 100f), 0f) * atras;
                if (!EnSuelo(casa + hacia * Entre(azar, DistanciaMinima, 20f), casa, out var p)) continue;
                if (gente.Exists(g => (g.transform.position - p).sqrMagnitude < 1.8f * 1.8f)) continue;
                var go = fabrica.Crear(fichas[(salto + gente.Count * 7) % fichas.Count].Id, p, Quaternion.Euler(0f, azar.Next(360), 0f), transform);
                var civil = go.GetComponent<CivilVida>();
                if (EnSuelo(p + Quaternion.Euler(0f, azar.Next(360), 0f) * Vector3.forward * 5f, casa, out var otro)) civil.Ruta = new[] { otro };
                gente.Add(civil);
                if (gente.Count % 5 == 1) RefugiosCiviles.Puntos.Add(p);
                yield return null;
            }
        }

        IEnumerable<object> SumarFauna(System.Random azar, Vector3 casa, Vector3 frente)
        {
            var fabrica = new FabricaAnimales();
            var medio = (casa + frente) * 0.5f;
            var costado = Vector3.Cross(Vector3.up, (frente - casa).normalized);
            for (int i = 0; i < receta.Fauna * 6 && fauna.Count < receta.Fauna; i++)
            {
                float lado = fauna.Count % 2 == 0 ? 1f : -1f;
                var p = Vector3.Lerp(casa, medio, Entre(azar, 0.1f, 1f)) + costado * lado * Entre(azar, 14f, 32f);
                if (!EnSuelo(p, casa, out var suelo)) continue;
                var go = fabrica.Crear(receta.Animales[fauna.Count % receta.Animales.Length], suelo, Quaternion.Euler(0f, azar.Next(360), 0f), transform);
                if (go == null) yield break;
                fauna.Add(go.GetComponent<AnimalVida>());
                yield return null;
            }
        }

        // En la malla, a nivel y sin pisar el lugar donde aparece la escuadra.
        static bool EnSuelo(Vector3 p, Vector3 casa, out Vector3 suelo)
        {
            suelo = p;
            if (!NavMesh.SamplePosition(p, out var hit, 4f, NavMesh.AllAreas)) return false;
            suelo = hit.position;
            return Mathf.Abs(hit.position.y - casa.y) < 6f && (hit.position - casa).sqrMagnitude > (DistanciaMinima - 2f) * (DistanciaMinima - 2f);
        }

        void Humear(System.Random azar)
        {
            Vector3 casa = lugares.En(Lugar.Base), frente = lugares.En(Lugar.Frente);
            var costado = Vector3.Cross(Vector3.up, (frente - casa).normalized);
            for (int i = 0; i < receta.Columnas; i++)
                humos.Add(Vector3.Lerp(casa, frente, 0.45f + 0.25f * i) + costado * (i % 2 == 0 ? 1f : -1f) * Entre(azar, 20f, 30f));
        }

        void Ambientar()
        {
            var cam = CamaraPrincipal.Actual;
            // Con lluvia, polvo, humo o ventisca ya cae lo del clima.
            if (cam == null || mision.Clima != ClimaDeMision.Despejado && mision.Clima != ClimaDeMision.Niebla && mision.Clima != ClimaDeMision.Noche) return;
            ambiente = SP.Vfx.Vfx.Ambiente(mision.Clima == ClimaDeMision.Noche ? receta.DeNoche : receta.DeDia, Vector3.zero, new Vector3(28f, 8f, 28f), cam.transform);
        }

        static float Entre(System.Random azar, float a, float b) => Mathf.Lerp(a, b, (float)azar.NextDouble());

        void Update()
        {
            if (humos.Count > 0 && Time.time >= humear)
            {
                humear = Time.time + CadaHumo;
                foreach (var p in humos) SP.Vfx.Vfx.Humareda(p, false);
            }
            if (Time.time < revisar) return;
            revisar = Time.time + CadaRevision;
            var cam = CamaraPrincipal.Actual;
            if (cam == null) return;
            var ojo = cam.transform.position;
            foreach (var g in gente) Dormir(g, ojo);
            foreach (var a in fauna) Dormir(a, ojo);
        }

        // Lejos de la camara no se simulan ni se dibujan.
        static void Dormir(Component c, Vector3 ojo)
        {
            if (c == null) return;
            bool cerca = (c.transform.position - ojo).sqrMagnitude < RadioDeActividad * RadioDeActividad;
            if (c.gameObject.activeSelf != cerca) c.gameObject.SetActive(cerca);
        }

        void OnDestroy()
        {
            if (ambiente != 0) SP.Vfx.Vfx.Quitar(ambiente);
            RefugiosCiviles.Puntos.Clear();
        }
    }
}
