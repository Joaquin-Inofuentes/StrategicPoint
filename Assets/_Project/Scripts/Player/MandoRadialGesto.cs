using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // El gesto de [Q]: abrir el radial, elegir y cerrar.
    sealed class MandoRadialGesto : MandoRadialContexto
    {
        readonly MandoRadialTropa tropa;
        readonly MandoRadialEjecucion ejecucion;
        internal MandoRadialGesto(IMandoRadial mando, EstadoDelRadial estado, MandoRadialTropa tropa, MandoRadialEjecucion ejecucion) : base(mando, estado) { this.tropa = tropa; this.ejecucion = ejecucion; }

        bool EjecutarOrdenDelMenu(int opcion) => tropa.EjecutarOrdenDelMenu(opcion);
        bool EjecutarOrdenRadial(int categoria, int sub = 0) => ejecucion.EjecutarOrdenRadial(categoria, sub);

        // Un unico lugar que decide, cada frame, cual de los dos gestos de
        // [Q] esta ocurriendo. Estan juntos a proposito: separarlos en dos
        // ifs sueltos es como se cuelan los casos en que los dos disparan
        // en el mismo frame.
        internal void ActualizarMenuDeOrdenes()
        {
            ResolverGestoDeQ(
                KeyBindings.WasTapped(KeyBindings.CiclarPosesion, SostenerParaMenu),
                KeyBindings.IsHeld(KeyBindings.CiclarPosesion, SostenerParaMenu),
                KeyBindings.IsPressed(KeyBindings.CiclarPosesion));
        }

        internal Soldier AliadoApuntado()
        {
            var yo = Brain != null ? Brain.Current : null;
            var s = ultimoResultadoDeMira.Soldier;
            return yo != null && s != null && s != yo && s.Team == yo.Team && s.Health != null && s.Health.IsAlive ? s : null;
        }

        // La decision, separada de la lectura del teclado. Los dos gestos de
        // [Q] se deciden mirando los mismos tres booleanos, asi que se
        // pueden ejercer sin un teclado: la suite corre sin ninguno
        // (Keyboard.current es null) y con la lectura pegada aca adentro la
        // rama del toque corto no tenia forma de probarse.
        internal void ResolverGestoDeQ(bool toque, bool sostenido, bool sigueApretada)
        {
            if (Rig != null && Rig.Mode == ControlMode.Rts)
            {
                if (OrdenesMenu != null && OrdenesMenu.Abierto)
                {
                    OrdenesMenu.Cerrar();
                    aimCongelado = null;
                }
                return;
            }

            if (qUsada) { if (!sigueApretada) qUsada = false; return; }
            if (sostenido && ManteniendoQSobre != null && (OrdenesMenu == null || !OrdenesMenu.Abierto))
            {
                var apuntado = AliadoApuntado();
                if (apuntado != null && ManteniendoQSobre(apuntado)) { qUsada = true; return; }
            }

            if (OrdenesMenu == null)
            {
                // Antes: si no habia interactuable, el toque de Q ciclaba de aliado como
                // fallback. Se saco a pedido: Q-toque solo debe interactuar con la mira,
                // nunca poseer a otro. CycleLivingAlly sigue viva via el radial (POSEER,
                // categoria 6, sub >= 3), asi que no queda huerfana.
                if (toque) AccionRapidaDeQ();
                return;
            }

            if (sostenido && !OrdenesMenu.Abierto) AbrirRadial();

            if (OrdenesMenu.Abierto)
            {
                int elegida = MenuDeOrdenes.LeerTecla();
                if (elegida > 0)
                {
                    int cat = OrdenesMenu.CategoriaDeTecla(elegida);
                    // PrimeraOpcionVisible lee OrdenesMenu.Abierto: hay que
                    // preguntarle ANTES de Cerrar(), o siempre contesta 0
                    // (ver el comentario del mismo bug mas abajo).
                    int primeraOpcion = cat >= 0 ? PrimeraOpcionVisible(cat) : 0;
                    OrdenesMenu.Cerrar();
                    if (OrdenesMenu.EsRadial) { if (cat >= 0) EjecutarOrdenRadial(cat, primeraOpcion); }
                    else EjecutarOrdenDelMenu(elegida);
                    aimCongelado = null;
                    return;
                }
                // Se cierra al soltar. El toque corto no puede llegar aca (para abrirse ya hubo
                // que pasar el umbral), asi que soltar despues de mantener nunca cicla de soldado.
                // Al soltar se ejecuta lo resaltado: la opcion del anillo exterior, o la primera
                // opcion de la categoria si el cursor no salio del anillo interior. Cursor en el
                // centro o en una zona vacia del anillo exterior = cancelar.
                if (!sigueApretada)
                {
                    int cat = OrdenesMenu.Seleccion, sub = OrdenesMenu.Sub;
                    bool afuera = OrdenesMenu.EnAnilloExterior;
                    // BUG REAL: PrimeraOpcionVisible mira OrdenesMenu.Abierto/Seleccion para saber
                    // que opcion esta resaltada -- si se lo llama DESPUES de Cerrar() esos dos ya
                    // estan en false/-1 y siempre devuelve 0, aunque la opcion realmente visible en
                    // esa categoria no sea la 0 (por contexto). Se resuelve ANTES de cerrar.
                    int primeraVisible = sub < 0 ? PrimeraOpcionVisible(cat) : -1;
                    OrdenesMenu.Cerrar();
                    bool intento = OrdenesMenu.EsRadial && cat >= 0 && (sub >= 0 || !afuera);
                    if (intento)
                    {
                        if (sub >= 0) EjecutarOrdenRadial(cat, sub);
                        else EjecutarOrdenRadial(cat, primeraVisible);
                    }
                    else if (Time.unscaledTime - radialAbiertoDesde + SostenerParaMenu < ToqueMaximoParaSeguir) AccionRapidaDeQ();   // soltar sin elegir en menos de 1 s = TODOS ME SIGUEN
                    else SP.Mensajeria.Suena.Ui(SfxKind.RadialCancel, 0.5f, 0.8f);   // soltar sin elegir despues de 1 s = cancelar (se oye)
                    aimCongelado = null;
                }
                return;
            }

            // Ver comentario arriba: se saco el fallback a CycleLivingAlly en el tap de Q.
            if (toque) AccionRapidaDeQ();
        }

        internal void AbrirRadial()
        {
            string Clase(int i) => Squad != null && i < Squad.Count && Squad[i] != null ? Squad[i].ClassNameTitulo : null;
            bool Muerto(int i) => Squad != null && i < Squad.Count && Squad[i] != null && Squad[i].Health != null && !Squad[i].Health.IsAlive;
            OrdenesMenu.PonerSoldados(Clase(0), Clase(1), Clase(2), Muerto(0), Muerto(1), Muerto(2));
            aimCongelado = ultimoResultadoDeMira;
            radialAbiertoDesde = Time.unscaledTime;
            OrdenesMenu.Abrir(ConstruirContextoRadial(aimCongelado.Value));
        }
    }
}
