using System.Collections.Generic;

namespace SP.Moba
{
    // Objetos de combate reservados al empezar la partida y reusados (R5): durante el juego no se crea nada.
    public sealed partial class SimMoba
    {
        // Una unidad caida espera esto antes de volver a usarse: para entonces nadie guarda una referencia a ella.
        const float DescansoDeUnidad = 10f;
        readonly Queue<(Unidad unidad, float desde)> caidas = new Queue<(Unidad, float)>(256);
        readonly Stack<Unidad> unidadesLibres = new Stack<Unidad>(256);
        readonly Stack<Proyectil> proyectilesLibres = new Stack<Proyectil>(160);
        readonly Stack<Zona> zonasLibres = new Stack<Zona>(48);
        readonly Stack<Obstaculo> obstaculosLibres = new Stack<Obstaculo>(64);
        readonly HashSet<Unidad> saltados = new HashSet<Unidad>();

        void Reservar()
        {
            for (int i = 0; i < 140; i++) unidadesLibres.Push(new Unidad());
            for (int i = 0; i < 128; i++) proyectilesLibres.Push(new Proyectil());
            for (int i = 0; i < 32; i++) zonasLibres.Push(new Zona());
            for (int i = 0; i < 48; i++) obstaculosLibres.Push(new Obstaculo());
        }

        // Solo tropas e ingenios: los de campamento, las estructuras y los heroes tienen quien los recuerde.
        Unidad UnidadLibre()
        {
            while (caidas.Count > 0 && Tiempo - caidas.Peek().desde > DescansoDeUnidad) unidadesLibres.Push(caidas.Dequeue().unidad);
            var u = unidadesLibres.Count > 0 ? unidadesLibres.Pop() : new Unidad();
            u.Reiniciar();
            return u;
        }

        void Retirar()
        {
            int quedan = 0;
            for (int i = 0; i < Unidades.Count; i++)
            {
                var u = Unidades[i];
                if (u.Viva || u is UnidadHeroe || u.Tipo == TipoDeUnidad.Nucleo) Unidades[quedan++] = u;
                else if (u.Tipo == TipoDeUnidad.Tropa || u.Tipo == TipoDeUnidad.Ingenio) caidas.Enqueue((u, Tiempo));
            }
            Unidades.RemoveRange(quedan, Unidades.Count - quedan);
        }

        Proyectil Disparar()
        {
            var p = proyectilesLibres.Count > 0 ? proyectilesLibres.Pop() : new Proyectil();
            p.Reiniciar();
            Proyectiles.Add(p);
            return p;
        }

        Zona NuevaZona()
        {
            var z = zonasLibres.Count > 0 ? zonasLibres.Pop() : new Zona();
            z.Reiniciar();
            Zonas.Add(z);
            return z;
        }

        void Bulto(UnityEngine.Vector2 pos, float radio, float vence, Bando bando)
        {
            var o = obstaculosLibres.Count > 0 ? obstaculosLibres.Pop() : new Obstaculo();
            o.Pos = pos; o.Radio = radio; o.Vence = vence; o.Bando = bando;
            Obstaculos.Add(o);
        }

        // ------------------------------------------------------------ anuncios ya armados
        static readonly Dictionary<(string, string, string), string> frases = new Dictionary<(string, string, string), string>();

        static string Frase(string a, string b, string c = "")
        {
            lock (frases)
            {
                if (!frases.TryGetValue((a, b, c), out var f)) frases[(a, b, c)] = f = a + b + c;
                return f;
            }
        }

        // Las que pueden salir en combate se arman antes de empezar.
        static void PrepararFrases()
        {
            foreach (var a in DatosMoba.Heroes)
            {
                Frase(a.Nombre, " cayo");
                foreach (var b in DatosMoba.Heroes) Frase(a.Nombre, " abatio a ", b.Nombre);
            }
            for (int b = 0; b < 2; b++)
            {
                var n = DatosMoba.NombresDeBando[b];
                Frase("El tren descargo refuerzos de ", n);
                Frase(n, " se llevo el convoy");
                Frase("Nucleo destruido: gana ", n);
                foreach (var carril in MapaMoba.NombresDeCarril) Frase(n, " derribo una torre del carril ", carril);
            }
        }
    }
}
