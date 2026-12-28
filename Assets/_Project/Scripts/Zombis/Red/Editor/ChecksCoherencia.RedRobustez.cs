using System;
using System.Collections.Generic;
using System.IO;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    // A08-12 y A08-13: paquetes malos o de otra version no rompen la partida, y la sala muestra lo que eligio el anfitrion.
    public static partial class ChecksCoherencia
    {
        static byte[] Crudo(Action<BinaryWriter> cuerpo)
        {
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            cuerpo(w); w.Flush();
            return m.ToArray();
        }

        // Un anfitrion falso (transporte pelado) que le manda 'mensaje' a un cliente de verdad.
        static SesionEnRed ClienteAnte(byte[] mensaje)
        {
            var red = new RedSimulada(3);
            var falso = red.Crear();
            var c = new SesionEnRed(red.Unirse(falso.Codigo));
            red.Avanzar(1f);
            falso.Enviar(1, mensaje, true);
            red.Avanzar(1f); c.Paso(DtDeRed);
            return c;
        }

        static byte[] Bienvenida(byte version, int contenido, byte puesto) =>
            Crudo(w => { w.Write((byte)0); w.Write(version); w.Write(contenido); w.Write(puesto); w.Write(false); w.Write((ushort)1); w.Write(0); });

        [Coherencia("TOT-RED-ROBUSTEZ paquetes malos o de otra version no rompen la partida (A08-12)")]
        static string RedRobustez()
        {
            int mia = SesionEnRed.HuellaDeContenido();
            var bien = ClienteAnte(Bienvenida(SesionEnRed.Protocolo, mia, 2));
            if (bien.Estado != EstadoDeSala.EnSala || bien.JugadorLocal != 2) return "la bienvenida buena no entra: " + bien.Motivo;
            foreach (var (nombre, mensaje) in new[]
                     {
                         ("otro protocolo", Bienvenida((byte)(SesionEnRed.Protocolo + 1), mia, 1)),
                         ("otro catalogo", Bienvenida(SesionEnRed.Protocolo, mia + 1, 1)),
                         ("puesto 9", Bienvenida(SesionEnRed.Protocolo, mia, 9)),
                     })
            {
                var c = ClienteAnte(mensaje);
                if (c.Estado != EstadoDeSala.Terminada || c.Motivo != SesionEnRed.OtraVersion) return $"{nombre}: {c.Estado} '{c.Motivo}'";
            }
            ClienteAnte(new byte[] { 4, 1 }); ClienteAnte(new byte[] { 0 });   // cortados: que no tiren excepcion

            // Anfitrion: un numero de orden imposible no deja sordo al puesto.
            var red = new RedSimulada(4);
            var h = new SesionEnRed(red.Crear());
            var crudo = red.Unirse(h.Codigo);
            void Avanzar() { red.Avanzar(0.5f); h.Paso(DtDeRed); h.Paso(SesionEnRed.TicDeComandos); }
            Avanzar();
            byte[] Ordenes(uint hasta, int cuantas, float rumbo) => Crudo(w =>
            {
                w.Write((byte)3); w.Write(hasta); w.Write((byte)cuantas);
                for (int i = 0; i < cuantas; i++) SesionEnRed.Escribir(w, new ComandoDeJugador { Rumbo = rumbo });
            });
            crudo.Enviar(0, Ordenes(1, 8, 10f), true); Avanzar();
            crudo.Enviar(0, Ordenes(20, 3, 90f), true); Avanzar(); Avanzar(); Avanzar();
            for (int i = 0; i < 8; i++) h.Paso(SesionEnRed.TicDeComandos);
            if (h.Aplicado(1) != 20 || !h.TryComando(1, out var cmd) || Math.Abs(cmd.Rumbo - 90f) > 0.1f) return "el puesto quedo sordo: aplicado " + h.Aplicado(1);

            // Cliente con nivel: una foto con una bestia inexistente o cortada no lo rompe.
            EscenaVacia();
            return EnCapitulo<string>(2, (juego, n) =>
            {
                var r2 = new RedSimulada(5);
                var s = ArmarSala(r2, 1);
                Sesion.Abrir(s[1]);
                var cliente = new JuegoEnRed(s[1], n);
                var foto = n.Capturar();
                foto.Infectados.Add(new EstadoDeRed.Bicho { Indice = 1500, Tipo = EstadoDeRed.EsBestia, Ficha = 60000, Vida = 10 });
                foto.Infectados.Add(new EstadoDeRed.Bicho { Indice = 1501, Tipo = 200, Vida = 10 });
                void Mandar(byte[] d) { s[0].EnviarEstado(d); for (int i = 0; i < 10; i++) { r2.Avanzar(DtDeRed); s[0].Paso(DtDeRed); s[1].Paso(DtDeRed); cliente.Paso(DtDeRed); } }
                var entera = foto.Escribir();
                Mandar(entera);
                if (cliente.Descartados != 0 || Infectado.Vivos.Count != 0) return $"bestia desconocida: {cliente.Descartados} descartes, {Infectado.Vivos.Count} creados";
                var cortada = new byte[entera.Length / 2];
                Array.Copy(entera, cortada, cortada.Length);
                Mandar(cortada);
                if (cliente.Descartados != 1) return "la foto cortada no se descarto: " + cliente.Descartados;
                Mandar(n.Capturar().Escribir());
                return cliente.Descartados == 1 && s[1].Estado == EstadoDeSala.Jugando || s[1].Estado == EstadoDeSala.EnSala ? null : "no siguio: " + s[1].Estado;
            });
        }

        [Coherencia("TOT-RED-SALA-CAPITULO el invitado ve en la sala lo que elige el anfitrion (A08-13)")]
        static string RedSalaCapitulo()
        {
            var red = new RedSimulada(6) { Latencia = 0.1f, Perdida = 0.2f };
            var sala = ArmarSala(red, 0);
            var h = sala[0];
            h.Elegir(3);
            sala.Add(new SesionEnRed(red.Unirse(h.Codigo)));
            Correr(red, sala, 2f);
            if (sala[1].Capitulo != 3) return "al entrar ve " + sala[1].Capitulo;
            h.Elegir(6); Correr(red, sala, 2f);
            if (sala[1].Capitulo != 6) return "tras cambiar ve " + sala[1].Capitulo;
            h.Elegir(MenuSalaZombi.PrimeraArena + 2); Correr(red, sala, 2f);
            return sala[1].Capitulo == MenuSalaZombi.PrimeraArena + 2 && MenuSalaZombi.Valida(sala[1].Capitulo) && !MenuSalaZombi.Valida(50) ? null : "arena: " + sala[1].Capitulo;
        }
    }
}
