using System;
using UnityEngine;
using SP.Combat;
using SP.Core;
using SP.Mensajeria;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.Rts
{
    // Arma el campo del tutorial sobre la partida ya creada, escucha el bus y le pasa todo al modelo.
    // No toca RtsDirector: su archivo entra en la huella de la tabla de IA contra IA.
    public sealed class ControladorDeTutorialRts : MonoBehaviour
    {
        public const int Soldados = 4, VidaDelObjetivo = 150;
        // Sobre VALLE PARTIDO, en campo abierto al lado de la base azul (mas cerca, nacen adentro). El objetivo queda fuera del alcance desde la marca: no cae solo.
        public static readonly Vector3 Partida = new Vector3(-37f, 0f, -44f), Marca = new Vector3(-30f, 0f, -44f), Objetivo = new Vector3(-12f, 0f, -44f);

        public ModeloDeTutorialRts Modelo { get; private set; }
        RtsControles c;
        VistaDeTutorialRts vista;
        RtsEdificio objetivo;
        IDisposable subSeleccion, subOrden;
        bool tactil;

        public static ControladorDeTutorialRts Iniciar(RtsControles c)
        {
            var t = c.gameObject.AddComponent<ControladorDeTutorialRts>();
            t.Armar(c);
            return t;
        }

        void Armar(RtsControles controles)
        {
            c = controles;
            var d = c.Director;
            PrepararCampo(d);
            Modelo = new ModeloDeTutorialRts(Marca.x, Marca.z);
            Modelo.Avanzo += AlAvanzar;
            vista = new VistaDeTutorialRts(c.transform, Modelo.Saltar, Jugar, () => c.Hud.Recargar("SC_MainMenu"));
            subSeleccion = EventBus.Instance.Subscribe<SeleccionEnRts>(e => Modelo.Seleccion(e.Unidades));
            subOrden = EventBus.Instance.Subscribe<OrdenEnRts>(AlOrdenar);
            tactil = SP.Tutorial.TextosTactiles.Activo;
            // Aca no se junta ni se construye: esos dos paneles solo distraen.
            foreach (var panel in new[] { "Recursos", "Seleccion" }) c.Hud.Lienzo.transform.Find(panel).gameObject.SetActive(false);
            Pintar();
        }

        // Sin rival que juegue ni obreros: solo unos soldados y un edificio debil del otro bando. Los centros quedan (sin ellos termina).
        void PrepararCampo(RtsDirector d)
        {
            d.Comandantes.Clear();
            d.TropaAutomatica = false;
            for (int i = d.Unidades.Count - 1; i >= 0; i--)
            {
                var u = d.Unidades[i];
                if (u.Soldado != null) SP.Tropa.FabricaDeSoldados.Retirar(u.Soldado);
                d.Unidades.RemoveAt(i);
            }
            for (int i = 0; i < Soldados; i++)
                d.CrearUnidad(d.Vista, TipoDeUnidad.Fusilero, Partida + new Vector3(i % 2 * 2f, 0f, i / 2 * 2.5f - 1.25f));
            objetivo = d.CrearEdificio(RtsDirector.Rival(d.Vista), TipoDeEdificio.Deposito, Objetivo, true);
            objetivo.Salud.RestaurarVida(VidaDelObjetivo);
            objetivo.VidaVista = objetivo.Salud.Current;
            d.RevelarTodo = true;   // el enemigo se tiene que ver desde el arranque
            d.ActualizarNiebla();
        }

        void AlOrdenar(OrdenEnRts e)
        {
            if (Modelo.Paso == PasoDeTutorialRts.Listo) return;
            Suena.Voz(SfxKind.OrderBark, 0.4f, 0.85f);   // la voz de siempre al mandar mover o atacar
            Modelo.Orden(e.Punto.x, e.Punto.z, e.Ataque);
        }

        void AlAvanzar(PasoDeTutorialRts paso)
        {
            if (paso != PasoDeTutorialRts.Listo) Suena.Ui(SfxKind.TutStep, 0.8f);
            else if (!Modelo.Salteado)
            {
                Suena.Ui(SfxKind.TutVictory, 0.9f, 0.3f);
                Dibuja.Brillo.Spawn(Objetivo + Vector3.up, new Color(1f, 0.85f, 0.3f), 1.2f, 4f, 40);
            }
            Pintar();
        }

        // Cartel, marca y camara del paso. La camara se centra para que en una pantalla angosta se vea lo que hay que tocar.
        void Pintar()
        {
            var paso = Modelo.Paso;
            vista.Mostrar(paso, tactil);
            if (paso == PasoDeTutorialRts.Mover) vista.Marcar(Marca, false);
            else if (paso == PasoDeTutorialRts.Atacar && objetivo.Viva) vista.Marcar(Objetivo, true);
            else vista.Desmarcar();
            if (paso == PasoDeTutorialRts.Listo) return;
            c.Foco = paso == PasoDeTutorialRts.Seleccionar ? Partida + new Vector3(1f, 0f, 1f)
                : paso == PasoDeTutorialRts.Mover ? (Partida + Marca) * 0.5f : (Marca + Objetivo) * 0.5f;
            c.Encuadrar();
        }

        // Otro mapa de la misma lista: entra a la partida normal, con su record y sin la marca de tutorial.
        void Jugar()
        {
            var rts = CatalogoDeModos.PorId("rts");
            c.Pausar(false);
            CatalogoDeModos.Entrar(rts, rts.Mapas[1]);
        }

        void Update()
        {
            if (vista == null) return;
            if (!objetivo.Viva && Modelo.Paso != PasoDeTutorialRts.Listo) Modelo.Destruido();
            vista.Animar(!c.Pausado && !c.Arbol);
        }

        void OnDestroy()
        {
            subSeleccion?.Dispose();
            subOrden?.Dispose();
        }
    }
}
