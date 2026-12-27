using System.Collections.Generic;
using UnityEngine;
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

    // Partida sin escena: las mismas reglas y los mismos roles, con tropas abstractas que caminan y se disparan.
    // Determinista por semilla; sirve para comprobar que las reglas terminan y que ningun lado tiene ventaja fija.
    public static class SimulacionDeBandera
    {
        sealed class Tropa { public int Id; public TeamId Bando; public Vector3 Posicion; public float Vida, Espera; }
        const float Paso = 0.25f, Alcance = 14f, Dps = 16f, Vida = 150f, Velocidad = 4f, AvanceBajoFuego = 0.5f;

        public static ResultadoDeBandera Correr(int semilla, int capturas = 3, int rondas = 2, float segundos = 360f, float limite = 3600f)
        {
            var azar = new System.Random(semilla);
            var p = new PartidaDeBandera(new Vector3(0f, 0f, -60f), new Vector3(0f, 0f, 60f), capturas, rondas, segundos);
            var r = new ResultadoDeBandera();
            p.Tomada += (b, id) => r.Robos++;
            p.Capturada += (b, id) => r.Capturas++;
            p.Devuelta += (b, id) => r.Devoluciones++;
            var tropas = new List<Tropa>();
            for (int i = 0; i < ReglasDeBandera.TropaPorBando * 2; i++)
            {
                var t = new Tropa { Id = i + 1, Bando = i % 2 == 0 ? TeamId.Player : TeamId.Enemy };
                Reaparecer(t, p, azar);
                tropas.Add(t);
            }
            p.RondaEmpieza += () => { foreach (var t in tropas) Reaparecer(t, p, azar); };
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
                        RolesDeBandera.Asignar((TeamId)b, p, vivos, 24f, roles[b]);
                    }
                }
                for (int i = 0; i < tropas.Count; i++) dano[i] = 0f;
                for (int i = 0; i < tropas.Count; i++)
                {
                    var u = tropas[i];
                    if (u.Vida <= 0f) continue;
                    int blanco = -1;
                    float mejor = Alcance * Alcance;
                    for (int k = 0; k < tropas.Count; k++)
                    {
                        var o = tropas[k];
                        if (o.Bando == u.Bando || o.Vida <= 0f) continue;
                        float d = (o.Posicion - u.Posicion).sqrMagnitude;
                        if (d <= mejor) { mejor = d; blanco = k; }
                    }
                    bool corre = p.Llevado(u.Id) != null;
                    if (blanco >= 0 && !corre) dano[blanco] += Dps * Paso * (0.2f + 1.6f * (float)azar.NextDouble());
                    // Atacando, recuperando o escoltando se avanza tambien bajo fuego; el defensor se planta.
                    if (roles[(int)u.Bando].TryGetValue(u.Id, out var orden))
                    {
                        float paso = corre ? ReglasDeBandera.FactorDePortador : blanco < 0 ? 1f : orden.Rol == RolDeBandera.Defensor ? 0f : AvanceBajoFuego;
                        u.Posicion = Vector3.MoveTowards(u.Posicion, orden.Destino, Velocidad * paso * Paso);
                    }
                }
                for (int i = 0; i < tropas.Count; i++)
                {
                    var u = tropas[i];
                    if (u.Vida <= 0f) { if ((u.Espera -= Paso) <= 0f) Reaparecer(u, p, azar); continue; }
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

        static void Reaparecer(Tropa t, PartidaDeBandera p, System.Random azar)
        {
            t.Posicion = p.De(t.Bando).Casa + new Vector3((float)azar.NextDouble() * 16f - 8f, 0f, (t.Bando == TeamId.Player ? -1f : 1f) * (float)azar.NextDouble() * 8f);
            t.Vida = Vida;
            t.Espera = 0f;
        }
    }
}
