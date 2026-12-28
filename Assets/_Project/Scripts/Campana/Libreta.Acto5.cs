using SP.Niveles;

namespace SP.Campana
{
    public static partial class Libreta
    {
        static ActoDeLibreta Acto5() => new ActoDeLibreta
        {
            Titulo = "CASCOS AZULES", Inspiracion = "Inspirado en las misiones de paz de Naciones Unidas", Quien = "Amanda \"Doc\" Salas, médica de la escuadra de Aldana", Paisaje = Paisaje.Valle,
            Contexto = "Miles de argentinos y argentinas sirvieron como cascos azules en lugares como Croacia, Chipre y Haití. Este acto transcurre en un valle inventado, después de una guerra.",
            Cierre = "La última hoja queda en blanco. Doc dice que ojalá nadie tenga que escribirla.",
            Campanas = new[]
            {
                C("EL VALLE DESPUES", "La guerra terminó en los papeles. En el valle todavía no se enteraron.",
                    M("a5c1m1", "PRIMER DIA", Cruce, ClimaDeMision.Niebla,
                        "La libreta me llegó con cuatro letras distintas. La mía es la quinta y la peor.",
                        "Nos recibieron con desconfianza y con pan. Es un buen comienzo.",
                        Ir(Lugar.Centro, "PRESENTATE EN EL CRUCE"), Reconocer(3, "RECORRÉ EL VALLE"), Tomar(Lugar.Lejos, 12f, "DESARMÁ EL RETÉN ILEGAL", Mil, Mil, Exp, Fus)),
                    M("a5c1m2", "MINAS EN EL TRIGO", Cantera, ClimaDeMision.Despejado,
                        "Hay trigo maduro y nadie se anima a cortarlo. Vamos con el detector.",
                        "Hoy se cosechó. La primera bolsa la mandaron al hospital.",
                        Sabotear(Lugar.Oeste, 12f, "LIMPIÁ EL CAMPO OESTE", Mil, Exp), Sabotear(Lugar.Este, 12f, "LIMPIÁ EL CAMPO ESTE", Mil, Fus), Aguantar(Lugar.Centro, 40f, 2, "CUIDÁ LA COSECHA", Mil, Exp, Fus)),
                    M("a5c1m3", "LA RADIO DEL VALLE", Bruma, ClimaDeMision.Lluvia,
                        "Alguien usa la radio para decir que vuelvan a pelear. Preferimos que pase música.",
                        "Sonó una chacarera. Tadeo jura que fue un accidente.",
                        Limpiar(Lugar.Centro, "TOMÁ LA RADIO", Mil, Fus, Esc, Exp), Sabotear(Lugar.Centro, 10f, "CAMBIÁ LA SEÑAL", Fus, Exp), Aguantar(Lugar.Centro, 50f, 3, "MANTENÉ LA RADIO AL AIRE", Mil, Fus, Asa))),
                C("LOS QUE VUELVEN", "Familias que regresan a una casa donde vive otro.",
                    M("a5c2m1", "LA CARAVANA", Rio, ClimaDeMision.Lluvia,
                        "Vuelven doscientos. Hoy cruzan los primeros.",
                        "Una mujer abrió la puerta de su casa con la llave que había guardado siete años.",
                        Tomar(Lugar.Centro, 12f, "ASEGURÁ EL PUENTE", Mil, Exp, Fus), Evacuar(5, Lugar.Lejos, "ACOMPAÑÁ A LAS PRIMERAS FAMILIAS"), Aguantar(Lugar.Cerca, 40f, 2, "QUE NADIE LOS CORTE", Mil, Fus)),
                    M("a5c2m2", "EL SILO", Cantera, ClimaDeMision.Polvo,
                        "Los que no quieren la paz juntaron armas en el silo. Hay que sacarlas antes del domingo.",
                        "El domingo hubo feria.",
                        Reconocer(3, "UBICÁ LAS GUARDIAS DEL SILO"), Limpiar(Lugar.Lejos, "ENTRÁ AL SILO", Asa, Ame, Fus, Esc), Sabotear(Lugar.Lejos, 14f, "INUTILIZÁ LAS ARMAS", Asa, Fus).En(180f)),
                    M("a5c2m3", "INUNDACION", Rio, ClimaDeMision.Ventisca,
                        "El río se llevó el puente nuevo. Los dos pueblos salieron a buscar gente con los mismos botes.",
                        "No quedó nadie sin techo. Durmieron todos en la iglesia, mezclados.",
                        Auxiliar(4, Lugar.Este, "SACÁ A LOS QUE QUEDARON EN EL ESTE"), Evacuar(5, Lugar.Oeste, "LLEVÁ A LOS VECINOS DEL OESTE A LUGAR SECO").En(260f), Ir(Lugar.Base, "CONTÁ A TODOS"))),
                C("LA ULTIMA HOJA", "Lo que se empezó hace cinco guerras se termina hoy.",
                    M("a5c3m1", "TODOS LOS PUESTOS", Cruce, ClimaDeMision.Noche,
                        "Atacaron tres puestos a la vez. Quieren que nos vayamos. No nos vamos.",
                        "Amaneció con los tres en pie.",
                        Aguantar(Lugar.Oeste, 35f, 2, "SOSTENÉ EL PUESTO OESTE", Mil, Exp, Fus), Aguantar(Lugar.Este, 35f, 2, "SOSTENÉ EL PUESTO ESTE", Mil, Esc, Fus), Aguantar(Lugar.Centro, 50f, 3, "SOSTENÉ EL CRUCE", Fus, Asa, Ame).Con(Especial.Zapador)),
                    M("a5c3m2", "EL HOSPITAL", Bruma, ClimaDeMision.Humo,
                        "El hospital tiene cuarenta camas y sesenta pacientes. Y ahora también tiene un frente.",
                        "No entraron. Nació una nena a las cuatro de la mañana; le pusieron Aurora.",
                        Auxiliar(5, Lugar.Centro, "RECUPERÁ A LOS HERIDOS DE LA CALLE"), Aguantar(Lugar.Cerca, 80f, 4, "QUE NO LLEGUEN AL HOSPITAL", Fus, Asa, Ame, Gra).Con(Especial.Mortero)),
                    M("a5c3m3", "ENTREGAR LAS ARMAS", Cruce, ClimaDeMision.Despejado,
                        "Hoy se firma en el cruce. Hay uno solo que falta convencer y tiene artillería.",
                        "Firmaron con mi lapicera. Después la guardé con la libreta.",
                        Reconocer(3, "ASEGURÁ LOS TRES ACCESOS"), Tomar(Lugar.Lejos, 15f, "NEUTRALIZÁ LA BATERÍA", Asa, Ame, Gra, Fus), Aguantar(Lugar.Centro, 70f, 4, "CUIDÁ LA FIRMA", Asa, Fus, Ame, Fra).Con(Especial.Oficial), Ir(Lugar.Base, "VOLVÉ A CASA"))),
            },
        };
    }
}
