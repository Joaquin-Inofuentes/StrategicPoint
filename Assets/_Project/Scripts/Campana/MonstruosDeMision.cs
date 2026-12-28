using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Horda;
using SP.Mision;

namespace SP.Campana
{
    // Los infectados de las olas sueltos en LA LIBRETA. Que campañas los llevan, cuantos y cuales sale de Resources/Campana/Monstruos.txt.
    public sealed class MonstruosDeCampana
    {
        public const string Ruta = "Campana/Monstruos";
        public int Acto, Campana, Cantidad;
        public bool Encendido;
        public EspecieDeInfectado[] Especies;

        static List<MonstruosDeCampana> filas;
        public static IReadOnlyList<MonstruosDeCampana> Todas => filas ?? (filas = Leer(RecursosCache.Cargar<TextAsset>(Ruta)?.text ?? ""));

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => filas = null;

        public static List<MonstruosDeCampana> Leer(string texto)
        {
            var l = new List<MonstruosDeCampana>();
            foreach (var cruda in texto.Split('\n'))
            {
                var r = cruda.Trim();
                if (r.Length == 0 || r[0] == '#') continue;
                var c = r.Split('\t');
                l.Add(new MonstruosDeCampana
                {
                    Acto = int.Parse(c[0], CultureInfo.InvariantCulture), Campana = int.Parse(c[1], CultureInfo.InvariantCulture), Encendido = c[2].Trim() == "1",
                    Cantidad = int.Parse(c[3], CultureInfo.InvariantCulture), Especies = Array.ConvertAll(c[4].Split(','), x => (EspecieDeInfectado)Enum.Parse(typeof(EspecieDeInfectado), x.Trim())),
                });
            }
            return l;
        }

        // Los de esa mision, o null si su campaña los tiene apagados.
        public static MonstruosDeCampana De(MisionDeActo m)
        {
            int campana = Array.IndexOf(m.Campana.Acto.Campanas, m.Campana) + 1;
            foreach (var f in Todas) if (f.Acto == m.Campana.Acto.Numero && f.Campana == campana) return f.Encendido && f.Cantidad > 0 ? f : null;
            return null;
        }

        static bool EsDeCuidar(ObjetivoDeMision o) => o.Tipo == TipoDeObjetivo.Evacuar || o.Tipo == TipoDeObjetivo.Auxiliar;

        // En que objetivo salen: nunca el primero, y despues de ese no queda gente que cuidar. -1 = la mision no los lleva.
        public static int ObjetivoDe(MisionDeActo m)
        {
            int desde = 1;
            for (int i = 0; i < m.Objetivos.Length; i++) if (EsDeCuidar(m.Objetivos[i])) desde = Mathf.Max(desde, i + 1);
            return desde < m.Objetivos.Length ? desde : -1;
        }
    }

    // La manada de una mision: avisa, sale de a uno lejos del equipo y no cuenta para el objetivo.
    public sealed class MonstruosDeMision
    {
        public const float Demora = 8f, Aviso = 3f, CadaUno = 0.9f, Cerca = 24f, Lejos = 34f, Seguridad = 16f;
        readonly MonstruosDeCampana datos;
        readonly System.Random azar;
        readonly int cuantos;
        float reloj;
        bool avisado;
        public int Salieron { get; private set; }

        public MonstruosDeMision(MonstruosDeCampana datos, int cuantos, int semilla) { this.datos = datos; this.cuantos = cuantos; azar = new System.Random(semilla); }

        public void Tick(float dt, Vector3 equipo, GameObject prefab, Transform raiz, Action<string, float> avisar)
        {
            if (Salieron >= cuantos) return;
            reloj += dt;
            if (!avisado && reloj >= Demora - Aviso) { avisado = true; avisar("ALGO SE ACERCA, Y NO SON SOLDADOS", 4f); }
            if (reloj < Demora + Salieron * CadaUno || !Sitio(equipo, out var p)) return;
            var especie = datos.Especies[Salieron % datos.Especies.Length];
            Salieron++;
            var hacia = equipo - p; hacia.y = 0f;
            if (Salieron == cuantos) GameLog.Line($"[Campana] manada completa: {cuantos} infectados");
            EnemigoInfectado.Nacer(prefab, raiz, EnemigoInfectado.Prefijo + "_" + Salieron, especie, CatalogoDeInfectados.De(especie).Vida, p, hacia);
        }

        bool Sitio(Vector3 equipo, out Vector3 punto)
        {
            for (int i = 0; i < 12; i++)
            {
                float r = Mathf.Lerp(Cerca, Lejos, (float)azar.NextDouble());
                punto = equipo + Quaternion.Euler(0f, (float)azar.NextDouble() * 360f, 0f) * Vector3.forward * r;
                if (Application.isPlaying)
                {
                    if (!NavMesh.SamplePosition(punto, out var h, 5f, NavMesh.AllAreas)) continue;
                    punto = h.position;
                }
                if (SP.Enemigos.KitDeEnemigo.BuscarBlanco(punto, Seguridad) == null) return true;
            }
            punto = default;
            return false;
        }
    }
}
