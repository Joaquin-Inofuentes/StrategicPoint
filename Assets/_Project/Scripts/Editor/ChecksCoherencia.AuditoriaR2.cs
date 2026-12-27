using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Enemigos;
using SP.Niveles;
using SP.Vehicles;

namespace SP.EditorTools
{
    // COH-DOM-30..32, COH-NIV-PC-01..02, COH-VEH-ATR y COH-NIV-N3-06: hallazgos de la auditoria de la ronda 2.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-DOM-30")]
        static void DomReagrupamientoContraLaBolaDeNieve()
        {
            var m = new Marcador(100000, 10000f);
            m.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);
            for (int i = 2; i < 5; i++) m.FijarDueno(i, TeamId.Enemy);
            m.Tick(30f);
            DomExigir(!m.Reagrupando(TeamId.Player), "las reglas puras reagrupan sin habilitar");
            m.HabilitarReagrupamiento(TeamId.Player, true);
            m.HabilitarReagrupamiento(TeamId.Enemy, true);
            m.Tick(ReglasDeDominio.SegundosDeDesventajaParaReagrupar - 1f);
            DomExigir(!m.Reagrupando(TeamId.Player), "reagrupa antes de los 20 s");
            m.Tick(2f);
            DomExigir(m.Reagrupando(TeamId.Player) && !m.Reagrupando(TeamId.Enemy), "no reagrupa con 2 banderas menos durante 20 s");
            DomExigir(m.BanderasDeCupo(TeamId.Player) == 3 && m.BanderasDe(TeamId.Player) == 1, "no usa el cupo de 3 banderas");
            DomExigir(m.BanderasDeCupo(TeamId.Enemy) == 3, "al que va ganando se le cambio el cupo");
            m.FijarPresencia(ReglasDeDominio.BanderaB, 1, 0);
            m.Tick(2f);
            float esperado = ReglasDeDominio.CapturaPorSegundo * ReglasDeDominio.CapturaAlReagrupar * 2f;
            DomExigir(Mathf.Abs(m.Banderas[ReglasDeDominio.BanderaB].Progreso - esperado) < 1f, $"captura {m.Banderas[1].Progreso:0.0} y no {esperado:0.0}");
            m.FijarDueno(ReglasDeDominio.BanderaC, TeamId.Player);
            m.Tick(0.1f);
            DomExigir(!m.Reagrupando(TeamId.Player), "no termina al quedar a 1 bandera");

            foreach (var dificultad in new[] { NivelDificultad.Facil, NivelDificultad.Medio })
            {
                var d = DomEscenario();
                try
                {
                    d.Endurecer(dificultad);
                    // Primero el jugador atras, despues el rival.
                    foreach (var atrasado in new[] { TeamId.Player, TeamId.Enemy })
                    {
                        var otro = ReglasDeDominio.Rival(atrasado);
                        for (int i = 0; i < 5; i++) d.Tablero.FijarDueno(i, i < 3 ? otro : (TeamId?)null);
                        d.Tablero.FijarDueno(ReglasDeDominio.BanderaE, atrasado);
                        int antes = d.Tienda.Conteo(atrasado, TipoDeCompra.Fusilero).Soldados, tandas = d.Reagrupamientos;
                        for (int i = 0; i < 220; i++) d.TickPartida(0.1f);
                        bool toca = atrasado == TeamId.Player || dificultad != NivelDificultad.Facil;
                        DomExigir(d.Tablero.Reagrupando(atrasado) == toca, $"{dificultad}: reagrupamiento de {atrasado} = {!toca}");
                        if (toca) DomExigir(d.Reagrupamientos > tandas && d.Tienda.Conteo(atrasado, TipoDeCompra.Fusilero).Soldados >= antes + ReglasDeDominio.RefuerzosAlReagrupar,
                            $"{dificultad}: a {atrasado} no le llegan los 4 fusileros");
                    }
                    if (dificultad == NivelDificultad.Medio) DomExigir(DesafioDeDominio.De(dificultad).ConContraofensiva, "en NORMAL falta la contraofensiva rival");
                }
                finally { Dificultad.SoltarModoDeDominio(); d.Liberar(); }
            }
        }

        [Coherencia("COH-DOM-31")]
        static void DomVecinasPorDistancia()
        {
            var cruce = new Vector3[5];
            for (int i = 0; i < 5; i++) cruce[i] = MapaDeDominio.Bandera(i);
            Vecinas("Cruce", ComandanteIA.CalcularVecinas(cruce), "123|024|0134|024|123");
            var bruma = new Vector3[5];
            for (int i = 0; i < 5; i++) bruma[i] = new Vector3(Plano_Bruma.Banderas[i].x, 0f, Plano_Bruma.Banderas[i].y);
            Vecinas("Bruma", ComandanteIA.CalcularVecinas(bruma), "23|24|0134|02|12");
        }

        static void Vecinas(string mapa, int[][] v, string esperado)
        {
            var filas = new string[v.Length];
            for (int i = 0; i < v.Length; i++) filas[i] = string.Concat(v[i]);
            string dio = string.Join("|", filas);
            DomExigir(dio == esperado, $"{mapa}: vecinas {dio} y no {esperado}");
        }

        [Coherencia("COH-DOM-32")]
        static void DomMorteroSoloSiAlcanza()
        {
            var d = DomEscenario();
            try
            {
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaE, TeamId.Enemy);   // a 76 m de A: fuera del alcance
                var objetivo = d.PosicionDe(ReglasDeDominio.BanderaA);
                var sitio = d.Tienda.SitioDeMortero(TeamId.Enemy, objetivo);
                float a = sitio.HasValue ? Vector3.Distance(sitio.Value, objetivo) : -1f;
                DomExigir(a >= 25f && a <= 60f, $"mortero a {a:0} m del objetivo");
            }
            finally { d.Liberar(); }
        }

        static T AbrirNivel<T>(string nombre) where T : DirectorDeNivelBase
        {
            string ruta = KitDePlano.Dir + nombre + ".unity";
            DomExigir(File.Exists(ruta), nombre + " no esta generada");
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            foreach (var go in escena.GetRootGameObjects())
            {
                var d = go.GetComponentInChildren<T>(true);
                if (d != null) { Physics.SyncTransforms(); return d; }
            }
            throw new System.Exception(nombre + " sin " + typeof(T).Name);
        }

        static void LimpiarNivel()
        {
            PuntoDeControlDeNivel.Olvidar();
            SP.Mision.EstadoDePartida.Reiniciar();
            GuiaDeNivel.Reiniciar();
        }

        [Coherencia("COH-NIV-PC-01")]
        static void PuntoDeControlSinMorterosQueResucitan()
        {
            try
            {
                var d = AbrirNivel<Nivel5_LaAntena>("SC_Nivel5");
                PuntoDeControlDeNivel.Guardar(d.gameObject.scene.name, new PuntoDeControlDeNivel.Punto { fase = 3 });
                d.Iniciar();
                DomExigir(!PuntoDeControlDeNivel.Hay(d.gameObject.scene.name), "una partida nueva conserva el punto de la anterior");
                d.Reanudar(new PuntoDeControlDeNivel.Punto { fase = 2, reloj = 95f, posicion = d.Marcador("M_Antena").position });
                DomExigir(Mathf.Approximately(d.Reloj, 95f), $"el reloj vuelve a {d.Reloj:0}");
                foreach (var e in Object.FindObjectsByType<EnemigoMortero>(FindObjectsInactive.Include))
                    DomExigir(e.Soldado != null && !e.Soldado.Health.IsAlive, "al reanudar despues de los morteros hay uno vivo");
                foreach (var s in Object.FindObjectsByType<Soldier>(FindObjectsInactive.Include))
                    DomExigir(!s.name.StartsWith("Mortero_N5"), "se vuelven a crear los operadores de mortero");

                // El montaje en partida llega dos cuadros despues: se reproduce matando ANTES de montar.
                var operador = d.CrearEnemigo("Operador_Diferido", d.Marcador("M_Mortero_1").position);
                var mortero = operador.gameObject.AddComponent<EnemigoMortero>();
                operador.Health.AplicarDanoDeGuion(operador.Health.Current);
                mortero.Montar();
                DomExigir(!operador.Health.IsAlive && !mortero.Montado, "montar despues de muerto lo resucita");
            }
            finally { LimpiarNivel(); }
        }

        [Coherencia("COH-NIV-PC-02")]
        static void PuntoDeControlGuardaLaAlarma()
        {
            try
            {
                var d = AbrirNivel<Nivel4_RefineriaEnLlamas>("SC_Nivel4");
                d.Iniciar();
                d.Sonar();
                var punto = d.TomarPunto(d.Marcador("M_Inicio").position);
                DomExigir(punto.alarma, "el punto no guarda la alarma");
                LimpiarNivel();
                d = AbrirNivel<Nivel4_RefineriaEnLlamas>("SC_Nivel4");
                d.Iniciar();
                punto.fase = d.IndiceDeFase(Nivel4_RefineriaEnLlamas.FaseDeHuida);   // el numero lo da el nivel
                DomExigir(punto.fase > 0, "N4 no tiene la fase de huida");
                d.Reanudar(punto);
                DomExigir(d.Huyendo && d.Alarma && !d.Sigilo, $"al reintentar la huida: alarma={d.Alarma} sigilo={d.Sigilo}");
                DomExigir(string.IsNullOrEmpty(SP.Presentation.GameOutcomeController.NotaDeResultado), "nota de sigilo regalada");
            }
            finally { LimpiarNivel(); SP.Presentation.GameOutcomeController.NotaDeResultado = null; }
        }

        [Coherencia("COH-VEH-ATR")]
        static void AtropelloConTope()
        {
            var d = DomEscenario();
            var vehiculo = new GameObject("VehiculoDePrueba");
            var relojDeAntes = Atropello.Reloj;
            try
            {
                float ahora = 100f;
                Atropello.Reloj = () => ahora;
                var victima = DomSoldado(d, TeamId.Enemy, Vector3.forward * 0.5f);
                victima.Health.EscalarMaximo(1000, 1f);
                int vida = victima.Health.Current;
                Atropello.Barrer(vehiculo.transform, null, 24f, null);
                DomExigir(vida - victima.Health.Current == Atropello.DanioMaximo, $"un golpe quita {vida - victima.Health.Current}");
                ahora += 0.5f;
                victima.transform.position = vehiculo.transform.position;
                DomExigir(Atropello.Barrer(vehiculo.transform, null, 24f, null) == 0, "golpea dos veces en menos de 1 s");
                ahora += 0.6f;
                victima.transform.position = vehiculo.transform.position;
                DomExigir(Atropello.Barrer(vehiculo.transform, null, 24f, null) == 1, "no vuelve a golpear pasado 1 s");
            }
            finally { Atropello.Reloj = relojDeAntes; Object.DestroyImmediate(vehiculo); d.Liberar(); }
        }

        [Coherencia("COH-NIV-N3-06")]
        static void SenderoConHolgura()
        {
            var d = AbrirNivel<Nivel3_PuenteCortado>("SC_Nivel3");
            GameObject sendero = null;
            foreach (var r in d.transform.root.GetComponentsInChildren<Transform>(true))
                if (r.name == "Sendero_Seguro") sendero = r.gameObject;
            DomExigir(sendero != null, "sin sendero");
            var limites = sendero.GetComponentInChildren<Renderer>().bounds;
            DomExigir(limites.size.x >= 3.9f, $"sendero de {limites.size.x:0.0} m");
            foreach (var mina in d.Serie("M_Mina_"))
            {
                float margen = Mathf.Abs(mina.position.x - limites.center.x) - limites.extents.x;
                DomExigir(margen >= MinaDeZapador.RadioDeVehiculo, $"{mina.name} a {margen:0.0} m del borde del sendero");
            }
            LimpiarNivel();
        }
    }
}
