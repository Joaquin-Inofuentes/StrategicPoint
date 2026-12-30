using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using SP.Combat;
using SP.Core;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Sesion en red de mentira, sin autoridad: la maquina de un cliente.
        sealed class SesionDeCliente : ISesion
        {
            public bool EnRed => true;
            public bool TengoAutoridad => false;
            public bool EsRemoto(int jugador) => false;
            public int JugadorLocal => 1;
            public void EnviarComando(int jugador, in ComandoDeJugador comando) { }
            public bool TryComando(int jugador, out ComandoDeJugador comando) { comando = default; return false; }
        }

        [Coherencia("COH-ZOM-01 solo RelojDeJuego escribe el reloj")]
        static string ZombisReloj()
        {
            var malos = new List<string>();
            var escritura = new Regex(@"^[^/\n]*\bTime\.timeScale\s*[*+\-/]?=(?!=)", RegexOptions.Multiline);
            foreach (var f in Directory.GetFiles("Assets/_Project/Scripts", "*.cs", SearchOption.AllDirectories))
            {
                var r = f.Replace('\\', '/');
                if (r.Contains("/Editor/") || r.EndsWith("Core/RelojDeJuego.cs") || r.EndsWith("Red/Sesion.cs")) continue;
                if (escritura.IsMatch(File.ReadAllText(r))) malos.Add(r);
            }
            return string.Join(", ", malos);
        }

        [Coherencia("COH-ZOM-02 sin autoridad no hay dano ni cambio de reloj")]
        static string ZombisAutoridad()
        {
            var salud = new GameObject("salud").AddComponent<Health>();
            salud.Initialize(Infectado.PrimerId, 100);
            float antes = Time.timeScale;
            try
            {
                Sesion.Abrir(new SesionDeCliente());
                salud.TakeDamage(40, -1);
                if (salud.Current != 100 || salud.Ejecutar(-1, false) || salud.AplicarDanoDeGuion(10)) return "un cliente resto vida";
                if (RelojDeJuego.PedirEscala(0f) || Time.timeScale != 1f) return "un cliente cambio el reloj";
                Sesion.Cerrar();
                salud.TakeDamage(40, -1);
                if (salud.Current >= 100) return "al volver a local no resta vida";
                if (Sesion.EnRed || !Sesion.TengoAutoridad) return "Cerrar no devolvio la sesion local";
                return null;
            }
            finally { Sesion.Reiniciar(); Time.timeScale = antes; }
        }

        [Coherencia("COH-ZOM-03 sesion local guarda el comando por jugador")]
        static string ZombisComando()
        {
            var s = new SesionLocal();
            if (s.TryComando(0, out _)) return "habia comando sin enviarlo";
            s.EnviarComando(0, new ComandoDeJugador { Rumbo = 90f, Disparar = true });
            s.EnviarComando(IdsDeJugador.Maximo, default);
            if (!s.TryComando(0, out var c) || c.Rumbo != 90f || !c.Disparar) return "no devolvio el comando";
            return s.TryComando(1, out _) || s.TryComando(IdsDeJugador.Maximo, out _) ? "comando de otro jugador" : null;
        }

        [Coherencia("COH-ZOM-04 40 infectados con reserva reciclada, persiguen y golpean")]
        static string ZombisPrototipo()
        {
            var proto = BuilderZombiPrototipo.Armar();
            Infectado.Vivos.Clear();
            try
            {
                Sesion.Reiniciar();
                Physics.SyncTransforms();
                proto.Preparar();
                var horda = proto.Horda;
                for (int i = 0; i < 60; i++) horda.Paso(0.1f);
                if (horda.EnUso.Count != HordaZombi.Tope || horda.Aparecer(Vector3.zero) != null) return "tope: " + horda.EnUso.Count;
                var primero = horda.EnUso[0];
                float lejos = Vector3.Distance(primero.transform.position, proto.Jugador.transform.position);
                for (int i = 0; i < 200; i++) horda.Paso(0.05f);
                float cerca = Vector3.Distance(primero.transform.position, proto.Jugador.transform.position);
                if (proto.Jugador.Salud.Current >= SupervivienteZombi.VidaMaxima) return $"nadie golpeo (distancia {lejos:0.0} -> {cerca:0.0})";
                primero.Salud.TakeDamage(1000, -1);
                horda.Objetivo = HordaZombi.Tope - 1;
                for (int i = 0; i < 40; i++) horda.Paso(0.05f);
                if (horda.Bajas != 1 || primero.gameObject.activeSelf) return "el caido no volvio a la reserva";
                horda.Objetivo = HordaZombi.Tope;
                for (int i = 0; i < 5; i++) horda.Paso(0.1f);
                return horda.Creados == HordaZombi.Tope && horda.EnUso.Count == HordaZombi.Tope ? null : "no reciclo: creados " + horda.Creados;
            }
            finally { proto.Desarmar(); Infectado.Vivos.Clear(); }
        }

        [Coherencia("COH-ZOM-05 la escena del prototipo existe y esta aparte")]
        static string ZombisEscena()
        {
            if (!File.Exists(BuilderZombiPrototipo.Ruta)) return "falta " + BuilderZombiPrototipo.Ruta;
            foreach (var e in EditorBuildSettings.scenes) if (e.path == BuilderZombiPrototipo.Ruta) return "quedo en la lista de la build";
            return null;
        }
    }
}
