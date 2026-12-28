using UnityEngine;

namespace SP.Vida.Gente
{
    // Prendas comunes, por nombre en la columna 'prendas'. Las que cambian la silueta cambian de verdad el volumen; el color no cuenta.
    public static class Prendas
    {
        public static readonly string[] Todas =
        {
            "falda", "falda_larga", "vestido", "abrigo_largo", "chaqueta", "delantal", "chaleco", "capa", "capucha", "mochila", "bufanda", "faja",
            "casco", "casco_minero", "gorra", "gorra_atras", "boina", "gorro_lana", "sombrero_ala", "sombrero_paja", "sombrero_copa", "cofia", "gorro_chef",
            "turbante", "velo", "panuelo", "birrete", "vincha", "auriculares", "antiparras", "anteojos", "mascarilla",
            "pelo_corto", "pelo_largo", "rodete", "coleta", "trenzas", "rulos", "calvo", "barba", "bigote",
            "overol", "tirantes", "corbata", "cinturon", "hombreras", "rodilleras", "botas", "guantes", "shorts", "mangacorta",
            "salvavidas", "arnes", "riñonera", "cuello_alto", "venda_cabeza", "brazo_vendado", "pata_vendada"
        };

        public static void Vestir(CuerpoCivil c)
        {
            var pr = c.Ficha.Prendas;
            float H = c.H, g = c.Grosor, t = c.LTorso, w = c.AnchoTorso, d = c.ProfTorso, r = c.HCabeza * 0.5f, cad = c.AnchoCadera;
            bool conPelo = System.Array.IndexOf(pr, "calvo") < 0;
            bool peloPropio = false;
            foreach (var p in pr) if (p == "pelo_largo" || p == "rodete" || p == "coleta" || p == "trenzas" || p == "rulos") peloPropio = true;
            var negro = new Color(0.09f, 0.09f, 0.1f); var cuero = new Color(0.33f, 0.22f, 0.13f); var blanco = new Color(0.93f, 0.93f, 0.9f);

            if (conPelo)
            {
                c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cupula(r * 0.98f, 12, 3), c.Pelo, new Vector3(0f, r * 1.28f, -r * 0.06f), new Vector3(-12f, 0f, 0f), new Vector3(0.95f, 0.82f, 1.02f));
                if (!peloPropio) c.Caja(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 0.98f, -r * 0.7f), new Vector3(r * 1.5f, r * 0.85f, r * 0.5f), default, r * 0.18f);
            }

            foreach (var p in pr)
            {
                switch (p)
                {
                    case "falda": c.Cono(Hueso.Cadera, c.Pantalon, new Vector3(0f, -0.075f * H, 0f), cad * 0.82f, cad * 0.52f, 0.2f * H, default, 12); break;
                    case "falda_larga": c.Cono(Hueso.Cadera, c.Pantalon, new Vector3(0f, -c.LPierna * 0.38f, 0f), cad * 0.98f, cad * 0.52f, c.LPierna * 0.82f, default, 12); break;
                    case "vestido": c.Cono(Hueso.Cadera, c.Ropa, new Vector3(0f, -c.LPierna * 0.2f, 0f), cad * 1.0f, cad * 0.5f, c.LPierna * 0.52f, default, 12); break;
                    case "abrigo_largo":
                        c.Cono(Hueso.Cadera, c.Ropa, new Vector3(0f, -c.LPierna * 0.24f, -0.01f * H), cad * 0.84f, cad * 0.56f, c.LPierna * 0.58f, default, 10);
                        c.Caja(Hueso.Columna2, c.Ropa * 0.85f, new Vector3(0f, t * 0.44f, 0f), new Vector3(w * 1.06f, t * 0.14f, d * 1.18f), default, 0.012f * H);
                        break;
                    case "chaqueta":
                        c.Caja(Hueso.Columna2, c.Detalle, new Vector3(-w * 0.32f, t * 0.22f, d * 0.04f), new Vector3(w * 0.42f, t * 0.55f, d * 1.1f), default, 0.012f * H);
                        c.Caja(Hueso.Columna2, c.Detalle, new Vector3(w * 0.32f, t * 0.22f, d * 0.04f), new Vector3(w * 0.42f, t * 0.55f, d * 1.1f), default, 0.012f * H);
                        break;
                    case "delantal":
                        c.Caja(Hueso.Columna1, c.Detalle, new Vector3(0f, t * 0.35f, d * 0.52f), new Vector3(w * 0.68f, t * 0.7f, 0.016f * H), default, 0.004f);
                        c.Caja(Hueso.Cadera, c.Detalle, new Vector3(0f, -0.1f * H, d * 0.62f), new Vector3(cad * 1.15f, 0.26f * H, 0.016f * H), default, 0.004f);
                        c.Barra(Hueso.Columna2, c.Detalle, new Vector3(-w * 0.25f, t * 0.05f, d * 0.54f), new Vector3(-w * 0.1f, t * 0.5f, d * 0.4f), 0.006f * H);
                        c.Barra(Hueso.Columna2, c.Detalle, new Vector3(w * 0.25f, t * 0.05f, d * 0.54f), new Vector3(w * 0.1f, t * 0.5f, d * 0.4f), 0.006f * H);
                        break;
                    case "chaleco":
                        c.Caja(Hueso.Columna2, c.Detalle, new Vector3(0f, t * 0.2f, 0f), new Vector3(w * 1.1f, t * 0.5f, d * 1.22f), default, 0.015f * H);
                        c.Caja(Hueso.Columna1, c.Detalle, new Vector3(0f, t * 0.36f, 0f), new Vector3(w * 0.92f, t * 0.3f, d * 1.16f), default, 0.012f * H);
                        break;
                    case "capa":
                        c.Caja(Hueso.Columna2, c.Detalle, new Vector3(0f, -t * 0.12f, -d * 0.78f), new Vector3(w * 1.3f, t * 1.2f, 0.018f * H), new Vector3(8f, 0f, 0f), 0.005f);
                        c.Caja(Hueso.Cadera, c.Detalle, new Vector3(0f, -c.LPierna * 0.3f, -d * 1.1f), new Vector3(w * 1.45f, c.LPierna * 0.55f, 0.016f * H), new Vector3(10f, 0f, 0f), 0.005f);
                        break;
                    case "capucha":
                        c.Esfera(Hueso.Cabeza, c.Ropa * 0.9f, new Vector3(0f, r * 1.1f, -r * 0.34f), r * 1.16f, new Vector3(1.02f, 1.05f, 0.86f), 10);
                        c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.TroncoDeCono(r * 1.0f, 0.004f, r * 1.4f, 8), c.Ropa * 0.9f, new Vector3(0f, r * 1.3f, -r * 1.3f), new Vector3(-115f, 0f, 0f));
                        break;
                    case "mochila":
                        c.Caja(Hueso.Columna2, c.Detalle, new Vector3(0f, t * 0.05f, -d * 0.5f - 0.06f * H), new Vector3(w * 0.78f, t * 0.8f, 0.12f * H), default, 0.03f * H);
                        c.Caja(Hueso.Columna2, c.Detalle * 0.8f, new Vector3(0f, -t * 0.08f, -d * 0.5f - 0.125f * H), new Vector3(w * 0.5f, t * 0.34f, 0.04f * H), default, 0.012f * H);
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Columna2, c.Detalle * 0.7f, new Vector3(i * w * 0.3f, t * 0.5f, -d * 0.5f), new Vector3(i * w * 0.32f, t * 0.05f, d * 0.53f), 0.011f * H);
                        break;
                    case "bufanda":
                        c.Cono(Hueso.Cuello, c.Detalle, new Vector3(0f, c.LCuello * 0.3f, 0f), r * 0.82f, r * 0.62f, 0.042f * H);
                        c.Caja(Hueso.Columna2, c.Detalle, new Vector3(w * 0.16f, t * 0.22f, d * 0.6f), new Vector3(0.05f * H, t * 0.55f, 0.025f * H), default, 0.006f * H);
                        break;
                    case "faja": c.Caja(Hueso.Cadera, c.Detalle, new Vector3(0f, 0.065f * H, 0f), new Vector3(cad * 1.12f, 0.07f * H, d * 1.14f), default, 0.015f * H); break;
                    case "cinturon":
                        c.Caja(Hueso.Cadera, cuero, new Vector3(0f, 0.055f * H, 0f), new Vector3(cad * 1.1f, 0.03f * H, d * 1.08f));
                        c.Caja(Hueso.Cadera, cuero * 0.8f, new Vector3(cad * 0.6f, 0.005f * H, 0f), new Vector3(0.05f * H, 0.1f * H, d * 0.7f), default, 0.01f * H);
                        c.Caja(Hueso.Cadera, cuero * 0.8f, new Vector3(-cad * 0.6f, 0.015f * H, 0f), new Vector3(0.045f * H, 0.08f * H, d * 0.6f), default, 0.01f * H);
                        break;
                    case "casco":
                        c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cupula(r * 1.2f, 12, 3), c.Detalle, new Vector3(0f, r * 1.42f, 0f), default, new Vector3(1f, 0.92f, 1.06f));
                        c.Cilindro(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.42f, r * 0.1f), r * 1.36f, r * 0.14f, default, 12);
                        break;
                    case "casco_minero":
                        c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cupula(r * 1.18f, 12, 3), c.Detalle, new Vector3(0f, r * 1.42f, 0f));
                        c.Cilindro(Hueso.Cabeza, negro, new Vector3(0f, r * 1.75f, r * 1.12f), r * 0.3f, r * 0.34f, new Vector3(90f, 0f, 0f), 8);
                        c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cilindro(r * 0.22f, r * 0.08f, 8), blanco, new Vector3(0f, r * 1.75f, r * 1.32f), new Vector3(90f, 0f, 0f), null, true);
                        break;
                    case "gorra":
                    case "gorra_atras":
                        {
                            float s = p == "gorra" ? 1f : -1f;
                            c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cupula(r * 1.04f, 10, 3), c.Detalle, new Vector3(0f, r * 1.5f, 0f), default, new Vector3(1f, 0.75f, 1.02f));
                            c.Caja(Hueso.Cabeza, c.Detalle * 0.8f, new Vector3(0f, r * 1.52f, s * r * 1.3f), new Vector3(r * 1.1f, r * 0.1f, r * 0.9f), default, r * 0.03f);
                            break;
                        }
                    case "boina": c.Esfera(Hueso.Cabeza, c.Detalle, new Vector3(r * 0.22f, r * 1.85f, 0f), r * 1.12f, new Vector3(1.08f, 0.34f, 1f), 10); break;
                    case "gorro_lana":
                        c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cupula(r * 1.06f, 10, 3), c.Detalle, new Vector3(0f, r * 1.42f, -r * 0.05f), default, new Vector3(1f, 1.1f, 1f));
                        c.Cilindro(Hueso.Cabeza, c.Detalle * 0.8f, new Vector3(0f, r * 1.46f, -r * 0.05f), r * 1.1f, r * 0.26f, default, 10);
                        c.Esfera(Hueso.Cabeza, blanco, new Vector3(0f, r * 2.64f, -r * 0.05f), r * 0.3f, null, 8);
                        break;
                    case "sombrero_ala":
                        c.Cilindro(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.56f, 0f), r * 1.7f, r * 0.12f, default, 14);
                        c.Cono(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.98f, 0f), r * 1.0f, r * 0.82f, r * 0.8f, default, 12);
                        break;
                    case "sombrero_paja":
                        {
                            var paja = new Color(0.84f, 0.7f, 0.36f);
                            c.Cono(Hueso.Cabeza, paja, new Vector3(0f, r * 1.62f, 0f), r * 2.4f, r * 1.0f, r * 0.34f, default, 14);
                            c.Pieza(Hueso.Cabeza, SP.Enemigos.MallaProcedural.Cupula(r * 0.98f, 12, 3), paja * 0.9f, new Vector3(0f, r * 1.76f, 0f), default, new Vector3(1f, 0.8f, 1f));
                            break;
                        }
                    case "sombrero_copa":
                        c.Cilindro(Hueso.Cabeza, negro, new Vector3(0f, r * 1.62f, 0f), r * 1.45f, r * 0.12f, default, 14);
                        c.Cilindro(Hueso.Cabeza, negro, new Vector3(0f, r * 2.4f, 0f), r * 0.86f, r * 1.5f, default, 12);
                        break;
                    case "cofia":
                        c.Caja(Hueso.Cabeza, blanco, new Vector3(0f, r * 2.02f, r * 0.05f), new Vector3(r * 1.45f, r * 0.5f, r * 1.0f), default, r * 0.14f);
                        c.Caja(Hueso.Cabeza, new Color(0.8f, 0.1f, 0.1f), new Vector3(0f, r * 2.05f, r * 0.58f), new Vector3(r * 0.14f, r * 0.34f, r * 0.04f));
                        c.Caja(Hueso.Cabeza, new Color(0.8f, 0.1f, 0.1f), new Vector3(0f, r * 2.05f, r * 0.58f), new Vector3(r * 0.34f, r * 0.14f, r * 0.04f));
                        break;
                    case "gorro_chef":
                        c.Cilindro(Hueso.Cabeza, blanco, new Vector3(0f, r * 2.05f, 0f), r * 0.82f, r * 0.9f, default, 12);
                        c.Esfera(Hueso.Cabeza, blanco, new Vector3(0f, r * 2.72f, 0f), r * 1.05f, new Vector3(1.05f, 0.66f, 1.05f), 10);
                        break;
                    case "turbante":
                        c.Esfera(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.7f, -r * 0.08f), r * 1.14f, new Vector3(1.08f, 0.7f, 1.08f), 12);
                        c.Aro(Hueso.Cabeza, c.Detalle * 0.75f, new Vector3(0f, r * 1.62f, -r * 0.05f), r * 1.14f, r * 0.2f, new Vector3(-10f, 0f, 8f));
                        break;
                    case "velo":
                        c.Esfera(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.28f, -r * 0.22f), r * 1.14f, new Vector3(1.02f, 1.06f, 0.9f), 12);
                        c.Cono(Hueso.Cuello, c.Detalle, new Vector3(0f, -0.02f * H, -r * 0.4f), r * 1.7f, r * 0.9f, c.LCuello + r * 1.5f);
                        break;
                    case "panuelo":
                        c.Esfera(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.4f, -r * 0.14f), r * 1.06f, new Vector3(1.02f, 0.88f, 1f), 10);
                        c.Caja(Hueso.Cabeza, c.Detalle * 0.85f, new Vector3(0f, r * 0.8f, -r * 1.2f), new Vector3(r * 0.45f, r * 0.8f, r * 0.2f), new Vector3(20f, 0f, 0f), r * 0.06f);
                        break;
                    case "birrete":
                        c.Cilindro(Hueso.Cabeza, negro, new Vector3(0f, r * 1.8f, 0f), r * 0.92f, r * 0.45f, default, 10);
                        c.Caja(Hueso.Cabeza, negro, new Vector3(0f, r * 2.08f, 0f), new Vector3(r * 2.5f, r * 0.12f, r * 2.5f), new Vector3(0f, 45f, 0f));
                        c.Barra(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 2.15f, 0f), new Vector3(r * 1.3f, r * 1.3f, 0f), r * 0.05f);
                        break;
                    case "vincha": c.Aro(Hueso.Cabeza, c.Detalle, new Vector3(0f, r * 1.42f, 0f), r * 0.94f, r * 0.18f, new Vector3(-10f, 0f, 0f)); break;
                    case "auriculares":
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Cabeza, c.Detalle, new Vector3(i * r * 1.02f, r, 0f), r * 0.45f, r * 0.34f, new Vector3(0f, 0f, 90f), 10);
                        c.Barra(Hueso.Cabeza, negro, new Vector3(-r * 1.02f, r * 1.3f, 0f), new Vector3(0f, r * 2.24f, 0f), r * 0.09f);
                        c.Barra(Hueso.Cabeza, negro, new Vector3(r * 1.02f, r * 1.3f, 0f), new Vector3(0f, r * 2.24f, 0f), r * 0.09f);
                        break;
                    case "antiparras":
                        c.Aro(Hueso.Cabeza, negro, new Vector3(0f, r * 1.5f, 0f), r * 0.97f, r * 0.12f);
                        for (int i = -1; i <= 1; i += 2) c.Cilindro(Hueso.Cabeza, new Color(0.3f, 0.7f, 0.8f), new Vector3(i * r * 0.33f, r * 1.52f, r * 0.9f), r * 0.26f, r * 0.18f, new Vector3(90f, 0f, 0f), 8);
                        break;
                    case "anteojos":
                        for (int i = -1; i <= 1; i += 2) c.Aro(Hueso.Cabeza, negro, new Vector3(i * r * 0.33f, r * 1.08f, r * 0.98f), r * 0.23f, r * 0.06f, new Vector3(90f, 0f, 0f));
                        c.Caja(Hueso.Cabeza, negro, new Vector3(0f, r * 1.1f, r * 0.98f), new Vector3(r * 0.2f, r * 0.04f, r * 0.04f));
                        break;
                    case "mascarilla": c.Caja(Hueso.Cabeza, new Color(0.7f, 0.86f, 0.9f), new Vector3(0f, r * 0.62f, r * 0.84f), new Vector3(r * 0.98f, r * 0.58f, r * 0.22f), default, r * 0.07f); break;
                    case "pelo_largo": c.Caja(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 0.45f, -r * 0.72f), new Vector3(r * 1.85f, r * 2.1f, r * 0.55f), default, r * 0.22f); break;
                    case "rodete": c.Esfera(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 1.55f, -r * 1.12f), r * 0.55f, null, 10); break;
                    case "coleta":
                        c.Esfera(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 1.6f, -r * 0.98f), r * 0.32f, null, 8);
                        c.Capsula(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 0.75f, -r * 1.32f), r * 0.27f, r * 1.8f, new Vector3(18f, 0f, 0f));
                        break;
                    case "trenzas":
                        for (int i = -1; i <= 1; i += 2)
                            for (int k = 0; k < 4; k++) c.Esfera(Hueso.Cabeza, c.Pelo, new Vector3(i * r * (0.92f + k * 0.04f), r * (0.75f - k * 0.38f), -r * 0.25f), r * (0.27f - k * 0.025f), null, 8);
                        break;
                    case "rulos":
                        for (int k = 0; k < 9; k++)
                        {
                            float a = k * 2.4f, h = 1.55f + (k % 3) * 0.2f;
                            c.Esfera(Hueso.Cabeza, c.Pelo, new Vector3(Mathf.Cos(a) * r * 0.82f, r * h, Mathf.Sin(a) * r * 0.7f - r * 0.2f), r * 0.42f, null, 8);
                        }
                        break;
                    case "barba":
                        c.Caja(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 0.25f, r * 0.55f), new Vector3(r * 1.2f, r * 0.78f, r * 0.62f), default, r * 0.22f);
                        break;
                    case "bigote": c.Caja(Hueso.Cabeza, c.Pelo, new Vector3(0f, r * 0.66f, r * 0.9f), new Vector3(r * 0.66f, r * 0.15f, r * 0.14f), default, r * 0.04f); break;
                    case "overol":
                        c.Caja(Hueso.Columna1, c.Pantalon, new Vector3(0f, t * 0.3f, 0f), new Vector3(w * 0.98f, t * 0.5f, d * 1.08f), default, 0.015f * H);
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Columna2, c.Pantalon, new Vector3(i * w * 0.24f, 0f, d * 0.55f), new Vector3(i * w * 0.3f, t * 0.52f, 0f), 0.012f * H);
                        break;
                    case "tirantes":
                        for (int i = -1; i <= 1; i += 2) { c.Barra(Hueso.Columna2, c.Detalle, new Vector3(i * w * 0.22f, -t * 0.4f, d * 0.52f), new Vector3(i * w * 0.28f, t * 0.52f, d * 0.2f), 0.008f * H); c.Barra(Hueso.Columna2, c.Detalle, new Vector3(i * w * 0.28f, t * 0.52f, -d * 0.2f), new Vector3(0f, -t * 0.4f, -d * 0.52f), 0.008f * H); }
                        break;
                    case "corbata": c.Caja(Hueso.Columna2, c.Detalle, new Vector3(0f, t * 0.18f, d * 0.53f), new Vector3(0.035f * H, t * 0.55f, 0.012f * H), default, 0.004f); break;
                    case "salvavidas":
                        c.Aro(Hueso.Columna2, new Color(1f, 0.45f, 0.05f), new Vector3(0f, t * 0.05f, 0f), w * 0.66f, 0.075f * H);
                        break;
                    case "arnes":
                        c.Aro(Hueso.Cadera, c.Detalle, new Vector3(0f, 0.05f * H, 0f), cad * 0.68f, 0.03f * H);
                        for (int i = -1; i <= 1; i += 2) c.Barra(Hueso.Columna2, c.Detalle, new Vector3(i * w * 0.35f, t * 0.5f, d * 0.3f), new Vector3(-i * w * 0.3f, -t * 0.4f, d * 0.55f), 0.012f * H);
                        break;
                    case "riñonera": c.Caja(Hueso.Cadera, c.Detalle, new Vector3(0f, 0.045f * H, d * 0.62f), new Vector3(cad * 0.75f, 0.08f * H, 0.07f * H), default, 0.02f * H); break;
                    case "cuello_alto": c.Cilindro(Hueso.Cuello, c.Ropa, new Vector3(0f, c.LCuello * 0.35f, 0f), 0.036f * H * g, c.LCuello * 0.9f, default, 10); break;
                    case "venda_cabeza":
                        c.Cilindro(Hueso.Cabeza, blanco, new Vector3(0f, r * 1.48f, 0f), r * 0.98f, r * 0.42f, new Vector3(0f, 0f, 12f), 12);
                        c.Caja(Hueso.Cabeza, new Color(0.65f, 0.08f, 0.06f), new Vector3(r * 0.42f, r * 1.55f, r * 0.94f), new Vector3(r * 0.34f, r * 0.24f, r * 0.08f));
                        break;
                    case "brazo_vendado":
                        c.Cilindro(Hueso.AnteI, blanco, new Vector3(0f, -c.LAntebrazo * 0.5f, 0f), 0.028f * H * g, c.LAntebrazo * 0.75f);
                        c.Barra(Hueso.Columna2, blanco, new Vector3(-w * 0.45f, -t * 0.02f, d * 0.55f), new Vector3(w * 0.2f, t * 0.52f, d * 0.3f), 0.012f * H);
                        break;
                    case "pata_vendada": c.Cilindro(Hueso.CanillaD, blanco, new Vector3(0f, -c.LCanilla * 0.4f, 0f), 0.038f * H * g, c.LCanilla * 0.55f); break;
                    case "mangacorta": case "shorts": case "botas": case "guantes": case "rodilleras": case "hombreras": case "calvo": case "pelo_corto": break;   // las resuelve el cuerpo base
                    default: throw new System.ArgumentException(c.Ficha.Id + ": prenda desconocida " + p);
                }
            }
        }
    }
}
