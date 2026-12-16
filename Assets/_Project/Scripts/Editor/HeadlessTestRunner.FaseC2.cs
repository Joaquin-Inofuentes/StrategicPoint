using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Vehicles;

namespace SP.EditorTools
{
    // FASE C2 (2026-12-14): TODAS las entidades respetan los coeficientes de dificultad (Facil / Medio / Dificil), sin excepcion.
    // Mide los valores REALES instanciados (vida maxima, dano que llega, cantidad, granadas) para cada dificultad, comprueba que la escala es
    // idempotente (llamarla de nuevo, o reiniciar la vida, no la duplica) y vuelca la tabla a validaciones/dificultad_medicion.md.
    public static partial class HeadlessTestRunner
    {
        static void RunPhaseC2(GameObject soldierPrefab, Vehicle vehicle, Color colorEnemy, ProjectilePool pool)
        {
            TestLog.Phase("FASE C2 - coeficientes de dificultad en todas las entidades");
            bool activaPrevia = Dificultad.Activa; var nivelPrevio = Dificultad.Actual;
            bool adaptativaPrevia = DificultadAdaptativa.Habilitada;   // 2026-12-15: el multiplicador adaptativo lleva una ola senoidal de Time.time (+-12 %) y un rasgo por enemigo (+-15 %): medir la MATRIZ de dificultad con ella encendida daba un orden Medio/Dificil que dependia del reloj del editor (intermitente)
            var md = new StringBuilder("| Entidad / magnitud | FACIL | MEDIO | DIFICIL |\n|---|---|---|---|\n");
            var tabla = new Dictionary<string, string[]>();
            void Fila(string k, int i, string v) { if (!tabla.TryGetValue(k, out var a)) tabla[k] = a = new string[3]; a[i] = v; }
            int baseVeh = vehicle.Health.MaxHealth; var bandoPrevio = vehicle.Bando;
            var danoEnemigoSobreAliado = new float[3]; var danoAliadoSobreEnemigo = new float[3]; var danoJugadorSobreEnemigo = new float[3];
            var vidaEnemigo = new int[3]; var vidaAliado = new int[3]; var vidaVehEnemigo = new int[3]; var cantidades = new int[3]; var granadas = new int[3];
            try
            {
                Dificultad.Activa = true;
                DificultadAdaptativa.Habilitada = false;   // la matriz mide SOLO el coeficiente de dificultad; la adaptativa se comprueba aparte (mas abajo) acotada
                for (int n = 0; n < 3; n++)
                {
                    var nivel = (NivelDificultad)n; Dificultad.Actual = nivel;
                    var d = Dificultad.Datos(nivel); string nom = d.Nombre;
                    var enemigo = SpawnSoldier(soldierPrefab, "C2_E_" + nom, TeamId.Enemy, RoleType.Assault, new Vector3(40f + n * 6f, 0.8f, 40f), colorEnemy, pool, 100);
                    var aliado = SpawnSoldier(soldierPrefab, "C2_A_" + nom, TeamId.Player, RoleType.Assault, new Vector3(40f + n * 6f, 0.8f, 46f), Color.cyan, pool, 100);
                    var civil = SpawnSoldier(soldierPrefab, "C2_C_" + nom, TeamId.Player, RoleType.Civilian, new Vector3(40f + n * 6f, 0.8f, 52f), Color.white, pool, 100);

                    // ---- vida: soldados
                    Dificultad.AjustarVida(enemigo); Dificultad.AjustarVida(aliado); Dificultad.AjustarVida(civil);
                    int ee = Mathf.RoundToInt(100 * d.VidaEnemigos), aa = Mathf.RoundToInt(100 * d.VidaAliados);
                    Check($"[{nom}] enemigo: vida max {enemigo.Health.MaxHealth} = 100 x {d.VidaEnemigos:0.00}", enemigo.Health.MaxHealth == ee);
                    Check($"[{nom}] aliado: vida max {aliado.Health.MaxHealth} = 100 x {d.VidaAliados:0.00}", aliado.Health.MaxHealth == aa);
                    Check($"[{nom}] civil: sin cambio (x1)", civil.Health.MaxHealth == 100);
                    // idempotencia: repetir la pasada no vuelve a multiplicar
                    for (int r = 0; r < 3; r++) { Dificultad.AjustarVida(enemigo); Dificultad.AjustarVida(aliado); }
                    Check($"[{nom}] la escala es idempotente (3 pasadas mas: enemigo {enemigo.Health.MaxHealth}, aliado {aliado.Health.MaxHealth})", enemigo.Health.MaxHealth == ee && aliado.Health.MaxHealth == aa);
                    // reinicio de vida con otro valor (pesado, perro, refuerzo clonado): se vuelve a escalar DESDE LA BASE, una sola vez
                    enemigo.Health.Initialize(enemigo.Id, 300); Dificultad.AjustarVida(enemigo); Dificultad.AjustarVida(enemigo);
                    Check($"[{nom}] un pesado (300 base) queda en {Mathf.RoundToInt(300 * d.VidaEnemigos)} (hay {enemigo.Health.MaxHealth}) y VidaBase vuelve a 300", enemigo.Health.MaxHealth == Mathf.RoundToInt(300 * d.VidaEnemigos) && enemigo.Health.VidaBase == 300);
                    // revivir con el maximo ya escalado (Reanimacion) no compone el factor
                    int mx = aliado.Health.MaxHealth; aliado.Health.Initialize(aliado.Id, mx); Dificultad.AjustarVida(aliado);
                    Check($"[{nom}] revivir al aliado no compone la escala ({aliado.Health.MaxHealth})", aliado.Health.MaxHealth == mx);
                    enemigo.Health.Initialize(enemigo.Id, 100); Dificultad.AjustarVida(enemigo);
                    vidaEnemigo[n] = enemigo.Health.MaxHealth; vidaAliado[n] = aliado.Health.MaxHealth;

                    // ---- vida: vehiculo enemigo (heli / tanque) y del jugador
                    vehicle.Health.Initialize(-1, baseVeh); vehicle.MarcarBando(TeamId.Enemy);
                    Dificultad.EscalarVida(vehicle.Health, Dificultad.FactorDeVidaDe(vehicle)); Dificultad.EscalarVida(vehicle.Health, Dificultad.FactorDeVidaDe(vehicle));
                    int vv = Mathf.RoundToInt(baseVeh * d.VidaEnemigos);
                    Check($"[{nom}] vehiculo enemigo: vida max {vehicle.Health.MaxHealth} = {baseVeh} x {d.VidaEnemigos:0.00} (idempotente)", vehicle.Health.MaxHealth == vv);
                    vidaVehEnemigo[n] = vehicle.Health.MaxHealth;
                    vehicle.MarcarBando(TeamId.Player); Dificultad.EscalarVida(vehicle.Health, Dificultad.FactorDeVidaDe(vehicle));
                    Check($"[{nom}] el mismo vehiculo, ya del jugador, vuelve a su vida base {baseVeh} (hay {vehicle.Health.MaxHealth})", vehicle.Health.MaxHealth == baseVeh);

                    // ---- dano que llega (el golpe real a traves de Health.TakeDamage)
                    float Dano(Soldier atacante, Health victima, int bruto)
                    {
                        victima.Initialize(victima.ActorId, victima.MaxHealth); int antes = victima.Current;
                        victima.TakeDamage(bruto, atacante != null ? atacante.Id : -1);
                        return antes - victima.Current;
                    }
                    int hpA = aliado.Health.MaxHealth, hpE = enemigo.Health.MaxHealth;
                    float mEA = Dificultad.MultiplicadorDeDano(enemigo.Id, aliado.Health);
                    float esperadoEA = d.DanoEnemigos * DificultadAdaptativa.MultiplicadorEnemigo(enemigo.Id);
                    Check($"[{nom}] multiplicador enemigo->aliado {mEA:0.000} = dano enemigos x{d.DanoEnemigos:0.000} x adaptativa", Mathf.Abs(mEA - esperadoEA) < 0.001f);
                    danoEnemigoSobreAliado[n] = Dano(enemigo, aliado.Health, 40);
                    float ajuste = AjustesDeDano.Multiplicador(enemigo.Id, aliado.Health);   // el coeficiente de Configuraciones (enemigo 0,5 por defecto) va aparte de la dificultad
                    int espEA = Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(1, Mathf.RoundToInt(40 * esperadoEA)) * ajuste));
                    Check($"[{nom}] golpe enemigo de 40 a un aliado quita {danoEnemigoSobreAliado[n]} (esperado {espEA}: dificultad x{esperadoEA:0.000} y ajuste x{ajuste:0.00})", Mathf.Abs(danoEnemigoSobreAliado[n] - espEA) <= 1f);
                    float mAE = Dificultad.MultiplicadorDeDano(aliado.Id, enemigo.Health);
                    Check($"[{nom}] multiplicador aliado->enemigo {mAE:0.000} = dano aliados x{d.DanoAliados:0.000}", Mathf.Abs(mAE - d.DanoAliados) < 0.001f);
                    danoAliadoSobreEnemigo[n] = Dano(aliado, enemigo.Health, 20);
                    float ajusteAE = AjustesDeDano.Multiplicador(aliado.Id, enemigo.Health);
                    int espAE = Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(1, Mathf.RoundToInt(20 * d.DanoAliados)) * ajusteAE));
                    Check($"[{nom}] golpe aliado de 20 a un enemigo quita {danoAliadoSobreEnemigo[n]} (esperado {espAE}: dificultad x{d.DanoAliados:0.00} y ajuste x{ajusteAE:0.00})", Mathf.Abs(danoAliadoSobreEnemigo[n] - espAE) <= 1f);
                    // golpe sin dueno (torreta, helicoptero, cañon: ids -1/-2/-3) contra un soldado y contra un vehiculo del jugador
                    float mUnk = Dificultad.MultiplicadorDeDano(-2, aliado.Health);
                    Check($"[{nom}] golpe sin dueno a un aliado: x{mUnk:0.000} lleva el dano enemigo x{d.DanoEnemigos:0.000}", Mathf.Abs(mUnk - d.DanoEnemigos * DificultadAdaptativa.MultiplicadorEnemigo(-1)) < 0.001f);
                    float mVeh = Dificultad.MultiplicadorDeDano(-2, vehicle.Health);
                    float vidaVehJug = d.VidaAliados / Dificultad.FactorVidaAliadosGlobal;
                    Check($"[{nom}] golpe sin dueno al vehiculo del jugador (vacio): x{mVeh:0.000} = dano enemigo / vida aliada x{vidaVehJug:0.00}", Mathf.Abs(mVeh - d.DanoEnemigos * DificultadAdaptativa.MultiplicadorEnemigo(-1) / vidaVehJug) < 0.001f);
                    danoJugadorSobreEnemigo[n] = d.DanoJugador;

                    // ---- cantidad de enemigos por oleada y granadas
                    cantidades[n] = Dificultad.Cantidad(10); granadas[n] = d.GranadasEnemigas;
                    Check($"[{nom}] 10 enemigos de oleada base -> {cantidades[n]} (x{d.CantidadDeOleadas:0.00})", cantidades[n] == Mathf.Max(1, Mathf.RoundToInt(10 * d.CantidadDeOleadas)));
                    Check($"[{nom}] el tamano de la oleada del Mando escala con la dificultad ({SP.Operacion.OperacionDirector.CantidadEscalada(5, 1f * Dificultad.FactorDeCantidad)})", SP.Operacion.OperacionDirector.CantidadEscalada(5, Dificultad.FactorDeCantidad) == Mathf.Max(1, Mathf.RoundToInt(5 * d.CantidadDeOleadas)));
                    Check($"[{nom}] enemigos llevan {d.GranadasEnemigas} granada(s) y las tiran cada ~{SP.Ai.AiBrain.SegundosEntreGranadasIA * SP.Ai.AiBrain.RitmoDeGranadasDe(false):0} s", d.GranadasEnemigas >= 1 && d.GranadasEnemigas <= WeaponHolder.GranadasMaximas && SP.Ai.AiBrain.RitmoDeGranadasDe(false) >= 1f);
                    var cadencia = SP.Ai.AiBrain.SegundosEntreGranadasIA * SP.Ai.AiBrain.RitmoDeGranadasDe(false);
                    Fila("Granadas por enemigo", n, d.GranadasEnemigas.ToString()); Fila("Segundos entre granadas", n, cadencia.ToString("0"));
                    Fila("Vida enemigo (base 100)", n, vidaEnemigo[n].ToString()); Fila("Vida aliado (base 100)", n, vidaAliado[n].ToString());
                    Fila("Vida vehiculo enemigo (base " + baseVeh + ")", n, vidaVehEnemigo[n].ToString());
                    Fila("Dano enemigo->aliado (golpe de 40)", n, danoEnemigoSobreAliado[n].ToString("0")); Fila("Dano aliado->enemigo (golpe de 20)", n, danoAliadoSobreEnemigo[n].ToString("0"));
                    Fila("Dano del jugador (x)", n, d.DanoJugador.ToString("0.00")); Fila("Vida del jugador (divide el dano, x)", n, d.VidaJugador.ToString("0.00"));
                    Fila("Enemigos de una oleada de 10", n, cantidades[n].ToString());
                    foreach (var s in new[] { enemigo, aliado, civil }) Object.DestroyImmediate(s.gameObject);
                }
                // ---- monotonia entre dificultades: lo que prometen los nombres
                Check("el enemigo tiene mas vida cuanto mas dificil (FACIL < MEDIO < DIFICIL)", vidaEnemigo[0] < vidaEnemigo[1] && vidaEnemigo[1] < vidaEnemigo[2]);
                Check("el helicoptero/tanque enemigo tambien (vida)", vidaVehEnemigo[0] < vidaVehEnemigo[1] && vidaVehEnemigo[1] < vidaVehEnemigo[2]);
                Check("el aliado aguanta mas cuanto mas facil (vida)", vidaAliado[0] > vidaAliado[1] && vidaAliado[1] > vidaAliado[2]);
                Check("el enemigo pega mas cuanto mas dificil", danoEnemigoSobreAliado[0] < danoEnemigoSobreAliado[1] && danoEnemigoSobreAliado[1] < danoEnemigoSobreAliado[2]);
                Check("el aliado pega menos cuanto mas dificil", danoAliadoSobreEnemigo[0] > danoAliadoSobreEnemigo[1] && danoAliadoSobreEnemigo[1] >= danoAliadoSobreEnemigo[2]);
                Check("hay mas enemigos por oleada cuanto mas dificil", cantidades[0] < cantidades[1] && cantidades[1] < cantidades[2]);
                Check("los enemigos llevan mas granadas cuanto mas dificil", granadas[0] < granadas[1] && granadas[1] < granadas[2]);

                // ---- la adaptativa (encendida) queda acotada: ola +-12 % x rasgo +-15 % x factor, sin romper el orden entre dificultades mas alla de ese margen
                DificultadAdaptativa.Habilitada = true; DificultadAdaptativa.Forzado = 1f;
                { float minA = 1f, maxA = 1f; for (int id = 0; id < 64; id++) { float m = DificultadAdaptativa.MultiplicadorEnemigo(id); minA = Mathf.Min(minA, m); maxA = Mathf.Max(maxA, m); }
                  Check($"la adaptativa encendida queda entre x{minA:0.00} y x{maxA:0.00} (limites 0,70 y 1,40)", minA >= 0.70f && maxA <= 1.40f); }
                DificultadAdaptativa.Forzado = null; DificultadAdaptativa.Habilitada = false;

                // ---- fuera de la partida principal (tutorial, suite) nada cambia
                Dificultad.Activa = false;
                Check("sin partida principal Cantidad() no cambia nada (10 -> 10)", Dificultad.Cantidad(10) == 10 && Mathf.Approximately(Dificultad.FactorDeCantidad, 1f));
                Check("sin partida principal el enemigo no tira granadas (ritmo x1)", Mathf.Approximately(SP.Ai.AiBrain.RitmoDeGranadasDe(false), 1f));

                // ---- granada que sueltan los enemigos
                var pk = SP.Player.MunicionPickup.CrearGranada(new Vector3(60f, 0f, 60f));
                Check("el pickup de granada se crea con rombo y marca EsGranada", pk != null && pk.EsGranada && pk.GetComponentInChildren<SP.Presentation.InteractableDiamond>() != null);
                Check($"una de cada {1f / SP.Player.MunicionPickup.ProbabilidadDeGranada:0.0} bajas enemigas suelta una granada (p={SP.Player.MunicionPickup.ProbabilidadDeGranada:0.00})", SP.Player.MunicionPickup.ProbabilidadDeGranada > 0.1f && SP.Player.MunicionPickup.ProbabilidadDeGranada <= 1f);
                if (pk != null) Object.DestroyImmediate(pk.gameObject);

                var sb = new StringBuilder("# Medicion de la dificultad (suite headless, valores reales instanciados)\n\n" + md);
                foreach (var kv in tabla) sb.AppendLine($"| {kv.Key} | {kv.Value[0]} | {kv.Value[1]} | {kv.Value[2]} |");
                try
                {
                    string dir = @"C:\_Proyectos privados\DV_C6_Consignas\_Bugs_2026-12-14\validaciones";
                    if (Directory.Exists(dir)) File.WriteAllText(Path.Combine(dir, "dificultad_medicion.md"), sb.ToString(), new UTF8Encoding(true));
                }
                catch { }
            }
            finally
            {
                vehicle.MarcarBando(bandoPrevio); vehicle.Health.Initialize(-1, baseVeh);
                Dificultad.Actual = nivelPrevio; Dificultad.Activa = activaPrevia; DificultadAdaptativa.Habilitada = adaptativaPrevia; DificultadAdaptativa.Forzado = null;
            }
        }

        // Check permanente de destruccion: abre las 11 escenas jugables y exige 0 colisionadores solidos con arte que no sean destructibles
        // ni excepcion declarada (limite del mundo, suelo base, terreno, objetivo de mision). Se corre al final de RunAll (cambia de escena).
        static void ChecksDeDestruccionTotal()
        {
            TestLog.Phase("FASE C2 - destruccion total de todas las escenas jugables");
            string md = AuditoriaDeDestruccion.Auditar(null);
            int h = AuditoriaDeDestruccion.UltimosHallazgos;
            Check($"destruccion total: 0 colisionadores solidos sin destruir fuera de las excepciones ({h} hallazgos en {AuditoriaDeDestruccion.Escenas.Length} escenas)", h == 0);

            // #53/#54: una camara de capturas guardada en una escena tapaba la vista del jugador (ver HeadlessTestRunner.Camaras.cs)
            try { ChecksDeCamarasEnEscenas(); }
            catch (System.Exception e) { Check("camaras (#53/#54): la auditoria de escenas fallo: " + e.Message, false); }

            // D2: mansion = solo perimetro + escaleras + losas indestructibles; todo lo demas (columnas, tabiques, mobiliario) destructible.
            try
            {
                AuditoriaDeMansion.AbrirYAuditar(null, out int v);
                Check($"mansion D2: estructura (perimetro/escalera/losa) indestructible y el resto destructible ({v} violaciones)", v == 0);

                int ab = AuditoriaDeMansion.UltimosAbiertosAzotea; var huecos = AuditoriaDeMansion.UltimosHuecosAzotea;
                Check($"azotea D2: limites altos cerrados en todo el perimetro, nadie salta al vacio ({ab} huecos {string.Join(", ", huecos.GetRange(0, System.Math.Min(3, huecos.Count)))})", ab == 0);
            }
            catch (System.Exception e) { Check("mansion D2: auditoria sin excepcion (" + e.Message + ")", false); }

            // G1 (#64-#78): regla corregida de la Operacion (casas, muros de objetivo y celdas indestructibles; torres y props destructibles).
            ChecksG1();
            ChecksH1();   // #79/#80: tope global de escombros, presupuestos por frame y vigilante de atascos
            ChecksH2();   // picos de ms con rafagas de cohetes: indice de adornos, NonAlloc, asentado temprano, NavMesh en rafaga
            ChecksI1();   // pedidos #81-#90: tutorial, botiquin, vehiculos x1,5, cuchillo, helipuerto, Halcon, RTS en la azotea
        }
    }
}
