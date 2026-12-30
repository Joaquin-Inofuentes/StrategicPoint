namespace SP.Bestiario
{
    // Las mecanicas base del bestiario. Cada tipo es una combinacion de una de cada lista; lo unico de cada valor vive en InfectadoDeBestiario.
    public enum Locomocion { Camina, Corre, Salta, Repta, Embiste, Zigzag, Parpadea, Flota, Cava, Acecha, Rueda, Fijo, Anida }
    public enum Ataque { Zarpa, Mazazo, Escupe, Estalla, Cable, Rayo, Lluvia, Rocia, Grito, Drena, Topetazo, Rafaga }
    public enum Defensa { Nada, Frente, Umbral, Regenera, Caparazon, Esquiva, Sigilo, Lejania, Tope, Nuca, Espinas, Pulso }
    public enum Habilidad { Ninguna, Llama, Cura, Furia, Acelera, Escuda, Telarana, Iman, Mina, Revive, Evade, Vela, Bramido }
    public enum Muerte { Cae, Explota, Charco, Divide, Renace, Alarido, Metralla, Sana, Trampa, Implosion, Brasas, Onda }

    // Lo que cada rasgo dice que cambia en un combate (PLAN_FASE_TOTAL §5.2 D2). La prueba mira SOLO esa medida, con y sin el rasgo.
    //   Dano: daño recibido por el jugador. Tiempo: cuanto tarda en terminar el combate. Llegada: cuando recibe el primer golpe.
    //   Bajas: cuantos enemigos caen (con las crias). Recorrido: por donde andan los del tipo. Arrastre: por donde termina andando el jugador.
    public enum Medida { Dano, Tiempo, Llegada, Bajas, Recorrido, Arrastre }

    public static class MedidasDeRasgo
    {
        // En el orden de cada enum.
        public static readonly Medida[] Locomocion =   // como te alcanza: cuando llega el primer golpe
            { Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada, Medida.Llegada };
        public static readonly Medida[] Ataque =
            { Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano, Medida.Dano };
        public static readonly Medida[] Defensa =      // cuanto cuesta matarlo; las espinas lastiman
            { Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Tiempo, Medida.Dano, Medida.Tiempo };
        public static readonly Medida[] Habilidad =    // Ninguna, Llama, Cura, Furia, Acelera, Escuda, Telarana, Iman, Mina, Revive, Evade, Vela
            { Medida.Dano, Medida.Bajas, Medida.Tiempo, Medida.Dano, Medida.Llegada, Medida.Tiempo, Medida.Arrastre, Medida.Arrastre, Medida.Dano, Medida.Bajas, Medida.Recorrido, Medida.Tiempo, Medida.Arrastre };
        public static readonly Medida[] Muerte =       // Cae, Explota, Charco, Divide, Renace, Alarido, Metralla, Sana, Trampa, Implosion, Brasas
            { Medida.Dano, Medida.Dano, Medida.Dano, Medida.Bajas, Medida.Tiempo, Medida.Llegada, Medida.Dano, Medida.Tiempo, Medida.Dano, Medida.Arrastre, Medida.Dano, Medida.Arrastre };
    }

    // La respuesta de cada modulo como algo que se EJECUTA (D3): es el texto de TextosDeModulo.Counter* puesto en jugadas. Nada = el consejo
    // no pide otra cosa que apuntar y tirar.
    [System.Flags]
    public enum Tactica
    {
        Nada = 0, Lejos = 1, Cerca = 2, Rodear = 4, Costado = 8, CostadoAlPreparar = 16, AtrasAlPreparar = 32, Cubrirse = 64, SalirDeMarcas = 128,
        SalirDeCharcos = 256, SalirDeTelas = 512, EvitarMinas = 1024, Empujar = 2048, Primero = 4096, Ultimo = 8192, SinPausa = 16384, Espaciado = 32768,
        Sombras = 65536, EsperarCerca = 131072, Repartir = 262144, LejosAlRematar = 524288, CubrirseAlRematar = 1048576, Companero = 2097152
    }

    public struct Maniobra
    {
        public Tactica Que; public float Metros;
        public Maniobra(Tactica que, float metros = 0f) { Que = que; Metros = metros; }
    }

    public static class ManiobrasDeModulo
    {
        static Maniobra M(Tactica t, float m = 0f) => new Maniobra(t, m);
        static Maniobra No => default;

        public static readonly Maniobra[] Locomocion =
        {
            M(Tactica.Ultimo), M(Tactica.Lejos, 9f), M(Tactica.CostadoAlPreparar), M(Tactica.Lejos, 9f), M(Tactica.CostadoAlPreparar), No, M(Tactica.Lejos, 13f), M(Tactica.Lejos, 13f),
            M(Tactica.Lejos, 5f), M(Tactica.Rodear), M(Tactica.Costado), M(Tactica.Rodear), M(Tactica.Costado)
        };
        public static readonly Maniobra[] Ataque =
        {
            M(Tactica.Empujar), M(Tactica.AtrasAlPreparar), M(Tactica.Costado), M(Tactica.Lejos | Tactica.Empujar, 7f), M(Tactica.Cubrirse | Tactica.Companero),
            M(Tactica.SinPausa), M(Tactica.SalirDeMarcas), M(Tactica.SalirDeCharcos | Tactica.Costado), M(Tactica.Lejos, 9f), M(Tactica.Empujar), No, M(Tactica.Lejos, 6f)
        };
        public static readonly Maniobra[] Defensa =
        {
            No, M(Tactica.Rodear), M(Tactica.SinPausa), M(Tactica.SinPausa), M(Tactica.Lejos, 9f), M(Tactica.CostadoAlPreparar), M(Tactica.Cerca | Tactica.Sombras, 6f),
            M(Tactica.Cerca | Tactica.EsperarCerca, 9.5f), M(Tactica.Lejos, 5f), M(Tactica.Rodear), M(Tactica.Lejos, 5f), M(Tactica.Espaciado)
        };
        public static readonly Maniobra[] Habilidad =
        {
            No, M(Tactica.Primero), M(Tactica.Primero), M(Tactica.Primero), M(Tactica.Primero), M(Tactica.Lejos, 13f), M(Tactica.SalirDeTelas), M(Tactica.Lejos, 13f),
            M(Tactica.EvitarMinas | Tactica.Lejos, 8f), M(Tactica.Primero), No, M(Tactica.Primero | Tactica.Sombras), M(Tactica.Primero)
        };
        public static readonly Maniobra[] Muerte =
        {
            No, M(Tactica.LejosAlRematar, 4f), M(Tactica.SalirDeCharcos), No, M(Tactica.Primero), M(Tactica.Ultimo), M(Tactica.CubrirseAlRematar), No,
            M(Tactica.EvitarMinas), M(Tactica.LejosAlRematar, 8f), M(Tactica.SalirDeCharcos), M(Tactica.LejosAlRematar, 8f)
        };
    }

    // Que hace cada modulo y como se le gana: con esto se arman la descripcion y el counter, asi nunca contradicen a la mecanica.
    public static class TextosDeModulo
    {
        public static readonly string[] Locomocion =
        {
            "camina hacia vos", "toma carrera y acelera hasta casi el doble", "salta en arco sobre tu posicion", "repta pegado al piso",
            "toma impulso y embiste en linea recta", "avanza en zigzag", "parpadea y reaparece mas cerca", "flota por encima de las barricadas",
            "viaja bajo tierra y sale a tu lado", "solo corre cuando no lo miras", "rueda con inercia y le cuesta doblar", "no se mueve de su sitio", "duerme hecho un bulto hasta que te acercas o le tiras"
        };
        public static readonly string[] CounterLocomocion =
        {
            "dejalo para el final: primero los que te apuran", "no lo dejes tomar carrera encima: retrocede antes de que llegue", "movete cuando se encoge", "repta lento: mantené distancia y tirale a los pies",
            "da un paso al costado: si falla queda aturdido", "espera a que cruce y dispara en el centro", "peleale desde lejos: gasta los saltos sin llegar", "las barricadas no lo frenan: peleale desde lejos",
            "alejate del monticulo antes de que asome", "rodealo sin dejar de mirarlo", "esquivalo de costado", "rodealo o salí de su linea", "una vez despierto, no pares de moverte de costado"
        };
        public static readonly string[] Ataque =
        {
            "zarpazo a quemarropa", "mazazo que golpea en area", "escupe un proyectil", "se revienta al llegar", "lanza un cable y arrastra",
            "carga un rayo que atraviesa la distancia", "hace caer sal sobre una marca", "riega un charco corrosivo a tus pies", "grita en cono y te empuja",
            "se prende y te drena la vida", "topetazo que te manda lejos", "rafaga de mordiscos"
        };
        public static readonly string[] CounterAtaque =
        {
            "empujalo cuando levanta los brazos", "salí del radio cuando se alza", "caminá de lado: el escupitajo va donde estabas", "matalo lejos o empujalo",
            "cubrite cuando lo lanza; si te agarra, que un compañero le pegue fuerte", "no dejes de tirarle: cada segundo que vive es otro rayo", "salí del circulo marcado", "no te quedes parado",
            "salí del cono: mantené distancia", "empujalo para despegarlo", "no pelees de espaldas a un hueco", "mantenelo a distancia"
        };
        public static readonly string[] Defensa =
        {
            "", "coraza de frente", "piel que ignora tiros debiles", "carne que se regenera", "caparazon que absorbe y se recarga", "esquiva uno de cada tres tiros",
            "se vuelve casi invisible a distancia", "apenas siente los tiros lejanos", "no puede perder mucha vida de golpe", "nuca expuesta y pecho duro", "puas que lastiman al que tira de cerca", "despues de cada golpe se cierra un instante"
        };
        public static readonly string[] CounterDefensa =
        {
            "", "flanquealo: por detras no tiene coraza", "no pares de tirarle: hacen falta muchos mas tiros", "concentren el fuego sin pausa", "desgastalo sin acercarte", "rafagas largas, y correte de costado cuando prepara el golpe",
            "acercate o disparale a las sombras que se mueven", "dejalo acercarse antes de tirar", "tarda en caer: que no se te pegue mientras le tiras", "rodealo: por la nuca cae rapido", "disparale de lejos", "tiros espaciados: las rafagas rebotan"
        };
        public static readonly string[] Habilidad =
        {
            "", "llama crias", "cura a los suyos", "se enfurece herido", "apura a los de alrededor", "resguarda a los de alrededor", "teje telas que te retienen",
            "te atrae a pulsos", "siembra minas de sal", "levanta a los caidos", "salta hacia atras al recibir un tiro", "esconde a los de alrededor", "toma aire y brama: te empuja lejos"
        };
        public static readonly string[] CounterHabilidad =
        {
            "", "matalo mientras toma aire", "es el primero que tiene que caer", "rematalo de una vez", "eliminalo antes que a la horda", "resguarda a los de al lado: peleales desde lejos",
            "salí de la tela: empujar no sirve, caminar si", "caminá en contra cuando tira", "mirá el piso y disparale de lejos", "matalo primero o los muertos vuelven", "anticipá el salto", "buscalo a el: sin el los otros se ven", "poné una pared a tu espalda o matalo mientras toma aire"
        };
        public static readonly string[] Muerte =
        {
            "cae sin mas", "al morir explota", "al morir deja un charco corrosivo", "al morir se parte en dos crias", "vuelve a levantarse una vez",
            "su ultimo grito despierta y apura a todos", "al morir lanza esquirlas", "al morir cura a los suyos", "al morir deja una mina", "al morir implota y te chupa", "al morir arde y quema a todos", "al morir suelta una onda que aparta a todos"
        };
        public static readonly string[] CounterMuerte =
        {
            "", "no lo remates encima tuyo", "no lo mates en la puerta que vas a usar", "guardá balas para las crias", "rematalo cuando se vuelva a parar",
            "matalo ultimo", "cubrite al rematarlo", "matalo lejos de los demas", "no pises donde cayo", "alejate antes del ultimo tiro", "matalo en medio de la horda: el fuego tambien la quema", "alejate antes de rematarlo"
        };
    }
}
