// VFXFinal · Fase Coherencia · variantes de los efectos existentes (7.D) · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Variantes
{
    /// <summary>
    /// Punto de entrada de las variantes de los efectos. <c>SpGameInstallers.AddDefaults</c> llama a <see cref="AddTo"/>.
    /// Solo con los ajustes del jugador: los checks ("todos"/"ninguno") comparan cues exactos.
    /// </summary>
    public static class VariantesInstallers
    {
        public static void AddTo(List<InstallerAsset> into, List<Object> created)
        {
            if (SpCheckSession.EffectsMode != SpCheckEffectsMode.Player)
            {
                return;
            }

            var installer = ScriptableObject.CreateInstance<VariantesInstaller>();
            installer.hideFlags = HideFlags.DontSave;
            installer.name = "VFXF_Instalador_Variantes";
            into.Add(installer);
            created.Add(installer);
        }
    }

    /// <summary>No instala controllers: trae el variador que la compuerta usa.</summary>
    public sealed class VariantesInstaller : ModelInstallerAsset, ICueVariatorSource
    {
        private VarianteEfectos _variador;

        public override string Key => "VFXF_Variantes";

        public override int Order => 0;

        public ICueVariator Variator => _variador ?? (_variador = VarianteEfectos.Crear());

        public override void Install(IInstallContext context)
        {
            IClock clock = context.Clock;
            ((VarianteEfectos)Variator).Segundos = () => clock.Time;
        }
    }

    /// <summary>Regla de variante de un tipo de cue: publica en <paramref name="bus"/> lo que corresponda.</summary>
    public delegate void Regla<T>(VarianteEfectos v, string efecto, float intensidad, in T cue, ICueBus bus) where T : struct, ICue;

    /// <summary>
    /// Variador determinista. La semilla sale del tipo de cue y de la posición cuantizada a 0,1 m (hechos puntuales), del
    /// identificador (cosas que se actualizan: fuegos, charcos) o del tramo de tiempo (clima): la misma semilla repite la
    /// misma variante. Los factores son multiplicativos para que un cierre (0) siga siendo un cierre.
    /// Un cue sin regla pasa sin cambios.
    /// </summary>
    public sealed class VarianteEfectos : ICueVariator
    {
        private readonly Dictionary<Type, Delegate> _reglas = new Dictionary<Type, Delegate>();

        /// <summary>Gemelos de humo encendidos, para apagar exactamente los mismos.</summary>
        public readonly Dictionary<int, int> Gemelos = new Dictionary<int, int>();

        /// <summary>Muertos por fuego: su disolución es de ceniza.</summary>
        public readonly HashSet<EntityId> Quemados = new HashSet<EntityId>();

        public Func<float> Segundos = () => 0f;

        /// <summary>Intensidad de la lluvia y la ceniza que pasaron por acá (0..1).</summary>
        public float Lluvia;
        public float Ceniza;

        public static VarianteEfectos Crear()
        {
            var v = new VarianteEfectos();
            VariantesImpacto.Registrar(v);
            VariantesFuego.Registrar(v);
            VariantesMundo.Registrar(v);
            return v;
        }

        public void Agregar<T>(Regla<T> regla) where T : struct, ICue
        {
            _reglas.Add(typeof(T), regla);
        }

        public bool TieneRegla(Type tipo) => _reglas.ContainsKey(tipo);

        public void Publish<T>(string effectCode, float intensity, in T cue, ICueBus target) where T : struct, ICue
        {
            if (typeof(T) == typeof(ResetCue))
            {
                Gemelos.Clear();
                Quemados.Clear();
                Lluvia = 0f;
                Ceniza = 0f;
            }

            if (_reglas.TryGetValue(typeof(T), out Delegate regla))
            {
                ((Regla<T>)regla)(this, effectCode, intensity, in cue, target);
                return;
            }

            target.Publish(in cue);
        }

        // ---- semillas y ayudas (FNV-1a + mezcla; nada depende de GetHashCode de texto) ----

        public static uint Semilla(int tipo, int a, int b = 0, int c = 0)
        {
            unchecked
            {
                uint h = 2166136261u;
                h = (h ^ (uint)tipo) * 16777619u;
                h = (h ^ (uint)a) * 16777619u;
                h = (h ^ (uint)b) * 16777619u;
                h = (h ^ (uint)c) * 16777619u;
                return Mezclar(h);
            }
        }

        public static uint Semilla(int tipo, Vector3 p)
        {
            return Semilla(tipo, Mathf.RoundToInt(p.x * 10f), Mathf.RoundToInt(p.y * 10f), Mathf.RoundToInt(p.z * 10f));
        }

        public static uint Semilla(int tipo, EntityId id) => Semilla(tipo, id.Value);

        /// <summary>Uno de los <paramref name="valores"/> según la semilla; la sal separa parámetros.</summary>
        public static float Elegir(uint semilla, int sal, params float[] valores) => valores[Indice(semilla, sal, valores.Length)];

        public static int Indice(uint semilla, int sal, int n)
        {
            unchecked
            {
                return (int)(Mezclar(semilla + (uint)sal * 2654435761u) % (uint)n);
            }
        }

        /// <summary>Gira una dirección alrededor de la vertical y la inclina un poco. Cero sigue en cero.</summary>
        public static Vector3 Desviar(Vector3 dir, float giro, float elevar = 0f)
        {
            if (dir.sqrMagnitude < 1e-8f)
            {
                return dir;
            }

            Vector3 r = Quaternion.AngleAxis(giro, Vector3.up) * dir;
            return elevar == 0f ? r : (r.normalized + Vector3.up * elevar).normalized * dir.magnitude;
        }

        private static uint Mezclar(uint h)
        {
            unchecked
            {
                h ^= h >> 16;
                h *= 0x85ebca6bu;
                h ^= h >> 13;
                h *= 0xc2b2ae35u;
                return h ^ (h >> 16);
            }
        }
    }
}
