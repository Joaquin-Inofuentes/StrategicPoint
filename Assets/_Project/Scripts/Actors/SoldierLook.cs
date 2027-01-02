using UnityEngine;
using SP.Combat;

namespace SP.Actors
{
    // Viste al soldado segun su clase: cambia la malla del SkinnedMeshRenderer
    // por la variante armada por SoldierVariantBuilder (mismo esqueleto, mismo
    // Animator), le pone el material del trimsheet (teñido de rojo si es
    // enemigo) y le da el loadout de la clase.
    //
    // Se aplica en Start (no en Awake): asi corre despues de Soldier.Configure,
    // que los spawners llaman recien instanciado.
    [DisallowMultipleComponent]
    public class SoldierLook : MonoBehaviour
    {
        public bool Aplicado { get; private set; }
        public string Clase { get; private set; }

        static Material matAliado, matEnemigo;

        void Start() { if (!Aplicado) Aplicar(); }   // el reclutado ya viene vestido y armado por FabricaDeSoldados

        // La ruta se arma una vez por malla: se lo viste en cada reclutamiento.
        static readonly System.Collections.Generic.Dictionary<string, string> rutas = new System.Collections.Generic.Dictionary<string, string>();
        static string RutaDeMalla(string malla)
        {
            if (!rutas.TryGetValue(malla, out var r)) rutas[malla] = r = "Soldados/Mesh_" + malla;
            return r;
        }

        public void Aplicar()
        {
            var s = GetComponent<Soldier>();
            if (s == null) return;
            var def = SoldierClasses.Para(s);
            Clase = def.Nombre;

            var smr = GetComponentInChildren<SkinnedMeshRenderer>(true);
            var malla = SP.Core.RecursosCache.Cargar<Mesh>(RutaDeMalla(def.Malla));
            if (smr != null && malla != null)
            {
                var mat = MaterialDe(s.Role == RoleType.Civilian ? SP.Tropa.PaletaDeTropa.Civil : def.Paleta);
                smr.sharedMesh = malla;
                if (mat != null) smr.sharedMaterial = mat;
                smr.localBounds = malla.bounds;
            }

            var w = s.Weapon;
            if (w != null && def.Loadout.Length > 0)
            {
                w.Loadout.Clear();
                w.Loadout.AddRange(def.Loadout);
                w.EquipFromLoadout(0);
            }
            if (s.Role == RoleType.Civilian || def.Nombre == "PERRO") OcultarArma();
            if (def.Nombre == "PERRO" && smr != null) smr.enabled = false;   // el perro lleva su propio modelo (PerroEnemigo)
            if (def.Enemigo && def.Nombre != "PERRO" && s.Role != RoleType.Civilian) PonerInsignias(gameObject);
            Aplicado = true;
        }

        public static Material MaterialDe(SP.Tropa.PaletaDeTropa paleta)
        {
            if (matAliado == null) matAliado = SP.Core.RecursosCache.Cargar<Material>("Soldados/MAT_Trimsheet_Aliado");
            if (matEnemigo == null) matEnemigo = SP.Core.RecursosCache.Cargar<Material>("Soldados/MAT_Trimsheet_Enemigo");
            switch (paleta)
            {
                case SP.Tropa.PaletaDeTropa.Asalto: return MaterialAsalto();
                case SP.Tropa.PaletaDeTropa.Medico: return MaterialMedico();
                case SP.Tropa.PaletaDeTropa.Francotirador: return MaterialFrancotirador();
                case SP.Tropa.PaletaDeTropa.Enemigo: return MaterialEnemigoVisible();
                case SP.Tropa.PaletaDeTropa.Pesado: return MaterialPesado();
                case SP.Tropa.PaletaDeTropa.Escudero: return MaterialEscudero();
                case SP.Tropa.PaletaDeTropa.Civil: return MaterialCivil();
                default: return MaterialAliado();
            }
        }

        // R17 2.4: insignia del bando. Dos cubos emisivos rojos (brazal en LeftUpperArm, franja sobre el casco en Head), independientes del UV del
        // trimsheet. Material unico estatico compartido, sin collider, layer 2, sin sombra. Idempotente (si ya estan, no duplica).
        public const string NombreInsigniaBrazal = "R17_Insignia_Brazal";
        public const string NombreInsigniaCasco = "R17_Insignia_Casco";
        static Material matInsignia;
        public static Material MaterialInsignia => matInsignia;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetEstaticos()
        {
            matInsignia = null; matEnemigoVisible = null; matEscudero = null; matAliado = null; matEnemigo = null; matAliadoTenido = null;
            matMedico = null; matAsalto = null; matFrancotirador = null; matPesado = null; matCivil = null;
            paletaDeEscudero = PaletaPorDefecto; for (int i = 0; i < matEscuderoPorPaleta.Length; i++) matEscuderoPorPaleta[i] = null;
        }

        static Material ObtenerMaterialInsignia()
        {
            if (matInsignia != null) return matInsignia;
            var sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/Lit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            if (sh == null) return null;
            matInsignia = new Material(sh) { name = "MAT_R17_Insignia" };
            var rojo = new Color(1.0f, 0.12f, 0.06f);
            if (matInsignia.HasProperty("_BaseColor")) matInsignia.SetColor("_BaseColor", rojo * 1.4f);
            if (matInsignia.HasProperty("_Color")) matInsignia.SetColor("_Color", rojo * 1.4f);
            if (matInsignia.HasProperty("_EmissionColor")) { matInsignia.EnableKeyword("_EMISSION"); matInsignia.SetColor("_EmissionColor", rojo * 1.4f); }
            return matInsignia;
        }

        public static void PonerInsignias(GameObject cuerpo)
        {
            var anim = cuerpo.GetComponentInChildren<Animator>(true);
            if (anim == null || !anim.isHuman) return;
            PonerInsignia(anim.GetBoneTransform(HumanBodyBones.LeftUpperArm), NombreInsigniaBrazal, new Vector3(0.08f, 0.10f, 0.10f), Vector3.zero);
            PonerInsignia(anim.GetBoneTransform(HumanBodyBones.Head), NombreInsigniaCasco, new Vector3(0.22f, 0.03f, 0.18f), new Vector3(0f, 0.12f, 0f));
        }

        static void PonerInsignia(Transform hueso, string nombre, Vector3 tamano, Vector3 posLocal)
        {
            if (hueso == null || hueso.Find(nombre) != null) return;
            var mat = ObtenerMaterialInsignia();
            if (mat == null) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            var col = go.GetComponent<Collider>();
            if (col != null) SP.Core.Decorado.SinColision(col);
            go.layer = 2;
            var t = go.transform;
            t.SetParent(hueso, false);
            t.localPosition = posLocal;
            t.localRotation = Quaternion.identity;
            // El hueso puede llevar escala (el pesado se ensancha): se compensa para que la insignia mida lo pedido en el mundo.
            var ls = hueso.lossyScale;
            t.localScale = new Vector3(tamano.x / Mathf.Max(0.0001f, ls.x), tamano.y / Mathf.Max(0.0001f, ls.y), tamano.z / Mathf.Max(0.0001f, ls.z));
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        // Bugs #168/#175 ("sigo sin ver al enemigo"): de noche el trimsheet rojo oscuro se pierde contra el fondo. En vez de iluminar al que
        // dispara (luz que quedaba sobre el cadaver, bug #176) el enemigo lleva un brillo propio tenue: se lo distingue siempre, sin luces sueltas.
        static Material matEnemigoVisible;
        static Material MaterialEnemigoVisible()
        {
            if (matEnemigoVisible != null) return matEnemigoVisible;
            if (matEnemigo == null) return null;
            matEnemigoVisible = new Material(matEnemigo) { name = "MAT_Trimsheet_Enemigo_Brillo" };
            Teñir(matEnemigoVisible, TinteEnemigo);
            // Etapa A del rediseño de objetivos: el tinte rojo multiplicaba un trimsheet azul/verde y a 10 m el enemigo
            // se leia igual que el aliado. Los azules y verdes pasan a rojo oxido oscuro en una copia de la textura.
            if (matEnemigoVisible.HasProperty("_BaseMap") && matEnemigoVisible.GetTexture("_BaseMap") is Texture2D txE)
            {
                var oxido = AzulYVerdeAOxido(txE);
                if (oxido != null) { matEnemigoVisible.SetTexture("_BaseMap", oxido); Teñir(matEnemigoVisible, new Color(1f, 0.72f, 0.62f)); }   // R17 2.4: tinte mas saturado (antes 1,0.78,0.7)
            }
            if (matEnemigoVisible.HasProperty("_EmissionColor"))
            {
                matEnemigoVisible.EnableKeyword("_EMISSION");
                // Bug #194 ("se rompieron las esteticas de los enemigos"): un brillo plano los dejaba como una silueta lisa. La emision usa la
                // MISMA textura del trimsheet (aclara el dibujo sin borrarlo) y un color tenue.
                if (matEnemigoVisible.HasProperty("_BaseMap") && matEnemigoVisible.GetTexture("_BaseMap") != null && matEnemigoVisible.HasProperty("_EmissionMap"))
                    matEnemigoVisible.SetTexture("_EmissionMap", matEnemigoVisible.GetTexture("_BaseMap"));
                // Acento rojo tenue (antes gris): la familia calida se lee tambien de noche.
                matEnemigoVisible.SetColor("_EmissionColor", new Color(0.42f, 0.08f, 0.05f));   // R17 2.4: antes (0.30,0.06,0.04); tope 0,5 por canal
                matEnemigoVisible.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            return matEnemigoVisible;
        }

        // Pedido de pulido: "distinguir enemigos de aliados, mejorar el codigo de colores". Un solo criterio: ALIADO = frio (azul),
        // ENEMIGO = calido (rojo). Se multiplica sobre el trimsheet, asi no se pierde el dibujo de cada clase.
        public static readonly Color TinteAliado = new Color(0.30f, 0.62f, 1.00f);
        public static readonly Color TinteEnemigo = new Color(1.00f, 0.30f, 0.24f);

        static void Teñir(Material m, Color c)
        {
            if (m == null) return;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
            if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        }

        static Texture2D RojoAAzul(Texture2D src)
        {
            if (!Application.isPlaying) return null;
            var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var previa = RenderTexture.active;
            Texture2D res;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                res = new Texture2D(src.width, src.height, TextureFormat.RGBA32, true) { name = src.name + "_Aliado", hideFlags = HideFlags.HideAndDontSave };
                res.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
            }
            finally { RenderTexture.active = previa; RenderTexture.ReleaseTemporary(rt); }
            var px = res.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                var p = px[i];
                if (p.r > 70 && p.r > p.g * 1.5f && p.r > p.b * 1.5f) { byte r = p.r; p.r = p.b; p.b = r; px[i] = p; }
                // El verde militar (casco, pantalon) tambien pasa a azul: aliado y enemigo vestian el mismo verde.
                else if (p.g > 40 && p.g > p.r * 1.15f && p.g > p.b * 1.15f) { byte g = p.g; p.g = p.b; p.b = g; px[i] = p; }
            }
            res.SetPixels32(px);
            res.Apply(true, false);
            return res;
        }

        // Copia del trimsheet para el enemigo: lo azul o verde se vuelve rojo oxido oscuro (la luminosidad se conserva, asi
        // el dibujo de cada clase sigue legible); los rojos y los neutros (negro, blanco) quedan como estan.
        static Texture2D AzulYVerdeAOxido(Texture2D src)
        {
            var copia = LeerCopia(src, "_Enemigo");
            if (copia == null) return null;
            var px = copia.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                var p = px[i];
                bool azul = p.b > 40 && p.b > p.r * 1.15f && p.b >= p.g;
                bool verde = p.g > 40 && p.g > p.r * 1.15f && p.g > p.b;
                if (!azul && !verde) continue;
                float lum = (0.3f * p.r + 0.59f * p.g + 0.11f * p.b) / 255f;
                p.r = (byte)Mathf.Clamp(lum * 255f * 1.5f, 0f, 255f);
                p.g = (byte)Mathf.Clamp(lum * 255f * 0.42f, 0f, 255f);
                p.b = (byte)Mathf.Clamp(lum * 255f * 0.34f, 0f, 255f);
                px[i] = p;
            }
            copia.SetPixels32(px);
            copia.Apply(true, false);
            return copia;
        }

        static Texture2D LeerCopia(Texture2D src, string sufijo)
        {
            if (!Application.isPlaying) return null;
            var rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var previa = RenderTexture.active;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                var res = new Texture2D(src.width, src.height, TextureFormat.RGBA32, true) { name = src.name + sufijo, hideFlags = HideFlags.HideAndDontSave };
                res.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
                return res;
            }
            finally { RenderTexture.active = previa; RenderTexture.ReleaseTemporary(rt); }
        }

        static Material matAliadoTenido;
        static Material MaterialAliado()
        {
            if (matAliadoTenido != null) return matAliadoTenido;
            if (matAliado == null) return null;
            matAliadoTenido = new Material(matAliado) { name = "MAT_Trimsheet_Aliado_Azul" };
            Teñir(matAliadoTenido, TinteAliado);
            // Los rojos del trimsheet (camisa de Kes) se confundian con el enemigo: se cambian rojo<->azul en una copia de la textura.
            if (matAliadoTenido.HasProperty("_BaseMap") && matAliadoTenido.GetTexture("_BaseMap") is Texture2D tx)
            {
                var azul = RojoAAzul(tx);
                if (azul != null) matAliadoTenido.SetTexture("_BaseMap", azul);
            }
            // Brillo frio tenue (el mismo recurso que ya usa el enemigo, pero azul): de noche el aliado se lee azul aunque vista rojo.
            if (matAliadoTenido.HasProperty("_EmissionColor"))
            {
                matAliadoTenido.EnableKeyword("_EMISSION");
                if (matAliadoTenido.HasProperty("_BaseMap") && matAliadoTenido.GetTexture("_BaseMap") != null && matAliadoTenido.HasProperty("_EmissionMap"))
                    matAliadoTenido.SetTexture("_EmissionMap", matAliadoTenido.GetTexture("_BaseMap"));
                matAliadoTenido.SetColor("_EmissionColor", new Color(0.05f, 0.14f, 0.34f));
                matAliadoTenido.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            }
            return matAliadoTenido;
        }

        // Bug #270 ("el material se rompio, al soldado le falta algo"): con el tinte azul pleno el uniforme blanco del medico quedaba un azul lavado
        // y las cruces se perdian. El medico lleva un tinte mas suave: blanco azulado con las cruces azules bien marcadas.
        static Material matMedico;
        static Material MaterialMedico()
        {
            if (matMedico != null) return matMedico;
            var baseAzul = MaterialAliado();
            if (baseAzul == null) return null;
            matMedico = new Material(baseAzul) { name = "MAT_Trimsheet_Aliado_Medico" };
            Teñir(matMedico, new Color(0.78f, 0.88f, 1.00f));
            if (matMedico.HasProperty("_EmissionColor")) matMedico.SetColor("_EmissionColor", new Color(0.02f, 0.05f, 0.12f));
            return matMedico;
        }

        // Asalto y francotirador se confundian (mismo azul, solo cambiaba la malla) y la version por familias de color los dejo como dos
        // manchas lisas ("se ve medio roto"). El trimsheet es una paleta de 8x8 celdas de 128 px y cada pieza del soldado usa UNA celda
        // (uniforme, chaleco/casco, pantalon, correaje...): en vez de teñir pixeles se cambia el color de las celdas de cada clase en una copia
        // de la paleta. Asi cada pieza conserva su color propio y la silueta se lee: ASALTO = uniforme azul vivo con chaleco/casco dorado,
        // FRANCOTIRADOR = musgo oscuro con capucha casi negra. Los dos llevan correaje azul claro (identifica al bando aliado).
        // La celda c = columna + 8 * fila contando desde ABAJO (igual que el UV y que Texture2D.GetPixels).
        static Material matAsalto, matFrancotirador;
        static readonly Color AzulBando = new Color(0.30f, 0.65f, 1.00f);
        static Material MaterialPorCeldas(ref Material cache, string nombre, (int celda, Color color)[] celdas, Color emision)
        {
            if (cache != null) return cache;
            if (matAliado == null) return null;
            cache = new Material(matAliado) { name = nombre };
            Teñir(cache, Color.white);
            if (matAliado.HasProperty("_BaseMap") && matAliado.GetTexture("_BaseMap") is Texture2D tx)
            {
                var copia = LeerCopia(tx, "_" + nombre);
                if (copia != null)
                {
                    int lado = copia.width / 8;
                    foreach (var (celda, color) in celdas)
                    {
                        int x0 = (celda % 8) * lado, y0 = (celda / 8) * lado;
                        var bloque = new Color[lado * lado];
                        for (int i = 0; i < bloque.Length; i++) bloque[i] = color;
                        copia.SetPixels(x0, y0, lado, lado, bloque);
                    }
                    copia.Apply(true, false);
                    cache.SetTexture("_BaseMap", copia);
                    if (cache.HasProperty("_MainTex")) cache.SetTexture("_MainTex", copia);
                    // Brillo tenue con la misma paleta (de noche no se apaga a negro): proporcional a cada color, sin teñir todo parejo.
                    if (cache.HasProperty("_EmissionMap")) cache.SetTexture("_EmissionMap", copia);
                }
            }
            if (cache.HasProperty("_EmissionColor")) { cache.EnableKeyword("_EMISSION"); cache.SetColor("_EmissionColor", emision); cache.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            return cache;
        }
        static Material MaterialAsalto() => MaterialPorCeldas(ref matAsalto, "MAT_Trimsheet_Aliado_Asalto", new[]
        {
            (8, new Color(0.15f, 0.40f, 0.90f)),    // uniforme: azul vivo
            (52, new Color(0.94f, 0.72f, 0.18f)),   // chaleco y casco: dorado
            (19, new Color(0.13f, 0.17f, 0.26f)),   // pantalon: azul pizarra
            (32, AzulBando), (33, AzulBando),       // correaje de bando
        }, new Color(0.22f, 0.22f, 0.26f));
        // Pesado (2026-11-13): violeta profundo con chaleco/casco de acero casi negro y correaje magenta; ya no se parece a un enemigo comun (rojo) ni a un aliado (azul).
        static Material matPesado, matEscudero;
        static Material MaterialPesado() => MaterialPorCeldas(ref matPesado, "MAT_Trimsheet_Pesado", new[]
        {
            // Mesh_Pesado usa sus propias celdas (medidas por altura de los vertices): 12 torso y brazos, 34 piernas, 25 chaleco, 24 casco, 38/1 correaje y botas
            (12, new Color(0.45f, 0.13f, 0.72f)),   // uniforme: violeta
            (34, new Color(0.19f, 0.08f, 0.30f)),   // pantalon: violeta oscuro
            (25, new Color(0.13f, 0.11f, 0.18f)),   // chaleco blindado: acero casi negro
            (24, new Color(0.17f, 0.15f, 0.22f)),   // casco
            (38, new Color(0.10f, 0.09f, 0.13f)),   // guantes y correaje
            (1, new Color(0.14f, 0.09f, 0.20f)),    // botas y piezas varias
            (28, new Color(0.95f, 0.15f, 0.62f)), (29, new Color(0.95f, 0.15f, 0.62f)), (46, new Color(0.95f, 0.15f, 0.62f)), (60, new Color(0.30f, 0.12f, 0.45f)),   // correaje de bando: magenta
        }, new Color(0.16f, 0.04f, 0.26f));
        // Escudero (2026-11-13; R17 2.5: uniforme gris acero claro): casco y chaleco plateados (antidisturbios).
        // R19 punto 5 ("Contraste enemigo escudo"): gris sobre hormigon gris y sin el rojo de bando en el cuerpo (#990q: el tipo de menor contraste).
        // Principio: contraste INTERNO (una zona muy clara, una muy oscura y un acento rojo saturado) dentro de la familia de color enemiga, sin azul
        // (codigo aliado) ni dorado/amarillo (asalto aliado). Tres candidatas conmutables para elegir por medicion (Bug994i); gana la de mayor dE minima.
        //   A "antidisturbios" (default): uniforme carmesi oscuro, casco/chaleco blanco hueso, pantalon negro, correaje rojo vivo.
        //   B la de la R17 (gris/plata/amarillo), solo con el escudo nuevo.
        //   C negro + blanco + rojo.
        public enum Paleta { A_Antidisturbios = 0, B_R17 = 1, C_NegroBlancoRojo = 2, D_Claro = 3, E_ClaroPlacaNaranja = 4, F_Naranja = 5 }
        //   D claro (hueso/blanco/negro/rojo, placa hueso), E = D con placa NARANJA de seguridad y chevrones negros, F naranja con placa hueso.
        // Medicion #994q (2026-11-27, 12 tomas por paleta, objetivos 1-3, frente y espalda, mismos escuderos para todas):
        //   A dE med 32,2 min 21,7 ratio 1,44 sep comun/pesado/aliado 21,9/21,3/26,4 · B 34,3/23,5/1,53 · C 34,4/25,1/1,53 · D 36,5/19,5/2,47
        //   E 50,1/32,9/2,19 sep 37,3/33,2/55,5 · F 36,5/24,7/2,26. Gana E (mayor dE minima y la unica que pasa todos los umbrales de #994i).
        // Por que: de frente el escudo es la mitad de la silueta; oscuro (A/B/C) se pierde de noche y queda cerca del oxido del comun; claro (D) se
        // pierde contra el hormigon al sol. El naranja saturado se despega de ambos (croma) sin pisar azul/dorado aliado ni violeta del pesado.
        public const Paleta PaletaPorDefecto = Paleta.E_ClaroPlacaNaranja;
        static Paleta paletaDeEscudero = PaletaPorDefecto;
        static readonly Material[] matEscuderoPorPaleta = new Material[6];   // un material compartido por candidata (cambiar no destruye nada: R4)
        // Estatico de prueba (Bug994i): cambia la paleta de los escuderos que se vistan desde ahora; para los vivos, volver a llamar Aplicar().
        public static Paleta PaletaDeEscudero
        {
            get => paletaDeEscudero;
            set { paletaDeEscudero = value; matEscudero = null; }
        }
        // Color de los cubos de la desintegracion del escudero (RetiroDeEnemigosCaidos): el tono dominante de su paleta.
        public static Color ColorDeCubosEscudero =>
            paletaDeEscudero == Paleta.B_R17 ? new Color(0.62f, 0.65f, 0.70f) :
            paletaDeEscudero == Paleta.C_NegroBlancoRojo ? new Color(0.88f, 0.88f, 0.88f) :
            paletaDeEscudero == Paleta.D_Claro || paletaDeEscudero == Paleta.E_ClaroPlacaNaranja ? new Color(0.86f, 0.84f, 0.78f) :
            paletaDeEscudero == Paleta.F_Naranja ? new Color(0.95f, 0.45f, 0.08f) :
            new Color(0.72f, 0.09f, 0.07f);
        // Escudo segun la paleta (lo lee EnemigoEscudero al armar y al repintar). A, B y C: placa gunmetal con chevrones blancos (plan 3.5);
        // D "claro": placa hueso con chevrones negros (silueta clara: se despega de la sala oscura y del oxido del enemigo comun).
        static bool PlacaClara => paletaDeEscudero == Paleta.D_Claro || paletaDeEscudero == Paleta.F_Naranja;
        public static Color ColorDePlacaEscudero => PlacaClara ? new Color(0.84f, 0.82f, 0.76f) : paletaDeEscudero == Paleta.E_ClaroPlacaNaranja ? new Color(0.95f, 0.42f, 0.06f) : new Color(0.10f, 0.11f, 0.13f);
        public static Color EmisionDePlacaEscudero => PlacaClara ? new Color(0.12f, 0.12f, 0.11f) : paletaDeEscudero == Paleta.E_ClaroPlacaNaranja ? new Color(0.30f, 0.12f, 0.01f) : Color.black;
        public static Color ColorDeChevronEscudero => PlacaClara || paletaDeEscudero == Paleta.E_ClaroPlacaNaranja ? new Color(0.06f, 0.06f, 0.07f) : new Color(0.92f, 0.92f, 0.92f);
        public static Material MaterialDelEscuderoActual => MaterialEscudero();   // para el check de paletas (Bug994q)
        static Material MaterialEscudero()
        {
            int i = (int)paletaDeEscudero;
            if (matEscuderoPorPaleta[i] == null) matEscudero = null;
            else return matEscudero = matEscuderoPorPaleta[i];
            switch (paletaDeEscudero)
            {
                case Paleta.B_R17:
                    MaterialPorCeldas(ref matEscudero, "MAT_Trimsheet_Escudero_B", new[]
                    {
                        (8, new Color(0.38f, 0.40f, 0.45f)), (10, new Color(0.38f, 0.40f, 0.45f)), (12, new Color(0.38f, 0.40f, 0.45f)),   // uniforme: gris acero claro
                        (52, new Color(0.80f, 0.84f, 0.88f)),   // casco y chaleco: plata
                        (19, new Color(0.09f, 0.10f, 0.12f)),   // pantalon: negro
                        (32, new Color(0.95f, 0.75f, 0.1f)), (33, new Color(0.95f, 0.75f, 0.1f)),     // correaje: amarillo
                    }, new Color(0.16f, 0.07f, 0.07f));
                    break;
                case Paleta.C_NegroBlancoRojo:
                    MaterialPorCeldas(ref matEscudero, "MAT_Trimsheet_Escudero_C", new[]
                    {
                        (8, new Color(0.07f, 0.07f, 0.08f)), (10, new Color(0.07f, 0.07f, 0.08f)), (12, new Color(0.07f, 0.07f, 0.08f)),   // uniforme: negro
                        (52, new Color(0.92f, 0.92f, 0.92f)),   // casco y chaleco: blanco
                        (19, new Color(0.05f, 0.05f, 0.06f)),   // pantalon: negro
                        (32, new Color(0.95f, 0.10f, 0.06f)), (33, new Color(0.95f, 0.10f, 0.06f)),   // correaje: rojo vivo
                    }, new Color(0.20f, 0.03f, 0.03f));
                    break;
                case Paleta.F_Naranja:
                    MaterialPorCeldas(ref matEscudero, "MAT_Trimsheet_Escudero_F", new[]
                    {
                        (8, new Color(0.95f, 0.45f, 0.08f)), (10, new Color(0.95f, 0.45f, 0.08f)), (12, new Color(0.95f, 0.45f, 0.08f)),   // uniforme: naranja de seguridad
                        (52, new Color(0.96f, 0.96f, 0.94f)),   // casco y chaleco: blanco
                        (19, new Color(0.06f, 0.06f, 0.07f)),   // pantalon: negro
                        (32, new Color(0.08f, 0.08f, 0.09f)), (33, new Color(0.08f, 0.08f, 0.09f)),   // correaje: negro
                    }, new Color(0.28f, 0.12f, 0.02f));
                    break;
                case Paleta.D_Claro:
                case Paleta.E_ClaroPlacaNaranja:
                    MaterialPorCeldas(ref matEscudero, "MAT_Trimsheet_Escudero_D", new[]
                    {
                        (8, new Color(0.86f, 0.84f, 0.78f)), (10, new Color(0.86f, 0.84f, 0.78f)), (12, new Color(0.86f, 0.84f, 0.78f)),   // uniforme: hueso claro
                        (52, new Color(0.96f, 0.96f, 0.94f)),   // casco y chaleco: blanco
                        (19, new Color(0.06f, 0.06f, 0.07f)),   // pantalon: negro
                        (32, new Color(0.95f, 0.12f, 0.08f)), (33, new Color(0.95f, 0.12f, 0.08f)),   // correaje: rojo vivo
                    }, new Color(0.26f, 0.24f, 0.22f));
                    break;
                default:
                    MaterialPorCeldas(ref matEscudero, "MAT_Trimsheet_Escudero", new[]
                    {
                        (8, new Color(0.50f, 0.06f, 0.06f)), (10, new Color(0.50f, 0.06f, 0.06f)), (12, new Color(0.50f, 0.06f, 0.06f)),   // uniforme: carmesi oscuro
                        (52, new Color(0.90f, 0.90f, 0.86f)),   // casco y chaleco: blanco hueso
                        (19, new Color(0.06f, 0.06f, 0.07f)),   // pantalon: negro
                        (32, new Color(0.95f, 0.12f, 0.08f)), (33, new Color(0.95f, 0.12f, 0.08f)),   // correaje: rojo vivo (antes amarillo, parecido al dorado aliado)
                    }, new Color(0.22f, 0.03f, 0.03f));
                    break;
            }
            matEscuderoPorPaleta[i] = matEscudero;
            return matEscudero;
        }
        static Material MaterialFrancotirador() => MaterialPorCeldas(ref matFrancotirador, "MAT_Trimsheet_Aliado_Francotirador", new[]
        {
            (10, new Color(0.20f, 0.31f, 0.17f)),   // uniforme: musgo
            (12, new Color(0.20f, 0.31f, 0.17f)),   // (el flanqueador usa la misma malla con otra celda de uniforme)
            (52, new Color(0.07f, 0.09f, 0.06f)),   // capucha / boina: casi negra
            (19, new Color(0.27f, 0.21f, 0.12f)),   // pantalon: tierra
            (32, AzulBando), (33, AzulBando),
        }, new Color(0.22f, 0.22f, 0.24f));

        static Material matCivil;
        static Material MaterialCivil()
        {
            if (matCivil != null) return matCivil;
            if (matAliado == null) return null;
            matCivil = new Material(matAliado) { name = "MAT_Civil" };
            var tinte = new Color(0.2f, 0.6f, 1.0f); // Azul claro para distinguirlo
            if (matCivil.HasProperty("_BaseColor")) matCivil.SetColor("_BaseColor", tinte);
            if (matCivil.HasProperty("_Color")) matCivil.SetColor("_Color", tinte);
            return matCivil;
        }

        // El civil no lleva arma: se apagan todos los modelos de arma del cuerpo.
        void OcultarArma()
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                if (r is SkinnedMeshRenderer) continue;
                r.enabled = false;
            }
        }
    }
}
