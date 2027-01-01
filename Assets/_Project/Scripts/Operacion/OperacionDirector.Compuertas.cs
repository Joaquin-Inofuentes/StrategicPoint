using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;
using G = SP.Operacion.MansionGeometria;

namespace SP.Operacion
{
    // Bug #013 (build, "no deberian poder bajar una vez que suben de piso y no deberian poder subir si faltan enemigos"): las escaleras de la mansion
    // estaban abiertas siempre, asi que se subia dejando enemigos atras, la escuadra se dispersaba entre pisos y se podia volver a bajar.
    // Cada torre tiene dos compuertas (una reja de seguridad, solida tambien para el NavMesh):
    //   - de SUBIDA (carril A, en el piso de abajo): cerrada mientras queden enemigos en el piso actual (y, en el 2.o, mientras no se liberen los milicianos);
    //   - de BAJADA (carril B, en el piso de arriba): se cierra apenas la mision pasa a ese piso y ya no vuelve a abrirse (no se vuelve atras).
    // Red de seguridad: pasados 150 s en un piso la de subida se abre igual (un enemigo trabado no puede dejar la mision sin salida).
    public partial class OperacionDirector
    {
        public const float AnchoDeCompuerta = 4.9f, AltoDeCompuerta = 4.4f, SegundosParaForzarCompuerta = 150f;

        sealed class CompuertaDeTorre
        {
            public GameObject go; public BoxCollider col; public UnityEngine.AI.NavMeshObstacle obs;
            public int torre, nivelBase; public bool subida, cerrada = true, trabada, abiertaFija;   // abiertaFija (#367): una vez abierta la de subida no vuelve a cerrarse en ese piso (evita el "se activan y desactivan")
        }

        readonly List<CompuertaDeTorre> compuertasDeTorre = new List<CompuertaDeTorre>();
        int pisoDeLasCompuertas = -99; float inicioDelPiso;
        public int CompuertasCerradas { get { int n = 0; foreach (var c in compuertasDeTorre) if (c.cerrada) n++; return n; } }
        public int CompuertasTotales => compuertasDeTorre.Count;
        public int CompuertasDeBajadaCruzadas { get; private set; }
        public bool CompuertaDeSubidaCerrada(int piso) { foreach (var c in compuertasDeTorre) if (c.subida && c.nivelBase == piso && c.cerrada) return true; return false; }
        public bool CompuertaDeBajadaCerrada(int piso) { foreach (var c in compuertasDeTorre) if (!c.subida && c.nivelBase + 1 == piso && c.cerrada) return true; return false; }

        bool HayEnemigoEnLaTorre(int torre)
        {
            for (int i = 0; i < enemigosMansion.Count; i++)
            {
                var e = enemigosMansion[i];
                if (e == null || e.Health == null || !e.Health.IsAlive) continue;
                if (G.EnTorre(e.transform.position, out int idx, 0.5f) && idx == torre) return true;
            }
            return false;
        }

        // #366: true cuando todos los aliados vivos (escuadra y milicianos) ya estan en la planta de arriba; los que se atascan mas de la cuenta no
        // retienen la compuerta para siempre (AyudarALaEscuadraAlHeli ya los acerca despues).
        bool TodosLosAliadosYaSubieron(int nivelDestino)
        {
            float yMin = G.Nivel(nivelDestino) - 0.8f;
            foreach (var a in AliadosAEvacuar(true))
            {
                if (a == null || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy) continue;
                if (a.transform.position.y < yMin) return false;
                // #413: arriba del tramo B pero DENTRO de la torre (del lado de la reja) todavia no paso: la reja se trababa y lo dejaba encerrado.
                if (G.EnTorre(a.transform.position, out _, 0.8f)) return false;
            }
            return true;
        }

        void QuitarCompuertas()
        {
            foreach (var c in compuertasDeTorre) if (c.go != null) Destroy(c.go);
            compuertasDeTorre.Clear(); pisoDeLasCompuertas = -99;
        }

        CompuertaDeTorre CrearCompuerta(int torre, bool subida)
        {
            var t = G.Torres[torre];
            int nivel = subida ? t.nivelBase : t.nivelBase + 1;
            var p = t.Mundo(subida ? G.CarrilA : G.CarrilB, -0.6f);
            var centro = new Vector3(p.x, G.Nivel(nivel) + AltoDeCompuerta * 0.5f, p.y);
            var go = new GameObject($"Mansion_Compuerta_{t.nombre}_{(subida ? "subida" : "bajada")}");
            go.transform.position = centro;
            go.transform.rotation = Quaternion.LookRotation(new Vector3(t.v.x, 0f, t.v.y), Vector3.up);
            var size = new Vector3(AnchoDeCompuerta, AltoDeCompuerta, 0.8f);
            var col = go.AddComponent<BoxCollider>(); col.size = size; col.enabled = false;   // R13 T10 (D8): ya no bloquea; queda la logica de pisos
            go.AddComponent<SP.Combat.NoFrenaBalas>();   // #409/#410: frena el movimiento, no las balas
            var obs = go.AddComponent<UnityEngine.AI.NavMeshObstacle>();
            obs.shape = UnityEngine.AI.NavMeshObstacleShape.Box; obs.size = size; obs.carving = true; obs.carveOnlyStationary = false; obs.enabled = false;
            // Bug #366 (2026-11-06: "los bloques de colliders para mi solo son colliders sin render, no se deberian ver"): la compuerta ya no dibuja
            // la placa roja; es solo un collider invisible. Al chocar con ella sale el aviso (ver ActualizarCompuertas).
            return new CompuertaDeTorre { go = go, col = col, obs = obs, torre = torre, nivelBase = t.nivelBase, subida = subida };
        }

        static void Poner(CompuertaDeTorre c, bool cerrada)
        {
            // Ronda 13 T10 (D8): las compuertas de la mansion ya NO bloquean el paso (ni fisico ni NavMesh): 'cerrada' solo alimenta la logica de pisos
            // (contadores, TraerAliadosAlPisoNuevo, RescatarAliadosDeOtroPiso) y el aviso. El collider y el obstaculo quedan siempre apagados.
            c.cerrada = cerrada;
            if (c.col != null && c.col.enabled) c.col.enabled = false;
            if (c.obs != null && c.obs.enabled) c.obs.enabled = false;
            if (c.go != null) foreach (Transform h in c.go.transform) h.gameObject.SetActive(cerrada);
        }

        // true si el punto esta dentro de la caja de la compuerta (con 'margen' extra); el collider esta apagado, asi que se calcula en su espacio local.
        static bool DentroDeLaCompuerta(CompuertaDeTorre c, Vector3 p, float margen)
        {
            if (c == null || c.go == null) return false;
            var l = c.go.transform.InverseTransformPoint(p);
            return Mathf.Abs(l.x) <= AnchoDeCompuerta * 0.5f + margen && Mathf.Abs(l.y) <= AltoDeCompuerta * 0.5f + 0.5f && Mathf.Abs(l.z) <= 0.4f + margen;
        }

        // Cada tick de la mansion. 'faltan' = enemigos vivos + los que todavia van a salir.
        void ActualizarCompuertas(int faltan, Soldier yo)
        {
            if (compuertasDeTorre.Count == 0)
                for (int i = 0; i < G.Torres.Length; i++) { compuertasDeTorre.Add(CrearCompuerta(i, true)); compuertasDeTorre.Add(CrearCompuerta(i, false)); }
            int piso;
            switch (EtapaMansion)
            {
                case EtapaDeLaMansion.PlantaBaja: piso = 0; break;
                case EtapaDeLaMansion.PrimerPiso: piso = 1; break;
                case EtapaDeLaMansion.SegundoPiso: piso = 2; break;
                case EtapaDeLaMansion.Azotea: case EtapaDeLaMansion.Cerrada: piso = 3; break;
                default: piso = -1; break;
            }
            if (piso != pisoDeLasCompuertas)
            {
                pisoDeLasCompuertas = piso; inicioDelPiso = relojMansion; foreach (var cc in compuertasDeTorre) cc.abiertaFija = false;
                pisoDeCortesia = piso; cortesiaDesde = -1f;   // #406: arranca la cuenta para traer a los aliados al piso nuevo
            }
            TraerAliadosAlPisoNuevo(yo);
            bool forzar = relojMansion - inicioDelPiso > SegundosParaForzarCompuerta;
            bool pisoLimpio = faltan == 0 && (piso != 2 || MilicianosLiberados);
            // La torre es un zigzag (los dos tramos suben): la reja de BAJADA esta en la boca del tramo B, por donde tambien se sale al subir. Solo se
            // cierra cuando el jugador ya esta en el piso de arriba y fuera de toda torre (se traba: ya no se reabre).
            bool yoAfuera = yo != null && !G.EnTorre(yo.transform.position, out _, 0.8f);
            foreach (var c in compuertasDeTorre)
            {
                bool dentro = HayEnemigoEnLaTorre(c.torre);   // los que salen del rellano (bajan o suben) no se quedan encerrados por la reja
                if (c.subida)
                {
                    if (c.nivelBase == piso && (pisoLimpio || forzar)) c.abiertaFija = true;   // #367: abre una vez y se queda abierta
                    Poner(c, c.nivelBase == piso && !c.abiertaFija && !dentro);
                    continue;
                }
                // #366: la de BAJADA solo se cierra cuando ya subieron TODOS los aliados (primero pasan todos, despues se bloquea).
                if (!c.trabada && piso >= c.nivelBase + 1 && yoAfuera && yo.transform.position.y >= G.Nivel(c.nivelBase + 1) - 0.3f && TodosLosAliadosYaSubieron(c.nivelBase + 1)) c.trabada = true;
                Poner(c, c.trabada && !dentro);
            }
            RescatarAliadosDeOtroPiso(yo);   // #384/#386
            // Aviso (#363) cuando el que manejas choca o se para frente a una compuerta cerrada.
            if (yo != null && hud != null)
                foreach (var c in compuertasDeTorre)
                {
                    if (!c.cerrada || c.nivelBase != G.NivelDe(yo.transform.position) && c.nivelBase + 1 != G.NivelDe(yo.transform.position)) continue;
                    // R13 T10: la de BAJADA ya no avisa con un texto suelto: al cruzarla sale el cartel unico «DEBES VOLVER A LA GUERRA» (3 s).
                    if (!c.subida) { if (c.trabada && DentroDeLaCompuerta(c, yo.transform.position, 1.2f)) { SP.UI.CartelVolverView.Forzar(3f); CompuertasDeBajadaCruzadas++; } continue; }
                    if (Plano(yo.transform.position, c.go.transform.position).magnitude < 3.2f)
                    {
                        hud.Prompt(!c.subida ? "NO SE PUEDE VOLVER ATRAS" : (faltan > 0 ? $"PRIMERO DEBÉS LIQUIDAR A TODOS · QUEDAN {faltan} ENEMIGOS" : "PRIMERO LIBERA A LOS MILICIANOS"));
                        break;
                    }
                }
        }

        // Bugs #384/#386 (2026-11-08: "mis aliados no pasaron... continuan atrapados, solucionalo, quiza que reaparezcan en cada planta"): el aliado
        // (escuadra o miliciano) que lleva mas de SegundosDeRezagoDePiso en otro piso (mas de 3,5 m de diferencia de altura) o a mas de 40 m del que
        // manejas se acerca al jugador: reaparece a 2-4 m de el, sobre el NavMesh de SU piso.
        public const float SegundosDeRezagoDePiso = 8f, DiferenciaDePisoParaRezago = 3.5f, DistanciaDeRezago = 40f;
        RezagadosDeLaMansion rezagados;
        RezagadosDeLaMansion rezagadosDeLaMansion => rezagados ??= new RezagadosDeLaMansion(new AdaptadorDeRezagados(this));
        public int AliadosReubicadosDePiso => rezagadosDeLaMansion.AliadosReubicadosDePiso;

        // #413 ("quedaron atrapados"): el aliado DENTRO de una torre cuya reja de bajada esta trabada y que esta en un piso <= al del jugador no
        // tiene camino: se lo trae a los 3 s (no a los 8). #406: a cada piso nuevo, a los SegundosDeCortesiaDePiso se trae detras del jugador a los que
        // quedaron abajo o en una torre. Contadores propios (AliadosReubicadosDePiso lo mide Bug384a y no cambia de semantica).
        public const float SegundosDeRezagoEnReja = 3f, SegundosDeCortesiaDePiso = 6f;
        public int AliadosLiberadosDeCompuerta => rezagadosDeLaMansion.AliadosLiberadosDeCompuerta;
        public int AliadosTraidosAlCambiarDePiso => rezagadosDeLaMansion.AliadosTraidosAlCambiarDePiso;
        int pisoDeCortesia { get => rezagadosDeLaMansion.pisoDeCortesia; set => rezagadosDeLaMansion.pisoDeCortesia = value; }
        float cortesiaDesde { get => rezagadosDeLaMansion.cortesiaDesde; set => rezagadosDeLaMansion.cortesiaDesde = value; }

        bool EncerradoTrasCompuerta(Soldier a, Soldier yo)
        {
            if (!G.EnTorre(a.transform.position, out int torre, 0.8f)) return false;
            int nivelYo = G.NivelDe(yo.transform.position);
            foreach (var c in compuertasDeTorre)
                if (c.torre == torre && !c.subida && c.cerrada && c.nivelBase + 1 <= nivelYo + 1 && !G.EnTorre(yo.transform.position, out _, 0.8f)) return true;
            return false;
        }


        // Bug #013 (build, Extraer): "no logran subir los pisos para subirse al helicoptero y se perdieron". Con el helicoptero posado en la azotea, el
        // aliado (escuadra o miliciano) que lleva mas de 8 s sin llegar al techo (trabado en una escalera o en otro piso, sin camino) se
        // acerca al helicoptero; asi nadie queda atras y se puede subir.
        public const float SegundosDeRezagoAlHeli = 8f, SegundosDeRezagoEnElTecho = 12f;
        Dictionary<int, float> rezagadosDelHeli => rezagadosDeLaMansion.rezagadosDelHeli;
        float proximaAyudaAlHeli { get => rezagadosDeLaMansion.proximaAyudaAlHeli; set => rezagadosDeLaMansion.proximaAyudaAlHeli = value; }
        public int AliadosAyudadosAlHeli { get => rezagadosDeLaMansion.AliadosAyudadosAlHeli; private set => rezagadosDeLaMansion.AliadosAyudadosAlHeli = value; }

        void TraerAliadosAlPisoNuevo(Soldier yo) => rezagadosDeLaMansion.TraerAliadosAlPisoNuevo(yo);
        void RescatarAliadosDeOtroPiso(Soldier yo) => rezagadosDeLaMansion.RescatarAliadosDeOtroPiso(yo);
        void AyudarALaEscuadraAlHeli() => rezagadosDeLaMansion.AyudarALaEscuadraAlHeli();

        sealed class AdaptadorDeRezagados : IOperacionRezagados
        {
            readonly OperacionDirector d;
            internal AdaptadorDeRezagados(OperacionDirector d) { this.d = d; }
            public Transform Heli => d.heli;
            public Transform HeliAterrizaje => d.heliAterrizaje;
            public bool MandoActivo => d.MandoActivo;
            public bool EstaEnElCampanario(Soldier a) => d.EstaEnElCampanario(a);
            public bool EncerradoTrasCompuerta(Soldier a, Soldier yo) => d.EncerradoTrasCompuerta(a, yo);
        }
    }
}
