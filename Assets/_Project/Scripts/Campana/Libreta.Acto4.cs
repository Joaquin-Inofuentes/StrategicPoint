using SP.Niveles;

namespace SP.Campana
{
    public static partial class Libreta
    {
        static ActoDeLibreta Acto4() => new ActoDeLibreta
        {
            Titulo = "CIUDAD PARTIDA", Inspiracion = "Inspirado en las guerras de los Balcanes (1991-1995)", Quien = "Ivana Kos, médica de guardia", Paisaje = Paisaje.Ciudad,
            Contexto = "El sitio de Sarajevo duró casi cuatro años y mató a más de once mil personas. Ir a buscar agua era jugarse la vida.",
            Cierre = "Ivana dejó la libreta en la sala de espera, sobre una silla. La levantó una médica joven que venía a aprender.",
            Campanas = new[]
            {
                C("EL PUENTE", "Dos orillas que hasta el año pasado eran un solo barrio.",
                    M("a4c1m1", "LA COLA DEL AGUA", Rio, ClimaDeMision.Niebla,
                        "La canilla está del otro lado. La gente cruza igual, corriendo y con bidones.",
                        "Hoy nadie corrió. Cruzaron caminando, como antes.",
                        Limpiar(Lugar.Este, "SACÁ A LOS TIRADORES DEL ESTE", Fra, Fus, Fra), Limpiar(Lugar.Oeste, "SACÁ A LOS TIRADORES DEL OESTE", Fra, Mil, Fra), Aguantar(Lugar.Centro, 45f, 2, "CUBRÍ LA COLA DEL AGUA", Mil, Fra, Fus)),
                    M("a4c1m2", "LA ORQUESTA", Rio, ClimaDeMision.Despejado,
                        "Hay un ensayo del otro lado del río y falta el violonchelo. Nadie se ríe cuando lo digo.",
                        "Tocaron entre los escombros. Dejaron de tirar durante cuarenta minutos.",
                        Evacuar(4, Lugar.Lejos, "CRUZÁ A LOS MÚSICOS"), Tomar(Lugar.Centro, 14f, "MANTENÉ LIBRE EL PUENTE", Mil, Fus, Exp)),
                    M("a4c1m3", "EL PUENTE CAE", Rio, ClimaDeMision.Humo,
                        "Lo van a volar. Quedó gente cruzando.",
                        "El puente cayó vacío. Se puede volver a hacer un puente.",
                        Evacuar(5, Lugar.Centro, "SACÁ A TODOS DEL PUENTE").En(200f), Sabotear(Lugar.Lejos, 15f, "DEMORÁ EL DETONADOR", Fus, Esc, Mil, Asa), Ir(Lugar.Base, "ALEJATE").En(90f))),
                C("EL TUNEL", "Un metro y medio de alto. Por ahí entra todo lo que una ciudad necesita.",
                    M("a4c2m1", "OCHOCIENTOS METROS", Cantera, ClimaDeMision.Noche,
                        "El túnel sale en la cantera. Si encuentran la boca, la ciudad se queda sin remedios.",
                        "Entraron insulina, harina y una bolsa de naranjas.",
                        Limpiar(Lugar.Oeste, "ALEJÁ LA PATRULLA DE LA BOCA DEL TÚNEL", Exp, Mil, Fus, Exp), Aguantar(Lugar.Cerca, 55f, 3, "PROTEGÉ LA DESCARGA", Mil, Fus, Esc)),
                    M("a4c2m2", "QUIROFANO A VELA", Bruma, ClimaDeMision.Noche,
                        "Se cortó la luz con tres personas en la mesa. El generador está en la otra punta del barrio.",
                        "Volvió la luz. Los tres llegaron a la mañana.",
                        Ir(Lugar.Este, "LLEGÁ AL GENERADOR"), Sabotear(Lugar.Este, 12f, "PONÉ EN MARCHA EL GENERADOR", Mil, Esc, Fus), Auxiliar(3, Lugar.Centro, "TRAÉ A LOS HERIDOS AL HOSPITAL").En(200f)),
                    M("a4c2m3", "LA ESCUELA", Bruma, ClimaDeMision.Niebla,
                        "La escuela está vacía: las clases son en los sótanos. Las maestras necesitan salir con los libros.",
                        "Salvaron la biblioteca entera. Mañana hay clase en el sótano de la calle nueve.",
                        Tomar(Lugar.Lejos, 14f, "DESPEJÁ LA ESCUELA VACÍA", Mil, Esc, Fus, Fra), Evacuar(4, Lugar.Lejos, "ACOMPAÑÁ A LAS MAESTRAS"))),
                C("EL CORREDOR", "Un papel firmado dice que se puede pasar. Falta que lo sepan los que apuntan.",
                    M("a4c3m1", "BANDERA BLANCA", Cruce, ClimaDeMision.Despejado,
                        "Tres puestos tienen que dejar pasar a los camiones. Vamos a hablar primero con los tres.",
                        "Dos dijeron que sí. El tercero no dijo nada.",
                        Reconocer(3, "PASÁ POR LOS TRES PUESTOS"), Limpiar(Lugar.Lejos, "EL TERCERO ABRIÓ FUEGO: FRENALO", Fus, Asa, Ame, Fus)),
                    M("a4c3m2", "CUARENTA MICROS", Cruce, ClimaDeMision.Lluvia,
                        "Cuarenta micros y una ruta sola. No puede parar ninguno.",
                        "Pasaron los cuarenta. En el último alguien me saludó con una mano vendada.",
                        Tomar(Lugar.Cerca, 10f, "ABRÍ EL PRIMER TRAMO", Mil, Fus, Exp), Tomar(Lugar.Centro, 10f, "ABRÍ EL SEGUNDO TRAMO", Fus, Esc, Mil), Tomar(Lugar.Lejos, 10f, "ABRÍ EL ÚLTIMO TRAMO", Asa, Fus, Fra)),
                    M("a4c3m3", "LA LISTA", Bruma, ClimaDeMision.Ventisca,
                        "Hay una lista de los que faltan. Tiene dos hojas. No pienso devolverla así.",
                        "Tachamos once. Los demás los sigo buscando, escribo esto para no olvidarme.",
                        Auxiliar(4, Lugar.Oeste, "BUSCÁ EN EL BARRIO OESTE"), Auxiliar(4, Lugar.Este, "BUSCÁ EN EL BARRIO ESTE"), Aguantar(Lugar.Cerca, 60f, 3, "CUIDÁ EL HOSPITAL", Mil, Fus, Asa).Con(Especial.Oficial))),
            },
        };
    }
}
