// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections;
using DaVinci.VFXFinal.Integration.SP.Checks;
using SP.Core;
using SP.Operacion;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // VFXFinal (WP-18): checks de misión de la integración de efectos (anexo F SP, sección 4). Otro archivo de la misma clase parcial:
    // no se edita ninguno de StrategicPoint. Se registran solos (patrón ^Bug(\d{3})([a-z]?)$) y se corren SIEMPRE con
    // CorrerLista (cada uno en un Play fresco), nunca con CorrerTodos (lista negra):
    //
    //   return SP.EditorTools.ChecksBugs065.CorrerLista("Bug850a,Bug850b");
    //   o el arrancador: -executeMethod DaVinci.VFXFinal.Integration.SP.Checks.VfxChecksLauncher.Correr -vfxchecks g2
    //
    // Los dos niveles: Cuarteles-bosque desde Arrancar(1) hasta la fase Huir (851, 852, 853) y la Ciudad desde Arrancar(5) hasta
    // Victoria (855, 856); el recorrido completo (857) hace los dos seguidos. La letra dice el modo, que VfxPreparadorDeModo deja en
    // SessionState antes de entrar en Play y el arranque del puente lee (PED-W18-02/03):
    //   a = efectos encendidos (todos, con la compuerta armada) · b = efectos apagados (todos) · 850b = integración apagada.
    // Cada check mide criterios con números (VfxEvaluacion), escribe Logs/vfx_checks/<check>.json y deja 3 capturas en
    // Assets/Validacion~/vfx/<check>_<n>.jpg. El nombre del criterio que falla va en la línea del informe.
    public static partial class ChecksBugs065
    {
        // ================================================================ 850: humo con la integración encendida y apagada

        // 850a: la integración arranca en la Operación, la cámara usa el renderer de efectos, el clima y el viento del Bosque se
        // disparan, el intercambio de materiales está aplicado, y 60 s de combate provocado llegan al dominio (daño, muerte,
        // explosión) y a los cues (gate G2).
        static IEnumerator Bug850a()
        {
            return VfxMision("Bug850a", "humo integración encendida", 1, null, s => VfxGuionHumo(s));
        }

        static IEnumerable VfxGuionHumo(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(5f)) yield return x;
            VfxCapturar();
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeHumo - 5f)) yield return x;
            VfxCapturar();

            int indice = VfxEscena.IndiceDeRenderer(CamaraPrincipal.Actual);
            s.Medir("indiceDeRenderer", indice);
            s.Agregar(new VfxCriterio("H2", indice >= 1, "renderer de la cámara principal: índice " + VfxTextoIndice(indice) + " (se espera el de efectos, 1 o más)"));
            string gate = SessionState.GetString(VfxModoDeCheck.ClaveGate, "G2");
            int minimo = gate == "G3" ? VfxCriterios.MaterialesIntercambiadosG3 : VfxCriterios.MaterialesIntercambiadosG2;
            int intercambiados = VfxEscena.ContarRenderersConMaterialNuestro();
            s.Medir("renderersConMaterialVFXF", intercambiados);
            // H3: en G2 alcanza la tabla de prueba de W13 (1 renderer). Los >= 1000 de G3 dependen de las variantes SP de los grafos
            // SH-OP-01/SH-OP-03/SH-TR-01 que arma otro paquete (PED-W25-01): ahí es informativo y lo dice, no se fuerza.
            bool dependeDeOtro = gate == "G3";
            s.Agregar(new VfxCriterio("H3", intercambiados >= minimo, intercambiados + " renderers con material VFXF_ (mínimo " + minimo + " en " + gate + ")"
                + (dependeDeOtro ? "; DEPENDENCIA: variantes SP de los grafos (PED-W25-01), informativo hasta que existan" : string.Empty), dependeDeOtro));

            long dominio0 = s.Recorder.TotalDominio, cues0 = s.Recorder.TotalCues;
            int danio0 = s.Recorder.DominioDeTipo("DamageObserved"), muerte0 = s.Recorder.DominioDeTipo("DeathObserved");
            int explosion0 = s.Recorder.DominioDeTipo("ExplosionObserved"), golpe0 = s.Recorder.DominioDeTipo("HitZoneResolved");
            foreach (var x in VfxCombate(VfxCriterios.SegundosDeCombateG2)) yield return x;
            VfxCapturar();
            int danio = s.Recorder.DominioDeTipo("DamageObserved") - danio0, muerte = s.Recorder.DominioDeTipo("DeathObserved") - muerte0;
            int explosion = s.Recorder.DominioDeTipo("ExplosionObserved") - explosion0, golpe = s.Recorder.DominioDeTipo("HitZoneResolved") - golpe0;
            long cues = s.Recorder.TotalCues - cues0;
            s.Agregar(new VfxCriterio("G1", danio > 0 && muerte > 0 && explosion > 0,
                "combate de " + VfxCriterios.SegundosDeCombateG2 + " s: DamageObserved " + danio + ", DeathObserved " + muerte + ", ExplosionObserved " + explosion
                + ", HitZoneResolved " + golpe + " (mensajes de dominio " + (s.Recorder.TotalDominio - dominio0) + ")"));
            s.Agregar(new VfxCriterio("G2", cues > 0, cues + " cues entregados durante el combate"));
        }

        // 850b: con la integración apagada (como -vfxoff) no hay nada nuestro, la cámara queda en el renderer por defecto y los
        // materiales son los originales, también después de 20 s de combate provocado (nada se crea tarde).
        static IEnumerator Bug850b()
        {
            if (!Application.isPlaying) { Fin("FALLO el editor no esta en Play"); yield break; }
            if (OperacionDirector.Instancia == null) { Fin("FALLO no hay OperacionDirector (SC_Operacion)"); yield break; }
            SubidaDeBug.Habilitada = false;
            VfxReiniciarContadores();
            var s = new VfxSesionDeCheck("Bug850b");
            vfxSesion = s;
            int errores0 = erroresDeConsola;
            string r = OperacionPrueba.Arrancar(1);
            if (r.StartsWith("ERROR", StringComparison.Ordinal)) { s.Dispose(); vfxSesion = null; Fin("FALLO " + r); yield break; }
            ModoDios.Poner(true);
            foreach (var x in VfxEsperar(3f)) yield return x;
            s.Enganchar();
            VfxCriterioDeModo(s);
            VfxCriteriosDeApagado(s, "Z", "al arrancar");
            VfxCapturar();
            foreach (var x in VfxCombate(20f)) yield return x;
            VfxCapturar();
            foreach (var x in VfxEsperar(2f)) yield return x;
            VfxCriteriosDeApagado(s, "Y", "después de 20 s de combate");
            VfxCapturar();
            VfxMedirContadores(s);
            string linea = s.Cerrar("integración apagada", erroresDeConsola - errores0, false);
            s.Dispose(); vfxSesion = null;
            Fin(linea);
        }

        static void VfxCriteriosDeApagado(VfxSesionDeCheck s, string p, string cuando)
        {
            VfxEscena.BuscarAmbito(out int ambitos);
            int objetos = VfxEscena.ContarObjetosNuestros(null, out _);
            int componentes = VfxEscena.ContarComponentesNuestros();
            int materiales = VfxEscena.ContarRenderersConMaterialNuestro();
            int indice = VfxEscena.IndiceDeRenderer(CamaraPrincipal.Actual);
            s.Agregar(new VfxCriterio(p + "1", ambitos == 0, ambitos + " ámbitos de efectos construidos " + cuando));
            s.Agregar(new VfxCriterio(p + "2", objetos == 0, objetos + " objetos VFXF_ " + cuando));
            s.Agregar(new VfxCriterio(p + "3", componentes == 0, componentes + " componentes DaVinci.VFXFinal " + cuando));
            s.Agregar(new VfxCriterio(p + "4", indice == -1 || indice == 0, "renderer de la cámara " + VfxTextoIndice(indice) + " " + cuando + " (se espera -1 o 0)"));
            s.Agregar(new VfxCriterio(p + "5", materiales == 0, materiales + " renderers con material VFXF_ " + cuando));
        }

        static string VfxTextoIndice(int i) => i == int.MinValue ? "desconocido" : i.ToString(System.Globalization.CultureInfo.InvariantCulture);

        // ================================================================ Bosque (Cuarteles): Arrancar(1) .. fase Huir

        // 851: Infiltrar. Disparo a un muro, a un enemigo, a la cabeza; baja; reflector; generador (logro Apagón).
        static IEnumerator Bug851a() { return VfxMision("Bug851a", "Bosque 1 Infiltrar, efectos encendidos", 1, null, s => VfxGuionInfiltrar(s)); }
        static IEnumerator Bug851b() { return VfxMision("Bug851b", "Bosque 1 Infiltrar, efectos apagados", 1, null, s => VfxGuionInfiltrar(s)); }

        static IEnumerable VfxGuionInfiltrar(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(2f)) yield return x;
            VfxCapturar();
            var muro = VfxDestruible(VfxPosicionDelJugador(), 60f, m => !VfxEsVegetacion(m));
            if (muro != null)
            {
                foreach (var x in VfxRafaga(() => VfxCentro(muro), 4)) yield return x;
                VfxGolpear(muro, Mathf.Max(1, muro.MaxHealth / 3));
            }
            var e = VfxEnemigo();
            if (e != null)
            {
                var blanco = e;
                foreach (var x in VfxRafaga(() => VfxPecho(blanco), 3)) yield return x;
                foreach (var x in VfxTiroALaCabeza(blanco)) yield return x;
                foreach (var x in VfxEsperar(0.4f)) yield return x;
                VfxMatar(blanco, true);
            }
            foreach (var x in VfxEsperar(0.5f)) yield return x;
            VfxMatar(VfxEnemigo());
            VfxCapturar();
            bool reflector = VfxRomperReflector();
            foreach (var x in VfxEsperar(1f)) yield return x;
            bool generador = VfxTirarGenerador();
            foreach (var x in VfxEsperar(3f)) yield return x;
            VfxCapturar();
            // PED-W25-06 (3): una explosión cerca de la cámara (SH-TR-01, PS-01 y PP-01; la del generador puede caer a más de 60 m)
            var arbol = VfxDestruible(VfxPosicionDelJugador(), 40f, VfxEsVegetacion);
            VfxGranadaSobre(arbol != null ? arbol.transform.position : VfxPosicionDelJugador() + VfxDireccionDelJugador() * 12f);
            foreach (var x in VfxEsperar(5f)) yield return x;   // mecha, explosión y contagio a la vegetación
            VfxCapturar();
            s.Agregar(new VfxCriterio("X1", vfxDisparos >= 4 && vfxBajas >= 1 && generador && vfxGranadas >= 1,
                "provocado: disparos " + vfxDisparos + " (mínimo 4), bajas " + vfxBajas + ", muro " + (muro != null) + ", reflector roto " + reflector + ", generador caído " + generador
                + ", granada cercana " + vfxGranadas + " (sobre un árbol a 40 m o menos: " + (arbol != null) + ")"));
            VfxNivel(s, "Bosque");
            s.Agregar(new VfxCriterio("S1", s.Recorder.DominioDeTipo("SubObjectiveCompleted") > 0,
                "SubObjectiveCompleted " + s.Recorder.DominioDeTipo("SubObjectiveCompleted") + " (generador/reflector; LG-06 y logro Apagón)", true));
        }

        // 852: Puestos. Daño por etapas a una torre hasta tirarla; carga explosiva; granada con la G junto a vegetación.
        static IEnumerator Bug852a() { return VfxMision("Bug852a", "Bosque 2 Puestos, efectos encendidos", 2, null, s => VfxGuionPuestos(s)); }
        static IEnumerator Bug852b() { return VfxMision("Bug852b", "Bosque 2 Puestos, efectos apagados", 2, null, s => VfxGuionPuestos(s)); }

        static IEnumerable VfxGuionPuestos(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(1.5f)) yield return x;
            foreach (var x in VfxTirarTorre()) yield return x;
            VfxCapturar();
            foreach (var x in VfxVolarCarga()) yield return x;
            VfxCapturar();
            foreach (var x in VfxGranadaConLaG()) yield return x;
            var planta = VfxDestruible(VfxPosicionDelJugador(), 80f, VfxEsVegetacion);
            if (planta != null) VfxGranadaSobre(planta.transform.position);
            VfxPrender();
            foreach (var x in VfxEsperar(5f)) yield return x;   // mecha, explosión y contagio a la vegetación (4 m)
            VfxCapturar();
            s.Agregar(new VfxCriterio("X1", vfxGolpesADestruibles >= 1 && vfxGranadas >= 1,
                "provocado: golpes a destruibles " + vfxGolpesADestruibles + ", granadas " + vfxGranadas + " (con la G: " + vfxGranadaConG + "), vegetación cerca " + (planta != null)));
            s.Agregar(new VfxCriterio("X2", vfxGranadaConG >= 1, "granada lanzada con la tecla de la granada en el teclado virtual: " + vfxGranadaConG, true));
            VfxNivel(s, "Bosque");
        }

        // 853: Centro de datos. Cuatro bajas seguidas (dos dentro de la ventana de multibaja); recoger; terminal; salto a Huir.
        static IEnumerator Bug853a() { return VfxMision("Bug853a", "Bosque 3 Centro de datos hasta Huir, efectos encendidos", 3, FaseOperacion.Huir, s => VfxGuionCentro(s)); }
        static IEnumerator Bug853b() { return VfxMision("Bug853b", "Bosque 3 Centro de datos hasta Huir, efectos apagados", 3, FaseOperacion.Huir, s => VfxGuionCentro(s)); }

        static IEnumerable VfxGuionCentro(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(1.5f)) yield return x;
            foreach (var x in VfxBajasSeguidas(4, 0.3f)) yield return x;
            VfxCapturar();
            bool arma = VfxRecoger();
            foreach (var x in VfxEsperar(1.5f)) yield return x;
            var d = OperacionDirector.Instancia;
            d.DejarTerminalVoladaYa();
            foreach (var x in VfxEsperar(1.5f)) yield return x;
            d.AbrirSalidaNortePorPrueba(true);
            foreach (var x in VfxEsperar(1.5f)) yield return x;
            VfxCapturar();
            VfxNivel(s, "Bosque");   // antes del salto: la capa todavía está en Bosque
            string r = OperacionPrueba.Arrancar(4);   // fin del tramo Bosque: entra Huir (LG-08, cambio de perfil a Ruta)
            foreach (var x in VfxEsperar(4f)) yield return x;
            VfxCapturar();
            s.Agregar(new VfxCriterio("X1", vfxBajas >= 4, "provocado: bajas seguidas " + vfxBajas + " (mínimo 4), arma del piso " + arma + "; salto: " + r));
            s.Agregar(new VfxCriterio("S1", s.Recorder.DominioDeTipo("LevelSegmentChanged") > 0,
                "LevelSegmentChanged " + s.Recorder.DominioDeTipo("LevelSegmentChanged") + " (Bosque a Ruta; el dominio sigue aunque los efectos estén apagados)"));
        }

        // 854: Ruta (Huir). Destruir un vehículo; impactos en metal; sin lluvia ni niebla nuestras (coherencia C3).
        static IEnumerator Bug854a() { return VfxMision("Bug854a", "Ruta 4 Huir", 4, FaseOperacion.Huir, s => VfxGuionHuir(s)); }

        static IEnumerable VfxGuionHuir(VfxSesionDeCheck s)
        {
            var d = OperacionDirector.Instancia;
            if (!d.EnTanque) d.Embarcar();
            foreach (var x in VfxEsperar(2f)) yield return x;
            VfxCapturar();
            foreach (var x in VfxDestruirVehiculo(20f)) yield return x;
            VfxCapturar();
            // PED-W25-06 (2): en Ruta el fuego sale de 4 barriles y 4 cajas (SH-TR-03, PS-03, SH-EL-02 obligatorios en Ruta)
            var barril = VfxDestruible(VfxPosicionDelJugador(), 150f, m => m.EsExplosivo);
            if (barril != null) { VfxGolpear(barril, barril.MaxHealth); foreach (var x in VfxEsperar(4f)) yield return x; }
            var caja = VfxDestruible(VfxPosicionDelJugador(), 150f, m => !m.EsExplosivo && !VfxEsVegetacion(m));
            if (caja != null) VfxGolpear(caja, Mathf.Max(1, caja.MaxHealth / 3));
            VfxPrender();
            VfxCapturar();
            foreach (var x in VfxCombate(8f)) yield return x;
            VfxCapturar();
            s.Agregar(new VfxCriterio("X1", vfxDisparos >= 5 && barril != null,
                "provocado: disparos " + vfxDisparos + " (mínimo 5), autos destruidos " + d.AutosDestruidos + ", en tanque " + d.EnTanque
                + ", barril roto " + (barril != null) + ", caja golpeada " + (caja != null)));
            VfxNivel(s, "Ruta");
        }

        // ================================================================ Ciudad: Arrancar(5) .. Victoria

        // 855: Resistir. Mobiliario de la mansión por etapas; luminaria; bajas; tiro a la cabeza; granada con la G.
        static IEnumerator Bug855a() { return VfxMision("Bug855a", "Ciudad 5 Resistir, efectos encendidos", 5, null, s => VfxGuionResistir(s)); }
        static IEnumerator Bug855b() { return VfxMision("Bug855b", "Ciudad 5 Resistir, efectos apagados", 5, null, s => VfxGuionResistir(s)); }

        static IEnumerable VfxGuionResistir(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(2f)) yield return x;
            VfxCapturar();
            var mueble = VfxDestruible(MansionGeometria.CentroDeLaAzotea, 120f, m => MansionGeometria.Dentro(m.transform.position, 2f) && !VfxEsVegetacion(m))
                ?? VfxDestruible(VfxPosicionDelJugador(), 60f, m => !VfxEsVegetacion(m));
            if (mueble != null) foreach (var x in VfxDanioPorEtapas(mueble, 3, 0.7f)) yield return x;
            bool luminaria = VfxRomperLuminaria(VfxPosicionDelJugador());
            var e = VfxEnemigo();
            if (e != null)
            {
                var blanco = e;
                foreach (var x in VfxRafaga(() => VfxPecho(blanco), 2)) yield return x;
                foreach (var x in VfxTiroALaCabeza(blanco)) yield return x;
            }
            foreach (var x in VfxBajasSeguidas(4, 0.3f)) yield return x;
            VfxCapturar();
            foreach (var x in VfxGranadaConLaG()) yield return x;
            var g = VfxEnemigo(60f);
            VfxGranadaSobre(g != null ? g.transform.position : VfxPosicionDelJugador() + VfxDireccionDelJugador() * 10f);
            foreach (var x in VfxEsperar(5f)) yield return x;
            VfxCapturar();
            s.Agregar(new VfxCriterio("X1", vfxBajas >= 2 && vfxGolpesADestruibles >= 1 && vfxGranadas >= 1,
                "provocado: bajas " + vfxBajas + ", golpes a destruibles " + vfxGolpesADestruibles + " (mueble de la mansión " + (mueble != null) + "), luminaria rota "
                + luminaria + ", granadas " + vfxGranadas + " (con la G: " + vfxGranadaConG + ")"));
            VfxNivel(s, "Ciudad");
        }

        // 856: Extraer. Bengala del helipuerto; subir al helicóptero; Victoria sin excepciones durante la toma final.
        static IEnumerator Bug856a() { return VfxMision("Bug856a", "Ciudad 6 Extraer hasta Victoria, efectos encendidos", 6, FaseOperacion.Victoria, s => VfxGuionExtraer(s)); }
        static IEnumerator Bug856b() { return VfxMision("Bug856b", "Ciudad 6 Extraer hasta Victoria, efectos apagados", 6, FaseOperacion.Victoria, s => VfxGuionExtraer(s)); }

        static IEnumerable VfxGuionExtraer(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(3f)) yield return x;   // la bengala del objetivo y el aviso de objetivo
            VfxCapturar();
            VfxNivel(s, "Ciudad");   // antes de subir al helicóptero
            foreach (var x in VfxSubirYGanar(s)) yield return x;
        }

        static IEnumerable VfxSubirYGanar(VfxSesionDeCheck s)
        {
            var d = OperacionDirector.Instancia;
            d.SubirAlHeli();
            float t0 = Time.realtimeSinceStartup;
            bool capturada = false;
            while (d.Fase != FaseOperacion.Victoria && Time.realtimeSinceStartup - t0 < VfxCriterios.SegundosHastaVictoria)
            {
                if (!capturada && d.TomaFinalActiva) { capturada = true; VfxCapturar(); }
                VfxActualizar();
                yield return null;
            }
            s.Medir("segundosHastaVictoria", Time.realtimeSinceStartup - t0);
            foreach (var x in VfxEsperar(2.5f)) yield return x;
            VfxCapturar();
            s.Agregar(new VfxCriterio("S2", s.Recorder.DominioDeTipo("GameWon") > 0, "GameWon " + s.Recorder.DominioDeTipo("GameWon") + " en el dominio (LG-10, logro Veterano)", true));
        }

        // ================================================================ 857: recorrido completo (los dos niveles seguidos)

        // Seis saltos con combate provocado en cada uno; Bosque hasta Huir y Ciudad hasta Victoria. Cobertura = unión de los
        // obligatorios de los tres tramos de uso_en_juego.json; sin fugas.
        static IEnumerator Bug857a() { return VfxMision("Bug857a", "recorrido completo, efectos encendidos", 1, FaseOperacion.Victoria, s => VfxGuionRecorrido(s)); }
        static IEnumerator Bug857b() { return VfxMision("Bug857b", "recorrido completo, efectos apagados", 1, FaseOperacion.Victoria, s => VfxGuionRecorrido(s)); }

        static IEnumerable VfxGuionRecorrido(VfxSesionDeCheck s)
        {
            var d = OperacionDirector.Instancia;
            var fases = new System.Text.StringBuilder();
            float seg = VfxCriterios.SegundosDeCombatePorObjetivo;
            // Bosque
            foreach (var x in VfxCombate(seg)) yield return x;
            foreach (var x in VfxGolpeAlJugador()) yield return x;
            VfxTirarGenerador(); VfxRomperReflector();
            foreach (var x in VfxEsperar(2f)) yield return x;
            VfxCapturar();
            fases.Append(d.Fase).Append(' ');
            OperacionPrueba.Arrancar(2);
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeAsiento)) yield return x;
            foreach (var x in VfxCombate(seg)) yield return x;
            foreach (var x in VfxTirarTorre()) yield return x;
            foreach (var x in VfxVolarCarga()) yield return x;
            foreach (var x in VfxGranadaConLaG()) yield return x;
            VfxPrender();
            foreach (var x in VfxEsperar(2f)) yield return x;
            fases.Append(d.Fase).Append(' ');
            OperacionPrueba.Arrancar(3);
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeAsiento)) yield return x;
            foreach (var x in VfxCombate(seg)) yield return x;
            foreach (var x in VfxBajasSeguidas(4, 0.3f)) yield return x;
            VfxRecoger();
            d.DejarTerminalVoladaYa();
            foreach (var x in VfxEsperar(1.5f)) yield return x;
            fases.Append(d.Fase).Append(' ');
            // Ruta
            OperacionPrueba.Arrancar(4);
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeAsiento)) yield return x;
            bool huir = d.Fase == FaseOperacion.Huir;
            foreach (var x in VfxGolpeAlJugador()) yield return x;
            if (!d.EnTanque) d.Embarcar();
            foreach (var x in VfxCombate(seg)) yield return x;
            VfxPrender();
            foreach (var x in VfxEsperar(2f)) yield return x;
            foreach (var x in VfxDestruirVehiculo(10f)) yield return x;
            VfxCapturar();
            fases.Append(d.Fase).Append(' ');
            // Ciudad
            OperacionPrueba.Arrancar(5);
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeAsiento)) yield return x;
            foreach (var x in VfxCombate(seg)) yield return x;
            foreach (var x in VfxGolpeAlJugador()) yield return x;
            var mueble = VfxDestruible(VfxPosicionDelJugador(), 60f, m => !VfxEsVegetacion(m));
            if (mueble != null) foreach (var x in VfxDanioPorEtapas(mueble, 3, 0.6f)) yield return x;
            VfxRomperLuminaria(VfxPosicionDelJugador());
            fases.Append(d.Fase).Append(' ');
            OperacionPrueba.Arrancar(6);
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeAsiento + 1.5f)) yield return x;
            fases.Append(d.Fase).Append(' ');
            foreach (var x in VfxSubirYGanar(s)) yield return x;
            fases.Append(d.Fase);
            s.Agregar(new VfxCriterio("F0", huir, "el Bosque terminó en Huir (" + huir + "); fases recorridas: " + fases));
            s.Agregar(new VfxCriterio("X1", vfxBajas >= 6 && vfxGranadas >= 3,
                "provocado en total: disparos " + vfxDisparos + ", bajas " + vfxBajas + " (mínimo 6), granadas " + vfxGranadas + " (mínimo 3), golpes " + vfxGolpesADestruibles));
            s.Agregar(new VfxCriterio("S1", s.Recorder.CambiosDeTramo >= 2, s.Recorder.CambiosDeTramo + " cambios de tramo vistos (Bosque, Ruta y Ciudad)"));
        }

        // ================================================================ 859: derrota

        static IEnumerator Bug859a() { return VfxMision("Bug859a", "derrota", 3, FaseOperacion.Derrota, s => VfxGuionDerrota(s)); }

        static IEnumerable VfxGuionDerrota(VfxSesionDeCheck s)
        {
            foreach (var x in VfxCombate(5f)) yield return x;
            OperacionDirector.Instancia.Perder("prueba VFXF");
            foreach (var x in VfxEsperar(4f)) yield return x;
            VfxCapturar();
            s.Agregar(new VfxCriterio("S2", s.Recorder.DominioDeTipo("MissionFailed") > 0, "MissionFailed " + s.Recorder.DominioDeTipo("MissionFailed") + " en el dominio"));
        }

        // ================================================================ 881: estrés

        // 30 explosiones, 200 impactos y 20 bajas en 10 s (en la Ciudad): cupos de partículas y calcomanías respetados, sin excepciones;
        // la basura por cuadro se compara con 881b (mismo guion con los efectos apagados) en resultado.json.
        static IEnumerator Bug881a() { return VfxMision("Bug881a", "estrés, efectos encendidos", 5, null, s => VfxGuionEstres(s)); }
        static IEnumerator Bug881b() { return VfxMision("Bug881b", "estrés, efectos apagados", 5, null, s => VfxGuionEstres(s)); }

        static IEnumerable VfxGuionEstres(VfxSesionDeCheck s)
        {
            foreach (var x in VfxEsperar(1f)) yield return x;
            var ambito = s.Ambito != null ? s.Ambito.transform : null;
            int enemigos0 = VfxEnemigosVivos();
            var tiradores = new System.Collections.Generic.List<SP.Actors.Soldier>();
            var driver = SP.Player.PlayerInputDriver.Activo;
            if (driver != null && driver.Squad != null) foreach (var t in driver.Squad) if (VfxVivo(t) && t.Weapon != null) tiradores.Add(t);
            int impactos = 0, maxParticulas = 0, maxCalcomanias = 0;
            float t0 = Time.realtimeSinceStartup, proxExplosion = t0, proxBaja = t0, proxMuestra = t0;
            s.ReiniciarBasura();
            var centro = VfxPosicionDelJugador();
            int k = 0;
            while (Time.realtimeSinceStartup - t0 < VfxCriterios.SegundosDeEstres
                || (impactos < VfxCriterios.ImpactosDeEstres && Time.realtimeSinceStartup - t0 < VfxCriterios.SegundosDeEstresMaximo))
            {
                float ahora = Time.realtimeSinceStartup;
                if (ahora >= proxExplosion && vfxGranadas < VfxCriterios.ExplosionesDeEstres)
                {
                    proxExplosion = ahora + VfxCriterios.SegundosDeEstres / VfxCriterios.ExplosionesDeEstres * 0.9f;
                    float ang = k++ * 2.39996f;
                    VfxGranadaSobre(centro + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * (8f + (k % 5) * 4f));
                }
                if (ahora >= proxBaja && vfxBajas < VfxCriterios.BajasDeEstres)
                {
                    proxBaja = ahora + VfxCriterios.SegundosDeEstres / VfxCriterios.BajasDeEstres * 0.9f;
                    VfxMatar(VfxEnemigo());
                }
                foreach (var tirador in tiradores)
                {
                    if (impactos >= VfxCriterios.ImpactosDeEstres || !VfxVivo(tirador)) continue;
                    float ang = (impactos * 0.7f) % 6.283f;
                    Vector3 blanco = centro + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * 9f;
                    Vector3 dir = (blanco - (tirador.transform.position + Vector3.up * 1.5f)).normalized;
                    Vector3 boca = blanco + Vector3.up * 1.2f - dir * 2.5f;
                    if (tirador.Weapon.TryFire(boca, (blanco - boca).normalized, 0f, boca)) { impactos++; vfxDisparos++; }
                }
                if (ahora >= proxMuestra)
                {
                    proxMuestra = ahora + 0.5f;
                    maxParticulas = Mathf.Max(maxParticulas, VfxEscena.ContarParticulas(ambito));
                    maxCalcomanias = Mathf.Max(maxCalcomanias, VfxEscena.ContarCalcomanias(ambito));
                }
                VfxActualizar();
                yield return null;
            }
            VfxCapturar();
            float duracion = Time.realtimeSinceStartup - t0;
            s.Medir("segundosDeEstres", duracion);
            double basura = s.BasuraMediaPorCuadro;
            foreach (var x in VfxEsperar(3f)) yield return x;
            maxParticulas = Mathf.Max(maxParticulas, VfxEscena.ContarParticulas(ambito));
            maxCalcomanias = Mathf.Max(maxCalcomanias, VfxEscena.ContarCalcomanias(ambito));
            VfxCapturar();
            int bajasPosibles = Mathf.Min(VfxCriterios.BajasDeEstres, enemigos0);
            s.Medir("impactosDeEstres", impactos);
            s.Medir("explosionesDeEstres", vfxGranadas);
            s.Medir("bajasDeEstres", vfxBajas);
            s.Medir("particulasMaximas", maxParticulas);
            s.Medir("calcomaniasMaximas", maxCalcomanias);
            s.Medir("basuraMediaEnEstres", basura);
            s.Agregar(new VfxCriterio("K1", vfxGranadas >= VfxCriterios.ExplosionesDeEstres && impactos >= VfxCriterios.ImpactosDeEstres && vfxBajas >= bajasPosibles,
                "en " + duracion.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " s (tope " + VfxCriterios.SegundosDeEstresMaximo + "): explosiones " + vfxGranadas + "/" + VfxCriterios.ExplosionesDeEstres + ", impactos " + impactos + "/" + VfxCriterios.ImpactosDeEstres
                + " (" + tiradores.Count + " tiradores), bajas " + vfxBajas + "/" + bajasPosibles + " (enemigos vivos al empezar " + enemigos0 + ")"));
            s.Agregar(new VfxCriterio("K2", maxParticulas <= VfxCriterios.CupoDeParticulas, "partículas nuestras máximas " + maxParticulas + " (cupo " + VfxCriterios.CupoDeParticulas + ")"));
            s.Agregar(new VfxCriterio("K3", maxCalcomanias <= VfxCriterios.CupoDeCalcomanias, "calcomanías nuestras máximas " + maxCalcomanias + " (cupo " + VfxCriterios.CupoDeCalcomanias + ")"));
            s.Agregar(new VfxCriterio("K4", !double.IsNaN(basura), "basura media por cuadro en estrés " + (double.IsNaN(basura) ? "sin medir" : basura.ToString("0", System.Globalization.CultureInfo.InvariantCulture) + " bytes")
                + " (de todo el Editor; la parte nuestra sale de comparar con 881b en resultado.json)", true));
        }

        // ================================================================ armazón común

        // Arranca en el objetivo, engancha el registrador, toma la línea de base, corre el guion, espera la cola y evalúa: modo, ámbito,
        // fase final, cobertura y coherencia (a) o todo apagado (b), y limpieza. Siempre termina con Fin().
        static IEnumerator VfxMision(string check, string titulo, int objetivo, FaseOperacion? faseFinal, Func<VfxSesionDeCheck, IEnumerable> guion)
        {
            if (!Application.isPlaying) { Fin("FALLO el editor no esta en Play"); yield break; }
            var d = OperacionDirector.Instancia;
            if (d == null) { Fin("FALLO no hay OperacionDirector (SC_Operacion)"); yield break; }
            SubidaDeBug.Habilitada = false;
            VfxReiniciarContadores();
            var s = new VfxSesionDeCheck(check);
            vfxSesion = s;
            int errores0 = erroresDeConsola;
            string r = OperacionPrueba.Arrancar(objetivo);
            if (r.StartsWith("ERROR", StringComparison.Ordinal)) { s.Dispose(); vfxSesion = null; Fin("FALLO " + r); yield break; }
            ModoDios.Poner(true);
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeAsiento)) yield return x;
            s.Enganchar();
            s.MarcarBase();
            VfxCriterioDeModo(s);
            s.Agregar(new VfxCriterio("H1", s.AmbitosConstruidos == 1 && s.Ambito != null,
                s.AmbitosConstruidos + " ámbitos de efectos construidos (se espera 1)" + (s.Ambito != null ? ": " + s.Ambito.name : string.Empty)));
            s.Agregar(new VfxCriterio("R1", s.EstadoDelRelevo == "relevo", "observador de la compuerta: " + s.EstadoDelRelevo + "; ajustes por efecto " + s.TieneAjustes, true));

            foreach (var x in guion(s)) yield return x;
            foreach (var x in VfxEsperar(VfxCriterios.SegundosDeCola)) yield return x;

            if (faseFinal.HasValue)
                s.Agregar(new VfxCriterio("F1", d.Fase == faseFinal.Value, "fase final " + d.Fase + " (se espera " + faseFinal.Value + ")"));
            if (s.Efectos == VfxModoDeCheck.EfectosNinguno)
                VfxEvaluacion.TodoApagado(s.Recorder, s.VistasAlquiladasMaximo, s.VistasAlquiladasBase, s.Criterios);
            else
            {
                UsoEnJuego uso = VfxEscena.CargarUso(out string motivo);
                if (uso == null) s.Agregar(new VfxCriterio("C1", false, motivo));
                else { VfxEvaluacion.Cobertura(check, s.Recorder, uso, s.Criterios); VfxEvaluacion.Coherencia(s.Recorder, uso, s.Criterios); }
            }
            VfxMedirContadores(s);
            string linea = s.Cerrar(titulo, erroresDeConsola - errores0);
            s.Dispose(); vfxSesion = null;
            if (Time.timeScale != 1f && (d.Fase == FaseOperacion.Victoria || d.Fase == FaseOperacion.Derrota)) Time.timeScale = 1f;   // la pantalla de resultado deja cámara lenta (como Bug406u)
            Fin(linea);
        }

        static void VfxCriterioDeModo(VfxSesionDeCheck s)
        {
            s.Agregar(new VfxCriterio("M1", s.ModoCorrecto, "modo del Play: integración '" + s.Integracion + "', efectos '" + s.Efectos + "' (se espera '"
                + VfxModoDeCheck.Integracion(s.Check) + "', '" + VfxModoDeCheck.Efectos(s.Check) + "'"
                + (s.ModoCorrecto ? ")" : "; correr con CorrerLista aislado o con el arrancador, y el arranque tiene que leer el modo: PED-W18-02/03)")));
        }
    }
}
