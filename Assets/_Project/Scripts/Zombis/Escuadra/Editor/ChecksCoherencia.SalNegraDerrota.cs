using System.Collections.Generic;
using UnityEngine;
using SP.Tropa;
using SP.Zombis;

namespace SP.EditorTools
{
    // SAL-DERROTA-01: en Sal Negra con la escuadra, "nadie puede actuar" (los cuatro caidos o muertos) es perder el capitulo. Antes el grupo volvia
    // solo al punto de control a los 4 s, todas las veces: la partida no tenia derrota y el piloto que no superaba un tramo nunca terminaba (video
    // v9, capitulo 5). Se mira en el capitulo 1 (punto de control de la energia) y en el 5 (etapas de puzles), sin Play:
    //   1. caidos los cuatro, la fase Derrota queda fija 30 s (pasa por caidos y por muertos de verdad) y la regla del director da el capitulo
    //      por perdido desde los 2 s, no antes;
    //   2. con uno solo en pie no se pierde;
    //   3. REINTENTAR: en el capitulo recien armado, RetomarEn deja al grupo en pie en el mismo punto de control, con los puzles anteriores hechos.
    public static partial class ChecksCoherencia
    {
        const float DerrotaPaso = 0.05f, DerrotaSeMira = 30f;

        [Coherencia("SAL-DERROTA-01")]
        static List<string> SalDerrota()
        {
            var f = new List<string>();
            foreach (int cap in new[] { 1, 5 })
            {
                int capitulo = cap, punto = -1;
                f.AddRange(SalConCapitulo((n, g) =>
                {
                    string c = $"capitulo {capitulo}: ";
                    CaidasDeCampana.Reiniciar();
                    SalNegraDirector.Reglas(n);
                    if (!n.DerrotaFinal) { g.Add(c + "con la escuadra el grupo caido no es derrota final"); return; }
                    for (int i = 0; i < (capitulo == 1 ? 1 : 2); i++) n.ForzarPuzle();
                    punto = n.PuntoAlcanzado;
                    if (punto != (capitulo == 1 ? 1 : 2)) { g.Add(c + $"la prueba no llego al punto de control que buscaba (quedo en {punto})"); return; }
                    n.Paso(DerrotaPaso);
                    if (n.Fase == FaseDelNivel.Derrota || n.Lider() == null) { g.Add(c + "ya estaba perdido antes de tumbar a nadie"); return; }

                    foreach (var s in n.Supervivientes) s.Salud.TakeDamage(100000, -1);
                    n.Paso(DerrotaPaso);
                    if (n.Fase != FaseDelNivel.Derrota) { g.Add(c + "los cuatro caidos y la fase es " + n.Fase); return; }
                    if (SalNegraDirector.Perdido(n, 0f)) g.Add(c + "se pierde en el mismo cuadro en que cae el ultimo: no se llega a ver que paso");
                    bool muertos = false;
                    for (float t = DerrotaPaso; t < DerrotaSeMira; t += DerrotaPaso)
                    {
                        CaidasDeCampana.Tick(DerrotaPaso);
                        n.Paso(DerrotaPaso);
                        if (n.Fase != FaseDelNivel.Derrota || n.Lider() != null)
                        {
                            g.Add(c + $"a los {t:0.0} s de caer todos el grupo volvio solo a jugar ({n.Fase}): la partida no se pierde nunca");
                            return;
                        }
                        bool perdido = SalNegraDirector.Perdido(n, t);
                        if (perdido != (t >= SalNegraDirector.SegundosParaPerder))
                        {
                            g.Add(c + $"a los {t:0.0} s sin nadie en pie, perdido={perdido} (se pierde a los {SalNegraDirector.SegundosParaPerder:0} s)");
                            return;
                        }
                        if (!muertos && n.Supervivientes.TrueForAll(s => s.Salud.MuerteDefinitiva)) muertos = true;
                    }
                    if (!muertos) g.Add(c + "en 30 s los caidos no murieron de verdad: la prueba no paso por ese estado");
                }, cap));
                if (punto <= 0) continue;

                f.AddRange(SalConCapitulo((n, g) =>
                {
                    string c = $"capitulo {capitulo}, reintento: ";
                    CaidasDeCampana.Reiniciar();
                    SalNegraDirector.Reglas(n);
                    n.RetomarEn(0);
                    if (n.Fase != FaseDelNivel.Refugio || n.PuntoAlcanzado != 0) g.Add(c + "retomar sin punto de control no deja el capitulo en su comienzo");
                    n.RetomarEn(punto);
                    if (n.PuntoAlcanzado != punto) g.Add(c + $"se pidio el punto de control {punto} y quedo en {n.PuntoAlcanzado}");
                    if (n.Fase == FaseDelNivel.Derrota || n.Fase == FaseDelNivel.Refugio || n.Fase == FaseDelNivel.Completado) g.Add(c + "la fase quedo en " + n.Fase);
                    if (n is NivelDePuzles p && p.EtapaActual != punto) g.Add(c + $"etapa {p.EtapaActual}, va la {punto}");
                    var lugar = n is NivelDePuzles q ? q.Controles[punto - 1].position : n.Palanca.position;
                    foreach (var s in n.Supervivientes)
                    {
                        if (!s.EnPie || !s.Salud.IsAlive || s.Salud.MuerteDefinitiva) g.Add(c + s.Nombre + " no esta en pie");
                        var d = s.transform.position - lugar; d.y = 0f;
                        if (d.magnitude > 6f) g.Add(c + $"{s.Nombre} quedo a {d.magnitude:0} m del punto de control");
                    }
                    n.Paso(DerrotaPaso);
                    if (n.Lider() == null || n.Fase == FaseDelNivel.Derrota) { g.Add(c + "retomado, sigue perdido"); return; }

                    // Con uno en pie se sigue jugando.
                    for (int i = 1; i < 4; i++) n.Supervivientes[i].Salud.TakeDamage(100000, -1);
                    for (float t = 0f; t < 3f; t += DerrotaPaso) { CaidasDeCampana.Tick(DerrotaPaso); n.Paso(DerrotaPaso); }
                    if (!n.Supervivientes[0].EnPie) return;   // lo tumbo algo del capitulo: ese caso ya lo cubre la primera parte
                    if (n.Fase == FaseDelNivel.Derrota || SalNegraDirector.Perdido(n, 100f)) g.Add(c + "con uno en pie el capitulo se da por perdido");
                }, cap));
            }
            return f;
        }
    }
}
