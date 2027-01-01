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
    // Base de las partes del tutorial: recibe la fachada por constructor y da acceso al estado compartido.
    abstract class TutorialManagerContexto
    {
        protected readonly TutorialManager m;
        protected internal TutorialManagerContexto(TutorialManager fachada) { m = fachada; }

        private protected TutorialManagerEstado e => m.e;
        protected TutorialFlags Flags => m.Flags;
        protected GameObject prefabEnemigo => m.prefabEnemigo;
        protected float pausaEntrePasos => m.pausaEntrePasos;
        protected int Indice => m.Indice;
        protected bool Terminado => m.Terminado;
        protected Paso PasoActual => m.PasoActual;

        // Los campos del estado, con el mismo nombre que tenian en TutorialManager.
        private protected List<Paso> pasos => e.pasos;
        private protected List<float> duraciones => e.duraciones;
        private protected ref TutorialUI ui => ref e.ui;
        private protected ref PlayerInputDriver driver => ref e.driver;
        private protected ref float tInicio => ref e.tInicio;
        private protected ref float tPaso => ref e.tPaso;
        private protected ref float sinProgreso => ref e.sinProgreso;
        private protected ref float pausaHasta => ref e.pausaHasta;
        private protected ref bool pausaActiva => ref e.pausaActiva;
        private protected ref string pistaMostrada => ref e.pistaMostrada;
        private protected ref int bajas => ref e.bajas;
        private protected List<IDisposable> suscripciones => e.suscripciones;
        private protected ref Soldier soldadoInicial => ref e.soldadoInicial;
        private protected List<Soldier> aliados => e.aliados;
        private protected ref float ultimoYaw => ref e.ultimoYaw;
        private protected ref float ultimoPitch => ref e.ultimoPitch;
        private protected ref float acumYaw => ref e.acumYaw;
        private protected ref float acumPitch => ref e.acumPitch;
        private protected HashSet<int> ordenadosARts => e.ordenadosARts;
        private protected ref int aliadoSeleccionadoId => ref e.aliadoSeleccionadoId;
        private protected HashSet<int> idsOlaA => e.idsOlaA;
        private protected HashSet<int> idsOlaB => e.idsOlaB;
        private protected List<Soldier> olaViva => e.olaViva;
        private protected ref int muertosOlaA => ref e.muertosOlaA;
        private protected ref int bajasTotales => ref e.bajasTotales;
        private protected ref float ultimoCd => ref e.ultimoCd;
        private protected ref float proximoRelleno => ref e.proximoRelleno;
        private protected ref Vector3 tanquePosInicio => ref e.tanquePosInicio;
        private protected ref bool olaBLanzada => ref e.olaBLanzada;
        private protected ref bool rtsAjustado => ref e.rtsAjustado;
        private protected ref float proximoAcoso => ref e.proximoAcoso;
        private protected ref float proximaCura => ref e.proximaCura;
        private protected ref Transform objDummy => ref e.objDummy;
        private protected ref Transform objPared => ref e.objPared;
        private protected ref Transform objDestruible => ref e.objDestruible;
        private protected ref Transform zonaA => ref e.zonaA;
        private protected ref Transform zonaB => ref e.zonaB;
        private protected ref Transform meta => ref e.meta;
        private protected ref ObstacleMarker marcaPared => ref e.marcaPared;
        private protected ref ObstacleMarker marcaDestruible => ref e.marcaDestruible;
        private protected ref Soldier dummy => ref e.dummy;
        private protected ref TutorialBeacon balizaDummy => ref e.balizaDummy;
        private protected ref TutorialBeacon balizaPared => ref e.balizaPared;
        private protected ref TutorialBeacon balizaDestruible => ref e.balizaDestruible;
        private protected ref TutorialBeacon balizaTanque => ref e.balizaTanque;
        private protected ref TutorialBeacon balizaZonaA => ref e.balizaZonaA;
        private protected ref TutorialBeacon balizaZonaB => ref e.balizaZonaB;
        private protected ref TutorialBeacon balizaMeta => ref e.balizaMeta;
        private protected List<TutorialBeacon> balizasAliados => e.balizasAliados;
        private protected ref VictoriaTutorial victoria => ref e.victoria;
        private protected List<GameObject> coberturasPractica => e.coberturasPractica;
        private protected List<TutorialBeacon> balizasCobertura => e.balizasCobertura;
        private protected ref float tCorriendo => ref e.tCorriendo;
        private protected ref bool saltoVisto => ref e.saltoVisto;
        private protected ref WeaponKind armaInicial => ref e.armaInicial;
        private protected HashSet<WeaponKind> armasVistas => e.armasVistas;
        private protected ref Soldier enemigoCuchillo => ref e.enemigoCuchillo;
        private protected ref Soldier enemigoGranada => ref e.enemigoGranada;
        private protected ref Soldier enemigoAtaque => ref e.enemigoAtaque;
        private protected ref CajaDeSuministros cajaTutorial => ref e.cajaTutorial;
        private protected ref TutorialBeacon balizaCaja => ref e.balizaCaja;
        private protected ref int suministrosBase => ref e.suministrosBase;
        private protected ref TutorialBeacon balizaCuchillo => ref e.balizaCuchillo;
        private protected ref TutorialBeacon balizaGranada => ref e.balizaGranada;
        private protected ref TutorialBeacon balizaAtaque => ref e.balizaAtaque;
        private protected ref TutorialBeacon balizaPunto => ref e.balizaPunto;
        private protected ref int ordenesDeAsalto => ref e.ordenesDeAsalto;
        private protected ref ObstacleMarker muroAliado => ref e.muroAliado;
        private protected ref float acercarseDesde => ref e.acercarseDesde;
        private protected ref TorretaFija torretaPractica => ref e.torretaPractica;
        private protected ref TutorialBeacon balizaTorreta => ref e.balizaTorreta;
        private protected ref Soldier herido => ref e.herido;
        private protected ref ObstacleMarker muroPractica => ref e.muroPractica;
        private protected ref TutorialBeacon balizaMuro => ref e.balizaMuro;
        private protected ref bool danoReducido => ref e.danoReducido;
        private protected ref float avisoRetomarHasta => ref e.avisoRetomarHasta;
        private protected ref int saltandoHasta => ref e.saltandoHasta;
        private protected ref bool olaCanonLanzada => ref e.olaCanonLanzada;
        private protected ref bool seleccionSimpleHecha => ref e.seleccionSimpleHecha;
        protected const int BajasNecesarias = TutorialManagerEstado.BajasNecesarias;

        protected static readonly Color cian = new Color(0.30f, 0.85f, 1f), verde = new Color(0.40f, 0.92f, 0.50f);
        protected static readonly Color naranja = new Color(1f, 0.66f, 0.25f), dorado = new Color(1f, 0.86f, 0.30f);
        protected static readonly Color naranja_ = new Color(1f, 0.66f, 0.25f);

        protected static void Destroy(UnityEngine.Object o) => UnityEngine.Object.Destroy(o);

        protected Sub S(string texto, string mensaje, string pista, Func<bool> leer, Action<bool> poner, Func<string> vivo = null)
            => new Sub { Texto = texto, Mensaje = mensaje, Pista = pista, Leer = leer, Poner = poner, TextoVivo = vivo };
    }
}
