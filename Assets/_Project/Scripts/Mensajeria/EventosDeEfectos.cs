using System;
using UnityEngine;
using SP.Core;
using SP.Presentation;
using SP.Vfx;

// Catalogo del canal de EFECTOS: los unicos eventos con los que el juego pide un efecto visual, y la fachada que los publica.
// Lo escucha un solo suscriptor (SP.Efectos.SuscriptorDeEfectos). Todo son structs: publicar no pide memoria.
// Los efectos que devuelven un objeto que el que llama sigue usando (aros de seleccion, marcadores de plan) van directos.
namespace SP.Mensajeria
{
    public readonly struct SpritePedido
    {
        public readonly string Sprite; public readonly Vector3 Posicion, Velocidad; public readonly Color Color;
        public readonly float Tam0, Tam1, Duracion, Giro, Freno; public readonly int Orden;
        public SpritePedido(string sprite, Vector3 posicion, Color color, float tam0, float tam1, float duracion, float giro, Vector3 velocidad, float freno, int orden)
        { Sprite = sprite; Posicion = posicion; Color = color; Tam0 = tam0; Tam1 = tam1; Duracion = duracion; Giro = giro; Velocidad = velocidad; Freno = freno; Orden = orden; }
    }

    public readonly struct ExplosionDeSprites
    {
        public readonly Vector3 Posicion; public readonly float Radio;
        public ExplosionDeSprites(Vector3 posicion, float radio) { Posicion = posicion; Radio = radio; }
    }

    public readonly struct ImpactoPedido
    {
        public readonly Vector3 Posicion; public readonly Color Color; public readonly float Pico, Duracion;
        public ImpactoPedido(Vector3 posicion, Color color, float pico, float duracion) { Posicion = posicion; Color = color; Pico = pico; Duracion = duracion; }
    }

    // Chispazo contra blindaje, o (DeMetralla) el impacto de la metralleta enemiga.
    public readonly struct ChispazoPedido
    {
        public readonly Vector3 Posicion, Normal; public readonly bool DeMetralla;
        public ChispazoPedido(Vector3 posicion, Vector3 normal, bool deMetralla) { Posicion = posicion; Normal = normal; DeMetralla = deMetralla; }
    }

    public readonly struct ExplosionPedida
    {
        public readonly Vector3 Posicion; public readonly float Radio; public readonly bool ConCrater, ConEstilo; public readonly EstiloDeExplosion Estilo;
        public ExplosionPedida(Vector3 posicion, float radio, bool conCrater, in EstiloDeExplosion estilo, bool conEstilo)
        { Posicion = posicion; Radio = radio; ConCrater = conCrater; Estilo = estilo; ConEstilo = conEstilo; }
    }

    public readonly struct FogonazoPedido
    {
        public readonly Vector3 Posicion, Direccion; public readonly float Tamano; public readonly Color? Tinte;
        public FogonazoPedido(Vector3 posicion, Vector3 direccion, float tamano, Color? tinte) { Posicion = posicion; Direccion = direccion; Tamano = tamano; Tinte = tinte; }
    }

    // Anillo en el piso. Simple: solo centro y radio. De color: con duracion, demora y radio inicial.
    public readonly struct AnilloPedido
    {
        public readonly Vector3 Centro; public readonly Color Color; public readonly float Radio, Duracion, Demora, RadioInicial; public readonly bool DeColor;
        public AnilloPedido(Vector3 centro, float radio) { Centro = centro; Radio = radio; Color = default; Duracion = 0f; Demora = 0f; RadioInicial = 0f; DeColor = false; }
        public AnilloPedido(Vector3 centro, Color color, float radio, float duracion, float demora, float radioInicial)
        { Centro = centro; Color = color; Radio = radio; Duracion = duracion; Demora = demora; RadioInicial = radioInicial; DeColor = true; }
    }

    // Marcador de orden. EnCola: con numero dentro del plan.
    public readonly struct MarcaDeOrden
    {
        public readonly Vector3 Posicion; public readonly Color Color; public readonly int Indice; public readonly float Duracion; public readonly bool EnCola;
        public MarcaDeOrden(Vector3 posicion, Color color, int indice, float duracion, bool enCola)
        { Posicion = posicion; Color = color; Indice = indice; Duracion = duracion; EnCola = enCola; }
    }

    public readonly struct BrilloPedido
    {
        public readonly Vector3 Posicion; public readonly Color Color; public readonly float Duracion, Radio, Subida; public readonly int Cantidad;
        public BrilloPedido(Vector3 posicion, Color color, float duracion, float radio, int cantidad, float subida)
        { Posicion = posicion; Color = color; Duracion = duracion; Radio = radio; Cantidad = cantidad; Subida = subida; }
    }

    public readonly struct ImpactoEnSuperficie
    {
        public readonly SuperficieVfx Superficie; public readonly Vector3 Punto, Normal; public readonly float Escala;
        public ImpactoEnSuperficie(SuperficieVfx superficie, Vector3 punto, Vector3 normal, float escala) { Superficie = superficie; Punto = punto; Normal = normal; Escala = escala; }
    }

    // Lo que solo pide un punto y una escala.
    public readonly struct EfectoEnPunto
    {
        public readonly Vector3 Punto; public readonly float Escala; public readonly bool EsCaida;   // si no, explosion
        public EfectoEnPunto(Vector3 punto, float escala, bool esCaida) { Punto = punto; Escala = escala; EsCaida = esCaida; }
    }

    public enum FormaDeAviso { Circular, Cono, Linea }

    // A = radio (circulo y cono) o largo (linea). B = angulo (cono) o ancho (linea).
    public readonly struct AvisoDeZona
    {
        public readonly FormaDeAviso Forma; public readonly Vector3 Origen, Direccion; public readonly float A, B, Segundos; public readonly Color? Color;
        public AvisoDeZona(FormaDeAviso forma, Vector3 origen, Vector3 direccion, float a, float b, float segundos, Color? color)
        { Forma = forma; Origen = origen; Direccion = direccion; A = a; B = b; Segundos = segundos; Color = color; }
    }

    public readonly struct RayoPedido
    {
        public readonly Vector3 A, B; public readonly Color? Color; public readonly float Ancho, Segundos;
        public RayoPedido(Vector3 a, Vector3 b, Color? color, float ancho, float segundos) { A = a; B = b; Color = color; Ancho = ancho; Segundos = segundos; }
    }

    public readonly struct TextoFlotante
    {
        public readonly Vector3 Punto; public readonly string Texto; public readonly Color Color; public readonly float Tamano, Segundos;
        public TextoFlotante(Vector3 punto, string texto, Color color, float tamano, float segundos) { Punto = punto; Texto = texto; Color = color; Tamano = tamano; Segundos = segundos; }
    }

    // Fachada: mismas firmas que las llamadas de antes, para que quien pide un efecto no arme el struct a mano.
    public static class Dibuja
    {
        // Los pone el suscriptor. Conectar se usa solo si el bus se vacio (ClearAll): se vuelve a enganchar y se reintenta.
        public static Action Conectar;
        static bool atendido;
        public static void Atendido() => atendido = true;
        // Si el ultimo pedido llego al suscriptor (lo mira la prueba del canal).
        public static bool FueAtendido => atendido;

        static void Pedir<T>(in T pedido) where T : struct
        {
            atendido = false;
            EventBus.Instance.Publish(pedido);
            if (!atendido && Conectar != null) { Conectar(); EventBus.Instance.Publish(pedido); }
        }

        // Antes SpriteFx.
        public static class Sprites
        {
            public static void Lanzar(string sprite, Vector3 pos, Color color, float tam0, float tam1, float dur, float giroGradosPorS = 0f, Vector3 velocidad = default, float freno = 0f, int orden = 0)
                => Pedir(new SpritePedido(sprite, pos, color, tam0, tam1, dur, giroGradosPorS, velocidad, freno, orden));
            public static void Explosion(Vector3 pos, float radio) => Pedir(new ExplosionDeSprites(pos, radio));
        }

        // Antes ImpactFx.
        public static class Choque
        {
            public static void Spawn(Vector3 position, Color color, float peakScale = 0.55f, float duration = 0.35f) => Pedir(new ImpactoPedido(position, color, peakScale, duration));
            public static void SpawnImpactoDeMetralla(Vector3 position, Vector3 surfaceNormal) => Pedir(new ChispazoPedido(position, surfaceNormal, true));
            public static void SpawnArmorSparks(Vector3 position, Vector3 surfaceNormal) => Pedir(new ChispazoPedido(position, surfaceNormal, false));
            public static void SpawnExplosion(Vector3 position, float radius) => SpawnExplosion(position, radius, true);
            public static void SpawnExplosion(Vector3 position, float radius, bool conCrater) => Pedir(new ExplosionPedida(position, radius, conCrater, default, false));
            public static void SpawnExplosion(Vector3 position, float radius, bool conCrater, in EstiloDeExplosion estilo)
                => Pedir(new ExplosionPedida(position, radius, conCrater, estilo, true));
            public static void SpawnMuzzleBlast(Vector3 pos, Vector3 dir, float size, Color? tinte = null) => Pedir(new FogonazoPedido(pos, dir, size, tinte));
            public static void SpawnShockwaveRing(Vector3 center, float radius) => Pedir(new AnilloPedido(center, radius));
            public static void SpawnShockwaveRing(Vector3 center, Color color, float radioFinal, float duracion, float demora = 0f, float radioInicial = 0.4f)
                => Pedir(new AnilloPedido(center, color, radioFinal, duracion, demora, radioInicial));
        }

        // Antes OrderMarkerFx.
        public static class Marca
        {
            public static void Spawn(Vector3 position, Color color, int orderIndex, float duration = 0.6f) => Pedir(new MarcaDeOrden(position, color, orderIndex, duration, true));
            public static void Spawn(Vector3 position, Color color, float duration = 0.6f) => Pedir(new MarcaDeOrden(position, color, 0, duration, false));
        }

        // Antes SparkleBurstFx.
        public static class Brillo
        {
            public static void Spawn(Vector3 position, Color color, float duration = 0.8f, float radius = 2.5f, int count = 26, float upBias = 2.5f)
                => Pedir(new BrilloPedido(position, color, duration, radius, count, upBias));
        }

        // Antes SP.Vfx.Vfx.
        public static class Zona
        {
            public static void Impacto(SuperficieVfx superficie, Vector3 punto, Vector3 normal, float escala = 1f) => Pedir(new ImpactoEnSuperficie(superficie, punto, normal, escala));
            public static void Explosion(Vector3 punto, float escala = 1f) => Pedir(new EfectoEnPunto(punto, escala, false));
            public static void Caida(Vector3 pies, float escala = 1f) => Pedir(new EfectoEnPunto(pies, escala, true));
            public static void AvisoCircular(Vector3 centro, float radio, float segundos, Color? color = null)
                => Pedir(new AvisoDeZona(FormaDeAviso.Circular, centro, default, radio, 0f, segundos, color));
            public static void AvisoCono(Vector3 origen, Vector3 direccion, float radio, float angulo, float segundos, Color? color = null)
                => Pedir(new AvisoDeZona(FormaDeAviso.Cono, origen, direccion, radio, angulo, segundos, color));
            public static void AvisoLinea(Vector3 origen, Vector3 direccion, float largo, float ancho, float segundos, Color? color = null)
                => Pedir(new AvisoDeZona(FormaDeAviso.Linea, origen, direccion, largo, ancho, segundos, color));
            public static void Rayo(Vector3 a, Vector3 b, Color? color = null, float ancho = 0.12f, float segundos = 0.35f) => Pedir(new RayoPedido(a, b, color, ancho, segundos));
            public static void Texto(Vector3 punto, string texto, Color color, float tamano = 1f, float segundos = 1.2f) => Pedir(new TextoFlotante(punto, texto, color, tamano, segundos));
        }
    }
}
