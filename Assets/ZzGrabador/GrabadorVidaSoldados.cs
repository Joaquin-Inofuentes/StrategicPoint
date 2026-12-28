using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Vida;
using SP.Vida.Tropa;

// -bot vidasol -tipos <id|familia,...> -tsv <ruta>: cada tipo en Play real en el banco (quieto, caminar, correr, disparo,
// su hecho de arena, dano y muerte) con las reglas de animacion medidas en vivo. Una fila por tipo en el tsv.
public partial class Grabador
{
    const string CabeceraVida = "codigo\tid\tfamilia\terrores\tmetros\testados\tpie_min_cm\tdesliza_pct\tgiro_max_grados\tanticipacion_s\tdisparos\thecho\tdetalle\tmuerte\tms_medio\tresultado";

    int erroresDeTipo;
    void ContarErrores(string m, string pila, LogType t)
    {
        if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) erroresDeTipo++;
    }

    sealed class Medidor
    {
        public float pieMin = 9f, giroMax, deslizaSuma, deslizaMetros, metros;
        public readonly HashSet<string> estados = new HashSet<string>();
        public readonly HashSet<string> clips = new HashSet<string>();
        public float atacarDesde = -1f, anticipacion = -1f;
        public string dondeGira = "";
        Quaternion[] giros; readonly Vector3[] pies = new Vector3[2]; readonly bool[] apoyado = new bool[2];
        Vector3 antes; bool hay; string clipAntes, clipAnterior; float cambio, guinada;

        public void Cuadro(SoldadoVivo v, float dt, int disparos)
        {
            var c = v.Cuerpo; var rig = c.Rig;
            estados.Add(v.Conducta.Estado); clips.Add(v.Clip);
            var p = v.transform.position;
            float paso = 0f;
            if (hay) { var d = p - antes; d.y = 0f; paso = d.magnitude; if (paso < 1f) metros += paso; }
            antes = p;
            if (v.Clip == Clips.Atacar && atacarDesde < 0f) atacarDesde = Time.time;
            if (v.Clip != Clips.Atacar && disparos == 0) atacarDesde = -1f;
            if (disparos > 0 && anticipacion < 0f && atacarDesde >= 0f) anticipacion = Time.time - atacarDesde;
            if (v.Clip != clipAntes) { clipAnterior = clipAntes; clipAntes = v.Clip; cambio = 0f; }
            cambio += dt;
            bool vivo = v.Yo.Health.IsAlive;
            var huesos = c.Huesos;
            float guinadaAhora = v.transform.eulerAngles.y;
            if (giros == null) giros = new Quaternion[huesos.Count];
            for (int i = 0; i < huesos.Count; i++)
            {
                var q = huesos[i].localRotation;
                // Velocidad de giro llevada a 30 cuadros por segundo (regla 5).
                if (hay && vivo)
                {
                    float g = Quaternion.Angle(giros[i], q) / Mathf.Max(1f, dt * 30f);
                    if (g > 20f && Array.IndexOf(Environment.GetCommandLineArgs(), "-traza") >= 0)
                        Debug.Log($"[BOT] GIRO {huesos[i].name} {g:0} clip={v.Clip} hace={cambio:0.00} vel={v.Velocidad:0.0} guinada={Mathf.DeltaAngle(guinada, v.transform.eulerAngles.y):0} fase={c.FaseViva:0.00} rumbo={c.Rumbo.x:0.0},{c.Rumbo.z:0.0} cuadro={Time.frameCount} t={Time.time:0.00}");
                    if (g > giroMax) { giroMax = g; dondeGira = huesos[i].name + " " + clipAnterior + ">" + v.Clip + " " + cambio.ToString("0.00"); }
                }
                giros[i] = q;
            }
            // Caminata pareja = sin girar: en el cuadro en que el cuerpo ya esta dando la vuelta, los pies rotan con el.
            bool girando = Mathf.Abs(Mathf.DeltaAngle(guinada, guinadaAhora)) > 2f;
            guinada = guinadaAhora;
            for (int i = 0; i < 2; i++)
            {
                var pie = rig.Apoyos[i].position;
                float alto = pie.y - rig.Piso - rig.AlturaDeTobillo;
                if (vivo && v.Clip != Clips.Correr) pieMin = Mathf.Min(pieMin, alto);
                bool toca = alto < 0.035f;
                if (hay && v.MarchaEstable && !girando && toca && apoyado[i] && cambio > 0.35f)
                {
                    var d = pie - pies[i]; d.y = 0f;
                    deslizaSuma += d.magnitude; deslizaMetros += paso;
                }
                pies[i] = pie; apoyado[i] = toca;
            }
            hay = true;
        }
    }

    Camera camaraBanco; RotuloDeBanco rotuloBanco;
    LecturaTardia lectura;

    // La medicion se hace al final de LateUpdate, sobre la pose que se dibuja: antes de eso el juego puede haber escalado el cuerpo
    // (el golpe al recibir dano) sin que la correccion de cada cuadro haya corrido todavia.
    void Leer(Medidor m, SoldadoVivo v, float dt, int disparos)
    {
        if (lectura == null) lectura = camaraBanco.gameObject.AddComponent<LecturaTardia>();
        lectura.pendiente = () => m.Cuadro(v, dt, disparos);
    }

    void Encuadrar(Arena a, float dt)
    {
        var s = a.Sujeto.transform.position;
        var suma = Vector3.zero; int n = 0;
        foreach (var e in a.Enemigos) if (e != null) { suma += e.transform.position; n++; }
        foreach (var e in a.Aliados) if (e != null) { suma += e.transform.position; n++; }
        var hacia = n > 0 ? suma / n - s : Vector3.forward;
        hacia.y = 0f;
        float lejos = hacia.magnitude;
        hacia = lejos > 0.1f ? hacia / lejos : Vector3.forward;
        var lado = Vector3.Cross(Vector3.up, hacia);
        // Sin nadie mas: plano cercano de tres cuartos. Con otros: detras y al costado del sujeto, mirando hacia ellos.
        Vector3 destino, mira;
        if (n == 0) { destino = s + new Vector3(3.2f, 1.1f, 2.6f); mira = s + Vector3.up * 0.1f; }
        else
        {
            float d = Mathf.Clamp(3.6f + lejos * 0.16f, 3.6f, 9f);
            destino = s + lado * d * 0.85f - hacia * d * 0.55f + Vector3.up * (0.9f + d * 0.28f);
            mira = s + hacia * Mathf.Min(lejos * 0.4f, 8f);
        }
        var t = camaraBanco.transform;
        t.position = Vector3.Lerp(t.position, destino, 1f - Mathf.Exp(-4f * dt));
        t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(mira - t.position), 1f - Mathf.Exp(-6f * dt));
    }

    void Cartel(string texto)
    {
        if (rotuloBanco == null) rotuloBanco = camaraBanco.gameObject.AddComponent<RotuloDeBanco>();
        rotuloBanco.texto = texto;
    }

    IEnumerator VidaSoldados()
    {
        Fps = 20; Time.captureFramerate = Fps;
        var banco = BancoDeTropa.Actual;
        if (banco == null) { Log("ERROR: no esta el banco de tropa"); yield break; }
        camaraBanco = banco.Camara;
        var ruta = Arg("-tsv") ?? "play.tsv";
        var filtro = (Arg("-tipos") ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        var tipos = RepartoDeTropa.Catalogo.Todos.Where(f => filtro.Length == 0 || filtro.Contains(f.Id) || filtro.Contains(f.Familia)).ToList();
        Log("Vida soldados: " + tipos.Count + " tipos");
        if (Arg("-atlas") != null) { yield return Atlas(banco, tipos, Arg("-atlas"), Arg("-sinRotulos") != null); yield break; }
        Application.logMessageReceived += ContarErrores;
        foreach (var f in tipos)
        {
            yield return ProbarTipo(banco, f, ruta);
            if (cuadros / Fps >= tope) break;
        }
        Application.logMessageReceived -= ContarErrores;
    }

    IEnumerator Andar(Arena a, Medidor m, Vector3 destino, float velocidad, float topeS)
    {
        var s = a.Sujeto; var motor = s.Motor;
        float t = 0f;
        while (t < topeS)
        {
            var d = destino - s.transform.position; d.y = 0f;
            if (d.magnitude < 0.25f) break;
            motor.SetRunning(false);
            motor.SpeedMultiplier = 1f;
            motor.SpeedMultiplier = velocidad / Mathf.Max(0.1f, motor.MoveSpeed);
            motor.LookTowards(s.transform.position + d.normalized * 3f, Time.deltaTime);
            motor.Move(d.normalized, Time.deltaTime);
            yield return null;
            t += Time.deltaTime; a.Avanzar(Time.deltaTime); Leer(m, a.Vivo, Time.deltaTime, 0); Encuadrar(a, Time.deltaTime);
        }
        motor.SpeedMultiplier = 1f;
    }

    IEnumerator Quedarse(Arena a, Medidor m, float segundos)
    {
        float t = 0f;
        while (t < segundos)
        {
            yield return null;
            t += Time.deltaTime; a.Avanzar(Time.deltaTime);
            Leer(m, a.Vivo, Time.deltaTime, a.Vivo.Conducta.Arma.Disparos); Encuadrar(a, Time.deltaTime);
        }
    }

    IEnumerator ProbarTipo(BancoDeTropa banco, FichaDeSoldado f, string ruta)
    {
        erroresDeTipo = 0;
        UnityEngine.Random.InitState(12345);
        ObrasDeTropa.Limpiar();
        var a = new Arena(Vector3.zero, banco.prefabAliado, banco.prefabEnemigo);
        var m = new Medidor();
        HechoDeArena hecho = null; string error = null;
        try
        {
            a.PonerSujeto(f.Id, 0f, -6f);
            hecho = RepartoDeTropa.CrearClase(f.Id).Hecho();
        }
        catch (Exception e) { error = e.Message; Debug.LogException(e); }
        if (error != null)
        {
            a.Desmontar();
            EscribirFila(ruta, f, $"{f.Codigo}\t{f.Id}\t{f.Familia}\t{erroresDeTipo}\t0\t-\t0\t0\t0\t-\t0\tNO\t{error}\tNO\t0\tFALLA");
            yield break;
        }

        Log($"TIPO {f.Codigo} {f.Nombre}");
        camaraBanco.transform.position = new Vector3(4f, 2.4f, -2f);
        camaraBanco.transform.LookAt(a.Sujeto.transform.position);
        string titulo = $"{f.Codigo} {f.Indicativo} - {f.Nombre}\n{f.Rasgo}";
        SoldadoVivo.Costo.Reset();
        int cuadros0 = cuadros;

        Cartel(titulo + "\n> quieto");
        yield return Quedarse(a, m, 1.0f);
        Cartel(titulo + "\n> caminar");
        yield return Andar(a, m, a.P(0f, -1f), 1.2f, 6f);
        Cartel(titulo + "\n> correr");
        yield return Andar(a, m, a.P(0f, -6f), 5f, 3f);
        yield return Andar(a, m, a.P(0f, 0f), 5f, 3f);
        a.Sujeto.transform.rotation = Quaternion.identity;
        a.Vivo.Conducta.Estimular(Estimulo.Disparo, a.P(0f, 10f), 1f);
        Cartel(titulo + "\n> animacion propia: " + f.ClipPropio);
        float dur = Mathf.Clamp(a.Vivo.Cuerpo.Duracion(f.ClipPropio), 1.5f, 3.2f);
        for (float t = 0f; t < dur; t += Time.deltaTime)
        {
            a.Vivo.Pedir(f.ClipPropio);
            yield return null;
            a.Avanzar(Time.deltaTime); Leer(m, a.Vivo, Time.deltaTime, 0); Encuadrar(a, Time.deltaTime);
        }

        // Su hecho: el mismo escenario de la prueba de edicion, ahora en Play.
        Cartel(titulo + "\n> " + hecho.Texto);
        a.ReiniciarReloj();
        hecho.Montar(a);
        bool cumplido = false; float th = 0f;
        while (th < hecho.Segundos)
        {
            yield return null;
            th += Time.deltaTime; a.Avanzar(Time.deltaTime); hecho.Paso(a, Time.deltaTime);
            Leer(m, a.Vivo, Time.deltaTime, a.Vivo.Conducta.Arma.Disparos); Encuadrar(a, Time.deltaTime);
            if (Arg("-traza") != null && cuadros % Fps == 0) Log($"TRAZA {f.Id} t={th:0} pos={a.Sujeto.transform.position} estado={a.Vivo.Conducta.Estado} clip={a.Vivo.Clip} decide={a.Sujeto.Brain.GoapPuedeDecidir} cerebro={a.Sujeto.Brain.State} {hecho.Detalle(a)}");
            if (!cumplido && hecho.Cumplido(a)) { cumplido = true; Cartel(titulo + "\n> CUMPLIDO: " + hecho.Texto); th = Mathf.Max(th, hecho.Segundos - 1.5f); }
        }
        cumplido |= hecho.Cumplido(a);
        string detalle = hecho.Detalle(a);
        int disparos = a.Vivo.Conducta.Arma.Disparos;

        Cartel(titulo + "\n> recibe dano y cae");
        a.Aliado(-9f, -9f);   // si cae el unico de la escuadra, el juego la recupera sola: queda un companero en pie
        a.Sujeto.Health.TakeDamage(Mathf.Max(1, a.Sujeto.Health.Current / 3), -1);
        yield return Quedarse(a, m, 0.8f);
        a.Sujeto.Health.Ejecutar(-1, false);
        yield return Quedarse(a, m, 3.6f);
        var antes = a.Vivo.Cuerpo.Rig.Cabeza.position;
        yield return Quedarse(a, m, 0.4f);
        var cabeza = a.Vivo.Cuerpo.Rig.Cabeza.position;
        bool muerte = !a.Sujeto.Health.IsAlive && cabeza.y < 0.9f && Vector3.Distance(cabeza, antes) < 0.08f;

        float ms = (float)SoldadoVivo.Costo.Elapsed.TotalMilliseconds / Mathf.Max(1, cuadros - cuadros0);
        float desliza = m.deslizaMetros > 0.2f ? 100f * m.deslizaSuma / m.deslizaMetros : 0f;
        bool dano = m.clips.Contains(Clips.Dano);
        bool ok = erroresDeTipo == 0 && m.metros > 4f && m.clips.Contains(Clips.Caminar) && m.clips.Contains(Clips.Correr) && cumplido && muerte && dano
                  && m.pieMin > -0.03f && desliza <= 10f && m.giroMax <= 20f;
        var inv = CultureInfo.InvariantCulture;
        detalle += $" giro[{m.dondeGira}] cabezaMuerto={cabeza.y:0.00} movio={Vector3.Distance(cabeza, antes):0.00} vida={a.Sujeto.Health.Current}";
        EscribirFila(ruta, f, string.Join("\t", f.Codigo, f.Id, f.Familia, erroresDeTipo.ToString(), m.metros.ToString("0.0", inv),
            string.Join(",", m.estados), (m.pieMin * 100f).ToString("0.0", inv), desliza.ToString("0", inv), m.giroMax.ToString("0", inv),
            m.anticipacion.ToString("0.00", inv), disparos.ToString(), cumplido ? "SI" : "NO", detalle.Replace('\t', ' '), muerte && dano ? "SI" : "NO",
            ms.ToString("0.000", inv), ok ? "OK" : "FALLA"));
        Log($"FILA {f.Codigo} {(ok ? "OK" : "FALLA")} hecho={cumplido} metros={m.metros:0.0} pie={m.pieMin * 100f:0.0} desliza={desliza:0} muerte={muerte} dano={dano} errores={erroresDeTipo}");
        a.Desmontar();
        yield return null;
        yield return null;
    }

    // Atlas JPG de 2560 px: cada tipo en la pose de su clip propio. Con -sinRotulos pone solo una letra (revision ciega).
    IEnumerator Atlas(BancoDeTropa banco, List<FichaDeSoldado> tipos, string salida, bool sinRotulos)
    {
        const int Ancho = 2560, Columnas = 5; const float Celda = 3.2f, Fila = 3.4f;
        var fabrica = new FabricaDeTropa(banco.prefabAliado, banco.prefabEnemigo);
        var lejos = new Vector3(0f, 0f, 40f);
        var propios = new List<GameObject>();
        int filas = Mathf.Max(1, Mathf.CeilToInt(tipos.Count / (float)Columnas));
        for (int i = 0; i < tipos.Count; i++)
        {
            var f = tipos[i];
            var lugar = lejos + new Vector3((i % Columnas) * Celda, SoldierMotor.PivoteSobrePiso + (filas - 1 - i / Columnas) * Fila, 0f);
            var go = fabrica.Crear(f.Id, lugar, Quaternion.identity);
            propios.Add(go);
            var vivo = go.GetComponent<SoldadoVivo>();
            vivo.enabled = false; vivo.Soltar();
            foreach (var c in go.GetComponents<MonoBehaviour>()) c.enabled = false;
            var s = go.GetComponent<Soldier>(); if (s.Brain != null) { s.Brain.enabled = false; s.Brain.Anulado = true; }
            foreach (var t in go.GetComponentsInChildren<TextMesh>(true)) t.gameObject.SetActive(false);
            foreach (var c in go.GetComponentsInChildren<Canvas>(true)) c.enabled = false;
        }
        yield return null; yield return null;
        var texto = new List<GameObject>();
        for (int i = 0; i < tipos.Count; i++)
        {
            var f = tipos[i]; var go = propios[i];
            var cuerpo = go.GetComponent<SoldadoVivo>().Cuerpo;
            float dur = cuerpo.Duracion(f.ClipPropio); if (dur <= 0f) dur = 2f;
            cuerpo.Posar(f.ClipPropio, dur * 0.55f, 0f);
            cuerpo.Rig.Anim.enabled = false;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) if (r.name.StartsWith("Loc")) r.enabled = false;
            var pie = go.transform.position - Vector3.up * SoldierMotor.PivoteSobrePiso;
            go.transform.rotation = Quaternion.Euler(0f, 145f, 0f);   // tres cuartos hacia la camara
            var rotulo = new GameObject("Rotulo", typeof(TextMesh)).GetComponent<TextMesh>();
            rotulo.transform.position = pie + new Vector3(0f, -0.1f, -1.2f);
            rotulo.font = SP.Presentation.FuentesBelicas.Para(0);
            rotulo.GetComponent<MeshRenderer>().sharedMaterial = rotulo.font.material;
            rotulo.fontSize = 64; rotulo.characterSize = sinRotulos ? 0.06f : 0.03f; rotulo.anchor = TextAnchor.UpperCenter; rotulo.alignment = TextAlignment.Center;
            rotulo.color = new Color(0.05f, 0.05f, 0.07f);
            rotulo.text = sinRotulos ? ((char)('A' + i)).ToString() : $"{f.Codigo} {f.Indicativo}\n{f.Id}";
            texto.Add(rotulo.gameObject);
        }
        yield return null;
        var cam = new GameObject("CamaraDeAtlas").AddComponent<Camera>();
        cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.66f, 0.7f, 0.74f);
        float anchoMundo = Columnas * Celda, altoMundo = filas * Fila;
        cam.orthographicSize = altoMundo * 0.5f;
        cam.transform.position = lejos + new Vector3((Columnas - 1) * Celda * 0.5f, altoMundo * 0.5f - 0.65f, -30f);
        int alto = Mathf.RoundToInt(Ancho * altoMundo / anchoMundo);
        var rt = new RenderTexture(Ancho, alto, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt; cam.aspect = Ancho / (float)alto;
        yield return new WaitForEndOfFrame();
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(Ancho, alto, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, Ancho, alto), 0, 0); tex.Apply();
        RenderTexture.active = null; cam.targetTexture = null;
        Directory.CreateDirectory(Path.GetDirectoryName(salida));
        File.WriteAllBytes(salida, tex.EncodeToJPG(90));
        Log($"ATLAS {tipos.Count} tipos {Ancho}x{alto} -> {salida}");
    }

    static void EscribirFila(string ruta, FichaDeSoldado f, string fila)
    {
        var lineas = File.Exists(ruta) ? File.ReadAllLines(ruta).Skip(1).Where(l => l.Split('\t').Length > 2 && l.Split('\t')[1] != f.Id).ToList() : new List<string>();
        lineas.Add(fila);
        lineas.Sort(StringComparer.Ordinal);
        lineas.Insert(0, CabeceraVida);
        File.WriteAllLines(ruta, lineas);
    }
}

// Cartel del video de la tropa (IMGUI: entra en la captura de pantalla).
public sealed class RotuloDeBanco : MonoBehaviour
{
    public string texto = "";
    GUIStyle estilo;
    void OnGUI()
    {
        if (estilo == null) estilo = new GUIStyle(GUI.skin.box) { fontSize = 18, alignment = TextAnchor.UpperLeft, wordWrap = true, padding = new RectOffset(10, 10, 6, 6) };
        estilo.normal.textColor = Color.white;
        float ancho = Screen.width - 24f;
        GUI.Box(new Rect(12f, 10f, ancho, estilo.CalcHeight(new GUIContent(texto), ancho)), texto, estilo);
    }
}

[DefaultExecutionOrder(1000)]
public sealed class LecturaTardia : MonoBehaviour
{
    public Action pendiente;
    void LateUpdate() { var p = pendiente; pendiente = null; p?.Invoke(); }
}
