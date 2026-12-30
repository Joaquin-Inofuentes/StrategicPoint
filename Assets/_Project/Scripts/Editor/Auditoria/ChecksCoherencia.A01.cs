using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Niveles;
using SP.Presentation;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    // Comprobaciones de los fallos de la auditoria A01.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-A01-01")]
        public static List<string> A01_ElEquipoPropioNuncaEsBlanco()
        {
            var fallas = new List<string>();
            var d = DomEscenario();
            try
            {
                var a = DomSoldado(d, TeamId.Enemy, Vector3.zero);
                var b = DomSoldado(d, TeamId.Enemy, new Vector3(3f, 0f, 0f));
                var rival = DomSoldado(d, TeamId.Player, new Vector3(6f, 0f, 0f));
                a.Brain.Bootstrap(); b.Brain.Bootstrap();
                a.Health.TakeDamage(5, a.Id);   // caida: el atacante es el propio soldado
                if (a.Brain.CurrentTarget != null || b.Brain.CurrentTarget != null) fallas.Add("el dano de caida fija un blanco del propio equipo");
                a.Health.TakeDamage(5, b.Id);
                if (a.Brain.CurrentTarget == b) fallas.Add("toma de blanco al aliado que le pego");
                a.Brain.ReaccionarAGolpe(b);
                if (a.Brain.CurrentTarget == b) fallas.Add("ReaccionarAGolpe acepta a un aliado");
                a.Health.TakeDamage(5, rival.Id);
                if (a.Brain.CurrentTarget != rival) fallas.Add("ya no reacciona al que le dispara del bando contrario");
            }
            finally { ActorRegistry.Invalidate(); }
            return fallas;
        }

        [Coherencia("COH-A01-02")]
        public static List<string> A01_ProgresoDelNivel1()
        {
            var fallas = new List<string>();
            if (ProgresoDeNiveles.NombreDe(ProgresoDeNiveles.IdNivel1) != "Nivel 1") fallas.Add("el id del Nivel 1 se llama " + ProgresoDeNiveles.NombreDe(ProgresoDeNiveles.IdNivel1));
            if (ProgresoDeNiveles.NombreDe(ProgresoDeNiveles.IdOperacion) != "Nivel 2") fallas.Add("la Operacion se anota como " + ProgresoDeNiveles.NombreDe(ProgresoDeNiveles.IdOperacion));
            var ids = new HashSet<int> { ProgresoDeNiveles.IdTutorial, ProgresoDeNiveles.IdOperacion, ProgresoDeNiveles.IdNivel3, ProgresoDeNiveles.IdNivel4,
                ProgresoDeNiveles.IdNivel5, ProgresoDeNiveles.IdDominio, ProgresoDeNiveles.IdBruma };
            if (ids.Contains(ProgresoDeNiveles.IdNivel1)) fallas.Add("el id del Nivel 1 pisa el de otro nivel");
            return fallas;
        }

        [Coherencia("COH-A01-03")]
        public static List<string> A01_AvisoDeBloqueoSinRepetir()
        {
            var fallas = new List<string>();
            var g = new GameObject("Cerebro");
            var b = g.AddComponent<SP.Ai.AiBrain>();
            var destino = new Vector3(10f, 0f, 10f);
            int avisos = 0;
            for (float t = 0f; t < 25f; t += 2.5f) if (b.AnotarDestinoBloqueado(destino, t)) avisos++;
            if (avisos != 1) fallas.Add("el mismo destino aviso " + avisos + " veces en 25 s");
            if (!b.AnotarDestinoBloqueado(destino + Vector3.right * 8f, 26f)) fallas.Add("un destino nuevo no avisa");
            Object.DestroyImmediate(g);
            return fallas;
        }

        [Coherencia("COH-A01-04")]
        public static List<string> A01_UnDerrumbeNoRehaceLaGrilla()
        {
            var fallas = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piso.transform.position = new Vector3(0f, -0.5f, 0f); piso.transform.localScale = new Vector3(60f, 1f, 60f);
            var muro = GameObject.CreatePrimitive(PrimitiveType.Cube);
            muro.transform.position = new Vector3(0f, 1f, 0f); muro.transform.localScale = new Vector3(8f, 2f, 2f);
            Physics.SyncTransforms();
            NavService.Invalidate();
            var grafo = NavService.Graph;
            if (!grafo.IsBlockedAt(Vector3.zero)) fallas.Add("el muro no bloquea la grilla");
            int construcciones = NavService.Construcciones, bloqueados = grafo.BlockedCount;
            var zona = muro.GetComponent<Collider>().bounds;
            muro.SetActive(false);
            NavService.Despejar(zona);
            if (NavService.Graph.IsBlockedAt(Vector3.zero) || NavService.Graph.BlockedCount >= bloqueados) fallas.Add("la zona del muro caido sigue bloqueada");
            if (NavService.Construcciones != construcciones) fallas.Add("el derrumbe rehizo la grilla entera");
            NavService.Invalidate();
            return fallas;
        }

        [Coherencia("COH-A01-06")]
        public static List<string> A01_FarolesDentroDelTope()
        {
            var fallas = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var faroles = new List<Light>();
            for (int i = 0; i < 49; i++)
            {
                var poste = new GameObject("Luz_" + i + "_0");
                poste.transform.position = new Vector3(i * 20f, 0f, 0f);
                var l = new GameObject("Luz").AddComponent<Light>();
                l.type = LightType.Point;
                l.transform.SetParent(poste.transform, false);
                if (!SombrasDeLuces.EsFarol(l)) fallas.Add("no reconoce el farol del vestidor");
                faroles.Add(l);
            }
            var cercano = faroles[0]; var lejano = faroles[48];
            SombrasDeLuces.LimitarFaroles(faroles, Vector3.zero, SombrasDeLuces.TopeDeFaroles);
            int encendidos = faroles.FindAll(l => l.enabled).Count;
            if (encendidos != SombrasDeLuces.TopeDeFaroles) fallas.Add("faroles encendidos: " + encendidos);
            if (!cercano.enabled || lejano.enabled) fallas.Add("no quedan los mas cercanos al foco");
            SombrasDeLuces.LimitarFaroles(faroles, new Vector3(960f, 0f, 0f), SombrasDeLuces.TopeDeFaroles);
            if (cercano.enabled || !lejano.enabled) fallas.Add("al mover el foco no se vuelven a encender");
            return fallas;
        }

        [Coherencia("COH-A01-05")]
        public static List<string> A01_MaterialSinShaderDeError()
        {
            var m = SafeMaterial.Create(Color.red);
            var fallas = new List<string>();
            if (m.shader == null || m.shader.name.Contains("InternalError")) fallas.Add("material con shader de error");
            Object.DestroyImmediate(m);
            return fallas;
        }
    }
}
