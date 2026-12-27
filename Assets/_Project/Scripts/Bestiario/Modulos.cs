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
            "retrocede disparando", "pegale antes de que tome carrera: cada impacto lo frena", "movete cuando se encoge", "apunta bajo",
            "da un paso al costado: si falla queda aturdido", "espera a que cruce y dispara en el centro", "apunta adonde brilla antes de saltar", "no confies en las barricadas",
            "dispara cuando asoma: el monticulo delata el camino", "no le des la espalda", "esquivalo de costado", "rodealo o salí de su linea", "dormido no ataca: elegi desde donde despertarlo"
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
            "cubrite cuando lo lanza; si te agarra, que un compañero le pegue fuerte", "cortá la linea de vista mientras carga", "salí del circulo marcado", "no te quedes parado",
            "ponete a su costado", "empujalo para despegarlo", "no pelees de espaldas a un hueco", "mantenelo a distancia"
        };
        public static readonly string[] Defensa =
        {
            "", "coraza de frente", "piel que ignora tiros debiles", "carne que se regenera", "caparazon que absorbe y se recarga", "esquiva uno de cada tres tiros",
            "se vuelve casi invisible a distancia", "apenas siente los tiros lejanos", "no puede perder mucha vida de golpe", "nuca expuesta y pecho duro", "puas que lastiman al que tira de cerca", "despues de cada golpe se cierra un instante"
        };
        public static readonly string[] CounterDefensa =
        {
            "", "flanquealo: por detras no tiene coraza", "tirale a la cabeza", "concentren el fuego sin pausa", "rompelo y no lo dejes descansar", "rafagas largas",
            "acercate o disparale a las sombras que se mueven", "dejalo acercarse antes de tirar", "repartan el fuego en el tiempo", "rodealo: por la nuca cae rapido", "disparale de lejos", "tiros espaciados: las rafagas rebotan"
        };
        public static readonly string[] Habilidad =
        {
            "", "llama crias", "cura a los suyos", "se enfurece herido", "apura a los de alrededor", "resguarda a los de alrededor", "teje telas que te retienen",
            "te atrae a pulsos", "siembra minas de sal", "levanta a los caidos", "salta hacia atras al recibir un tiro", "esconde a los de alrededor", "toma aire y brama: te empuja lejos"
        };
        public static readonly string[] CounterHabilidad =
        {
            "", "matalo mientras toma aire", "es el primero que tiene que caer", "rematalo de una vez", "eliminalo antes que a la horda", "eliminalo antes que a la horda",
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
