using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Presentation;

namespace SP.Player
{
    // Caja de suministros: antes las granadas (3) y la vida no se reponian NUNCA durante la partida.
    // Caminar hasta la caja con el soldado que manejas repone las granadas al maximo y cura el 60 % de
    // su vida. La caja se vuelve a llenar a los 45 s, asi que no se puede abusar de ella.
    public class CajaDeSuministros : MonoBehaviour
    {
        public const float Radio = 2.2f;
        public const float SegundosDeReposicion = 45f;
        public const float FraccionDeCuracion = 0.6f;

        public static readonly List<CajaDeSuministros> Todas = new List<CajaDeSuministros>();
        public static int Recogidas { get; private set; }

        Renderer[] renderers;
        float disponibleDesde;
        PlayerInputDriver driver;
        Vector3 basePos;

        // Cerca de una caja (aunque este vacia) se puede cambiar el arma principal.
        public static CajaDeSuministros MasCercana(Vector3 pos, float radio)
        {
            CajaDeSuministros mejor = null; float d2 = radio * radio;
            foreach (var c in Todas)
            {
                if (c == null) continue;
                var d = c.basePos - pos; d.y = 0f;
                if (d.sqrMagnitude <= d2) { d2 = d.sqrMagnitude; mejor = c; }
            }
            return mejor;
        }
        public const float RadioDeArsenal = 3.2f;

        public bool Disponible => Time.time >= disponibleDesde;
        // WP9b: cada caja puede tener su propio tiempo de reposicion (las del patio del jefe se vuelven a llenar mas rapido).
        public float SegundosPropios { get; set; } = SegundosDeReposicion;
        // G1 (#72, 2026-12-15): "cuando lo toco desaparece pero luego reaparece: solucionalo". En la Operacion las cajas son de UN solo uso: se recogen y no vuelven.
        public bool UnSoloUso { get; set; }
        public static int AgotadasParaSiempre { get; private set; }
        public static CajaDeSuministros Crear(Vector3 pos, float segundosDeReposicion)
        {
            var c = Crear(pos);
            c.SegundosPropios = segundosDeReposicion;
            return c;
        }

        // Crea una caja en el piso mas cercano a 'pos' (si algo la bloquea, prueba unos metros mas alla).
        public static CajaDeSuministros Crear(Vector3 pos)
        {
            for (int i = 0; i < 8; i++)
            {
                var p = pos + new Vector3(i * 2.5f, 0f, 0f);
                var desde = new Vector3(p.x, 60f, p.z);
                if (!Physics.Raycast(desde, Vector3.down, out var golpe, 120f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.CheckBox(golpe.point + Vector3.up * 0.6f, new Vector3(0.6f, 0.4f, 0.6f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) continue;
                return Construir(golpe.point);
            }
            return Construir(pos);
        }

        static CajaDeSuministros Construir(Vector3 suelo)
        {
            var raiz = new GameObject("CajaDeSuministros");
            raiz.transform.position = suelo + Vector3.up * 0.45f;
            ArmarBotiquin(raiz.transform);
            var caja = raiz.AddComponent<CajaDeSuministros>();
            caja.renderers = raiz.GetComponentsInChildren<Renderer>();
            caja.basePos = raiz.transform.position;
            // Pedido explicito: "los interactuables en el piso resalten con
            // un cilindro... solamente al apuntarle".
            if (Application.isPlaying)
            {
                var resaltado = PisoInteractableHighlight.Agregar(raiz.transform, 1.3f, -0.45f);
                resaltado.CondicionExtra = () => caja.Disponible;

                var rombo = InteractableDiamond.Agregar(raiz.transform, Vector3.up * 1.5f, DiamondGizmo.ColorBotiquin);
                rombo.Condicion = () => caja.Disponible;
            }
            return caja;
        }

        // Bug #007 (Sheets): "actualizar modelo de 'vida', que sea un modelado menos primitivo". Antes: un cubo verde con una cruz blanca. Ahora un
        // botiquin de campana: maletin blanco con zocalo y tapa, asa, dos cierres metalicos, brazalete rojo y cruz roja en cuatro caras y arriba.
        static void ArmarBotiquin(Transform r)
        {
            var blanco = new Color(0.92f, 0.93f, 0.9f); var gris = new Color(0.25f, 0.27f, 0.28f); var metal = new Color(0.62f, 0.64f, 0.66f);
            var rojo = new Color(0.82f, 0.08f, 0.08f); var tapa = new Color(0.8f, 0.82f, 0.8f);
            Pieza(r, "Cuerpo", Vector3.zero, new Vector3(0.86f, 0.46f, 0.56f), blanco);
            Pieza(r, "Zocalo", new Vector3(0f, -0.2f, 0f), new Vector3(0.9f, 0.1f, 0.6f), gris);
            Pieza(r, "Tapa", new Vector3(0f, 0.25f, 0f), new Vector3(0.9f, 0.1f, 0.6f), tapa);
            Pieza(r, "BrazaleteRojo", new Vector3(0f, 0.12f, 0f), new Vector3(0.88f, 0.05f, 0.58f), rojo);
            // Asa: dos postes y un travesano.
            Pieza(r, "AsaIzq", new Vector3(-0.15f, 0.36f, 0f), new Vector3(0.04f, 0.14f, 0.05f), gris);
            Pieza(r, "AsaDer", new Vector3(0.15f, 0.36f, 0f), new Vector3(0.04f, 0.14f, 0.05f), gris);
            Pieza(r, "AsaBarra", new Vector3(0f, 0.44f, 0f), new Vector3(0.34f, 0.04f, 0.06f), gris);
            // Cierres metalicos (frente y dorso).
            foreach (float z in new[] { -0.29f, 0.29f })
                foreach (float x in new[] { -0.28f, 0.28f }) Pieza(r, "Cierre", new Vector3(x, 0.2f, z), new Vector3(0.1f, 0.12f, 0.03f), metal);
            // Cruz roja sobre un disco blanco: frente, dorso, y sobre la tapa.
            foreach (float z in new[] { -0.285f, 0.285f })
            {
                Pieza(r, "CruzH", new Vector3(0f, -0.02f, z), new Vector3(0.28f, 0.08f, 0.02f), rojo);
                Pieza(r, "CruzV", new Vector3(0f, -0.02f, z), new Vector3(0.08f, 0.28f, 0.02f), rojo);
            }
            Pieza(r, "CruzTapaH", new Vector3(0f, 0.305f, 0f), new Vector3(0.3f, 0.02f, 0.09f), rojo);
            Pieza(r, "CruzTapaV", new Vector3(0f, 0.305f, 0f), new Vector3(0.09f, 0.02f, 0.3f), rojo);
            // Cruces laterales (extremos).
            foreach (float x in new[] { -0.435f, 0.435f })
            {
                Pieza(r, "CruzLatH", new Vector3(x, 0f, 0f), new Vector3(0.02f, 0.08f, 0.26f), rojo);
                Pieza(r, "CruzLatV", new Vector3(x, 0f, 0f), new Vector3(0.02f, 0.26f, 0.08f), rojo);
            }
        }

        static void Pieza(Transform padre, string nombre, Vector3 local, Vector3 escala, Color color)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = nombre;
            var col = g.GetComponent<Collider>(); if (col != null) { if (Application.isPlaying) SP.Core.Decorado.SinColision(col); else DestroyImmediate(col); }   // no bloquea a la IA ni a las balas
            g.transform.SetParent(padre, false);
            g.transform.localPosition = local;
            g.transform.localScale = escala;
            g.GetComponent<Renderer>().sharedMaterial = SafeMaterial.Create(color);
        }

        void OnEnable() { Todas.Add(this); }
        void OnDisable() { Todas.Remove(this); }

        void Update()
        {
            bool visible = Disponible;
            foreach (var r in renderers) if (r != null && r.enabled != visible) r.enabled = visible;
            if (visible)
            {
                // Se ve de lejos: sube y baja y gira despacio.
                transform.position = basePos + Vector3.up * (Mathf.Sin(Time.time * 2f) * 0.08f);
                transform.Rotate(0f, 45f * Time.deltaTime, 0f, Space.World);
            }
            if (!visible) return;
            if (driver == null) driver = PlayerInputDriver.Activo;
            var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            if (yo == null || !yo.Health.IsAlive) return;
            var d = yo.transform.position - basePos; d.y = 0f;
            if (d.sqrMagnitude > Radio * Radio) return;

            var arma = yo.Weapon;
            int antes = arma != null ? arma.Granadas : 0;
            bool faltabaMunicion = arma != null && !arma.MunicionCompleta();
            if (arma != null) { arma.ReponerGranadas(); arma.ReponerMunicion(); }
            int cura = Mathf.RoundToInt(yo.Health.MaxHealth * FraccionDeCuracion);
            int vidaAntes = yo.Health.Current;
            yo.Health.Heal(cura);
            int granadasNuevas = arma != null ? arma.Granadas - antes : 0;
            int vidaNueva = yo.Health.Current - vidaAntes;
            if (granadasNuevas <= 0 && vidaNueva <= 0 && !faltabaMunicion)
            {
                // Ya tenia todo: no se gasta la caja, pero se avisa (feedback siempre).
                Feedback.Accion(SfxKind.EmptyClick, "SUMINISTROS: YA ESTAS COMPLETO", basePos, Feedback.Warn, aviso: true, pulso: false, volumen: 0.4f);
                disponibleDesde = Time.time + 2f;
                return;
            }
            Recogidas++;
            disponibleDesde = UnSoloUso ? float.MaxValue : Time.time + SegundosPropios;
            string texto = "SUMINISTROS";
            if (granadasNuevas > 0) texto += $"  +{granadasNuevas} GRANADAS";
            if (vidaNueva > 0) texto += $"  +{vidaNueva} VIDA";
            if (faltabaMunicion) texto += "  MUNICION";
            Feedback.Accion(SfxKind.HealDone, texto, basePos, Feedback.Ok, aviso: true, pulso: true, volumen: 0.7f);
            // #84 (15/12): "al recoger ese botiquin que suelte particulas": estallido verde de curacion + destellos blancos.
            SP.Presentation.SparkleBurstFx.Spawn(basePos + Vector3.up * 0.9f, new Color(0.45f, 1f, 0.6f), 1f, 3f, 36, 2.2f);
            SP.Presentation.SparkleBurstFx.Spawn(basePos + Vector3.up * 1.3f, new Color(1f, 1f, 1f), 0.6f, 2f, 16, 1.6f);
            if (UnSoloUso) { AgotadasParaSiempre++; gameObject.SetActive(false); }   // se apaga entera (caja y rombo): no reaparece
        }

        // Escenas de mision: tres cajas repartidas entre la salida y la plaza. Las pruebas y el tutorial las crean a mano.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargarEscena;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargarEscena;
            CrearEnMision();
        }
        static void AlCargarEscena(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo) => CrearEnMision();

        static void CrearEnMision()
        {
            var mision = SP.Mision.MisionDirector.Instancia;
            // Solo las misiones y la Operacion (bug #095) tienen municion limitada.
            WeaponHolder.ReservasActivas = mision != null || SP.Operacion.OperacionDirector.Instancia != null;
            if (mision == null || Todas.Count > 0) return;
            var plaza = mision.Plaza;
            Crear(new Vector3(9f, 0f, 8f));
            Crear(new Vector3(plaza.x - 10f, 0f, plaza.z * 0.5f));
            Crear(new Vector3(plaza.x - 14f, 0f, plaza.z - 16f));
            // Puestos sanitarios a mitad de cada camino y uno junto al refugio: el Medico cura, pero las cajas reponen
            // granadas y vida del soldado que manejas -- y son la pausa entre un tramo caliente y el siguiente.
            Crear(new Vector3(-45.5f, 0f, 134f));   // sendero del bosque (oeste)
            Crear(new Vector3(54.5f, 0f, 60f));     // camino de servicio (este), antes del paso
            Crear(new Vector3(4f, 0f, 205f));       // pasillo de la chicane (centro)
            Crear(new Vector3(-6f, 0f, 276f));      // patio del refugio
        }
    }
}
