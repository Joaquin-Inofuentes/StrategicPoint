using System;
using UnityEngine;
using SP.Mensajeria;
using SP.Core;
using SP.Presentation;

namespace SP.Efectos
{
    // El unico que escucha el canal de efectos: traduce cada evento a la llamada de siempre, sin cambiar nada de lo que se ve.
    public static class SuscriptorDeEfectos
    {
        static readonly IDisposable[] bajas = new IDisposable[14];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        static void Iniciar()
        {
            Dibuja.Conectar = Conectar;
            Conectar();
        }

        // Idempotente: primero suelta lo suyo, asi nunca queda enganchado dos veces (cada efecto saldria doble).
        static void Conectar()
        {
            for (int i = 0; i < bajas.Length; i++) bajas[i]?.Dispose();
            var bus = EventBus.Instance;
            bajas[0] = bus.Subscribe<SpritePedido>(Sprite);
            bajas[1] = bus.Subscribe<ExplosionDeSprites>(ExplosionPlana);
            bajas[2] = bus.Subscribe<ImpactoPedido>(Choque);
            bajas[3] = bus.Subscribe<ChispazoPedido>(Chispazo);
            bajas[4] = bus.Subscribe<ExplosionPedida>(Explosion);
            bajas[5] = bus.Subscribe<FogonazoPedido>(Fogonazo);
            bajas[6] = bus.Subscribe<AnilloPedido>(Anillo);
            bajas[7] = bus.Subscribe<MarcaDeOrden>(Marca);
            bajas[8] = bus.Subscribe<BrilloPedido>(Brillo);
            bajas[9] = bus.Subscribe<ImpactoEnSuperficie>(Superficie);
            bajas[10] = bus.Subscribe<EfectoEnPunto>(EnPunto);
            bajas[11] = bus.Subscribe<AvisoDeZona>(Aviso);
            bajas[12] = bus.Subscribe<RayoPedido>(Rayo);
            bajas[13] = bus.Subscribe<TextoFlotante>(Texto);
        }

        static void Sprite(SpritePedido e)
        {
            Dibuja.Atendido();
            SpriteFx.Lanzar(e.Sprite, e.Posicion, e.Color, e.Tam0, e.Tam1, e.Duracion, e.Giro, e.Velocidad, e.Freno, e.Orden);
        }

        static void ExplosionPlana(ExplosionDeSprites e) { Dibuja.Atendido(); SpriteFx.Explosion(e.Posicion, e.Radio); }
        static void Choque(ImpactoPedido e) { Dibuja.Atendido(); ImpactFx.Spawn(e.Posicion, e.Color, e.Pico, e.Duracion); }

        static void Chispazo(ChispazoPedido e)
        {
            Dibuja.Atendido();
            if (e.DeMetralla) ImpactFx.SpawnImpactoDeMetralla(e.Posicion, e.Normal);
            else ImpactFx.SpawnArmorSparks(e.Posicion, e.Normal);
        }

        static void Explosion(ExplosionPedida e)
        {
            Dibuja.Atendido();
            if (e.ConEstilo) ImpactFx.SpawnExplosion(e.Posicion, e.Radio, e.ConCrater, e.Estilo);
            else ImpactFx.SpawnExplosion(e.Posicion, e.Radio, e.ConCrater);
        }

        static void Fogonazo(FogonazoPedido e) { Dibuja.Atendido(); ImpactFx.SpawnMuzzleBlast(e.Posicion, e.Direccion, e.Tamano, e.Tinte); }

        static void Anillo(AnilloPedido e)
        {
            Dibuja.Atendido();
            if (e.DeColor) ImpactFx.SpawnShockwaveRing(e.Centro, e.Color, e.Radio, e.Duracion, e.Demora, e.RadioInicial);
            else ImpactFx.SpawnShockwaveRing(e.Centro, e.Radio);
        }

        static void Marca(MarcaDeOrden e)
        {
            Dibuja.Atendido();
            if (e.EnCola) OrderMarkerFx.Spawn(e.Posicion, e.Color, e.Indice, e.Duracion);
            else OrderMarkerFx.Spawn(e.Posicion, e.Color, e.Duracion);
        }

        static void Brillo(BrilloPedido e) { Dibuja.Atendido(); SparkleBurstFx.Spawn(e.Posicion, e.Color, e.Duracion, e.Radio, e.Cantidad, e.Subida); }
        static void Superficie(ImpactoEnSuperficie e) { Dibuja.Atendido(); SP.Vfx.Vfx.Impacto(e.Superficie, e.Punto, e.Normal, e.Escala); }

        static void EnPunto(EfectoEnPunto e)
        {
            Dibuja.Atendido();
            if (e.EsCaida) SP.Vfx.Vfx.Caida(e.Punto, e.Escala);
            else SP.Vfx.Vfx.Explosion(e.Punto, e.Escala);
        }

        static void Aviso(AvisoDeZona e)
        {
            Dibuja.Atendido();
            switch (e.Forma)
            {
                case FormaDeAviso.Circular: SP.Vfx.Vfx.AvisoCircular(e.Origen, e.A, e.Segundos, e.Color); break;
                case FormaDeAviso.Cono: SP.Vfx.Vfx.AvisoCono(e.Origen, e.Direccion, e.A, e.B, e.Segundos, e.Color); break;
                case FormaDeAviso.Linea: SP.Vfx.Vfx.AvisoLinea(e.Origen, e.Direccion, e.A, e.B, e.Segundos, e.Color); break;
            }
        }

        static void Rayo(RayoPedido e) { Dibuja.Atendido(); SP.Vfx.Vfx.Rayo(e.A, e.B, e.Color, e.Ancho, e.Segundos); }
        static void Texto(TextoFlotante e) { Dibuja.Atendido(); SP.Vfx.Vfx.Texto(e.Punto, e.Texto, e.Color, e.Tamano, e.Segundos); }
    }
}
