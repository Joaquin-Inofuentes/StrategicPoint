using UnityEngine;

namespace SP.Moba
{
    public enum Bando { Aurora = 0, Ceniza = 1, Neutral = 2 }
    public enum TipoDeUnidad { Heroe, Tropa, Torre, Nucleo, Monstruo, Ingenio }
    public enum Dificultad { Facil = 0, Normal = 1, Dificil = 2 }
    public enum FormaDeHabilidad { Proyectil, ZonaEnPunto, ZonaPropia, Salto, SobreEnemigo, CurarAliado, Mejora, Trampa, Torreta, Canje, Barrera, LlamarTren, Senuelo, Revelar }

    // Una habilidad es datos sobre unas pocas formas; los numeros crecen con el rango (1..4, la definitiva 1..3).
    public sealed class Habilidad
    {
        public string Nombre, Descripcion;
        public FormaDeHabilidad Forma;
        public float Espera, Mana, Alcance, Radio;
        public float Dano, DanoPorRango, DanoPorPoder = 0.7f, DanoPorAtaque;
        public float Aturde, Inmoviliza, Lentitud, DuracionLentitud, Empuje, Atrae;
        public float Demora, Duracion, Curacion, Escudo, Velocidad, Cadencia, Fuerza, Armadura;
        public float Ejecuta;          // dano extra = Ejecuta * vida que le falta al objetivo
        public int Saltos;             // rebotes a otros enemigos
        public bool Perfora, AlEquipo;
        public float ALaVia;           // metros que corre al golpeado hacia las vias
        public float Marca;            // segundos en que el golpeado recibe 20 % mas
        public float Quieto;           // quien la usa queda plantado
        public float AlcanceExtra;     // alcance de ataque mientras dura la mejora
        public float EscudoPorEnemigo; // escudo por cada enemigo cercano
        public float Bulto;            // segundos que queda un bulto que corta el paso
        public bool Voltea, Cerco;     // tira al objetivo a la espalda / rodea con contenedores
    }

    public sealed class Heroe
    {
        public string Nombre, Rol, Frase;
        public Color Color;
        public float Vida, VidaPorNivel, Mana, Ataque, AtaquePorNivel, Alcance, Periodo, Velocidad, Armadura;
        public bool Distancia => Alcance > 4f;
        public Habilidad[] Habilidades;   // Q, W, E, R
        public int[] Compras;             // objetos en orden de compra de los bots
    }

    public sealed class Objeto
    {
        public string Nombre, Descripcion;
        public int Precio;
        public float Ataque, Poder, Vida, Mana, Armadura, Velocidad, Cadencia, Robo, Recarga, RegenMana;
    }

    public static class DatosMoba
    {
        public const int NivelMaximo = 15, Casillas = 6, PorEquipo = 3;
        public static readonly string[] NombresDeBando = { "AURORA", "CENIZA", "CHATARREROS" };
        public static readonly Color[] ColoresDeBando = { new Color(0.22f, 0.62f, 1f), new Color(1f, 0.33f, 0.24f), new Color(0.85f, 0.75f, 0.35f) };

        public static readonly Objeto[] Objetos =
        {
            new Objeto { Nombre = "Hoja de recluta", Precio = 450, Ataque = 18, Descripcion = "+18 ataque" },
            new Objeto { Nombre = "Filo del alba", Precio = 1500, Ataque = 55, Descripcion = "+55 ataque" },
            new Objeto { Nombre = "Cristal de foco", Precio = 450, Poder = 28, Descripcion = "+28 poder" },
            new Objeto { Nombre = "Cetro de ascuas", Precio = 1500, Poder = 85, Descripcion = "+85 poder" },
            new Objeto { Nombre = "Botas de marcha", Precio = 350, Velocidad = 1.1f, Descripcion = "+1.1 velocidad" },
            new Objeto { Nombre = "Cota remachada", Precio = 500, Armadura = 25, Descripcion = "+25 armadura" },
            new Objeto { Nombre = "Coraza de basalto", Precio = 1400, Armadura = 45, Vida = 350, Descripcion = "+45 armadura, +350 vida" },
            new Objeto { Nombre = "Corazon de roble", Precio = 550, Vida = 260, Descripcion = "+260 vida" },
            new Objeto { Nombre = "Gema de marea", Precio = 500, Mana = 220, RegenMana = 3, Descripcion = "+220 mana, +3 mana/s" },
            new Objeto { Nombre = "Guantes de viento", Precio = 900, Cadencia = 0.35f, Ataque = 10, Descripcion = "+35% cadencia, +10 ataque" },
            new Objeto { Nombre = "Colmillo gris", Precio = 1100, Robo = 0.15f, Ataque = 22, Descripcion = "15% robo de vida, +22 ataque" },
            new Objeto { Nombre = "Reloj de arena rota", Precio = 1100, Recarga = 0.2f, Poder = 30, Mana = 150, Descripcion = "-20% recarga, +30 poder" },
        };

        static Habilidad H(string nombre, FormaDeHabilidad forma, float espera, float mana, float alcance, float radio, float dano, float porRango, string descripcion)
            => new Habilidad { Nombre = nombre, Forma = forma, Espera = espera, Mana = mana, Alcance = alcance, Radio = radio, Dano = dano, DanoPorRango = porRango, Descripcion = descripcion };

        static Habilidad Con(Habilidad h, System.Action<Habilidad> f) { f(h); return h; }

        public static readonly Heroe[] Heroes =
        {
            new Heroe { Nombre = "Brasa", Rol = "Maga de fuego", Frase = "Todo arde a su tiempo.", Color = new Color(1f, 0.5f, 0.12f),
                Vida = 560, VidaPorNivel = 82, Mana = 420, Ataque = 46, AtaquePorNivel = 2.6f, Alcance = 9f, Periodo = 1.2f, Velocidad = 5.8f, Armadura = 16,
                Compras = new[] { 2, 4, 3, 11, 3, 7, 3 },
                Habilidades = new[] {
                    H("Bola ignea", FormaDeHabilidad.Proyectil, 6, 55, 14, 1f, 100, 50, "Proyectil que dana al primer enemigo."),
                    H("Charco de magma", FormaDeHabilidad.ZonaEnPunto, 11, 80, 11, 3.2f, 24, 12, "Zona que quema durante 3 s."),
                    Con(H("Paso de chispa", FormaDeHabilidad.Salto, 14, 60, 8, 2f, 40, 20, "Se desplaza y chamusca al llegar."), h => h.DanoPorPoder = 0.3f),
                    Con(H("Lluvia de brasas", FormaDeHabilidad.ZonaEnPunto, 60, 140, 14, 6f, 260, 130, "Tras 1 s cae fuego en un area grande."), h => { h.Demora = 1f; h.DanoPorPoder = 1f; }) } },
            new Heroe { Nombre = "Muralla", Rol = "Vanguardia", Frase = "Nadie pasa.", Color = new Color(0.55f, 0.66f, 0.72f),
                Vida = 780, VidaPorNivel = 118, Mana = 300, Ataque = 58, AtaquePorNivel = 3.4f, Alcance = 2.6f, Periodo = 1.15f, Velocidad = 5.95f, Armadura = 32,
                Compras = new[] { 7, 4, 6, 5, 6, 0, 1 },
                Habilidades = new[] {
                    Con(H("Golpe de escudo", FormaDeHabilidad.SobreEnemigo, 9, 45, 3.5f, 0, 60, 30, "Golpea y aturde a un enemigo."), h => h.Aturde = 1f),
                    Con(H("Juramento", FormaDeHabilidad.Mejora, 14, 50, 0, 0, 0, 0, "Gana un escudo y armadura."), h => { h.Escudo = 110; h.Armadura = 20; h.Duracion = 4f; }),
                    Con(H("Embestida", FormaDeHabilidad.Salto, 13, 55, 9, 3f, 60, 30, "Carga y empuja a quienes alcanza."), h => h.Empuje = 3f),
                    Con(H("Sacudida", FormaDeHabilidad.ZonaPropia, 70, 100, 0, 7f, 150, 90, "Golpea el piso y a los 0.8 s aturde alrededor."), h => { h.Aturde = 1.6f; h.Demora = 0.8f; }) } },
            new Heroe { Nombre = "Lince", Rol = "Cazadora", Frase = "Ni la vas a oir.", Color = new Color(0.62f, 0.35f, 0.85f),
                Vida = 600, VidaPorNivel = 86, Mana = 320, Ataque = 50, AtaquePorNivel = 2.6f, Alcance = 2.6f, Periodo = 0.95f, Velocidad = 5.8f, Armadura = 22,
                Compras = new[] { 0, 4, 1, 10, 1, 7, 9 },
                Habilidades = new[] {
                    Con(H("Zarpazo", FormaDeHabilidad.SobreEnemigo, 6, 40, 3.5f, 0, 50, 30, "Corte que suma parte del ataque."), h => h.DanoPorAtaque = 0.9f),
                    Con(H("Velo", FormaDeHabilidad.Mejora, 15, 50, 0, 0, 0, 0, "Corre y pega mas fuerte por 3 s."), h => { h.Velocidad = 2.5f; h.Fuerza = 0.35f; h.Duracion = 3f; }),
                    Con(H("Salto felino", FormaDeHabilidad.Salto, 11, 45, 9, 2.5f, 40, 25, "Salta sobre la presa y la frena."), h => { h.Lentitud = 0.4f; h.DuracionLentitud = 1.5f; h.DanoPorAtaque = 0.4f; }),
                    Con(H("Sentencia", FormaDeHabilidad.SobreEnemigo, 55, 90, 6f, 0, 180, 110, "Remata: mas dano cuanto menos vida queda."), h => { h.Ejecuta = 0.18f; h.DanoPorAtaque = 0.8f; }) } },
            new Heroe { Nombre = "Vigia", Rol = "Tirador", Frase = "Desde aca veo todo.", Color = new Color(0.35f, 0.75f, 0.35f),
                Vida = 500, VidaPorNivel = 72, Mana = 320, Ataque = 49, AtaquePorNivel = 2.7f, Alcance = 8.5f, Periodo = 1.0f, Velocidad = 5.45f, Armadura = 16,
                Compras = new[] { 0, 4, 9, 1, 10, 1, 7 },
                Habilidades = new[] {
                    Con(H("Bengala marcadora", FormaDeHabilidad.Proyectil, 9, 50, 13, 1f, 55, 35, "Marca: el equipo le pega 15% mas."), h => { h.Marca = 3f; h.DanoPorAtaque = 0.6f; h.DanoPorPoder = 0; }),
                    Con(H("Senuelo de lata", FormaDeHabilidad.Senuelo, 22, 45, 8, 0, 0, 0, "Un muneco que torres y tropas atacan."), h => h.Duracion = 3f),
                    Con(H("Apostarse", FormaDeHabilidad.Mejora, 14, 35, 0, 0, 0, 0, "Se planta: mas alcance y dano."), h => { h.Quieto = 2.5f; h.AlcanceExtra = 3f; h.Fuerza = 0.15f; h.Duracion = 2.5f; }),
                    Con(H("Reflector del patio", FormaDeHabilidad.Revelar, 90, 100, 0, 0, 0, 0, "Muestra y marca a los heroes rivales."), h => { h.Duracion = 5f; h.Marca = 3f; }) } },
            new Heroe { Nombre = "Savia", Rol = "Curadora", Frase = "Volve a ponerte de pie.", Color = new Color(0.2f, 0.85f, 0.62f),
                Vida = 620, VidaPorNivel = 94, Mana = 460, Ataque = 60, AtaquePorNivel = 3.6f, Alcance = 8.5f, Periodo = 1.2f, Velocidad = 6.15f, Armadura = 20,
                Compras = new[] { 8, 4, 2, 11, 3, 7, 6 },
                Habilidades = new[] {
                    Con(H("Brote", FormaDeHabilidad.CurarAliado, 8, 70, 10, 0, 0, 0, "Cura al aliado mas herido."), h => h.Curacion = 120),
                    Con(H("Raices", FormaDeHabilidad.ZonaEnPunto, 13, 70, 11, 3f, 60, 30, "Inmoviliza en un area."), h => { h.Demora = 0.8f; h.Inmoviliza = 1.3f; }),
                    Con(H("Polen ligero", FormaDeHabilidad.Mejora, 16, 60, 0, 7f, 0, 0, "Acelera y protege a los aliados cercanos."), h => { h.AlEquipo = true; h.Velocidad = 1.8f; h.Escudo = 50; h.Duracion = 3f; }),
                    Con(H("Floracion", FormaDeHabilidad.Mejora, 75, 150, 0, 11f, 0, 0, "Gran curacion y escudo para el equipo."), h => { h.AlEquipo = true; h.Curacion = 200; h.Escudo = 120; h.Duracion = 4f; }) } },
            new Heroe { Nombre = "Aguja", Rol = "Guardavia", Frase = "El tren pasa cuando yo digo.", Color = new Color(0.95f, 0.75f, 0.15f),
                Vida = 760, VidaPorNivel = 114, Mana = 400, Ataque = 66, AtaquePorNivel = 4.1f, Alcance = 8f, Periodo = 1.15f, Velocidad = 6.3f, Armadura = 26,
                Compras = new[] { 2, 4, 11, 3, 7, 3, 6 },
                Habilidades = new[] {
                    Con(H("Banderazo", FormaDeHabilidad.Proyectil, 8, 60, 12, 1f, 100, 55, "Golpea y corre al rival hacia las vias."), h => { h.ALaVia = 4f; h.Aturde = 0.4f; }),
                    Con(H("Cambio de agujas", FormaDeHabilidad.Canje, 14, 65, 8, 0, 90, 45, "Cambia de lugar con un enemigo."), h => { h.Lentitud = 0.3f; h.DuracionLentitud = 1.5f; }),
                    Con(H("Barrera baja", FormaDeHabilidad.Barrera, 15, 60, 9, 2.5f, 0, 0, "Corta el paso a los rivales."), h => h.Duracion = 3.5f),
                    H("Expreso fuera de hora", FormaDeHabilidad.LlamarTren, 80, 140, 0, 0, 0, 0, "Llama al tren: pasa en 4 s y arrolla a todos.") } },
            new Heroe { Nombre = "Lastre", Rol = "Estibador", Frase = "Pesa menos de lo que parece.", Color = new Color(0.15f, 0.55f, 0.6f),
                Vida = 860, VidaPorNivel = 130, Mana = 340, Ataque = 68, AtaquePorNivel = 4.2f, Alcance = 2.8f, Periodo = 1.25f, Velocidad = 6.2f, Armadura = 30,
                Compras = new[] { 7, 4, 5, 6, 8, 6, 3 },
                Habilidades = new[] {
                    Con(H("Lanzar bulto", FormaDeHabilidad.ZonaEnPunto, 11, 60, 10, 2.2f, 110, 55, "Arroja un cajon que queda cortando el paso."), h => { h.Demora = 0.8f; h.Bulto = 3f; }),
                    Con(H("Por sobre el hombro", FormaDeHabilidad.SobreEnemigo, 12, 55, 3.5f, 0, 60, 30, "Tira al enemigo a su espalda."), h => { h.Voltea = true; h.Aturde = 0.5f; }),
                    Con(H("Contrapeso", FormaDeHabilidad.Mejora, 16, 50, 0, 6f, 0, 0, "Mas escudo cuantos mas lo rodean."), h => { h.Escudo = 60; h.EscudoPorEnemigo = 40; h.Duracion = 4f; }),
                    Con(H("Cerco de contenedores", FormaDeHabilidad.ZonaPropia, 70, 120, 0, 6f, 130, 80, "Encierra a quienes tiene cerca."), h => { h.Demora = 0.8f; h.Cerco = true; h.Duracion = 0f; }) } },
            new Heroe { Nombre = "Fragua", Rol = "Ingeniera", Frase = "Lo arme anoche. Probalo.", Color = new Color(0.8f, 0.32f, 0.45f),
                Vida = 640, VidaPorNivel = 95, Mana = 360, Ataque = 54, AtaquePorNivel = 3.3f, Alcance = 6.5f, Periodo = 1.1f, Velocidad = 5.8f, Armadura = 24,
                Compras = new[] { 2, 4, 9, 3, 7, 1, 6 },
                Habilidades = new[] {
                    Con(H("Maza voladora", FormaDeHabilidad.Proyectil, 9, 55, 11, 1.1f, 70, 40, "Lanza la maza y aturde."), h => h.Aturde = 0.8f),
                    Con(H("Centinela", FormaDeHabilidad.Torreta, 18, 80, 6, 8f, 24, 12, "Arma una torreta por 20 s."), h => { h.Duracion = 20f; h.DanoPorPoder = 0.2f; }),
                    Con(H("Sobrecarga", FormaDeHabilidad.Mejora, 15, 55, 0, 0, 0, 0, "Mas cadencia y ataque."), h => { h.Cadencia = 0.45f; h.Fuerza = 0.2f; h.Duracion = 4f; }),
                    Con(H("Salva de mortero", FormaDeHabilidad.ZonaEnPunto, 65, 130, 18, 6f, 110, 60, "Tres impactos en el area."), h => { h.Demora = 1f; h.Duracion = 1.6f; h.DanoPorPoder = 0.5f; h.Lentitud = 0.3f; h.DuracionLentitud = 1f; }) } },
        };
    }
}
