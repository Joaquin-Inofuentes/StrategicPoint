namespace SP.Ai.Goap
{
    // Hechos, acciones y metas del soldado. Todo puro (sin Unity) para poder probarlo aparte.
    public static class Hechos
    {
        public const ulong HayAmenaza = 1UL << 0;
        public const ulong AmenazaNeutralizada = 1UL << 1;
        public const ulong ConLineaDeTiro = 1UL << 2;
        public const ulong EnCobertura = 1UL << 3;
        public const ulong HayCobertura = 1UL << 4;
        public const ulong EnFlanco = 1UL << 5;
        public const ulong PuedeFlanquear = 1UL << 6;
        public const ulong PuedePedirRefuerzos = 1UL << 7;
        public const ulong RefuerzosPedidos = 1UL << 8;
        public const ulong HayCaido = 1UL << 9;
        public const ulong JuntoAlCaido = 1UL << 10;
        public const ulong CaidoReanimado = 1UL << 11;
        public const ulong ASalvo = 1UL << 12;
        public const ulong SinMunicion = 1UL << 13;   // cargador vacio o recargando
        public const int Cantidad = 14;

        static readonly string[] nombres =
        {
            "amenaza", "neutralizada", "linea", "cubierto", "hayCobertura", "flanqueando", "puedeFlanquear",
            "puedePedir", "pedidos", "hayCaido", "juntoAlCaido", "reanimado", "aSalvo", "sinMunicion"
        };

        public static string Describir(ulong e)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Cantidad; i++)
                if ((e & (1UL << i)) != 0) sb.Append(nombres[i]).Append(' ');
            return sb.ToString();
        }
    }

    public enum Acto { Avanzar, Disparar, TomarCobertura, DispararCubierto, Flanquear, DispararDeFlanco, PedirRefuerzos, IrAlCaido, Reanimar, Retirarse, Recargar, RecargarCubierto }
    public enum Meta { Ninguna, Sobrevivir, Reanimar, PedirRefuerzos, EliminarAmenaza, Recargar }

    // Numeros que modulan prioridades y costos (no son hechos booleanos).
    public struct Situacion
    {
        public float Vida01;
        public int Enemigos, Aliados;   // vivos en el radio de percepcion (Aliados sin contarse)
        public bool BajoFuego;
        public int AliadosSobreLaAmenaza;
        public float DistanciaAlCaido;
    }

    [System.Serializable]
    public class PerfilGoap
    {
        public bool usaCobertura = true;
        public bool flanquea = true;
        public bool reanima;
        public bool pideRefuerzos = true;
        public bool seRetira = true;
        public float vidaDeRetirada = 0.3f;
        public float radioDePercepcion = 30f;
        public float radioDeReanimacion = 20f;
        public float radioDeRefuerzos = 45f;
        public float esperaEntreRefuerzos = 25f;

        public static PerfilGoap Fusilero() => new PerfilGoap();
        public static PerfilGoap Medico() => new PerfilGoap { reanima = true, flanquea = false, vidaDeRetirada = 0.4f };
        public static PerfilGoap Flanqueador() => new PerfilGoap { pideRefuerzos = false };
    }

    public static class DominioDeSoldado
    {
        // El orden coincide con el enum Acto (el indice del plan ES el acto).
        public static AccionGoap[] CrearAcciones() => new[]
        {
            new AccionGoap("Avanzar", 2f).Requiere(Hechos.HayAmenaza).Requiere(Hechos.ConLineaDeTiro, false).Produce(Hechos.ConLineaDeTiro),
            new AccionGoap("Disparar", 5f).Requiere(Hechos.HayAmenaza).Requiere(Hechos.ConLineaDeTiro).Requiere(Hechos.SinMunicion, false).Produce(Hechos.AmenazaNeutralizada),
            new AccionGoap("Buscar cobertura", 1.5f).Requiere(Hechos.HayAmenaza).Requiere(Hechos.HayCobertura).Requiere(Hechos.EnCobertura, false)
                .Produce(Hechos.EnCobertura).Produce(Hechos.ConLineaDeTiro),
            new AccionGoap("Disparar cubierto", 2.5f).Requiere(Hechos.HayAmenaza).Requiere(Hechos.EnCobertura).Requiere(Hechos.ConLineaDeTiro)
                .Requiere(Hechos.SinMunicion, false).Produce(Hechos.AmenazaNeutralizada),
            new AccionGoap("Flanquear", 2.5f).Requiere(Hechos.HayAmenaza).Requiere(Hechos.PuedeFlanquear).Requiere(Hechos.EnFlanco, false)
                .Produce(Hechos.EnFlanco).Produce(Hechos.ConLineaDeTiro).Produce(Hechos.EnCobertura, false),
            new AccionGoap("Disparar de flanco", 1.5f).Requiere(Hechos.HayAmenaza).Requiere(Hechos.EnFlanco).Requiere(Hechos.ConLineaDeTiro)
                .Requiere(Hechos.SinMunicion, false).Produce(Hechos.AmenazaNeutralizada),
            new AccionGoap("Pedir refuerzos", 1f).Requiere(Hechos.PuedePedirRefuerzos).Produce(Hechos.RefuerzosPedidos),
            new AccionGoap("Ir al caido", 2f).Requiere(Hechos.HayCaido).Requiere(Hechos.JuntoAlCaido, false).Produce(Hechos.JuntoAlCaido),
            new AccionGoap("Reanimar", 1f).Requiere(Hechos.HayCaido).Requiere(Hechos.JuntoAlCaido).Produce(Hechos.CaidoReanimado),
            new AccionGoap("Retirarse", 2f).Requiere(Hechos.HayAmenaza).Produce(Hechos.ASalvo).Produce(Hechos.EnCobertura, false),
            new AccionGoap("Recargar", 5f).Requiere(Hechos.SinMunicion).Produce(Hechos.SinMunicion, false),
            new AccionGoap("Recargar cubierto", 1f).Requiere(Hechos.SinMunicion).Requiere(Hechos.EnCobertura).Produce(Hechos.SinMunicion, false),
        };

        public static readonly MetaGoap[] Metas =
        {
            new MetaGoap("-", 0, 0),
            new MetaGoap("Sobrevivir", Hechos.ASalvo, Hechos.ASalvo),
            new MetaGoap("Reanimar", Hechos.CaidoReanimado, Hechos.CaidoReanimado),
            new MetaGoap("Pedir refuerzos", Hechos.RefuerzosPedidos, Hechos.RefuerzosPedidos),
            new MetaGoap("Eliminar amenaza", Hechos.AmenazaNeutralizada, Hechos.AmenazaNeutralizada),
            new MetaGoap("Recargar", Hechos.SinMunicion, 0),
        };

        public static Meta ElegirMeta(ulong e, in Situacion s, PerfilGoap p)
        {
            bool amenaza = (e & Hechos.HayAmenaza) != 0;
            if (p.seRetira && amenaza && s.Vida01 <= p.vidaDeRetirada && s.Enemigos > 0 && (s.Aliados < s.Enemigos || s.Vida01 <= p.vidaDeRetirada * 0.5f))
                return Meta.Sobrevivir;
            // Reanimar si no hay nadie disparando encima, o si el caido esta al lado.
            if (p.reanima && (e & Hechos.HayCaido) != 0 && s.Vida01 > 0.25f && (!amenaza || !s.BajoFuego || s.DistanciaAlCaido < 5f))
                return Meta.Reanimar;
            if ((e & Hechos.SinMunicion) != 0) return Meta.Recargar;
            if ((e & Hechos.PuedePedirRefuerzos) != 0 && s.Enemigos >= s.Aliados + 2) return Meta.PedirRefuerzos;
            return amenaza ? Meta.EliminarAmenaza : Meta.Ninguna;
        }

        // Costos segun la situacion: herido o bajo fuego prefiere cubrirse, con compañeros entreteniendo al blanco conviene flanquear.
        public static void Costos(AccionGoap[] acciones, in Situacion s, PerfilGoap p, float[] costos)
        {
            for (int i = 0; i < acciones.Length; i++) costos[i] = acciones[i].CostoBase;
            float riesgo = (s.BajoFuego ? 1f : 0f) + (1f - s.Vida01) * 2f + (s.Enemigos > s.Aliados + 1 ? 0.5f : 0f);
            costos[(int)Acto.Disparar] += riesgo * 1.5f;
            costos[(int)Acto.TomarCobertura] = p.usaCobertura ? UnityFreeMax(0.5f, costos[(int)Acto.TomarCobertura] - riesgo * 0.5f) : -1f;
            if (!p.flanquea) costos[(int)Acto.Flanquear] = -1f;
            else if (s.AliadosSobreLaAmenaza > 0 && !s.BajoFuego) costos[(int)Acto.Flanquear] = 1f;
            else costos[(int)Acto.Flanquear] += 2f + riesgo;
            if (!p.seRetira) costos[(int)Acto.Retirarse] = -1f;
            if (!p.reanima) costos[(int)Acto.Reanimar] = -1f;
        }

        static float UnityFreeMax(float a, float b) => a > b ? a : b;
    }
}
