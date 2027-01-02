using UnityEngine;
using SP.Tropa;
using SP.UI.Inicio;

namespace SP.Rts
{
    // Las claves de los iconos del RTS y su dibujo: ordenes, tropa, edificios (DibujoDeEdificiosRts), mejoras y recursos.
    public static class DibujoDeIconosRts
    {
        static readonly Color Azul = new Color(0.40f, 0.70f, 1f), Rojo = new Color(0.96f, 0.32f, 0.26f), Verde = new Color(0.38f, 0.95f, 0.48f),
            Blanco = new Color(0.95f, 0.96f, 1f), Gris = new Color(0.55f, 0.60f, 0.68f), Oro = new Color(1f, 0.80f, 0.24f), Oscuro = new Color(0.12f, 0.14f, 0.18f);

        static readonly string[] unidades = Claves("u:", RtsCatalogo.Unidades.Length), edificios = Claves("e:", RtsCatalogo.Edificios.Length), mejoras = Claves("m:", RtsCatalogo.Mejoras.Length);
        static string[] Claves(string prefijo, int n)
        {
            var l = new string[n];
            for (int i = 0; i < n; i++) l[i] = prefijo + i;
            return l;
        }

        public static string De(TipoDeUnidad t) => unidades[(int)t];
        public static string De(TipoDeEdificio t) => edificios[(int)t];
        public static string De(Mejora m) => mejoras[(int)m];

        public static void Pintar(string clave, Lapiz l)
        {
            if (clave.Length > 2 && clave[1] == ':')
            {
                int n = int.Parse(clave.Substring(2));
                if (clave[0] == 'u') Unidad(l, (TipoDeUnidad)n);
                else if (clave[0] == 'e') DibujoDeEdificiosRts.Pintar(l, (TipoDeEdificio)n);
                else DibujoDeEdificiosRts.Mejora(l, (Mejora)n);
                return;
            }
            Orden(clave, l);
        }

        static void Orden(string clave, Lapiz l)
        {
            switch (clave)
            {
                case "mover": l.Flecha(30f, 12f, 68f, 48f, 9f, Verde); break;
                case "atacar-mover": l.Flecha(28f, 10f, 52f, 34f, 7f, Verde); Mira(l, 62f, 42f, 13f, Rojo); break;
                case "atacar": Mira(l, 50f, 30f, 22f, Rojo); break;
                case "patrullar":
                    l.Arco(50f, 30f, 19f, 7f, 25f, 165f, Azul); l.Arco(50f, 30f, 19f, 7f, 205f, 345f, Azul);
                    l.Tri(24f, 34f, 40f, 34f, 32f, 21f, Azul); l.Tri(60f, 26f, 76f, 26f, 68f, 39f, Azul);
                    break;
                case "detener": l.Poli(Rojo, 38f, 6f, 26f, 18f, 26f, 42f, 38f, 54f, 62f, 54f, 74f, 42f, 74f, 18f, 62f, 6f); l.Caja(36f, 26f, 28f, 8f, Blanco); break;
                case "mantener": Escudo(l, 50f, 30f, 1f, Azul); l.Caja(46f, 18f, 8f, 26f, Blanco); break;
                case "reunion": l.Caja(34f, 6f, 5f, 48f, Blanco); l.Tri(39f, 54f, 72f, 43f, 39f, 32f, Verde); break;
                case "cancelar": l.Linea(32f, 12f, 68f, 48f, 9f, Rojo); l.Linea(32f, 48f, 68f, 12f, 9f, Rojo); break;
                case "salir": l.Caja(26f, 6f, 24f, 48f, Gris); l.Caja(31f, 11f, 14f, 38f, Oscuro); l.Flecha(40f, 30f, 78f, 30f, 8f, Verde); break;
                case "entrar": l.Caja(50f, 6f, 24f, 48f, Gris); l.Caja(55f, 11f, 14f, 38f, Oscuro); l.Flecha(22f, 30f, 60f, 30f, 8f, Verde); break;
                case "mas": for (int i = 0; i < 3; i++) l.Circulo(32f + i * 18f, 30f, 6f, Blanco); break;
                case "secuencia": Secuencia(l, Gris); break;
                case "secuencia-si": Secuencia(l, Verde); break;
                case "cubrir": Escudo(l, 50f, 30f, 1f, Oro); l.Caja(36f, 18f, 28f, 12f, Oscuro); l.Circulo(50f, 38f, 6f, Oscuro); break;
                case "no": l.Anillo(50f, 30f, 20f, 7f, Rojo); l.Linea(36f, 44f, 64f, 16f, 7f, Rojo); break;
                case "chatarra":
                    for (int i = 0; i < 8; i++) l.CajaGirada(50f + Mathf.Cos(i * 0.785f) * 19f, 30f + Mathf.Sin(i * 0.785f) * 19f, 9f, 9f, i * 45f, Oro);
                    l.Circulo(50f, 30f, 18f, Oro); l.Circulo(50f, 30f, 7f, Oscuro);
                    break;
                case "combustible": l.Tri(50f, 58f, 34f, 27f, 66f, 27f, Verde); l.Circulo(50f, 22f, 18f, Verde); break;
                case "cupo": Figura(l, 40f, 6f, Gris); Figura(l, 60f, 10f, Blanco); break;
                case "reloj": l.Anillo(50f, 30f, 21f, 5f, Blanco); l.Linea(50f, 30f, 50f, 45f, 4f, Blanco); l.Linea(50f, 30f, 61f, 30f, 4f, Blanco); break;
                case "candado": l.Arco(50f, 34f, 11f, 5f, 0f, 180f, Gris); l.Caja(34f, 10f, 32f, 24f, Oro); l.Circulo(50f, 23f, 4f, Oscuro); break;
            }
        }

        static void Secuencia(Lapiz l, Color c)
        {
            l.Linea(28f, 14f, 50f, 44f, 4f, c); l.Linea(50f, 44f, 72f, 16f, 4f, c);
            l.Circulo(28f, 14f, 8f, c); l.Circulo(50f, 44f, 8f, c); l.Circulo(72f, 16f, 8f, c);
        }

        static void Mira(Lapiz l, float x, float y, float r, Color c)
        {
            l.Anillo(x, y, r * 0.75f, r * 0.2f, c);
            l.Linea(x, y + r, x, y + r * 0.35f, r * 0.2f, c); l.Linea(x, y - r, x, y - r * 0.35f, r * 0.2f, c);
            l.Linea(x - r, y, x - r * 0.35f, y, r * 0.2f, c); l.Linea(x + r, y, x + r * 0.35f, y, r * 0.2f, c);
        }

        public static void Escudo(Lapiz l, float x, float y, float k, Color c)
            => l.Poli(c, x - 20f * k, y + 24f * k, x + 20f * k, y + 24f * k, x + 18f * k, y - 6f * k, x, y - 25f * k, x - 18f * k, y - 6f * k);

        static void Figura(Lapiz l, float x, float y, Color c)
        {
            l.Poli(c, x - 11f, y, x - 9f, y + 26f, x + 9f, y + 26f, x + 11f, y);
            l.Circulo(x, y + 35f, 8.5f, c);
        }

        static void Unidad(Lapiz l, TipoDeUnidad t)
        {
            var f = RtsCatalogo.De(t);
            if (f.Vehiculo) { Vehiculo(l, t); return; }
            Figura(l, 42f, 6f, Azul);
            l.Arco(42f, 43f, 9f, 4f, 0f, 180f, Blanco);   // casco
            switch (t)
            {
                case TipoDeUnidad.Obrero: l.Caja(30f, 45f, 24f, 5f, Oro); l.Elipse(42f, 49f, 9f, 6f, Oro); l.Linea(60f, 10f, 68f, 38f, 4f, Gris); l.CajaGirada(69f, 40f, 18f, 9f, -16f, Blanco); return;
                case TipoDeUnidad.Francotirador: l.Linea(36f, 16f, 76f, 46f, 3.5f, Blanco); l.Anillo(60f, 39f, 4f, 2f, Oro); return;
                case TipoDeUnidad.Medico: Cruz(l, 66f, 24f, Rojo); return;
                case TipoDeUnidad.Ametrallador: l.Linea(36f, 20f, 76f, 30f, 8f, Blanco); l.Linea(66f, 27f, 62f, 8f, 3f, Blanco); l.Linea(66f, 27f, 74f, 8f, 3f, Blanco); return;
                case TipoDeUnidad.Granadero: l.Circulo(66f, 20f, 11f, Verde); l.Caja(62f, 30f, 8f, 7f, Gris); l.Linea(66f, 37f, 76f, 42f, 3f, Oro); return;
                case TipoDeUnidad.Escopetero: l.Linea(36f, 18f, 74f, 32f, 4f, Blanco); l.Linea(35f, 24f, 72f, 38f, 4f, Blanco); return;
                case TipoDeUnidad.Explorador: l.Anillo(59f, 26f, 7f, 4f, Oro); l.Anillo(74f, 26f, 7f, 4f, Oro); return;
                case TipoDeUnidad.Miliciano: l.Tri(32f, 30f, 52f, 30f, 42f, 20f, Rojo); l.Linea(58f, 8f, 70f, 40f, 4f, Gris); return;
                case TipoDeUnidad.Asalto: Galones(l, 66f, 18f); return;
                case TipoDeUnidad.Fusilero: l.Linea(36f, 16f, 70f, 40f, 5f, Blanco); return;
            }
            Familia(l, RtsCatalogo.FamiliaDe(f), (int)f.Clase);
        }

        // Los especialistas: la insignia de su familia, y puntos para distinguir entre hermanos (el nombre sale al pasar el raton).
        static void Familia(Lapiz l, FamiliaDeTropa familia, int clase)
        {
            switch (familia)
            {
                case FamiliaDeTropa.Apoyo: l.Caja(57f, 12f, 22f, 16f, Verde); l.Caja(62f, 28f, 12f, 5f, Gris); break;
                case FamiliaDeTropa.Asalto: Galones(l, 68f, 18f); break;
                case FamiliaDeTropa.Reconocimiento: l.Elipse(68f, 26f, 13f, 8f, Blanco); l.Circulo(68f, 26f, 5f, Oscuro); break;
                case FamiliaDeTropa.Ingenieros: l.Linea(60f, 12f, 72f, 32f, 6f, Oro); l.Arco(74f, 36f, 7f, 5f, -20f, 250f, Oro); break;
                case FamiliaDeTropa.Sanidad: Cruz(l, 68f, 24f, Rojo); break;
                case FamiliaDeTropa.Mando: l.Estrella(68f, 26f, 13f, Oro); break;
                case FamiliaDeTropa.Especiales: l.Poli(Oro, 68f, 40f, 79f, 26f, 68f, 12f, 57f, 26f); break;
                case FamiliaDeTropa.Tripulaciones: l.Anillo(68f, 24f, 10f, 5f, Blanco); l.Circulo(68f, 24f, 3f, Blanco); break;
                case FamiliaDeTropa.Irregulares: l.Tri(57f, 34f, 79f, 34f, 68f, 14f, Rojo); break;
                default: l.Linea(36f, 16f, 70f, 40f, 5f, Blanco); break;
            }
            for (int i = 0; i <= clase % 4; i++) l.Circulo(59f + i * 6f, 5f, 2.5f, Blanco);
        }

        static void Cruz(Lapiz l, float x, float y, Color c) { l.Caja(x - 4f, y - 12f, 8f, 24f, c); l.Caja(x - 12f, y - 4f, 24f, 8f, c); }
        static void Galones(Lapiz l, float x, float y)
        {
            for (int i = 0; i < 2; i++) { l.Linea(x - 11f, y + i * 11f, x, y + 9f + i * 11f, 5f, Oro); l.Linea(x, y + 9f + i * 11f, x + 11f, y + i * 11f, 5f, Oro); }
        }

        static void Vehiculo(Lapiz l, TipoDeUnidad t)
        {
            bool pesado = t == TipoDeUnidad.TanquePesado;
            if (t == TipoDeUnidad.Tanque || pesado)
            {
                l.Caja(24f, 8f, 52f, 13f, Gris); for (int i = 0; i < 4; i++) l.Circulo(30f + i * 13.5f, 14f, 5f, Oscuro);
                l.Caja(28f, 21f, 44f, pesado ? 13f : 10f, Azul);
                l.Caja(36f, 31f, pesado ? 24f : 20f, pesado ? 15f : 12f, Azul);
                l.Linea(54f, 39f, 82f, 39f, pesado ? 8f : 5f, Blanco);
                return;
            }
            l.Poli(Azul, 24f, 18f, 24f, 34f, 36f, 34f, 43f, 47f, 62f, 47f, 66f, 34f, 78f, 31f, 78f, 18f);
            l.Caja(45f, 35f, 14f, 9f, Oscuro);
            if (t == TipoDeUnidad.TodoterrenoBlindado) { Escudo(l, 68f, 42f, 0.45f, Oro); l.Linea(40f, 47f, 40f, 55f, 5f, Gris); }
            l.Circulo(36f, 16f, 9f, Blanco); l.Circulo(36f, 16f, 4f, Oscuro); l.Circulo(66f, 16f, 9f, Blanco); l.Circulo(66f, 16f, 4f, Oscuro);
        }
    }
}
