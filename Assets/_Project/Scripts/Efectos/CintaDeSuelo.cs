using System;
using System.Collections.Generic;
using SP.Core;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // Cintas de huella que siguen a los vehiculos (7.B). Todo Vehicle de Vehicle.Todos entra solo; Registrar sirve para lo
    // que no esta en esa lista (la MULA) y Mojar para que un charco deje huella mojada.
    public static class CintaDeSuelo
    {
        public const float Paso = 0.35f;
        public const float Levante = 0.02f;
        public const float AnchoDeOruga = 0.55f;
        public const float AnchoDeRueda = 0.22f;
        public const float VidaPlena = 90f;
        public const float Desvanecido = 30f;
        public const float MetrosMojados = 10f;
        public const float SegundosEnMinimapa = 20f;
        public const int TopeGlobal = 6000;
        public const int TopeDeRodadas = 1200;

        internal struct Cuerpo { public Transform Transform; public float Trocha, Ancho; public bool Enemigo; }

        internal static readonly List<Vehicle> Vehiculos = new List<Vehicle>();
        internal static readonly List<Cuerpo> Cuerpos = new List<Cuerpo>();
        internal static readonly Dictionary<Transform, float> Mojados = new Dictionary<Transform, float>();

        // Cada marca nueva (quien, donde, sobre que, a que velocidad): de aca cuelgan CB-03 y CB-04.
        public static event Action<Transform, Vector3, SuperficieDeCampo, float> AlMarcar;

        public static void Registrar(Vehicle vehiculo)
        {
            if (vehiculo != null && !Vehiculos.Contains(vehiculo)) Vehiculos.Add(vehiculo);
        }

        // Orugas sueltas (sin Vehicle): trocha entre centros y ancho de cada banda, en metros.
        public static void Registrar(Transform cuerpo, float trocha, float ancho, bool enemigo)
        {
            if (cuerpo == null) return;
            for (int i = 0; i < Cuerpos.Count; i++)
                if (Cuerpos[i].Transform == cuerpo) return;
            Cuerpos.Add(new Cuerpo { Transform = cuerpo, Trocha = trocha, Ancho = ancho, Enemigo = enemigo });
        }

        public static void Mojar(Transform cuerpo, float metros = MetrosMojados)
        {
            if (cuerpo != null) Mojados[cuerpo] = metros;
        }

        internal static void Avisar(Transform quien, Vector3 punto, SuperficieDeCampo superficie, float velocidad) =>
            AlMarcar?.Invoke(quien, punto, superficie, velocidad);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Vehiculos.Clear();
            Cuerpos.Clear();
            Mojados.Clear();
            AlMarcar = null;
        }
    }

    // Base de CB-01 y CB-02: dos emisores por vehiculo, uno por banda, que dejan un tramo cada 0,35 m RECORRIDOS (quieto no
    // emite). Cada punta de cada tramo se apoya con su propio rayo, asi la cinta sigue rampas y terreno.
    public abstract class EfectoDeCinta : EfectoDeCampo
    {
        const float SaltoMaximo = 6f;       // mas que esto en un cuadro es un teletransporte
        const float LargoDelDibujo = 0.8f;  // metros que ocupa la textura a lo largo
        const float Vuelta = LargoDelDibujo * 64f;
        const int PuntosDeMinimapa = 40;

        sealed class Banda
        {
            public bool Valida;
            public Vector3 Punto, Izq, Der, Normal;
            public float Recorrido;
            public float Lado;
        }

        sealed class Rastreo
        {
            public Transform Cuerpo;
            public Vehicle Vehiculo;
            public BoxCollider Caja;
            public bool Clasificado, Sirve, Enemigo;
            public float Trocha, Ancho;
            public readonly Banda Izquierda = new Banda { Lado = -1f }, Derecha = new Banda { Lado = 1f };
            public Vector3 PosicionAnterior, FrenteAnterior;
            public float Velocidad;
            public bool Visto;
            // Rastro en el minimapa (solo enemigos).
            public LineRenderer Linea;
            public Vector3[] Puntos;
            public float[] Momentos;
            public int CuantosPuntos;
        }

        readonly Dictionary<Transform, Rastreo> porCuerpo = new Dictionary<Transform, Rastreo>(16);
        readonly List<Rastreo> rastreos = new List<Rastreo>(16);
        MallaDeHuellas malla;
        float reloj;
        int capaDeMinimapa;

        protected abstract bool DeOrugas { get; }

        public override int Instancias => malla != null ? malla.Vivos : 0;
        // Para las comprobaciones: los cuatro vertices de cada tramo vivo, del mas viejo al mas nuevo.
        public void CopiarVertices(List<Vector3> destino) => malla?.CopiarVertices(destino);

        protected override void AlIniciar()
        {
            reloj = 0f;
            capaDeMinimapa = LayerMask.NameToLayer("Minimap");
            malla = Propio(new MallaDeHuellas(Raiz, Tope.Instancias, CintaDeSuelo.VidaPlena + CintaDeSuelo.Desvanecido));
        }

        protected override void AlApagar()
        {
            porCuerpo.Clear();
            rastreos.Clear();
            malla = null;
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            malla.Envejecer(reloj, Intensidad);

            var todos = Vehicle.Todos;
            for (int i = 0; i < todos.Count; i++) Anotar(todos[i]);
            var aparte = CintaDeSuelo.Vehiculos;
            for (int i = aparte.Count - 1; i >= 0; i--)
            {
                if (aparte[i] == null) aparte.RemoveAt(i);
                else Anotar(aparte[i]);
            }
            if (DeOrugas)
            {
                var sueltos = CintaDeSuelo.Cuerpos;
                for (int i = sueltos.Count - 1; i >= 0; i--)
                {
                    if (sueltos[i].Transform == null) { sueltos.RemoveAt(i); continue; }
                    if (porCuerpo.ContainsKey(sueltos[i].Transform)) continue;
                    var r = Nuevo(sueltos[i].Transform, null);
                    r.Clasificado = r.Sirve = true;
                    r.Trocha = sueltos[i].Trocha;
                    r.Ancho = sueltos[i].Ancho;
                    r.Enemigo = sueltos[i].Enemigo;
                }
            }

            for (int i = rastreos.Count - 1; i >= 0; i--)
            {
                var r = rastreos[i];
                if (r.Cuerpo == null)
                {
                    if (r.Linea != null) Destruir(r.Linea.gameObject);
                    porCuerpo.Remove(r.Cuerpo);
                    rastreos.RemoveAt(i);
                    continue;
                }
                if (r.Cuerpo.gameObject.activeInHierarchy) Seguir(r, dt);
                else r.Izquierda.Valida = r.Derecha.Valida = r.Visto = false;
                if (r.Linea != null) EnvejecerRastro(r);
            }
            malla.Subir();
        }

        void Anotar(Vehicle v)
        {
            if (v != null && !porCuerpo.ContainsKey(v.transform)) Nuevo(v.transform, v);
        }

        Rastreo Nuevo(Transform cuerpo, Vehicle v)
        {
            var r = new Rastreo { Cuerpo = cuerpo, Vehiculo = v };
            porCuerpo[cuerpo] = r;
            rastreos.Add(r);
            return r;
        }

        // Se decide recien cuando el vehiculo se mueve: varios se renombran o cambian de bando al arrancar.
        void Clasificar(Rastreo r)
        {
            r.Clasificado = true;
            var v = r.Vehiculo;
            string nombre = v.name;
            if (nombre.IndexOf("Heli", StringComparison.OrdinalIgnoreCase) >= 0 || v.TryGetComponent<SP.Operacion.HelicopteroEnemigo>(out _)) return;
            bool orugas = v.EsTanqueEnemigo || v.EsTanque || v.TryGetComponent<SP.Operacion.TanqueJefe>(out _)
                          || nombre.IndexOf("Blindado", StringComparison.OrdinalIgnoreCase) >= 0;
            if (orugas != DeOrugas) return;
            r.Caja = v.GetComponentInChildren<BoxCollider>();
            r.Ancho = orugas ? CintaDeSuelo.AnchoDeOruga : CintaDeSuelo.AnchoDeRueda;
            float ancho = r.Caja != null ? r.Caja.size.x * Mathf.Abs(r.Caja.transform.lossyScale.x) : 2.2f;
            r.Trocha = Mathf.Max(0.8f, ancho - r.Ancho);
            r.Sirve = true;
        }

        void Seguir(Rastreo r, float dt)
        {
            var t = r.Cuerpo;
            Vector3 posicion = t.position, frente = t.forward;
            if (!r.Visto)
            {
                r.Visto = true;
                r.PosicionAnterior = posicion;
                r.FrenteAnterior = frente;
                r.Velocidad = 0f;
                if (r.Sirve) Apoyar(r);
                return;
            }
            float velocidad = Vector3.Distance(posicion, r.PosicionAnterior) / dt;
            float giro = Vector3.Angle(r.FrenteAnterior, frente) / dt;
            bool frena = (r.Velocidad - velocidad) / dt > 6f;
            bool quieto = (posicion - r.PosicionAnterior).sqrMagnitude < 1e-6f && giro < 0.5f;
            var anterior = r.PosicionAnterior;
            var frenteAnterior = r.FrenteAnterior;
            r.PosicionAnterior = posicion;
            r.FrenteAnterior = frente;
            r.Velocidad = velocidad;
            if (quieto) return;

            if (!r.Clasificado)
            {
                Clasificar(r);
                if (r.Sirve) Apoyar(r);
                return;
            }
            if (!r.Sirve) return;
            if (r.Vehiculo != null) r.Enemigo = r.Vehiculo.Bando == SP.Combat.TeamId.Enemy;

            bool fuerte = frena || (giro > 25f && velocidad > 0.3f);
            Geometria(r, out var centro, out var lado, out float alto, out var costado);
            Avanzar(r, r.Izquierda, centro - costado, lado, alto, fuerte);
            Avanzar(r, r.Derecha, centro + costado, lado, alto, fuerte);
            if (r.Enemigo) AnotarEnMinimapa(r, posicion);
        }

        // Eje trasero: centro, direccion lateral, media altura de la caja y vector hasta cada banda.
        static void Geometria(Rastreo r, out Vector3 centro, out Vector3 lado, out float mediaAltura, out Vector3 costado)
        {
            var t = r.Cuerpo;
            lado = t.right;
            lado.y = 0f;
            lado = lado.sqrMagnitude > 0.0001f ? lado.normalized : Vector3.right;
            if (r.Caja != null)
            {
                var caja = r.Caja;
                centro = caja.transform.TransformPoint(caja.center + new Vector3(0f, 0f, -caja.size.z * 0.4f));
                mediaAltura = caja.size.y * Mathf.Abs(caja.transform.lossyScale.y) * 0.5f;
            }
            else
            {
                centro = t.position + Vector3.up * 0.5f;
                mediaAltura = 0.5f;
            }
            costado = lado * (r.Trocha * 0.5f);
        }

        void Apoyar(Rastreo r)
        {
            Geometria(r, out var centro, out var lado, out float alto, out var costado);
            Iniciar(r, r.Izquierda, centro - costado, lado, alto);
            Iniciar(r, r.Derecha, centro + costado, lado, alto);
        }

        void Iniciar(Rastreo r, Banda b, Vector3 punto, Vector3 lado, float mediaAltura)
        {
            b.Punto = punto;
            b.Valida = Corte(punto, lado, r.Ancho, mediaAltura, out b.Izq, out b.Der, out b.Normal, out _);
        }

        // Las dos puntas de un corte transversal de la banda, cada una apoyada con su rayo. false: en el aire o sin piso.
        bool Corte(Vector3 punto, Vector3 lado, float ancho, float mediaAltura, out Vector3 izq, out Vector3 der, out Vector3 normal, out SuperficieDeCampo superficie)
        {
            der = default;
            normal = Vector3.up;
            if (!Apoyo(punto - lado * (ancho * 0.5f), mediaAltura, out izq, out var n0, out superficie)) return false;
            if (!Apoyo(punto + lado * (ancho * 0.5f), mediaAltura, out der, out var n1, out _)) return false;
            normal = (n0 + n1).normalized;
            return Mathf.Abs(izq.y - der.y) <= ancho;   // un escalon no se une de lado a lado
        }

        bool Apoyo(Vector3 punto, float mediaAltura, out Vector3 sobre, out Vector3 normal, out SuperficieDeCampo superficie)
        {
            sobre = punto;
            normal = Vector3.up;
            superficie = SuperficieDeCampo.Tierra;
            var contexto = Contexto;
            if (!contexto.Piso(punto + Vector3.up * 0.4f, mediaAltura + 2.4f, out var golpe)) return false;
            if (golpe.point.y < punto.y - mediaAltura - 1.2f) return false;
            superficie = contexto.SuperficieDe(golpe.collider, golpe.point, out float tope);
            float y = golpe.point.y;
            normal = golpe.normal;
            if (tope > y && y > -0.2f) { y = tope; normal = Vector3.up; }
            sobre = new Vector3(golpe.point.x, y, golpe.point.z) + normal * CintaDeSuelo.Levante;
            return true;
        }

        void Avanzar(Rastreo r, Banda b, Vector3 destino, Vector3 lado, float mediaAltura, bool fuerte)
        {
            if (!b.Valida) { Iniciar(r, b, destino, lado, mediaAltura); return; }
            var delta = destino - b.Punto;
            delta.y = 0f;
            float distancia = delta.magnitude;
            if (distancia < CintaDeSuelo.Paso) return;
            if (distancia > SaltoMaximo) { Iniciar(r, b, destino, lado, mediaAltura); return; }

            // Tramos de 0,35 m justos; lo que sobra queda para el proximo cuadro.
            var origen = b.Punto;
            int tramos = Mathf.FloorToInt(distancia / CintaDeSuelo.Paso);
            float largo = CintaDeSuelo.Paso;
            for (int i = 1; i <= tramos; i++)
            {
                var punto = Vector3.Lerp(origen, destino, i * CintaDeSuelo.Paso / distancia);
                float ancho = fuerte ? r.Ancho * 1.18f : r.Ancho;
                if (!Corte(punto, lado, ancho, mediaAltura, out var izq, out var der, out var normal, out var superficie)) { b.Valida = false; return; }
                Marcar(r, b, izq, der, normal, superficie, largo, fuerte);
                b.Punto = punto;
                b.Izq = izq;
                b.Der = der;
                b.Normal = normal;
            }
        }

        void Marcar(Rastreo r, Banda b, Vector3 izq, Vector3 der, Vector3 normal, SuperficieDeCampo superficie, float largo, bool fuerte)
        {
            Color color = PaletaDeCampo.HuellaDe(superficie);
            float humedad = PaletaDeCampo.HumedadDe(superficie);
            if (superficie == SuperficieDeCampo.Agua) CintaDeSuelo.Mojar(r.Cuerpo);
            else if (CintaDeSuelo.Mojados.TryGetValue(r.Cuerpo, out float resto))
            {
                float k = Mathf.Clamp01(resto / CintaDeSuelo.MetrosMojados * 1.5f);
                color = Color.Lerp(color, PaletaDeCampo.Mojado, k);
                humedad = Mathf.Max(humedad, k);
                resto -= largo * 0.5f;   // las dos bandas gastan el mismo metro
                if (resto > 0f) CintaDeSuelo.Mojados[r.Cuerpo] = resto;
                else CintaDeSuelo.Mojados.Remove(r.Cuerpo);
            }
            if (fuerte)
            {
                color.r *= 0.7f; color.g *= 0.7f; color.b *= 0.7f;
                color.a = Mathf.Min(1f, color.a * 1.15f);
            }

            // Columna del atlas: 0 oruga, 1 rueda, 2 derrape.
            int estilo = DeOrugas ? 0 : fuerte ? 2 : 1;
            float u0 = (estilo + 0.02f) / 3f, u1 = (estilo + 0.98f) / 3f;
            float v0 = b.Recorrido / LargoDelDibujo, v1 = (b.Recorrido + largo) / LargoDelDibujo;
            b.Recorrido += largo;
            if (b.Recorrido > Vuelta) b.Recorrido -= Vuelta;

            malla.Agregar(b.Izq, b.Der, izq, der, b.Normal, normal, color, new Vector2(u0, v0), new Vector2(u1, v1), humedad, reloj);
            ContarDisparo();
            CintaDeSuelo.Avisar(r.Cuerpo, (izq + der) * 0.5f, superficie, r.Velocidad);
        }

        void AnotarEnMinimapa(Rastreo r, Vector3 posicion)
        {
            if (capaDeMinimapa < 0) return;
            if (r.Linea == null)
            {
                var go = new GameObject("SP_RastroEnMinimapa") { layer = capaDeMinimapa };
                go.transform.SetParent(Raiz, false);
                r.Linea = go.AddComponent<LineRenderer>();
                r.Linea.sharedMaterial = FabricaDeParticulas.Material();
                r.Linea.useWorldSpace = true;
                r.Linea.widthMultiplier = 0.9f;
                var rojo = PaletaDeCampo.Enemigo;
                r.Linea.startColor = new Color(rojo.r, rojo.g, rojo.b, 0.15f);
                r.Linea.endColor = new Color(rojo.r, rojo.g, rojo.b, 0.75f);
                r.Linea.shadowCastingMode = ShadowCastingMode.Off;
                r.Puntos = new Vector3[PuntosDeMinimapa];
                r.Momentos = new float[PuntosDeMinimapa];
                r.CuantosPuntos = 0;
                r.Linea.positionCount = 0;
            }
            posicion.y += 0.5f;
            if (r.CuantosPuntos > 0 && (r.Puntos[r.CuantosPuntos - 1] - posicion).sqrMagnitude < 4f) return;
            if (r.CuantosPuntos == PuntosDeMinimapa) Olvidar(r, 1);
            r.Puntos[r.CuantosPuntos] = posicion;
            r.Momentos[r.CuantosPuntos++] = reloj;
            r.Linea.positionCount = r.CuantosPuntos;
            r.Linea.SetPositions(r.Puntos);
        }

        void EnvejecerRastro(Rastreo r)
        {
            int viejos = 0;
            while (viejos < r.CuantosPuntos && reloj - r.Momentos[viejos] > CintaDeSuelo.SegundosEnMinimapa) viejos++;
            if (viejos == 0) return;
            Olvidar(r, viejos);
            r.Linea.positionCount = r.CuantosPuntos;
            r.Linea.SetPositions(r.Puntos);
        }

        static void Olvidar(Rastreo r, int n)
        {
            r.CuantosPuntos -= n;
            Array.Copy(r.Puntos, n, r.Puntos, 0, r.CuantosPuntos);
            Array.Copy(r.Momentos, n, r.Momentos, 0, r.CuantosPuntos);
        }
    }

    // Anillo de tramos repartido en mallas de 64 cuadros: al llenarse pisa el mas viejo. El desvanecido lo hace el shader con
    // la hora de nacimiento, asi que solo se suben a la GPU las mallas que cambiaron. No asigna memoria por cuadro.
    sealed class MallaDeHuellas : IDisposable
    {
        const int PorMalla = 64;
        public const string RutaDelShader = "Shaders/SP_CintaDeSuelo";

        static readonly int Hora = Shader.PropertyToID("_Hora");
        static readonly int Fuerza = Shader.PropertyToID("_Fuerza");
        static Texture2D atlas;

        sealed class Trozo
        {
            public GameObject Objeto;
            public Mesh Malla;
            public readonly Vector3[] Vertices = new Vector3[PorMalla * 4];
            public readonly Vector3[] Normales = new Vector3[PorMalla * 4];
            public readonly Color32[] Colores = new Color32[PorMalla * 4];
            public readonly Vector2[] Uv = new Vector2[PorMalla * 4];
            public readonly Vector2[] Datos = new Vector2[PorMalla * 4];   // x = nacio, y = humedad
            public Vector3 Min, Max;
            public int Vivos;
            public bool Cambio;
        }

        readonly Trozo[] trozos;
        readonly float[] nacio;
        readonly float vida;
        readonly Transform padre;
        readonly Material material;
        int cabeza;

        public int Vivos { get; private set; }

        public MallaDeHuellas(Transform padre, int tope, float vida)
        {
            this.padre = padre;
            this.vida = vida;
            tope = Mathf.Max(1, tope);
            nacio = new float[tope];
            trozos = new Trozo[(tope + PorMalla - 1) / PorMalla];
            var shader = RecursosCache.Cargar<Shader>(RutaDelShader);
            material = shader != null ? new Material(shader) { name = "SP_Huellas" } : new Material(FabricaDeParticulas.Material());
            material.mainTexture = Atlas();
            material.SetFloat("_VidaPlena", CintaDeSuelo.VidaPlena);
            material.SetFloat("_Desvanecido", CintaDeSuelo.Desvanecido);
        }

        public void Envejecer(float hora, float intensidad)
        {
            material.SetFloat(Hora, hora);
            material.SetFloat(Fuerza, intensidad);
            while (Vivos > 0)
            {
                int cola = (cabeza - Vivos + nacio.Length) % nacio.Length;
                if (hora - nacio[cola] < vida) break;
                Quitar(cola);
            }
        }

        public void Agregar(Vector3 izq0, Vector3 der0, Vector3 izq1, Vector3 der1, Vector3 n0, Vector3 n1, Color color,
                            Vector2 uv0, Vector2 uv1, float humedad, float hora)
        {
            if (Vivos == nacio.Length) Quitar(cabeza);
            int ranura = cabeza;
            cabeza = (cabeza + 1) % nacio.Length;
            nacio[ranura] = hora;
            var t = trozos[ranura / PorMalla] ?? (trozos[ranura / PorMalla] = Crear());
            int i = ranura % PorMalla * 4;
            t.Vertices[i] = izq0; t.Vertices[i + 1] = izq1; t.Vertices[i + 2] = der1; t.Vertices[i + 3] = der0;
            t.Normales[i] = n0; t.Normales[i + 1] = n1; t.Normales[i + 2] = n1; t.Normales[i + 3] = n0;
            Color32 c = color;
            t.Colores[i] = t.Colores[i + 1] = t.Colores[i + 2] = t.Colores[i + 3] = c;
            t.Uv[i] = new Vector2(uv0.x, uv0.y); t.Uv[i + 1] = new Vector2(uv0.x, uv1.y);
            t.Uv[i + 2] = new Vector2(uv1.x, uv1.y); t.Uv[i + 3] = new Vector2(uv1.x, uv0.y);
            var dato = new Vector2(hora, humedad);
            t.Datos[i] = t.Datos[i + 1] = t.Datos[i + 2] = t.Datos[i + 3] = dato;
            if (t.Vivos == 0) { t.Min = t.Max = izq0; t.Objeto.SetActive(true); }
            for (int k = 0; k < 4; k++)
            {
                t.Min = Vector3.Min(t.Min, t.Vertices[i + k]);
                t.Max = Vector3.Max(t.Max, t.Vertices[i + k]);
            }
            t.Vivos++;
            t.Cambio = true;
            Vivos++;
        }

        void Quitar(int ranura)
        {
            var t = trozos[ranura / PorMalla];
            int i = ranura % PorMalla * 4;
            t.Vertices[i + 1] = t.Vertices[i + 2] = t.Vertices[i + 3] = t.Vertices[i];   // cuadro degenerado: no se dibuja
            t.Cambio = true;
            Vivos--;
            if (--t.Vivos == 0 && t.Objeto != null) t.Objeto.SetActive(false);
        }

        public void Subir()
        {
            for (int k = 0; k < trozos.Length; k++)
            {
                var t = trozos[k];
                if (t == null || !t.Cambio || t.Malla == null) continue;
                t.Cambio = false;
                t.Malla.SetVertices(t.Vertices);
                t.Malla.SetNormals(t.Normales);
                t.Malla.SetColors(t.Colores);
                t.Malla.SetUVs(0, t.Uv);
                t.Malla.SetUVs(1, t.Datos);
                t.Malla.bounds = new Bounds((t.Min + t.Max) * 0.5f, t.Max - t.Min + Vector3.one * 0.1f);
            }
        }

        public void CopiarVertices(List<Vector3> destino)
        {
            for (int n = Vivos; n > 0; n--)
            {
                int ranura = (cabeza - n + nacio.Length) % nacio.Length;
                var t = trozos[ranura / PorMalla];
                for (int k = 0; k < 4; k++) destino.Add(t.Vertices[ranura % PorMalla * 4 + k]);
            }
        }

        public void Dispose()
        {
            foreach (var t in trozos)
            {
                if (t == null) continue;
                EfectoDeCampo.Destruir(t.Malla);
                EfectoDeCampo.Destruir(t.Objeto);
            }
            EfectoDeCampo.Destruir(material);
            Array.Clear(trozos, 0, trozos.Length);
            Vivos = 0;
        }

        Trozo Crear()
        {
            var t = new Trozo { Objeto = new GameObject("SP_Huellas"), Malla = new Mesh { name = "SP_Huellas" } };
            t.Objeto.transform.SetParent(padre, false);
            t.Malla.MarkDynamic();
            t.Malla.SetVertices(t.Vertices);
            var triangulos = new int[PorMalla * 6];
            for (int q = 0; q < PorMalla; q++)
            {
                int v = q * 4, i = q * 6;
                triangulos[i] = v; triangulos[i + 1] = v + 1; triangulos[i + 2] = v + 2;
                triangulos[i + 3] = v; triangulos[i + 4] = v + 2; triangulos[i + 5] = v + 3;
            }
            t.Malla.SetTriangles(triangulos, 0, false);
            t.Objeto.AddComponent<MeshFilter>().sharedMesh = t.Malla;
            var render = t.Objeto.AddComponent<MeshRenderer>();
            render.sharedMaterial = material;
            render.shadowCastingMode = ShadowCastingMode.Off;
            render.receiveShadows = false;
            return t;
        }

        // Atlas de 3 columnas de 64x128 generado por codigo. R = relieve (0 surco hundido, 0.5 suelo, 1 borde que agarra la
        // luz), A = cuanto se ve. Columnas: eslabones de oruga, dibujo de neumatico y goma de derrape.
        static Texture2D Atlas()
        {
            if (atlas != null) return atlas;
            const int Ancho = 64, Alto = 128;
            var pixeles = new Color32[Ancho * 3 * Alto];
            var azar = new System.Random(7);
            for (int y = 0; y < Alto; y++)
                for (int x = 0; x < Ancho; x++)
                {
                    float u = (x + 0.5f) / Ancho;
                    float ruido = (float)azar.NextDouble() - 0.5f;
                    float borde = Mathf.Min(u, 1f - u);
                    Poner(pixeles, 0, x, y, Oruga(u, y % 32, borde), ruido);
                    Poner(pixeles, 1, x, y, Rueda(u, y, borde), ruido);
                    Poner(pixeles, 2, x, y, new Vector2(0.22f + Mathf.Abs(u - 0.5f) * 0.3f, Mathf.Clamp01(borde * 7f) * 0.9f), ruido);
                }
            atlas = new Texture2D(Ancho * 3, Alto, TextureFormat.RGBA32, true, true)
            {
                name = "SP_AtlasDeHuellas",
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Trilinear,
                anisoLevel = 4,
            };
            atlas.SetPixels32(pixeles);
            atlas.Apply(true, true);
            return atlas;
        }

        static void Poner(Color32[] pixeles, int columna, int x, int y, Vector2 reliefAlfa, float ruido)
        {
            byte r = (byte)(Mathf.Clamp01(reliefAlfa.x + ruido * 0.14f) * 255f);
            byte a = (byte)(Mathf.Clamp01(reliefAlfa.y * (1f + ruido * 0.35f)) * 255f);
            pixeles[y * 192 + columna * 64 + x] = new Color32(r, r, r, a);
        }

        // Eslabones: cada 32 filas una zapata hundida, su filo iluminado y el piso apretado; a los lados la tierra levantada.
        static Vector2 Oruga(float u, int fila, float borde)
        {
            if (borde < 0.03f) return new Vector2(0.8f, borde / 0.03f * 0.6f);
            if (borde < 0.11f) return new Vector2(0.95f, 0.75f);
            if (borde < 0.17f) return new Vector2(0.15f, 0.9f);
            if (Mathf.Abs(u - 0.5f) < 0.05f) return new Vector2(0.55f, 0.45f);   // diente guia
            if (fila < 13) return new Vector2(0.05f, 1f);
            if (fila < 19) return new Vector2(0.9f, 0.9f);
            return new Vector2(0.38f, 0.6f);
        }

        static Vector2 Rueda(float u, int y, float borde)
        {
            if (borde < 0.14f) return new Vector2(0.82f, borde / 0.14f * 0.7f);
            int fila = (y + (int)(Mathf.Abs(u - 0.5f) * 48f)) % 16;   // dibujo en V
            if (Mathf.Abs(u - 0.5f) < 0.05f) return new Vector2(0.6f, 0.5f);
            return fila < 7 ? new Vector2(0.08f, 0.95f) : fila < 10 ? new Vector2(0.78f, 0.8f) : new Vector2(0.38f, 0.6f);
        }
    }
}
