using System;
using System.Collections.Generic;

namespace SP.Tutorial
{
    // Lo que dice el tutorial cuando se juega con el dedo: tabla "texto de teclado -> texto tactil". Se aplica en un solo lugar por vista
    // (TutorialUI y CartelDeModo); la voz sale del texto ya cambiado y el manifiesto de voces toma las frases de Voces.
    // La clave es el comienzo del texto original (asi los que llevan contadores, "(1/3)", caen en la misma fila).
    public static class TextosTactiles
    {
        // Pruebas: fuerza la respuesta. null = segun el dispositivo.
        public static bool? Forzado;
        public static bool Activo => Forzado ?? SP.Player.PerfilesEnPantalla.EsTactil;

        public static string De(string texto) => Activo ? Buscar(texto) : texto;

        public static string Buscar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            string mejor = null, valor = null;
            foreach (var f in Tabla)
                if ((mejor == null || f.Key.Length > mejor.Length) && texto.StartsWith(f.Key, StringComparison.Ordinal)) { mejor = f.Key; valor = f.Value; }
            if (valor != null) return valor;
            for (int i = 0; i < Reglas.Length; i += 2) texto = texto.Replace(Reglas[i], Reglas[i + 1]);
            return texto;
        }

        public static string Cabecera(int indice, int total) => Activo ? $"{indice + 1} / {total}" : $"{indice + 1} / {total}   ·   [F8] SALTAR";

        // Con el dedo el panel va arriba a la izquierda del centro (a la derecha estan los botones) y sin agrandar; en computadora, 20 % mas grande.
        public static void UbicarPanel(UnityEngine.RectTransform panel, UnityEngine.Vector2 enComputadora, float k)
        {
            bool dedo = Activo;
            if (!dedo) k *= 1.2f;
            var ancla = new UnityEngine.Vector2(dedo ? 0f : 1f, 1f);
            if (panel.pivot != ancla) { panel.anchorMin = panel.anchorMax = panel.pivot = ancla; panel.anchoredPosition = dedo ? new UnityEngine.Vector2(200f, -112f) : enComputadora; }
            panel.localScale = new UnityEngine.Vector3(k, k, 1f);
        }

        // El resto del tutorial completo: pares "dice con teclado" -> "dice con el dedo", aplicados en orden.
        static readonly string[] Reglas =
        {
            "SHIFT + CLIC DERECHO sobre un aliado", "ELEGIR sobre un aliado",
            "mantené SHIFT y hacé CLIC DERECHO sobre él", "tocá ELEGIR",
            "hacé CLIC DERECHO en el SUELO", "apuntá al SUELO y tocá ENVIAR",
            "CLIC DERECHO en el suelo", "ENVIAR al suelo",
            "Apuntá al piso (no a una pared) y clic derecho.", "Apuntá al piso, no a una pared, y tocá ENVIAR.",
            "Girá el mouse", "Deslizá el dedo",
            "Arrastrá un recuadro con el CLIC IZQUIERDO alrededor de tus 2 aliados (columnas celestes), o G+A.", "Mantené SELECCIONAR y con otro dedo arrastrá un cuadro sobre tus 2 aliados.",
            " Rueda del mouse: zoom hacia donde apuntás con el cursor.", " Dos dedos: zoom.",
            "Mantené el clic izquierdo y arrastrá un recuadro que los incluya a los dos.", "Mantené SELECCIONAR y arrastrá otro dedo sobre los dos.",
            "Clic DERECHO sobre el CÍRCULO VERDE", "Tocá el CÍRCULO VERDE", " (Rueda del mouse: zoom hacia el cursor.)", "",
            "Apuntá al círculo verde y clic derecho.", "Tocá el círculo verde.",
            "Hacé un CLIC IZQUIERDO en la pantalla: el mouse vuelve a controlar la cámara.", "Ya podés girar la cámara deslizando el dedo.",
            "Clic izquierdo: el mouse vuelve a la cámara", "La cámara vuelve a tu dedo", "Hace falta un clic para capturar el mouse otra vez.", "No hace falta tocar nada más.",
            "Mantené SHIFT y caminá adelante (W)", "Empujá el stick a fondo hacia adelante",
            "Mantené SHIFT mientras caminás hacia adelante con W:", "Empujá el stick hasta el borde hacia adelante:",
            "SHIFT izquierdo y W a la vez.", "El stick bien arriba, hasta el borde.", "Soltá SHIFT: volvés a caminar", "Aflojá el stick: volvés a caminar",
            "Soltá SHIFT: volvés al paso normal.", "Aflojá el stick: volvés al paso normal.", "Dejá de apretar SHIFT sin dejar de caminar.", "Seguí empujando, pero menos.",
            "Mantené X: te agachás", "AGACHAR: te agachás", "Mantené apretada la tecla X:", "Tocá AGACHAR:",
            "Está abajo a la izquierda del teclado, al lado de la C.", "Está a la izquierda, arriba del stick.",
            "Soltá X", "Tocá AGACHAR otra vez", "Soltá la tecla X", "Tocá AGACHAR otra vez", "Dejá de apretar X", "Tocá AGACHAR de nuevo",
            "ESPACIO: saltás", "SALTO: saltás", "Apretá la barra ESPACIADORA:", "Tocá SALTO:", "Barra espaciadora.", "Botón SALTO.",
            "Mantené el CLIC DERECHO: apuntás", "MIRA: apuntás", "Mantené apretado el CLIC DERECHO:", "Tocá el botón MIRA:",
            "Mantené el botón derecho del mouse apretado (no lo sueltes todavía).", "Tocá MIRA una vez: queda puesta.",
            "Seguí manteniendo el clic derecho un segundo más.", "Dejá la mira puesta un segundo más.",
            "Sin soltar el clic derecho, dispará con el CLIC IZQUIERDO.", "Con la mira puesta, mantené FUEGO.", "Con el derecho apretado, clic izquierdo para disparar.", "Con la mira puesta, tocá FUEGO.",
            "Soltá el clic derecho:", "Tocá MIRA otra vez:", "Basta con soltar el botón derecho.", "Basta con tocar MIRA.",
            "Sin soltar:", "Con la mira puesta:",
            "1 / 2 / 3 o rueda: cambiás de arma", "ARMA: cambiás de arma", "Cambiá de arma con [1] [2] [3] (o la rueda del mouse).", "Cambiá de arma con el botón ARMA.",
            "Apretá 2 o 3 (o girá la rueda del mouse).", "Tocá ARMA.", "Dispará y recargá con R", "Dispará y tocá RECARGA", "y apretá [R]", "y tocá RECARGA",
            "Primero gastá una bala con el clic izquierdo:", "Primero gastá una bala con FUEGO:",
            "Mantené el CLIC DERECHO con esta arma:", "Tocá MIRA con esta arma:", "Clic derecho mantenido con el arma que acabas de elegir.", "Tocá MIRA con el arma que elegiste.",
            "F: das un tajo", "CUCHILLO: das un tajo", "Apretá [F]:", "Tocá CUCHILLO:", "Tecla F.", "Botón CUCHILLO.", "[F]", "CUCHILLO",
            "Mantené G: se dibuja la curva", "Mantené GRANADA: se dibuja la curva", "Mantené apretada la tecla [G]:", "Mantené el botón GRANADA:",
            "Mantené G sin soltarla.", "No levantes el dedo de GRANADA.", "Soltá G: la lanzás", "Levantá el dedo: la lanzás", "SOLTÁ [G]", "levantá el dedo",
            " (Clic derecho o Esc: la guardás.)", "", "Soltá la tecla G.", "Levantá el dedo de GRANADA.",
            "Mantené T: aparecen las coberturas", "Mantené COBERTURAS: aparecen", "Mantené apretada la tecla [T]:", "Mantené el botón COBERTURAS:",
            " Soltando la tecla se esconden.", " Al levantar el dedo se esconden.", "La tecla T está arriba de la F y la G.", "COBERTURAS está arriba, al lado de la pausa.",
            "Soltá T: se esconden", "Levantá el dedo: se esconden", "Soltá la tecla [T]:", "Levantá el dedo:", "Dejá de apretar T.", "No toques COBERTURAS.",
            "TAB: pasa a la vista táctica (RTS)", "VISTA: pasa a la vista táctica", "Presioná [TAB]:", "Tocá VISTA:", "TAB está encima de Bloq Mayús.", "VISTA está arriba, al lado de la pausa.",
            "TAB: volvés", "VISTA: volvés", "Presioná [TAB] otra vez", "Tocá VISTA otra vez", "TAB alterna", "VISTA alterna",
            "Mantené Q: se abre el radial de órdenes", "Mantené ÓRDENES: se abre el radial", "Mantené apretada la tecla [Q]:", "Mantené el botón ÓRDENES:",
            "Mantené Q sin soltarla. Un TOQUE corto de Q", "No levantes el dedo de ÓRDENES. Un toque corto",
            "Mové el mouse hacia ARRIBA (POSEER), seguí hacia AFUERA hasta POSEER A ESTE y soltá Q", "Arrastrá el dedo hacia ARRIBA (POSEER), seguí hacia AFUERA hasta POSEER A ESTE y levantalo",
            "Soltá Q", "Levantá el dedo", "soltá Q", "levantá el dedo",
            "[Q]", "ÓRDENES", "Q → ", "ÓRDENES → ", "mantené Q", "mantené ÓRDENES", "Mantené Q", "Mantené ÓRDENES", "de mantener Q", "de mantener ÓRDENES",
            "(En este paso [E] está desactivado para que practiques el radial.)", "(En este paso USAR está desactivado para que practiques el radial.)",
            "[E]", "USAR", "F4: activa el modo dios", "DIOS: activa el modo dios", "Apretá [F4]:", "Tocá DIOS:", "Tecla F4, arriba del teclado.", "El botón DIOS está arriba.",
            "F4 otra vez", "DIOS otra vez", "Apretá [F4] de nuevo", "Tocá DIOS de nuevo", "Tecla F4.", "Botón DIOS.",
            "(W A S D)", "con el stick", "Presioná 2: pasás al cañón", "Tocá CAÑÓN: pasás al cañón", "Presioná [2]:", "Tocá CAÑÓN:",
            "1 conductor · 2 cañón · 3 metralleta · 4 pasajero.", "Arriba tenés MANEJAR, CAÑÓN, METRALLA y PASAJERO.",
            "Primero apretá [2] para sentarte", "Primero tocá CAÑÓN para sentarte", "[3] la metralleta", "METRALLA: la metralleta", "apretá [3]", "tocá METRALLA",
            "Soltá y volvé al cañón [2]", "Volvé al CAÑÓN", "y apretá [2]", "y tocá CAÑÓN", "[2]", "CAÑÓN",
            "Clic derecho: mirás", "MIRA: mirás", "Con el CLIC DERECHO", "Con el botón MIRA", "Soltá el clic derecho", "Tocá MIRA otra vez", "Soltá el botón derecho", "Tocá MIRA otra vez",
            "Apuntá el cañón con el mouse", "Apuntá el cañón con el dedo", "con el mouse", "con el dedo", "Mové el mouse", "Deslizá el dedo", "Subí y bajá el mouse: la mira sigue tu mano.", "Subí y bajá el dedo: la mira lo sigue.",
            "Clic izquierdo mantenido.", "Mantené FUEGO.", "Dispará con el CLIC IZQUIERDO", "Dispará con el botón FUEGO", "Dispará el cañón (clic izquierdo)", "Dispará el cañón con FUEGO",
            "X agachado y quieto", "AGACHAR (o mantené USAR) y quedate quieto", "CLIC DERECHO en el círculo verde", "Tocá el círculo verde",
            "mové el MOUSE", "deslizá el dedo", "Mové el MOUSE", "Deslizá el dedo", "CORRER CON SHIFT", "CORRER CON EL STICK", "[G]", "GRANADA", "[3]", "botón METRALLA",
            "CLIC IZQUIERDO", "botón FUEGO", "clic izquierdo", "FUEGO", "CLIC DERECHO", "botón MIRA", "clic derecho", "MIRA",
        };

        // La ayuda animada va arriba, entre la tarjeta del tutorial y los botones: no tapa el stick ni AGACHAR.
        public static void UbicarAyuda(UnityEngine.RectTransform panel)
        {
            if (!Activo) return;
            panel.anchorMin = panel.anchorMax = new UnityEngine.Vector2(0.5f, 1f); panel.pivot = new UnityEngine.Vector2(0f, 1f);
            panel.anchoredPosition = new UnityEngine.Vector2(22f, -135f);
        }

        // El panel de ordenes de Captura de puestos va a la derecha del stick (a la izquierda del todo tapaba los controles).
        public static void UbicarMando(UnityEngine.RectTransform panel)
        {
            if (!Activo) return;
            panel.anchoredPosition = new UnityEngine.Vector2(188f, -20f);
            panel.localScale = UnityEngine.Vector3.one * 0.85f;
        }

        // Fichas de teclas: "Tab RMB" -> "VISTA TOCÁ".
        public static string Fichas(string fichas)
        {
            if (!Activo || string.IsNullOrEmpty(fichas)) return fichas;
            if (Layouts.TryGetValue(fichas, out var v)) return v;
            var salida = new List<string>();
            foreach (var f in fichas.Split(' '))
            {
                if (f == "+") continue;
                var t = Ficha.TryGetValue(f, out var s) ? s : f;
                if (!salida.Contains(t)) salida.Add(t);
            }
            return string.Join(" ", salida);
        }

        static readonly Dictionary<string, string> Layouts = new Dictionary<string, string>
        {
            { "W A S D", "STICK" }, { "W A S D E", "STICK USAR" }, { "LMB W A S D", "FUEGO STICK" }, { "Tab RMB", "VISTA TOCÁ" },
            { "F2 M + LMB", "EJÉRCITO TOCÁ" }, { "Z + LMB", "CUARTEL TOCÁ" }, { "Ñ Enter", "TIENDA" }, { "LMB + Q", "TOCÁ" }, { "M + LMB", "TOCÁ" }, { "LMB F1", "OBRERO TOCÁ" },
        };
        static readonly Dictionary<string, string> Ficha = new Dictionary<string, string>
        {
            { "MOUSE", "ARRASTRÁ" }, { "LMB", "FUEGO" }, { "RMB", "TOCÁ" }, { "W", "STICK" }, { "A", "STICK" }, { "S", "STICK" }, { "D", "STICK" },
            { "F4", "DIOS" }, { "G", "GRANADA" }, { "X", "AGACHAR" }, { "Shift", "STICK" }, { "1", "ARMA" }, { "3", "METRALLA" },
            { "E", "USAR" }, { "F", "CUCHILLO" }, { "C", "SOLDADO" }, { "R", "RECARGA" }, { "Q", "ÓRDENES" }, { "Tab", "VISTA" },
            { "Espacio", "SALTO" }, { "2", "CAÑÓN" }, { "T", "ÁRBOL" },
        };

        static readonly Dictionary<string, string> Tabla = new Dictionary<string, string>
        {
            // ---- tutorial basico (y lo que comparte con el completo)
            { "MOVERSE CON W A S D", "MOVERSE CON EL STICK" },
            { "Mirá alrededor con el MOUSE", "Mirá alrededor con el dedo" },
            { "Mové el MOUSE: mirá a los costados y después arriba y abajo.", "Arrastrá un dedo por la derecha de la pantalla: mirá a los costados y después arriba y abajo." },
            { "Si la cámara no gira, hacé clic dentro", "Apoyá el dedo en un lugar sin botones y deslizalo." },
            { "Apretá cada tecla y caminá.", "Empujá el stick de abajo a la izquierda hacia los cuatro lados y caminá." },
            { "W · adelante", "Stick · adelante" }, { "A · izquierda", "Stick · izquierda" }, { "S · atrás", "Stick · atrás" }, { "D · derecha", "Stick · derecha" },
            { "Apuntá al ENEMIGO ROJO y dispará con el CLIC IZQUIERDO.", "Apuntá al ENEMIGO ROJO y mantené el botón FUEGO. A LA CABEZA = 1 TIRO." },
            { "Llevá el punto de la mira sobre el soldado.", "Arrastrá el dedo hasta poner la mira sobre el soldado. Si no hay balas, tocá RECARGA." },
            { "Apretá C: controlás a un aliado", "Tocá SOLDADO: controlás a un aliado" },
            { "Tocá [C]: pasás al aliado más cercano.", "Tocá el botón SOLDADO: pasás al aliado más cercano." },
            { "Tocá C una vez, sin mantenerla.", "Un toque corto en SOLDADO. Tus aliados tienen la columna celeste." },
            { "Apuñalá al enemigo con F", "Apuñalá al enemigo con CUCHILLO" },
            { "Acercate al ENEMIGO ROJO (a 2 m) y dale tajos con [F]", "Acercate al ENEMIGO ROJO, a 2 metros, y tocá CUCHILLO hasta derribarlo. No gasta balas." },
            { "Tecla F. El cuchillo llega a 2 m", "El cuchillo llega a 2 metros: andá de frente al enemigo." },
            { "Mantené E junto al caído", "Mantené USAR junto al caído" },
            { "Un aliado CAYÓ (columna roja). Acercate y MANTENÉ [E]", "Un aliado CAYÓ, columna roja. Acercate y MANTENÉ el botón USAR hasta que se levante." },
            { "Pegate al caído y no sueltes E.", "Pegate al caído y no levantes el dedo de USAR." },
            { "TAB: pasa a la vista táctica (RTS)", "VISTA: pasa a la vista táctica" },
            { "Presioná [TAB]: la cámara sube", "Tocá el botón VISTA, arriba: la cámara sube y ves el mapa desde arriba." },
            { "TAB está encima de Bloq Mayús.", "VISTA está arriba, al lado de la pausa." },
            { "CLIC DERECHO en el círculo verde", "Tocá el círculo verde" },
            { "Tus 2 aliados ya están seleccionados:", "Tus 2 aliados ya están seleccionados: tocá el CÍRCULO VERDE y caminan hasta allí." },
            { "Apuntá al círculo verde y clic derecho.", "Un toque sobre el círculo verde. Cerca del círculo alcanza." },
            { "Clic derecho en el círculo verde", "Tocá el círculo verde." },
            { "TAB: volvés a primera persona", "VISTA: volvés a primera persona" },
            { "Presioná [TAB] otra vez: volvés", "Tocá VISTA otra vez: volvés a mirar por los ojos de tu soldado." },
            { "TAB alterna entre la vista táctica", "El botón VISTA alterna entre la vista táctica y la primera persona." },
            { "Subí al tanque con E", "Subí al tanque con USAR" },
            { "Caminá hasta el CÍRCULO VERDE del tanque y apretá [E]", "Caminá hasta el CÍRCULO VERDE del tanque y tocá USAR para subir." },
            { "Parate dentro del círculo del piso, junto al tanque, y apretá E.", "Parate dentro del círculo del piso, junto al tanque, y tocá USAR." },
            { "Presioná 2: pasás al cañón", "Tocá CAÑÓN: pasás al cañón" },
            { "Presioná [2]: te sentás en el CAÑÓN del tanque.", "Tocá el botón CAÑÓN: te sentás en el cañón del tanque." },
            { "1 conductor · 2 cañón", "Arriba tenés MANEJAR, CAÑÓN, METRALLA y PASAJERO." },
            { "¡Vienen enemigos! Apuntá con el mouse", "¡Vienen enemigos! Arrastrá el dedo para apuntar y tocá FUEGO para disparar el cañón." },
            { "Mové el mouse para apuntar el cañón", "Deslizá el dedo hacia los soldados rojos y tocá FUEGO." },

            // ---- avisos de la campana (dicen teclas fuera del tutorial)
            { "Avanzá con [WASD] y dispará con clic izquierdo", "Avanzá con el stick y dispará con el botón FUEGO" },
            { "Mantené [ESPACIO] para saltar", "Mantené SALTAR para saltarla" },
            { "[ESPACIO / CLIC] SIGUIENTE", "TOCÁ SIGUIENTE" },

            // ---- carteles de Estrategia y de Captura de puestos
            { "Flechas/bordes: camara", "Un dedo mueve la camara, dos acercan.\nMantené SELECCIONAR y arrastrá otro dedo.\nTocá para ordenar.\nCada 30 s sale un miliciano." },
            { "TIENDA  [Ñ]", "TIENDA" }, { "CONMIGO  [INSERT]", "CONMIGO" }, { "DEFENDER  [INICIO]", "DEFENDER" },
            { "TU TROPA ACTÚA SOLA", "TU TROPA ACTÚA SOLA  ·  MANTENÉ ÓRDENES SOBRE UNA UNIDAD: TE SIGUE" },
            { "GRUPOS: TECLADO NUM. 1-4", "GRUPOS G1 A G4" },
            { "FLECHAS: ELEGIR Y ENVIAR", "TOCÁ LA BANDERA, LA SECCION Y LA UNIDAD. X: CERRAR" },
            { " PUNTOS  ·  [Ñ] COMPRAR", " PUNTOS  ·  TIENDA: COMPRAR  ·  TOCÁ UNA BANDERA: VAN" },

            { "[Q] MANTENER → DEMOLER", "MANTENÉ ÓRDENES → DEMOLER" },
            { "Clic derecho: moverte / atacar", "Tocá: moverte / atacar  ·  1-4: habilidades  ·  RELEVO, VOLVER y TIENDA arriba  ·  ATACAR: avanzar atacando" },
            { "COMPRÁ REFUERZOS", "COMPRÁ REFUERZOS" },
            { "LA TECLA Ñ ABRE LA TIENDA.", "EL BOTÓN TIENDA LA ABRE. TOCÁ UNA UNIDAD PARA COMPRARLA." },
            { "LLEGÁ A LA META DE PUNTOS. [Ñ]", "LLEGÁ A LA META DE PUNTOS. TOCÁ TIENDA PARA COMPRAR REFUERZOS." },

            { " km/h  ·  [A/D] girar", " km/h  ·  mové el stick: girar y acelerar  ·  SALTAR" },
            { "Kes maneja  ·  [A/D]", "Kes maneja  ·  mové el stick: pedile que esquive" },
            { "Kes vuela  ·  [A/D]", "Kes vuela  ·  mové el stick: pedile que esquive" },

            // ---- primeros pasos de cada modo
            { "CLIC SOBRE UNO, O F1", "MANTENÉ SELECCIONAR Y TOCÁ UNO, O TOCÁ OBRERO." },
            { "CON EL OBRERO ELEGIDO, CLIC DERECHO", "CON EL OBRERO ELEGIDO, TOCÁ UNA VETA DE COMBUSTIBLE." },
            { "OBRERO ELEGIDO: APRETÁ Z", "OBRERO ELEGIDO: TOCÁ CUARTEL EN EL PANEL Y DESPUÉS UN LUGAR LIBRE." },
            { "CLIC EN EL CUARTEL Y APRETÁ Q.", "MANTENÉ SELECCIONAR, TOCÁ EL CUARTEL Y ELEGÍ UN SOLDADO EN EL PANEL. SI FALTA CUPO, VIVIENDA." },
            { "SIN ORDEN SE DEFIENDEN SOLOS.", "SIN ORDEN SE DEFIENDEN SOLOS. PARA ATACAR: EJÉRCITO, MOVER ATACANDO Y TOCÁ." },
            { "T ABRE EL ARBOL.", "EL BOTÓN ÁRBOL LO ABRE. SE INVESTIGAN EN EL ARSENAL." },
            { "DERRIBÁ UN EDIFICIO ENEMIGO.", "CON TU EJÉRCITO ELEGIDO, TOCÁ UN EDIFICIO ENEMIGO. SIN CENTRO DE MANDO, PIERDE." },
            { "APUNTÁ Y TIRÁ EN RAFAGAS", "ARRASTRÁ PARA APUNTAR Y TOCÁ FUEGO EN RAFAGAS: SI EL ARMA SE RECALIENTA, ESPERÁ." },
            { "A Y D CAMBIAN DE LINEA.", "EL STICK A LOS LADOS CAMBIA DE LINEA. ADELANTE ACELERA Y ATRÁS FRENA." },
            { "CAMBIÁ DE LINEA ANTES DEL TIRO.", "CAMBIÁ DE LINEA CON EL STICK ANTES DEL TIRO." },
            { "LOS TRONCOS CRUZADOS SE PASAN", "LOS TRONCOS CRUZADOS SE PASAN CON EL BOTÓN SALTAR." },
            { "TE EMPUJA DE LADO Y PEGA DE CERCA.", "TE EMPUJA DE LADO Y PEGA DE CERCA. COMPENSÁ CON EL STICK." },
            { "CON A Y D LA LANCHA SE CORRE.", "CON EL STICK A LOS LADOS LA LANCHA SE CORRE. OJO CON LAS MINAS." },
            { "EL PILOTO VUELA. CON A D Y W S", "EL PILOTO VUELA. CON EL STICK LE PEDÍS QUE SE CORRA, SUBA O BAJE." },
            { "CLIC IZQUIERDO TIRA Y R RECARGA.", "FUEGO TIRA Y RECARGA RECARGA. EL VIENTO DESVIA LAS BALAS." },
            { "CUATRO, DOS A CADA LADO,", "CUATRO, DOS A CADA LADO, BLINDAN AL HELICOPTERO. MANTENÉ USAR AL LADO." },
            { "DOS PALANCAS, UNA A CADA LADO.", "DOS PALANCAS, UNA A CADA LADO. PARATE AL LADO Y MANTENÉ USAR." },
            { "PARATE AL LADO Y MANTENÉ E.", "PARATE AL LADO Y MANTENÉ USAR. HACEN FALTA CINCO." },
            { "EL GENERADOR ESTA AL NORTE. MANTENÉ E.", "EL GENERADOR ESTA AL NORTE. MANTENÉ USAR." },
        };

        // Las frases que la voz del tutorial dice en tactil (las que no son fichas ni titulos cortos). Las usa el manifiesto de voces.
        public static IEnumerable<string> Voces
        {
            get
            {
                foreach (var f in Tabla)
                {
                    if (f.Key.StartsWith("CLIC SOBRE", StringComparison.Ordinal)) yield break;   // de aca en adelante son carteles de modos, sin voz
                    yield return f.Value;
                }
            }
        }
    }
}
