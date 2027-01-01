using SP.Mensajeria;
using SP.Core;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-11: al disparar un canon, anillo de polvo en el suelo, humo que queda en la boca y fogonazo de chispas.
    // Influencia: a menos de 4 m de la boca, 1 s de aturdimiento (zona de Supresion) y ruido de disparo.
    public sealed class CB11_OndaDeCanon : EfectoDeCampo
    {
        public const float RadioDeAturdimiento = 4f, SegundosDeAturdimiento = 1f, RadioDeRuido = 40f;
        const int GranosDelAnillo = 32;

        static readonly Color Humo = new Color(0.42f, 0.4f, 0.37f);

        readonly RastreoDeVehiculos rastreo = new RastreoDeVehiculos();
        readonly System.Random azar = new System.Random(1111);
        EmisorCompartido polvo, boca, fogonazo;
        RelojDeRafagas rafagas;

        public override string Codigo => "CB-11";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 8, 90f);
        public override int Instancias => rafagas != null ? rafagas.Activas : 0;

        protected override void AlIniciar()
        {
            int total = Tope.Particulas;
            polvo = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Anillo", Maximo = total * 2 / 3, CrecimientoFinal = 2.8f });
            boca = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "HumoDeBoca", Maximo = total / 4, CrecimientoFinal = 3f, Gravedad = -0.03f });
            fogonazo = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Fogonazo", Maximo = Mathf.Max(1, total / 12), Aditivo = true, Estirada = true });
            rafagas = new RelojDeRafagas(Tope.Instancias);
        }

        protected override void AlApagar()
        {
            rastreo.Limpiar();
            polvo = boca = fogonazo = null;
            rafagas = null;
        }

        protected override void AlTick(float dt)
        {
            rafagas.Tick(dt);
            rastreo.Actualizar(dt);
            for (int i = 0; i < rastreo.Cantidad; i++)
            {
                var v = rastreo[i];
                var canon = v.Vehiculo.TorretaCanon;
                if (canon == null) continue;
                float carga = canon.CooldownFraction01;
                bool disparo = CB06_Casquillos.DisparoDeTorreta(v.Previo, carga);
                v.Previo = carga;
                if (disparo) Disparar(canon.Muzzle != null ? canon.Muzzle.position : canon.transform.position, canon.transform.forward);
            }
        }

        public void Disparar(Vector3 punta, Vector3 direccion)
        {
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Supresion, punta, RadioDeAturdimiento, SegundosDeAturdimiento);
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Ruido, punta, RadioDeRuido, SegundosDeAturdimiento);
            ContarDisparo();
            if (!EnRango(punta)) return;
            // Solo la cola: el golpe ya lo da el canon.
            Suena.Golpe(SfxKind.CanonCola, punta, 0.8f);

            var piso = punta;
            piso.y = PisoReal.Altura(punta, out var y, out _, 0.5f, 12f) ? y : punta.y - 2f;
            var superficie = Contexto.SuperficieEn(punta);
            bool mojado = superficie == SuperficieDeCampo.Barro || superficie == SuperficieDeCampo.Agua;
            var color = mojado ? PaletaDeCampo.DeSuperficie(superficie) * 1.6f
                : superficie == SuperficieDeCampo.Hormigon || superficie == SuperficieDeCampo.Asfalto ? PaletaDeCampo.Ceniza : PaletaDeCampo.Polvo;

            // Cuanto mas alta la boca, mas debil el anillo.
            float fuerza = Mathf.Clamp01(1.3f - (punta.y - piso.y) / 6f);
            int n = AzarDeCampo.Cantidad(Mathf.RoundToInt(GranosDelAnillo * fuerza), Intensidad);
            for (int i = 0; i < n; i++)
            {
                float a = (i + azar.Entre(-0.3f, 0.3f)) * Mathf.PI * 2f / n;
                var radial = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                polvo.Emitir(piso + radial * 0.8f + Vector3.up * 0.15f, radial * azar.Entre(3.5f, 6f) * fuerza + Vector3.up * azar.Entre(0.1f, 0.6f),
                    azar.Matiz(color, 0.12f, mojado ? 0.7f : 0.55f), azar.Entre(0.4f, 0.8f), azar.Entre(0.7f, 1.4f));
            }
            n = AzarDeCampo.Cantidad(8, Intensidad);
            for (int i = 0; i < n; i++)
                boca.Emitir(punta + direccion * azar.Entre(0f, 1.2f) + azar.Disco(0.25f), direccion * azar.Entre(0.2f, 1.6f) + Contexto.Viento * 0.4f,
                    azar.Matiz(Humo, 0.2f, 0.5f), azar.Entre(0.5f, 1.1f), azar.Entre(1.8f, 3.2f));
            n = AzarDeCampo.Cantidad(12, Intensidad);
            for (int i = 0; i < n; i++)
                fogonazo.Emitir(punta, direccion * azar.Entre(8f, 18f) + new Vector3(azar.Entre(-4f, 4f), azar.Entre(-4f, 4f), azar.Entre(-4f, 4f)),
                    azar.Matiz(PaletaDeCampo.Fuego, 0.15f, 1f), azar.Entre(0.05f, 0.12f), azar.Entre(0.08f, 0.22f));
            rafagas.Agregar(3.2f);
        }
    }
}
