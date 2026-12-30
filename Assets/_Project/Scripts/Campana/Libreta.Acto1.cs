using SP.Niveles;

namespace SP.Campana
{
    public static partial class Libreta
    {
        static ActoDeLibreta Acto1() => new ActoDeLibreta
        {
            Titulo = "MONTE Y LLUVIA", Inspiracion = "Inspirado en la guerra de Vietnam (1955-1975)", Quien = "Teo Lanza, enfermero de campaña", Paisaje = Paisaje.Selva,
            Contexto = "Aquella guerra mató a millones de personas, la mayoría vietnamitas y muchísimas civiles. En este acto no se gana terreno: se saca gente de en medio.",
            Cierre = "Teo guarda la libreta en una bolsa de plástico y la despacha por correo a un hospital de instrucción, al otro lado del mundo.",
            Campanas = new[]
            {
                C("EL RIO MARRON", "Tres puentes, un pueblo de cada lado y la crecida que no espera.",
                    M("a1c1m1", "LA CRECIDA", Rio, ClimaDeMision.Lluvia,
                        "Llegamos con el agua a la rodilla. Del otro lado hay familias arriba de los techos y nadie que las cruce.",
                        "Cruzaron seis. Una señora me dejó arroz envuelto en una hoja. No supe decir gracias en su idioma.",
                        Ir(Lugar.Centro, "LLEGÁ AL PUENTE DEL MEDIO"), Tomar(Lugar.Centro, 12f, "DESPEJÁ EL PUENTE", Mil, Fus, Mil, Exp),
                        Evacuar(4, Lugar.Lejos, "SACÁ A LAS FAMILIAS DE LA OTRA ORILLA")),
                    M("a1c1m2", "TRES PUENTES", Rio, ClimaDeMision.Niebla,
                        "No sabemos cuál aguanta un camión de sanidad. Hay que pisarlos los tres antes de que levante la niebla.",
                        "El del oeste aguanta. Lo marqué en el mapa con una cruz roja, chiquita, para que no la vea cualquiera.",
                        Reconocer(3, "REVISÁ LOS TRES CRUCES"), Limpiar(Lugar.Oeste, "SACÁ LA EMBOSCADA DEL CRUCE OESTE", Exp, Mil, Exp, Mil),
                        Aguantar(Lugar.Oeste, 45f, 2, "CUIDÁ EL CRUCE HASTA QUE PASE EL CAMIÓN", Mil, Exp, Fus)),
                    M("a1c1m3", "LA LANCHA DEL CORREO", Rio, ClimaDeMision.Noche,
                        "La lancha que trae plasma quedó del lado equivocado con cuatro heridos adentro. Hay que ir de noche y sin luces.",
                        "Llegaron tres caminando y uno en andas. El plasma alcanzó justo.",
                        Ir(Lugar.Este, "BORDEÁ POR EL ESTE"), Auxiliar(4, Lugar.Lejos, "LEVANTÁ A LOS HERIDOS DE LA LANCHA"),
                        Aguantar(Lugar.Centro, 50f, 3, "CUBRÍ EL REGRESO DESDE EL PUENTE", Mil, Fus, Exp))),
                C("LA ALDEA EN EL MEDIO", "Una aldea que los dos bandos quieren usar y nadie pregunta si quiere.",
                    M("a1c2m1", "ARROZALES", Cruce, ClimaDeMision.Lluvia,
                        "La aldea pidió una sola cosa: que la pelea no pase por el arrozal. Vamos a rodearlo.",
                        "Rodeamos. Tardamos el doble y no se perdió la cosecha.",
                        Ir(Lugar.Oeste, "RODEÁ EL ARROZAL POR EL OESTE"), Limpiar(Lugar.Lejos, "DESARMÁ EL PUESTO QUE APUNTA A LA ALDEA", Fus, Mil, Ame, Mil),
                        Ir(Lugar.Base, "VOLVÉ SIN CRUZAR EL CAMPO")),
                    M("a1c2m2", "EL POZO", Cruce, ClimaDeMision.Humo,
                        "Hay humo desde el amanecer. El pozo del centro es la única agua limpia y quedó entre dos fuegos.",
                        "Sacamos agua toda la tarde. Nadie preguntó de qué lado venía cada balde.",
                        Tomar(Lugar.Centro, 15f, "ASEGURÁ EL POZO", Mil, Mil, Fus, Exp), Aguantar(Lugar.Centro, 60f, 3, "QUE NADIE CIERRE EL POZO", Mil, Fus, Exp).Con(Especial.Zapador)),
                    M("a1c2m3", "LOS QUE SE QUEDAN", Cruce, ClimaDeMision.Lluvia,
                        "Avisaron que mañana bombardean la zona. Hay que sacar a los viejos, que dicen que no se van.",
                        "Uno volvió a buscar una foto. Lo esperamos.",
                        Evacuar(5, Lugar.Este, "ACOMPAÑÁ A LOS VECINOS HASTA LA BASE").En(240f), Aguantar(Lugar.Cerca, 40f, 2, "CUBRÍ LA SALIDA", Fus, Exp, Mil))),
                C("EL ULTIMO HELICOPTERO", "Todos quieren subir. No entran todos en el primer viaje.",
                    M("a1c3m1", "CERRO PELADO", Cantera, ClimaDeMision.Niebla,
                        "El único lugar donde puede bajar un helicóptero es la cantera. Primero hay que subir.",
                        "Marcamos el círculo con cal. Desde arriba debe parecer una luna.",
                        Reconocer(3, "BUSCÁ UN CLARO PARA ATERRIZAR"), Tomar(Lugar.Centro, 15f, "DESPEJÁ EL CLARO", Exp, Fus, Fra, Mil)),
                    M("a1c3m2", "CAMILLAS", Cantera, ClimaDeMision.Lluvia,
                        "Seis camillas y una sola tanda de vendas. Hay que ordenar por urgencia, no por grado.",
                        "Me gritó un oficial. Le tocó esperar igual.",
                        Auxiliar(5, Lugar.Este, "ATENDÉ A LOS HERIDOS DEL FRENTE ESTE"), Limpiar(Lugar.Este, "SACALES DE ENCIMA A LOS QUE TIRAN", Fus, Exp, Fra, Mil),
                        Ir(Lugar.Base, "LLEVALOS A LA BASE")),
                    M("a1c3m3", "EL SEGUNDO VIAJE", Cantera, ClimaDeMision.Humo,
                        "El piloto prometió volver. Le creo porque no tengo otra cosa que hacer con lo que falta.",
                        "Volvió. Conté a todos dos veces. La segunda, en voz alta.",
                        Evacuar(5, Lugar.Lejos, "TRAÉ A LOS QUE FALTAN AL CÍRCULO"), Aguantar(Lugar.Base, 75f, 4, "RESISTÍ HASTA EL SEGUNDO VIAJE", Fus, Exp, Ame, Mil).Con(Especial.Mortero))),
            },
        };
    }
}
