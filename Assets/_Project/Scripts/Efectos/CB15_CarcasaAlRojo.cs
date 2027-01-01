using SP.Mensajeria;
using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using SP.Vehicles;
using UnityEngine;

namespace SP.Efectos
{
    // CB-15: carcasa al rojo (P2.8). Brillo que se apaga en 60 s, brasas y una columna fina de humo que se ve de lejos
    // y tapa parte de la vision.
    public sealed class CB15_CarcasaAlRojo : EfectoDeCampo
    {
        public const float SegundosDeBrillo = 60f, SegundosDeColumna = 90f, RadioDeHumo = 2.5f;

        public override string Codigo => "CB-15";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(250, 8, 150f);
        public override int Instancias => carcasas.Count;

        sealed class Carcasa
        {
            public Vehicle Vehiculo;
            public Transform Raiz;
            public Light Luz;
            public Vector3 Centro, Medio;
            public float Edad, Brasas, Humo, Brillo, Crujido;
            public int Zona;
        }

        readonly List<Carcasa> carcasas = new List<Carcasa>(8);
        readonly System.Random azar = new System.Random(1501);
        PoolDeCampo<Carcasa> pool;
        EmisorDeVehiculo brasas, columna, resplandor;

        // 1 recien destruido, 0 a partir de los 60 s.
        public static float BrilloA(float edad) => Mathf.Clamp01(1f - edad / SegundosDeBrillo);

        protected override void AlIniciar()
        {
            pool = new PoolDeCampo<Carcasa>(Tope.Instancias, Crear,
                c => c.Raiz.gameObject.SetActive(true),
                c => { if (c.Raiz != null) c.Raiz.gameObject.SetActive(false); });
            brasas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Brasas", Maximo = 80, VidaMin = 0.8f, VidaMax = 2f, TamanoMin = 0.04f, TamanoMax = 0.09f, Color = PaletaDeCampo.Fuego, Aditivo = true, Gravedad = -0.05f });
            resplandor = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Resplandor", Maximo = 40, VidaMin = 0.8f, VidaMax = 1.2f, TamanoMin = 0.8f, TamanoMax = 1.3f, Color = new Color(1f, 0.3f, 0.06f, 0.35f), Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            columna = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ColumnaDeHumo", Maximo = 130, VidaMin = 5f, VidaMax = 7f, TamanoMin = 0.8f, TamanoMax = 1.2f, CrecimientoFinal = 3f, Color = new Color(0.2f, 0.2f, 0.21f, 0.5f), Textura = EmisorDeVehiculo.Disco });
            Escuchar<VehicleDestroyedEvent>(AlDestruirse);
        }

        void AlDestruirse(VehicleDestroyedEvent e)
        {
            var v = e.Vehicle;
            if (v == null || !EnRango(v.transform.position)) return;
            if (carcasas.Count >= pool.Tope && carcasas.Count > 0) Cerrar(0);
            var c = pool.Pedir();
            if (c == null) return;
            c.Vehiculo = v;
            c.Edad = c.Brasas = c.Humo = c.Brillo = 0f;
            c.Crujido = 1.5f;
            CB13_DanoDeVehiculo.Medidas(v, out c.Centro, out c.Medio);
            c.Raiz.position = v.transform.TransformPoint(c.Centro);
            c.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Humo, c.Raiz.position + Vector3.up * c.Medio.y, RadioDeHumo, SegundosDeColumna);
            carcasas.Add(c);
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            for (int i = carcasas.Count - 1; i >= 0; i--)
            {
                var c = carcasas[i];
                c.Edad += dt;
                // Sin vehiculo (se retiro de la escena) no queda carcasa que humee.
                if (c.Edad >= SegundosDeColumna || c.Vehiculo == null || !c.Vehiculo.gameObject.activeInHierarchy) { Cerrar(i); continue; }
                var centro = c.Vehiculo.transform.TransformPoint(c.Centro);
                c.Raiz.position = centro;
                InfluenciaDeCampo.Mover(c.Zona, centro + Vector3.up * c.Medio.y, RadioDeHumo);
                float brillo = BrilloA(c.Edad);
                // La chapa cruje mientras se enfria.
                c.Crujido -= dt;
                if (c.Crujido <= 0f && brillo > 0f)
                {
                    c.Crujido = 7f;
                    Suena.Golpe(SfxKind.CrujidoDeCarcasa, centro, 0.45f * brillo + 0.1f);
                }
                c.Luz.enabled = brillo > 0f;
                c.Luz.intensity = 2.5f * brillo * Intensidad * (0.85f + 0.15f * Mathf.PerlinNoise(c.Edad * 6f, i));

                c.Brasas += dt * 7f * brillo * Intensidad;
                while (c.Brasas >= 1f)
                {
                    c.Brasas -= 1f;
                    brasas.Emitir(centro + Sobre(c), new Vector3(Entre(-0.3f, 0.3f), Entre(0.5f, 1.6f), Entre(-0.3f, 0.3f)) + Contexto.Viento * 0.4f, 1);
                }
                c.Brillo += dt * 3f * brillo;
                while (c.Brillo >= 1f)
                {
                    c.Brillo -= 1f;
                    resplandor.Emitir(centro + Sobre(c) * 0.6f, Vector3.zero, 1);
                }
                c.Humo += dt * 2.2f * Intensidad;
                while (c.Humo >= 1f)
                {
                    c.Humo -= 1f;
                    var origen = centro + Vector3.up * c.Medio.y;
                    var viento = Contexto.Viento * 0.5f + CB16_LavadoDeRotor.Empuje(origen);
                    columna.Emitir(origen + new Vector3(Entre(-0.3f, 0.3f), 0f, Entre(-0.3f, 0.3f)), viento + Vector3.up * Entre(1.4f, 2f), 1);
                }
            }
        }

        Carcasa Crear()
        {
            var c = new Carcasa { Raiz = new GameObject("SP_Carcasa").transform };
            c.Raiz.SetParent(Raiz, false);
            c.Luz = c.Raiz.gameObject.AddComponent<Light>();
            c.Luz.type = LightType.Point;
            c.Luz.range = 7f;
            c.Luz.color = new Color(1f, 0.36f, 0.08f);
            c.Luz.shadows = LightShadows.None;
            return c;
        }

        void Cerrar(int i)
        {
            var c = carcasas[i];
            InfluenciaDeCampo.Quitar(c.Zona);
            c.Vehiculo = null;
            carcasas.RemoveAt(i);
            pool.Devolver(c);
        }

        protected override void AlApagar()
        {
            while (carcasas.Count > 0) Cerrar(carcasas.Count - 1);
            pool.Vaciar();
        }

        Vector3 Sobre(Carcasa c) => new Vector3(Entre(-1f, 1f) * c.Medio.x, Entre(0f, 1f) * c.Medio.y, Entre(-1f, 1f) * c.Medio.x);

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
