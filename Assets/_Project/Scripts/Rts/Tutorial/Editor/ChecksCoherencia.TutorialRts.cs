using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Rts;
using SP.UI.Modos;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("RTS-TUTO-01 el modelo pide seleccionar, mover a la marca y destruir; se puede saltear")]
        static List<string> RtsTutoModelo()
        {
            var f = new List<string>();
            var m = new ModeloDeTutorialRts(10f, 10f);
            var vistos = new List<PasoDeTutorialRts>();
            m.Avanzo += vistos.Add;
            m.Orden(10f, 10f, false); m.Seleccion(0);
            if (m.Paso != PasoDeTutorialRts.Seleccionar) f.Add("avanza sin seleccionar");
            m.Seleccion(4);
            m.Orden(40f, 10f, false); m.Orden(10f, 10f, true);
            if (m.Paso != PasoDeTutorialRts.Mover) f.Add("mover se cumple lejos de la marca o atacando");
            m.Orden(12f, 9f, false);
            if (m.Paso != PasoDeTutorialRts.Atacar) f.Add("mover a la marca no avanza");
            m.Destruido();
            if (m.Paso != PasoDeTutorialRts.Listo || m.Salteado) f.Add("destruir no termina");
            if (vistos.Count != 3) f.Add("avisos de avance: " + vistos.Count);

            var temprano = new ModeloDeTutorialRts(0f, 0f);
            temprano.Destruido(); temprano.Seleccion(1); temprano.Orden(0f, 0f, false);
            if (temprano.Paso != PasoDeTutorialRts.Listo) f.Add("si el objetivo cae antes de tiempo, queda trabado");

            var salteado = new ModeloDeTutorialRts(0f, 0f);
            salteado.Saltar();
            if (salteado.Paso != PasoDeTutorialRts.Listo || !salteado.Salteado) f.Add("saltar no termina");
            return f;
        }

        [Coherencia("RTS-TUTO-02 TUTORIAL primero en la lista del RTS, textos cortos para raton y tactil, campo libre")]
        static List<string> RtsTutoMenu()
        {
            var f = new List<string>();
            var rts = CatalogoDeModos.PorId("rts");
            bool pedido = TutorialDeRts.Pedido;
            int mapa = RtsAjustes.Mapa;
            try
            {
                var primero = rts.Mapas[0];
                if (primero.Id != TutorialDeRts.IdDeMapa || primero.Nombre != TutorialDeRts.Nombre || primero.Escena != RtsDirector.Escena) f.Add("TUTORIAL no es el primer mapa del RTS");
                if (rts.Mapas.Length != RtsMapa.Nombres.Length + 1) f.Add("faltan mapas en la lista");
                primero.Preparar();
                if (!TutorialDeRts.Pedido || RtsAjustes.Mapa != 0) f.Add("TUTORIAL no deja pedido el tutorial");
                rts.Mapas[1].Preparar();
                if (TutorialDeRts.Pedido) f.Add("un mapa comun hereda el tutorial");
            }
            finally { TutorialDeRts.Pedido = pedido; RtsAjustes.Mapa = mapa; }

            foreach (PasoDeTutorialRts paso in Enum.GetValues(typeof(PasoDeTutorialRts)))
                foreach (bool tactil in new[] { false, true })
                {
                    string t = TextosDeTutorialRts.LeyendaDePaso(paso, tactil);
                    if (string.IsNullOrEmpty(t) || t.Split(' ').Length > 4) f.Add($"{paso} ({(tactil ? "tactil" : "raton")}): texto vacio o de mas de 4 palabras");
                    if (paso != PasoDeTutorialRts.Listo && tactil && t.Contains("CLIC")) f.Add(paso + ": el texto tactil habla de clic");
                }

            var m = RtsMapa.Crear(0);
            var puntos = new[] { ControladorDeTutorialRts.Partida, ControladorDeTutorialRts.Marca, ControladorDeTutorialRts.Objetivo };
            foreach (var p in puntos) if (m.Bloqueado(p.x, p.z, 2f) || !m.Conectados(puntos[0], p)) f.Add("punto del tutorial tapado: " + p);
            float libre = RtsCatalogo.De(TipoDeUnidad.Fusilero).Alcance + RtsCatalogo.De(TipoDeEdificio.Deposito).Lado * 0.5f;
            if (Vector3.Distance(ControladorDeTutorialRts.Marca, ControladorDeTutorialRts.Objetivo) <= libre + 2f) f.Add("desde la marca ya se le dispara al objetivo");
            return f;
        }
    }
}
