using System.Collections.Generic;
using SP.Actors;
using SP.Core;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-23: chorro de llama con gravedad y parches de fuego de 8 s donde cae (zona de Fuego, enciende CB-07). Los
    // barriles de combustible que estallan dejan los mismos parches. El dano es el de la zona de fuego. P3.12.
    public sealed class CB23_Lanzallamas : EfectoDeCampo
    {
        public const float SegundosDeParche = 8f, RadioDeParche = 1.1f, VelocidadDelChorro = 14f, VidaDelChorro = 0.6f;
        const float SeparacionDeParches = 0.9f, CaidaDelChorro = 5.9f;   // gravedad 0,6 de las llamas

        public override string Codigo => "CB-23";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(600, 32, 90f);
        public override int Instancias => parches.Count;

        sealed class Parche
        {
            public Vector3 Centro;
            public float Resta, Radio, Resto, Alto;
            public int Zona;
        }

        readonly List<Parche> parches = new List<Parche>(32);
        readonly RaycastHit[] golpes = new RaycastHit[8];
        readonly System.Random azar = new System.Random(2301);
        EmisorDeVehiculo nucleo, llamas, humo;
        SelloDeSuelo quemado;
        float restoDeChorro, sinSonido;

        // Se llama cada cuadro mientras dura el chorro. 'origen' es la boca de la lanza.
        public static void Emitir(Vector3 origen, Vector3 direccion, float dt) => DirectorDeEfectos.Efecto<CB23_Lanzallamas>()?.Chorro(origen, direccion, dt);

        protected override void AlIniciar()
        {
            nucleo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "NucleoDeChorro", Maximo = 120, VidaMin = 0.15f, VidaMax = 0.3f, TamanoMin = 0.18f, TamanoMax = 0.32f, CrecimientoFinal = 2f, Color = new Color(1f, 0.78f, 0.35f), Aditivo = true, Textura = EmisorDeVehiculo.Disco, Gravedad = 0.6f });
            llamas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "Llamarada", Maximo = 360, VidaMin = 0.35f, VidaMax = VidaDelChorro, TamanoMin = 0.35f, TamanoMax = 0.7f, CrecimientoFinal = 2.2f, Color = Color.white, Aditivo = true, Textura = EmisorDeVehiculo.Disco, Gravedad = 0.6f });
            humo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "HumoNegro", Maximo = 120, VidaMin = 1f, VidaMax = 2f, TamanoMin = 0.6f, TamanoMax = 1f, CrecimientoFinal = 2.4f, Color = new Color(0.1f, 0.09f, 0.08f, 0.5f), Textura = EmisorDeVehiculo.Disco });
            quemado = Propio(new SelloDeSuelo(Raiz, 48, EmisorDeVehiculo.Disco, "SueloQuemado"));
            restoDeChorro = sinSonido = 0f;
            ObstacleMarker.Derrumbado += AlDerrumbarse;
        }

        protected override void AlApagar()
        {
            ObstacleMarker.Derrumbado -= AlDerrumbarse;
            while (parches.Count > 0) Cerrar(parches.Count - 1);
        }

        void AlDerrumbarse(ObstacleMarker marca)
        {
            if (marca != null && marca.EsExplosivo) Derrame(marca.transform.position);
        }

        // Combustible desparramado: tres a cinco parches alrededor.
        public void Derrame(Vector3 punto)
        {
            if (!EnRango(punto)) return;
            int n = azar.Next(3, 6);
            float giro = Entre(0f, 6.28f);
            Encender(punto, Entre(1.2f, 1.6f));
            for (int i = 1; i < n; i++)
            {
                float a = giro + i * 6.28f / (n - 1);
                Encender(punto + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Entre(1.4f, 2.4f), Entre(0.7f, 1.1f));
            }
            for (int i = 0; i < 20; i++)
                llamas.Emitir(punto + Vector3.up, new Vector3(Entre(-4f, 4f), Entre(2f, 7f), Entre(-4f, 4f)), 1, PaletaDeCampo.Fuego);
        }

        void Chorro(Vector3 origen, Vector3 direccion, float dt)
        {
            if (dt <= 0f || direccion.sqrMagnitude < 0.0001f || !EnRango(origen)) return;
            var dir = direccion.normalized;
            ContarDisparo();
            restoDeChorro += dt * 90f * Intensidad;
            while (restoDeChorro >= 1f)
            {
                restoDeChorro -= 1f;
                var v = (dir + Azar() * 0.09f).normalized * VelocidadDelChorro * Entre(0.75f, 1.1f);
                var color = Color.Lerp(PaletaDeCampo.Fuego, PaletaDeCampo.Enemigo, Entre(0f, 0.7f));
                // Se reparten a lo largo del primer tramo: a pocos cuadros por segundo el chorro no sale a borbotones.
                var p = origen + v * Entre(0f, dt);
                llamas.Emitir(p, v, 1, color);
                if (azar.Next(3) == 0) nucleo.Emitir(p, v * 0.9f, 1);
                if (azar.Next(12) == 0) humo.Emitir(origen + v * 0.45f, v * 0.12f + Vector3.up * 1.5f, 1);
            }
            if (Application.isPlaying && sinSonido <= 0f)
            {
                sinSonido = 0.45f;
                AudioDirector.PlayAt(SfxKind.LanzallamasChorro, origen, 0.8f, 0.8f);
            }
            Encender(Caida(origen, dir), RadioDeParche);
        }

        // Donde toca el chorro: sobre el primer cuerpo, pared o piso de la parabola.
        Vector3 Caida(Vector3 origen, Vector3 dir)
        {
            var antes = origen;
            const float paso = VidaDelChorro / 6f;
            for (int k = 1; k <= 6; k++)
            {
                float t = k * paso;
                var p = origen + dir * VelocidadDelChorro * t + Vector3.down * (0.5f * CaidaDelChorro * t * t);
                var tramo = p - antes;
                float largo = tramo.magnitude;
                int n = Physics.RaycastNonAlloc(antes, tramo / largo, golpes, largo, ~0, QueryTriggerInteraction.Ignore);
                float mejor = float.MaxValue;
                var punto = p;
                for (int i = 0; i < n; i++)
                {
                    // El que dispara no se quema con su propia lanza.
                    if (golpes[i].distance >= mejor || (golpes[i].point - origen).sqrMagnitude < 2.25f) continue;
                    mejor = golpes[i].distance;
                    var s = golpes[i].collider.GetComponentInParent<Soldier>();
                    punto = s != null ? s.transform.position : golpes[i].point + golpes[i].normal * 0.3f;
                }
                if (mejor < float.MaxValue) return punto;
                antes = p;
            }
            return antes;
        }

        void Encender(Vector3 punto, float radio)
        {
            if (!PisoReal.Altura(punto, out var y, out var normal, 0.5f, 6f)) { y = punto.y; normal = Vector3.up; }
            var centro = new Vector3(punto.x, y, punto.z);
            foreach (var x in parches)
                if ((x.Centro - centro).sqrMagnitude < SeparacionDeParches * SeparacionDeParches)
                {
                    x.Resta = SegundosDeParche;
                    return;
                }
            if (parches.Count >= Tope.Instancias) Cerrar(0);
            var p = new Parche { Centro = centro, Radio = radio, Resta = SegundosDeParche, Alto = Entre(0.6f, 2f) };
            p.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, centro + Vector3.up * 0.5f, radio, 0f);
            parches.Add(p);
            InfluenciaDeCampo.Encender(centro, radio);
            CB07_Aceite.Encender(centro, radio);
            quemado.Poner(centro, normal, radio * Entre(1.8f, 2.4f), radio * Entre(1.6f, 2.6f), Entre(0f, 360f), new Color(0.03f, 0.025f, 0.02f, 0.75f), 30f, 8f);
        }

        protected override void AlTick(float dt)
        {
            sinSonido -= dt;
            quemado.Tick(dt);
            for (int i = parches.Count - 1; i >= 0; i--)
            {
                var p = parches[i];
                p.Resta -= dt;
                if (p.Resta <= 0f) { Cerrar(i); continue; }
                float vigor = Mathf.Clamp01(p.Resta / 2f);
                p.Resto += dt * 11f * p.Radio * vigor * Intensidad;
                while (p.Resto >= 1f)
                {
                    p.Resto -= 1f;
                    float a = Entre(0f, 6.28f), r = p.Radio * Mathf.Sqrt(Entre(0f, 1f));
                    var q = p.Centro + new Vector3(Mathf.Cos(a) * r, 0.2f, Mathf.Sin(a) * r);
                    // Cada parche arde distinto: desde brasero rastrero hasta lenguas altas.
                    llamas.Emitir(q, Vector3.up * (p.Alto * Entre(0.6f, 1.5f)) + Contexto.Viento * 0.3f, 1, Color.Lerp(PaletaDeCampo.Fuego, PaletaDeCampo.Enemigo, Entre(0f, 0.6f)));
                    if (azar.Next(7) == 0) humo.Emitir(q + Vector3.up * p.Alto, Contexto.Viento * 0.6f + Vector3.up * 1.4f, 1);
                }
            }
        }

        void Cerrar(int i)
        {
            InfluenciaDeCampo.Quitar(parches[i].Zona);
            parches.RemoveAt(i);
        }

        Vector3 Azar() => new Vector3(Entre(-1f, 1f), Entre(-1f, 1f), Entre(-1f, 1f));
        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
