using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;
using static SP.Tutorial.TutorialManager;

namespace SP.Tutorial
{
    // Arma el tutorial al empezar: escena, eventos, lista de pasos y aviso de progreso guardado.
    sealed class TutorialManagerArranque : TutorialManagerConsultas
    {
        internal TutorialManagerArranque(TutorialManager m) : base(m) { }

        // Se llama desde Start, con el HUD ya creado.
        internal void Preparar()
        {
            Flags.Reiniciar();
            ModoDios.Poner(false);
            SP.UI.MenuDeOrdenes.PonerPista(-1);
            TutorialBeacon.QuitarTodas();
            TutorialLog.Reiniciar();
            tInicio = Time.time;

            var catalogo = CatalogoDelTutorial.Activo;
            if (catalogo == null) GameLog.Line("[AVISO] Falta el CatalogoDelTutorial en la escena: regenerar SC_Tutorial");
            else
            {
                objDummy = TransformDe(catalogo.EnemigoEstatico);
                objPared = TransformDe(catalogo.Pared);
                objDestruible = TransformDe(catalogo.Destruible);
                zonaA = TransformDe(catalogo.ZonaA);
                zonaB = TransformDe(catalogo.ZonaB);
                meta = TransformDe(catalogo.Meta);
            }
            if (objDummy != null)
            {
                dummy = objDummy.GetComponent<Soldier>();
                PonerVidaDePractica(dummy);
                // La postura no se serializa: se pone al empezar. Quieto, sin disparar.
                if (dummy != null && dummy.Brain != null) dummy.Brain.Stance = CombatStance.AltoElFuego;
            }
            if (objPared != null) marcaPared = objPared.GetComponent<ObstacleMarker>();
            if (objDestruible != null) marcaDestruible = objDestruible.GetComponent<ObstacleMarker>();
            soldadoInicial = driver != null && driver.Brain != null ? driver.Brain.Current : null;

            // Los aliados no le disparan al enemigo de practica (lo tiene que derribar el jugador).
            PostureDeAliados(CombatStance.AltoElFuego);
            m.Eventos.Suscribir();

            DefinirPasos(); if (!ModoSimple) SP.Player.PerfilTactil.Sumar(m,  "tutorial");
            // R17 2.13: en modo simple quedan solo los pasos de IdsSimples (el orden original se conserva).
            if (ModoSimple) pasos.RemoveAll(paso0 => !IdsSimples.Contains(paso0.Id));
            // R19 (punto 3): el simple v2 cambia gestos y textos de 4 pasos e inserta canon_simple (ver TutorialManager.Simple.cs).
            if (ModoSimple) new TutorialManagerVariantesSimples(m).AplicarVariantesSimples();
            TutorialLog.Escribir("[INICIO]", $"Tutorial listo: {pasos.Count} pasos. Escena {SceneManager.GetActiveScene().name}");
            int guardado = PasoGuardado;
            if (guardado >= 2 && guardado < pasos.Count - 1)
            {
                avisoRetomarHasta = Time.time + 25f;
                if (!TextosTactiles.Activo) SP.UI.AlertQueue.Push($"PASO {guardado + 1} GUARDADO: [F7] RETOMAR AHI  ·  [F8] SALTA EL PASO ACTUAL", SP.UI.AlertPriority.Media, 6f);
            }
            EmpezarPaso(0);
        }

        static Transform TransformDe(GameObject g) => g != null ? g.transform : null;

        void DefinirPasos()
        {
            new TutorialManagerPasosBasicos(m).Definir();
            new TutorialManagerPasosTacticos(m).Definir();
            new TutorialManagerPasosRadial(m).Definir();
            new TutorialManagerPasosEquipo(m).Definir();
            new TutorialManagerPasosTanque(m).Definir();
        }

        void EmpezarPaso(int i) => m.EmpezarPaso(i);
    }
}
