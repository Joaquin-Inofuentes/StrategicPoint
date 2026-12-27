using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Core;
using SP.Presentation;

namespace SP.Grabacion
{
    // Entra al modo pedido y lo juega con los pilotos que cada modulo ya tiene (bots, "Automatico", IA contra IA). Donde el modulo no
    // trae uno (campana) juega PilotoDeCampana. No cambia reglas del juego; todo lo que fuerza queda escrito en el log.
    public sealed partial class Piloto : MonoBehaviour
    {
        Grabador g;

        public void Iniciar(Grabador grabador)
        {
            g = grabador;
            StartCoroutine(Correr());
        }

        public static string EscenaDe(string modo)
        {
            switch (modo)
            {
                case "tutorial": return "SC_Tutorial";
                case "n1": return "SC_Gameplay";
                case "n2": return "SC_Operacion";
                case "n3": case "n4": case "n5": return "SC_Nivel" + modo.Substring(1);
                case "dominio": return "SC_Dominio";
                case "bruma": return "SC_DominioBruma";
                case "bandera_rio": return "SC_Bandera_Rio";
                case "bandera_cantera": return "SC_Bandera_Cantera";
                case "olas_estacion": return "SC_ZombiOlas_Estacion";
                case "olas_playa": return "SC_ZombiOlas_Playa";
                case "olas_represa": return "SC_ZombiOlas_Represa";
                case "moba": return "SC_Moba";
                case "rts": return "SC_RTS";
                case "moto": return "Secuencia_Moto";
                case "lancha": return "Secuencia_Lancha";
                case "artillero": return "Secuencia_Artillero";
                case "vias": return "Amb_Vias";
                case "temporal": return "Amb_Temporal";
                case "desfile": return "SC_Zombi_Desfile";
                case "historia": case "menu": return "SC_MainMenu";
                default: return modo.StartsWith("zombi") ? "SC_Zombi_N" + modo.Substring(5) : null;
            }
        }

        IEnumerator Correr()
        {
            // El grabador arranca en el menu principal: se muestra un momento y se entra por el mismo cargador que usa el menu.
            yield return Esperar(3f);
            // "-bot bandera" es lo que mira BanderaDirector para jugar solo; el mapa va aparte.
            string modo = g.Modo == "bandera" ? "bandera_" + (Grabador.Valor(Environment.GetCommandLineArgs(), "-mapa") ?? "rio") : g.Modo;
            string escena = EscenaDe(modo);
            if (escena == null || !Application.CanStreamedLevelBeLoaded(escena)) { g.Terminar(false, "no existe el modo o la escena: " + modo, 1f); yield break; }
            if (escena != SceneManager.GetActiveScene().name) SceneLoader.Cargar(escena);
            float limite = Reloj + 60f;
            while (SceneManager.GetActiveScene().name != escena && Reloj < limite) yield return null;
            if (SceneManager.GetActiveScene().name != escena) { g.Terminar(false, "la escena no cargo: " + escena, 1f); yield break; }
            yield return null; yield return null;   // Awake y Start de la escena
            if (g.Velocidad != 1f) RelojDeJuego.PedirEscala(g.Velocidad);

            IEnumerator juego =
                modo == "tutorial" ? Tutorial() :
                modo == "n1" || modo == "n2" || modo == "n3" || modo == "n4" || modo == "n5" ? Campana(modo) :
                modo == "dominio" || modo == "bruma" ? Dominio() :
                modo.StartsWith("bandera") ? Bandera() :
                modo.StartsWith("zombi") ? Zombi() :
                modo.StartsWith("olas") ? Olas() :
                modo == "moba" ? Moba() :
                modo == "rts" ? Rts() :
                modo == "moto" || modo == "lancha" || modo == "artillero" ? Secuencia() :
                modo == "vias" || modo == "temporal" ? Ambiente() :
                modo == "desfile" ? Desfile() :
                modo == "historia" ? Historia() : Menu();
            yield return juego;
        }

        // Las esperas van en tiempo de video (cuadros grabados): con la captura cuadro a cuadro el reloj real corre a otro ritmo.
        float Reloj => g.Segundos;

        IEnumerator Esperar(float segundos)
        {
            for (float hasta = Reloj + segundos; Reloj < hasta; ) yield return null;
        }

        IEnumerator Aparecer<T>(Action<T> listo) where T : UnityEngine.Object
        {
            T x = null;
            float limite = Reloj + 30f;
            while (x == null && Reloj < limite) { x = FindAnyObjectByType<T>(); if (x == null) yield return null; }
            if (x == null) g.Terminar(false, "no aparecio " + typeof(T).Name, 1f);
            else listo(x);
        }

        IEnumerator Menu()
        {
            yield return Esperar(6f);
            g.Terminar(true, "menu principal", 1f);
        }
    }
}
