using System.Collections.Generic;
using SP.Vfx;
using UnityEngine;

namespace SP.Mil.Fx.Controlador
{
    // Cablea eventos de SP.Vfx a efectos "mil". Encendido de fabrica al jugar (SP.Mil.Juego.ContenidoMil: opcion de
    // CONTENIDO y argumento -vfxmil si|no). En las pruebas del editor no se enciende solo.
    public static class EnganchesMil
    {
        public const string Ajuste = "vfx.mil";

        public static readonly Dictionary<string, string> Tabla = new Dictionary<string, string>
        {
            { "impacto:Tierra", "impacto_tierra-01" }, { "impacto:Concreto", "impacto_concreto-01" }, { "impacto:Metal", "impacto_metal-01" },
            { "impacto:Madera", "impacto_madera-01" }, { "impacto:Vidrio", "impacto_vidrio-01" }, { "impacto:Arena", "impacto_arena-01" },
            { "impacto:Nieve", "rafaga_nieve-01" }, { "impacto:Agua", "salpicadura_agua-01" }, { "impacto:Carne", "impacto_carne-01" },
            { "impacto:Vegetacion", "impacto_vegetacion-01" }, { "impacto:Energia", "impacto_energia-01" },
            { "explosion:Chica", "explosion_granada-01" }, { "explosion:Media", "explosion_mortero-01" }, { "explosion:Grande", "explosion_hongo-01" },
            { "explosion:Vehiculo", "explosion_combustible-01" }, { "explosion:Agua", "geiser-01" }, { "explosion:Electrica", "explosion_emp-01" },
            { "explosion:Toxica", "nube_toxica-01" }, { "explosion:Hielo", "nova_de_hielo-01" },
            { "habilidad:OndaDeChoque", "onda_de_choque_area-01" }, { "habilidad:CuracionEnArea", "curacion_area-01" },
            { "habilidad:Teletransporte", "teletransporte-01" }, { "habilidad:GolpeSuelo", "golpe_de_suelo-01" },
            { "habilidad:Invocacion", "invocacion-01" }, { "habilidad:Grito", "grito_de_guerra-01" }, { "habilidad:ExplosionArcana", "vacio_arcano-01" },
            { "estado:Quemado", "estado_quemado-01" }, { "estado:Congelado", "estado_congelado-01" }, { "estado:Envenenado", "estado_envenenado-01" },
            { "estado:Aturdido", "estado_aturdido-01" }, { "estado:Electrificado", "estado_electrificado-01" }, { "estado:Curando", "estado_curando-01" },
            { "estado:Escudo", "estado_escudo-01" }, { "estado:Potenciado", "estado_potenciado-01" }, { "estado:Marcado", "estado_marcado-01" },
        };

        static readonly Dictionary<(Transform, EstadoVfx), int> estados = new Dictionary<(Transform, EstadoVfx), int>();
        public static bool Activo { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Leer()
        {
            estados.Clear();
            Activar(SP.Mil.Juego.ContenidoMil.Efectos);
        }

        // Lo que esta escena va a pedir: la variante de cada clave (su eleccion arma un texto la primera vez) y su guion.
        static readonly List<string> deLaEscena = new List<string>();
        public static void Precalentar()
        {
            deLaEscena.Clear();
            foreach (var kv in Tabla) deLaEscena.Add(SP.Mil.Juego.VarianteDeEfecto.Elegir(kv.Key, kv.Value));
            FxMil.Precalentar(deLaEscena);
        }

        public static void Activar(bool si)
        {
            Activo = si;
            SP.Vfx.Vfx.Sustituto = si ? Sustituir : (System.Func<string, Vector3, Vector3, float, Transform, float, int>)null;
            SP.Vfx.Vfx.QuitarSustituto = si ? Quitar : (System.Action<int>)null;
            SP.Vfx.Vfx.QuitarEstadoSustituto = si ? QuitarEstado : (System.Action<Transform, EstadoVfx>)null;
        }

        // Los manejadores salen en negativo para no chocar con los de VfxSeguidos.
        static int Sustituir(string clave, Vector3 punto, Vector3 normal, float escala, Transform sigue, float segundos)
        {
            if (!Tabla.TryGetValue(clave, out var ficha)) return 0;
            var id = SP.Mil.Juego.VarianteDeEfecto.Elegir(clave, ficha);
            if (id == null) return 0;
            if (sigue == null) return -FxMil.Lanzar(id, punto, normal, escala);
            int m = FxMil.Seguir(id, sigue, segundos > 0f ? segundos : 600f);
            if (m != 0 && System.Enum.TryParse(clave.Substring(clave.IndexOf(':') + 1), out EstadoVfx e))
            {
                if (estados.TryGetValue((sigue, e), out var previo)) FxMil.Quitar(previo);
                estados[(sigue, e)] = m;
            }
            return -m;
        }

        static void Quitar(int negativo) => FxMil.Quitar(-negativo);

        static void QuitarEstado(Transform unidad, EstadoVfx estado)
        {
            if (!estados.TryGetValue((unidad, estado), out var m)) return;
            FxMil.Quitar(m);
            estados.Remove((unidad, estado));
        }
    }
}
