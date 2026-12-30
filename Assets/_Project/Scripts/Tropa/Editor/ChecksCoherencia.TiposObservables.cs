using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Tropa;
using SP.Tropa.Tipos;

namespace SP.EditorTools
{
    // Que hace distinto cada tipo en la MISMA situacion, visto desde afuera: distancias, dano, tiros, vida y balas de los suyos, cuanto le duele un
    // golpe a cada uno. No mira estados, nombres de obras ni nada que solo conozca el codigo del tipo (UNI-TIPO-CRUZ si, y por eso no alcanza).
    public static partial class ChecksCoherencia
    {
        static readonly string[] Medidas = { "camino", "distancia final", "distancia minima", "altura", "agachado", "dano", "rivales tocados", "primer dano", "tiros", "vida de los suyos", "balas de los suyos", "punteria de los suyos",
            "punteria rival", "golpe al rival", "golpe al suyo", "rival movido", "suyo movido", "rival mira", "suyo mira", "vida propia" };
        // Lo minimo que se considera distinto a simple vista, en la unidad de cada medida.
        static readonly float[] Umbral = { 3f, 3f, 3f, 0.8f, 0.25f, 40f, 0.9f, 2f, 3f, 15f, 5f, 0.25f, 0.4f, 0.2f, 0.2f, 1.5f, 1.5f, 45f, 45f, 25f };

        static readonly Action<Arena>[] Situaciones =
        {
            // Linea: dos rivales a media distancia le tiran a un companero; hay otro herido.
            a => { var e = a.Enemigo(-2f, 21f, 2000); a.Enemigo(3f, 24f, 2000); var x = a.Aliado(-4f, 1f, 400); a.Aliado(5f, -3f, 200, 0.3f); a.Disparale(e, x, 6, 1f); },
            // Encima: uno camina hacia los suyos y otro, enorme, espera cerca.
            a => { var e = a.Enemigo(1f, 13f, 2000); a.Aliado(0f, -6f, 200); a.Aliado(3f, -7f, 200); a.Caminar(e, 0f, -4f, 1.5f); a.Enemigo(-9f, 10f, 3000); },
            // Muro: tres rivales juntos y tapados.
            a => { a.Enemigo(-1.5f, 18f, 2000); a.Enemigo(0f, 18.5f, 2000); a.Enemigo(1.5f, 18f, 2000); a.Muro(0f, 15f, 8f, 2.4f, 0.5f); var x = a.Aliado(-3f, 2f, 200); a.Aliado(3f, 2f, 200); if (x.Weapon != null) x.Weapon.RestaurarMunicion(0); },
            // Lejos: un companero aislado y malherido, y un tirador a 38 m.
            a => { var e = a.Enemigo(0f, 38f, 2000); var x = a.Aliado(-20f, 8f, 400, 0.4f); a.Aliado(2f, -1f, 200); a.Aliado(-2f, -1f, 200); a.Disparale(e, a.Sujeto, 4, 1.5f); },
            // Terreno preparado: una mina rival, un parapeto rival con gente atras y un rival que viene de frente.
            a =>
            {
                var m = ObrasDeTropa.Crear("mina_enemiga", null, a.P(4f, 8f, 0f), 1.6f, 60f); m.Bando = TeamId.Enemy;
                var p = ObrasDeTropa.Crear("parapeto_muralla", null, a.P(-3f, 16f, 0f), 1f, 60f, ObrasDeTropa.Bloque("Parapeto", a.P(-3f, 16f, 0.6f), new Vector3(2.4f, 1.2f, 0.5f), Tinta.Caqui, true)); p.Bando = TeamId.Enemy;
                a.Enemigo(-3.5f, 17.5f, 2000); a.Enemigo(-2.5f, 17.5f, 2000); var x = a.Aliado(3f, 1f, 200); a.Caminar(x, 5f, 14f, 0.7f); a.Aliado(-3f, -1f, 200);
            },
        };

        static float[] Observar(ClaseDeTropa clase, Action<Arena> montar, int semilla, bool conConducta)
        {
            UnityEngine.Random.InitState(semilla * 7919);
            using (var s = new BancoDeTipos.Sesion())
            {
                var a = s.Arena; var yo = a.PonerSujeto(clase);
                yo.Health.EscalarMaximo(400, 1f);   // que ninguno se caiga a mitad: la vida de cada uno ya la mide su ficha
                if (!conConducta) yo.Brain.Conducta = null;   // la misma ficha, arma y equipo, pero pensando como cualquiera
                montar(a);
                int tiros = 0; float agachado = 0f, camino = 0f, minima = 999f, altura = yo.transform.position.y, primero = 12f;
                var desde = yo.transform.position; var antes = desde;
                var origen = a.Aliados.Concat(a.Enemigos).ToDictionary(x => x, x => x.transform.position);
                int vida0 = a.Aliados.Sum(x => x.Health.Current), balas0 = a.Aliados.Sum(x => x.Weapon != null ? x.Weapon.CurrentAmmo : 0);
                var oye = EventBus.Instance.Subscribe<ShotFiredEvent>(e => { if (e.ShooterId == yo.Id) tiros++; });
                const float dt = 0.05f, Dura = 12f;
                float Cerca() => a.Enemigos.Min(e => a.DistanciaDelSujeto(e.transform.position));
                float punteriaR = 0f, punteriaS = 0f; int n = 0;
                try
                {
                    for (float t = 0f; t < Dura; t += dt)
                    {
                        s.Paso(null, dt); n++;
                        var p = yo.transform.position; var paso = p - antes; paso.y = 0f; camino += paso.magnitude; antes = p;
                        altura = Mathf.Max(altura, p.y); minima = Mathf.Min(minima, Cerca());
                        if (yo.Motor.IsCrouching) agachado += dt / Dura;
                        if (primero >= Dura && a.DanoDelSujeto() > 0) primero = t;
                        punteriaR += a.Enemigos.Average(e => ObrasDeTropa.FactorDeDispersion(e)); punteriaS += a.Aliados.Average(e => ObrasDeTropa.FactorDeDispersion(e));
                    }
                }
                finally { oye.Dispose(); }
                // Cuanto le duele ahora un golpe de 20 a cada uno (marcas, blindajes, guardaespaldas).
                float Golpe(List<Soldier> l, Soldier de) => l.Where(x => x.Health.IsAlive).Select(x => { int v = x.Health.Current; x.Health.TakeDamage(20, de.Id); return (v - x.Health.Current) / 20f; }).DefaultIfEmpty(1f).Average();
                float Movido(List<Soldier> l) => l.Average(x => { var d = x.transform.position - origen[x]; d.y = 0f; return d.magnitude; });
                float Mira(List<Soldier> l, Vector3 a_) => l.Average(x => { var d = a_ - x.transform.position; d.y = 0f; return Vector3.Angle(x.transform.forward, d); });
                int vida = a.Aliados.Sum(x => x.Health.Current), balas = a.Aliados.Sum(x => x.Weapon != null ? x.Weapon.CurrentAmmo : 0), dano = a.DanoDelSujeto(), propia = yo.Health.Current;
                float rivalMovido = Movido(a.Enemigos), suyoMovido = Movido(a.Aliados);
                return new[] { camino, Cerca(), minima, altura, agachado, Mathf.Min(dano, 600), a.Enemigos.Count(e => a.DanoA(e) > 0), primero, tiros, vida - vida0, balas - balas0, punteriaS / n,
                    punteriaR / n, Golpe(a.Enemigos, yo), Golpe(a.Aliados, a.Enemigos[0]), rivalMovido, suyoMovido, Mira(a.Enemigos, yo.transform.position), Mira(a.Aliados, a.Enemigos[0].transform.position), propia };
            }
        }

        [Coherencia("UNI-TIPO-OBSERVABLE")]
        static List<string> TipoObservable()
        {
            var f = new List<string>();
            const int Semillas = 3, MinimoVisible = 3;
            var quienes = CatalogoDeTropa.Tipos.Select(t => t.Clase).Concat(new[] { ClaseDeTropa.Fusilero, ClaseDeTropa.Medico }).ToList();
            // [quien][situacion*medida] = (minimo, maximo) entre semillas: dos tipos se distinguen si sus rangos no se tocan y los separa mas que el umbral.
            (float min, float max)[] Rango(ClaseDeTropa clase, int desde, bool conConducta = true)
            {
                var l = new (float, float)[Situaciones.Length * Medidas.Length];
                for (int s = 0; s < Situaciones.Length; s++)
                {
                    var veces = Enumerable.Range(desde, Semillas).Select(k => Observar(clase, Situaciones[s], k, conConducta)).ToList();
                    for (int m = 0; m < Medidas.Length; m++) l[s * Medidas.Length + m] = (veces.Min(v => v[m]), veces.Max(v => v[m]));
                }
                return l;
            }
            List<string> Diferencias((float min, float max)[] x, (float min, float max)[] y)
            {
                var en = new List<string>();
                for (int k = 0; k < x.Length; k++) if (Mathf.Max(x[k].min - y[k].max, y[k].min - x[k].max) > Umbral[k % Medidas.Length]) en.Add(Medidas[k % Medidas.Length] + "@" + k / Medidas.Length);
                return en;
            }
            var rango = quienes.Select(q => Rango(q, 1)).ToList();
            // Control: el mismo contra si mismo, con otras semillas, no se puede "distinguir". Si pasa, la prueba esta contando azar.
            foreach (var igual in new[] { ClaseDeTropa.Fusilero, ClaseDeTropa.Recluta, ClaseDeTropa.Mercenario, ClaseDeTropa.GranaderoRotativo, ClaseDeTropa.AmetralladorPesado, ClaseDeTropa.VecinoArmado })
            {
                var en = Diferencias(rango[quienes.IndexOf(igual)], Rango(igual, 1 + Semillas));
                Debug.Log($"[Tipos] CONTROL {igual} contra si mismo: {en.Count} ({string.Join(", ", en)})");
                if (en.Count >= MinimoVisible) f.Add($"{igual} se distingue de si mismo en {en.Count} medidas: la prueba cuenta azar");
            }
            // Que la diferencia la haga la conducta y no solo la ficha (velocidad, alcance, arma): cada tipo contra si mismo pensando como un comun.
            for (int i = 0; i < quienes.Count; i++)
            {
                if (CatalogoDeTropa.De(quienes[i]).Tipo == null) continue;
                var en = Diferencias(rango[i], Rango(quienes[i], 1, false));
                Debug.Log($"[Tipos] SIN CONDUCTA {quienes[i]}: {en.Count} ({string.Join(", ", en)})");
                if (en.Count < MinimoVisible) f.Add($"{quienes[i]}: con y sin su conducta se ve casi igual ({en.Count} diferencias)");
            }
            var pares = new List<(int cuantas, string texto)>();
            for (int i = 0; i < quienes.Count; i++)
                for (int j = i + 1; j < quienes.Count; j++)
                {
                    if (CatalogoDeTropa.De(quienes[i]).Tipo == null && CatalogoDeTropa.De(quienes[j]).Tipo == null) continue;
                    var en = Diferencias(rango[i], rango[j]);
                    pares.Add((en.Count, $"{quienes[i]} y {quienes[j]}: {en.Count} ({string.Join(", ", en)})"));
                    if (en.Count < MinimoVisible) f.Add($"{quienes[i]} y {quienes[j]} se ven casi igual en las {Situaciones.Length} situaciones: {en.Count} diferencias");
                }
            pares.Sort((x, y) => x.cuantas.CompareTo(y.cuantas));
            Debug.Log($"[Tipos] OBSERVABLE {pares.Count} pares; con 0 diferencias {pares.Count(p => p.cuantas == 0)}, con 1 {pares.Count(p => p.cuantas == 1)}, con 2 {pares.Count(p => p.cuantas == 2)}; mediana {pares[pares.Count / 2].cuantas}\n" + string.Join("\n", pares.Take(60).Select(p => "[Tipos] PAR " + p.texto)));
            return f;
        }
    }
}
