using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Red;
using SP.Red.Lobby;
using SP.UI.Inicio;
using SP.UI.Lobby;
using SP.UI.Modos;
using SP.Zombis;
using E = SP.Red.Lobby.EstadoDeInvitacion;

namespace SP.EditorTools
{
    // Lobby unico (fase 4, seccion I): pantallas, carteles y textos.
    public static partial class ChecksCoherencia
    {
        static readonly Vector2[] LienzosDeLobby = { new Vector2(960f, 540f), new Vector2(1168f, 540f), new Vector2(960f, 720f), new Vector2(960f, 1280f), new Vector2(960f, 2078f) };

        static string ConLobby(Func<PantallaDeLobby, Action<float>, string> prueba)
        {
            var lienzo = new GameObject("Lienzo", typeof(RectTransform), typeof(Canvas));
            var servicio = Salas.Servicio;
            bool permiso = IdentidadGuardada.AllowInvites;
            try
            {
                Salas.Servicio = new RedSimulada(4) { Latencia = 0.05f };
                var m = PantallaDeLobby.Abrir(lienzo.transform);
                return prueba(m, s => { for (float t = 0f; t < s; t += 1f / 30f) m.Paso(1f / 30f); });
            }
            finally { Sesion.Reiniciar(); Salas.Servicio = servicio; IdentidadGuardada.AllowInvites = permiso; UnityEngine.Object.DestroyImmediate(lienzo); }
        }

        static IEnumerable<Button> Visibles(Component c) => c.GetComponentsInChildren<Button>(false);
        static bool SeLee(Component c, string t) => c.GetComponentsInChildren<Text>(false).Any(x => x.text.Contains(t));

        [Coherencia("F4-I-20 la entrada ofrece solo CREAR SALA y UNIRSE A SALA; crear muestra el codigo y los disponibles, y atras vuelve de a un paso")]
        static string LobbyPantallas() => ConLobby((m, pasar) =>
        {
            var nombres = string.Join(",", Visibles(m).Select(b => b.name));
            if (nombres != "CrearSala,Unirse,Permitir,Salir") return "botones de la entrada: " + nombres;
            foreach (var b in m.GetComponentsInChildren<Button>(true)) if (!PiezasDeMenu.Reacciona(b)) return "no reacciona: " + b.name;
            m.BotonUnirse.onClick.Invoke();
            if (m.Actual != PantallaDeLobby.Vista.Codigo || !SeLee(m, "ESCRIBÍ EL CÓDIGO")) return "no pide el codigo";
            m.UnPasoAtras();
            if (m.Actual != PantallaDeLobby.Vista.Entrada) return "atras desde el codigo";
            m.BotonCrear.onClick.Invoke(); pasar(1.5f);
            if (m.Actual != PantallaDeLobby.Vista.Creador || !SeLee(m, Sesion.Red.Codigo)) return "no muestra el codigo";
            if (m.Filas.Count != 3) return "disponibles: " + m.Filas.Count;
            if (!SeLee(m, "EN LA SALA · 1 DE 4") || !SeLee(m, "DUEÑO")) return "no dice quien esta";
            m.UnPasoAtras();
            return m.Actual == PantallaDeLobby.Vista.Entrada && !Sesion.EnRed ? null : "atras no cierra la sala";
        });

        [Coherencia("F4-I-21 invitar desde la pantalla: la fila pasa por 'Pendiente', 'Rechazada' o entra; INVITAR A TODOS cuenta hacia atras")]
        static string LobbyFilas() => ConLobby((m, pasar) =>
        {
            m.Crear(); pasar(1.5f);
            // En el Editor el reloj es el de verdad: se comprueban los textos por estado y el recorrido con los companeros de practica.
            var l = m.Nucleo.Lobby;
            m.Filas[0].Invitar.onClick.Invoke();
            var r = l.Registro(m.Filas[0].ClientId);
            if (r == null || r.Estado != E.SENDING || !m.Filas[0].Estado.text.StartsWith("Solicitud enviada") || m.Filas[0].Invitar.gameObject.activeSelf) return "tras invitar: " + m.Filas[0].Estado.text;
            pasar(1f);
            if (!SeLee(m, "Pendiente (hace")) return "no dice Pendiente";
            m.BotonTodos.onClick.Invoke(); pasar(0.5f);
            if (m.BotonTodos.interactable || !SeLee(m, "INVITAR A TODOS (1")) return "sin cuenta regresiva: " + m.BotonTodos.GetComponentInChildren<Text>().text;
            var esperados = new Dictionary<E, string> { { E.IDLE, "" }, { E.SENDING, "Solicitud enviada" }, { E.PENDING, "Pendiente (hace 7 s)" }, { E.REJECTED, "Rechazada (hace 4 s)" }, { E.EXPIRED, "Sin respuesta (hace 4 s)" }, { E.CANCELLED, "" }, { E.ACCEPTED, "Aceptó, está entrando" } };
            foreach (var e in esperados)
            {
                string t = TextosDeLobby.De(new InviteRecord { Estado = e.Key, Enviada = 3, Desde = 6 }, 10.5);
                if (t != e.Value) return $"{e.Key}: '{t}'";
            }
            return null;
        });

        [Coherencia("F4-I-22 las flechas de la sala llegan a todas las partidas que se juegan en red, sin perder ninguna, cada una con su ilustracion")]
        static string LobbyPartidas()
        {
            var todas = new HashSet<int>(); int p = 1;
            do { todas.Add(p); p = MenuSalaZombi.Siguiente(p); } while (p != 1 && todas.Count < 500);
            var vistas = new HashSet<int>(); int g = 1;
            do { int q = g; do { vistas.Add(q); q = MenuSalaZombi.OtroMapa(q, 1); } while (q != g && vistas.Count < 500); g = MenuSalaZombi.OtroModo(g, 1); } while (g != 1 && vistas.Count < 500);
            var faltan = todas.Except(vistas).ToList();
            if (faltan.Count > 0 || vistas.Count != todas.Count || todas.Count != 10 + CampanaEnRed.Cantidad - (CampanaEnRed.EsSalNegra(1) ? 0 : 0)) return $"todas {todas.Count}, con flechas {vistas.Count}, faltan {string.Join(",", faltan)}";
            foreach (int x in vistas)
            {
                if (Estilo.Arte(TextosDeLobby.Arte(x)) == null) return "sin ilustracion: " + x;
                var (modo, mapa) = TextosDeLobby.EnDos(x);
                if (modo.Length == 0 || mapa.Length == 0) return "sin titulo: " + x;
                if (MenuSalaZombi.OtroMapa(MenuSalaZombi.OtroMapa(x, 1), -1) != x || MenuSalaZombi.OtroModo(x, 1) == x) return "las flechas no vuelven en " + x;
            }
            return null;
        }

        [Coherencia("F4-I-23 en cinco formas de pantalla todo entra: nada se sale, los botones no se pisan y se pueden tocar con el dedo")]
        static string LobbyMedidas() => ConLobby((m, pasar) =>
        {
            var malos = new List<string>();
            void Medir(string vista)
            {
                foreach (var tam in LienzosDeLobby)
                {
                    m.Disponer(tam);
                    float k = PiezasDeMenu.Escala(tam);
                    var cajas = new List<(string n, Rect r)>();
                    foreach (var b in Visibles(m).Cast<Component>().Concat(m.GetComponentsInChildren<InputField>(false)))
                    {
                        if (b.transform.parent.name == "Fila") continue;   // se desplazan dentro de su zona
                        var rt = (RectTransform)b.transform;
                        var r = new Rect(rt.anchoredPosition - rt.sizeDelta * 0.5f, rt.sizeDelta);
                        if (r.xMin < -tam.x * 0.5f || r.xMax > tam.x * 0.5f || r.yMin < -tam.y * 0.5f || r.yMax > tam.y * 0.5f) malos.Add($"{vista} {tam}: {b.name} se sale");
                        if (r.height < 31f * k || r.width < 37f * k) malos.Add($"{vista} {tam}: {b.name} mide {r.width:0}x{r.height:0}");
                        foreach (var o in cajas) if (o.r.Overlaps(r)) malos.Add($"{vista} {tam}: {b.name} pisa a {o.n}");
                        cajas.Add((b.name, r));
                    }
                    foreach (var t in m.GetComponentsInChildren<Text>(false))
                    {
                        if (t.text.Length == 0 || t.transform.parent.GetComponent<Button>() != null || t.transform.IsChildOf(m.Boxeo.transform)) continue;
                        if (t.rectTransform.rect.height < 0f || t.rectTransform.rect.width < 20f) malos.Add($"{vista} {tam}: {t.name} sin lugar");
                        if (t.resizeTextMinSize < 9) malos.Add($"{vista}: {t.name} se achica demasiado");
                    }
                }
            }
            Medir("entrada"); m.BotonUnirse.onClick.Invoke(); Medir("codigo"); m.UnPasoAtras(); m.Crear(); pasar(1.5f); Medir("creador");
            return string.Join("; ", malos.Distinct().Take(6));
        });

        [Coherencia("F4-I-24 el que entra ve la bolsa de boxeo, quienes estan y quien es el dueño; si el creador se va, vuelve a la entrada con el aviso")]
        static string LobbyEspera() => ConLobby((m, pasar) =>
        {
            var red = (RedSimulada)Salas.Servicio;
            var h = new SesionEnRed(red.Crear(), new SesionEnRed.Ficha { Id = "otro", Nombre = "PUMA 11" });
            h.Elegir(CampanaEnRed.PrimerModo);
            void Los2(float s) { for (float t = 0f; t < s; t += 1f / 30f) { h.Paso(1f / 30f); m.Paso(1f / 30f); } }
            m.Unirse(h.Codigo); Los2(1f);
            if (m.Actual != PantallaDeLobby.Vista.Espera || !m.Boxeo.gameObject.activeInHierarchy) return "no esta la bolsa";
            if (!SeLee(m, "SALA DE PUMA 11") || !SeLee(m, "PUMA 11  ·  DUEÑO") || !SeLee(m, "(vos)") || !SeLee(m, "PUESTOS")) return "no dice quien esta o que se juega";
            var tam = LienzosDeLobby[0]; m.Disponer(tam);
            h.Cerrar(); for (int i = 0; i < 30; i++) m.Paso(1f / 30f);
            return m.Actual == PantallaDeLobby.Vista.Entrada && m.TextoDeAviso.Contains("el creador se fue") ? null : $"{m.Actual} '{m.TextoDeAviso}'";
        });

        [Coherencia("F4-I-26 los textos que llegan por la red se leen con tope, con el mismo formato con que el juego los escribe, y nadie usa ReadString")]
        static string LobbyTextosConTope()
        {
            foreach (var t in new[] { "", "Ñandú · 7", new string('a', 127), new string('é', 400), new string('x', 20000) })
            {
                var m = new System.IO.MemoryStream(); var w = new System.IO.BinaryWriter(m); w.Write(t); w.Write(77); w.Flush(); m.Position = 0;
                var r = new System.IO.BinaryReader(m);
                if (TextoDeRed.Leer(r) != t || r.ReadInt32() != 77) return "no lee igual un texto de " + t.Length;
            }
            foreach (var malo in new[] { new byte[] { 255, 255, 255, 255, 7, 65 }, new byte[] { 255, 255, 255, 255, 255, 255 }, new byte[] { 5, 65 }, new byte[0] })
                try { TextoDeRed.Leer(new System.IO.BinaryReader(new System.IO.MemoryStream(malo))); return "acepta un largo inventado"; }
                catch (System.IO.EndOfStreamException) { }
            var usan = System.IO.Directory.GetFiles("Assets/_Project/Scripts", "*.cs", System.IO.SearchOption.AllDirectories)
                .Where(f => !f.Replace('\\', '/').Contains("/Editor/") && System.IO.File.ReadAllText(f).Contains(".ReadString()")).Select(System.IO.Path.GetFileName);
            return string.Join(", ", usan);
        }

        [Coherencia("F4-I-25 carteles de invitacion: tres a la vez con creador, cupo y barra; al contestar uno entra el siguiente, y suena el sonido propio")]
        static string LobbyCarteles()
        {
            var raiz = new GameObject("Raiz");
            var servicio = Salas.Servicio; var abrir = Canales.Abrir;
            var red = new RedDePresenciaSimulada();
            bool permiso = IdentidadGuardada.AllowInvites;
            try
            {
                IdentidadGuardada.AllowInvites = true;
                Salas.Servicio = new SalasLocales(47699);   // que no sea la de practica
                Canales.Abrir = () => red.Conectar();
                var reloj = new RelojDePrueba();
                var n = new NucleoDeLobby(reloj, new IdentidadDeCliente { ClientId = "yo", Nombre = "YO" });
                var avisos = AvisosDeInvitacion.Crear(raiz.transform, n);
                n.Lobby.IrAlMenu();
                var otros = new List<ControladorDeLobby>();
                for (int i = 0; i < 4; i++)
                {
                    var c = new ControladorDeLobby(reloj, () => red.Conectar(), new IdentidadDeCliente { ClientId = "c" + i, Nombre = "CREADOR " + i });
                    c.IrAlMenu(); c.EntrarASala(new RoomState { RoomId = "s" + i, Codigo = "ABCDE", SoyDuenio = true, Partida = 101, Personas = new List<Miembro> { new Miembro { ClientId = "c" + i, Nombre = "C", Duenio = true } } });
                    otros.Add(c);
                }
                void Pasar(float s) { for (float t = 0; t < s; t += 0.05f) { reloj.Ahora += 0.05; red.Avanzar(0.05); n.Lobby.Paso(0.05f); foreach (var c in otros) c.Paso(0.05f); avisos.Pintar(0.05f, LienzosDeLobby[0]); } }
                Pasar(1f); foreach (var c in otros) { if (!c.Invitar("yo")) return "no invita"; Pasar(0.3f); }
                Pasar(1f);
                if (avisos.Carteles.Count != 3) return "carteles a la vista: " + avisos.Carteles.Count;
                if (SonidosDeLobby.Ultimo != SonidosDeLobby.Invitacion || !SonidosDeLobby.TieneRespaldo(SonidosDeLobby.Invitacion)) return "no suena la invitacion";
                if (!SeLee(avisos, "CREADOR 0 TE INVITA") || !SeLee(avisos, "En la sala: 1 de 4") || !SeLee(avisos, "OLAS")) return "falta creador, cupo o partida";
                float barra = avisos.Carteles[0].Barra.rectTransform.sizeDelta.x; Pasar(5f);
                if (avisos.Carteles[0].Barra.rectTransform.sizeDelta.x > barra * 0.85f) return "la barra no baja";
                for (int i = 1; i < 3; i++) if (avisos.Carteles[i - 1].Caja.anchoredPosition.y - avisos.Carteles[i].Caja.anchoredPosition.y < avisos.Carteles[i].Caja.sizeDelta.y) return "se pisan";
                string Rotulo(int i, bool si) => (si ? avisos.Carteles[i].Si : avisos.Carteles[i].No).GetComponentInChildren<Text>().text;
                if (!Rotulo(0, true).EndsWith("(Y)") || !Rotulo(0, false).EndsWith("(N)") || Rotulo(1, true) != "ACEPTAR") return "el atajo no se ve en el primero: " + Rotulo(0, true) + " / " + Rotulo(1, true);
                avisos.Contestar(false); Pasar(1f);   // con la tecla: contesta el primero
                if (avisos.Carteles.Count != 3 || SeLee(avisos, "CREADOR 0") || !SeLee(avisos, "CREADOR 3")) return "no entra el que esperaba";
                foreach (var tam in LienzosDeLobby)
                {
                    avisos.Pintar(0f, tam);
                    foreach (var c in avisos.Carteles) { var p = c.Caja.anchoredPosition; var s = c.Caja.sizeDelta; if (p.x + s.x * 0.5f > tam.x * 0.5f || p.y - s.y * 0.5f < -tam.y * 0.5f) return "se sale en " + tam; }
                }
                if (!Rotulo(0, true).EndsWith("(Y)")) return "el atajo no pasa al siguiente";
                avisos.Contestar(true); Pasar(0.1f);
                avisos.Contestar(false);   // ya acepto: la tecla no lo deshace
                return n.Lobby.EsperandoEntrar && SeLee(avisos, "ENTRANDO") ? null : "aceptar no espera la entrada";
            }
            finally { Sesion.Reiniciar(); Salas.Servicio = servicio; Canales.Abrir = abrir; IdentidadGuardada.AllowInvites = permiso; UnityEngine.Object.DestroyImmediate(raiz); }
        }
    }
}
