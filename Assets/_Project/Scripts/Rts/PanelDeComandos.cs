using System.Collections.Generic;
using UnityEngine.InputSystem;
using SP.Tropa;

namespace SP.Rts
{
    // Texto: "Nombre\ndetalle" (lo lee la pista al pasar el raton y las pruebas). Icono: clave de DibujoDeIconosRts.
    public struct Comando { public Key Tecla; public string Texto, Icono; public Costo Precio; public bool Activo, Bloqueado; public System.Action Accion; }

    // Que botones hay segun lo elegido. La lista se rehace solo cuando cambia algo que la afecta: la piden el teclado y el HUD en cada cuadro.
    public sealed class PanelDeComandos
    {
        // WASD mueven la camara, T abre el arbol y G es el modificador: ninguna orden usa esas teclas.
        public static readonly Key[] TeclasDeCasilla = { Key.Q, Key.E, Key.F, Key.Z, Key.V, Key.C, Key.B, Key.N };
        public const Key TeclaAtacarMover = Key.M, TeclaPatrullar = Key.P, TeclaDetener = Key.X, TeclaMantener = Key.H,
            TeclaReunion = Key.R, TeclaCancelar = Key.X, TeclaSalir = Key.L, TeclaMasTropa = Key.Tab;
        public static readonly Key[] TeclasDeCamara = { Key.W, Key.A, Key.S, Key.D };

        readonly RtsControles c;
        readonly List<Comando> comandos = new List<Comando>(16);
        RtsEdificio edificioArmado;
        long firma = -1;
        FamiliaDeTropa pagina;
        TipoDeEdificio paginaDe;
        System.Func<TipoDeEdificio, bool> tieneEdificio;

        public PanelDeComandos(RtsControles controles) { c = controles; }

        RtsDirector Director => c.Director;
        static long Mezclar(long h, int v) => unchecked(h * 1000003L + v);

        public List<Comando> Comandos()
        {
            var b = Director.Bando(Director.Vista);
            var e = c.Edificio;
            int obras = 0, adentro = c.Guarnicion.Cantidad(e), llevan = 0;
            foreach (var x in Director.Edificios) if (x.Bando == Director.Vista && x.Listo && x.Viva) obras |= 1 << (int)x.Tipo;
            foreach (var u in c.Seleccion) llevan += c.Guarnicion.Cantidad(u);
            long ahora = Mezclar(Mezclar(Mezclar(Mezclar(17, e != null && e.Listo ? 1 : 0), e != null ? e.Cola.Count : 0), c.Seleccion.Count), c.HayObreros() ? 1 : 0);
            ahora = Mezclar(Mezclar(Mezclar(Mezclar(ahora, QueSePuedePagar(b)), b.Hechas.Count), b.EnCurso.Count), obras);
            ahora = Mezclar(Mezclar(Mezclar(ahora, adentro), llevan), SP.Player.PerfilesEnPantalla.EsTactil ? (c.SecuenciaFija ? 2 : 1) : 0);
            if (ahora == firma && edificioArmado == e) return comandos;
            firma = ahora; edificioArmado = e;
            comandos.Clear();
            if (e != null) DeEdificio(comandos, b, e);
            else if (c.Seleccion.Count > 0) DeUnidades(comandos, b, llevan);
            return comandos;
        }

        // Un edificio entrena varias familias: el panel muestra una por vez y Tab pasa a la siguiente.
        public FamiliaDeTropa PaginaDe(TipoDeEdificio t) => paginaDe == t ? pagina : FamiliaDeTropa.Linea;
        public static bool Entrena(TipoDeEdificio t, FamiliaDeTropa f)
        {
            foreach (var u in RtsCatalogo.Unidades) if (u.Productor == t && RtsCatalogo.FamiliaDe(u) == f) return true;
            return false;
        }
        public static int Paginas(TipoDeEdificio t)
        {
            int n = 0;
            foreach (var f in SP.Dominio.OfertaDeReclutamiento.Familias) if (Entrena(t, f)) n++;
            return n;
        }
        FamiliaDeTropa SiguientePagina(TipoDeEdificio t)
        {
            var todas = SP.Dominio.OfertaDeReclutamiento.Familias;
            for (int i = 1; i <= todas.Length; i++)
            {
                var f = todas[((int)PaginaDe(t) + i) % todas.Length];
                if (Entrena(t, f)) return f;
            }
            return FamiliaDeTropa.Linea;
        }
        public void PasarPagina(TipoDeEdificio t) { pagina = SiguientePagina(t); paginaDe = t; firma = -1; }

        int QueSePuedePagar(RtsBando b)
        {
            int m = 0, k = 0;
            foreach (var f in RtsCatalogo.Unidades) m = unchecked(m * 31 + (b.Alcanza(f.Costo) ? 1 : 0));
            foreach (var f in RtsCatalogo.Edificios) { if (b.Alcanza(f.Costo)) m ^= 1 << (k & 31); k++; }
            if (tieneEdificio == null) tieneEdificio = x => Director.TieneEdificio(Director.Vista, x);
            for (int i = 0; i < RtsCatalogo.Mejoras.Length; i++, k++) if (b.PuedeInvestigar(RtsCatalogo.Mejoras[i].Id, tieneEdificio)) m ^= 1 << (k & 31);
            return m;
        }

        // Aparte: asi el contenedor de las acciones anonimas solo se crea cuando de verdad se rehace.
        static void C(List<Comando> l, Key k, string texto, string icono, bool activo, System.Action a, Costo precio = default, bool bloqueado = false)
            => l.Add(new Comando { Tecla = k, Texto = texto, Icono = icono, Activo = activo, Accion = a, Precio = precio, Bloqueado = bloqueado });

        static string Pide(TipoDeEdificio t) => "pide " + RtsCatalogo.De(t).Nombre;

        void DeEdificio(List<Comando> l, RtsBando b, RtsEdificio e)
        {
            if (!e.Listo) return;
            int n = 0;
            foreach (var f in RtsCatalogo.Unidades)
            {
                if (f.Productor != e.Tipo || RtsCatalogo.FamiliaDe(f) != PaginaDe(e.Tipo)) continue;
                var t = f.Tipo;
                bool req = !f.Requiere.HasValue || Director.TieneEdificio(Director.Vista, f.Requiere.Value);
                C(l, TeclasDeCasilla[n++], f.Nombre + "\n" + (req ? f.Costo.ToString() : Pide(f.Requiere.Value)), DibujoDeIconosRts.De(t), req && b.Alcanza(f.Costo), () => Director.Entrenar(e, t), f.Costo, !req);
            }
            if (e.Tipo == TipoDeEdificio.Arsenal) Mejoras(l, b, e);
            if (n > 0 && Paginas(e.Tipo) > 1) C(l, TeclaMasTropa, "Mas tropa\n" + SP.Dominio.OfertaDeReclutamiento.NombresDeFamilia[(int)SiguientePagina(e.Tipo)], "mas", true, () => PasarPagina(e.Tipo));
            if (n > 0) C(l, TeclaReunion, "Reunion", "reunion", true, () => c.CambiarModo(ModoDeClic.Reunion));
            if (e.Cola.Count > 0) C(l, TeclaCancelar, "Cancelar ultimo", "cancelar", true, () => Director.CancelarUltimo(e));
            if (c.Guarnicion.Cantidad(e) > 0) C(l, TeclaSalir, "Salir\n" + c.Guarnicion.Cantidad(e) + " adentro", "salir", true, () => c.Guarnicion.Sacar(e));
        }

        void Mejoras(List<Comando> l, RtsBando b, RtsEdificio e)
        {
            for (int i = 0; i < RtsCatalogo.Mejoras.Length; i++)
            {
                var m = RtsCatalogo.Mejoras[i];
                bool falta = m.Previa.HasValue && !b.Tiene(m.Previa.Value);
                string estado = b.Tiene(m.Id) ? "lista" : b.EnCurso.Contains(m.Id) ? "en curso" : falta ? "pide " + RtsCatalogo.De(m.Previa.Value).Nombre : m.Costo.ToString();
                C(l, TeclasDeCasilla[i], m.Nombre + "\n" + estado, DibujoDeIconosRts.De(m.Id), b.PuedeInvestigar(m.Id, tieneEdificio), () => Director.Investigar(e, m.Id), m.Costo, falta);
            }
        }

        void DeUnidades(List<Comando> l, RtsBando b, int llevan)
        {
            C(l, TeclaAtacarMover, "Mover atacando", "atacar-mover", true, () => c.CambiarModo(ModoDeClic.AtacarMover));
            C(l, TeclaPatrullar, "Patrullar", "patrullar", true, () => c.CambiarModo(ModoDeClic.Patrullar));
            C(l, TeclaDetener, "Detener", "detener", true, () => c.Detener());
            C(l, TeclaMantener, "Mantener", "mantener", true, () => c.Mantener());
            if (llevan > 0) C(l, TeclaSalir, "Salir\n" + llevan + " adentro", "salir", true, () => { foreach (var u in c.Seleccion) c.Guarnicion.Sacar(u); });
            if (c.HayObreros())
                for (int i = 0; i < RtsCatalogo.Edificios.Length; i++)
                {
                    var f = RtsCatalogo.Edificios[i];
                    var t = f.Tipo;
                    bool req = Director.RequisitosDe(Director.Vista, t);
                    C(l, TeclasDeCasilla[i], f.Nombre + "\n" + (req ? f.Costo.ToString() : Pide(f.Requiere.Value)), DibujoDeIconosRts.De(t), req && b.Alcanza(f.Costo), () => c.ElegirObra(t), f.Costo, !req);
                }
            // Con el dedo no hay Ctrl: un interruptor.
            if (SP.Player.PerfilesEnPantalla.EsTactil)
                C(l, Key.None, "SECUENCIA", c.SecuenciaFija ? "secuencia-si" : "secuencia", true, () => c.SecuenciaFija = !c.SecuenciaFija);
        }
    }
}
