using UnityEngine;

namespace SP.Moba
{
    public enum Bando { Aurora = 0, Ceniza = 1, Neutral = 2 }
    public enum TipoDeUnidad { Heroe, Tropa, Torre, Nucleo, Monstruo, Ingenio }
    public enum Dificultad { Facil = 0, Normal = 1, Dificil = 2 }
    public enum FormaDeHabilidad { Proyectil, ZonaEnPunto, ZonaPropia, Salto, SobreEnemigo, CurarAliado, Mejora, Trampa, Torreta }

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
        public const int NivelMaximo = 15, Casillas = 6;
        public static readonly string[] NombresDeBando = { "AURORA", "CENIZA", "SELVA" };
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
                    H("Bola ignea", FormaDeHabilidad.Proyectil, 6, 55, 14, 1f, 85, 45, "Proyectil que dana al primer enemigo."),
                    H("Charco de magma", FormaDeHabilidad.ZonaEnPunto, 11, 80, 11, 3.2f, 24, 12, "Zona que quema durante 3 s."),
                    Con(H("Paso de chispa", FormaDeHabilidad.Salto, 14, 60, 8, 2f, 40, 20, "Se desplaza y chamusca al llegar."), h => h.DanoPorPoder = 0.3f),
                    Con(H("Lluvia de brasas", FormaDeHabilidad.ZonaEnPunto, 60, 140, 14, 6f, 260, 130, "Tras 1 s cae fuego en un area grande."), h => { h.Demora = 1f; h.DanoPorPoder = 1f; }) } },
            new Heroe { Nombre = "Muralla", Rol = "Vanguardia", Frase = "Nadie pasa.", Color = new Color(0.55f, 0.66f, 0.72f),
                Vida = 780, VidaPorNivel = 118, Mana = 300, Ataque = 58, AtaquePorNivel = 3.4f, Alcance = 2.6f, Periodo = 1.15f, Velocidad = 5.7f, Armadura = 32,
                Compras = new[] { 7, 4, 6, 5, 6, 0, 1 },
                Habilidades = new[] {
                    Con(H("Golpe de escudo", FormaDeHabilidad.SobreEnemigo, 9, 45, 3.5f, 0, 60, 30, "Golpea y aturde a un enemigo."), h => h.Aturde = 1f),
                    Con(H("Juramento", FormaDeHabilidad.Mejora, 14, 50, 0, 0, 0, 0, "Gana un escudo y armadura."), h => { h.Escudo = 110; h.Armadura = 20; h.Duracion = 4f; }),
                    Con(H("Embestida", FormaDeHabilidad.Salto, 13, 55, 9, 3f, 60, 30, "Carga y empuja a quienes alcanza."), h => h.Empuje = 3f),
                    Con(H("Sacudida", FormaDeHabilidad.ZonaPropia, 70, 100, 0, 7f, 150, 90, "Aturde a todos alrededor."), h => h.Aturde = 1.6f) } },
            new Heroe { Nombre = "Lince", Rol = "Cazadora", Frase = "Ni la vas a oir.", Color = new Color(0.62f, 0.35f, 0.85f),
                Vida = 620, VidaPorNivel = 92, Mana = 320, Ataque = 66, AtaquePorNivel = 4.2f, Alcance = 2.6f, Periodo = 0.95f, Velocidad = 6.4f, Armadura = 22,
                Compras = new[] { 0, 4, 1, 10, 1, 7, 9 },
                Habilidades = new[] {
                    Con(H("Zarpazo", FormaDeHabilidad.SobreEnemigo, 6, 40, 3.5f, 0, 50, 30, "Corte que suma parte del ataque."), h => h.DanoPorAtaque = 0.9f),
                    Con(H("Velo", FormaDeHabilidad.Mejora, 15, 50, 0, 0, 0, 0, "Corre y pega mas fuerte por 3 s."), h => { h.Velocidad = 2.5f; h.Fuerza = 0.35f; h.Duracion = 3f; }),
                    Con(H("Salto felino", FormaDeHabilidad.Salto, 11, 45, 9, 2.5f, 40, 25, "Salta sobre la presa y la frena."), h => { h.Lentitud = 0.4f; h.DuracionLentitud = 1.5f; h.DanoPorAtaque = 0.4f; }),
                    Con(H("Sentencia", FormaDeHabilidad.SobreEnemigo, 55, 90, 6f, 0, 180, 110, "Remata: mas dano cuanto menos vida queda."), h => { h.Ejecuta = 0.28f; h.DanoPorAtaque = 0.8f; }) } },
            new Heroe { Nombre = "Vigia", Rol = "Tirador", Frase = "Desde aca veo todo.", Color = new Color(0.35f, 0.75f, 0.35f),
                Vida = 540, VidaPorNivel = 80, Mana = 320, Ataque = 62, AtaquePorNivel = 4.4f, Alcance = 10f, Periodo = 1.0f, Velocidad = 5.8f, Armadura = 16,
                Compras = new[] { 0, 4, 9, 1, 10, 1, 7 },
                Habilidades = new[] {
                    Con(H("Virote perforante", FormaDeHabilidad.Proyectil, 8, 50, 16, 0.9f, 60, 35, "Atraviesa a todos en linea."), h => { h.Perfora = true; h.DanoPorAtaque = 0.8f; h.DanoPorPoder = 0; }),
                    Con(H("Cepo", FormaDeHabilidad.Trampa, 14, 45, 8, 1.8f, 60, 30, "Trampa que inmoviliza al pisarla."), h => { h.Inmoviliza = 1.5f; h.Duracion = 30f; }),
                    Con(H("Rodada", FormaDeHabilidad.Salto, 12, 35, 6, 0, 0, 0, "Rueda y dispara mas rapido."), h => { h.Cadencia = 0.4f; h.Duracion = 3f; }),
                    Con(H("Tiro del halcon", FormaDeHabilidad.Proyectil, 60, 100, 45, 1.4f, 250, 140, "Disparo de larguisimo alcance."), h => h.DanoPorAtaque = 0.9f) } },
            new Heroe { Nombre = "Savia", Rol = "Curadora", Frase = "Volve a ponerte de pie.", Color = new Color(0.2f, 0.85f, 0.62f),
                Vida = 580, VidaPorNivel = 86, Mana = 460, Ataque = 46, AtaquePorNivel = 2.5f, Alcance = 8.5f, Periodo = 1.2f, Velocidad = 5.9f, Armadura = 20,
                Compras = new[] { 8, 4, 2, 11, 3, 7, 6 },
                Habilidades = new[] {
                    Con(H("Brote", FormaDeHabilidad.CurarAliado, 8, 70, 10, 0, 0, 0, "Cura al aliado mas herido."), h => h.Curacion = 90),
                    Con(H("Raices", FormaDeHabilidad.ZonaEnPunto, 13, 70, 11, 3f, 60, 30, "Inmoviliza en un area."), h => { h.Demora = 0.5f; h.Inmoviliza = 1.3f; }),
                    Con(H("Polen ligero", FormaDeHabilidad.Mejora, 16, 60, 0, 7f, 0, 0, "Acelera y protege a los aliados cercanos."), h => { h.AlEquipo = true; h.Velocidad = 1.8f; h.Escudo = 50; h.Duracion = 3f; }),
                    Con(H("Floracion", FormaDeHabilidad.Mejora, 75, 150, 0, 11f, 0, 0, "Gran curacion y escudo para el equipo."), h => { h.AlEquipo = true; h.Curacion = 200; h.Escudo = 120; h.Duracion = 4f; }) } },
            new Heroe { Nombre = "Trueno", Rol = "Mago de choque", Frase = "Primero la luz, despues el ruido.", Color = new Color(0.95f, 0.9f, 0.2f),
                Vida = 600, VidaPorNivel = 90, Mana = 400, Ataque = 50, AtaquePorNivel = 2.8f, Alcance = 7.5f, Periodo = 1.15f, Velocidad = 5.9f, Armadura = 20,
                Compras = new[] { 2, 4, 11, 3, 7, 3, 6 },
                Habilidades = new[] {
                    Con(H("Arco voltaico", FormaDeHabilidad.SobreEnemigo, 7, 60, 9, 0, 70, 40, "Rayo que salta a dos enemigos mas."), h => h.Saltos = 2),
                    Con(H("Campo estatico", FormaDeHabilidad.ZonaPropia, 12, 75, 0, 4.5f, 70, 35, "Descarga alrededor que frena."), h => { h.Lentitud = 0.35f; h.DuracionLentitud = 2f; }),
                    H("Relampago", FormaDeHabilidad.Salto, 16, 70, 8, 0, 0, 0, "Se teletransporta una distancia corta."),
                    Con(H("Ojo de tormenta", FormaDeHabilidad.ZonaEnPunto, 70, 140, 12, 5.5f, 90, 45, "Zona que descarga 4 veces y aturde."), h => { h.Demora = 0.6f; h.Duracion = 3f; h.Aturde = 0.35f; h.DanoPorPoder = 0.35f; }) } },
            new Heroe { Nombre = "Ancla", Rol = "Gancho", Frase = "Veni para aca.", Color = new Color(0.15f, 0.55f, 0.6f),
                Vida = 740, VidaPorNivel = 110, Mana = 340, Ataque = 56, AtaquePorNivel = 3.2f, Alcance = 2.8f, Periodo = 1.25f, Velocidad = 5.6f, Armadura = 30,
                Compras = new[] { 7, 4, 5, 6, 8, 6, 3 },
                Habilidades = new[] {
                    Con(H("Gancho", FormaDeHabilidad.Proyectil, 12, 60, 13, 1f, 70, 35, "Atrae al primer enemigo alcanzado."), h => { h.Atrae = 1f; h.Aturde = 0.5f; }),
                    Con(H("Resaca", FormaDeHabilidad.ZonaPropia, 10, 55, 0, 4.5f, 55, 30, "Ola que frena alrededor."), h => { h.Lentitud = 0.45f; h.DuracionLentitud = 2f; }),
                    Con(H("Casco de hierro", FormaDeHabilidad.Mejora, 16, 50, 0, 0, 0, 0, "Gran armadura temporal."), h => { h.Armadura = 60; h.Escudo = 60; h.Duracion = 4f; }),
                    Con(H("Maremoto", FormaDeHabilidad.Proyectil, 70, 120, 20, 4f, 160, 100, "Ola ancha que empuja y aturde."), h => { h.Perfora = true; h.Aturde = 1.2f; h.Empuje = 4f; }) } },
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
