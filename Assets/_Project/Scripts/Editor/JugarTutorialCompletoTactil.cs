using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SP.Actors;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Tutorial;
using SP.UI;
using static SP.EditorTools.DedosDePrueba;
using static SP.EditorTools.CorredorDePrueba;

namespace SP.EditorTools
{
    // Fase 6: el tutorial COMPLETO solo con toques. Un paso que no sale en 60 s se anota y se saltea, para ver todos los que fallan.
    //   XVFB=1 Tools/Linux/unity_cola.sh tutcompleto -executeMethod SP.EditorTools.JugarTutorialCompletoTactil.Correr   (SIN -quit)
    public static class JugarTutorialCompletoTactil
    {
        const string Marca = "sp_tutorial_completo";

        public static void Correr()
        {
            SessionState.SetBool(Marca, true);
            Lanzar("Assets/_Project/Scenes/SC_Tutorial.unity", typeof(JugarTutorialCompletoTactil).FullName, nameof(Jugar), "tutorial_completo_tactil");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Completo() { if (SessionState.GetBool(Marca, false)) TutorialManager.ModoSimple = false; }

        static PlayerInputDriver Mando => PlayerInputDriver.Activo;
        static TutorialManager Tut => TutorialManager.Instance;
        static Soldier Yo => Mando.Brain.Current;
        static DisposicionTactil D => MandoTactilVista.Instancia.Redisponer();
        static Vector2 Boton(BotonTactil b) => D.Centro[(int)b];
        static IEnumerator Real(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }

        static IEnumerator Perfil(string rotulo, int cuadros = 4)
        {
            var c = PerfilesEnPantalla.CentroDe(rotulo);
            if (c == null) { yield return Cuadros(5); yield break; }
            yield return Tocar(c.Value, cuadros);
        }

        static IEnumerator Stick(Vector2 dir, float largo, int cuadros)
        {
            var c = D.StickCentro;
            int id = Apoyar(c); yield return Cuadros(2);
            Mover(id, c + dir * D.StickRadio * largo); yield return Cuadros(cuadros);
            Levantar(id, c); yield return Cuadros(3);
        }

        static IEnumerator Sostener(Vector2 p, float segundos)
        {
            int id = Apoyar(p); yield return Real(segundos); Levantar(id, p); yield return Cuadros(6);
        }

        static Vector2 Cursor_(MenuDeOrdenes m) => (Vector2)typeof(MenuDeOrdenes).GetField("virtualPos", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(m);

        // El radial con el dedo: se mantiene ÓRDENES y se arrastra desde ahi hasta la categoria y despues hasta la opcion.
        static IEnumerator Radial(int categoria, int opcion)
        {
            var boton = PerfilesEnPantalla.CentroDe("ÓRDENES");
            if (boton == null) { yield return Cuadros(5); yield break; }
            var p = boton.Value;
            int id = Apoyar(p); yield return Real(0.4f); yield return Cuadros(3);
            var menu = Mando.OrdenesMenu;
            if (!menu.Abierto) { Dato($"el radial no abre ({categoria},{opcion})"); Levantar(id, p); yield return Cuadros(6); yield break; }
            float ganancia = 2f;   // px de dedo por unidad del cursor del radial; se corrige sola
            bool listo = false; float angulo = -1f;
            IEnumerator Ir(float grados, float radio)
            {
                var meta = new Vector2(Mathf.Sin(grados * Mathf.Deg2Rad), Mathf.Cos(grados * Mathf.Deg2Rad)) * radio;
                for (int i = 0; i < 12; i++)
                {
                    var antes = Cursor_(menu);
                    var falta = meta - antes;
                    if (falta.magnitude < 8f) yield break;
                    var paso = falta * ganancia;
                    p += paso; Mover(id, p); yield return Cuadros(2);
                    float movido = (Cursor_(menu) - antes).magnitude;
                    if (movido > 1f) ganancia = Mathf.Clamp(paso.magnitude / movido, 0.05f, 10f);
                }
            }
            for (float a = 0f; a < 360f && angulo < 0f; a += 18f)
            {
                yield return Ir(a, 110f);
                if (menu.Seleccion == categoria) angulo = a;
            }
            if (angulo >= 0f)
                // Se barre de a poco y se vuelve por el arco: un salto de un lado al otro cruza el centro y pierde la categoria.
                foreach (var desvio in new[] { 0f, 8f, 16f, 24f, 32f, 40f, 48f, 56f, 64f, 72f, 80f, 88f, 96f, 64f, 32f, 0f, -8f, -16f, -24f, -32f, -40f, -48f, -56f, -64f, -72f, -80f, -88f, -96f })
                {
                    if (listo) break;
                    yield return Ir(angulo + desvio, 250f);
                    listo = menu.Seleccion == categoria && menu.Sub == opcion;
                }
            if (!listo) Dato($"radial: no se llega a categoria {categoria} opcion {opcion} (quedo {menu.Seleccion}/{menu.Sub}, angulo {angulo})");
            Levantar(id, p); yield return Cuadros(10);
        }

        static IEnumerator Mirar_(Component c, float alto = 0.2f) { if (c != null) yield return Mirar_(c.gameObject, alto); }
        static IEnumerator Mirar_(GameObject g, float alto = 0.2f)
        {
            if (g == null) yield break;
            yield return Mirar(g.transform.position + Vector3.up * alto, 14);
            var cam = CamaraPrincipal.Actual;
            var l = cam.transform.InverseTransformPoint(g.transform.position + Vector3.up * alto);
            bool hay = Physics.Raycast(cam.transform.position, cam.transform.forward, out var golpe, 200f);
            Dato($"mira a {g.name}: error {Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg:0.0}/{Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg:0.0} grados, dist {l.magnitude:0}, rayo pega en {(hay ? golpe.collider.name : "nada")}, aliado apuntado {(Mando.AliadoApuntado() != null ? Mando.AliadoApuntado().name : "no")}");
        }
        static IEnumerator MirarPiso(float metros) => Mirar(Yo.transform.position + Yo.transform.forward * metros - Vector3.up * 0.7f, 10);

        static Soldier[] Soldados(TeamId bando) => UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsInactive.Exclude)
            .Where(s => s.Team == bando && s != Yo).OrderBy(s => (s.transform.position - Yo.transform.position).sqrMagnitude).ToArray();
        static Soldier Herido() => Soldados(TeamId.Player).Where(s => s.Health.IsAlive && s.Health.Current < s.Health.MaxHealth).FirstOrDefault();
        static Soldier Caido() => Soldados(TeamId.Player).FirstOrDefault(s => !s.Health.IsAlive);
        static Soldier Aliado() => Soldados(TeamId.Player).FirstOrDefault(s => s.Health.IsAlive);
        static Soldier Enemigo() => Soldados(TeamId.Enemy).FirstOrDefault(s => s.Health.IsAlive);

        static IEnumerator Jugar()
        {
            SinTeclado();
            float t0 = Time.realtimeSinceStartup + 90f;
            while ((Tut == null || Tut.PasoActual == null || Mando == null || Mando.Brain.Current == null) && Time.realtimeSinceStartup < t0) yield return null;
            if (Tut == null || Tut.PasoActual == null) { Anotar(false, "el tutorial no arranco"); yield break; }
            Dato($"tutorial completo: {Tut.Total} pasos");
            int hechos = 0;
            while (!Tut.Terminado && Tut.PasoActual != null)
            {
                var paso = Tut.PasoActual;
                int indice = Tut.Indice;
                yield return Cuadros(15);
                float fin = Time.realtimeSinceStartup + (paso.Id == "final" || paso.Id == "aliados_tanque" || paso.Id == "avanzar_disparar" ? 90f : 40f);
                bool Hecho() => Tut.Terminado || Tut.Indice != indice || paso.Subs.All(s => s.Hecha);
                while (!Hecho() && Time.realtimeSinceStartup < fin) yield return Hacer(paso, Array.FindIndex(paso.Subs, s => !s.Hecha));
                bool bien = Hecho();
                if (bien) hechos++;
                Anotar(bien, $"{indice + 1}/{Tut.Total} {paso.Id}" + (bien ? "" : ": falta " + string.Join(" | ", paso.Subs.Where(s => !s.Hecha).Select(s => TextosTactiles.Buscar(s.Texto)))));
                if (paso.Id == "victoria") break;
                if (!bien) { yield return Foto(Salida, "falla_" + paso.Id); Tut.SaltarPasoDelJugador(); }
                float espera = Time.realtimeSinceStartup + 15f;
                while (Tut.Indice == indice && !Tut.Terminado && Time.realtimeSinceStartup < espera) yield return null;
                if (Tut.Indice == indice) break;
            }
            Dato($"pasos completados con el dedo: {hechos}/{Tut.Total}");
            yield return Foto(Salida, "final");
        }

        static IEnumerator Hacer(TutorialManager.Paso paso, int sub)
        {
            var d = D;
            if (sub < 0) { yield return Cuadros(5); yield break; }
            switch (paso.Id)
            {
                case "camara":
                {
                    var v = sub == 0 ? new Vector2(22f, 0f) : new Vector2(0f, 12f);
                    foreach (var s in new[] { v, -v })
                    {
                        var a = new Vector2(d.Ancho * 0.6f, d.Alto * 0.55f);
                        int f = Apoyar(a); yield return Cuadros(2); Mover(f, a + s * d.PixelesPorMm); yield return Cuadros(2); Levantar(f, a); yield return Cuadros(3);
                    }
                    break;
                }
                case "wasd": foreach (var dir in new[] { Vector2.up, Vector2.left, Vector2.down, Vector2.right }) yield return Stick(dir, 0.9f, 20); break;
                case "correr":
                    if (sub == 0) yield return Stick(Vector2.up, 1.5f, 70);
                    else
                    {
                        int f = Apoyar(d.StickCentro); yield return Cuadros(2);
                        Mover(f, d.StickCentro + Vector2.up * d.StickRadio * 1.5f); yield return Cuadros(40);
                        Mover(f, d.StickCentro + Vector2.up * d.StickRadio * 0.6f); yield return Cuadros(40);
                        Levantar(f, d.StickCentro); yield return Cuadros(3);
                    }
                    break;
                case "disparar":
                    yield return Mirar_(sub == 0 ? Tut.Dummy : sub == 1 ? Tut.Pared : Tut.Destruible);
                    yield return Sostener(Boton(BotonTactil.Disparar), 1f);
                    if (Yo.Weapon.CurrentAmmo < 8) yield return Tocar(Boton(BotonTactil.Recargar));
                    break;
                case "cambiar":
                    if (sub == 0) { int f = Apoyar(PerfilesEnPantalla.CentroDe("ÓRDENES") ?? Vector2.zero); yield return Real(0.6f); yield return Cuadros(4); Levantar(f, Vector2.zero); yield return Cuadros(8); }
                    else { yield return Mirar_(Aliado()); yield return Radial(MenuDeOrdenes.Poseer, 4); yield return Cuadros(30); }
                    break;
                case "agacharse": yield return Tocar(Boton(BotonTactil.Agachar)); yield return Cuadros(30); break;
                case "saltar": yield return Tocar(Boton(BotonTactil.Saltar)); yield return Cuadros(30); break;
                case "mira":
                    if (sub <= 1) { if (!Mando.Rig.EstaConZoom) yield return Tocar(Boton(BotonTactil.Apuntar)); yield return Real(1.5f); yield return Cuadros(20); }
                    else if (sub == 2) yield return Sostener(Boton(BotonTactil.Disparar), 0.6f);
                    else { yield return Tocar(Boton(BotonTactil.Apuntar)); yield return Cuadros(30); }
                    break;
                case "arsenal":
                    if (sub == 0) { yield return Tocar(Boton(BotonTactil.CambiarArma)); yield return Cuadros(30); }
                    else if (sub == 1) { yield return Sostener(Boton(BotonTactil.Disparar), 0.5f); yield return Tocar(Boton(BotonTactil.Recargar)); yield return Cuadros(20); }
                    else { yield return Cuadros(60); if (!Mando.Rig.EstaConZoom) yield return Tocar(Boton(BotonTactil.Apuntar)); yield return Real(1f); yield return Cuadros(40); }
                    break;
                case "cuchillo":
                {
                    if (Mando.Rig.EstaConZoom) yield return Tocar(Boton(BotonTactil.Apuntar));
                    var e = Tut.EnemigoCuchillo;
                    if (sub > 0 && e != null) { yield return Caminar(() => e.transform.position, 1.6f, 8f); yield return Mirar_(e); }
                    yield return Tocar(Boton(BotonTactil.Cuchillo)); yield return Cuadros(20);
                    break;
                }
                case "granada":
                {
                    var f = Apoyar(Boton(BotonTactil.Granada)); yield return Real(0.5f);
                    yield return Mirar_(Tut.EnemigoGranada, 1f); yield return Cuadros(20);
                    Levantar(f, Boton(BotonTactil.Granada)); yield return Cuadros(40);
                    break;
                }
                case "suministros":
                {
                    var caja = UnityEngine.Object.FindAnyObjectByType<CajaDeSuministros>();
                    var lugar = caja != null ? caja.transform.position : Vector3.zero;
                    if (caja != null) yield return Caminar(() => lugar, 1.2f, 15f); else yield return Stick(Vector2.up, 0.9f, 20);
                    if (caja != null) yield return Sostener(Boton(BotonTactil.Interactuar), 0.5f);
                    break;
                }
                case "vista_tactica":
                {
                    var c = PerfilesEnPantalla.CentroDe("COBERTURAS") ?? Vector2.zero;
                    yield return Sostener(c, 1f); yield return Cuadros(30);
                    break;
                }
                case "rts":
                    if (Mando.Rig.Mode == ControlMode.Fps) { yield return Perfil("VISTA"); yield return Cuadros(60); }
                    else if (sub == 1)
                    {
                        var s = PerfilesEnPantalla.CentroDe("SELECCIONAR") ?? Vector2.zero;
                        var cam = CamaraPrincipal.Actual;
                        var puntos = Soldados(TeamId.Player).Select(x => (Vector2)cam.WorldToScreenPoint(x.transform.position)).ToArray();
                        var min = new Vector2(puntos.Min(x => x.x) - 40f, puntos.Min(x => x.y) - 40f); var max = new Vector2(puntos.Max(x => x.x) + 40f, puntos.Max(x => x.y) + 40f);
                        int f = Apoyar(s); yield return Cuadros(3);
                        int g = Apoyar(min); yield return Cuadros(3); Mover(g, max); yield return Cuadros(3); Levantar(g, max); yield return Cuadros(3); Levantar(f, s); yield return Cuadros(10);
                    }
                    else { yield return Tocar(CamaraPrincipal.Actual.WorldToScreenPoint(Tut.ZonaA.transform.position)); yield return Cuadros(90); }
                    break;
                case "fps": if (Mando.Rig.Mode != ControlMode.Fps) yield return Perfil("VISTA"); yield return Cuadros(60); break;
                case "seguir": yield return Radial(MenuDeOrdenes.Posicion, sub == 0 ? 1 : 0); yield return Cuadros(60); break;
                case "seleccionar": yield return Mirar_(Aliado()); yield return Perfil("ELEGIR"); yield return Cuadros(20); break;
                case "mover_fps":
                    if (Mando.Selection.Selected.Count == 0) { yield return Mirar_(Aliado()); yield return Perfil("ELEGIR"); }
                    yield return MirarPiso(5f); yield return Perfil("ENVIAR"); yield return Cuadros(30);
                    break;
                case "ir_atacar":
                    if (sub == 0) { yield return MirarPiso(6f); yield return Radial(MenuDeOrdenes.IrAlli, 0); }
                    else { yield return Mirar_(Tut.EnemigoAtaque); yield return Radial(MenuDeOrdenes.Atacar, 0); }
                    yield return Cuadros(30);
                    break;
                case "formaciones": yield return Radial(MenuDeOrdenes.Posicion, paso.Subs[sub].Texto.Contains("LÍNEA") ? 2 : paso.Subs[sub].Texto.Contains("CUÑA") ? 3 : 4); yield return Cuadros(60); break;
                case "cubrirse": yield return Mirar_(Tut.CoberturaDePractica(1)); yield return Radial(MenuDeOrdenes.Cubrirse, 0); yield return Cuadros(60); break;
                case "curar": if (sub == 0) { yield return Mirar_(Herido()); yield return Radial(MenuDeOrdenes.Curar, 2); } yield return Cuadros(90); break;
                case "reanimar": if (sub == 0) { yield return Mirar_(Caido(), 0f); yield return Radial(MenuDeOrdenes.Curar, 3); } yield return Cuadros(90); break;
                case "curarme": if (sub == 0) yield return Radial(MenuDeOrdenes.Curar, 0); yield return Cuadros(90); break;
                case "demoler":
                    if (Mando.AliadoApuntado() != null) yield return Stick(Vector2.right, 0.9f, 25);
                    yield return Mirar_(Tut.MuroDePractica);
                    if (sub >= 1) yield return Radial(MenuDeOrdenes.Demoler, 1);
                    yield return Cuadros(90);
                    break;
                case "bomba_aliado": yield return Mirar_(Tut.MuroDePractica); yield return Radial(MenuDeOrdenes.Demoler, sub == 0 ? 0 : 2); yield return Cuadros(20); break;
                case "torreta_fija":
                    if (sub == 0)
                    {
                        var t = Tut.TorretaDePractica;
                        if (t != null) { yield return Caminar(() => t.transform.position, 2.2f, 12f); yield return Mirar_(t); }
                        yield return Radial(MenuDeOrdenes.Torreta, 0);
                    }
                    else if (sub == 1) { Dato($"en la torreta: {Mando.EnTorretaFija}"); } if (sub == 1) yield return Sostener(Boton(BotonTactil.Disparar), 1f);
                    else yield return Radial(MenuDeOrdenes.Torreta, 1);
                    yield return Cuadros(40);
                    break;
                case "modo_dios": yield return Perfil("DIOS"); yield return Cuadros(40); break;
                case "entrar_tanque":
                    if (sub == 0) yield return Caminar(() => Mando.Vehicle.transform.position, 5f, 30f);
                    else { yield return Mirar_(Mando.Vehicle, 0.5f); yield return Radial(MenuDeOrdenes.Tanque, 3); yield return Cuadros(40); }
                    break;
                case "aliados_tanque": if (sub == 0) yield return Radial(MenuDeOrdenes.Tanque, 0); yield return Cuadros(120); break;
                case "torreta": yield return Perfil("CAÑÓN"); yield return Cuadros(40); break;
                case "mira_tanque":
                    if (sub == 0) { if (Mando.CurrentSeat != SP.Vehicles.VehicleSeatRole.Gunner) yield return Perfil("CAÑÓN"); if (!Mando.Rig.EstaConZoom) yield return Perfil("MIRA"); yield return Real(1f); yield return Cuadros(40); }
                    else if (sub == 1) { if (Mando.Rig.EstaConZoom) yield return Perfil("MIRA"); yield return Perfil("METRALLA"); yield return Cuadros(60); }
                    else { yield return Perfil("CAÑÓN"); yield return Cuadros(40); if (Mando.Rig.EstaConZoom) yield return Perfil("MIRA"); yield return Cuadros(40); }
                    break;
                case "avanzar_disparar":
                    if (sub == 0) { yield return Mirar(Mando.Vehicle.transform.position + Mando.Vehicle.transform.forward * 20f, 10); yield return Radial(MenuDeOrdenes.Tanque, 2); yield return Cuadros(90); }
                    else
                    {
                        if (Mando.CurrentSeat != SP.Vehicles.VehicleSeatRole.Gunner) yield return Perfil("CAÑÓN");
                        yield return Mirar_(Enemigo()); yield return Cuadros(20); yield return Perfil("FUEGO"); yield return Cuadros(40);
                    }
                    break;
                case "final": yield return Mirar_(Tut.Meta, 0f); yield return Radial(MenuDeOrdenes.Tanque, 2); yield return Cuadros(200); break;
                case "bajar_tanque":
                    if (sub == 0) yield return Radial(MenuDeOrdenes.Tanque, 1);
                    else if (sub == 2) yield return Radial(MenuDeOrdenes.Tanque, 4);
                    yield return Cuadros(60);
                    break;
                default: yield return Cuadros(30); break;
            }
        }
    }
}
