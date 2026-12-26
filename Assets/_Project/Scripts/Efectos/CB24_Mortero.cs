using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // Circulo apoyado en el suelo (aviso del mortero, marca del tirador de CB-17).
    public sealed class CB24_Anillo
    {
        const int Lados = 40;
        LineRenderer linea;

        public static CB24_Anillo Crear(Transform padre)
        {
            var go = new GameObject("SP_Anillo");
            go.transform.SetParent(padre, false);
            var l = go.AddComponent<LineRenderer>();
            l.sharedMaterial = FabricaDeParticulas.Material(false);
            l.useWorldSpace = true;
            l.loop = true;
            l.positionCount = Lados;
            l.shadowCastingMode = ShadowCastingMode.Off;
            l.receiveShadows = false;
            l.enabled = false;
            return new CB24_Anillo { linea = l };
        }

        public void Mostrar(bool si)
        {
            if (linea != null) linea.enabled = si;
        }

        public void Poner(Vector3 centro, float radio, Color color, float ancho)
        {
            if (linea == null) return;
            linea.enabled = true;
            linea.startColor = linea.endColor = color;
            linea.startWidth = linea.endWidth = ancho;
            for (int i = 0; i < Lados; i++)
            {
                float a = i / (float)Lados * Mathf.PI * 2f;
                linea.SetPosition(i, centro + new Vector3(Mathf.Cos(a) * radio, 0f, Mathf.Sin(a) * radio));
            }
        }
    }

    // CB-24: silbido y anillo de aviso tenue (zona de Peligro: la IA sale), y al caer columna alta de tierra, escombros
    // que vuelven a caer y embudo quemado. Solo presenta: el dano lo aplica quien dispara (Projectile.ExplodeAt). P3.12.
    public sealed class CB24_Mortero : EfectoDeCampo
    {
        public const float SegundosDeAviso = 1.8f, RadioDeAviso = 4f, SegundosDeImpacto = 3f;

        public override string Codigo => "CB-24";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(500, 8, 150f);
        public override int Instancias => (avisos != null ? avisos.Activos : 0) + (impactos != null ? impactos.Activos : 0);
        public int Avisos => avisos != null ? avisos.Activos : 0;

        sealed class Caida
        {
            public CB24_Anillo Borde, Cierre;
            public Vector3 Centro;
            public float Edad, Vida, Resto;
            public int Zona;
        }

        readonly System.Random azar = new System.Random(2401);
        PoolDeCampo<Caida> avisos, impactos;
        EmisorDeVehiculo tierra, escombros, polvo, fogonazo;
        SelloDeSuelo embudos;

        // Aviso previo al impacto (silbido y anillo en el suelo). segundos <= 0: 1,8 s.
        public static void Anunciar(Vector3 punto, float segundos) => DirectorDeEfectos.Efecto<CB24_Mortero>()?.Aviso(punto, segundos);
        public static void Impactar(Vector3 punto) => DirectorDeEfectos.Efecto<CB24_Mortero>()?.Impacto(punto);

        protected override void AlIniciar()
        {
            tierra = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "ColumnaDeTierra", Maximo = 220, VidaMin = 0.9f, VidaMax = 2f, TamanoMin = 0.6f, TamanoMax = 1.3f, CrecimientoFinal = 2f, Color = Color.white, Textura = EmisorDeVehiculo.Disco, Gravedad = 0.8f });
            escombros = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "EscombrosDeMortero", Maximo = 160, VidaMin = 1.6f, VidaMax = 2.6f, TamanoMin = 0.08f, TamanoMax = 0.28f, Color = Color.white, Gravedad = 1.2f, AlfaFinal = 0.8f });
            polvo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "PolvoDeMortero", Maximo = 100, VidaMin = 2f, VidaMax = 3f, TamanoMin = 1.2f, TamanoMax = 2.2f, CrecimientoFinal = 1.8f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            fogonazo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "FogonazoDeMortero", Maximo = 20, VidaMin = 0.08f, VidaMax = 0.2f, TamanoMin = 2f, TamanoMax = 4f, Color = PaletaDeCampo.Fuego, Aditivo = true, Textura = EmisorDeVehiculo.Disco });
            avisos = new PoolDeCampo<Caida>(Tope.Instancias,
                () => new Caida { Borde = CB24_Anillo.Crear(Raiz), Cierre = CB24_Anillo.Crear(Raiz) },
                null,
                a =>
                {
                    InfluenciaDeCampo.Quitar(a.Zona);
                    a.Borde.Mostrar(false);
                    a.Cierre.Mostrar(false);
                });
            impactos = new PoolDeCampo<Caida>(Tope.Instancias, () => new Caida());
            embudos = Propio(new SelloDeSuelo(Raiz, 24, EmisorDeVehiculo.Disco, "EmbudoDeMortero"));
        }

        protected override void AlApagar()
        {
            avisos?.Vaciar();
            impactos?.Vaciar();
        }

        void Aviso(Vector3 punto, float segundos)
        {
            if (!EnRango(punto)) return;
            var a = avisos.Pedir();
            if (a == null) return;
            a.Centro = Piso(punto) + Vector3.up * 0.07f;
            a.Edad = 0f;
            a.Vida = segundos > 0f ? segundos : SegundosDeAviso;
            // Un poco mas que el aviso: el impacto la quita.
            a.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Peligro, a.Centro, RadioDeAviso, a.Vida + 0.2f);
            Dibujar(a);
            AudioDirector.PlayAt(SfxKind.MorteroSilbido, a.Centro, 0.9f, 0.95f);
            ContarDisparo();
        }

        void Dibujar(Caida a)
        {
            float k = Mathf.Clamp01(a.Edad / a.Vida);
            var tenue = PaletaDeCampo.Enemigo; tenue.a = 0.3f + 0.25f * k;
            a.Borde.Poner(a.Centro, RadioDeAviso, tenue, 0.09f);
            tenue.a = 0.45f;
            a.Cierre.Poner(a.Centro, Mathf.Lerp(RadioDeAviso, 0.3f, k), tenue, 0.06f);
        }

        void Impacto(Vector3 punto)
        {
            var centro = Piso(punto);
            // El aviso de este punto ya cumplio.
            var a = avisos.Primero();
            while (a != null)
            {
                var siguiente = avisos.Siguiente(a);
                var d = a.Centro - centro;
                if (d.x * d.x + d.z * d.z < 4f) avisos.Devolver(a);
                a = siguiente;
            }
            InfluenciaDeCampo.Encender(centro, RadioDeAviso);
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Ruido, centro, 45f, 1f);
            CB19_Supresion.Castigar(centro + Vector3.up, null, 0.5f);
            if (!EnRango(centro)) return;
            var i = impactos.Pedir();
            if (i == null) return;
            i.Centro = centro;
            i.Edad = i.Resto = 0f;
            i.Vida = SegundosDeImpacto;
            ContarDisparo();

            var superficie = Contexto.SuperficieEn(centro);
            var suelo = PaletaDeCampo.DeSuperficie(superficie);
            fogonazo.Emitir(centro + Vector3.up * 0.8f, Vector3.zero, 4);
            float altura = Entre(0.85f, 1.3f), inclinacion = Entre(-1.5f, 1.5f);
            int n = Mathf.RoundToInt(70f * Intensidad);
            for (int k = 0; k < n; k++)
            {
                var c = Color.Lerp(suelo, PaletaDeCampo.Humo, Entre(0f, 0.55f)); c.a = 0.8f;
                tierra.Emitir(centro + new Vector3(Entre(-0.7f, 0.7f), 0.2f, Entre(-0.7f, 0.7f)),
                    new Vector3(Entre(-1.5f, 1.5f) + inclinacion, Entre(4f, 15f) * altura, Entre(-1.5f, 1.5f)), 1, c);
            }
            var piedra = suelo * 0.75f; piedra.a = 1f;
            int m = Mathf.RoundToInt(Entre(28f, 45f) * Intensidad);
            for (int k = 0; k < m; k++)
                escombros.Emitir(centro + Vector3.up * 0.3f, new Vector3(Entre(-6f, 6f), Entre(6f, 13f), Entre(-6f, 6f)), 1, piedra);
            var nube = Color.Lerp(suelo, PaletaDeCampo.Polvo, 0.6f); nube.a = 0.4f;
            for (int k = 0; k < 22; k++)
            {
                float ang = k / 22f * Mathf.PI * 2f;
                polvo.Emitir(centro + Vector3.up * 0.5f, new Vector3(Mathf.Cos(ang), 0.1f, Mathf.Sin(ang)) * Entre(1.5f, 3.5f), 1, nube);
            }
            embudos.Poner(centro, Vector3.up, Entre(2.6f, 3.8f), Entre(2.6f, 3.8f), Entre(0f, 360f), new Color(0.05f, 0.04f, 0.03f, 0.85f), 30f, 10f);
            embudos.Poner(centro + Vector3.up * 0.005f, Vector3.up, 1.4f, 1.6f, Entre(0f, 360f), new Color(0.02f, 0.015f, 0.01f, 0.9f), 30f, 10f);
            AudioDirector.PlayAt(SfxKind.Explosion, centro, 1f, 1f);
        }

        protected override void AlTick(float dt)
        {
            embudos.Tick(dt);
            var a = avisos.Primero();
            while (a != null)
            {
                var siguiente = avisos.Siguiente(a);
                a.Edad += dt;
                // Si nadie llama a Impactar, el aviso se va solo medio segundo despues.
                if (a.Edad >= a.Vida + 0.5f) avisos.Devolver(a);
                else Dibujar(a);
                a = siguiente;
            }
            var i = impactos.Primero();
            while (i != null)
            {
                var siguiente = impactos.Siguiente(i);
                i.Edad += dt;
                if (i.Edad >= i.Vida) impactos.Devolver(i);
                else if (i.Edad > 0.9f && i.Edad < 2.2f)
                {
                    // Lo que subio vuelve a caer como lluvia de tierra.
                    i.Resto += dt * 30f * Intensidad;
                    while (i.Resto >= 1f)
                    {
                        i.Resto -= 1f;
                        var c = PaletaDeCampo.Tierra * 0.7f; c.a = 1f;
                        escombros.Emitir(i.Centro + new Vector3(Entre(-4f, 4f), Entre(4f, 7f), Entre(-4f, 4f)), Vector3.down * Entre(2f, 5f), 1, c);
                    }
                }
                i = siguiente;
            }
        }

        static Vector3 Piso(Vector3 p)
        {
            if (SP.Core.PisoReal.Altura(p, out var y, out _, 1.5f, 12f)) p.y = y;
            return p;
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
