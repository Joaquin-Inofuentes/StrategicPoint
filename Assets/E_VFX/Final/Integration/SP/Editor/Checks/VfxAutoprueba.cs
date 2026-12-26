// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Text;
using DaVinci.VFXFinal.Events.Cues;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Autoprueba de las piezas sin escena de los checks (registrador, lectura de uso en juego, criterios, modos, listas,
    /// resultado y evidencia JSON). No usa Unity: la corre <see cref="VfxAutopruebaEditor"/> dentro del Editor y la
    /// verificación de WP-18 fuera de él. Devuelve una línea por prueba y "OK n/n" o "FALLO" al final.
    /// </summary>
    public static class VfxAutoprueba
    {
        private const string UsoDePrueba = "{\"schema\":1,\"segments\":[\"Bosque\",\"Ruta\",\"Ciudad\"],\"effects\":["
            + "{\"number\":5,\"code\":\"SH-TR-01\",\"priority\":\"P0\",\"segments\":[\"Bosque\",\"Ruta\",\"Ciudad\"],\"requiredIn\":[\"Bosque\"],\"minFires\":1},"
            + "{\"number\":29,\"code\":\"EX-06\",\"priority\":\"P0\",\"segments\":[\"Bosque\",\"Ciudad\"],\"requiredIn\":[\"Bosque\",\"Ciudad\"],\"minFires\":2},"
            + "{\"number\":2,\"code\":\"SH-OP-02\",\"priority\":\"P1\",\"segments\":[\"Bosque\"],\"requiredIn\":[],\"minFires\":0,\"note\":\"x \\\"y\\\"\"}]}";

        public static bool Correr(out string informe, string usoRealJson = null)
        {
            var sb = new StringBuilder();
            int pasan = 0, total = 0;
            var pruebas = new List<KeyValuePair<string, Func<string>>>
            {
                P("registrador cuenta por efecto y tramo", RegistradorCuenta),
                P("registrador ignora ResetCue y códigos desconocidos", RegistradorIgnora),
                P("registrador respeta la gracia de tramo", RegistradorGracia),
                P("registrador cuenta tipos y desborda sin crecer", RegistradorTipos),
                P("registrador no asigna memoria por cue", RegistradorSinMemoria),
                P("uso en juego se lee y valida", UsoSeLee),
                P("cobertura: falta, cumple y compuerta muda", Cobertura),
                P("coherencia: fuera de tramo tras la gracia", Coherencia),
                P("todo apagado: B1..B3", TodoApagado),
                P("limpieza: L1..L4", Limpieza),
                P("modo de cada check", Modos),
                P("lista de checks y lista negra", Listas),
                P("resultado: lectura del informe y código", Resultado),
                P("evidencia JSON bien formada", EvidenciaJson),
                P("expectativas del anexo F en rango", Expectativas),
                P("criterios de nivel de WP-25: puente", PuenteDeNivel),
            };
            if (usoRealJson != null)
            {
                pruebas.Add(P("uso_en_juego.json del proyecto se lee (39 efectos)", () => UsoReal(usoRealJson)));
            }

            foreach (KeyValuePair<string, Func<string>> prueba in pruebas)
            {
                total++;
                string error;
                try
                {
                    error = prueba.Value();
                }
                catch (Exception e)
                {
                    error = "excepción: " + e.GetType().Name + ": " + e.Message;
                }

                if (error == null)
                {
                    pasan++;
                    sb.Append("ok    ").AppendLine(prueba.Key);
                }
                else
                {
                    sb.Append("FALLA ").Append(prueba.Key).Append(": ").AppendLine(error);
                }
            }

            sb.Append(pasan == total ? "OK " : "FALLO ").Append(pasan).Append('/').Append(total).AppendLine();
            informe = sb.ToString();
            return pasan == total;
        }

        private static KeyValuePair<string, Func<string>> P(string nombre, Func<string> f) => new KeyValuePair<string, Func<string>>(nombre, f);

        private static float _ahora;

        private static CueRecorder Nuevo()
        {
            _ahora = 0f;
            return new CueRecorder(() => _ahora) { GraciaDeTramo = 3f };
        }

        private static string RegistradorCuenta()
        {
            CueRecorder r = Nuevo();
            r.Tramo = VfxTramo.Bosque;
            _ahora = 10f;
            r.OnCuePassed("EX-06", typeof(int));
            _ahora = 12f;
            r.OnCuePassed("EX-06", typeof(int));
            r.OnCueBlocked("LG-01", typeof(int));
            r.Tramo = VfxTramo.Ciudad;
            _ahora = 20f;
            r.OnCuePassed("EX-06", typeof(int));
            if (r.Pasaron(29, VfxTramo.Bosque) != 2 || r.Pasaron(29, VfxTramo.Ciudad) != 1 || r.Pasaron(29) != 3)
            {
                return "pasaron " + r.Pasaron(29, VfxTramo.Bosque) + "/" + r.Pasaron(29, VfxTramo.Ciudad);
            }

            if (r.Bloqueadas(30, VfxTramo.Bosque) != 1 || r.TotalBloqueadas != 1 || r.TotalPasaron != 3)
            {
                return "bloqueadas o totales mal";
            }

            if (Math.Abs(r.Primero(29, VfxTramo.Bosque) - 10f) > 1e-4 || Math.Abs(r.Ultimo(29, VfxTramo.Bosque) - 12f) > 1e-4)
            {
                return "primero/último mal";
            }

            if (!r.CompuertaVista || r.CambiosDeTramo != 2)
            {
                return "compuerta vista o cambios de tramo mal";
            }

            r.Activo = false;
            r.OnCuePassed("EX-06", typeof(int));
            return r.TotalPasaron == 3 ? null : "contó estando inactivo";
        }

        private static string RegistradorIgnora()
        {
            CueRecorder r = Nuevo();
            r.Tramo = VfxTramo.Bosque;
            r.OnCuePassed("EX-06", typeof(ResetCue));
            r.OnCuePassed("XX-99", typeof(int));
            r.OnCuePassed(null, typeof(int));
            if (r.TotalPasaron != 0 || r.TotalReinicios != 1 || r.CodigosDesconocidos != 2)
            {
                return "pasaron " + r.TotalPasaron + ", reinicios " + r.TotalReinicios + ", desconocidos " + r.CodigosDesconocidos;
            }

            return r.CompuertaVista ? null : "un ResetCue también prueba que la compuerta avisa";
        }

        private static string RegistradorGracia()
        {
            CueRecorder r = Nuevo();
            _ahora = 5f;
            r.Tramo = VfxTramo.Ruta;
            _ahora = 6f;
            r.OnCuePassed("EX-06", typeof(int));   // dentro de la gracia
            _ahora = 9f;
            r.OnCuePassed("EX-06", typeof(int));   // justo al cumplirse
            if (r.Pasaron(29, VfxTramo.Ruta) != 2 || r.PasaronTrasGracia(29, VfxTramo.Ruta) != 1)
            {
                return "pasaron " + r.Pasaron(29, VfxTramo.Ruta) + ", tras la gracia " + r.PasaronTrasGracia(29, VfxTramo.Ruta);
            }

            // borde de tramo (PED-W25-06, 4): un cue en la gracia del cambio Bosque -> Ruta cuenta también en Bosque
            _ahora = 20f;
            r.Tramo = VfxTramo.Bosque;
            _ahora = 30f;
            r.Tramo = VfxTramo.Ruta;
            _ahora = 30.2f;
            r.OnCuePassed("LG-08", typeof(int));
            if (r.Pasaron(37, VfxTramo.Bosque) != 1 || r.Pasaron(37, VfxTramo.Ruta) != 1 || r.EnBorde(37, VfxTramo.Bosque) != 1
                || r.Pasaron(37) != 1 || r.PasaronTrasGracia(37, VfxTramo.Bosque) != 0)
            {
                return "borde: Bosque " + r.Pasaron(37, VfxTramo.Bosque) + ", Ruta " + r.Pasaron(37, VfxTramo.Ruta) + ", total " + r.Pasaron(37);
            }

            r.Reiniciar();
            return r.TotalPasaron == 0 && r.Pasaron(29) == 0 && r.Primero(29, VfxTramo.Ruta) < 0f ? null : "Reiniciar no borró";
        }

        private static string RegistradorTipos()
        {
            CueRecorder r = Nuevo();
            r.OnCuePublished(typeof(int));
            r.OnCuePublished(typeof(int));
            r.OnCuePublished(typeof(string));
            r.OnDomainPublished(typeof(Guid));
            if (r.CuesDeTipo("Int32") != 2 || r.CuesDeTipo("String") != 1 || r.DominioDeTipo("Guid") != 1 || r.TotalCues != 3 || r.TotalDominio != 1)
            {
                return "conteos por tipo mal";
            }

            Type[] muchos = typeof(string).Assembly.GetTypes();
            int distintos = 0;
            foreach (Type t in muchos)
            {
                if (distintos > CueRecorder.MaxTipos + 10)
                {
                    break;
                }

                r.OnDomainPublished(t);
                distintos++;
            }

            if (r.TiposDesbordados <= 0)
            {
                return "no desbordó con " + distintos + " tipos";
            }

            List<KeyValuePair<string, int>> lista = r.ConteoDeDominio();
            return lista.Count == CueRecorder.MaxTipos ? null : "ranuras " + lista.Count;
        }

        private static string RegistradorSinMemoria()
        {
            CueRecorder r = Nuevo();
            r.Tramo = VfxTramo.Bosque;
            string[] codigos = { "EX-06", "SH-TR-01", "LG-04", "PS-01" };
            Type[] tipos = { typeof(int), typeof(long), typeof(ResetCue), typeof(float) };
            for (int i = 0; i < 64; i++)
            {
                Ronda(r, codigos, tipos, i);   // calienta: ocupa las ranuras de tipos
            }

            long antes = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 20000; i++)
            {
                Ronda(r, codigos, tipos, i);
            }

            long asignado = GC.GetAllocatedBytesForCurrentThread() - antes;
            return asignado == 0 ? null : asignado + " bytes en 20000 rondas";
        }

        private static void Ronda(CueRecorder r, string[] codigos, Type[] tipos, int i)
        {
            string codigo = codigos[i & 3];
            Type tipo = tipos[i & 3];
            r.OnCuePassed(codigo, tipo);
            r.OnCueBlocked(codigo, tipo);
            r.OnCuePublished(tipo);
            r.OnDomainPublished(tipo);
        }

        private static string UsoSeLee()
        {
            UsoEnJuego uso = UsoEnJuego.Leer(UsoDePrueba);
            UsoEnJuegoEfecto clima = uso.Buscar(29);
            if (uso.PorNumero.Count != 3 || clima == null || clima.Minimo != 2 || !clima.EsObligatorio(VfxTramo.Ciudad) || clima.Aparece(VfxTramo.Ruta))
            {
                return "lectura mal";
            }

            if (uso.Buscar(2).EsObligatorio(VfxTramo.Bosque))
            {
                return "un P1 con mínimo 0 no es obligatorio";
            }

            foreach (string roto in new[] { "{}", "{\"effects\":[{\"number\":1}]}", "{\"effects\":[" + "]", "{\"effects\":[{\"number\":1,\"code\":\"a\",\"priority\":\"P0\",\"segments\":[\"Luna\"],\"requiredIn\":[],\"minFires\":0}]}" })
            {
                try
                {
                    UsoEnJuego.Leer(roto);
                    return "aceptó un archivo roto: " + roto;
                }
                catch (FormatException)
                {
                    // esperado
                }
            }

            return null;
        }

        private static string Cobertura()
        {
            UsoEnJuego uso = UsoEnJuego.Leer(UsoDePrueba);
            CueRecorder r = Nuevo();
            var c = new List<VfxCriterio>();
            VfxEvaluacion.Cobertura("Bug850a", r, uso, c);
            if (c.Count != 1 || c[0].Id != "C1" || c[0].Ok || c[0].Detalle.IndexOf("no avisó", StringComparison.Ordinal) < 0)
            {
                return "sin compuerta debería fallar: " + Texto(c);
            }

            r.Tramo = VfxTramo.Bosque;
            r.OnCuePassed("SH-TR-01", typeof(int));
            r.OnCuePassed("EX-06", typeof(int));
            c.Clear();
            VfxEvaluacion.Cobertura("Bug850a", r, uso, c);
            if (c[0].Ok || c[0].Detalle.IndexOf("EX-06 en Bosque (1/2)", StringComparison.Ordinal) < 0)
            {
                return "debería faltar EX-06 1/2: " + Texto(c);
            }

            r.OnCuePassed("EX-06", typeof(int));
            c.Clear();
            VfxEvaluacion.Cobertura("Bug850a", r, uso, c);
            if (!c[0].Ok || !VfxEvaluacion.TodoOk(c))
            {
                return "debería cumplir: " + Texto(c);
            }

            c.Clear();
            VfxEvaluacion.Cobertura("Bug857a", r, uso, c);   // recorrido: EX-06 también obligatorio en Ciudad
            return !c[0].Ok && c[0].Detalle.IndexOf("EX-06 en Ciudad", StringComparison.Ordinal) >= 0 ? null : "recorrido: " + Texto(c);
        }

        private static string Coherencia()
        {
            UsoEnJuego uso = UsoEnJuego.Leer(UsoDePrueba);
            CueRecorder r = Nuevo();
            _ahora = 1f;
            r.Tramo = VfxTramo.Ruta;
            _ahora = 2f;
            r.OnCuePassed("EX-06", typeof(int));   // cierre en la gracia: no cuenta
            var c = new List<VfxCriterio>();
            VfxEvaluacion.Coherencia(r, uso, c);
            if (!c[0].Ok)
            {
                return "en la gracia no debería fallar: " + Texto(c);
            }

            _ahora = 10f;
            r.OnCuePassed("EX-06", typeof(int));
            c.Clear();
            VfxEvaluacion.Coherencia(r, uso, c);
            return !c[0].Ok && c[0].Detalle.IndexOf("EX-06 en Ruta", StringComparison.Ordinal) >= 0 ? null : "lluvia en la Ruta: " + Texto(c);
        }

        private static string TodoApagado()
        {
            CueRecorder r = Nuevo();
            var c = new List<VfxCriterio>();
            VfxEvaluacion.TodoApagado(r, 0, 0, c);
            if (c.Count != 3 || c[0].Ok)
            {
                return "sin bloqueos B1 tiene que fallar: " + Texto(c);
            }

            r.OnCueBlocked("EX-06", typeof(int));
            c.Clear();
            VfxEvaluacion.TodoApagado(r, 2, 2, c);
            if (!VfxEvaluacion.TodoOk(c))
            {
                return "debería pasar: " + Texto(c);
            }

            for (int i = 0; i < 20; i++)
            {
                r.OnCuePassed("EX-06", typeof(int));
                r.OnCueReleased("EX-06", typeof(int));   // cierre: pasa a propósito
            }

            c.Clear();
            VfxEvaluacion.TodoApagado(r, 2, 2, c);
            if (!VfxEvaluacion.TodoOk(c))
            {
                return "los cierres no tienen que fallar B2: " + Texto(c);
            }

            r.OnCuePassed("EX-06", typeof(int));   // un arranque basta

            c.Clear();
            VfxEvaluacion.TodoApagado(r, 3, 2, c);
            return !c[1].Ok && !c[2].Ok ? null : "B2 y B3 tienen que fallar: " + Texto(c);
        }

        private static string Limpieza()
        {
            var c = new List<VfxCriterio>();
            VfxEvaluacion.Limpieza(0, 5 + VfxCriterios.ToleranciaDeVistasAlquiladas, 5, 10, 10, 1, 1, c);
            if (c.Count != 4 || !VfxEvaluacion.TodoOk(c))
            {
                return "debería pasar: " + Texto(c);
            }

            c.Clear();
            VfxEvaluacion.Limpieza(1, 6 + VfxCriterios.ToleranciaDeVistasAlquiladas, 5, 11, 10, 2, 1, c);
            foreach (VfxCriterio x in c)
            {
                if (x.Ok)
                {
                    return x.Id + " tendría que fallar: " + Texto(c);
                }
            }

            string linea = VfxEvaluacion.Linea("prueba", c);
            return linea.StartsWith("FALLO prueba: L1 FALLA", StringComparison.Ordinal) ? null : "línea: " + linea;
        }

        private static string Modos()
        {
            if (VfxModoDeCheck.Integracion("Bug850b") != VfxModoDeCheck.IntegracionApagada || VfxModoDeCheck.Efectos("Bug850b") != string.Empty)
            {
                return "850b";
            }

            if (VfxModoDeCheck.Efectos("Bug850a") != VfxModoDeCheck.EfectosTodos || VfxModoDeCheck.Efectos("Bug851a") != VfxModoDeCheck.EfectosTodos)
            {
                return "a = todos";
            }

            if (VfxModoDeCheck.Efectos("Bug851b") != VfxModoDeCheck.EfectosNinguno || VfxModoDeCheck.Efectos("Bug881b") != VfxModoDeCheck.EfectosNinguno)
            {
                return "b = ninguno";
            }

            if (VfxModoDeCheck.Efectos("Bug079") != string.Empty || VfxModoDeCheck.Integracion("Bug000") != string.Empty || VfxModoDeCheck.EsNuestro("Bug882a"))
            {
                return "los checks nativos no llevan modo";
            }

            if (VfxModoDeCheck.Efectos("Bug880a") != VfxModoDeCheck.EfectosTodos || VfxModoDeCheck.Efectos("Bug880b") != VfxModoDeCheck.EfectosNinguno
                || VfxModoDeCheck.Integracion("Bug880b") != string.Empty)
            {
                return "880 de WP-29: a = todos, b = ninguno (G3-07)";
            }

            return VfxModoDeCheck.NombreDeEntrada("851|Bug851a") == "Bug851a" && VfxModoDeCheck.NombreDeEntrada("90|") == string.Empty ? null : "entrada de la cola";
        }

        private static string Listas()
        {
            List<string> g2 = VfxListaDeChecks.Expandir("g2", out string m);
            if (g2 == null || g2.Count != 2 || g2[0] != "Bug850a")
            {
                return "g2: " + m;
            }

            List<string> mezcla = VfxListaDeChecks.Expandir("Bug000, bosque;Bug850a", out m);
            if (mezcla == null || mezcla.Count != 8)
            {
                return "mezcla: " + m;
            }

            foreach (string mala in new[] { "Bug242a", "Bug251", "Bug232a,Bug850a", "CorrerTodos", "Bug85", "rm -rf", "", "Bug850aa" })
            {
                if (VfxListaDeChecks.Expandir(mala, out m) != null)
                {
                    return "aceptó '" + mala + "'";
                }
            }

            return VfxListaDeChecks.Expandir("todo", out m).Count == 18 ? null : "todo";
        }

        private static string Resultado()
        {
            string informe = "#850a OK humo: H1 ok: 1\n#850b FALLO apagado: Z2 FALLA: 3 objetos\r\n#851a OK algo [errores de consola: 2]\nbasura\n";
            List<VfxResultadoEntrada> e = VfxResultado.LeerInforme(informe);
            if (e.Count != 3 || e[0].Nombre != "Bug850a" || !e[0].Ok || e[1].Ok || e[2].Ok)
            {
                return "lectura mal (" + e.Count + ")";
            }

            var pedidos = new List<string> { "Bug850a", "Bug850b", "Bug851a" };
            if (VfxResultado.Codigo(pedidos, e, false) != 1 || VfxResultado.Codigo(pedidos, e, true) != 2)
            {
                return "códigos con fallas";
            }

            var buenos = VfxResultado.LeerInforme("#850a OK x\n");
            if (VfxResultado.Codigo(new List<string> { "Bug850a" }, buenos, false) != 0 || VfxResultado.Codigo(new List<string> { "Bug850a", "Bug850b" }, buenos, false) != 1)
            {
                return "códigos: falta uno";
            }

            string json = VfxResultado.Json("D:/Temp/vfx/X", DateTime.UtcNow, DateTime.UtcNow, pedidos, e, 1, "motivo \"citado\"", n => n == "Bug850a",
                new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("a", "b") });
            var raiz = VfxMiniJson.Parse(json) as Dictionary<string, object>;
            if (raiz == null || !(raiz["checks"] is List<object> checks) || checks.Count != 3 || (double)raiz["codigo"] != 1)
            {
                return "json del resultado mal";
            }

            return ((Dictionary<string, object>)checks[0])["evidencia"] as string == "Logs/vfx_checks/Bug850a.json"
                && ((Dictionary<string, object>)checks[1])["evidencia"] == null ? null : "evidencia mal";
        }

        private static string EvidenciaJson()
        {
            CueRecorder r = Nuevo();
            r.Tramo = VfxTramo.Bosque;
            r.OnCuePassed("EX-06", typeof(int));
            r.OnCueBlocked("LG-10", typeof(int));
            r.OnCuePublished(typeof(int));
            r.OnDomainPublished(typeof(Guid));
            var c = new List<VfxCriterio> { new VfxCriterio("C1", true, "texto con \"comillas\"\ny salto"), new VfxCriterio("C2", false, "info", true) };
            var medidas = new List<KeyValuePair<string, double>> { new KeyValuePair<string, double>("a", 1.5), new KeyValuePair<string, double>("nan", double.NaN) };
            string json = VfxInformeJson.Armar("Bug850a", string.Empty, "todos", 12.25, c, r, medidas, new List<string> { "Assets/Validacion~/vfx/Bug850a_1.jpg" });
            var raiz = VfxMiniJson.Parse(json) as Dictionary<string, object>;
            if (raiz == null || (bool)raiz["ok"] != true || !(raiz["efectos"] is List<object> efectos) || efectos.Count != 2)
            {
                return "estructura mal";
            }

            var medidasLeidas = (Dictionary<string, object>)raiz["medidas"];
            return medidasLeidas["nan"] == null && (double)medidasLeidas["a"] == 1.5 ? null : "medidas mal";
        }

        private static string Expectativas()
        {
            foreach (string check in new[] { "Bug850a", "Bug851a", "Bug852a", "Bug853a", "Bug854a", "Bug855a", "Bug856a", "Bug859a" })
            {
                int[] efectos = VfxExpectativas.EfectosDe(check);
                if (efectos.Length == 0 || VfxExpectativas.TramoDe(check) == VfxTramo.Ninguno)
                {
                    return check + " sin efectos o sin tramo";
                }

                foreach (int n in efectos)
                {
                    if (n < 1 || n > 39)
                    {
                        return check + ": efecto fuera de rango " + n;
                    }
                }
            }

            return VfxExpectativas.EsRecorridoCompleto("Bug857b") && VfxExpectativas.EfectosDe("Bug881a").Length == 0 ? null : "857/881";
        }

        private static string PuenteDeNivel()
        {
            List<VfxCriterio> ausente = VfxCriteriosDeNivelPuente.Evaluar("Bosque", null);
            if (ausente.Count != 1 || ausente[0].Id != "N0" || ausente[0].Ok)
            {
                return "sin WP-25 tiene que dar un N0 en FALLO: " + Texto(ausente);
            }

            var lista = new List<object>
            {
                new { Id = "N0", Ok = true, Detail = "capa armada", Informative = false },
                new { Id = "N6", Ok = false, Detail = "0 intercambios", Informative = true },
            };
            List<VfxCriterio> c = VfxCriteriosDeNivelPuente.Convertir(lista);
            if (c.Count != 2 || !c[0].Ok || c[1].Ok || !c[1].Informativo || c[1].Falla || c[1].Detalle != "0 intercambios")
            {
                return "conversión mal: " + Texto(c);
            }

            List<VfxCriterio> vacio = VfxCriteriosDeNivelPuente.Convertir(new List<object>());
            List<VfxCriterio> roto = VfxCriteriosDeNivelPuente.Convertir(new[] { new { Nombre = "x" } });
            return vacio.Count == 1 && vacio[0].Falla && roto.Count == 1 && roto[0].Falla ? null : "vacío o roto no fallan";
        }

        private static string UsoReal(string json)
        {
            UsoEnJuego uso = UsoEnJuego.Leer(json);
            if (uso.PorNumero.Count != 39)
            {
                return uso.PorNumero.Count + " efectos";
            }

            foreach (string check in new[] { "Bug850a", "Bug851a", "Bug852a", "Bug853a", "Bug854a", "Bug855a", "Bug856a", "Bug857a" })
            {
                CueRecorder r = Nuevo();
                r.Tramo = VfxTramo.Bosque;
                r.OnCueBlocked("EX-06", typeof(int));   // compuerta vista, nada disparado: cada check tiene que pedir algo
                var c = new List<VfxCriterio>();
                VfxEvaluacion.Cobertura(check, r, uso, c);
                if (c.Count == 0 || c[0].Ok)
                {
                    return check + " no pide ningún obligatorio: " + Texto(c);
                }
            }

            // alineación con la tabla: cada efecto esperado por un check es obligatorio en su tramo (si no, sobra en la lista)
            foreach (string check in new[] { "Bug850a", "Bug851a", "Bug852a", "Bug853a", "Bug854a", "Bug855a", "Bug856a", "Bug859a" })
            {
                VfxTramo tramo = VfxExpectativas.TramoDe(check);
                foreach (int n in VfxExpectativas.EfectosDe(check))
                {
                    UsoEnJuegoEfecto e = uso.Buscar(n);
                    if (e == null || !e.EsObligatorio(tramo))
                    {
                        return check + ": el efecto " + n + (e != null ? " (" + e.Codigo + ")" : string.Empty) + " no es obligatorio en " + tramo;
                    }
                }
            }

            return null;
        }

        private static string Texto(List<VfxCriterio> c)
        {
            var sb = new StringBuilder();
            foreach (VfxCriterio x in c)
            {
                sb.Append('[').Append(x).Append(']');
            }

            return sb.ToString();
        }
    }
}
