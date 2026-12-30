using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Core;
using SP.Enemigos;

namespace SP.Niveles
{
    public enum Especial { Ninguno, Dron, Fogonero, Mortero, Mula, Zapador, Oficial }

    public enum ZonaDeComposicion
    {
        N1Plaza, N1Escape,
        N2Puestos, N2Patio, N2CentroDeDatos, N2Ruta, N2PlazaDeLaMansion, N2Mansion, N2Ciudad, N2Extraccion
    }

    // Fase Coherencia P3.10 (7.F-2): que enemigo especial entra, donde y cada cuantos refuerzos. Dos tablas:
    //  - Filas: sobre los soldados COMUNES de cada zona (los que no salieron Pesado, Escudero, Perro ni Francotirador), se cuenta
    //    1, 2, 3... y el numero 'Desde' y luego cada 'Cada' se convierte.
    //  - Fijos: los que el director coloca una sola vez en el camino de la escuadra.
    // El tope simultaneo de cada uno lo aplica X.Aplicar (null = el soldado queda comun).
    public static class ComposicionDeEnemigos
    {
        public struct Fila
        {
            public ZonaDeComposicion Zona; public Especial Quien; public int Desde, Cada;
            public Fila(ZonaDeComposicion z, Especial q, int desde, int cada) { Zona = z; Quien = q; Desde = desde; Cada = cada; }
        }

        public struct Fijo
        {
            public ZonaDeComposicion Zona; public Especial Quien; public int Cantidad;
            public Fijo(ZonaDeComposicion z, Especial q, int cantidad) { Zona = z; Quien = q; Cantidad = cantidad; }
        }

        // Cadencias en dificultad media. La primera fila que coincide gana.
        public static readonly Fila[] Filas =
        {
            new Fila(ZonaDeComposicion.N1Plaza, Especial.Dron, 3, 5),
            new Fila(ZonaDeComposicion.N1Escape, Especial.Dron, 4, 6),
            new Fila(ZonaDeComposicion.N2PlazaDeLaMansion, Especial.Oficial, 3, 6),
            new Fila(ZonaDeComposicion.N2Mansion, Especial.Fogonero, 3, 9),
            new Fila(ZonaDeComposicion.N2Ciudad, Especial.Oficial, 3, 9),
            new Fila(ZonaDeComposicion.N2Ciudad, Especial.Dron, 6, 7),
            new Fila(ZonaDeComposicion.N2Extraccion, Especial.Dron, 4, 7),
        };

        public static readonly Fijo[] Fijos =
        {
            new Fijo(ZonaDeComposicion.N1Escape, Especial.Mortero, 1),
            new Fijo(ZonaDeComposicion.N1Escape, Especial.Dron, 1),
            new Fijo(ZonaDeComposicion.N2Puestos, Especial.Dron, 2),
            new Fijo(ZonaDeComposicion.N2Puestos, Especial.Zapador, 1),
            new Fijo(ZonaDeComposicion.N2Patio, Especial.Mortero, 1),
            new Fijo(ZonaDeComposicion.N2CentroDeDatos, Especial.Mula, 1),
            new Fijo(ZonaDeComposicion.N2Ruta, Especial.Zapador, 2),
            new Fijo(ZonaDeComposicion.N2Ruta, Especial.Dron, 2),
            new Fijo(ZonaDeComposicion.N2Extraccion, Especial.Dron, 2),
        };

        static readonly Dictionary<ZonaDeComposicion, int> comunes = new Dictionary<ZonaDeComposicion, int>();

        // Null = automatico: activa en el juego, apagada sin graficos (la suite) y con -sinespeciales.
        public static bool? Forzada;
        public static bool Habilitada => Forzada ?? (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null
            && Array.IndexOf(Environment.GetCommandLineArgs(), "-sinespeciales") < 0);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarTodo() { comunes.Clear(); Forzada = null; }

        // Cada director lo llama al arrancar su escena.
        public static void Reiniciar() => comunes.Clear();

        public static NivelDificultad DificultadActual => Dificultad.Activa ? Dificultad.Actual : NivelDificultad.Medio;

        public static int Tope(Especial q)
        {
            switch (q)
            {
                case Especial.Dron: return EnemigoDron.TopeSimultaneo;
                case Especial.Fogonero: return EnemigoFogonero.TopeSimultaneo;
                case Especial.Mortero: return EnemigoMortero.TopeSimultaneo;
                case Especial.Mula: return EnemigoMula.TopeSimultaneo;
                case Especial.Zapador: return EnemigoZapador.TopeSimultaneo;
                case Especial.Oficial: return EnemigoOficial.TopeSimultaneo;
                default: return 0;
            }
        }

        // Especial que corresponde al comun numero 'n' (desde 1) de la zona. Facil los espacia, dificil los junta.
        public static Especial Elegir(ZonaDeComposicion zona, int n, NivelDificultad dificultad)
        {
            foreach (var f in Filas)
            {
                if (f.Zona != zona) continue;
                int desde = f.Desde, cada = f.Cada;
                if (dificultad == NivelDificultad.Facil) { desde++; cada = cada * 3 / 2; }
                else if (dificultad == NivelDificultad.Dificil) cada = Mathf.Max(2, cada * 3 / 4);
                if (n >= desde && (n - desde) % cada == 0) return f.Quien;
            }
            return Especial.Ninguno;
        }

        // Cuantos fijos coloca la zona en esta dificultad (facil: uno menos, nunca cero).
        public static int CantidadFija(Fijo f, NivelDificultad dificultad) =>
            dificultad == NivelDificultad.Facil ? Mathf.Max(1, f.Cantidad - 1) : f.Cantidad;

        public static bool Aplicar(Especial quien, Soldier s)
        {
            switch (quien)
            {
                case Especial.Dron: return EnemigoDron.Aplicar(s) != null;
                case Especial.Fogonero: return EnemigoFogonero.Aplicar(s) != null;
                case Especial.Mortero: return EnemigoMortero.Aplicar(s) != null;
                case Especial.Mula: return EnemigoMula.Aplicar(s) != null;
                case Especial.Zapador: return EnemigoZapador.Aplicar(s) != null;
                case Especial.Oficial: return EnemigoOficial.Aplicar(s) != null;
                default: return false;
            }
        }

        // Para un refuerzo que quedo comun: lo cuenta y, si la tabla lo pide, lo convierte.
        public static Especial Convertir(ZonaDeComposicion zona, Soldier s)
        {
            if (!Habilitada || s == null) return Especial.Ninguno;
            comunes.TryGetValue(zona, out int n);
            comunes[zona] = ++n;
            var quien = Elegir(zona, n, DificultadActual);
            return quien != Especial.Ninguno && Aplicar(quien, s) ? quien : Especial.Ninguno;
        }

        // Crea y convierte los fijos de la zona. 'crear' recibe (nombre, numero) y devuelve el soldado ya puesto en su lugar.
        public static int Colocar(ZonaDeComposicion zona, Func<Especial, int, Soldier> crear)
        {
            if (!Habilitada) return 0;
            int hechos = 0, numero = 0;
            foreach (var f in Fijos)
            {
                if (f.Zona != zona) continue;
                for (int i = 0; i < CantidadFija(f, DificultadActual); i++)
                {
                    var s = crear(f.Quien, numero++);
                    if (s != null && Aplicar(f.Quien, s)) hechos++;
                }
            }
            if (hechos > 0) GameLog.Line($"[Composicion] {zona}: {hechos} enemigos especiales en el camino");
            return hechos;
        }

        // Punto a 'fraccion' del camino a pie entre 'desde' y 'hasta', corrido 'lateral' metros y a no menos de 'minimo' de 'desde'
        // (si el camino da): es por donde va a pasar la escuadra.
        public static Vector3 PuntoEnElCamino(Vector3 desde, Vector3 hasta, float fraccion, float lateral = 0f, float minimo = 16f)
        {
            var puntos = new[] { desde, hasta };
            if (NavMesh.SamplePosition(desde, out var a, 8f, NavMesh.AllAreas) && NavMesh.SamplePosition(hasta, out var b, 12f, NavMesh.AllAreas))
            {
                var camino = new NavMeshPath();
                if (NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino) && camino.corners.Length > 1) puntos = camino.corners;
            }
            float largo = 0f;
            for (int i = 1; i < puntos.Length; i++) largo += Vector3.Distance(puntos[i - 1], puntos[i]);
            float resta = Mathf.Clamp(Mathf.Max(largo * fraccion, minimo), 0f, largo * 0.95f);
            Vector3 p = puntos[puntos.Length - 1], dir = Vector3.forward;
            for (int i = 1; i < puntos.Length; i++)
            {
                float tramo = Vector3.Distance(puntos[i - 1], puntos[i]);
                if (tramo < 0.01f) continue;
                dir = (puntos[i] - puntos[i - 1]) / tramo;
                if (resta <= tramo) { p = puntos[i - 1] + dir * resta; break; }
                resta -= tramo;
            }
            var costado = Vector3.Cross(Vector3.up, dir).normalized * lateral;
            if (NavMesh.SamplePosition(p + costado, out var h, 3f, NavMesh.AllAreas)) return h.position;
            return NavMesh.SamplePosition(p, out var g, 6f, NavMesh.AllAreas) ? g.position : p;
        }
    }
}
