using System;
using System.Collections.Generic;
using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Fauna
{
    // Parametros de una pose. El esqueleto los llena segun el clip, la familia los modifica (Gesto) y el esqueleto los aplica.
    // Angulos en grados. Desplazamientos del cuerpo y de los pies: fraccion del largo de pata (Cuerpo.U).
    // Nombres de hueso armados una sola vez: se piden en cada cuadro de animacion y concatenar pedia memoria.
    public static class Nombres
    {
        static readonly Dictionary<(string, int, string, int), string> hechos = new Dictionary<(string, int, string, int), string>();
        static readonly Dictionary<(string, string), string> juntos = new Dictionary<(string, string), string>();
        public static string De(string antes, int i, string medio = "", int k = -1)
        {
            if (!hechos.TryGetValue((antes, i, medio, k), out var n)) hechos[(antes, i, medio, k)] = n = antes + i + medio + (k < 0 ? "" : k.ToString());
            return n;
        }
        public static string Mas(string a, string b)
        {
            if (!juntos.TryGetValue((a, b), out var n)) juntos[(a, b)] = n = a + b;
            return n;
        }
    }

    public sealed class Postura
    {
        public float Dx, Dy, Dz;                 // cuerpo: costado, altura, avance
        public float Cabeceo, Alabeo, Giro;      // cuerpo: nariz abajo +, rolido, guiñada
        public float Lomo;                       // arqueo del lomo (+ hacia arriba)
        public float Cuello, CuelloGiro;         // cuello: + baja la cabeza
        public float Cabeza, CabezaGiro, CabezaAlabeo, Boca;
        public float Cola, ColaGiro, ColaOnda, ColaFase;   // cola: + levanta; onda = amplitud lateral; fase en ciclos
        public float Orejas;                     // + hacia atras
        public float AlaSube, AlaBarrido, AlaPliegue, AlaDesfase;   // alas: elevacion, hacia atras, 0 extendida .. 1 plegada, derecha distinta
        public float Onda, OndaVertical, OndaFase, Erguir, Enroscar;   // cadenas y peces: amplitud lateral/vertical, fase, frente erguido 0..1, ovillo 0..1
        public float Curvar, Abrir, RadFase, RadOnda;    // brazos radiales: curvatura, apertura, fase y amplitud
        public float Aleta, AletaFase;           // aletas pectorales / dorsal
        public float Antena, AntenaGiro, Pinza, PinzaAlza, Patas;   // artropodos (Patas = temblor/alzado general)
        public const int MaxPies = 24;
        public readonly Vector3[] Pie = new Vector3[MaxPies];     // desplazamiento de cada pie respecto de su apoyo de reposo
        public readonly bool[] Apoyado = new bool[MaxPies];
        public Vector3[] Extra = new Vector3[0];   // giro adicional (euler) por hueso
        public Vector3[] Mover = new Vector3[0];   // desplazamiento adicional (metros) por hueso
        CuerpoAnimal cuerpo;

        public void Limpiar(CuerpoAnimal c)
        {
            cuerpo = c;
            Dx = Dy = Dz = Cabeceo = Alabeo = Giro = Lomo = Cuello = CuelloGiro = Cabeza = CabezaGiro = CabezaAlabeo = Boca = 0f;
            Cola = ColaGiro = ColaOnda = ColaFase = Orejas = AlaSube = AlaBarrido = AlaDesfase = 0f; AlaPliegue = 1f;
            Onda = OndaVertical = OndaFase = Erguir = Enroscar = Curvar = Abrir = RadFase = RadOnda = Aleta = AletaFase = 0f;
            Antena = AntenaGiro = Pinza = PinzaAlza = Patas = 0f;
            for (int i = 0; i < MaxPies; i++) { Pie[i] = Vector3.zero; Apoyado[i] = true; }
            if (Extra.Length != c.Huesos.Count) { Extra = new Vector3[c.Huesos.Count]; Mover = new Vector3[c.Huesos.Count]; }
            else { Array.Clear(Extra, 0, Extra.Length); Array.Clear(Mover, 0, Mover.Length); }
        }

        // Para los gestos de familia: girar o mover un hueso por nombre (no hace nada si no existe).
        public void Girar(string hueso, float x, float y = 0f, float z = 0f) { int i = cuerpo.Indice(hueso); if (i >= 0) Extra[i] += new Vector3(x, y, z); }
        public void Desplazar(string hueso, float x, float y, float z) { int i = cuerpo.Indice(hueso); if (i >= 0) Mover[i] += new Vector3(x, y, z) * cuerpo.U; }
        // Levanta un pie (deja de estar apoyado). Coordenadas en fraccion del largo de pata.
        public void AlzarPie(int i, float x, float y, float z) { if (i < 0 || i >= MaxPies) return; Pie[i] += new Vector3(x, y, z); if (y > 0.001f) Apoyado[i] = false; }
    }

    public abstract class EsqueletoAnimal
    {
        public abstract void Construir(CuerpoAnimal c, FichaAnimal f);
        // Pose de los clips comunes: quieto, caminar, correr, atacar, dano, morir, reaccion.
        public abstract void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p);
        public abstract void Aplicar(CuerpoAnimal c, Postura p);
    }

    public sealed class CuerpoAnimal : ICuerpoVida
    {
        public const float SegundosDeAtaque = 1.5f, SegundosDeAviso = 0.8f, SegundosDeDano = 0.6f, SegundosDeMuerte = 1.2f;
        public const string Reaccion = "reaccion";

        public readonly FichaAnimal Ficha;
        public Transform Raiz { get; private set; }
        public Transform Modelo { get; private set; }   // hijo de Raiz: lo que se vuelca al morir
        readonly List<Transform> huesos = new List<Transform>();
        readonly Dictionary<string, int> indice = new Dictionary<string, int>();
        readonly List<Vector3> reposoPos = new List<Vector3>();
        readonly List<Quaternion> reposoRot = new List<Quaternion>();
        readonly List<Transform> apoyos = new List<Transform>();
        public readonly List<Transform> Puntas = new List<Transform>();   // apoyos, cabeza, cola y demas extremos (distincion de animacion)
        public IReadOnlyList<Transform> Huesos => huesos;
        public IReadOnlyList<Transform> Apoyos => apoyos;
        public float Alto { get; private set; }
        public float Radio { get; private set; }
        public float Largo { get; private set; }
        public float U = 1f;                      // unidad de desplazamiento de la postura (largo de pata o similar), en metros
        public readonly bool[] Apoyado = new bool[Postura.MaxPies];
        public readonly Postura Postura = new Postura();
        public EsqueletoAnimal Armazon { get; private set; }
        public FamiliaAnimal Familia { get; private set; }
        readonly string[] clips;
        public IReadOnlyList<string> Clips => clips;
        public int Lados;                         // resolucion de las formas segun tamaño

        // piezas pendientes de combinar por (hueso, material)
        readonly Dictionary<Transform, List<KeyValuePair<int, CombineInstance>>> pendientes = new Dictionary<Transform, List<KeyValuePair<int, CombineInstance>>>();
        static readonly Dictionary<string, Mesh> combinadas = new Dictionary<string, Mesh>();
        readonly List<Renderer> renderers = new List<Renderer>();
        readonly List<Bounds> locales = new List<Bounds>();
        float alzado;                              // nadadores: cuanto subir para que la panza no se hunda
        Vector3[] mezclaPos; Quaternion[] mezclaRot; Vector3 mezclaModeloPos; Quaternion mezclaModeloRot;
        public IReadOnlyList<Renderer> Renderers => renderers;
        public int Triangulos { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { combinadas.Clear(); ajustes = null; }
        public static void VaciarCache() => combinadas.Clear();

        public CuerpoAnimal(FichaAnimal ficha, Transform padre, EsqueletoAnimal armazon, FamiliaAnimal familia)
        {
            Ficha = ficha; Armazon = armazon; Familia = familia;
            Raiz = new GameObject("Animal_" + ficha.Id).transform;
            if (padre != null) Raiz.SetParent(padre, false);
            Modelo = KitDeEnemigo.Nodo(Raiz, "Modelo", Vector3.zero);
            Lados = ficha.Alto < 0.35f ? 5 : ficha.Alto < 1.2f ? 6 : 8;
            clips = new[] { SP.Vida.Clips.Quieto, SP.Vida.Clips.Caminar, SP.Vida.Clips.Correr, SP.Vida.Clips.Atacar, SP.Vida.Clips.Dano, SP.Vida.Clips.Morir, ficha.ClipPropio, Reaccion };
            armazon.Construir(this, ficha);
            familia.Construir(this, ficha);
            Cerrar();
        }

        // ------------------------------------------------------------ construccion
        public Transform Hueso(string nombre, Transform padre, Vector3 pos, Vector3? euler = null)
        {
            var t = KitDeEnemigo.Nodo(padre ?? Modelo, nombre, pos, euler);
            indice[nombre] = huesos.Count; huesos.Add(t);
            return t;
        }
        public Transform Hueso(string nombre) => indice.TryGetValue(nombre, out var i) ? huesos[i] : null;
        public int Indice(string nombre) => indice.TryGetValue(nombre, out var i) ? i : -1;

        // color: 0 principal, 1 secundario, 2 detalle.
        public void Pieza(Transform hueso, int color, Mesh malla, Vector3 pos = default, Vector3? euler = null)
        {
            if (hueso == null || malla == null) return;
            if (!pendientes.TryGetValue(hueso, out var l)) pendientes[hueso] = l = new List<KeyValuePair<int, CombineInstance>>();
            if (Ajustes.TryGetValue(ClaveDePieza(Ficha.Id, hueso.name, l.Count), out var corre)) pos += corre;
            l.Add(new KeyValuePair<int, CombineInstance>(Mathf.Clamp(color, 0, 2),
                new CombineInstance { mesh = malla, transform = Matrix4x4.TRS(pos, euler.HasValue ? Quaternion.Euler(euler.Value) : Quaternion.identity, Vector3.one) }));
        }
        public void Elip(Transform h, int color, Vector3 radios, Vector3 pos = default, Vector3? euler = null) =>
            Pieza(h, color, Formas.Elipsoide(radios, Mathf.Max(5, Lados), 4), pos, euler);
        public void Tubo(Transform h, int color, Vector3 desde, Vector3 hasta, float r0, float r1) => Pieza(h, color, Formas.Tubo(desde, hasta, r0, r1, Lados));
        public void Lamina(Transform h, int color, float grosor, params Vector3[] puntos) => Pieza(h, color, Formas.Lamina(grosor, puntos));
        public void Caja(Transform h, int color, Vector3 tam, Vector3 pos, Vector3? euler = null) => Pieza(h, color, Formas.Caja(tam), pos, euler);

        // Corrimientos que apoyan en el cuerpo las piezas que quedaban flotando (manchas, orejas, colas, patas). Se calculan una vez con
        // PiezasDespegadas.Ajustar y se guardan como dato: "id|hueso|numero de pieza|x|y|z" en el espacio del hueso.
        public const string ArchivoDeAjustes = "Vida/Animales/ajustes";
        static Dictionary<string, Vector3> ajustes;
        public static string ClaveDePieza(string id, string hueso, int n) => id + "|" + hueso + "|" + n;
        public static Dictionary<string, Vector3> Ajustes
        {
            get
            {
                if (ajustes != null) return ajustes;
                ajustes = new Dictionary<string, Vector3>();
                var t = SP.Core.RecursosCache.Cargar<TextAsset>(ArchivoDeAjustes);
                if (t != null)
                    foreach (var linea in t.text.Split('\n'))
                    {
                        var c = linea.Trim().Split('|');
                        if (c.Length != 6 || linea.StartsWith("#")) continue;
                        var inv = System.Globalization.CultureInfo.InvariantCulture;
                        ajustes[c[0] + "|" + c[1] + "|" + c[2]] = new Vector3(float.Parse(c[3], inv), float.Parse(c[4], inv), float.Parse(c[5], inv));
                    }
                return ajustes;
            }
        }
        // Solo para calcular los ajustes: guarda cada pieza suelta antes de combinar.
        public static List<(Transform hueso, int n, Mesh malla, Matrix4x4 local)> Registro;

        public Transform Apoyo(Transform hueso, Vector3 pos)
        {
            var a = KitDeEnemigo.Nodo(hueso, "Apoyo" + apoyos.Count, pos);
            apoyos.Add(a); Puntas.Add(a); return a;
        }
        public Transform Punta(Transform hueso, Vector3 pos)
        {
            var a = KitDeEnemigo.Nodo(hueso, "Punta" + Puntas.Count, pos);
            Puntas.Add(a); return a;
        }

        void Cerrar()
        {
            if (Registro != null)
                foreach (var par in pendientes)
                    for (int i = 0; i < par.Value.Count; i++) Registro.Add((par.Key, i, par.Value[i].Value.mesh, par.Value[i].Value.transform));
            foreach (var par in pendientes)
            {
                string clave = Ficha.Id + ":" + Ficha.Alto + ":" + par.Key.name;
                var colores = new List<int>();
                foreach (var p in par.Value) if (!colores.Contains(p.Key)) colores.Add(p.Key);
                colores.Sort();
                if (!combinadas.TryGetValue(clave, out var malla) || malla == null)
                {
                    var subs = new CombineInstance[colores.Count];
                    for (int i = 0; i < colores.Count; i++)
                    {
                        var grupo = new List<CombineInstance>();
                        foreach (var p in par.Value) if (p.Key == colores[i]) grupo.Add(p.Value);
                        var m = new Mesh(); m.CombineMeshes(grupo.ToArray(), true, true);
                        subs[i] = new CombineInstance { mesh = m, transform = Matrix4x4.identity };
                    }
                    malla = new Mesh { name = clave };
                    malla.CombineMeshes(subs, false, false);
                    malla.RecalculateBounds();
                    foreach (var s in subs) { if (Application.isPlaying) UnityEngine.Object.Destroy(s.mesh); else UnityEngine.Object.DestroyImmediate(s.mesh); }
                    combinadas[clave] = malla;
                }
                var go = par.Key.gameObject;
                go.AddComponent<MeshFilter>().sharedMesh = malla;
                var r = go.AddComponent<MeshRenderer>();
                var mats = new Material[colores.Count];
                for (int i = 0; i < colores.Count; i++)
                    mats[i] = Formas.Material(colores[i] < Ficha.Colores.Length ? Ficha.Colores[colores[i]] : Ficha.Colores[0]);
                r.sharedMaterials = mats;
                if (SP.Presentation.LuzLegible.SinSondas) r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                renderers.Add(r); locales.Add(malla.bounds);
                for (int i = 0; i < malla.subMeshCount; i++) Triangulos += (int)malla.GetIndexCount(i) / 3;
            }
            pendientes.Clear();
            foreach (var h in huesos) { reposoPos.Add(h.localPosition); reposoRot.Add(h.localRotation); }
            mezclaPos = new Vector3[huesos.Count]; mezclaRot = new Quaternion[huesos.Count];
            Posar(SP.Vida.Clips.Quieto, 0f, 0f);
            var caja = Caja_();
            if ((Ficha.Esqueleto == Esqueleto.Pez || Ficha.Esqueleto == Esqueleto.Radial) && apoyos.Count == 0 || Ficha.Esqueleto == Esqueleto.Pez)
            { alzado = Mathf.Max(0f, -caja.min.y); if (alzado > 0f) { Posar(SP.Vida.Clips.Quieto, 0f, 0f); caja = Caja_(); } }
            Alto = caja.max.y - Mathf.Min(0f, caja.min.y);
            Largo = caja.size.z;
            Radio = Mathf.Max(0.05f, Mathf.Max(caja.size.x, caja.size.z) * 0.5f);
        }

        // Caja del cuerpo posado, en el espacio de Raiz.
        public Bounds Caja_()
        {
            var aRaiz = Raiz.worldToLocalMatrix;
            var min = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue); var max = -min;
            for (int i = 0; i < renderers.Count; i++)
            {
                var m = aRaiz * renderers[i].transform.localToWorldMatrix; var b = locales[i];
                for (int k = 0; k < 8; k++)
                {
                    var q = m.MultiplyPoint3x4(b.center + Vector3.Scale(b.extents, new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1)));
                    min = Vector3.Min(min, q); max = Vector3.Max(max, q);
                }
            }
            var r = new Bounds(); r.SetMinMax(min, max); return r;
        }

        // ------------------------------------------------------------ animacion
        public float Duracion(string clip) =>
            clip == SP.Vida.Clips.Atacar ? SegundosDeAtaque : clip == SP.Vida.Clips.Dano ? SegundosDeDano : clip == SP.Vida.Clips.Morir ? SegundosDeMuerte : 0f;

        void Restablecer()
        {
            for (int i = 0; i < huesos.Count; i++) { huesos[i].localPosition = reposoPos[i]; huesos[i].localRotation = reposoRot[i]; }
            Modelo.localPosition = new Vector3(0f, alzado, 0f); Modelo.localRotation = Quaternion.identity;
        }

        public void Posar(string clip, float t, float metros)
        {
            Restablecer();
            var p = Postura; p.Limpiar(this);
            if (clip == Ficha.ClipPropio)
            {
                Armazon.Base(this, SP.Vida.Clips.Quieto, t, 0f, p);
                Familia.Gesto(Ficha, clip, t, p);
            }
            else
            {
                Armazon.Base(this, clip, t, metros, p);
                Familia.Matiz(Ficha, clip, t, metros, p);
            }
            Armazon.Aplicar(this, p);
            for (int i = 0; i < p.Extra.Length; i++)
            {
                if (p.Extra[i] != Vector3.zero) huesos[i].localRotation *= Quaternion.Euler(p.Extra[i]);
                if (p.Mover[i] != Vector3.zero) huesos[i].localPosition += p.Mover[i];
            }
            Array.Copy(p.Apoyado, Apoyado, Postura.MaxPies);
            if (clip == SP.Vida.Clips.Morir) Tumbar(t);
        }

        // Al morir el cuerpo se vuelca y queda apoyado.
        void Tumbar(float t)
        {
            float k = Mathf.Clamp01(t / (SegundosDeMuerte * 0.8f)); k *= k;
            float grados = Ficha.Esqueleto == Esqueleto.Cadena ? 170f : Ficha.Esqueleto == Esqueleto.Artropodo ? 165f :
                Ficha.Esqueleto == Esqueleto.Pez && Ficha.Marcha != "paso" ? 175f : Ficha.Esqueleto == Esqueleto.Radial ? 25f : 88f;
            Modelo.localRotation = Quaternion.AngleAxis(grados * k, Vector3.forward);
            float min = Caja_().min.y;
            Modelo.localPosition = new Vector3(0f, alzado - min * k, 0f);
            for (int i = 0; i < Postura.MaxPies; i++) Apoyado[i] = false;
        }

        public float MaxGiro = 180f;   // tope de giro por hueso y por llamada: el controlador lo ajusta para que no haya saltos de pose

        public void Mezclar(string clip, float t, float metros, float peso)
        {
            peso = Mathf.Clamp01(peso);
            if (peso >= 1f && MaxGiro >= 180f) { Posar(clip, t, metros); return; }
            for (int i = 0; i < huesos.Count; i++) { mezclaPos[i] = huesos[i].localPosition; mezclaRot[i] = huesos[i].localRotation; }
            mezclaModeloPos = Modelo.localPosition; mezclaModeloRot = Modelo.localRotation;
            Posar(clip, t, metros);
            for (int i = 0; i < huesos.Count; i++)
            {
                huesos[i].localPosition = Vector3.Lerp(mezclaPos[i], huesos[i].localPosition, peso);
                huesos[i].localRotation = Quaternion.RotateTowards(mezclaRot[i], Quaternion.Slerp(mezclaRot[i], huesos[i].localRotation, peso), MaxGiro);
            }
            Modelo.localPosition = Vector3.Lerp(mezclaModeloPos, Modelo.localPosition, peso);
            Modelo.localRotation = Quaternion.Slerp(mezclaModeloRot, Modelo.localRotation, peso);
        }
    }
}
