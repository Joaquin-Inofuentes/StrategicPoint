using SP.Niveles;

namespace SP.Campana
{
    public static partial class Libreta
    {
        // Malvinas. Se cuenta desde la camilla y desde los conscriptos: frio, cartas, companeros. Sin banderas, sin nombrar unidades,
        // sin festejar bajas de nadie.
        static ActoDeLibreta Acto2() => new ActoDeLibreta
        {
            Titulo = "ISLAS DEL SUR", Inspiracion = "Inspirado en la guerra de Malvinas (1982)", Quien = "Ernesto Quiroga, conscripto, camillero", Paisaje = Paisaje.Turba,
            Contexto = "La guerra de Malvinas dejó 649 muertos argentinos, 255 británicos y 3 isleñas. Muchos eran soldados conscriptos de 18 y 19 años. " +
                "Este acto es ficción y no retrata a personas ni unidades reales. A quienes no volvieron, a quienes volvieron y a sus familias.",
            Cierre = "Ernesto volvió de noche y en silencio. Guardó la libreta nueve años, hasta que pudo leerla en voz alta. Después se la dio a alguien que la necesitaba.",
            Campanas = new[]
            {
                C("TURBA Y VIENTO", "Antes del primer tiro ya estaban el frío, el hambre y la espera.",
                    M("a2c1m1", "POZO DE ZORRO", Cruce, ClimaDeMision.Ventisca,
                        "Me dieron esta libreta en la instrucción. Clase 62. En la primera hoja anoto quiénes tienen los pies mojados: todos.",
                        "Repartimos medias secas. Es lo mejor que hice en la semana.",
                        Reconocer(3, "RECORRÉ LOS POZOS DE LA SECCIÓN"), Auxiliar(3, Lugar.Este, "LEVANTÁ A LOS QUE NO PUEDEN CAMINAR"),
                        Ir(Lugar.Base, "LLEVALOS AL REPARO")),
                    M("a2c1m2", "LA RACIÓN", Cruce, ClimaDeMision.Niebla,
                        "La comida está a dos kilómetros y no llega. Vamos nosotros. Llevamos también las cartas.",
                        "Chaves leyó la carta de su hermana para todos. Nos la sabemos de memoria.",
                        Ir(Lugar.Lejos, "LLEGÁ AL DEPÓSITO"), Tomar(Lugar.Lejos, 12f, "ASEGURÁ LAS RACIONES", Exp, Fus, Exp),
                        Aguantar(Lugar.Cerca, 40f, 2, "CUIDÁ EL REPARTO", Exp, Fus, Fra)),
                    M("a2c1m3", "LUCES EN EL AGUA", Rio, ClimaDeMision.Noche,
                        "Anoche se vieron luces del lado del mar. Nos mandaron a mirar, no a pelear.",
                        "Vimos. Volvimos los cuatro. Nadie durmió.",
                        Reconocer(3, "OBSERVÁ LA COSTA DESDE LOS TRES PUNTOS"), Aguantar(Lugar.Centro, 45f, 2, "RETRASÁ EL AVANCE PARA QUE LA SECCIÓN SE REPLIEGUE", Exp, Fus, Asa),
                        Ir(Lugar.Base, "REPLEGATE CON TODOS").En(120f))),
                C("LOS CERROS", "Noches largas sobre piedra. Lo que se cuida es al de al lado.",
                    M("a2c2m1", "PIEDRA", Cantera, ClimaDeMision.Ventisca,
                        "El cerro es todo piedra: no se puede cavar. Ponemos piedras alrededor y decimos que es un pozo.",
                        "Aguantó. Chaves dice que cuando vuelva va a ser albañil.",
                        Tomar(Lugar.Centro, 15f, "OCUPÁ LA CRESTA", Exp, Fus, Exp, Fra), Aguantar(Lugar.Centro, 60f, 3, "SOSTENÉ LA CRESTA", Fus, Asa, Fra)),
                    M("a2c2m2", "CAMILLEROS", Cantera, ClimaDeMision.Noche,
                        "Me sacaron el fusil y me dieron una camilla. Pesa más. Hay heridos nuestros y de ellos.",
                        "El último hablaba otro idioma. Me agarró la mano igual que los otros.",
                        Auxiliar(4, Lugar.Oeste, "TRAÉ A LOS HERIDOS DE LA LADERA OESTE"), Auxiliar(3, Lugar.Este, "TRAÉ A LOS DE LA LADERA ESTE, SEAN DE QUIEN SEAN"),
                        Aguantar(Lugar.Cerca, 45f, 2, "CUBRÍ EL PUESTO DE SOCORRO", Fus, Asa, Exp)),
                    M("a2c2m3", "LA ÚLTIMA NOCHE", Cantera, ClimaDeMision.Humo,
                        "Se pelea hace horas. La orden es aguantar para que los de atrás puedan bajar.",
                        "Bajaron. Nosotros también, casi todos. Los nombres están en la hoja siguiente.",
                        Aguantar(Lugar.Lejos, 50f, 3, "DALES TIEMPO A LOS QUE BAJAN", Fus, Asa, Ame).Con(Especial.Mortero), Auxiliar(4, Lugar.Centro, "NO DEJES A NADIE EN EL CERRO"),
                        Ir(Lugar.Base, "BAJÁ CON TODOS"))),
                C("EL REGRESO", "Terminó. Falta volver, que no es lo mismo.",
                    M("a2c3m1", "EL CAMINO AL PUEBLO", Bruma, ClimaDeMision.Ventisca,
                        "Hay que cruzar de vuelta con los que no pueden caminar y el campo está sembrado de minas.",
                        "Pusimos banderitas donde pisamos. Que le sirvan a otro.",
                        Sabotear(Lugar.Oeste, 14f, "DESACTIVÁ LAS MINAS DEL PASO OESTE", Exp, Fus, Exp), Evacuar(4, Lugar.Centro, "GUIÁ A LOS QUE NO PUEDEN SOLOS")),
                    M("a2c3m2", "ALTO EL FUEGO", Bruma, ClimaDeMision.Niebla,
                        "Dicen que ya terminó, pero hay grupos aislados que no lo saben. Hay que llegar antes que la próxima ráfaga.",
                        "Un muchacho del otro lado bajó el arma al mismo tiempo que yo. Nos quedamos mirando un rato.",
                        Ir(Lugar.Este, "LLEGÁ AL GRUPO AISLADO"), Auxiliar(4, Lugar.Este, "ATENDÉ A TODOS LOS HERIDOS"), Aguantar(Lugar.Este, 40f, 2, "RESISTÍ HASTA QUE LLEGUE LA NOTICIA", Fus, Exp)),
                    M("a2c3m3", "LOS NOMBRES", Bruma, ClimaDeMision.Despejado,
                        "Antes de irnos volvemos por los que quedaron. Que cada uno tenga su nombre.",
                        "Escribí todos los nombres. Los nuestros y los de ellos. No me queda lugar en la hoja, pero sí en la memoria.",
                        Reconocer(3, "VOLVÉ A LOS TRES PUESTOS"), Ir(Lugar.Lejos, "ACOMPAÑALOS HASTA EL ALTO"), Ir(Lugar.Base, "EMPRENDÉ EL REGRESO"))),
            },
        };
    }
}
