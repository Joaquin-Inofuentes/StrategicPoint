using SP.Red;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // El transporte solo, en un proceso. La prueba con dos procesos es Tools/Linux/probar_red_local.sh.
        [Coherencia("TOT-RED-LOCAL-TRANSPORTE sockets en loopback: entrar, sala llena, codigo malo, datos en ambos sentidos y cortes")]
        static string RedLocalTransporte()
        {
            var salas = new SalasLocales(47699);
            var h = new SesionEnRed(salas.Crear());
            var abiertas = new System.Collections.Generic.List<SesionEnRed> { h };
            void Correr(float segundos)
            {
                for (float t = 0f; t < segundos; t += DtDeRed) { System.Threading.Thread.Sleep(2); foreach (var s in abiertas) s.Paso(DtDeRed); }
            }
            SesionEnRed Entrar(string codigo) { var s = new SesionEnRed(salas.Unirse(codigo)); abiertas.Add(s); Correr(1f); return s; }
            try
            {
                if (h.Estado != EstadoDeSala.EnSala) return "no abrio: " + h.Motivo;
                var malo = Entrar("ZZZZZ");
                if (malo.Estado != EstadoDeSala.Terminada || malo.Motivo.Length == 0) return "codigo malo aceptado";
                var a = Entrar(h.Codigo); var b = Entrar(h.Codigo); var c = Entrar(h.Codigo); var d = Entrar(h.Codigo);
                if (h.Personas != 4 || a.JugadorLocal != 1 || c.JugadorLocal != 3) return "personas " + h.Personas;
                if (d.Estado != EstadoDeSala.Terminada || !d.Motivo.Contains("llena")) return "entro un quinto: " + d.Motivo;
                h.Empezar(2, 7);
                var foto = new byte[9000];   // mas grande que el buffer inicial
                for (int i = 0; i < foto.Length; i++) foto[i] = (byte)i;
                h.EnviarEstado(foto);
                a.EnviarComando(1, new ComandoDeJugador { Usar = true, Rumbo = 90f });
                Correr(1f);
                if (a.Capitulo != 2 || a.UltimoEstado == null || a.UltimoEstado.Length != foto.Length || a.UltimoEstado[8999] != foto[8999]) return "no llego la foto";
                if (!h.TryComando(1, out var cmd) || !cmd.Usar) return "no llego el comando";
                b.Cerrar(); Correr(1f);
                if (h.Ocupado[2]) return "salir no libero el puesto";
                h.Cerrar(); Correr(1f);
                return a.Estado == EstadoDeSala.Terminada && a.Motivo.Length > 0 ? null : "el cliente no se entero del cierre";
            }
            finally { foreach (var s in abiertas) s.Cerrar(); }
        }
    }
}
