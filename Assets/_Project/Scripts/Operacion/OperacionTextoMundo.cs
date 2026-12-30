using UnityEngine;

namespace SP.Operacion
{
    // Los carteles del nivel son TextMesh. Con la fuente integrada el shader de texto (GUI/Text Shader) ignora la profundidad y las letras
    // de un cartel lejano se pintan encima de todo. Este material usa Sprites/Default (con prueba de profundidad) y toma la textura
    // de la fuente; como esa textura es dinamica (no se puede guardar en el .mat), se reasigna aca: en el editor y al jugar.
    [ExecuteAlways]
    public class OperacionTextoMundo : MonoBehaviour
    {
        public Material material;
        static Font fuente;

        void OnEnable()
        {
            // Jugando se trabaja sobre una copia: la textura de la fuente es dinamica y escribirla en el .mat versionado ensuciaba el repositorio
            // en cada corrida (sub08). En el editor no se toca el material: la textura va por bloque de propiedades en cada cartel.
            if (Application.isPlaying && material != null && (material.hideFlags & HideFlags.DontSave) == 0)
                material = new Material(material) { name = material.name, hideFlags = HideFlags.DontSave };
            Aplicar();
            if (Application.isPlaying) AsignarATodos();
            Font.textureRebuilt += AlReconstruir;
        }

        void OnDisable() { Font.textureRebuilt -= AlReconstruir; }

        // Al reconstruirse el atlas de la fuente (crece al pedir mas letras/tamanos) las letras de los carteles quedaban con las UV del atlas
        // viejo y se leian mezcladas en la build: se marca y, en el proximo Update, se regeneran las mallas de todos los TextMesh.
        bool regenerar; float regenerarHasta;
        void AlReconstruir(Font f) { Aplicar(); regenerar = true; texturasSucias = true; }
        bool texturasSucias = true;
        static MaterialPropertyBlock bloque;

        static readonly System.Collections.Generic.List<TextMesh> bufferTextos = new System.Collections.Generic.List<TextMesh>();
        void RegenerarMallas()
        {
            var todos = FindObjectsByType<TextMesh>(FindObjectsInactive.Exclude);
            bufferTextos.Clear(); bufferTextos.AddRange(todos);
            for (int i = 0; i < bufferTextos.Count; i++)
            {
                var tm = bufferTextos[i]; if (tm == null || string.IsNullOrEmpty(tm.text)) continue;
                var t = tm.text; tm.text = ""; tm.text = t;       // invalida la malla: se rearma con el atlas actual
            }
        }

        float proximaRevision;
        void Update()
        {
            if (Application.isPlaying && material != null && fuente != null && material.mainTexture != fuente.material.mainTexture) { Aplicar(); regenerar = true; }
            if (Application.isPlaying)
            {
                if (regenerarHasta == 0f) regenerarHasta = Time.unscaledTime + 6f;
                // los primeros segundos (el atlas se llena al cargar el nivel) se rearma cada ~1,5 s; despues solo si el atlas se reconstruyo.
                if (texturasSucias) { texturasSucias = false; AsignarATodos(); }
                if (regenerar || (Time.unscaledTime < regenerarHasta && Time.frameCount % 90 == 0)) { regenerar = false; RegenerarMallas(); }
            }
            // #112/#118: al jugar, TextMesh vuelve al material de la fuente (GUI/Text Shader, que ignora la profundidad) y las letras del piso
            // y los carteles se pintaban encima de todo. Se reasigna el material con prueba de profundidad a todos los TextMesh del mundo.
            if (Application.isPlaying && Time.unscaledTime >= proximaRevision)
            {
                proximaRevision = Time.unscaledTime + 3f;   // era 1 s: barre todos los TextMesh (incluidos inactivos) y reasigna material/bloque a cada uno
                AsignarATodos();
            }
        }

        public static int TextosCorregidos { get; private set; }
        public void AsignarATodos()
        {
            if (material == null) return;
            var todos = FindObjectsByType<TextMesh>(FindObjectsInactive.Include);
            for (int i = 0; i < todos.Length; i++)
            {
                var mr = todos[i].GetComponent<MeshRenderer>();
                if (mr == null) continue;
                // En el editor no se cambia el material de nadie (ensuciaria la escena): solo reciben textura los carteles que ya lo usan.
                if (!Application.isPlaying && mr.sharedMaterial != material) continue;
                if (mr.sharedMaterial != material) { mr.sharedMaterial = material; TextosCorregidos++; }
                // La textura se toma de la fuente de CADA TextMesh (en la build la fuente integrada del cartel no es la misma instancia que
                // la del material y las letras salian mezcladas): se la fija por renderer con un MaterialPropertyBlock.
                PonerTextura(mr, todos[i].font);
            }
        }

        void Aplicar()
        {
            if (material == null) return;
            if (fuente == null) fuente = SP.Presentation.FuentesBelicas.Para(0);
            if (fuente == null || fuente.material == null) return;
            if (Application.isPlaying) material.mainTexture = fuente.material.mainTexture;
            else AsignarATodos();   // en el editor solo pone texturas, ver abajo
        }

        static void PonerTextura(MeshRenderer mr, Font f)
        {
            if (f == null || f.material == null) return;
            if (bloque == null) bloque = new MaterialPropertyBlock();
            mr.GetPropertyBlock(bloque);
            var tex = f.material.mainTexture;
            if (tex == null || bloque.GetTexture("_MainTex") == tex) return;   // ya esta: no se vuelve a sucio el renderer en cada barrido
            bloque.SetTexture("_MainTex", tex);
            mr.SetPropertyBlock(bloque);
        }
    }
}
