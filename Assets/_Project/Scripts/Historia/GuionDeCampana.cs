using System.Collections.Generic;

namespace SP.Historia
{
    // Campana militar "La Linea de Aldana": guion original. Datos puros (sin Unity) para poder comprobarlos.
    public enum Quien { Aldana, Vega, Kes, Doc, Tadeo, Krell }
    public enum Fondo { Campamento, Aldea, Cuartel, Puente, Refineria, Antena, Cruce }
    public enum Momento { Antes, Despues }

    public sealed class Personaje
    {
        public Quien Id;
        public string Nombre, Rol, Personalidad, Ficha;
    }

    public readonly struct Linea
    {
        public readonly Quien Quien;
        public readonly string Texto;
        public readonly bool PorRadio;
        public Linea(Quien quien, string texto, bool porRadio = false) { Quien = quien; Texto = texto; PorRadio = porRadio; }
    }

    // Aviso de radio en plena mision: sale a los 'Segundos' de tomar el control, o al llegar el nivel a la fase de nombre 'Fase' (null = solo por tiempo).
    public readonly struct Aviso
    {
        public readonly float Segundos;
        public readonly string Fase;
        public readonly Linea Linea;
        public Aviso(float segundos, string fase, Quien quien, string texto) { Segundos = segundos; Fase = fase; Linea = new Linea(quien, texto, true); }
    }

    public sealed class CapituloDeCampana
    {
        public int Numero;
        public string Id, Titulo, Mision, Diario;
        public string[] Escenas;
        public Fondo Fondo;
        public Linea[] Antes, Despues;
        public Aviso[] Radio;
        public Linea[] De(Momento m) => m == Momento.Antes ? Antes : Despues;
    }

    public static class GuionDeCampana
    {
        public const string Titulo = "LA LINEA DE ALDANA";

        public static readonly Personaje[] Personajes =
        {
            new Personaje { Id = Quien.Aldana, Nombre = "Cmte. Rafael Aldana", Rol = "Comandante de la escuadra", Personalidad = "Seco, paciente, no promete lo que no puede cumplir.",
                Ficha = "Veinte años de servicio y una sola regla: nadie queda atrás. Habla poco por radio; cuando habla de más, es que algo salió mal." },
            new Personaje { Id = Quien.Vega, Nombre = "Sgto. Julián Vega", Rol = "Asalto y demoliciones", Personalidad = "Impulsivo, bromista, leal hasta el final.",
                Ficha = "Nació en el valle que ahora defiende. Carga los explosivos, el lanzacohetes y los peores chistes de la unidad." },
            new Personaje { Id = Quien.Kes, Nombre = "Cabo Kessia \"Kes\" Ibarra", Rol = "Francotiradora y mecánica", Personalidad = "Serena, exacta, cuenta todo en voz baja.",
                Ficha = "Aprendió a arreglar motores antes que a disparar. Si Kes dice que faltan veinte segundos, faltan veinte." },
            new Personaje { Id = Quien.Doc, Nombre = "Dra. Amanda \"Doc\" Salas", Rol = "Médica de combate", Personalidad = "Cálida e irónica; la conciencia del grupo.",
                Ficha = "Dejó una guardia de hospital para venir. Anota en una libreta a cada persona que curó, de cualquier bando." },
            new Personaje { Id = Quien.Tadeo, Nombre = "Tadeo Ríos", Rol = "Radiotécnico civil", Personalidad = "Nervioso, brillante, con una culpa que arreglar.",
                Ficha = "Instaló las repetidoras del valle creyendo que eran para los bomberos. Eran para Krell." },
            new Personaje { Id = Quien.Krell, Nombre = "Cnel. Ismael Krell", Rol = "Mando enemigo", Personalidad = "Cortés, frío, convencido de estar salvando el país.",
                Ficha = "Ocupó el valle en tres noches sin levantar la voz. Quiere aislarlo del resto del mundo hasta que dé lo mismo quién lo gobierne." },
        };

        public static Personaje De(Quien q) => Personajes[(int)q];

        static Linea L(Quien q, string t) => new Linea(q, t);
        static Linea R(Quien q, string t) => new Linea(q, t, true);

        public static readonly CapituloDeCampana[] Capitulos =
        {
            new CapituloDeCampana
            {
                Numero = 0, Id = "tutorial", Titulo = "PROLOGO · LA VISPERA", Mision = "Entrenamiento", Fondo = Fondo.Campamento,
                Escenas = new[] { "SC_Tutorial" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Hace tres noches el valle dejó de contestar. Sin teléfonos, sin radios, sin nadie en la ruta."),
                    L(Quien.Vega, "Mi viejo vive en ese valle. No me digan que se cortó un cable."),
                    L(Quien.Aldana, "No se cortó nada. Alguien lo apagó. Antes de entrar, quiero ver que siguen sabiendo moverse juntos."),
                    L(Quien.Kes, "Tres soldados, un blindado y un solo plan. Puedo contarlos."),
                    L(Quien.Doc, "Y yo puedo remendarlos. Preferiría no estrenar la libreta hoy."),
                    R(Quien.Krell, "A quien escuche: el valle está en orden. No vengan. Sería descortés obligarme a repetirlo."),
                },
                Despues = new[]
                {
                    L(Quien.Kes, "Entrenamiento completo. Sin bajas, salvo los muñecos."),
                    L(Quien.Vega, "Los muñecos se lo buscaron."),
                    L(Quien.Aldana, "Interceptamos una señal débil en la aldea del norte. Un civil pide ayuda en código."),
                    L(Quien.Doc, "¿Sabemos en qué estado está?"),
                    L(Quien.Aldana, "Sabemos que sigue transmitiendo. Salimos esta noche."),
                },
                Radio = new[] { new Aviso(14f, null, Quien.Aldana, "Es práctica, pero háganla en serio. Allá afuera no hay segunda vuelta.") },
                Diario = "Libreta de Doc, víspera. Vega no durmió. Kes revisó el blindado dos veces. Del otro lado de los cerros no se ve ni una luz.",
            },
            new CapituloDeCampana
            {
                Numero = 1, Id = "n1", Titulo = "CAPITULO 1 · LA VOZ EN LA ALDEA", Mision = "Nivel 1 · Rescate en la aldea", Fondo = Fondo.Aldea,
                Escenas = new[] { "SC_Gameplay" },
                Antes = new[]
                {
                    L(Quien.Aldana, "La señal sale de un refugio al norte de la aldea. El enemigo tiene el centro."),
                    R(Quien.Tadeo, "...si alguien recibe esto: me llamo Tadeo. Vienen casa por casa. Sé dónde está el que manda."),
                    L(Quien.Vega, "Sabe dónde está el que manda. Me cae bien."),
                    L(Quien.Kes, "O es una carnada. El centro es un embudo; entran cuatro calles."),
                    L(Quien.Aldana, "Toman el centro, lo sacan y vuelven al helicóptero. Vivo, escuadra. Muerto no me cuenta nada."),
                    L(Quien.Doc, "Ni a mí. Y yo pregunto mejor."),
                },
                Despues = new[]
                {
                    L(Quien.Doc, "Deshidratado, asustado y entero. Tomá despacio."),
                    L(Quien.Tadeo, "Yo les instalé las antenas. Me dijeron que eran para avisar incendios."),
                    L(Quien.Vega, "¿Vos apagaste el valle?"),
                    L(Quien.Tadeo, "Yo puse el interruptor. El dedo es de Krell. Manda desde el viejo cuartel, detrás de la autopista."),
                    L(Quien.Aldana, "Guardá el enojo, Vega. Nos acaba de dar la puerta de entrada."),
                    L(Quien.Kes, "Cuartel, torretas, muralla. Va a haber que volar cosas."),
                    L(Quien.Vega, "Ya me estoy sintiendo mejor."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Aldana, "Avancen juntos. Primero el centro; el refugio queda al norte."),
                    new Aviso(70f, null, Quien.Tadeo, "¿Son ustedes? Oigo pasos afuera. No sé cuánto aguanta esta puerta."),
                },
                Diario = "Libreta de Doc. Paciente 1: Tadeo Ríos. Heridas leves. La culpa no se la puedo vendar.",
            },
            new CapituloDeCampana
            {
                Numero = 2, Id = "moto", Titulo = "CAPITULO 2 · EL SENDERO QUEMADO", Mision = "En vehículo · Moto: sendero quemado", Fondo = Fondo.Campamento,
                Escenas = new[] { "Secuencia_Moto" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Sin radio, lo que nos contó Tadeo no sale del valle. El parte va en moto hasta la columna o no va."),
                    L(Quien.Vega, "Voy yo. Me crié en ese monte."),
                    L(Quien.Kes, "Hay viento arremolinado sobre el bosque quemado. Dos embudos desde que miro."),
                    L(Quien.Aldana, "Luz roja es que ya te apuntan. Cambiá de línea y no frenes a pelear."),
                    L(Quien.Doc, "Y volvé entero. No tengo ganas de abrir la libreta por vos."),
                },
                Despues = new[]
                {
                    L(Quien.Vega, "Parte entregado. La columna sabe que el valle contesta."),
                    L(Quien.Aldana, "Buen trabajo. Van a venir, pero necesitan saber por dónde."),
                    L(Quien.Tadeo, "Eso está en el disco del cuartel. Las rutas, las guardias, todo."),
                    L(Quien.Kes, "Entonces ya sabemos qué puerta golpear."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Aldana, "Te seguimos por el humo, Vega. No te salgas del sendero."),
                    new Aviso(90f, null, Quien.Kes, "Embudo a tu izquierda. No le apuestes carreras."),
                },
                Diario = "Libreta de Doc. Vega volvió con la cara negra de hollín. Dice que el monte de su infancia ya no está.",
            },
            new CapituloDeCampana
            {
                Numero = 3, Id = "n2", Titulo = "CAPITULO 3 · LA CASA DEL CORONEL", Mision = "Nivel 2 · Asalto al cuartel", Fondo = Fondo.Cuartel,
                Escenas = new[] { "SC_Operacion" },
                Antes = new[]
                {
                    L(Quien.Tadeo, "El centro de datos está detrás de dos puestos. Si copian el disco, sabemos todo lo que planea."),
                    L(Quien.Aldana, "Torretas, portón, datos. Después salen. No vamos a conquistar el cuartel."),
                    L(Quien.Vega, "¿Y si me encuentro al coronel en el pasillo?"),
                    L(Quien.Aldana, "Seguís de largo."),
                    L(Quien.Kes, "Hay un blindado en el patio. Lo arreglo y nos vamos en él."),
                    R(Quien.Krell, "Comandante Aldana. Sé que sus muchachos están cerca. Todavía pueden volver a casa."),
                    R(Quien.Aldana, "Están yendo a casa de gente que usted encerró. Cambio y fuera."),
                },
                Despues = new[]
                {
                    L(Quien.Doc, "Estamos los tres. Vuelvo a respirar."),
                    L(Quien.Tadeo, "El disco habla de una columna de refuerzo. Entra por el puente del río dentro de dos días."),
                    L(Quien.Kes, "Y hay una orden: si ven tropas propias, vuelan el puente. El valle queda cerrado."),
                    L(Quien.Vega, "La columna que viene es la nuestra, ¿no?"),
                    L(Quien.Aldana, "Es la nuestra. Sin puente no llegan, y sin ellos no aguantamos una semana."),
                    R(Quien.Krell, "Se llevaron algo mío. Lo anoto, comandante. Soy muy ordenado."),
                },
                Radio = new[]
                {
                    new Aviso(16f, null, Quien.Tadeo, "Estoy en su frecuencia. Los puestos alimentan al centro de datos: primero uno, después el otro."),
                    new Aviso(110f, null, Quien.Aldana, "Van bien. No se separen en el patio."),
                },
                Diario = "Libreta de Doc. Krell dijo el apellido del comandante como quien saluda a un vecino. A Aldana no le gustó nada.",
            },
            new CapituloDeCampana
            {
                Numero = 4, Id = "vias", Titulo = "CAPITULO 4 · PLAYA DE MANIOBRAS", Mision = "Catástrofes · Playa de maniobras", Fondo = Fondo.Cuartel,
                Escenas = new[] { "Amb_Vias" },
                Antes = new[]
                {
                    L(Quien.Kes, "Krell mueve munición por tren hacia el puente. Los trenes no paran por nadie."),
                    L(Quien.Aldana, "Cortan las balizas, le sacan el blindaje al helicóptero y lo bajan."),
                    L(Quien.Aldana, "Después desvían el tren de munición: dos palancas, y a sostener la cabina de señales."),
                    L(Quien.Tadeo, "Las balizas son mías. Las instalé yo. Se apagan con la llave del costado."),
                    L(Quien.Vega, "Mirá a los dos lados antes de cruzar. Me lo decía mi vieja."),
                    L(Quien.Doc, "Por una vez, hacele caso a alguien."),
                },
                Despues = new[]
                {
                    L(Quien.Kes, "Tren desviado. La munición duerme en una vía muerta."),
                    L(Quien.Aldana, "Sin ese tren, el puente tiene poca guardia por unas horas."),
                    L(Quien.Tadeo, "Van a querer volarlo antes de perderlo."),
                    L(Quien.Doc, "Entonces no hay tiempo para dormir. Otra vez."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Aldana, "Primero miren la vía. El helicóptero puede esperar."),
                    new Aviso(75f, null, Quien.Tadeo, "Una baliza menos y el helicóptero se queda sin techo."),
                    new Aviso(125f, null, Quien.Tadeo, "Las palancas de agujas están una a cada lado. Crucen entre tren y tren."),
                },
                Diario = "Libreta de Doc. Contamos vagones toda la noche. Nadie se durmió: el suelo temblaba cada pocos minutos.",
            },
            new CapituloDeCampana
            {
                Numero = 5, Id = "n3", Titulo = "CAPITULO 5 · EL UNICO PASO", Mision = "Nivel 3 · Puente cortado", Fondo = Fondo.Puente,
                Escenas = new[] { "SC_Nivel3" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Tres cargas en el puente. Las desactivan y aguantan la otra orilla hasta que llegue la columna."),
                    L(Quien.Kes, "El blindado abre camino. Si lo perdemos, no pasamos la barricada."),
                    L(Quien.Vega, "Desactivar bombas. Lo contrario de mi trabajo."),
                    L(Quien.Doc, "Te vendría bien ampliar horizontes."),
                    L(Quien.Tadeo, "Las cargas tienen detonador por cable, no por radio. No puedo cortarlo desde acá. Lo siento."),
                    L(Quien.Aldana, "No pidas perdón. Avisá si cambia algo."),
                },
                Despues = new[]
                {
                    L(Quien.Kes, "Tres de tres. El puente sigue de pie."),
                    L(Quien.Vega, "Ahí vienen las luces. Nunca me alegré tanto de ver un camión."),
                    L(Quien.Aldana, "La columna trae combustible para un día. Krell tiene una refinería entera."),
                    L(Quien.Tadeo, "De ahí salen sus blindados. Y ahí trabaja la mitad de mi pueblo, a la fuerza."),
                    L(Quien.Doc, "Entonces entramos en silencio. Nada de fuegos artificiales con gente adentro."),
                    L(Quien.Vega, "En silencio. Puedo intentarlo. No prometo que me salga."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Kes, "Pegados al blindado. Yo miro las alturas."),
                    new Aviso(100f, "cargas", Quien.Tadeo, "Veo el circuito: tres cargas, repartidas a lo largo del puente. Sin apuro, pero rápido."),
                    new Aviso(200f, "asegurar", Quien.Aldana, "Puente limpio. La columna está en camino: esa orilla es de ustedes."),
                },
                Diario = "Libreta de Doc. Vega desactivó una carga y se quedó mirándose las manos un rato largo. No hizo ningún chiste.",
            },
            new CapituloDeCampana
            {
                Numero = 6, Id = "lancha", Titulo = "CAPITULO 6 · RIO ABAJO", Mision = "En vehículo · Lancha: río abajo", Fondo = Fondo.Puente,
                Escenas = new[] { "Secuencia_Lancha" },
                Antes = new[]
                {
                    L(Quien.Tadeo, "Una lancha salió del puente con los códigos de las repetidoras. Si llega al dique, Krell me apaga para siempre."),
                    L(Quien.Aldana, "No va a llegar. Kes maneja, vos tirás."),
                    L(Quien.Kes, "Dejan minas en el canal. Se revientan antes de que las pisemos."),
                    L(Quien.Vega, "Yo me quedo a cuidar el puente. No me entusiasma nadar."),
                },
                Despues = new[]
                {
                    L(Quien.Kes, "Le dimos al motor. Se fue a pique con los códigos."),
                    L(Quien.Tadeo, "Entonces la red del valle vuelve a ser mía. Gracias."),
                    L(Quien.Aldana, "Falta el combustible de sus blindados. Ya sabemos dónde está."),
                    L(Quien.Doc, "Vuelvan despacio. Ya me alcanza con los que tengo."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Kes, "Agarrate. El río viene crecido."),
                    new Aviso(90f, null, Quien.Tadeo, "Los escucho cortar el agua. Les quedan pocas boyas."),
                },
                Diario = "Libreta de Doc. Kes llegó empapada y no quiso cambiarse hasta dejar el motor seco.",
            },
            new CapituloDeCampana
            {
                Numero = 7, Id = "n4", Titulo = "CAPITULO 7 · HUMO SOBRE EL VALLE", Mision = "Nivel 4 · Refinería en llamas", Fondo = Fondo.Refineria,
                Escenas = new[] { "SC_Nivel4" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Entran sin ser vistos, cargan los tanques y salen por el portón norte antes de la detonación."),
                    L(Quien.Tadeo, "Los turnos se encierran en los galpones de noche. Lejos de los tanques. Lo comprobé tres veces."),
                    L(Quien.Kes, "Portón sur o la brecha del oeste. Voto por la brecha."),
                    L(Quien.Vega, "Voto por la brecha. ¿Vieron? Estoy madurando."),
                    R(Quien.Krell, "Aldana, su técnico tiene familia. Sería una lástima que la confundiéramos con un saboteador."),
                    L(Quien.Tadeo, "...Mi hermana. Sigan. Si paramos ahora, gana con una sola frase."),
                },
                Despues = new[]
                {
                    L(Quien.Vega, "Se ve desde acá. Toda la noche naranja."),
                    L(Quien.Doc, "Tadeo, tu hermana está en la lista de los que cruzaron el puente. Yo misma la atendí."),
                    L(Quien.Tadeo, "¿Está...? Gracias. Gracias, Doc."),
                    L(Quien.Aldana, "Sin combustible sus blindados se quedan donde están. Se va a replegar a la antena del cerro."),
                    L(Quien.Tadeo, "Desde esa antena puede pedir apoyo de afuera. O nosotros podemos contarle al país qué pasó."),
                    L(Quien.Kes, "Entonces llegamos primero."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Aldana, "Silencio de radio salvo urgencia. Paciencia: los reflectores repiten el mismo barrido."),
                    new Aviso(120f, "huir", Quien.Vega, "Detonadores armados. Ahora sí: ¡corran!"),
                },
                Diario = "Libreta de Doc. Noventa y un trabajadores cruzaron el puente. A uno le di mi abrigo.",
            },
            new CapituloDeCampana
            {
                Numero = 8, Id = "temporal", Titulo = "CAPITULO 8 · OJO DEL TEMPORAL", Mision = "Catástrofes · Ojo del temporal", Fondo = Fondo.Antena,
                Escenas = new[] { "Amb_Temporal" },
                Antes = new[]
                {
                    L(Quien.Doc, "Se viene un huracán encima del caserío. Todavía hay gente en los sótanos."),
                    L(Quien.Aldana, "Sin baliza el helicóptero no nos encuentra. Junten combustible y enciendan el generador."),
                    L(Quien.Tadeo, "Con ese viento las balas se van de costado. Las paredes cubren."),
                    L(Quien.Vega, "¿Y si el viento me lleva?"),
                    L(Quien.Kes, "Te anoto como carga perdida."),
                },
                Despues = new[]
                {
                    L(Quien.Doc, "Subimos a diecisiete vecinos. A uno en brazos."),
                    L(Quien.Aldana, "El helicóptero es nuestro hasta que se mueva el convoy."),
                    L(Quien.Tadeo, "El convoy lleva mi equipo para la antena. Sin eso no sale nada del valle."),
                    L(Quien.Vega, "Nunca pensé que me iba a gustar tanto un techo."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Tadeo, "El ojo pasa en unos minutos. No se confíen de la calma."),
                    new Aviso(90f, null, Quien.Doc, "Hay un tornado suelto. A cubierto cuando suene."),
                },
                Diario = "Libreta de Doc. Diecisiete nombres nuevos, ninguno herido de bala. Fue un buen día raro.",
            },
            new CapituloDeCampana
            {
                Numero = 9, Id = "artillero", Titulo = "CAPITULO 9 · PUERTA ABIERTA", Mision = "En vehículo · Helicóptero: puerta abierta", Fondo = Fondo.Cruce,
                Escenas = new[] { "Secuencia_Artillero" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Tres camiones con el equipo de Tadeo. Sin ellos la antena es un fierro en un cerro."),
                    L(Quien.Kes, "Puerta abierta y arma montada. Vos poné el ojo, yo vuelo."),
                    L(Quien.Tadeo, "Krell tiene un tren blindado. Si llega al paso antes que el convoy, se acabó."),
                    L(Quien.Vega, "Yo voy en el primer camión. No me dejen mal."),
                    R(Quien.Krell, "Comandante, sus camiones hacen mucho polvo. Los veo desde acá."),
                },
                Despues = new[]
                {
                    L(Quien.Kes, "Convoy en la represa. Los equipos llegaron enteros."),
                    L(Quien.Tadeo, "Con esto puedo hablarle al país entero desde la antena."),
                    L(Quien.Aldana, "Entonces queda subir. Descansen una hora."),
                    L(Quien.Doc, "Una hora. La voy a controlar yo."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Kes, "Cohetes en las lomas. Reventalos en el aire."),
                    new Aviso(90f, null, Quien.Aldana, "Ese tren no puede llegar al paso. Es la prioridad."),
                },
                Diario = "Libreta de Doc. Desde arriba el valle parece intacto. Vega dice que así quiere recordarlo.",
            },
            new CapituloDeCampana
            {
                Numero = 10, Id = "n5", Titulo = "CAPITULO 10 · QUE SE ESCUCHE", Mision = "Nivel 5 · La antena", Fondo = Fondo.Antena,
                Escenas = new[] { "SC_Nivel5" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Cruzan el valle, silencian los morteros, suben a la cima y conectan el equipo de Tadeo."),
                    L(Quien.Tadeo, "Grabé todo: las órdenes del disco, los testimonios, los nombres. Necesito que la antena aguante unos minutos."),
                    L(Quien.Kes, "Hay francotiradores en las dos laderas. No se queden quietos en campo abierto."),
                    L(Quien.Doc, "Puse mis nombres también. Los de los dos bandos."),
                    L(Quien.Vega, "¿Y si no lo escucha nadie?"),
                    L(Quien.Aldana, "Lo vamos a haber dicho igual. Arriba."),
                },
                Despues = new[]
                {
                    R(Quien.Tadeo, "Salió. Entero. Ya lo están repitiendo en tres ciudades."),
                    L(Quien.Vega, "Bengalas verdes. Eso es que nos oyeron."),
                    R(Quien.Krell, "Ha sido usted muy ruidoso, comandante. Ahora van a venir todos. Yo también."),
                    L(Quien.Kes, "Está moviendo lo que le queda hacia el cruce. Es el único camino de salida."),
                    L(Quien.Aldana, "Si el cruce es nuestro cuando lleguen las autoridades, se terminó. Si es suyo, negocia."),
                    L(Quien.Doc, "Una más, entonces. Y después todos a dormir."),
                },
                Radio = new[]
                {
                    new Aviso(13f, null, Quien.Kes, "Valle largo y sin techo. De piedra en piedra."),
                    new Aviso(130f, "tomar", Quien.Tadeo, "Ya veo la antena en mi equipo. El conector está en la caseta de la cima."),
                    new Aviso(210f, "resistir", Quien.Aldana, "Transmitiendo. Que no la toquen."),
                },
                Diario = "Libreta de Doc. Escuché mi propia voz leyendo nombres en la radio de la columna. Varios hombres se sacaron el casco.",
            },
            new CapituloDeCampana
            {
                Numero = 11, Id = "dominio", Titulo = "CAPITULO 11 · EL CRUCE", Mision = "Dominio · Batalla por el cruce", Fondo = Fondo.Cruce,
                Escenas = new[] { "SC_Dominio", "SC_DominioBruma" },
                Antes = new[]
                {
                    L(Quien.Aldana, "Cinco posiciones. Cuantas más sostengamos, antes se cae él. Tienen la columna entera a sus órdenes."),
                    L(Quien.Vega, "¿Yo, dando órdenes?"),
                    L(Quien.Aldana, "Hace seis días eras el que no podía quedarse callado. Ahora sirve."),
                    L(Quien.Kes, "Krell va a pelear cada bandera. No persigan: sostengan."),
                    L(Quien.Tadeo, "La prensa está a unas horas. Lo que vean al llegar es lo que van a contar."),
                    R(Quien.Krell, "Venga, Aldana. Terminemos esto como gente seria."),
                },
                Despues = new[]
                {
                    R(Quien.Krell, "...Entiendo. Mis hombres van a dejar las armas. Pido que su médica los revise."),
                    L(Quien.Doc, "Ya estaban en la libreta, coronel. Siéntese ahí."),
                    L(Quien.Vega, "Mi viejo llamó. Dice que hice mucho ruido y que le debo un vidrio."),
                    L(Quien.Kes, "Las repetidoras están encendidas. El valle vuelve a contestar."),
                    L(Quien.Tadeo, "Esta vez me fijé para qué son."),
                },
                Radio = new[]
                {
                    new Aviso(14f, null, Quien.Aldana, "El centro vale doble. Tómenlo temprano y no lo regalen."),
                    new Aviso(180f, null, Quien.Tadeo, "Las cámaras de la ruta muestran autos de prensa. Aguanten."),
                },
                Diario = "Última página. Seis días. El cruce tiene flores puestas sobre las bolsas de arena. No sé quién las trajo.",
            },
        };

        // Cierre de la campana: una escena propia segun las bajas y las derrotas (ver RegistroDeCampana).
        public static readonly string[] NombresDeFinal = { "NADIE ATRAS", "EL VALLE ESPERO", "A TIEMPO, NO ENTEROS", "LO QUE COSTO" };

        public static readonly CapituloDeCampana[] Finales =
        {
            new CapituloDeCampana
            {
                Numero = -1, Id = "final_nadie", Titulo = "FINAL · NADIE ATRAS", Fondo = Fondo.Aldea, Escenas = new string[0],
                Antes = new Linea[0], Radio = new Aviso[0],
                Despues = new[]
                {
                R(Quien.Tadeo, "Las repetidoras están encendidas. Escuchen: el pueblo entero está hablando a la vez."),
                L(Quien.Vega, "Mi viejo pregunta si traje pan. Ni un abrazo, pan."),
                L(Quien.Doc, "Cerré la libreta. No tuve que anotar a ninguno de los nuestros."),
                L(Quien.Kes, "Revisé el blindado una vez más. Por costumbre."),
                L(Quien.Aldana, "Buen trabajo, escuadra. Nadie quedó atrás. Volvemos a casa."),
                },
            },
            new CapituloDeCampana
            {
                Numero = -1, Id = "final_espera", Titulo = "FINAL · EL VALLE ESPERO", Fondo = Fondo.Campamento, Escenas = new string[0],
                Antes = new Linea[0], Radio = new Aviso[0],
                Despues = new[]
                {
                L(Quien.Vega, "Mi viejo dice que aguantaron muchas noches sin luz. Tardamos demasiado."),
                R(Quien.Tadeo, "Hay casas que no contestan todavía. Sigo llamando."),
                L(Quien.Doc, "A nosotros no nos falta nadie. A varios vecinos, sí les faltó el médico."),
                L(Quien.Kes, "Podemos volver. Queda mucho por levantar."),
                L(Quien.Aldana, "Volvemos enteros. El valle pagó la espera, y eso no se olvida."),
                },
            },
            new CapituloDeCampana
            {
                Numero = -1, Id = "final_heridos", Titulo = "FINAL · A TIEMPO, NO ENTEROS", Fondo = Fondo.Antena, Escenas = new string[0],
                Antes = new Linea[0], Radio = new Aviso[0],
                Despues = new[]
                {
                R(Quien.Tadeo, "El mensaje salió a tiempo. Ya hay ambulancias en la ruta."),
                L(Quien.Doc, "Llegamos a tiempo para ellos. En la libreta también hay nombres nuestros."),
                L(Quien.Vega, "El que me cubrió no puede caminar. Le debo los chistes de un año."),
                L(Quien.Kes, "Faltaron veinte segundos. Yo los había contado."),
                L(Quien.Aldana, "Nadie vuelve igual. Antes de irnos, pasamos a ver a cada herido."),
                },
            },
            new CapituloDeCampana
            {
                Numero = -1, Id = "final_costo", Titulo = "FINAL · LO QUE COSTO", Fondo = Fondo.Refineria, Escenas = new string[0],
                Antes = new Linea[0], Radio = new Aviso[0],
                Despues = new[]
                {
                R(Quien.Krell, "Perdí, comandante. Mire a su alrededor y dígame si usted ganó."),
                L(Quien.Vega, "Callate. Ya no das órdenes."),
                L(Quien.Doc, "No me quedan páginas. Empecé otra libreta."),
                R(Quien.Tadeo, "Las repetidoras funcionan. Ojalá alcance para pedir perdón."),
                L(Quien.Kes, "Tarde y lastimados. Igual, el valle vuelve a tener luz."),
                L(Quien.Aldana, "Se ganó, y salió caro. La próxima orden la pienso dos veces."),
                },
            },
        };

        public static CapituloDeCampana EscenaFinal(FinalDeCampana f) => Finales[(int)f];
        public static CapituloDeCampana DeId(string id) { foreach (var c in Capitulos) if (c.Id == id) return c; return null; }

        public static CapituloDeCampana DeEscena(string escena)
        {
            // El mismo mapa jugado como mision de la libreta no es un capitulo de esta campana.
            var mision = SP.Campana.MisionActiva.Actual;
            if (mision != null && mision.Mapa == escena || SP.Horda.HordaActiva.Mapa == escena) return null;
            foreach (var c in Capitulos) foreach (var e in c.Escenas) if (e == escena) return c;
            return null;
        }

        public static IEnumerable<Linea> TodasLasLineas()
        {
            foreach (var c in Capitulos)
            {
                foreach (var l in c.Antes) yield return l;
                foreach (var l in c.Despues) yield return l;
                foreach (var a in c.Radio) yield return a.Linea;
            }
            foreach (var f in Finales) foreach (var l in f.Despues) yield return l;
        }
    }
}
