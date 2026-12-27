using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;

namespace SP.Estandarte
{
    public struct ResultadoDeBandera
    {
        public bool Termino;
        public TeamId Ganador;
        public float Segundos;
        public int Capturas, Robos, Devoluciones, Bajas, RondasPropias, RondasRivales;
    }

    // Los numeros de combate de la partida simulada salen de una unidad y un arma REALES del juego; aca no hay ninguno propio.
    public struct PerfilDeCombate
    {
        public int Vida;
        public float Velocidad, Alcance, RadioDelCuerpo, Dispersion, DanoPorSegundo;

        public static PerfilDeCombate De(Soldier s)
        {
            var arma = WeaponCatalog.Get(WeaponKind.Rifle);
            float tiros = (AiBrain.RafagaMin + AiBrain.RafagaMax) * 0.5f;
            float rafaga = (tiros - 1f) * arma.Cooldown + (AiBrain.PausaMin + AiBrain.PausaMax) * 0.5f;
            float cargador = arma.MagazineSize / tiros * rafaga + arma.ReloadDuration;
            var agente = s.GetComponent<UnityEngine.AI.NavMeshAgent>();
            return new PerfilDeCombate
            {
                Vida = s.Health.MaxHealth,
                Velocidad = s.Motor.MoveSpeed,
                // Fuera de Play la dificultad no esta activa y la IA no amplia el alcance: se aplica igual que jugando.
                Alcance = s.Brain.EffectiveAttackRange * (SP.Core.Dificultad.Activa ? 1f : AiBrain.AmpliacionDeAtaque),
                RadioDelCuerpo = agente != null ? agente.radius : 0.45f,
                Dispersion = s.Team == TeamId.Enemy ? AiBrain.DispersionMinEnemigo : AiBrain.DispersionMinAliado,
                DanoPorSegundo = arma.MagazineSize * arma.Damage / cargador,
            };
        }

        // Probabilidad de acertar a esta distancia: el desvio horizontal es parejo en +-Dispersion grados.
        public float Punteria(float distancia) => Mathf.Min(1f, Mathf.Atan2(RadioDelCuerpo, Mathf.Max(0.5f, distancia)) * Mathf.Rad2Deg / Dispersion);
    }

    // El mapa visto por la simulacion. Las pruebas lo arman con los colisionadores y el NavMesh de la escena real.
    public sealed class TerrenoDeBandera
    {
        public Vector3 CasaPropia = new Vector3(0f, 0f, -60f), CasaEnemiga = new Vector3(0f, 0f, 60f);
        public float Carril = 24f;
        public System.Func<Vector3, Vector3, bool> SeVen;                  // null = campo abierto
        public System.Func<Vector3, Vector3, Vector3> PasoHacia;           // proxima esquina del camino; null = linea recta
    }

    // Partida sin escena: las mismas reglas y los mismos roles, con tropas abstractas que caminan y se disparan.
    // Determinista por semilla; sirve para comprobar que las reglas terminan y que ningun lado tiene ventaja fija.
    public static class SimulacionDeBandera
    {
        sealed class Tropa { public int Id; public TeamId Bando; public Vector3 Posicion, Esquina; public float Vida, Espera; }
        const float Paso = 0.25f;
        // Cuanto avanza con un blanco a la vista respecto de sin el. MEDIDO en 6 partidas reales (dos mapas, IA en los dos
        // bandos): 0,50. Lo vuelve a medir PartidaDeBanderaAutomatica (avanceConBlanco / avanceSinBlanco).
        public const float AvanceConBlanco = 0.5f;

        public static ResultadoDeBandera Correr(int semilla, PerfilDeCombate perfil, TerrenoDeBandera terreno = null, int capturas = 3, int rondas = 2, float segundos = 360f, float limite = 3600f)
        {
            var azar = new System.Random(semilla);
            if (terreno == null) terreno = new TerrenoDeBandera();
            var p = new PartidaDeBandera(terreno.CasaPropia, terreno.CasaEnemiga, capturas, rondas, segundos);
            var r = new ResultadoDeBandera();
            p.VentajaEnEmpate = azar.Next(2) == 0 ? TeamId.Player : TeamId.Enemy;
            p.Tomada += (b, id) => r.Robos++;
            p.Capturada += (b, id) => r.Capturas++;
            p.Devuelta += (b, id) => r.Devoluciones++;
            var tropas = new List<Tropa>();
            for (int i = 0; i < ReglasDeBandera.TropaPorBando * 2; i++)
            {
                var t = new Tropa { Id = i + 1, Bando = i % 2 == 0 ? TeamId.Player : TeamId.Enemy };
                Reaparecer(t, p, azar, perfil);
                tropas.Add(t);
            }
            p.RondaEmpieza += () => { foreach (var t in tropas) Reaparecer(t, p, azar, perfil); };
            var gente = new List<Participante>();
            var roles = new[] { new Dictionary<int, OrdenDeRol>(), new Dictionary<int, OrdenDeRol>() };
            var vivos = new List<UnidadDeRol>();
            float t_ = 0f, reloj = 0f;
            var dano = new float[tropas.Count];
            while (p.Fase != FaseDeBandera.Terminada && t_ < limite)
            {
                t_ += Paso;
                if ((reloj -= Paso) <= 0f)
                {
                    reloj = 1f;
                    for (int b = 0; b < 2; b++)
                    {
                        vivos.Clear();
                        foreach (var t in tropas) if ((int)t.Bando == b && t.Vida > 0f) vivos.Add(new UnidadDeRol { Id = t.Id, Posicion = t.Posicion });
                        RolesDeBandera.Asignar((TeamId)b, p, vivos, terreno.Carril, roles[b]);
                    }
                    if (terreno.PasoHacia != null)
                        foreach (var t in tropas)
                            if (t.Vida > 0f && roles[(int)t.Bando].TryGetValue(t.Id, out var o)) t.Esquina = terreno.PasoHacia(t.Posicion, o.Destino);
                }
                for (int i = 0; i < tropas.Count; i++) dano[i] = 0f;
                for (int i = 0; i < tropas.Count; i++)
                {
                    var u = tropas[i];
                    if (u.Vida <= 0f) continue;
                    int blanco = -1;
                    float mejor = perfil.Alcance * perfil.Alcance;
                    for (int k = 0; k < tropas.Count; k++)
                    {
                        var o = tropas[k];
                        if (o.Bando == u.Bando || o.Vida <= 0f) continue;
                        float d = (o.Posicion - u.Posicion).sqrMagnitude;
                        if (d <= mejor && (terreno.SeVen == null || terreno.SeVen(u.Posicion, o.Posicion))) { mejor = d; blanco = k; }
                    }
                    bool corre = p.Llevado(u.Id) != null;
                    if (blanco >= 0 && !corre) dano[blanco] += perfil.DanoPorSegundo * perfil.Punteria(Mathf.Sqrt(mejor)) * Paso * (0.2f + 1.6f * (float)azar.NextDouble());
                    // Atacando, recuperando o escoltando se avanza tambien bajo fuego; el defensor se planta.
                    if (roles[(int)u.Bando].TryGetValue(u.Id, out var orden))
                    {
                        float paso = corre ? ReglasDeBandera.FactorDePortador : blanco < 0 ? 1f : orden.Rol == RolDeBandera.Defensor ? 0f : AvanceConBlanco;
                        var hacia = terreno.PasoHacia == null ? orden.Destino : u.Esquina;
                        u.Posicion = Vector3.MoveTowards(u.Posicion, hacia, perfil.Velocidad * paso * Paso);
                        if (terreno.PasoHacia != null && (u.Posicion - hacia).sqrMagnitude < 0.04f) u.Esquina = terreno.PasoHacia(u.Posicion, orden.Destino);
                    }
                }
                for (int i = 0; i < tropas.Count; i++)
                {
                    var u = tropas[i];
                    if (u.Vida <= 0f) { if ((u.Espera -= Paso) <= 0f) Reaparecer(u, p, azar, perfil); continue; }
                    u.Vida -= dano[i];
                    if (u.Vida > 0f) continue;
                    u.Espera = ReglasDeBandera.SegundosDeReaparicion;
                    r.Bajas++;
                    p.RegistrarBaja(ReglasDeBandera.Rival(u.Bando));
                }
                gente.Clear();
                foreach (var u in tropas) gente.Add(new Participante { Id = u.Id, Bando = u.Bando, Posicion = u.Posicion, Apto = u.Vida > 0f });
                p.Tick(Paso, gente);
            }
            r.Termino = p.Fase == FaseDeBandera.Terminada;
            r.Ganador = p.Ganador;
            r.Segundos = t_;
            r.RondasPropias = p.Rondas(TeamId.Player);
            r.RondasRivales = p.Rondas(TeamId.Enemy);
            return r;
        }

        static void Reaparecer(Tropa t, PartidaDeBandera p, System.Random azar, PerfilDeCombate perfil)
        {
            t.Posicion = p.De(t.Bando).Casa + new Vector3((float)azar.NextDouble() * 16f - 8f, 0f, (t.Bando == TeamId.Player ? -1f : 1f) * (float)azar.NextDouble() * 8f);
            t.Vida = perfil.Vida;
            t.Espera = 0f;
            t.Esquina = t.Posicion;
        }
    }
}
