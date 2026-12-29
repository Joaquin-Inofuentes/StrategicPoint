using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.EditorTools
{
    // GRAB-PUNTERIA-*: el piloto de grabacion no va y viene entre dos blancos (pedido del usuario al ver el video v8).
    //
    // Cada situacion se corre dos veces: con la regla vieja ("el mas cercano que se ve, cuadro por cuadro", escrita aca como
    // referencia) y con PunteriaDelPiloto. La prueba exige que la situacion HAGA oscilar a la regla vieja (si no, no prueba
    // nada) y que la nueva no oscile. Si alguien devuelve PunteriaDelPiloto a la regla vieja, falla.
    public static partial class ChecksCoherencia
    {
        const float DtDePunteria = 1f / 12f;   // el grabador corre a 12 cuadros por segundo

        // La regla vieja, tal cual estaba en Grabador.Enemigo.
        static int BlancoViejo(List<PunteriaDelPiloto.Candidato> c, float alcance)
        {
            int mejor = PunteriaDelPiloto.Nadie; float md = alcance;
            foreach (var x in c) if (x.Visible && x.Distancia <= md) { md = x.Distancia; mejor = x.Id; }
            return mejor;
        }

        // Cuenta cuantas veces cambia el blanco entre dos enemigos vivos a lo largo de la situacion.
        static void ContarCambios(Func<int, List<PunteriaDelPiloto.Candidato>> situacion, int cuadros, float alcance, out int viejos, out int nuevos, out PunteriaDelPiloto p)
        {
            p = new PunteriaDelPiloto(); viejos = 0; nuevos = 0;
            int antesViejo = PunteriaDelPiloto.Nadie, antesNuevo = PunteriaDelPiloto.Nadie;
            for (int i = 0; i < cuadros; i++)
            {
                var c = situacion(i);
                int v = BlancoViejo(c, alcance), n = p.Elegir(c, alcance, DtDePunteria);
                if (v != antesViejo && v != PunteriaDelPiloto.Nadie && antesViejo != PunteriaDelPiloto.Nadie) viejos++;
                if (n != antesNuevo && n != PunteriaDelPiloto.Nadie && antesNuevo != PunteriaDelPiloto.Nadie) nuevos++;
                antesViejo = v; antesNuevo = n;
            }
        }

        [Coherencia("GRAB-PUNTERIA-01")]
        static List<string> GrabPunteriaBlancoFirme()
        {
            var f = new List<string>();
            const float alcance = 45f;
            List<PunteriaDelPiloto.Candidato> L(params PunteriaDelPiloto.Candidato[] c) => new List<PunteriaDelPiloto.Candidato>(c);
            PunteriaDelPiloto.Candidato C(int id, float d, bool ve = true) => new PunteriaDelPiloto.Candidato(id, d, ve);

            // A. Dos enemigos a distancia parecida que se turnan en ser el mas cercano (lo que se ve en el v8: "Sostene la antena", N5).
            ContarCambios(i => L(C(1, 10f + (i % 2 == 0 ? 0f : 0.4f)), C(2, 10.2f)), 240, alcance, out int v, out int n, out var p);
            if (v < 200) f.Add($"A: la situacion no hace oscilar a la regla vieja ({v} cambios en 240 cuadros): no prueba nada");
            if (n != 0) f.Add($"A: con dos enemigos a distancia parecida el blanco cambia {n} veces en 240 cuadros (debe ser 0)");

            // B. La linea de tiro del blanco parpadea (se ve cuadro por medio) y hay otro un poco mas lejos que si se ve.
            ContarCambios(i => L(C(1, 10f, i % 2 == 0), C(2, 11f)), 240, alcance, out v, out n, out p);
            if (v < 200) f.Add($"B: la situacion no hace oscilar a la regla vieja ({v} cambios)");
            if (n != 0) f.Add($"B: con la linea de tiro parpadeando el blanco cambia {n} veces (debe ser 0)");

            // C. El blanco deja de verse de verdad: hay que soltarlo, y pronto (no quedarse mirando una pared).
            p = new PunteriaDelPiloto(); int cuadroDelCambio = -1;
            for (int i = 0; i < 60; i++)
            {
                int b = p.Elegir(L(C(1, 10f, i < 10), C(2, 14f)), alcance, DtDePunteria);
                if (i < 10 && b != 1) f.Add($"C: cuadro {i}: se ve y es el mas cercano, pero el blanco es {b}");
                if (b == 2 && cuadroDelCambio < 0) cuadroDelCambio = i;
            }
            float demora = cuadroDelCambio < 0 ? -1f : (cuadroDelCambio - 10) * DtDePunteria;
            if (cuadroDelCambio < 0) f.Add("C: el blanco tapado no se suelta nunca");
            else if (demora < 0.3f || demora > 1.2f) f.Add($"C: el blanco tapado se suelta a los {demora:0.00} s (debe ser entre 0,3 y 1,2)");

            // D. El blanco muere (sale de la lista): se toma el otro en ese mismo cuadro y no cuenta como vaiven.
            p = new PunteriaDelPiloto();
            p.Elegir(L(C(1, 10f), C(2, 14f)), alcance, DtDePunteria);
            int trasMuerte = p.Elegir(L(C(2, 14f)), alcance, DtDePunteria);
            if (trasMuerte != 2) f.Add($"D: muerto el blanco, se elige {trasMuerte} y no al que queda");
            if (p.Cambios != 0) f.Add($"D: reemplazar al muerto cuenta como cambio entre vivos ({p.Cambios})");

            // E. Aparece uno MUCHO mas cerca (4 m contra 10): se cambia, una sola vez.
            ContarCambios(i => i < 20 ? L(C(1, 10f)) : L(C(1, 10f), C(2, 4f)), 120, alcance, out v, out n, out p);
            if (n != 1 || p.Actual != 2) f.Add($"E: con un enemigo a 4 m y el blanco a 10 m hubo {n} cambios y quedo el {p.Actual} (debe ser 1 cambio, al 2)");

            // F. Sin nadie no hay blanco; cuando aparece uno se lo toma; fuera de alcance no.
            p = new PunteriaDelPiloto();
            if (p.Elegir(L(), alcance, DtDePunteria) != PunteriaDelPiloto.Nadie) f.Add("F: sin enemigos hay blanco");
            if (p.Elegir(L(C(7, 60f)), alcance, DtDePunteria) != PunteriaDelPiloto.Nadie) f.Add("F: se toma un enemigo a 60 m con 45 de alcance");
            if (p.Elegir(L(C(7, 30f)), alcance, DtDePunteria) != 7) f.Add("F: no se toma al unico enemigo a la vista");
            // El que ya se tiene no se suelta en la raya del alcance, pero si mas alla del margen.
            if (p.Elegir(L(C(7, alcance * 1.1f)), alcance, DtDePunteria) != 7) f.Add("F: el blanco se suelta apenas pasa la raya del alcance");
            if (p.Elegir(L(C(7, alcance * 1.3f)), alcance, DtDePunteria) != PunteriaDelPiloto.Nadie) f.Add("F: el blanco no se suelta aunque se fue lejos");

            // G. Pelear o caminar: el blanco ronda los 22 m. La regla vieja (> 22 camina) alterna cuadro por medio.
            p = new PunteriaDelPiloto(); p.Elegir(L(C(1, 30f)), alcance, DtDePunteria);
            if (p.EnCombate(30f)) f.Add("G: a 30 m ya pelea");
            int cambiosDeModo = 0, cambiosViejos = 0; bool antes = p.EnCombate(21.5f), antesV = true;
            if (!antes) f.Add("G: a 21,5 m no entra en combate");
            for (int i = 0; i < 120; i++)
            {
                float d = i % 2 == 0 ? 22.6f : 21.4f;
                bool ahora = p.EnCombate(d), ahoraV = !(d > 22f);
                if (ahora != antes) cambiosDeModo++; if (ahoraV != antesV) cambiosViejos++;
                antes = ahora; antesV = ahoraV;
            }
            if (cambiosViejos < 100) f.Add($"G: la situacion no hace oscilar a la regla vieja ({cambiosViejos})");
            if (cambiosDeModo != 0) f.Add($"G: con el blanco rondando los 22 m alterna entre pelear y caminar {cambiosDeModo} veces (debe ser 0)");
            if (p.EnCombate(40f)) f.Add("G: a 40 m sigue peleando");

            return f;
        }

        // Lo mismo, pero mirando lo que ve el espectador: se simula el giro del piloto (hasta 18 grados por cuadro hacia el
        // blanco, como en Grabador.Nivel) con dos enemigos a 40 grados a cada lado, y se cuentan los vaivenes de camara y los
        // cuadros en que queda a menos de 6 grados del blanco (que es cuando dispara).
        static void SimularGiro(bool firme, int cuadros, out int vaivenes, out int apuntados)
        {
            var p = new PunteriaDelPiloto(); float rumbo = 0f, giroAntes = 0f; vaivenes = 0; apuntados = 0;
            var c = new List<PunteriaDelPiloto.Candidato>(2);
            for (int i = 0; i < cuadros; i++)
            {
                c.Clear();
                c.Add(new PunteriaDelPiloto.Candidato(1, 12f + (i % 2 == 0 ? 0f : 0.5f), true));
                c.Add(new PunteriaDelPiloto.Candidato(2, 12.25f, true));
                int b = firme ? p.Elegir(c, 45f, DtDePunteria) : BlancoViejo(c, 45f);
                float direccion = b == 1 ? -40f : 40f;
                float giro = Mathf.Clamp(Mathf.DeltaAngle(rumbo, direccion), -18f, 18f);
                if (PunteriaDelPiloto.EsVaiven(giroAntes, giro)) vaivenes++;
                rumbo += giro; giroAntes = giro;
                if (Mathf.Abs(Mathf.DeltaAngle(rumbo, direccion)) < 6f) apuntados++;
            }
        }

        [Coherencia("GRAB-PUNTERIA-02")]
        static List<string> GrabPunteriaSinVaiven()
        {
            var f = new List<string>();
            const int cuadros = 240;   // 20 s de video
            SimularGiro(false, cuadros, out int vaivenesViejos, out int apuntadosViejos);
            SimularGiro(true, cuadros, out int vaivenes, out int apuntados);
            if (vaivenesViejos < 100 || apuntadosViejos > cuadros / 10)
                f.Add($"la situacion no reproduce el defecto con la regla vieja ({vaivenesViejos} vaivenes, {apuntadosViejos} cuadros apuntando): no prueba nada");
            if (vaivenes != 0) f.Add($"la camara va y viene {vaivenes} veces en {cuadros} cuadros (debe ser 0)");
            if (apuntados < cuadros * 9 / 10) f.Add($"el piloto queda apuntando en {apuntados} de {cuadros} cuadros (debe ser 9 de cada 10 o mas)");

            // El piloto de niveles usa esta regla y no la vieja: se mira el codigo que juega en los clips.
            string ruta = "Assets/ZzGrabador/Grabador.cs";
            if (!File.Exists(ruta)) { f.Add("no esta " + ruta); return f; }
            string s = File.ReadAllText(ruta);
            int a = s.IndexOf("IEnumerator Nivel()", StringComparison.Ordinal), b = a < 0 ? -1 : s.IndexOf("Log($\"Nivel terminado", a, StringComparison.Ordinal);
            if (a < 0 || b < 0) { f.Add("no encuentro el piloto de niveles en Grabador.cs"); return f; }
            string nivel = s.Substring(a, b - a);
            if (!nivel.Contains("out var blanco, punteria")) f.Add("el piloto de niveles elige el blanco sin PunteriaDelPiloto");
            if (!nivel.Contains("punteria.EnCombate(")) f.Add("el piloto de niveles decide pelear o caminar sin margen (EnCombate)");
            if (nivel.Contains("> 22f")) f.Add("el piloto de niveles vuelve a decidir pelear o caminar con la raya de 22 m");
            if (!nivel.Contains("!caminar && Mathf.Abs(yaw) < 6f")) f.Add("el piloto de niveles dispara mientras camina (sin apuntar al blanco)");
            if (!nivel.Contains("vaivenes de camara")) f.Add("el piloto de niveles no deja la medida de vaivenes en el log del clip");
            return f;
        }
    }
}
