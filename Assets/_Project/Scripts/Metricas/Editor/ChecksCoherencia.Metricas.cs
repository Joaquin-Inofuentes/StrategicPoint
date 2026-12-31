using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using SP.Core;
using SP.Metricas;

namespace SP.EditorTools
{
    // Fase 3 (sub43): metricas con bus + controlador + proxy + proveedores, y el record en el fin de partida.
    // Todas corren con el proveedor falso: nada sale a la red.
    public static partial class ChecksCoherencia
    {
        const string CarpetaDeMetricas = "Assets/_Project/Scripts/Metricas/";
        const string DocDeMetricas = "Docs/METRICAS.md";

        // Arma el controlador con un proveedor falso y deja todo como estaba al salir.
        static void ConFalso(List<string> fallas, Action<ProveedorFalso, ProxyDeMetricas> prueba, ConfiguracionDeMetricas config = null)
        {
            bool consentimiento = ConsentimientoDeMetricas.Activo;
            string marca = PlayerPrefs.GetString(Partida.ClaveDeMarca, null);
            var falso = new ProveedorFalso();
            var proxy = new ProxyDeMetricas(falso);
            try
            {
                ConsentimientoDeMetricas.Activo = true;
                Partida.Reiniciar();
                ControladorDeMetricas.Arrancar(config ?? new ConfiguracionDeMetricas(), new IProveedorDeMetricas[] { proxy });
                prueba(falso, proxy);
            }
            catch (Exception e) { fallas.Add("excepcion en la prueba: " + e); }
            finally
            {
                ControladorDeMetricas.Detener();
                Partida.Reiniciar();
                PartidaActual.Olvidar();
                ConsentimientoDeMetricas.Activo = consentimiento;
                if (marca == null) PlayerPrefs.DeleteKey(Partida.ClaveDeMarca); else PlayerPrefs.SetString(Partida.ClaveDeMarca, marca);
                PlayerPrefs.Save();
            }
        }

        static object Muestra(TipoDeDato t) => t == TipoDeDato.Texto ? "x" : t == TipoDeDato.Entero ? (object)7 : t == TipoDeDato.Decimal ? (object)1.5f : true;
        static Type TipoArmado(TipoDeDato t) => t == TipoDeDato.Texto ? typeof(string) : t == TipoDeDato.Entero ? typeof(long) : t == TipoDeDato.Decimal ? typeof(double) : typeof(bool);

        [Coherencia("MET-EVT-01 cada evento del catalogo llega al proveedor con todos sus parametros, con su tipo, y con el contexto de sesion")]
        public static List<string> Met_Eventos()
        {
            var fallas = new List<string>();
            ConFalso(fallas, (falso, proxy) =>
            {
                foreach (var kv in CatalogoDeMetricas.Eventos)
                {
                    falso.Recibidos.Clear();
                    MetricasBus.Publicar(kv.Key, kv.Value.Select(p => (p.Nombre, Muestra(p.Tipo))).ToArray());
                    if (falso.Recibidos.Count != 1) { fallas.Add($"{kv.Key}: llegaron {falso.Recibidos.Count} eventos, se esperaba 1"); continue; }
                    var e = falso.Recibidos[0];
                    if (e.Nombre != kv.Key) fallas.Add($"{kv.Key}: llego con el nombre {e.Nombre}");
                    foreach (var p in kv.Value.Concat(CatalogoDeMetricas.Contexto))
                    {
                        if (!e.Tomar(p.Nombre, out var v)) fallas.Add($"{kv.Key}: falta el parametro {p.Nombre}");
                        else if (v == null || v.GetType() != TipoArmado(p.Tipo)) fallas.Add($"{kv.Key}.{p.Nombre}: llego como {v?.GetType().Name}, se esperaba {TipoArmado(p.Tipo).Name}");
                    }
                    if (e.Datos.Count != kv.Value.Length + CatalogoDeMetricas.Contexto.Length) fallas.Add($"{kv.Key}: llegaron {e.Datos.Count} parametros, se esperaban {kv.Value.Length + CatalogoDeMetricas.Contexto.Length}");
                    if (!e.AJson().StartsWith("{\"evento\":\"" + kv.Key + "\"")) fallas.Add($"{kv.Key}: el JSON no empieza con el nombre del evento");
                }
                // Lo que no esta en el catalogo no sale; un parametro de otro tipo o desconocido se deja afuera sin tirar el evento.
                falso.Recibidos.Clear();
                MetricasBus.Publicar("evento_que_no_existe", ("modo", "x"));
                if (falso.Recibidos.Count != 0) fallas.Add("un evento fuera de catalogo llego al proveedor");
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", 5), ("inventado", "x"));
                if (falso.Recibidos.Count != 1) fallas.Add("un evento con parametros malos no llego (debia llegar sin esos parametros)");
                else if (falso.Recibidos[0].Tomar("modo", out _) || falso.Recibidos[0].Tomar("inventado", out _)) fallas.Add("pasaron parametros de tipo equivocado o fuera de catalogo");
                // Los textos largos se recortan.
                falso.Recibidos.Clear();
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", new string('a', 500)));
                if (falso.Recibidos.Count != 1 || ((string)falso.Recibidos[0]["modo"]).Length != CatalogoDeMetricas.LargoMaximoDeTexto) fallas.Add("un texto de 500 caracteres no se recorto a " + CatalogoDeMetricas.LargoMaximoDeTexto);
            });
            return fallas;
        }

        [Coherencia("MET-CON-01 con el consentimiento apagado no sale ningun evento, se vacia la cola y el proveedor recibe el corte; se cambia en caliente")]
        public static List<string> Met_Consentimiento()
        {
            var fallas = new List<string>();
            ConFalso(fallas, (falso, proxy) =>
            {
                if (falso.Consentimientos.Count == 0 || !falso.Consentimientos[falso.Consentimientos.Count - 1]) fallas.Add("al iniciar con consentimiento el proveedor no recibio Consentimiento(true)");
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "a"));
                if (falso.Recibidos.Count != 1) fallas.Add("con consentimiento el evento no llego");
                // Eventos en espera (proveedor no listo) y se apaga: la cola se tira.
                falso.EstaListo = false;
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "b"));
                if (proxy.EnCola != 1) fallas.Add($"con el proveedor sin iniciar habia {proxy.EnCola} en cola, se esperaba 1");
                ConsentimientoDeMetricas.Activo = false;
                if (proxy.EnCola != 0) fallas.Add("al apagar el consentimiento la cola no se vacio");
                if (falso.Consentimientos[falso.Consentimientos.Count - 1]) fallas.Add("al apagar, el proveedor no recibio Consentimiento(false)");
                falso.EstaListo = true;
                int antes = falso.Recibidos.Count;
                foreach (var kv in CatalogoDeMetricas.Eventos) MetricasBus.Publicar(kv.Key, kv.Value.Select(p => (p.Nombre, Muestra(p.Tipo))).ToArray());
                PartidaActual.Elegir("met_prueba", "consentimiento");
                Partida.Empezar(); Partida.Muerte("x", Vector3.zero); Partida.Terminar(true, 0);
                ControladorDeMetricas.Bombear(); ControladorDeMetricas.Vaciar();
                if (falso.Recibidos.Count != antes) fallas.Add($"con el consentimiento apagado salieron {falso.Recibidos.Count - antes} eventos");
                if (PlayerPrefs.HasKey(Partida.ClaveDeMarca)) fallas.Add("con el consentimiento apagado quedo guardada la marca de partida abierta");
                // De nuevo encendido, en caliente.
                ConsentimientoDeMetricas.Activo = true;
                if (!falso.Consentimientos[falso.Consentimientos.Count - 1]) fallas.Add("al encender, el proveedor no recibio Consentimiento(true)");
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "c"));
                if (falso.Recibidos.Count != antes + 1) fallas.Add("al volver a encender, el evento no llego");
            });
            return fallas;
        }

        [Coherencia("MET-ERR-01 un proveedor que tira excepciones en todo no rompe al que publica ni frena a los otros proveedores")]
        public static List<string> Met_Errores()
        {
            var fallas = new List<string>();
            bool consentimiento = ConsentimientoDeMetricas.Activo;
            var roto = new ProveedorFalso { TiraExcepciones = true };
            var sano = new ProveedorFalso();
            try
            {
                ConsentimientoDeMetricas.Activo = true;
                ControladorDeMetricas.Arrancar(new ConfiguracionDeMetricas(), new IProveedorDeMetricas[] { roto, sano });
                try
                {
                    for (int i = 0; i < 5; i++) MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "a"));
                    ControladorDeMetricas.Bombear();
                    ConsentimientoDeMetricas.Activo = false; ConsentimientoDeMetricas.Activo = true;
                    ControladorDeMetricas.Vaciar();
                }
                catch (Exception e) { fallas.Add("la excepcion del proveedor llego al juego: " + e.Message); }
                if (sano.Recibidos.Count != 5) fallas.Add($"el proveedor sano recibio {sano.Recibidos.Count} de 5 eventos");
                if (ControladorDeMetricas.Proxys.Count != 2 || ControladorDeMetricas.Proxys[0].Errores == 0) fallas.Add("el proxy no conto los errores del proveedor roto");
                // Un oyente del bus que tira tampoco rompe al que publica.
                MetricasBus.Oyente malo = (e, d) => throw new InvalidOperationException("oyente roto");
                MetricasBus.Publicado += malo;
                try { MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "a")); }
                catch (Exception e) { fallas.Add("la excepcion de un oyente del bus llego al juego: " + e.Message); }
                finally { MetricasBus.Publicado -= malo; }
            }
            finally
            {
                ControladorDeMetricas.Detener();
                ConsentimientoDeMetricas.Activo = consentimiento;
            }
            return fallas;
        }

        [Coherencia("MET-COLA-01 sin red los eventos esperan en una cola con tope (se descarta el mas viejo) y salen en orden cuando vuelve")]
        public static List<string> Met_Cola()
        {
            var fallas = new List<string>();
            ConFalso(fallas, (falso, proxy) =>
            {
                bool red = false;
                proxy.HayRed = () => red;
                falso.PideRed = true;
                for (int i = 0; i < 12; i++) MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "m" + i));
                if (falso.Recibidos.Count != 0) fallas.Add("sin red llegaron eventos al proveedor");
                if (proxy.EnCola != 5) fallas.Add($"la cola tiene {proxy.EnCola}, el tope era 5");
                if (proxy.Descartados != 7) fallas.Add($"se descartaron {proxy.Descartados}, se esperaban 7");
                ControladorDeMetricas.Bombear();
                if (falso.Recibidos.Count != 0) fallas.Add("Bombear sin red entrego eventos");
                red = true;
                ControladorDeMetricas.Bombear();
                var llegados = falso.Recibidos.Select(e => (string)e["modo"]).ToArray();
                if (string.Join(",", llegados) != "m7,m8,m9,m10,m11") fallas.Add("al volver la red llego: " + string.Join(",", llegados) + " (se esperaban los 5 ultimos en orden)");
                if (proxy.EnCola != 0) fallas.Add("la cola no quedo vacia");
                // Proveedor que todavia no inicio: tambien espera.
                falso.EstaListo = false;
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "z"));
                if (proxy.EnCola != 1) fallas.Add("con el proveedor sin iniciar el evento no quedo en espera");
                falso.EstaListo = true;
                ControladorDeMetricas.Bombear();
                if (proxy.EnCola != 0 || (string)falso.Recibidos[falso.Recibidos.Count - 1]["modo"] != "z") fallas.Add("al quedar listo el proveedor no recibio lo que esperaba");
            }, new ConfiguracionDeMetricas { cola_maxima = 5 });
            return fallas;
        }

        static IEnumerable<string> CodigoDelJuego() =>
            Directory.GetFiles("Assets", "*.cs", SearchOption.AllDirectories).Select(f => f.Replace('\\', '/'));

        [Coherencia("MET-SRV-01 el unico archivo que nombra al SDK de servicios de Unity es el proveedor de Unity Analytics")]
        public static List<string> Met_SoloElProveedor()
        {
            var fallas = new List<string>();
            string aguja = "Unity" + ".Services";
            const string permitido = CarpetaDeMetricas + "Proveedores/ProveedorUnityAnalytics.cs";
            bool estaEnElProveedor = false;
            foreach (var f in CodigoDelJuego())
            {
                if (!File.ReadAllText(f).Contains(aguja)) continue;
                if (f == permitido) estaEnElProveedor = true;
                else fallas.Add(f + " nombra a " + aguja);
            }
            if (!estaEnElProveedor) fallas.Add("el proveedor de Unity no usa el paquete oficial (" + permitido + ")");
            string manifiesto = File.ReadAllText("Packages/manifest.json");
            if (!manifiesto.Contains("\"com.unity.services.analytics\"")) fallas.Add("el paquete com.unity.services.analytics no esta en Packages/manifest.json");
            // El id del proyecto es configuracion (ProjectSettings), no codigo.
            var m = Regex.Match(File.ReadAllText("ProjectSettings/ProjectSettings.asset"), @"cloudProjectId:\s*([0-9a-f\-]{30,})");
            if (!m.Success) fallas.Add("ProjectSettings no tiene cloudProjectId");
            else foreach (var f in CodigoDelJuego()) if (File.ReadAllText(f).Contains(m.Groups[1].Value)) fallas.Add(f + " repite el id del proyecto de Unity");
            return fallas;
        }

        // ### nombre_evento ... | `param` | TIPO | ...
        static Dictionary<string, Dictionary<string, string>> LeerDoc(out Dictionary<string, string> contexto)
        {
            var eventos = new Dictionary<string, Dictionary<string, string>>();
            contexto = new Dictionary<string, string>();
            Dictionary<string, string> actual = null;
            foreach (var linea in File.ReadAllLines(DocDeMetricas))
            {
                if (linea.StartsWith("## ")) actual = linea.Contains("contexto") ? contexto : null;
                var t = Regex.Match(linea, @"^### ([A-Za-z0-9_]+)\s*$");
                if (t.Success) { actual = eventos[t.Groups[1].Value] = new Dictionary<string, string>(); continue; }
                var p = Regex.Match(linea, @"^\| `([A-Za-z0-9_]+)` \| (STRING|INTEGER|FLOAT|BOOLEAN) \|");
                if (p.Success && actual != null) actual[p.Groups[1].Value] = p.Groups[2].Value;
            }
            return eventos;
        }

        [Coherencia("MET-DOC-01 todo evento y parametro del codigo esta en Docs/METRICAS.md con el mismo tipo, y viceversa; nadie publica un evento fuera de catalogo")]
        public static List<string> Met_Documento()
        {
            var fallas = new List<string>();
            var doc = LeerDoc(out var contexto);
            foreach (var kv in CatalogoDeMetricas.Eventos)
            {
                if (!doc.TryGetValue(kv.Key, out var ps)) { fallas.Add($"{kv.Key} esta en el catalogo y no en {DocDeMetricas}"); continue; }
                foreach (var p in kv.Value)
                {
                    if (!ps.TryGetValue(p.Nombre, out var tipo)) fallas.Add($"{kv.Key}.{p.Nombre} no esta en {DocDeMetricas}");
                    else if (tipo != CatalogoDeMetricas.NombreEnUnity(p.Tipo)) fallas.Add($"{kv.Key}.{p.Nombre}: el documento dice {tipo} y el catalogo {CatalogoDeMetricas.NombreEnUnity(p.Tipo)}");
                }
                foreach (var p in ps.Keys) if (!kv.Value.Any(x => x.Nombre == p)) fallas.Add($"{kv.Key}.{p} esta en {DocDeMetricas} y no en el catalogo");
            }
            foreach (var k in doc.Keys) if (!CatalogoDeMetricas.Tiene(k)) fallas.Add($"{k} esta en {DocDeMetricas} y no en el catalogo");
            foreach (var p in CatalogoDeMetricas.Contexto)
                if (!contexto.TryGetValue(p.Nombre, out var tipo) || tipo != CatalogoDeMetricas.NombreEnUnity(p.Tipo)) fallas.Add($"el parametro de contexto {p.Nombre} no esta (o con otro tipo) en {DocDeMetricas}");
            if (contexto.Count != CatalogoDeMetricas.Contexto.Length) fallas.Add("el documento lista otros parametros de contexto que el catalogo");
            // Cada constante de EventosDeMetricas esta en el catalogo.
            var constantes = new Dictionary<string, string>();
            foreach (var c in typeof(EventosDeMetricas).GetFields())
            {
                string v = (string)c.GetRawConstantValue();
                constantes[c.Name] = v;
                if (!CatalogoDeMetricas.Tiene(v)) fallas.Add($"EventosDeMetricas.{c.Name} = {v} no esta en el catalogo");
            }
            if (constantes.Count != CatalogoDeMetricas.Eventos.Count) fallas.Add($"hay {constantes.Count} constantes de evento y {CatalogoDeMetricas.Eventos.Count} eventos en el catalogo");
            // Cada Publicar del codigo usa un evento del catalogo.
            var publicar = new Regex(@"MetricasBus\.Publicar\(\s*(?:(?:SP\.Metricas\.)?EventosDeMetricas\.(\w+)|""([^""]+)""|(\w[\w\.]*))");
            int usos = 0;
            foreach (var f in CodigoDelJuego())
            {
                if (f.Contains("/Editor/")) continue;
                foreach (Match m in publicar.Matches(File.ReadAllText(f)))
                {
                    usos++;
                    if (m.Groups[1].Success) { if (!constantes.ContainsKey(m.Groups[1].Value)) fallas.Add($"{f}: publica EventosDeMetricas.{m.Groups[1].Value}, que no existe"); }
                    else if (m.Groups[2].Success) { if (!CatalogoDeMetricas.Tiene(m.Groups[2].Value)) fallas.Add($"{f}: publica \"{m.Groups[2].Value}\", que no esta en el catalogo"); }
                    else fallas.Add($"{f}: publica un evento con nombre armado ({m.Groups[3].Value}); tiene que ser una constante de EventosDeMetricas");
                }
            }
            if (usos < 6) fallas.Add($"solo se encontraron {usos} llamados a MetricasBus.Publicar: la busqueda no esta mirando el codigo");
            return fallas;
        }

        [Coherencia("MET-NOM-01 los nombres cumplen las reglas de Unity Analytics: letra inicial, solo a-z 0-9 _, ninguno reservado, un solo tipo por nombre de parametro")]
        public static List<string> Met_Nombres()
        {
            var fallas = new List<string>();
            var valido = new Regex("^[a-z][a-z0-9_]*$");
            var reservadas = new HashSet<string>(File.ReadAllLines(CarpetaDeMetricas + "Editor/reservadas_unity.txt").Select(l => l.Trim().ToUpperInvariant()).Where(l => l.Length > 0));
            if (reservadas.Count < 500 || !reservadas.Contains("RECORD") || !reservadas.Contains("TIMESTAMP")) fallas.Add("la lista de nombres reservados esta incompleta (" + reservadas.Count + ")");
            var tipos = new Dictionary<string, TipoDeDato>();
            foreach (var kv in CatalogoDeMetricas.Eventos)
            {
                if (!valido.IsMatch(kv.Key) || kv.Key.Length > 50) fallas.Add("nombre de evento invalido: " + kv.Key);
                var vistos = new HashSet<string>();
                foreach (var p in kv.Value.Concat(CatalogoDeMetricas.Contexto))
                {
                    if (!valido.IsMatch(p.Nombre) || p.Nombre.Length > 50) fallas.Add($"nombre de parametro invalido: {kv.Key}.{p.Nombre}");
                    if (reservadas.Contains(p.Nombre.ToUpperInvariant())) fallas.Add($"{kv.Key}.{p.Nombre} es un nombre reservado de Unity Analytics");
                    if (!vistos.Add(p.Nombre)) fallas.Add($"{kv.Key} repite el parametro {p.Nombre}");
                    if (tipos.TryGetValue(p.Nombre, out var t) && t != p.Tipo) fallas.Add($"el parametro {p.Nombre} tiene dos tipos ({t} y {p.Tipo}): en Unity es uno solo por entorno");
                    tipos[p.Nombre] = p.Tipo;
                }
                if (vistos.Count > 20) fallas.Add($"{kv.Key} lleva {vistos.Count} parametros");
            }
            return fallas;
        }

        [Coherencia("MET-REC-01 el fin de partida anota el record con el modo y mapa del menu, avisa si lo supero y manda partida_fin con los contadores")]
        public static List<string> Met_Record()
        {
            var fallas = new List<string>();
            const string modo = "met_prueba", mapa = "mapa_record";
            ConFalso(fallas, (falso, proxy) =>
            {
                Records.Borrar(modo, mapa);
                PartidaActual.Elegir(modo, mapa);
                Partida.Empezar();
                var ini = falso.Ultimo(EventosDeMetricas.PartidaInicio);
                if (ini == null || (string)ini["modo"] != modo || (string)ini["mapa"] != mapa || !(bool)ini["desde_menu"] || (long)ini["intento"] != 1) fallas.Add("partida_inicio no llego con el modo y mapa del menu");
                for (int i = 0; i < 40; i++) Partida.ContarDisparo();
                for (int i = 0; i < 10; i++) Partida.ContarAcierto();
                for (int i = 0; i < 3; i++) Partida.ContarBaja();
                MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", "tecla"), ("abierta", true));
                MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", "tecla"), ("abierta", false));
                Partida.Muerte("enemigo_fusilero", new Vector3(1.2f, 0f, -3.4f));
                var muerte = falso.Ultimo(EventosDeMetricas.JugadorMuerte);
                if (muerte == null || (string)muerte["causa"] != "enemigo_fusilero" || (double)muerte["pos_x"] != 1.0 || (double)muerte["pos_z"] != -3.5 || (long)muerte["muerte_n"] != 1) fallas.Add("jugador_muerte no llego con causa y posicion");
                if (falso.Cuantos(EventosDeMetricas.PartidaFin) != 0) fallas.Add("contar disparos, aciertos o bajas publico un fin de partida");
                int antes = falso.Recibidos.Count;
                for (int i = 0; i < 1000; i++) { Partida.ContarDisparo(); Partida.ContarAcierto(); }
                if (falso.Recibidos.Count != antes) fallas.Add("contar disparos publica eventos (tienen que viajar sumados en el fin)");
                if (!Partida.Terminar(true, 1250, "objetivo cumplido", segundos: 222f)) fallas.Add("la primera partida no fue record");
                if (!Partida.UltimaFueRecord || Partida.RotuloDeRecord != Partida.TextoDeRecord) fallas.Add("la pantalla de resultado no se entera del record (UltimaFueRecord / RotuloDeRecord)");
                var marca = Records.Mejor(modo, mapa);
                if (!marca.Hay || marca.Puntaje != 1250 || Mathf.Abs(marca.Segundos - 222f) > 0.01f) fallas.Add($"el record guardado es {marca.Puntaje} en {marca.Segundos} s, se esperaba 1250 en 222");
                var fin = falso.Ultimo(EventosDeMetricas.PartidaFin);
                if (fin == null) { fallas.Add("no llego partida_fin"); return; }
                if ((string)fin["resultado"] != "victoria" || (long)fin["puntaje"] != 1250 || (long)fin["disparos"] != 1040 || (long)fin["aciertos"] != 1010 || (long)fin["punteria_pct"] != 97
                    || (long)fin["bajas"] != 3 || (long)fin["muertes"] != 1 || (long)fin["pausas"] != 1 || !(bool)fin["es_record"] || (double)fin["duracion_s"] != 222.0 || (string)fin["motivo"] != "objetivo_cumplido")
                    fallas.Add("partida_fin llego con otros contadores: " + fin.AJson());
                if (Partida.Terminar(true, 9999)) fallas.Add("terminar dos veces la misma partida volvio a anotar");
                if (falso.Cuantos(EventosDeMetricas.PartidaFin) != 1) fallas.Add("terminar dos veces mando dos partida_fin");
                // Segunda partida con menos puntaje: no es record y el guardado no cambia. Sin disparos, la punteria es -1.
                Partida.Empezar();
                if ((long)falso.Ultimo(EventosDeMetricas.PartidaInicio)["intento"] != 2) fallas.Add("el segundo intento no llego como intento 2");
                if (Partida.Terminar(false, 800, "escuadra caida", segundos: 100f) || Partida.UltimaFueRecord) fallas.Add("una partida con menos puntaje fue record");
                fin = falso.Ultimo(EventosDeMetricas.PartidaFin);
                if ((bool)fin["es_record"] || (string)fin["resultado"] != "derrota" || (long)fin["punteria_pct"] != -1) fallas.Add("la segunda partida_fin llego mal: " + fin.AJson());
                if (Records.Mejor(modo, mapa).Puntaje != 1250) fallas.Add("una partida peor piso el record");
                // Mismo puntaje en menos tiempo: record.
                Partida.Empezar();
                if (!Partida.Terminar(true, 1250, "", segundos: 200f)) fallas.Add("el mismo puntaje en menos tiempo no fue record");
                // Puntaje 0 (tutorial, derrota sin nada): nunca es record.
                Records.Borrar(modo, mapa);
                Partida.Empezar();
                if (Partida.Terminar(false, 0) || Records.Mejor(modo, mapa).Hay) fallas.Add("una partida de 0 puntos quedo como record");
                // Sin menu: el modo es el nombre de la escena.
                PartidaActual.Olvidar();
                Partida.Empezar();
                var suelta = falso.Ultimo(EventosDeMetricas.PartidaInicio);
                string escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name ?? "";
                if ((bool)suelta["desde_menu"] || (string)suelta["modo"] != escena.Trim().ToLowerInvariant().Replace(' ', '_')) fallas.Add("sin menu, el modo no es el nombre de la escena");
                Partida.Abandonar("al_menu");
                Records.Borrar(modo, mapa);
            });
            return fallas;
        }

        [Coherencia("MET-ABA-01 una partida sin terminar manda partida_abandono con los contadores; si el juego se cerro de golpe, sale en la visita siguiente")]
        public static List<string> Met_Abandono()
        {
            var fallas = new List<string>();
            ConFalso(fallas, (falso, proxy) =>
            {
                PartidaActual.Elegir("met_prueba", "mapa_abandono");
                Partida.Empezar();
                for (int i = 0; i < 8; i++) Partida.ContarDisparo();
                Partida.ContarBaja();
                MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", "boton"), ("abierta", true));
                Partida.Abandonar("al_menu");
                var a = falso.Ultimo(EventosDeMetricas.PartidaAbandono);
                if (a == null) { fallas.Add("no llego partida_abandono"); return; }
                if ((string)a["como"] != "al_menu" || (string)a["punto"] != "pausa" || (long)a["disparos"] != 8 || (long)a["bajas"] != 1 || (long)a["pausas"] != 1 || (long)a["paso"] != -1 || (string)a["mapa"] != "mapa_abandono")
                    fallas.Add("partida_abandono llego con otros datos: " + a.AJson());
                if (Partida.Activa) fallas.Add("despues de abandonar la partida sigue activa");
                if (falso.Cuantos(EventosDeMetricas.PartidaFin) != 0) fallas.Add("un abandono mando partida_fin");
                // Empezar otra con una sin terminar: la anterior cuenta como reinicio.
                Partida.Empezar();
                PartidaActual.Elegir("met_prueba", "otro_mapa");
                Partida.Empezar();
                if (falso.Cuantos(EventosDeMetricas.PartidaAbandono) != 2) fallas.Add("empezar otra partida con una abierta no mando el abandono de la primera");
                // Cierre de golpe: queda la marca; la visita siguiente la publica y la borra.
                TutorialMedido.Paso("moba", 3, 8);
                Partida.ContarDisparo();
                Partida.GuardarMarca();
                if (!PlayerPrefs.HasKey(Partida.ClaveDeMarca)) { fallas.Add("no quedo la marca de partida abierta"); return; }
                Partida.Reiniciar();   // como si arrancara de nuevo el juego
                falso.Recibidos.Clear();
                Partida.PublicarMarcaAnterior();
                a = falso.Ultimo(EventosDeMetricas.PartidaAbandono);
                if (a == null || (string)a["como"] != "cierre_anterior" || (string)a["mapa"] != "otro_mapa" || (long)a["disparos"] != 1 || (long)a["paso"] != 3) fallas.Add("la marca de cierre no se publico bien: " + (a == null ? "nada" : a.AJson()));
                if (PlayerPrefs.HasKey(Partida.ClaveDeMarca)) fallas.Add("la marca de cierre no se borro al publicarla");
                Partida.PublicarMarcaAnterior();
                if (falso.Cuantos(EventosDeMetricas.PartidaAbandono) != 1) fallas.Add("la marca de cierre se publico dos veces");
                // Tutorial: un evento por paso nuevo, no por repetir el mismo.
                falso.Recibidos.Clear();
                TutorialMedido.Reiniciar();
                TutorialMedido.Paso("rts", 0, 4); TutorialMedido.Paso("rts", 0, 4); TutorialMedido.Paso("rts", 1, 4);
                if (falso.Cuantos(EventosDeMetricas.TutorialPaso) != 2) fallas.Add($"tutorial_paso salio {falso.Cuantos(EventosDeMetricas.TutorialPaso)} veces para 2 pasos");
                TutorialMedido.Fin("rts", false, 1, 4);
                var f = falso.Ultimo(EventosDeMetricas.TutorialFin);
                if (f == null || (bool)f["completado"] || (long)f["paso"] != 1) fallas.Add("tutorial_fin no llego con el paso alcanzado");
            });
            return fallas;
        }

        [Coherencia("MET-MOD-01 todos los modos tienen su fin de partida enganchado (metricas y record) y sus contadores no publican por disparo")]
        public static List<string> Met_Modos()
        {
            var fallas = new List<string>();
            const string r = "Assets/_Project/Scripts/";
            var enganches = new (string archivo, string[] debeTener)[]
            {
                (r + "Presentation/GameOutcomeController.cs", new[] { "Medir(true, null)", "Medir(false, motivo)", "Partida.Terminar(" }),
                (r + "Mision/EstadisticasDeMision.cs", new[] { "Partida.Muerte(", "Partida.UltimaFueRecord", "TerminarPartida(" }),
                (r + "Zombis/JuegoZombi.cs", new[] { "Partida.Terminar(", "Partida.Muerte(" }),
                (r + "Zombis/Olas/JuegoDeOlas.cs", new[] { "Partida.Terminar(", "Partida.Muerte(" }),
                (r + "Zombis/Olas/Escuadra/OlasDirector.cs", new[] { "Partida.FijarPuntaje(" }),
                (r + "Moba/JuegoMoba.cs", new[] { "Partida.Terminar(", "Partida.Muerte(" }),
                (r + "Rts/RtsDirector.cs", new[] { "MedirFin();", "TerminarPartida(" }),
                (r + "Rts/RtsDirector.Red.cs", new[] { "MedirFin();" }),
                (r + "Dominio/DominioDirector.cs", new[] { "TerminarPartida(" }),
                (r + "Estandarte/BanderaDirector.cs", new[] { "TerminarPartida(" }),
                (r + "Secuencias/Secuencia.cs", new[] { "Partida.Terminar(", "Partida.Muerte(", "Partida.ContarDisparo()" }),
                (r + "Ambiente/Demo/NivelAmbiente.cs", new[] { "Partida.Terminar(true", "Partida.Terminar(false", "Partida.Muerte(", "Partida.ContarDisparo()" }),
                (r + "Tutorial/TutorialManager.cs", new[] { "TutorialMedido.Paso(", "TutorialMedido.Fin(", "Partida.Terminar(" }),
                (r + "Tutorial/Modos/PrimerosPasos.cs", new[] { "TutorialMedido.Paso(", "TutorialMedido.Fin(" }),
            };
            foreach (var (archivo, debeTener) in enganches)
            {
                if (!File.Exists(archivo)) { fallas.Add("no existe " + archivo); continue; }
                string t = File.ReadAllText(archivo);
                foreach (var d in debeTener) if (!t.Contains(d)) fallas.Add($"{archivo} ya no tiene el enganche {d}");
            }
            // Los contadores son enteros: ni eventos ni memoria.
            bool consentimiento = ConsentimientoDeMetricas.Activo;
            try
            {
                var falso = new ProveedorFalso();
                ConsentimientoDeMetricas.Activo = true;
                Partida.Reiniciar();
                ControladorDeMetricas.Arrancar(new ConfiguracionDeMetricas(), new IProveedorDeMetricas[] { falso });
                PartidaActual.Elegir("met_prueba", "basura");
                Partida.Empezar();
                Partida.ContarDisparo(); Partida.ContarAcierto(); Partida.ContarBaja();
                int eventos = falso.Recibidos.Count;
                long antes = GC.GetAllocatedBytesForCurrentThread();
                for (int i = 0; i < 20000; i++) { Partida.ContarDisparo(); Partida.ContarAcierto(); Partida.ContarBaja(); }
                long pedido = GC.GetAllocatedBytesForCurrentThread() - antes;
                if (pedido != 0) fallas.Add($"contar 20000 disparos, aciertos y bajas pidio {pedido} bytes (tiene que ser 0)");
                if (falso.Recibidos.Count != eventos) fallas.Add("contar disparos publico eventos");
                if (Partida.Disparos != 20001 || Partida.Aciertos != 20001 || Partida.Bajas != 20001) fallas.Add("los contadores no sumaron");
                Partida.Abandonar("al_menu");
            }
            catch (Exception e) { fallas.Add("excepcion: " + e.Message); }
            finally { ControladorDeMetricas.Detener(); Partida.Reiniciar(); PartidaActual.Olvidar(); ConsentimientoDeMetricas.Activo = consentimiento; }
            return fallas;
        }

        [Coherencia("MET-CFG-01 el proveedor y el entorno son configuracion (Resources): se lee, nombra proveedores conocidos y en el Editor no usa la nube")]
        public static List<string> Met_Configuracion()
        {
            var fallas = new List<string>();
            const string archivo = "Assets/_Project/Resources/" + ConfiguracionDeMetricas.Ruta + ".json";
            if (!File.Exists(archivo)) { fallas.Add("falta " + archivo); return fallas; }
            RecursosCache.Vaciar();
            var c = ConfiguracionDeMetricas.Cargar();
            var conocidos = new HashSet<string>(ControladorDeMetricas.ProveedoresConocidos) { "ninguno" };
            foreach (var p in (c.proveedores ?? new string[0]).Concat(c.proveedores_en_editor ?? new string[0]))
                if (!conocidos.Contains(p)) fallas.Add("la configuracion nombra un proveedor desconocido: " + p);
            if (c.proveedores == null || !c.proveedores.Contains("unity")) fallas.Add("el juego publicado no usa el proveedor unity");
            if (!c.proveedores.Contains("local")) fallas.Add("el juego publicado no guarda el registro local");
            if (c.proveedores_en_editor != null && c.proveedores_en_editor.Contains("unity")) fallas.Add("en el Editor se mandarian eventos de prueba al panel de Unity");
            if (string.IsNullOrEmpty(c.entorno)) fallas.Add("la configuracion no dice el entorno");
            if (c.cola_maxima < 10 || c.cola_maxima > 5000) fallas.Add("tope de cola fuera de rango: " + c.cola_maxima);
            if (!c.EsSinPartida("SC_MainMenu")) fallas.Add("el menu figura como partida");
            var creados = ControladorDeMetricas.Crear(new[] { "local", "falso", "ninguno" });
            if (creados.Count != 2 || !(creados[0] is ProveedorLocal) || !(creados[1] is ProveedorFalso)) fallas.Add("la fabrica no crea los proveedores por nombre");
            if (string.Join(",", ControladorDeMetricas.Elegidos(c)) != string.Join(",", c.proveedores_en_editor)) fallas.Add("en el Editor no se eligen los proveedores_en_editor");
            // Cambiar de proveedor sin tocar el juego: se registra uno nuevo por nombre.
            ControladorDeMetricas.Registrar("otra_nube", () => new ProveedorFalso());
            if (ControladorDeMetricas.Crear(new[] { "otra_nube" }).Count != 1) fallas.Add("no se pudo registrar un proveedor nuevo por nombre");
            return fallas;
        }

        [Coherencia("MET-LOC-01 el registro local deja una linea JSON por evento en un archivo y guarda solo los ultimos N en memoria")]
        public static List<string> Met_Local()
        {
            var fallas = new List<string>();
            bool consentimiento = ConsentimientoDeMetricas.Activo;
            string carpeta = Path.GetFullPath("Temp/met_local_prueba");
            try
            {
                if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true);
                ProveedorLocal.CarpetaForzada = carpeta;
                ConsentimientoDeMetricas.Activo = true;
                ControladorDeMetricas.Arrancar(new ConfiguracionDeMetricas { local_ultimos = 3 }, new IProveedorDeMetricas[] { new ProveedorLocal() });
                for (int i = 0; i < 5; i++) MetricasBus.Publicar(EventosDeMetricas.MapaElegido, ("modo", "zombis"), ("mapa", "comilla\"y\\barra" + i));
                if (!File.Exists(ProveedorLocal.Archivo)) { fallas.Add("no se escribio " + ProveedorLocal.Archivo); return fallas; }
                var lineas = File.ReadAllLines(ProveedorLocal.Archivo);
                if (lineas.Length != 5) fallas.Add($"el archivo tiene {lineas.Length} lineas, se esperaban 5");
                foreach (var l in lineas)
                    if (!Regex.IsMatch(l, @"^\{""evento"":""mapa_elegido"",""momento"":""\d{4}-\d\d-\d\dT\d\d:\d\d:\d\dZ"",""datos"":\{""modo"":""zombis"",""mapa"":""comilla\\""y\\\\barra\d"",""version_juego"":""[^""]*"",""plataforma"":""editor"",""t_sesion_s"":\d+\}\}$"))
                        fallas.Add("linea con otro formato: " + l);
                if (ProveedorLocal.Ultimos.Count != 3) fallas.Add($"en memoria quedaron {ProveedorLocal.Ultimos.Count}, el tope era 3");
                ConsentimientoDeMetricas.Activo = false;
                MetricasBus.Publicar(EventosDeMetricas.ModoElegido, ("modo", "x"));
                if (File.ReadAllLines(ProveedorLocal.Archivo).Length != 5 || ProveedorLocal.Ultimos.Count != 0) fallas.Add("con el consentimiento apagado el registro local siguio escribiendo o guardando");
            }
            catch (Exception e) { fallas.Add("excepcion: " + e.Message); }
            finally
            {
                ControladorDeMetricas.Detener();
                ProveedorLocal.CarpetaForzada = null;
                ConsentimientoDeMetricas.Activo = consentimiento;
            }
            return fallas;
        }
    }
}
