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
            return valor ?? texto;
        }

        public static string Cabecera(int indice, int total) => Activo ? $"{indice + 1} / {total}" : $"{indice + 1} / {total}   ·   [F8] SALTAR";

        // Con el dedo el panel va arriba a la izquierda del centro (a la derecha estan los botones) y sin agrandar; en computadora, 20 % mas grande.
        public static void UbicarPanel(UnityEngine.RectTransform panel, UnityEngine.Vector2 enComputadora, float k)
        {
            bool dedo = Activo;
            if (!dedo) k *= 1.2f;
            var ancla = new UnityEngine.Vector2(dedo ? 0f : 1f, 1f);
            if (panel.pivot != ancla) { panel.anchorMin = panel.anchorMax = panel.pivot = ancla; panel.anchoredPosition = dedo ? new UnityEngine.Vector2(200f, -6f) : enComputadora; }
            panel.localScale = new UnityEngine.Vector3(k, k, 1f);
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
            { "F2 A + LMB", "EJÉRCITO TOCÁ" }, { "D + LMB", "CUARTEL TOCÁ" }, { "LMB + Q", "TOCÁ" }, { "A + LMB", "TOCÁ" }, { "LMB F1", "OBRERO TOCÁ" },
        };
        static readonly Dictionary<string, string> Ficha = new Dictionary<string, string>
        {
            { "MOUSE", "ARRASTRÁ" }, { "LMB", "FUEGO" }, { "RMB", "TOCÁ" }, { "W", "STICK" }, { "A", "STICK" }, { "S", "STICK" }, { "D", "STICK" },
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

            // ---- primeros pasos de cada modo
            { "CLIC SOBRE UNO, O F1", "MANTENÉ SELECCIONAR Y TOCÁ UNO, O TOCÁ OBRERO." },
            { "CON EL OBRERO ELEGIDO, CLIC DERECHO", "CON EL OBRERO ELEGIDO, TOCÁ UNA VETA DE COMBUSTIBLE." },
            { "OBRERO ELEGIDO: APRETÁ D", "OBRERO ELEGIDO: TOCÁ CUARTEL EN EL PANEL Y DESPUÉS UN LUGAR LIBRE." },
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
