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
    // Modelo del progreso: todo el estado compartido entre los pasos, el control y los eventos.
    sealed class TutorialManagerEstado
    {
        internal readonly List<Paso> pasos = new List<Paso>();
        internal readonly List<float> duraciones = new List<float>();
        internal TutorialUI ui;
        internal PlayerInputDriver driver;
        internal float tInicio, tPaso, sinProgreso, pausaHasta;
        internal bool pausaActiva;
        internal string pistaMostrada = "";
        internal int bajas;
        internal readonly List<IDisposable> suscripciones = new List<IDisposable>();

        // ---- Estado compartido entre pasos ----
        internal Soldier soldadoInicial;
        internal readonly List<Soldier> aliados = new List<Soldier>();
        internal float ultimoYaw, ultimoPitch, acumYaw, acumPitch;
        internal readonly HashSet<int> ordenadosARts = new HashSet<int>();
        internal int aliadoSeleccionadoId = -1;
        internal readonly HashSet<int> idsOlaA = new HashSet<int>(), idsOlaB = new HashSet<int>();
        internal readonly List<Soldier> olaViva = new List<Soldier>();
        internal int muertosOlaA, bajasTotales;
        internal float ultimoCd = 1f;
        internal const int BajasNecesarias = 3;
        internal float proximoRelleno;
        internal Vector3 tanquePosInicio;
        internal bool olaBLanzada, rtsAjustado;
        internal float proximoAcoso, proximaCura;
        internal Transform objDummy, objPared, objDestruible, zonaA, zonaB, meta;
        internal ObstacleMarker marcaPared, marcaDestruible;
        internal Soldier dummy;
        internal TutorialBeacon balizaDummy, balizaPared, balizaDestruible, balizaTanque, balizaZonaA, balizaZonaB, balizaMeta;
        internal readonly List<TutorialBeacon> balizasAliados = new List<TutorialBeacon>();
        internal VictoriaTutorial victoria;
        internal readonly List<GameObject> coberturasPractica = new List<GameObject>();
        internal readonly List<TutorialBeacon> balizasCobertura = new List<TutorialBeacon>();
        internal float tCorriendo;
        internal bool saltoVisto;
        internal WeaponKind armaInicial;
        internal readonly HashSet<WeaponKind> armasVistas = new HashSet<WeaponKind>();
        internal Soldier enemigoCuchillo, enemigoGranada, enemigoAtaque;
        internal CajaDeSuministros cajaTutorial; internal TutorialBeacon balizaCaja; internal int suministrosBase;
        internal TutorialBeacon balizaCuchillo, balizaGranada, balizaAtaque, balizaPunto;
        internal int ordenesDeAsalto;
        internal ObstacleMarker muroAliado;
        internal float acercarseDesde;
        internal TorretaFija torretaPractica;
        internal TutorialBeacon balizaTorreta;
        internal Soldier herido;
        internal ObstacleMarker muroPractica;
        internal TutorialBeacon balizaMuro;
        internal bool danoReducido;
        internal float avisoRetomarHasta;
        internal int saltandoHasta = -1;
        internal bool olaCanonLanzada, seleccionSimpleHecha;
    }
}
