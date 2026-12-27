using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Vehicles;
using SP.Dominio;
using SP.Efectos;
using SP.Enemigos;

// Video de exhibicion (-bot desfile): enemigos nuevos, efectos por grupos y huellas del blindado, con carteles.
public partial class Grabador
{
    string cartel, sub; GUIStyle e1, e2;
    Camera cam; Vector3 C; Soldier tAliado, tEnemigo; GameObject prefabVeh;
    readonly List<Soldier> blancos = new List<Soldier>();
    readonly List<Soldier> protegidos = new List<Soldier>();

    void OnGUI()
    {
        if (string.IsNullOrEmpty(cartel)) return;
        if (e1 == null)
        {
            e1 = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            e2 = new GUIStyle(e1) { fontSize = 18, fontStyle = FontStyle.Normal };
            e1.normal.textColor = new Color(1f, 0.78f, 0.2f); e2.normal.textColor = Color.white;
        }
        float w = Screen.width;
        GUI.color = new Color(0f, 0f, 0f, 0.65f); GUI.DrawTexture(new Rect(w * 0.12f, 16, w * 0.76f, 76), Texture2D.whiteTexture); GUI.color = Color.white;
        GUI.Label(new Rect(0, 20, w, 40), cartel, e1); GUI.Label(new Rect(0, 58, w, 28), sub, e2);
    }

    void Cartel(string a, string b) { cartel = a; sub = b; Log($"SECCION {TV} {a}"); }

    static float Suelo(Vector3 p)
    {
        foreach (var h in Physics.RaycastAll(new Vector3(p.x, 60f, p.z), Vector3.down, 100f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance))
            if (h.collider.GetComponentInParent<Soldier>() == null && h.collider.GetComponentInParent<Vehicle>() == null) return h.point.y;
        return 0f;
    }
    Vector3 P(float x, float z) { var p = C + new Vector3(x, 0f, z); p.y = Suelo(p); return p; }

    Soldier Clonar(Soldier molde, Vector3 p, Vector3 mira)
    {
        var d = mira - p; d.y = 0f;
        var g = Instantiate(molde.gameObject, p + Vector3.up * SoldierMotor.PivoteSobrePiso, d.sqrMagnitude > 0.1f ? Quaternion.LookRotation(d) : Quaternion.identity);
        g.name = molde.Team == TeamId.Enemy ? "Soldado_desfile" : "Blanco_desfile";
        g.SetActive(true);
        var s = g.GetComponent<Soldier>();
        KitDeEnemigo.AnularCerebro(s);
        return s;
    }
    void Blanco(float x, float z) { var s = Clonar(tAliado, P(x, z), C); blancos.Add(s); protegidos.Add(s); }

    void Proteger()
    {
        foreach (var s in protegidos)
        {
            if (s == null || s.Health == null) continue;
            if (s.Health.Current < s.Health.MaxHealth) s.Health.Initialize(s.Id, s.Health.MaxHealth);
        }
    }

    void Limpiar()
    {
        foreach (var s in protegidos) if (s != null) Destroy(s.gameObject);
        protegidos.Clear(); blancos.Clear();
        foreach (var e in EnemigoDeCampo.Vivos.ToArray()) if (e != null) Destroy(e.gameObject);
    }

    // Apaga y prende los efectos: borra fuego, marcas y humo de la toma anterior.
    IEnumerator Reiniciar()
    {
        var codigos = DirectorDeEfectos.Actual.Efectos.Where(e => e.Activo).Select(e => e.Codigo).ToArray();
        foreach (var c in codigos) AjustesDeCampo.Fijar(c, false);
        yield return null;
        foreach (var c in codigos) AjustesDeCampo.Fijar(c, true);
    }

    // Los rombos de localizacion tapan el primer plano.
    void SinRombos(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera c)
    {
        foreach (var s in ActorRegistry.All)
        {
            if (s == null || !s.gameObject.activeInHierarchy) continue;
            foreach (var r in s.GetComponentsInChildren<Renderer>())
                if (r.name == "AlertIndicator" || SP.Presentation.UnitLocatorCylinder.EsMarcador(r, s.transform)) r.forceRenderingOff = true;
        }
    }

    void Mirar(Vector3 desde, Vector3 a) { cam.transform.position = desde; cam.transform.rotation = Quaternion.LookRotation(a - desde); }
    static Vector3 Orbita(Vector3 centro, float grados, float radio, float alto) =>
        centro + Quaternion.Euler(0f, grados, 0f) * new Vector3(0f, 0f, radio) + Vector3.up * alto;

    // Un cuadro por vuelta durante 'seg' segundos; fn recibe el tiempo local.
    IEnumerator Toma(float seg, Action<float> fn)
    {
        int n = Mathf.RoundToInt(seg * Fps);
        for (int i = 0; i < n; i++) { Proteger(); if (i % 6 == 1) foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.enabled = false; fn(i / (float)Fps); yield return null; }
    }
    // Dispara acc una vez cuando t cruza 'cuando'.
    bool En(float t, float cuando) => t >= cuando && t < cuando + 1f / Fps - 0.0001f;
    bool Cada(float t, float desde, float hasta, float paso) => t >= desde && t < hasta && Mathf.Repeat(t - desde, paso) < 1f / Fps - 0.0001f;

    IEnumerator Enemigo<T>(string nombre, string texto, Func<Soldier, T> aplicar, float[] rivales, float radio, float alto, float seg = 10f, float rivalEn = 0f, float grados = 25f) where T : EnemigoDeCampo
    {
        Limpiar(); yield return Reiniciar();
        var s = Clonar(tEnemigo, P(0f, 0f), P(0f, 10f));
        var en = aplicar(s);
        if (en == null) { Log("No se pudo crear " + nombre); yield break; }
        if (!(en is EnemigoDron)) protegidos.Add(s);
        Cartel(nombre, texto);
        Vector3 foco = P(0f, 0f) + Vector3.up, rival = P(rivales[0], rivales[1]);
        float a0 = Mathf.Atan2(rivales[0], rivales[1]) * Mathf.Rad2Deg + grados;
        bool puesto = false;
        yield return Toma(seg, t =>
        {
            if (!puesto && t >= rivalEn) { puesto = true; for (int i = 0; i + 1 < rivales.Length; i += 2) Blanco(rivales[i], rivales[i + 1]); }
            if (en != null && !en.Muerto) foco = Vector3.Lerp(foco, en.transform.position + Vector3.up * 0.2f, 0.12f);
            float r = Mathf.Lerp(radio + 1.5f, radio, t / seg);
            Mirar(Orbita(foco, a0 + t * 11f, r, alto), foco + (rival - foco) * 0.12f);
        });
        Log($"{nombre}: avisos={(en != null ? en.Avisos : -1)} ataques={(en != null ? en.Ataques : -1)}");
    }

    Vehicle Vehiculo(Vector3 p, float yaw, TeamId bando, string nombre)
    {
        var g = Instantiate(prefabVeh, p + Vector3.up * 0.6f, Quaternion.Euler(0f, yaw, 0f));
        g.name = nombre; g.SetActive(true);
        foreach (var m in g.GetComponentsInChildren<MonoBehaviour>()) if (m.GetType().Name == "VehicleBrain" || m.GetType().Name == "TurretAI") m.enabled = false;
        return g.GetComponent<Vehicle>();
    }

    IEnumerator Desfile()
    {
        var drv = PlayerInputDriver.Activo; var dom = DominioDirector.Activo;
        cam = drv.Rig.Cam;
        yield return Espera(2f);
        var todos = FindObjectsByType<Soldier>(FindObjectsSortMode.None);
        var mAliado = todos.FirstOrDefault(s => s.Team == TeamId.Player && s != drv.Brain.Current && s.Health.IsAlive);
        var mEnemigo = todos.FirstOrDefault(s => s.Team == TeamId.Enemy && s.Health.IsAlive && s.GetComponent<EnemigoDeCampo>() == null);
        prefabVeh = dom.prefabVehiculo;
        Log($"moldes aliado={mAliado} enemigo={mEnemigo} vehiculo={prefabVeh}");
        // Moldes apagados; fuera todo lo demas (partida, HUD, camara del juego).
        var caja = new GameObject("Moldes"); caja.SetActive(false);
        var a = Instantiate(mAliado.gameObject, caja.transform); var b = Instantiate(mEnemigo.gameObject, caja.transform);
        tAliado = a.GetComponent<Soldier>(); tEnemigo = b.GetComponent<Soldier>();
        dom.StopAllCoroutines(); dom.enabled = false;
        drv.enabled = false; drv.Rig.enabled = false;
        foreach (var m in cam.GetComponents<MonoBehaviour>()) if (m.GetType().Name == "CinemachineBrain") m.enabled = false;
        foreach (var s in todos) s.gameObject.SetActive(false);
        foreach (var v in FindObjectsByType<Vehicle>(FindObjectsSortMode.None)) v.gameObject.SetActive(false);
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None)) c.enabled = false;
        cam.enabled = true; cam.orthographic = false; cam.fieldOfView = 50f; cam.farClipPlane = 600f;
        yield return null; yield return null;
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += SinRombos;
        C = new Vector3(25f, 0f, -45f); C.y = Suelo(C);

        Cartel("STRATEGIC POINT", "Enemigos especiales, efectos de campo y huellas de blindado");
        yield return Toma(4f, t => Mirar(Orbita(C, 200f + t * 8f, 30f - t * 2f, 16f - t), C));

        if (Environment.GetEnvironmentVariable("SP_SIN_ENEMIGOS") == null)
        {
        yield return Enemigo("MORTERO", "Bombardea desde lejos y anuncia dónde va a caer", EnemigoMortero.Aplicar, new[] { 4f, 19f }, 4.8f, 2.4f, 10f, 0.5f, 55f);
        yield return Enemigo("DRON KAMIKAZE", "Patrulla, te detecta y se lanza en picada", EnemigoDron.Aplicar, new[] { 0f, 17f }, 5.5f, 2.6f, 9f, 3f, 70f);
        yield return Enemigo("FOGONERO", "Lanzallamas: sus tanques son el punto débil", EnemigoFogonero.Aplicar, new[] { 0f, 8f, 3f, 9f }, 6.5f, 2.8f, 10f, 1.5f, 60f);
        yield return Enemigo("OFICIAL", "Manda a la tropa y pide refuerzos por radio", EnemigoOficial.Aplicar, new[] { 0f, 24f }, 4.6f, 2f, 10f, 0.5f, 35f);
        yield return Enemigo("MULA", "Torreta sobre orugas: blindada de frente, frágil por detrás", EnemigoMula.Aplicar, new[] { 0f, 14f }, 5.5f, 2.5f, 10f, 1f, 50f);
        yield return Enemigo("ZAPADOR", "Planta minas y arroja cargas", EnemigoZapador.Aplicar, new[] { 0f, 13f }, 5f, 2.4f, 10f, 0.5f, 55f);
        Limpiar(); yield return Reiniciar();
        }

        if (Environment.GetEnvironmentVariable("SP_SOLO_ENEMIGOS") != null) yield break;
        yield return Efectos();
        yield return Huellas();
        cartel = null;
        UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= SinRombos;
    }

    IEnumerator Efectos()
    {
        // 1) vehiculo danado, explosion, aceite en llamas, humo y lanzallamas
        Cartel("EFECTOS: FUEGO Y HUMO", "Daño progresivo, munición en cadena, aceite encendido, humo táctico, lanzallamas");
        var v = Vehiculo(P(-3f, 0f), 60f, TeamId.Enemy, "Blindado_blanco");
        yield return Toma(13f, t =>
        {
            if (v != null && v.Health != null && v.Health.IsAlive && Cada(t, 0.5f, 3.6f, 1f)) v.TakeDamage(Mathf.CeilToInt(v.Health.MaxHealth * 0.24f), -1, v.transform.position);
            if (En(t, 4.5f) && v != null && v.Health.IsAlive) v.TakeDamage(999999, -1, v.transform.position);
            if (En(t, 6f)) CB07_Aceite.Encender(v != null ? v.transform.position : P(-3f, 0f), 6f);
            if (En(t, 6.5f)) CB22_HumoTactico.Lanzar(P(7f, 3f) + Vector3.up, 4f, 7f);
            if (t > 8f && t < 12.5f) CB23_Lanzallamas.Emitir(P(5f, -4f) + Vector3.up * 1.2f, Quaternion.Euler(0f, -50f + Mathf.Sin(t * 2f) * 35f, 0f) * Vector3.forward - Vector3.up * 0.1f, 1f / Fps);
            Mirar(Orbita(C, 165f + t * 4f, 15f, 7f), C + Vector3.up * 0.5f);
        });
        if (v != null) Destroy(v.gameObject);

        Cartel("EFECTOS: ARTILLERÍA", "Aviso de mortero, impactos, metralla y lente salpicada");
        yield return Toma(10f, t =>
        {
            Vector3[] m = { P(-5f, 2f), P(4f, -2f), P(0f, 5f) };
            for (int i = 0; i < 3; i++)
            {
                if (En(t, 0.5f + i * 2.2f)) CB24_Mortero.Anunciar(m[i], 1.8f);
                if (En(t, 2.3f + i * 2.2f)) { CB24_Mortero.Impactar(m[i]); CB28_Viento.Impulso(m[i], 8f, 8f); }
            }
            var mt = DirectorDeEfectos.Efecto<CB21_Metralla>();
            if (En(t, 7.6f)) mt?.Estallar(P(-3f, -3f) + Vector3.up * 0.3f);
            if (En(t, 8.4f)) mt?.Estallar(P(3f, 2f) + Vector3.up * 0.3f);
            Mirar(Orbita(C, 200f - t * 4f, 16f, 8f), C);
        });

        Cartel("EFECTOS: BALÍSTICA", "Onda de cañón, estelas de cohete, rebotes, astillas y supresión");
        var v2 = Vehiculo(P(-8f, 0f), 90f, TeamId.Player, "Blindado_tirador");
        var azar = new System.Random(5);
        yield return Toma(10f, t =>
        {
            var boca = v2.transform.position + v2.transform.forward * 3f + Vector3.up * 1.2f;
            if (Cada(t, 0.8f, 9f, 1.6f))
            {
                DirectorDeEfectos.Efecto<CB11_OndaDeCanon>()?.Disparar(boca, v2.transform.forward);
                DirectorDeEfectos.Efecto<CB17_EstelaDeCohete>()?.Lanzamiento(P(-6f, 6f) + Vector3.up * 1.5f, new Vector3(1f, 0.12f, -0.35f).normalized, TeamId.Enemy);
            }
            if (Cada(t, 0.3f, 9.5f, 0.08f))
            {
                var p = P(2f + (float)azar.NextDouble() * 5f, -3f + (float)azar.NextDouble() * 6f);
                var dir = new Vector3(1f, -0.18f, (float)azar.NextDouble() - 0.5f).normalized;
                if (Physics.Raycast(p - dir * 4f, dir, out var h, 8f))
                {
                    DirectorDeEfectos.Efecto<CB18_Rebotes>()?.Impacto(h.point, h.normal, dir, h.collider, TeamId.Enemy);
                    DirectorDeEfectos.Efecto<CB20_Astillado>()?.Impacto(h.point, h.normal, dir, h.collider, TeamId.Enemy);
                    CB19_Supresion.Castigar(h.point, TeamId.Enemy);
                }
            }
            Mirar(Orbita(C, 180f + t * 3f, 11f, 4f), C + new Vector3(-1.5f, 0.8f, 0f));
        });
        Destroy(v2.gameObject);

        Cartel("EFECTOS: CAMPO DE BATALLA", "Marcadores de órdenes, captura de bandera, refuerzos en paracaídas y bengala");
        var mastil = new GameObject("MastilDesfile").transform; mastil.position = P(0f, 2f);
        CB34_Bandera.Crear(mastil, 91);
        yield return Toma(12f, t =>
        {
            CB34_Bandera.Estado(91, t < 2f ? (TeamId?)null : t < 7f ? TeamId.Enemy : TeamId.Player, t < 2f ? 0f : t < 7f ? Mathf.Clamp01((t - 2f) / 2.5f) : Mathf.Clamp01((t - 7f) / 2.5f));
            if (Cada(t, 0.3f, 11f, 2.5f))
            {
                CB33_Marcadores.Ruta(P(-9f, -6f), P(-3f, 2f), default);
                CB33_Marcadores.Orden((TipoDeOrden)1, P(7f, -3f));
            }
            if (En(t, 2f)) CB35_Refuerzos.Entregar(P(-6f, 3f), default);
            if (En(t, 3f)) CB35_Refuerzos.Entregar(P(6f, 4f), default);
            if (En(t, 6f)) CB25_Bengala.Lanzar(P(2f, -2f));
            Mirar(Orbita(C, 180f - 20f + t * 3.5f, 29f, 10f), C + Vector3.up * 7f);
        });
        Destroy(mastil.gameObject);
    }

    IEnumerator Huellas()
    {
        // Recorrido en S de punta a punta del claro; la camara lo sigue y al final sube a mostrar el dibujo.
        Cartel("HUELLAS DEL BLINDADO", "Las orugas dejan marcado por dónde pasó");
        Vector3 Ruta(float k) => P(Mathf.Lerp(-16f, 14f, k), Mathf.Sin(k * Mathf.PI * 2f) * 6f);
        var v = Vehiculo(Ruta(0f), 90f, TeamId.Player, "Blindado_huellas");
        float alto = v.transform.position.y - Suelo(v.transform.position) - 0.6f;
        var cuerpo = v.GetComponent<Rigidbody>(); if (cuerpo != null) cuerpo.isKinematic = true;
        yield return null; yield return null;
        alto = Mathf.Max(0f, v.transform.position.y - Suelo(v.transform.position));
        yield return Toma(22f, t =>
        {
            float k = Mathf.Clamp01(t / 16f);
            var p = Ruta(k); var d = Ruta(Mathf.Min(1f, k + 0.02f)) - Ruta(Mathf.Max(0f, k - 0.02f)); d.y = 0f;
            v.transform.SetPositionAndRotation(p + Vector3.up * alto, Quaternion.LookRotation(d));
            var sigue = p - d.normalized * 8f + Vector3.Cross(Vector3.up, d.normalized) * 4f + Vector3.up * 5f;
            float s = Mathf.SmoothStep(0f, 1f, (t - 14f) / 4f);
            Mirar(Vector3.Lerp(sigue, C + new Vector3((t - 14f) * 0.3f, 26f, -17f), s), Vector3.Lerp(p - d.normalized * 1.5f, C, s));
        });
    }
}
