using SP.Actors;
using SP.Vehicles;
using UnityEngine;

namespace SP.Vfx
{
    // API unica de efectos visuales para cualquier modo (MOBA, RTS, zombis, clima, vehiculos, enemigos):
    //
    //   Vfx.Impacto(SuperficieVfx.Metal, punto, normal);      Vfx.ImpactoEn(collider, punto, normal);
    //   Vfx.Explosion(punto, 1f);                             // elige la variante por el piso
    //   Vfx.Explosion(ExplosionVfx.Electrica, punto, 1.5f);
    //   Vfx.Habilidad(HabilidadVfx.OndaDeChoque, punto, 6f, color);
    //   Vfx.AvisoCircular(punto, 4f, 1.5f); Vfx.AvisoCono(...); Vfx.AvisoLinea(...);
    //   int id = Vfx.Estado(unidad.transform, EstadoVfx.Quemado, 4f);   Vfx.Quitar(id);
    //   int id = Vfx.Estela(lancha, EstelaVfx.Agua);
    //   int id = Vfx.Ambiente(AmbienteVfx.Nieve, centro, tamano);
    //   Vfx.Rayo(a, b); Vfx.Trazador(a, b); Vfx.Numero(punto, 25); VfxUi.Golpe();
    //
    // Todo es pooled y con presupuesto (ver VfxNucleo): pedir de mas no crea objetos, solo se descarta.
    public static class Vfx
    {
        // -vfxoff: la fachada no hace nada (ni crea objetos). La simulacion no depende de este modulo.
        public static bool Apagado;
        static VfxNucleo N => VfxNucleo.Actual;

        // -vfxoff apaga todos los efectos del juego; -vfxnuevosoff solo este modulo (sirve para medir lo que agrega).
        public static bool ApagadoPor(string[] args) => SP.Efectos.AjustesDeCampo.TieneVfxOff(args) || System.Array.IndexOf(args, "-vfxnuevosoff") >= 0;

        // Enganche opcional (SP.Mil.Fx, apagado por defecto): si devuelve algo distinto de 0, el efecto lo puso otro
        // modulo y la receta de aqui no corre. Clave "impacto:Metal", "explosion:Grande", "habilidad:...", "estado:...".
        public static System.Func<string, Vector3, Vector3, float, Transform, float, int> Sustituto;
        public static System.Action<int> QuitarSustituto;
        public static System.Action<Transform, EstadoVfx> QuitarEstadoSustituto;

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        static void LeerAjustes()
        {
            superficies.Clear();
            Apagado = ApagadoPor(System.Environment.GetCommandLineArgs());
        }
        // Las claves del sustituto se arman una vez: concatenar en cada efecto era basura.
        static readonly string[] ClavesDeImpacto = Claves<SuperficieVfx>("impacto:"), ClavesDeExplosion = Claves<ExplosionVfx>("explosion:"),
            ClavesDeHabilidad = Claves<HabilidadVfx>("habilidad:"), ClavesDeEstado = Claves<EstadoVfx>("estado:");
        static string[] Claves<T>(string prefijo) => System.Array.ConvertAll(System.Enum.GetNames(typeof(T)), n => prefijo + n);

        static float E(float escala) => VfxNucleo.Valido(escala) ? Mathf.Clamp(escala, 0.1f, 5f) : 1f;

        public static void Impacto(SuperficieVfx superficie, Vector3 punto, Vector3 normal, float escala = 1f)
        {
            if (Apagado) return;
            if (!N.EnRango(punto)) return;
            if (Sustituto != null && Sustituto(ClavesDeImpacto[(int)superficie], punto, normal, E(escala), null, 0f) != 0) return;
            VfxRecetas.Impacto(N, superficie, punto, VfxNucleo.Valido(normal) && normal.sqrMagnitude > 1e-4f ? normal.normalized : Vector3.up, E(escala));
        }

        public static void ImpactoEn(Collider col, Vector3 punto, Vector3 normal, float escala = 1f)
        {
            if (!Apagado && N.EnRango(punto)) Impacto(SuperficieDe(col), punto, normal, escala);   // lejos no se clasifica
        }

        public static void Explosion(ExplosionVfx tipo, Vector3 punto, float escala = 1f)
        {
            if (Apagado) return;
            if (!N.EnRango(punto)) return;
            if (Sustituto != null && Sustituto(ClavesDeExplosion[(int)tipo], punto, Vector3.up, E(escala), null, 0f) != 0) return;
            VfxRecetas.Explosion(N, tipo, punto, E(escala));
        }

        // La variante sale de lo que haya debajo: agua, arena, nieve o tierra.
        public static void Explosion(Vector3 punto, float escala = 1f)
        {
            var tipo = escala < 0.75f ? ExplosionVfx.Chica : escala > 1.6f ? ExplosionVfx.Grande : ExplosionVfx.Media;
            if (VfxNucleo.Valido(punto) && Physics.Raycast(punto + Vector3.up, Vector3.down, out var h, 4f, ~0, QueryTriggerInteraction.Ignore))
            {
                var s = SuperficieDe(h.collider);
                if (s == SuperficieVfx.Agua) tipo = ExplosionVfx.Agua;
                else if (s == SuperficieVfx.Arena) tipo = ExplosionVfx.Arena;
                else if (s == SuperficieVfx.Nieve) tipo = ExplosionVfx.Nieve;
            }
            Explosion(tipo, punto, escala);
        }

        static readonly (string, SuperficieVfx)[] Palabras =
        {
            ("agua", SuperficieVfx.Agua), ("water", SuperficieVfx.Agua), ("charco", SuperficieVfx.Agua), ("rio", SuperficieVfx.Agua),
            ("nieve", SuperficieVfx.Nieve), ("snow", SuperficieVfx.Nieve), ("hielo", SuperficieVfx.Nieve),
            ("arena", SuperficieVfx.Arena), ("sand", SuperficieVfx.Arena), ("desierto", SuperficieVfx.Arena), ("duna", SuperficieVfx.Arena),
            ("vidrio", SuperficieVfx.Vidrio), ("glass", SuperficieVfx.Vidrio), ("ventana", SuperficieVfx.Vidrio),
            ("madera", SuperficieVfx.Madera), ("wood", SuperficieVfx.Madera), ("cajon", SuperficieVfx.Madera), ("tabla", SuperficieVfx.Madera), ("tronco", SuperficieVfx.Madera), ("arbol", SuperficieVfx.Madera),
            ("metal", SuperficieVfx.Metal), ("chapa", SuperficieVfx.Metal), ("container", SuperficieVfx.Metal), ("contenedor", SuperficieVfx.Metal), ("barril", SuperficieVfx.Metal), ("reja", SuperficieVfx.Metal), ("tanque", SuperficieVfx.Metal),
            ("hoja", SuperficieVfx.Vegetacion), ("arbusto", SuperficieVfx.Vegetacion), ("mato", SuperficieVfx.Vegetacion), ("copa", SuperficieVfx.Vegetacion),
            ("muro", SuperficieVfx.Concreto), ("pared", SuperficieVfx.Concreto), ("concreto", SuperficieVfx.Concreto), ("concrete", SuperficieVfx.Concreto), ("wall", SuperficieVfx.Concreto), ("edificio", SuperficieVfx.Concreto), ("asfalto", SuperficieVfx.Concreto),
        };

        static readonly System.Collections.Generic.Dictionary<Collider, SuperficieVfx> superficies = new System.Collections.Generic.Dictionary<Collider, SuperficieVfx>(256);

        public static SuperficieVfx SuperficieDe(Collider col)
        {
            if (col == null || col is TerrainCollider) return SuperficieVfx.Tierra;
            if (superficies.TryGetValue(col, out var sabida)) return sabida;
            if (superficies.Count >= 8192) superficies.Clear();
            return superficies[col] = Clasificar(col);
        }

        // Clasificar lee nombres (cadenas nuevas): se hace con todo lo que trae el nivel al cargar, no en el primer impacto.
        static readonly System.Collections.Generic.List<Collider> delNivel = new System.Collections.Generic.List<Collider>(1024);
        public static int Precalentar(UnityEngine.SceneManagement.Scene escena)
        {
            if (Apagado || !escena.IsValid() || !escena.isLoaded) return 0;
            VfxNucleo.Actual.Precalentar();
            int n = 0;
            foreach (var raiz in escena.GetRootGameObjects())
            {
                raiz.GetComponentsInChildren(true, delNivel);
                foreach (var c in delNivel) SuperficieDe(c);
                n += delNivel.Count;
            }
            delNivel.Clear();
            return n;
        }

        static SuperficieVfx Clasificar(Collider col)
        {
            if (col.GetComponentInParent<Soldier>() != null) return SuperficieVfx.Carne;
            if (col.GetComponentInParent<Vehicle>() != null) return SuperficieVfx.Metal;
            var r = col.GetComponent<Renderer>();
            var m = r != null ? r.sharedMaterial : null;
            return Buscar(col.name, m != null ? m.name : "");
        }

        // Por inicio de palabra ("M_Arena_01", "MuroNorte"): "inferior" no es un rio.
        public static SuperficieVfx SuperficiePorNombre(string nombre) => Buscar(nombre, "");

        // Sin armar cadenas intermedias: recorre los dos nombres tal cual. Gana la primera palabra de la tabla.
        static SuperficieVfx Buscar(string a, string b)
        {
            foreach (var (palabra, sup) in Palabras)
                if (Empieza(a, palabra) || Empieza(b, palabra)) return sup;
            return SuperficieVfx.Tierra;
        }

        // Una palabra empieza tras algo que no es letra o en el cambio minuscula -> mayuscula, y no puede cortarse ahi.
        static bool Corte(string s, int i) => i == 0 || !char.IsLetter(s[i - 1]) || (char.IsUpper(s[i]) && char.IsLower(s[i - 1]));

        static bool Empieza(string s, string palabra)
        {
            for (int i = 0; i + palabra.Length <= s.Length; i++)
            {
                if (!Corte(s, i)) continue;
                int k = 0;
                while (k < palabra.Length && char.ToLowerInvariant(s[i + k]) == palabra[k] && (k == 0 || !Corte(s, i + k))) k++;
                if (k == palabra.Length) return true;
            }
            return false;
        }

        public static void Habilidad(HabilidadVfx habilidad, Vector3 punto, float radio = 3f, Color? color = null)
        {
            if (Apagado) return;
            // La escala del sustituto sale del radio pedido (las recetas "mil" rondan 2,5 m de radio).
            if (Sustituto != null && VfxNucleo.Valido(punto) && VfxNucleo.Valido(radio) && Sustituto(ClavesDeHabilidad[(int)habilidad], punto, Vector3.up, Mathf.Clamp(radio / 2.5f, 0.1f, 5f), null, 0f) != 0) return;
            if (N.EnRango(punto) && VfxNucleo.Valido(radio)) VfxRecetas.Habilidad(N, habilidad, punto, Mathf.Clamp(radio, 0.2f, 30f), color ?? new Color(0.4f, 0.8f, 1f));
        }

        static readonly Color Peligro = new Color(1f, 0.3f, 0.15f, 0.7f);

        // Avisos de zona (antes de que pegue algo): se ven en el piso y parpadean mientras duran.
        public static void AvisoCircular(Vector3 centro, float radio, float segundos, Color? color = null)
        {
            if (Apagado) return;
            var c = color ?? Peligro;
            N.Figurar(Forma.Disco, centro, Vector3.forward, radio, radio, segundos, c, 60f, 4f, true);
            var relleno = c; relleno.a *= 0.5f;
            N.Figurar(Forma.Disco, centro + Vector3.up * 0.02f, Vector3.forward, 0.05f, radio * 1.3f, segundos * 1.2f, relleno);
        }

        public static void AvisoCono(Vector3 origen, Vector3 direccion, float radio, float angulo, float segundos, Color? color = null)
        {
            if (!Apagado) N.Figurar(Forma.Sector, origen, direccion, radio, radio, segundos, color ?? Peligro, angulo, 4f, true);
        }

        public static void AvisoLinea(Vector3 origen, Vector3 direccion, float largo, float ancho, float segundos, Color? color = null)
        {
            if (!Apagado) N.Figurar(Forma.Linea, origen, direccion, ancho, ancho, segundos, color ?? Peligro, 60f, largo, true);
        }

        // Marca de orden o seleccion en el piso (RTS / MOBA).
        public static void Orden(Vector3 punto, bool ataque = false, float escala = 1f)
        {
            if (Apagado) return;
            var c = ataque ? new Color(1f, 0.3f, 0.2f, 0.9f) : new Color(0.35f, 0.95f, 0.5f, 0.9f);
            N.Figurar(Forma.Anillo, punto, Vector3.forward, 1.1f * escala, 0.3f * escala, 0.45f * escala, c);
            N.Figurar(Forma.Anillo, punto, Vector3.forward, 0.6f * escala, 0.15f * escala, 0.6f * escala, c);
        }

        public static void Rayo(Vector3 a, Vector3 b, Color? color = null, float ancho = 0.12f, float segundos = 0.35f)
        {
            if (Apagado) return;
            var c = color ?? new Color(0.55f, 0.8f, 1f);
            float quiebre = Mathf.Min((b - a).magnitude * 0.04f, 0.6f);
            N.Trazar(a, b, c, ancho, segundos, quiebre);
            var suave = c; suave.a *= 0.35f;
            N.Trazar(a, b, suave, ancho * 3f, segundos, quiebre);
            Impacto(SuperficieVfx.Energia, b, Vector3.up);
        }

        public static void Trazador(Vector3 a, Vector3 b, Color? color = null, float ancho = 0.05f)
        {
            if (!Apagado) N.Trazar(a, b, color ?? new Color(1f, 0.85f, 0.45f, 0.9f), ancho, 0.12f);
        }

        public static void Numero(Vector3 punto, int valor, bool critico = false, bool curacion = false)
        {
            if (!Apagado) N.Escribir(punto, Cifra(valor, critico, curacion),
                curacion ? new Color(0.45f, 1f, 0.5f) : critico ? new Color(1f, 0.6f, 0.15f) : Color.white, critico ? 1.5f : 1f);
        }

        // Cada cifra se arma una vez: concatenar en cada golpe era basura.
        static readonly System.Collections.Generic.Dictionary<long, string> cifras = new System.Collections.Generic.Dictionary<long, string>(128);
        static string Cifra(int valor, bool critico, bool curacion)
        {
            long clave = valor * 4L + (critico ? 2 : 0) + (curacion ? 1 : 0);
            if (cifras.TryGetValue(clave, out var t)) return t;
            if (cifras.Count >= 1024) cifras.Clear();
            return cifras[clave] = (curacion ? "+" : "") + valor + (critico ? "!" : "");
        }

        // Columna de humo (y fuego) sobre algo averiado; se llama cada tanto mientras dure.
        public static void Humareda(Vector3 punto, bool fuego)
        {
            if (!Apagado && N.EnRango(punto)) VfxRecetas.Humareda(N, punto, fuego);
        }

        // Alguien cae: nube baja y unas motas. Discreto a proposito.
        public static void Caida(Vector3 pies, float escala = 1f)
        {
            if (!Apagado && N.EnRango(pies)) VfxRecetas.Caida(N, pies, E(escala));
        }

        public static void Texto(Vector3 punto, string texto, Color color, float tamano = 1f, float segundos = 1.2f)
        {
            if (!Apagado) N.Escribir(punto, texto, color, tamano, segundos);
        }

        // alto: altura de la unidad sobre transform.position (los pies).
        public static int Estado(Transform unidad, EstadoVfx estado, float segundos = 3f, float alto = 1.8f, float escala = 1f)
        {
            if (Apagado) return 0;
            int otro = Sustituto != null && unidad != null ? Sustituto(ClavesDeEstado[(int)estado], unidad.position, Vector3.up, escala, unidad, segundos) : 0;
            return otro != 0 ? otro : N.Seguidos.Estado(unidad, estado, segundos, alto, escala);
        }
        public static void QuitarEstado(Transform unidad, EstadoVfx estado) { QuitarEstadoSustituto?.Invoke(unidad, estado); if (VfxNucleo.Existe) N.Seguidos.QuitarEstado(unidad, estado); }

        // Se emite segun lo que se mueve el objeto. segundos <= 0: hasta Quitar() o hasta que el objeto desaparezca.
        public static int Estela(Transform objeto, EstelaVfx estela, float segundos = 0f, float escala = 1f) => Apagado ? 0 : N.Seguidos.Estela(objeto, estela, segundos, escala);

        // Caja de ambiente. sigue != null: centro es relativo a ese transform (p. ej. la camara).
        public static int Ambiente(AmbienteVfx tipo, Vector3 centro, Vector3 tamano, Transform sigue = null, float segundos = 0f, float intensidad = 1f) =>
            Apagado ? 0 : N.Seguidos.Ambiente(tipo, centro, tamano, sigue, segundos, intensidad);

        public static void Quitar(int id) { if (id < 0) QuitarSustituto?.Invoke(id); else if (VfxNucleo.Existe) N.Seguidos.Quitar(id); }
        public static void QuitarDe(Transform objeto) { if (VfxNucleo.Existe) N.Seguidos.QuitarDe(objeto); }
    }
}
