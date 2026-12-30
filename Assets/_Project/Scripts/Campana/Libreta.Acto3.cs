using SP.Niveles;

namespace SP.Campana
{
    public static partial class Libreta
    {
        static ActoDeLibreta Acto3() => new ActoDeLibreta
        {
            Titulo = "ARENA NEGRA", Inspiracion = "Inspirado en la guerra del Golfo (1990-1991)", Quien = "Nadia Farah, sargento de sanidad", Paisaje = Paisaje.Desierto,
            Contexto = "Al retirarse, el ejército invasor incendió más de 600 pozos de petróleo. El humo tapó el sol durante meses y enfermó a gente de los dos lados.",
            Cierre = "Nadia le agregó tapas nuevas a la libreta. Las viejas olían a petróleo. Se la llevó una doctora que iba a una ciudad sitiada.",
            Campanas = new[]
            {
                C("LA LINEA EN LA ARENA", "Un desierto vacío que de golpe tiene dueño.",
                    M("a3c1m1", "EL OASIS", Cruce, ClimaDeMision.Despejado,
                        "Un veterano me dio esta libreta y me dijo: anotá a los que vuelven. Empiezo hoy, en un cruce sin nombre.",
                        "Llenamos los bidones. El pastor nos cobró con una sonrisa.",
                        Reconocer(3, "UBICÁ LOS PUESTOS QUE RODEAN EL OASIS"), Limpiar(Lugar.Centro, "ABRÍ EL PASO AL AGUA", Fus, Fus, Exp, Fra), Ir(Lugar.Este, "MARCÁ EL CAMINO DE LOS CAMIONES")),
                    M("a3c1m2", "TORMENTA DE ARENA", Cruce, ClimaDeMision.Polvo,
                        "No se ve la mano. Es el mejor momento para cruzar y el peor para encontrarse.",
                        "Caminamos atados con una soga. Cuando paró el viento estábamos todos.",
                        Ir(Lugar.Oeste, "CRUZÁ POR EL OESTE"), Sabotear(Lugar.Lejos, 12f, "ANULÁ LA BATERÍA QUE CIERRA LA RUTA", Fus, Ame, Fus, Gra), Ir(Lugar.Base, "VOLVÉ ANTES DE QUE ACLARE").En(150f)),
                    M("a3c1m3", "EL COLUMPIO", Cantera, ClimaDeMision.Polvo,
                        "La ruta baja por la cantera como un columpio. El que esté arriba decide quién pasa.",
                        "Pasó el convoy entero. Conté catorce camiones y catorce bocinazos.",
                        Tomar(Lugar.Oeste, 12f, "TOMÁ LA CORNISA OESTE", Fra, Fus, Exp), Tomar(Lugar.Este, 12f, "TOMÁ LA CORNISA ESTE", Fra, Ame, Fus), Aguantar(Lugar.Centro, 50f, 3, "ESCOLTÁ EL PASO DEL CONVOY", Fus, Gra, Exp))),
                C("POZOS EN LLAMAS", "El cielo es negro al mediodía.",
                    M("a3c2m1", "MEDIODIA SIN SOL", Bruma, ClimaDeMision.Humo,
                        "Los bomberos no pueden entrar mientras tiren. Primero nosotros, después ellos.",
                        "Apagaron el primero. Aplaudieron todos, hasta los que estaban en el suelo.",
                        Limpiar(Lugar.Cerca, "DESPEJÁ LA ENTRADA A LOS POZOS", Fus, Ame, Exp, Fus), Aguantar(Lugar.Cerca, 60f, 3, "PROTEGÉ A LOS BOMBEROS", Fus, Gra, Exp).Con(Especial.Fogonero)),
                    M("a3c2m2", "LA LLAVE MAESTRA", Bruma, ClimaDeMision.Humo,
                        "Hay una válvula que corta tres pozos juntos. Está del lado que arde.",
                        "Se apagaron los tres. Por un minuto se vio una estrella.",
                        Ir(Lugar.Oeste, "RODEÁ EL FUEGO"), Sabotear(Lugar.Centro, 16f, "CERRÁ LA VÁLVULA", Fus, Esc, Fus, Exp), Auxiliar(3, Lugar.Este, "SACÁ A LOS OPERARIOS INTOXICADOS")),
                    M("a3c2m3", "CONTRAFUEGO", Bruma, ClimaDeMision.Polvo,
                        "El viento cambió y el fuego va para el campamento de los refugiados.",
                        "Llegamos con diez minutos de margen. Parecieron diez segundos.",
                        Evacuar(5, Lugar.Este, "SACÁ A LOS REFUGIADOS DEL VIENTO").En(260f), Sabotear(Lugar.Lejos, 14f, "HACÉ EL CORTAFUEGO", Fus, Ame, Exp))),
                C("LA RUTA", "Una autopista llena de autos quietos.",
                    M("a3c3m1", "AUTOS VACIOS", Cruce, ClimaDeMision.Humo,
                        "Kilómetros de autos quietos. Algunos no están vacíos.",
                        "Encontramos cuatro con vida. A los demás les cerramos la puerta.",
                        Auxiliar(4, Lugar.Centro, "REVISÁ LOS AUTOS Y AUXILIÁ A QUIEN RESPIRE"), Limpiar(Lugar.Lejos, "DESARMÁ LA RETAGUARDIA QUE CORTA LA RUTA", Fus, Ame, Gra, Fus)),
                    M("a3c3m2", "SE RINDEN", Rio, ClimaDeMision.Despejado,
                        "Un grupo quiere entregarse y su propia retaguardia no los deja. Hay que ponerse en el medio.",
                        "Tenían más hambre que nosotros. Compartimos.",
                        Tomar(Lugar.Centro, 14f, "PONETE EN EL MEDIO", Fus, Asa, Exp), Evacuar(5, Lugar.Lejos, "ACOMPAÑÁ A LOS QUE SE RINDEN"), Aguantar(Lugar.Cerca, 35f, 2, "QUE NADIE LES TIRE", Asa, Fus)),
                    M("a3c3m3", "LLUVIA NEGRA", Cantera, ClimaDeMision.Lluvia,
                        "Llueve petróleo. Terminó la guerra y sigue cayendo.",
                        "Lavé la libreta con alcohol. Se borraron dos renglones y los volví a escribir de memoria.",
                        Reconocer(3, "BUSCÁ REZAGADOS"), Auxiliar(4, Lugar.Lejos, "ATENDELOS A TODOS"), Aguantar(Lugar.Lejos, 45f, 3, "ESPERÁ LAS AMBULANCIAS", Fus, Exp, Ame))),
            },
        };
    }
}
