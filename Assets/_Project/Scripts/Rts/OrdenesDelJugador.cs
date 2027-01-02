using System.Collections.Generic;
using UnityEngine;

namespace SP.Rts
{
    // Lo que hace un clic de orden. En secuencia (Ctrl o Shift mantenidos, o SECUENCIA) se encola; sin ella reemplaza todo.
    public sealed class OrdenesDelJugador
    {
        readonly RtsControles c;
        public OrdenesDelJugador(RtsControles controles) { c = controles; }

        public void En(Vector3 punto, RtsEntidad debajo, RtsYacimiento veta)
        {
            var d = c.Director;
            var mio = d.Vista;
            if (c.Edificio != null && c.Edificio.Bando == mio) { d.FijarReunion(c.Edificio, punto); d.Avisar(mio, "Punto de reunion"); return; }
            var sel = c.Seleccion;
            if (sel.Count == 0) return;
            bool enemigo = debajo != null && debajo.Bando != mio;
            SP.Vfx.VfxModos.OrdenRts(punto, c.Modo == ModoDeClic.AtacarMover || enemigo);
            SP.Mensajeria.InformaRts.Orden(punto, enemigo);
            bool enCola = c.Secuencia && !d.EsCopia;
            foreach (var u in sel) c.Guarnicion.Olvidar(u);
            if (c.Modo == ModoDeClic.AtacarMover || c.Modo == ModoDeClic.Patrullar) { ConModo(punto, enCola); return; }
            if (enemigo)
            {
                if (enCola) { c.Colas.EncolarAtaque(sel, debajo); return; }
                c.Colas.Olvidar(sel);
                foreach (var u in sel) d.Atacar(u, debajo);
                return;
            }
            var resto = Trabajos(debajo, veta);
            if (!enCola && c.Guarnicion.Admite(debajo, resto)) resto = c.Guarnicion.Mandar(resto, debajo);
            if (enCola) c.Colas.Encolar(resto, Orden.Mover, punto);
            else d.OrdenarGrupo(resto, Orden.Mover, punto);
        }

        void ConModo(Vector3 punto, bool enCola)
        {
            var orden = c.Modo == ModoDeClic.Patrullar ? Orden.Patrullar : Orden.AtacarMover;
            if (enCola)
            {
                // La orden queda armada para el clic siguiente.
                if (orden == Orden.Patrullar) c.Colas.Ruta(c.Seleccion, punto);
                else c.Colas.Encolar(c.Seleccion, orden, punto);
                return;
            }
            c.Colas.Olvidar(c.Seleccion);
            c.Director.OrdenarGrupo(c.Seleccion, orden, punto);
            c.Cancelar();
        }

        // Los obreros sobre una veta o una obra van a trabajar; devuelve los demas.
        List<RtsUnidad> Trabajos(RtsEntidad debajo, RtsYacimiento veta)
        {
            var resto = new List<RtsUnidad>();
            foreach (var u in c.Seleccion)
            {
                if (!c.Secuencia || c.Director.EsCopia) c.Colas.Olvidar(u);
                if (u.Tipo == TipoDeUnidad.Obrero && veta != null) c.Director.Recolectar(u, veta);
                else if (u.Tipo == TipoDeUnidad.Obrero && debajo is RtsEdificio e && (!e.Listo || e.Salud.Current < e.Salud.MaxHealth)) c.Director.Levantar(u, e);
                else resto.Add(u);
            }
            return resto;
        }
    }
}
