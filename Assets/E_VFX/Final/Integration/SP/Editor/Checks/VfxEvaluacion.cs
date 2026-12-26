// VFXFinal · WP-18 · contrato v2-SP
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Criterios medibles de los checks de misión (anexo F SP, 4.3), sin Unity: reciben el registrador, la tabla de uso
    /// en juego y números ya medidos en la escena, y agregan <see cref="VfxCriterio"/> a una lista.
    /// <list type="bullet">
    /// <item>C1/C2 cobertura: los obligatorios del tramo se dispararon al menos su mínimo; el resto de lo esperado se
    /// informa.</item>
    /// <item>C3 coherencia: nada disparado en un tramo donde el efecto no aparece (con gracia tras el cambio de tramo).</item>
    /// <item>B1..B3 todo apagado: la compuerta bloqueó, no pasó nada salvo cierres y no se alquiló ninguna vista.</item>
    /// <item>L1..L4 limpieza: errores de consola, vistas alquiladas, suscripciones y objetos sueltos.</item>
    /// </list>
    /// </summary>
    public static class VfxEvaluacion
    {
        private static readonly VfxTramo[] LosTres = { VfxTramo.Bosque, VfxTramo.Ruta, VfxTramo.Ciudad };

        public static void Cobertura(string check, CueRecorder r, UsoEnJuego uso, List<VfxCriterio> salida)
        {
            var obligatorios = new List<KeyValuePair<UsoEnJuegoEfecto, VfxTramo>>();
            var informativos = new List<KeyValuePair<int, VfxTramo>>();
            if (VfxExpectativas.EsRecorridoCompleto(check))
            {
                foreach (UsoEnJuegoEfecto e in uso.PorNumero.Values)
                {
                    foreach (VfxTramo t in LosTres)
                    {
                        if (e.EsObligatorio(t))
                        {
                            obligatorios.Add(new KeyValuePair<UsoEnJuegoEfecto, VfxTramo>(e, t));
                        }
                    }
                }
            }
            else
            {
                VfxTramo t = VfxExpectativas.TramoDe(check);
                foreach (int numero in VfxExpectativas.EfectosDe(check))
                {
                    UsoEnJuegoEfecto e = uso.Buscar(numero);
                    if (e != null && e.EsObligatorio(t))
                    {
                        obligatorios.Add(new KeyValuePair<UsoEnJuegoEfecto, VfxTramo>(e, t));
                    }
                    else
                    {
                        informativos.Add(new KeyValuePair<int, VfxTramo>(numero, t));
                    }
                }
            }

            obligatorios.Sort((a, b) => a.Key.Numero != b.Key.Numero ? a.Key.Numero.CompareTo(b.Key.Numero) : a.Value.CompareTo(b.Value));
            if (obligatorios.Count == 0)
            {
                salida.Add(new VfxCriterio("C1", true, "sin efectos obligatorios para " + check, true));
            }
            else if (!r.CompuertaVista)
            {
                salida.Add(new VfxCriterio("C1", false, "la compuerta no avisó nunca: sin ICueGateObserver enganchado (relevo de "
                    + "PED-W18-01) o sin IEffectTuning en el ámbito; " + obligatorios.Count + " obligatorios sin medir"));
            }
            else
            {
                var faltan = new StringBuilder();
                int cumplidos = 0;
                foreach (KeyValuePair<UsoEnJuegoEfecto, VfxTramo> par in obligatorios)
                {
                    int n = r.Pasaron(par.Key.Numero, par.Value);
                    if (n >= par.Key.Minimo)
                    {
                        cumplidos++;
                        continue;
                    }

                    Separar(faltan).Append(par.Key.Codigo).Append(" en ").Append(par.Value).Append(" (")
                        .Append(n.ToString(CultureInfo.InvariantCulture)).Append('/')
                        .Append(par.Key.Minimo.ToString(CultureInfo.InvariantCulture)).Append(')');
                }

                salida.Add(new VfxCriterio("C1", cumplidos == obligatorios.Count, "obligatorios " + cumplidos + "/" + obligatorios.Count
                    + (faltan.Length > 0 ? "; faltan: " + faltan : string.Empty)));
            }

            if (informativos.Count > 0)
            {
                var sinDisparo = new StringBuilder();
                foreach (KeyValuePair<int, VfxTramo> par in informativos)
                {
                    if (r.Pasaron(par.Key, par.Value) == 0)
                    {
                        Separar(sinDisparo).Append(Codigo(uso, par.Key));
                    }
                }

                salida.Add(new VfxCriterio("C2", sinDisparo.Length == 0, informativos.Count + " esperados no obligatorios"
                    + (sinDisparo.Length > 0 ? "; sin disparo: " + sinDisparo : ", todos con disparo"), true));
            }
        }

        public static void Coherencia(CueRecorder r, UsoEnJuego uso, List<VfxCriterio> salida)
        {
            var fuera = new StringBuilder();
            foreach (UsoEnJuegoEfecto e in uso.PorNumero.Values)
            {
                foreach (VfxTramo t in LosTres)
                {
                    int n = r.PasaronTrasGracia(e.Numero, t);
                    if (n > 0 && !e.Aparece(t))
                    {
                        Separar(fuera).Append(e.Codigo).Append(" en ").Append(t).Append(" (")
                            .Append(n.ToString(CultureInfo.InvariantCulture)).Append(')');
                    }
                }
            }

            salida.Add(new VfxCriterio("C3", fuera.Length == 0, fuera.Length == 0
                ? "nada fuera de tramo (gracia " + r.GraciaDeTramo.ToString("0.#", CultureInfo.InvariantCulture) + " s tras cada cambio)"
                : "disparados fuera de tramo: " + fuera));
        }

        public static void TodoApagado(CueRecorder r, int vistasAlquiladasMaximo, int vistasAlquiladasBase, List<VfxCriterio> salida)
        {
            salida.Add(new VfxCriterio("B1", r.TotalBloqueadas > 0, r.TotalBloqueadas > 0
                ? "la compuerta bloqueó " + r.TotalBloqueadas + " cues"
                : (r.CompuertaVista ? "la compuerta no bloqueó nada (¿no se aplicó el modo \"ninguno\"? PED-W18-03)"
                    : "la compuerta no avisó nunca (PED-W18-01 / PED-W18-03)")));
            long arranques = r.TotalPasaron - r.TotalCierres;
            salida.Add(new VfxCriterio("B2", arranques <= VfxCriterios.ArranquesToleradosConTodoApagado,
                "pasaron " + arranques + " cues de arranque o cambio con todo apagado (tope "
                + VfxCriterios.ArranquesToleradosConTodoApagado + "); cierres, que pasan a propósito: " + r.TotalCierres));
            salida.Add(new VfxCriterio("B3", vistasAlquiladasMaximo <= vistasAlquiladasBase,
                "vistas alquiladas: máximo " + vistasAlquiladasMaximo + ", base " + vistasAlquiladasBase));
        }

        public static void Limpieza(int erroresNuevos, int alquiladasFin, int alquiladasBase, int suscripcionesFin, int suscripcionesBase,
            int sueltosFin, int sueltosBase, List<VfxCriterio> salida)
        {
            salida.Add(new VfxCriterio("L1", erroresNuevos == 0, erroresNuevos + " errores o excepciones de consola nuevos"));
            salida.Add(new VfxCriterio("L2", alquiladasFin <= alquiladasBase + VfxCriterios.ToleranciaDeVistasAlquiladas,
                "vistas alquiladas al final " + alquiladasFin + " (base " + alquiladasBase + ", tolerancia +"
                + VfxCriterios.ToleranciaDeVistasAlquiladas + ")"));
            salida.Add(new VfxCriterio("L3", suscripcionesFin <= suscripcionesBase,
                "suscripciones de los buses al final " + suscripcionesFin + " (base " + suscripcionesBase + ")"));
            salida.Add(new VfxCriterio("L4", sueltosFin <= sueltosBase,
                "objetos VFXF_ fuera del ámbito al final " + sueltosFin + " (base " + sueltosBase + ")"));
        }

        /// <summary>true si ningún criterio no informativo falló.</summary>
        public static bool TodoOk(List<VfxCriterio> criterios)
        {
            foreach (VfxCriterio c in criterios)
            {
                if (c.Falla)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Una línea para el informe de <c>ChecksBugs065</c>: "OK ..." o "FALLO ..." con los criterios.</summary>
        public static string Linea(string titulo, List<VfxCriterio> criterios)
        {
            var sb = new StringBuilder();
            sb.Append(TodoOk(criterios) ? "OK " : "FALLO ").Append(titulo).Append(": ");
            for (int i = 0; i < criterios.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append("; ");
                }

                sb.Append(criterios[i]);
            }

            return sb.ToString();
        }

        private static StringBuilder Separar(StringBuilder sb) => sb.Length > 0 ? sb.Append(", ") : sb;

        private static string Codigo(UsoEnJuego uso, int numero)
        {
            UsoEnJuegoEfecto e = uso.Buscar(numero);
            return e != null ? e.Codigo : "#" + numero.ToString(CultureInfo.InvariantCulture);
        }
    }
}
