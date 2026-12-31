using System;
using System.IO;
using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Une un capitulo o una arena de olas con una SesionEnRed. Anfitrion: manda instantaneas (20 Hz) y los avisos, sonidos y tiros. Cliente: aplica lo ultimo
    // que llego. 'mundo' puede ser null en un cliente de prueba (solo guarda la replica).
    public sealed class JuegoEnRed
    {
        public const float TicDeEstado = 1f / 20f;
        enum E : byte { Aviso, Sonido, Tiro, Torreta }

        public readonly SesionEnRed Sesion;
        readonly IMundoEnRed mundo;
        float reloj;
        uint aplicado, predicho;
        bool avisado;
        public int Descartados { get; private set; }         // mensajes del anfitrion que no se pudieron leer
        public bool Predecir = true;                          // cliente: mueve ya a su superviviente y corrige con cada foto

        public EstadoDeRed Replica { get; private set; }
        public Action<byte[]> AlMandar;                       // anfitrion: lo que acaba de mandar
        public Action<byte[]> AlReplicar;                     // cliente: foto recien aplicada, antes de predecir
        public Action<string> AlAvisar, AlSonar;              // cliente
        public Action<SupervivienteZombi, Vector3, Vector3> AlDisparar;
        public Action<Vector3, Vector3> AlDisparoDeTorreta;

        public JuegoEnRed(SesionEnRed sesion, IMundoEnRed mundo)
        {
            Sesion = sesion; this.mundo = mundo;
            if (!sesion.EsAnfitrion || mundo == null) return;
            mundo.AlAvisar += s => Mandar(E.Aviso, w => w.Write(s), true);
            mundo.AlSonar += s => Mandar(E.Sonido, w => w.Write(s), true);
            foreach (var s in mundo.Equipo)
                s.AlDisparar += (quien, desde, hasta) => Mandar(E.Tiro, w => { w.Write((byte)quien.Jugador); Escribir(w, desde); Escribir(w, hasta); }, false);
            if (mundo is Olas.ArenaDeOlas arena)
                arena.Torreta.AlDisparar += (desde, hasta) => Mandar(E.Torreta, w => { Escribir(w, desde); Escribir(w, hasta); }, false);
        }

        static void Escribir(BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); }
        static Vector3 Leer(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

        void Mandar(E tipo, Action<BinaryWriter> cuerpo, bool fiable)
        {
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write((byte)tipo); cuerpo(w); w.Flush();
            Sesion.EnviarEvento(m.ToArray(), fiable);
        }

        // Despues de simular (anfitrion) o en lugar de simular (cliente).
        public void Paso(float dt)
        {
            if (Sesion.EsAnfitrion)
            {
                reloj += dt;
                if (reloj < TicDeEstado || mundo == null) return;
                reloj = Mathf.Min(reloj - TicDeEstado, TicDeEstado);
                var datos = mundo.Capturar().Escribir();
                Sesion.EnviarEstado(datos);
                AlMandar?.Invoke(datos);
                return;
            }
            mundo?.PasoDeCliente(dt);
            if (Sesion.NumeroDelUltimoEstado != aplicado)
            {
                aplicado = Sesion.NumeroDelUltimoEstado;
                // Una foto mala (cortada, o de otra version) se descarta: la siguiente la reemplaza.
                try
                {
                    Replica = EstadoDeRed.Leer(Sesion.UltimoEstado);
                    mundo?.Replicar(Replica);
                    AlReplicar?.Invoke(Sesion.UltimoEstado);
                    predicho = Sesion.Confirmado;   // la foto trae lo que ya aplico la autoridad: se repite lo que falta
                }
                catch (Exception e) when (EsDeLectura(e)) { Descartar(e); }
            }
            PredecirLoPropio();
            while (Sesion.Eventos.Count > 0)
                try { Atender(Sesion.Eventos.Dequeue()); }
                catch (Exception e) when (EsDeLectura(e)) { Descartar(e); }
        }

        static bool EsDeLectura(Exception e) => e is IOException || e is ArgumentException || e is IndexOutOfRangeException;

        void Descartar(Exception e)
        {
            Descartados++;
            if (avisado) return;
            avisado = true;
            Debug.LogWarning("[Red] mensaje del anfitrion ilegible: " + e.Message);
        }

        void PredecirLoPropio()
        {
            if (!Predecir || mundo == null || Replica == null || Sesion.JugadorLocal >= mundo.Equipo.Count) return;
            var yo = mundo.Equipo[Sesion.JugadorLocal];
            while (predicho < Sesion.UltimoEnviado)
                if (Sesion.TryEnviado(++predicho, out var c)) yo.Predecir(c, SesionEnRed.TicDeComandos);
        }

        void Atender(byte[] datos)
        {
            using var r = new BinaryReader(new MemoryStream(datos));
            switch ((E)r.ReadByte())
            {
                case E.Aviso: AlAvisar?.Invoke(SP.Red.TextoDeRed.Leer(r)); break;
                case E.Sonido: AlSonar?.Invoke(SP.Red.TextoDeRed.Leer(r)); break;
                case E.Tiro:
                    int quien = r.ReadByte();
                    Vector3 desde = Leer(r), hasta = Leer(r);
                    if (mundo != null && quien < mundo.Equipo.Count) AlDisparar?.Invoke(mundo.Equipo[quien], desde, hasta);
                    break;
                case E.Torreta:
                    Vector3 boca = Leer(r), blanco = Leer(r);
                    AlDisparoDeTorreta?.Invoke(boca, blanco);
                    break;
            }
        }
    }
}
