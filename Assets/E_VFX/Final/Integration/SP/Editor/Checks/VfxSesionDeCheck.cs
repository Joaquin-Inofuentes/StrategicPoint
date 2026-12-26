// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.View;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Lo que dura un check de misión: engancha el <see cref="CueRecorder"/> al ámbito de efectos del juego (relevo de
    /// la compuerta + los dos buses), toma la línea de base de limpieza, muestrea cada cuadro (vistas alquiladas, basura
    /// por cuadro), junta criterios, medidas y capturas, y al cerrar escribe la evidencia y suelta todo. No toca el
    /// juego: las acciones las hace el check.
    /// </summary>
    public sealed class VfxSesionDeCheck : IDisposable
    {
        private readonly float _t0;
        private SceneCompositionRoot _ambito;
        private Scope _scope;
        private bool _enganchado;
        private ProfilerRecorder _basura;
        private long _basuraSuma;
        private int _basuraCuadros;
        private long _basuraMaxima;

        public VfxSesionDeCheck(string check)
        {
            Check = check;
            Integracion = SessionState.GetString(VfxModoDeCheck.ClaveIntegracion, string.Empty);
            Efectos = SessionState.GetString(VfxModoDeCheck.ClaveEfectos, string.Empty);
            _t0 = Time.realtimeSinceStartup;
            Recorder = new CueRecorder(Reloj, () => Time.time) { GraciaDeTramo = VfxCriterios.GraciaDeTramo };
        }

        public string Check { get; }

        /// <summary>Modo de integración con el que arrancó el Play (<see cref="VfxModoDeCheck.ClaveIntegracion"/>).</summary>
        public string Integracion { get; }

        /// <summary>Modo de efectos con el que arrancó el Play (<see cref="VfxModoDeCheck.ClaveEfectos"/>).</summary>
        public string Efectos { get; }

        public CueRecorder Recorder { get; }

        public List<VfxCriterio> Criterios { get; } = new List<VfxCriterio>();

        public List<KeyValuePair<string, double>> Medidas { get; } = new List<KeyValuePair<string, double>>();

        public List<string> Capturas { get; } = new List<string>();

        /// <summary>El ámbito de efectos enganchado (null si no había).</summary>
        public SceneCompositionRoot Ambito => _ambito;

        /// <summary>Ámbitos construidos que había al enganchar (tiene que haber uno).</summary>
        public int AmbitosConstruidos { get; private set; }

        /// <summary>"relevo", "sin-puerto", "puerto-sin-Target" o "sin-ambito".</summary>
        public string EstadoDelRelevo { get; private set; } = "sin-ambito";

        public bool TieneAjustes { get; private set; }

        public int VistasAlquiladasBase { get; private set; }

        public int VistasAlquiladasMaximo { get; private set; }

        public int SuscripcionesBase { get; private set; }

        public int SueltosBase { get; private set; }

        /// <summary>L2 (G4): alquiladas de pools sin vida máxima.</summary>
        public int VistasPersistentesBase { get; private set; }

        private ViewPoolService Pools => _ambito != null ? _ambito.Pools as ViewPoolService : null;

        public int VistasPersistentes() => Pools != null ? Pools.PersistentRentedCount : VistasAlquiladas();

        /// <summary>L3 (G4): sin las suscripciones de las instancias de pool, que se crean a pedido hasta su tope.</summary>
        public int SuscripcionesSinPools() => Suscripciones() - (Pools != null ? Pools.InstanceSubscriptionCount : 0);

        public float Segundos => Time.realtimeSinceStartup - _t0;

        /// <summary>true si el Play arrancó con el modo que el nombre del check pide (si no, se corrió fuera de CorrerLista).</summary>
        public bool ModoCorrecto => Integracion == VfxModoDeCheck.Integracion(Check) && Efectos == VfxModoDeCheck.Efectos(Check);

        /// <summary>Busca el ámbito y engancha el registrador. Se puede llamar una sola vez.</summary>
        public void Enganchar()
        {
            if (_enganchado)
            {
                return;
            }

            _enganchado = true;
            _ambito = VfxEscena.BuscarAmbito(out int construidos);
            AmbitosConstruidos = construidos;
            _scope = _ambito != null ? _ambito.Scope : null;
            if (_scope != null)
            {
                _scope.CueDiagnostics.Published += Recorder.OnCuePublished;
                _scope.DomainDiagnostics.Published += Recorder.OnDomainPublished;
                EstadoDelRelevo = VfxEscena.ApuntarRelevo(_scope, Recorder);
                TieneAjustes = VfxEscena.TieneAjustes(_scope);
            }

            _basura = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        }

        /// <summary>Línea de base de la limpieza (después de asentar, antes de provocar nada).</summary>
        public void MarcarBase()
        {
            VistasAlquiladasBase = VistasAlquiladas();
            VistasAlquiladasMaximo = VistasAlquiladasBase;
            VistasPersistentesBase = VistasPersistentes();
            SuscripcionesBase = SuscripcionesSinPools();
            VfxEscena.ContarObjetosNuestros(_ambito != null ? _ambito.transform : null, out int sueltos);
            SueltosBase = sueltos;
        }

        /// <summary>Una vez por cuadro: vistas alquiladas y basura del cuadro anterior.</summary>
        public void Muestrear()
        {
            int alquiladas = VistasAlquiladas();
            if (alquiladas > VistasAlquiladasMaximo)
            {
                VistasAlquiladasMaximo = alquiladas;
            }

            if (_basura.Valid)
            {
                long b = _basura.LastValue;
                _basuraSuma += b;
                _basuraCuadros++;
                if (b > _basuraMaxima)
                {
                    _basuraMaxima = b;
                }
            }
        }

        /// <summary>Reinicia sólo el promedio de basura (para medir un tramo en régimen).</summary>
        public void ReiniciarBasura()
        {
            _basuraSuma = 0;
            _basuraCuadros = 0;
            _basuraMaxima = 0;
        }

        public double BasuraMediaPorCuadro => _basuraCuadros > 0 ? (double)_basuraSuma / _basuraCuadros : double.NaN;

        public void Medir(string nombre, double valor) => Medidas.Add(new KeyValuePair<string, double>(nombre, valor));

        public void Agregar(VfxCriterio criterio) => Criterios.Add(criterio);

        public int VistasAlquiladas() => _ambito != null && _ambito.Pools != null ? _ambito.Pools.RentedCount : 0;

        public int Suscripciones() => _scope != null && !_scope.IsDisposed
            ? _scope.CueDiagnostics.SubscriptionCount + _scope.DomainDiagnostics.SubscriptionCount
            : 0;

        /// <summary>Captura de la cámara del juego como <c>&lt;check&gt;_&lt;n&gt;.jpg</c>.</summary>
        public void Capturar(Camera camara)
        {
            string ruta = VfxEscena.Capturar(camara, Check + "_" + (Capturas.Count + 1));
            if (ruta != null)
            {
                Capturas.Add(ruta);
            }
        }

        /// <summary>
        /// Agrega los criterios de limpieza (L1..L4), escribe <c>Logs/vfx_checks/&lt;check&gt;.json</c> y devuelve la línea
        /// "OK ..." / "FALLO ..." para <c>ChecksBugs065.Fin</c>.
        /// </summary>
        public string Cerrar(string titulo, int erroresNuevos, bool conLimpieza = true)
        {
            if (conLimpieza)
            {
                VfxEscena.ContarObjetosNuestros(_ambito != null ? _ambito.transform : null, out int sueltos);
                Medir("vistasAlquiladasFin", VistasAlquiladas());
                Medir("vistasAlquiladasBase", VistasAlquiladasBase);
                Medir("suscripcionesTotalesFin", Suscripciones());
                VfxEvaluacion.Limpieza(erroresNuevos, VistasPersistentes(), VistasPersistentesBase, SuscripcionesSinPools(),
                    SuscripcionesBase, sueltos, SueltosBase, Criterios);
            }
            else
            {
                Criterios.Add(new VfxCriterio("L1", erroresNuevos == 0, erroresNuevos + " errores o excepciones de consola nuevos"));
            }

            Medir("basuraMediaPorCuadro", BasuraMediaPorCuadro);
            Medir("basuraMaximaPorCuadro", _basuraMaxima);
            Medir("vistasAlquiladasMaximo", VistasAlquiladasMaximo);
            string json = VfxInformeJson.Armar(Check, Integracion, Efectos, Segundos, Criterios, Recorder, Medidas, Capturas);
            VfxEscena.EscribirEvidencia(Check, json);
            return VfxEvaluacion.Linea(titulo, Criterios);
        }

        public void Dispose()
        {
            if (_scope != null && !_scope.IsDisposed)
            {
                _scope.CueDiagnostics.Published -= Recorder.OnCuePublished;
                _scope.DomainDiagnostics.Published -= Recorder.OnDomainPublished;
                if (EstadoDelRelevo == "relevo")
                {
                    VfxEscena.ApuntarRelevo(_scope, null);
                }
            }

            Recorder.Activo = false;
            if (_basura.Valid)
            {
                _basura.Dispose();
            }

            _scope = null;
            _ambito = null;
        }

        private float Reloj() => Time.realtimeSinceStartup - _t0;
    }
}
