using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Combat;
using SP.Dominio;
using SP.Estandarte;
using SP.Moba;
using SP.Red;

namespace SP.EditorTools
{
    // Modos en linea (401 en adelante): lo que cada uno agrega a la capa comun, sin red. La partida entre maquinas se prueba con Tools/Online/tanda.sh.
    public static partial class ChecksCoherencia
    {
        static byte[] Volcar(System.Action<BinaryWriter> que) { var m = new MemoryStream(); using var w = new BinaryWriter(m); que(w); w.Flush(); return m.ToArray(); }

        [Coherencia("TOT-RED-MODOS-ESTADO el tablero, los creditos y la partida de bandera se copian iguales y avisan los cambios")]
        static string RedModosEstado()
        {
            var a = new Marcador(900, 300f); var b = new Marcador();
            var ea = new Economia(a); var eb = new Economia(b);
            int tomadas = 0; b.Capturada += (x, q) => tomadas++;
            b.Leer(new BinaryReader(new MemoryStream(Volcar(a.Escribir))));
            a.FijarPresencia(1, 3, 0);
            for (int i = 0; i < 400; i++) { a.Tick(0.05f); ea.Tick(0.05f); }
            var datos = Volcar(w => { a.Escribir(w); ea.Escribir(w); });
            using (var r = new BinaryReader(new MemoryStream(datos))) { b.Leer(r); eb.Leer(r); if (r.BaseStream.Position != datos.Length) return "sobran bytes en el tablero"; }
            if (b.Meta != 900 || b.Banderas[1].Dueno != TeamId.Player || b.Puntos(TeamId.Player) != a.Puntos(TeamId.Player) || tomadas != 1) return $"tablero distinto: {b.Puntos(TeamId.Player)} contra {a.Puntos(TeamId.Player)}, avisos {tomadas}";
            if (eb.Creditos(TeamId.Player) != ea.Creditos(TeamId.Player)) return "creditos distintos";

            var p = new PartidaDeBandera(Vector3.zero, new Vector3(50f, 0f, 0f)); var q = new PartidaDeBandera(Vector3.zero, new Vector3(50f, 0f, 0f));
            p.Tick(0.1f, new List<Participante> { new Participante { Id = 7, Bando = TeamId.Player, Posicion = new Vector3(50f, 0f, 0f), Apto = true } });
            datos = Volcar(w => p.Escribir(w, id => id + 100));
            using (var r = new BinaryReader(new MemoryStream(datos))) { q.Leer(r, n => n - 90); if (r.BaseStream.Position != datos.Length) return "sobran bytes en la bandera"; }
            var e = q.De(TeamId.Enemy);
            return e.Estado != EstadoDeEstandarte.Llevado || e.PortadorId != 17 || q.Tomas(TeamId.Player) != 1 ? $"bandera distinta: {e.Estado}, portador {e.PortadorId}" : null;
        }

        [Coherencia("TOT-RED-MODOS-MOBA la misma semilla, los mismos pasos y los mismos comandos dan la misma partida")]
        static string RedModosMoba()
        {
            SimMoba Jugar()
            {
                var (a, c) = JuegoMoba.Equipos(31, 2);
                var s = new SimMoba(31, a, c, Moba.Dificultad.Normal, Moba.Dificultad.Dificil);
                foreach (int i in new[] { 0, 1 }) s.Heroes[i].Bot.Activo = false;
                var azar = new System.Random(5);
                for (int paso = 0; paso < 60 * 30; paso++)
                {
                    if (paso % 12 == 0) s.OrdenAvanzar(s.Heroes[azar.Next(2)], new Vector2(azar.Next((int)MapaMoba.Lado), azar.Next((int)MapaMoba.Lado)));
                    if (paso % 40 == 7) s.Lanzar(s.Heroes[azar.Next(2)], azar.Next(4), s.Heroes[3].Pos);
                    s.Paso(JuegoMoba.Tic);
                    s.Eventos.Clear();
                }
                return s;
            }
            SimMoba x = Jugar(), y = Jugar();
            if (x.Unidades.Count != y.Unidades.Count) return $"unidades {x.Unidades.Count} y {y.Unidades.Count}";
            for (int i = 0; i < x.Unidades.Count; i++)
                if (x.Unidades[i].Pos != y.Unidades[i].Pos || x.Unidades[i].Vida != y.Unidades[i].Vida) return $"la unidad {i} quedo distinta";
            return null;
        }

        [Coherencia("TOT-RED-MODOS-CATALOGO cada modo en linea tiene escena, mapa de RTS y numero propios")]
        static string RedModosCatalogo()
        {
            var vistos = new HashSet<string>(); int modos = 0;
            for (int i = 0; i < CampanaEnRed.Cantidad; i++)
            {
                int n = CampanaEnRed.Partida(i);
                if (!CampanaEnRed.Valida(n) || !vistos.Add(CampanaEnRed.Titulo(n))) return "partida repetida o invalida: " + n;
                if (!CampanaEnRed.EsModo(n)) continue;
                modos++;
                if (CampanaEnRed.Mision(n) != null) return "el modo " + n + " pisa una mision";
                bool rts = CampanaEnRed.Escena(n) == SP.Rts.RtsDirector.Escena;
                if (rts && !CampanaEnRed.Titulo(n).EndsWith(SP.Rts.RtsMapa.Nombres[CampanaEnRed.MapaDeRts(n)])) return "mapa cambiado en " + CampanaEnRed.Titulo(n);
                if (n >= CampanaEnRed.PrimeraHorda != (CampanaEnRed.MapaDeHorda(n) == CampanaEnRed.Escena(n))) return "olas sin su mapa en " + n;
                if (rts != (n >= CampanaEnRed.PrimerRts && n < CampanaEnRed.PrimerDuelo + 2) || (CampanaEnRed.EsDuelo(n) && !rts)) return "numeros de RTS corridos en " + n;
            }
            if (modos != 13) return "modos: " + modos;
            var lienzo = new GameObject("Lienzo", typeof(RectTransform), typeof(Canvas));
            var modelo = new GameObject("Modelo", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(UnityEngine.UI.Button));
            modelo.transform.SetParent(lienzo.transform, false);
            try
            {
                var menu = SP.Zombis.MenuSalaZombi.Abrir(lienzo.transform, modelo.GetComponent<UnityEngine.UI.Button>());
                for (int i = 0; i < 10; i++) { if (!SP.Zombis.MenuSalaZombi.Valida(menu.Partida)) return "grupo sin partida: " + menu.Partida; menu.CambiarModo(); }
                return menu.Partida == 1 ? null : "OTRO MODO no da la vuelta: queda en " + menu.Partida;
            }
            finally { Object.DestroyImmediate(lienzo); }
        }
    }
}
