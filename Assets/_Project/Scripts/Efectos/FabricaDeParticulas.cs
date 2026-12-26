using System;
using System.Collections.Generic;
using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    public enum FormaDeEmision { Punto, Cono, Esfera, Hemisferio, Caja, Circulo }

    // Descripcion de un ParticleSystem armado por codigo (D4: sin compute ni assets).
    public sealed class RecetaDeParticulas
    {
        public string Nombre = "Particulas";
        public int Maximo = 64;
        public float Duracion = 1f;
        public bool Bucle;
        public float PorSegundo;                 // emision continua
        public int Rafaga;                       // particulas al arrancar
        public float VidaMin = 0.5f, VidaMax = 1f;
        public float VelocidadMin, VelocidadMax = 1f;
        public float TamanoMin = 0.2f, TamanoMax = 0.4f;
        public float CrecimientoFinal = 1f;      // tamano al morir respecto del inicial
        public float Gravedad;
        public Color Color = Color.white;
        public float AlfaFinal;
        public FormaDeEmision Forma = FormaDeEmision.Punto;
        public float Radio = 0.1f, Angulo = 25f;
        public Vector3 Caja = Vector3.one;
        public bool EnMundo = true;
        public bool Aditivo;
        public bool Estirada;                    // trazos (chispas, metralla)
        public Texture2D Textura;
    }

    // Unica fabrica de ParticleSystem de SP.Efectos: materiales compartidos por clave (R5).
    public static class FabricaDeParticulas
    {
        static readonly Dictionary<(bool, Texture2D, int), Material> materiales = new Dictionary<(bool, Texture2D, int), Material>();

        // Material transparente (o aditivo) compartido; el color lo pone la particula o un MaterialPropertyBlock.
        public static Material Material(bool aditivo = false, Texture2D textura = null, int cola = (int)RenderQueue.Transparent)
        {
            var clave = (aditivo, textura, cola);
            if (materiales.TryGetValue(clave, out var hecho) && hecho != null) return hecho;
            var m = ParticleMaterialFactory.CreateTransparent(Color.white, textura);
            m.name = "SP_Campo_" + (aditivo ? "Aditivo" : "Alfa");
            if (aditivo)
            {
                m.SetInt("_DstBlend", (int)BlendMode.One);
                if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 2f);
            }
            m.renderQueue = cola;
            materiales[clave] = m;
            return m;
        }

        public static ParticleSystem Crear(Transform padre, RecetaDeParticulas r)
        {
            var go = new GameObject("SP_" + r.Nombre);
            go.transform.SetParent(padre, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.duration = Mathf.Max(0.05f, r.Duracion);
            main.loop = r.Bucle;
            main.maxParticles = Mathf.Max(1, r.Maximo);
            main.startLifetime = new ParticleSystem.MinMaxCurve(r.VidaMin, r.VidaMax);
            main.startSpeed = new ParticleSystem.MinMaxCurve(r.VelocidadMin, r.VelocidadMax);
            main.startSize = new ParticleSystem.MinMaxCurve(r.TamanoMin, r.TamanoMax);
            main.startColor = r.Color;
            main.gravityModifier = r.Gravedad;
            main.simulationSpace = r.EnMundo ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;

            var emision = ps.emission;
            emision.rateOverTime = r.PorSegundo;
            if (r.Rafaga > 0) emision.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Min(r.Rafaga, short.MaxValue)) });

            var forma = ps.shape;
            forma.enabled = r.Forma != FormaDeEmision.Punto;
            if (forma.enabled)
            {
                forma.shapeType = r.Forma == FormaDeEmision.Cono ? ParticleSystemShapeType.Cone
                    : r.Forma == FormaDeEmision.Esfera ? ParticleSystemShapeType.Sphere
                    : r.Forma == FormaDeEmision.Hemisferio ? ParticleSystemShapeType.Hemisphere
                    : r.Forma == FormaDeEmision.Caja ? ParticleSystemShapeType.Box
                    : ParticleSystemShapeType.Circle;
                forma.radius = r.Radio;
                forma.angle = r.Angulo;
                if (r.Forma == FormaDeEmision.Caja) forma.scale = r.Caja;
            }

            var color = ps.colorOverLifetime;
            color.enabled = true;
            var degradado = new Gradient();
            degradado.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(r.AlfaFinal, 1f) });
            color.color = degradado;

            if (!Mathf.Approximately(r.CrecimientoFinal, 1f))
            {
                var tamano = ps.sizeOverLifetime;
                tamano.enabled = true;
                float tope = Mathf.Max(1f, r.CrecimientoFinal);
                tamano.size = new ParticleSystem.MinMaxCurve(tope, AnimationCurve.Linear(0f, 1f / tope, 1f, r.CrecimientoFinal / tope));
            }

            var render = go.GetComponent<ParticleSystemRenderer>();
            render.sharedMaterial = Material(r.Aditivo, r.Textura);
            render.shadowCastingMode = ShadowCastingMode.Off;
            render.receiveShadows = false;
            render.maxParticleSize = 0.25f;   // ninguna nube ni gota tapa mas de un cuarto de la pantalla (la mira queda a la vista)
            if (r.Estirada)
            {
                render.renderMode = ParticleSystemRenderMode.Stretch;
                render.velocityScale = 0.04f;
                render.lengthScale = 2f;
            }

            PresupuestoDeEfectos.Registrar(ps);
            return ps;
        }

        // Emite respetando el presupuesto global; devuelve cuantas salieron.
        public static int Emitir(ParticleSystem ps, int cantidad)
        {
            if (ps == null) return 0;
            int n = PresupuestoDeEfectos.Conceder(cantidad);
            if (n > 0) ps.Emit(n);
            return n;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => materiales.Clear();
    }

    // Emisores iguales en pool. Lanzar() coloca uno y lo devuelve solo cuando vence; el que lo usa hace Tick(dt).
    public sealed class PoolDeEmisores : IDisposable
    {
        sealed class Emisor
        {
            public ParticleSystem Sistema;
            public float Resta;
        }

        readonly PoolDeCampo<Emisor> pool;
        readonly float duracionPorDefecto;

        public PoolDeEmisores(Transform padre, RecetaDeParticulas receta, int tope)
        {
            duracionPorDefecto = receta.Duracion + receta.VidaMax;
            pool = new PoolDeCampo<Emisor>(tope,
                () => new Emisor { Sistema = FabricaDeParticulas.Crear(padre, receta) },
                null,
                e =>
                {
                    if (e.Sistema != null) e.Sistema.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    PresupuestoDeEfectos.CerrarEmisor();
                });
        }

        public int Activos => pool.Activos;

        // null si no hay presupuesto. segundos <= 0: duracion de la receta mas la vida de la ultima particula.
        public ParticleSystem Lanzar(Vector3 posicion, Quaternion giro, float segundos = 0f)
        {
            if (!PresupuestoDeEfectos.AbrirEmisor()) return null;
            var emisor = pool.Pedir();
            if (emisor == null || emisor.Sistema == null)
            {
                PresupuestoDeEfectos.CerrarEmisor();
                return null;
            }
            emisor.Resta = segundos > 0f ? segundos : duracionPorDefecto;
            emisor.Sistema.transform.SetPositionAndRotation(posicion, giro);
            emisor.Sistema.Play(true);
            return emisor.Sistema;
        }

        public void Tick(float dt)
        {
            var emisor = pool.Primero();
            while (emisor != null)
            {
                var siguiente = pool.Siguiente(emisor);
                emisor.Resta -= dt;
                if (emisor.Resta <= 0f) pool.Devolver(emisor);
                emisor = siguiente;
            }
        }

        public void DevolverTodos() => pool.DevolverTodos();

        public void Dispose() => pool.Vaciar(e =>
        {
            if (e.Sistema == null) return;
            PresupuestoDeEfectos.Olvidar(e.Sistema);
            EfectoDeCampo.Destruir(e.Sistema.gameObject);
        });
    }
}
