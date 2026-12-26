// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Registrador de cues de los checks de misión (anexo F SP, 4.3). Sonda de sólo lectura: no publica nada ni toca el
    /// juego. Escucha tres fuentes del ámbito del juego:
    /// <list type="bullet">
    /// <item>la compuerta (<see cref="ICueGateObserver"/>): cues que pasaron o se bloquearon, POR EFECTO;</item>
    /// <item>el bus de cues (<see cref="OnCuePublished"/>, enganchado a <c>IBusDiagnostics.Published</c>): cues
    /// entregados, por tipo;</item>
    /// <item>el bus de dominio (<see cref="OnDomainPublished"/>): comandos del puente y hechos, por tipo.</item>
    /// </list>
    /// Cuenta por efecto y por tramo, con el primer y el último instante. <b>No asigna memoria por cue</b>: todo se
    /// reserva en el constructor (arreglos fijos y un diccionario de códigos armado una sola vez); un tipo nuevo ocupa
    /// una ranura libre de un arreglo fijo y, si no quedan, sólo suma a <see cref="TiposDesbordados"/>.
    /// <c>ResetCue</c> no cuenta como disparo de un efecto (la compuerta lo deja pasar siempre).
    /// </summary>
    public sealed class CueRecorder : ICueGateObserver, ICueReleaseObserver
    {
        /// <summary>Ranuras de tipos (cues o mensajes de dominio) que se pueden distinguir.</summary>
        public const int MaxTipos = 192;

        /// <summary>Cantidad de tramos (índices de <see cref="VfxTramo"/>).</summary>
        public const int Tramos = 4;

        private const int Efectos = 40;   // índice = número de efecto (1 a 39); el 0 no se usa

        private readonly Func<float> _reloj;
        private readonly Func<float> _relojDeGracia;
        private readonly Dictionary<string, int> _numeroPorCodigo;
        private readonly int[] _pasaron = new int[Efectos * Tramos];
        private readonly int[] _pasaronTrasGracia = new int[Efectos * Tramos];
        private readonly int[] _enBorde = new int[Efectos * Tramos];
        private readonly int[] _bloqueadas = new int[Efectos * Tramos];
        private readonly float[] _primero = new float[Efectos * Tramos];
        private readonly float[] _ultimo = new float[Efectos * Tramos];
        private readonly Type[] _tiposDeCue = new Type[MaxTipos];
        private readonly int[] _cuentaDeCue = new int[MaxTipos];
        private readonly Type[] _tiposDeDominio = new Type[MaxTipos];
        private readonly int[] _cuentaDeDominio = new int[MaxTipos];
        private int _usadosCue;
        private int _usadosDominio;
        private string _ultimoCodigo;
        private int _ultimoNumero;
        private VfxTramo _tramo;
        private VfxTramo _tramoAnterior;
        private float _cambioDeTramo;

        /// <param name="reloj">Segundos desde el comienzo del check (tiempo real). No debe asignar memoria.</param>
        /// <param name="relojDeGracia">G4 (PED-G3-14): reloj con el que se mide la gracia de tramo; el mismo del juego
        /// (la capa de tramo cuenta <c>Time.deltaTime</c>, que se atrasa en los tirones). null = <paramref name="reloj"/>.</param>
        public CueRecorder(Func<float> reloj, Func<float> relojDeGracia = null)
        {
            _reloj = reloj ?? throw new ArgumentNullException(nameof(reloj));
            _relojDeGracia = relojDeGracia ?? reloj;
            _numeroPorCodigo = new Dictionary<string, int>(EffectRoster.Count, StringComparer.Ordinal);
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry entry = EffectRoster.At(i);
                _numeroPorCodigo[entry.Code] = entry.Number;
            }

            Reiniciar();
        }

        /// <summary>false: no cuenta nada (los avisos se ignoran). Empieza en true.</summary>
        public bool Activo { get; set; } = true;

        /// <summary>Segundos después de un cambio de tramo en los que un disparo no cuenta para la coherencia.</summary>
        public float GraciaDeTramo { get; set; } = 3f;

        /// <summary>
        /// Tramo actual: los cues que lleguen se anotan en él. Durante la gracia que sigue a un cambio, el cue se anota
        /// también en el tramo anterior (sólo para la cobertura: no suma a <see cref="PasaronTrasGracia"/>). Así un cue que
        /// sale en el mismo cuadro del cambio, como LG-08 al pasar de Bosque a Huir, cuenta en el tramo que lo provocó
        /// (PED-W25-06, punto 4).
        /// </summary>
        public VfxTramo Tramo
        {
            get => _tramo;
            set
            {
                if (value == _tramo)
                {
                    return;
                }

                _tramoAnterior = _tramo;
                _tramo = (int)value >= 0 && (int)value < Tramos ? value : VfxTramo.Ninguno;
                _cambioDeTramo = _relojDeGracia();
                CambiosDeTramo++;
            }
        }

        /// <summary>Veces que cambió el tramo desde el último <see cref="Reiniciar"/>.</summary>
        public int CambiosDeTramo { get; private set; }

        /// <summary>Cues que pasaron la compuerta (sin <c>ResetCue</c>), de todos los efectos.</summary>
        public long TotalPasaron { get; private set; }

        /// <summary>Cues que la compuerta bloqueó (efecto apagado).</summary>
        public long TotalBloqueadas { get; private set; }

        /// <summary><c>ResetCue</c> que pasaron la compuerta (no cuentan como disparo de un efecto).</summary>
        public long TotalReinicios { get; private set; }

        /// <summary>Cues entregados por el bus de cues del ámbito (todos los tipos, con o sin compuerta).</summary>
        public long TotalCues { get; private set; }

        /// <summary>Mensajes del bus de dominio (comandos del puente y hechos).</summary>
        public long TotalDominio { get; private set; }

        /// <summary>Avisos de la compuerta con un código que no está en <see cref="EffectRoster"/>.</summary>
        public int CodigosDesconocidos { get; private set; }

        /// <summary>Tipos que no entraron en las ranuras fijas (sólo se cuentan aquí).</summary>
        public int TiposDesbordados { get; private set; }

        /// <summary>true si la compuerta avisó al menos una vez (el observador está enganchado y hay ajustes).</summary>
        public bool CompuertaVista => TotalPasaron + TotalBloqueadas + TotalReinicios > 0;

        /// <summary>Borra todos los conteos (no cambia el tramo actual ni el estado <see cref="Activo"/>).</summary>
        public void Reiniciar()
        {
            Array.Clear(_pasaron, 0, _pasaron.Length);
            Array.Clear(_pasaronTrasGracia, 0, _pasaronTrasGracia.Length);
            Array.Clear(_enBorde, 0, _enBorde.Length);
            Array.Clear(_bloqueadas, 0, _bloqueadas.Length);
            for (int i = 0; i < _primero.Length; i++)
            {
                _primero[i] = -1f;
                _ultimo[i] = -1f;
            }

            Array.Clear(_tiposDeCue, 0, _tiposDeCue.Length);
            Array.Clear(_cuentaDeCue, 0, _cuentaDeCue.Length);
            Array.Clear(_tiposDeDominio, 0, _tiposDeDominio.Length);
            Array.Clear(_cuentaDeDominio, 0, _cuentaDeDominio.Length);
            _usadosCue = 0;
            _usadosDominio = 0;
            TotalPasaron = 0;
            TotalCierres = 0;
            TotalBloqueadas = 0;
            TotalReinicios = 0;
            TotalCues = 0;
            TotalDominio = 0;
            CodigosDesconocidos = 0;
            TiposDesbordados = 0;
            CambiosDeTramo = 0;
            _tramoAnterior = _tramo;
            _cambioDeTramo = -1000f;
        }

        // ------------------------------------------------------------------ fuentes

        public void OnCuePassed(string effectCode, Type cueType)
        {
            if (!Activo)
            {
                return;
            }

            if (cueType == typeof(ResetCue))
            {
                TotalReinicios++;
                return;
            }

            int numero = NumeroDe(effectCode);
            if (numero <= 0)
            {
                return;
            }

            int i = Indice(numero, _tramo);
            float ahora = _reloj();
            _pasaron[i]++;
            if (_relojDeGracia() - _cambioDeTramo >= GraciaDeTramo)
            {
                _pasaronTrasGracia[i]++;
            }
            else if (_tramoAnterior != _tramo)
            {
                _enBorde[Indice(numero, _tramoAnterior)]++;   // borde de tramo: también cuenta en el que lo provocó
            }

            if (_primero[i] < 0f)
            {
                _primero[i] = ahora;
            }

            _ultimo[i] = ahora;
            TotalPasaron++;
        }

        /// <summary>Cierres que pasaron con el efecto en 0 (no son disparos).</summary>
        public long TotalCierres { get; private set; }

        /// <summary>El cierre ya se contó en <see cref="OnCuePassed"/>: no cuenta para la coherencia ni para B2.</summary>
        public void OnCueReleased(string effectCode, Type cueType)
        {
            if (!Activo || cueType == typeof(ResetCue))
            {
                return;
            }

            int numero = NumeroDe(effectCode);
            if (numero <= 0)
            {
                return;
            }

            TotalCierres++;
            int i = Indice(numero, _tramo);
            if (_pasaronTrasGracia[i] > 0 && _relojDeGracia() - _cambioDeTramo >= GraciaDeTramo)
            {
                _pasaronTrasGracia[i]--;
            }
        }

        public void OnCueBlocked(string effectCode, Type cueType)
        {
            if (!Activo)
            {
                return;
            }

            int numero = NumeroDe(effectCode);
            if (numero <= 0)
            {
                return;
            }

            _bloqueadas[Indice(numero, _tramo)]++;
            TotalBloqueadas++;
        }

        /// <summary>Para <c>IBusDiagnostics.Published</c> del bus de cues.</summary>
        public void OnCuePublished(Type cueType)
        {
            if (!Activo || cueType == null)
            {
                return;
            }

            TotalCues++;
            Sumar(_tiposDeCue, _cuentaDeCue, ref _usadosCue, cueType);
        }

        /// <summary>Para <c>IBusDiagnostics.Published</c> del bus de dominio.</summary>
        public void OnDomainPublished(Type messageType)
        {
            if (!Activo || messageType == null)
            {
                return;
            }

            TotalDominio++;
            if (messageType.Name == "LevelSegmentChanged")
            {
                _cambioDeTramo = _relojDeGracia();   // la gracia de la capa de tramo empieza cuando el puente avisa
            }

            Sumar(_tiposDeDominio, _cuentaDeDominio, ref _usadosDominio, messageType);
        }

        // ------------------------------------------------------------------ consultas

        /// <summary>
        /// Cues del efecto <paramref name="numero"/> que pasaron en el tramo, más los que llegaron durante la gracia del
        /// tramo siguiente (<see cref="EnBorde"/>).
        /// </summary>
        public int Pasaron(int numero, VfxTramo tramo) => Valido(numero) ? _pasaron[Indice(numero, tramo)] + _enBorde[Indice(numero, tramo)] : 0;

        /// <summary>Cues atribuidos a este tramo porque llegaron en la gracia del cambio al tramo siguiente.</summary>
        public int EnBorde(int numero, VfxTramo tramo) => Valido(numero) ? _enBorde[Indice(numero, tramo)] : 0;

        /// <summary>Igual que <see cref="Pasaron(int, VfxTramo)"/>, sin los que cayeron en la gracia de un cambio de tramo.</summary>
        public int PasaronTrasGracia(int numero, VfxTramo tramo) => Valido(numero) ? _pasaronTrasGracia[Indice(numero, tramo)] : 0;

        /// <summary>Cues del efecto que pasaron, en todos los tramos (cada cue una sola vez, sin los de borde).</summary>
        public int Pasaron(int numero)
        {
            int total = 0;
            for (int t = 0; t < Tramos && Valido(numero); t++)
            {
                total += _pasaron[Indice(numero, (VfxTramo)t)];
            }

            return total;
        }

        public int Bloqueadas(int numero, VfxTramo tramo) => Valido(numero) ? _bloqueadas[Indice(numero, tramo)] : 0;

        public int Bloqueadas(int numero)
        {
            int total = 0;
            for (int t = 0; t < Tramos; t++)
            {
                total += Bloqueadas(numero, (VfxTramo)t);
            }

            return total;
        }

        /// <summary>Segundo del primer cue que pasó (−1 si no hubo).</summary>
        public float Primero(int numero, VfxTramo tramo) => Valido(numero) ? _primero[Indice(numero, tramo)] : -1f;

        /// <summary>Segundo del último cue que pasó (−1 si no hubo).</summary>
        public float Ultimo(int numero, VfxTramo tramo) => Valido(numero) ? _ultimo[Indice(numero, tramo)] : -1f;

        /// <summary>Cues entregados de un tipo (por nombre corto, "ImpactCue").</summary>
        public int CuesDeTipo(string nombre) => Buscar(_tiposDeCue, _cuentaDeCue, _usadosCue, nombre);

        /// <summary>Mensajes de dominio de un tipo (por nombre corto, "DamageObserved").</summary>
        public int DominioDeTipo(string nombre) => Buscar(_tiposDeDominio, _cuentaDeDominio, _usadosDominio, nombre);

        /// <summary>Copia (con asignación: sólo para el informe) de los conteos de cues por tipo.</summary>
        public List<KeyValuePair<string, int>> ConteoDeCues() => Copiar(_tiposDeCue, _cuentaDeCue, _usadosCue);

        /// <summary>Copia (con asignación: sólo para el informe) de los conteos de dominio por tipo.</summary>
        public List<KeyValuePair<string, int>> ConteoDeDominio() => Copiar(_tiposDeDominio, _cuentaDeDominio, _usadosDominio);

        // ------------------------------------------------------------------ ayudas

        private int NumeroDe(string effectCode)
        {
            if (effectCode == null)
            {
                CodigosDesconocidos++;
                return 0;
            }

            if (ReferenceEquals(effectCode, _ultimoCodigo))
            {
                return _ultimoNumero;
            }

            if (!_numeroPorCodigo.TryGetValue(effectCode, out int numero))
            {
                CodigosDesconocidos++;
                return 0;
            }

            _ultimoCodigo = effectCode;
            _ultimoNumero = numero;
            return numero;
        }

        private static bool Valido(int numero) => numero > 0 && numero < Efectos;

        private static int Indice(int numero, VfxTramo tramo) => numero * Tramos + (int)tramo;

        private void Sumar(Type[] tipos, int[] cuentas, ref int usados, Type tipo)
        {
            for (int i = 0; i < usados; i++)
            {
                if (ReferenceEquals(tipos[i], tipo))
                {
                    cuentas[i]++;
                    return;
                }
            }

            if (usados >= tipos.Length)
            {
                TiposDesbordados++;
                return;
            }

            tipos[usados] = tipo;
            cuentas[usados] = 1;
            usados++;
        }

        private static int Buscar(Type[] tipos, int[] cuentas, int usados, string nombre)
        {
            for (int i = 0; i < usados; i++)
            {
                if (string.Equals(tipos[i].Name, nombre, StringComparison.Ordinal))
                {
                    return cuentas[i];
                }
            }

            return 0;
        }

        private static List<KeyValuePair<string, int>> Copiar(Type[] tipos, int[] cuentas, int usados)
        {
            var lista = new List<KeyValuePair<string, int>>(usados);
            for (int i = 0; i < usados; i++)
            {
                lista.Add(new KeyValuePair<string, int>(tipos[i].Name, cuentas[i]));
            }

            lista.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
            return lista;
        }
    }
}
