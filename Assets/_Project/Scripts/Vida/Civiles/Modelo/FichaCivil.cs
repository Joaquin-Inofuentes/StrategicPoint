using System;
using System.Collections.Generic;
using System.Globalization;

namespace SP.Vida.Gente
{
    // Una fila de Resources/Vida/Civiles/fichas/<familia>.txt. Inmutable y sin UnityEngine.
    // id|codigo|nombre|alto|complexion|edad|prendas|objeto|porte|rutina|reaccion|proporciones|colores|rasgo
    public sealed class FichaCivil : IFichaVida
    {
        public static readonly string[] Complexiones = { "delgada", "media", "atletica", "robusta", "corpulenta", "panzona" };
        public static readonly string[] Edades = { "nino", "adolescente", "joven", "adulto", "mayor", "anciano" };
        public static readonly string[] Reacciones = { "corre", "tirado", "congela", "manos", "socorre", "esconde", "grita", "filma" };
        public static readonly string[] Portes = { "nada", "mano", "manos", "hombro", "cabeza", "espalda", "bajobrazo", "bandolera", "empuja", "arrastra", "baston", "vertical", "pecho" };
        public const int NumProporciones = 8;

        public string Id { get; private set; }
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public string Familia { get; private set; }
        public Esqueleto Esqueleto => Esqueleto.Bipedo;
        public int Semilla { get; private set; }
        public string Firma => Complexion + "+" + Edad + "+" + string.Join(",", Prendas) + "+" + Objeto + "+" + Rutina + "+" + Reaccion;
        public IReadOnlyList<float> Proporciones => proporciones;
        public string ClipPropio => Rutina;
        public IReadOnlyList<string> Etiquetas => etiquetas;

        public float Alto { get; private set; }
        public string Complexion { get; private set; }
        public string Edad { get; private set; }
        public string[] Prendas { get; private set; }
        public string Objeto { get; private set; }
        public string Porte { get; private set; }
        public string Rutina { get; private set; }
        public string Reaccion { get; private set; }
        public string[] Colores { get; private set; }   // hex sin '#': piel, ropa, pantalon, detalle, pelo
        public string Rasgo { get; private set; }

        float[] proporciones;
        string[] etiquetas;

        // proporciones: pierna, torso, brazo, cuello, cabeza, hombros, cadera, encorvado (0..1). Los siete primeros son fraccion del alto.
        public float Pierna => proporciones[0];
        public float Torso => proporciones[1];
        public float Brazo => proporciones[2];
        public float Cuello => proporciones[3];
        public float Cabeza => proporciones[4];
        public float Hombros => proporciones[5];
        public float Cadera => proporciones[6];
        public float Encorvado => proporciones[7];

        // Velocidades declaradas (m/s), por edad: la prueba en Play las compara con lo medido.
        public float VelocidadCaminar => (Edad == "anciano" ? 0.7f : Edad == "mayor" ? 0.95f : Edad == "nino" ? 1.1f : 1.3f);
        public float VelocidadCorrer => (Edad == "anciano" ? 1.45f : Edad == "mayor" ? 1.9f : Edad == "nino" ? 2.2f : Edad == "adolescente" ? 2.9f : 2.65f);

        public static FichaCivil Leer(string familia, string fila)
        {
            var c = fila.Split('|');
            if (c.Length != 14) throw new FormatException(familia + ": la fila tiene " + c.Length + " columnas y no 14: " + fila);
            for (int i = 0; i < c.Length; i++) c[i] = c[i].Trim();
            var f = new FichaCivil
            {
                Familia = familia, Id = c[0], Codigo = c[1], Nombre = c[2], Alto = Num(c[3]), Complexion = c[4], Edad = c[5],
                Prendas = c[6].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries), Objeto = c[7], Porte = c[8], Rutina = c[9], Reaccion = c[10],
                Colores = c[12].Split(','), Rasgo = c[13]
            };
            var p = c[11].Split(',');
            if (p.Length != NumProporciones) throw new FormatException(f.Id + ": " + p.Length + " proporciones y no " + NumProporciones);
            f.proporciones = new float[NumProporciones];
            for (int i = 0; i < NumProporciones; i++) f.proporciones[i] = Num(p[i]);
            for (int i = 0; i < f.Prendas.Length; i++) f.Prendas[i] = f.Prendas[i].Trim();
            if (Array.IndexOf(Complexiones, f.Complexion) < 0) throw new FormatException(f.Id + ": complexion " + f.Complexion);
            if (Array.IndexOf(Edades, f.Edad) < 0) throw new FormatException(f.Id + ": edad " + f.Edad);
            if (Array.IndexOf(Reacciones, f.Reaccion) < 0) throw new FormatException(f.Id + ": reaccion " + f.Reaccion);
            if (Array.IndexOf(Portes, f.Porte) < 0) throw new FormatException(f.Id + ": porte " + f.Porte);
            if (f.Colores.Length != 5) throw new FormatException(f.Id + ": colores = piel,ropa,pantalon,detalle,pelo");
            if (Array.IndexOf(Clips.Base, f.Rutina) >= 0) throw new FormatException(f.Id + ": la rutina no puede ser un clip base");
            uint h = 2166136261u; foreach (char ch in f.Id) h = (h ^ ch) * 16777619u;
            f.Semilla = (int)(h & 0x7fffffff);
            f.etiquetas = new[] { f.Familia, f.Edad, f.Complexion, f.Reaccion };
            return f;
        }

        static float Num(string s) => float.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);

        // Copia para los controles (-CONTROL): recolor, escala o un numero cambiado.
        public FichaCivil Clonar(string id, float? alto = null, string[] colores = null, int proporcion = -1, float factor = 1f)
        {
            var f = (FichaCivil)MemberwiseClone();
            f.Id = id; f.Alto = alto ?? Alto; f.Colores = colores ?? Colores;
            f.proporciones = (float[])proporciones.Clone();
            if (proporcion >= 0) f.proporciones[proporcion] *= factor;
            return f;
        }
    }
}
