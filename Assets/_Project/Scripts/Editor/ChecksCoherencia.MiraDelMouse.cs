using System.Collections.Generic;
using UnityEngine;
using SP.Player;

namespace SP.EditorTools
{
    // El salto de camara al capturar el puntero (visto en el build de navegador: la partida arrancaba mirando al cielo).
    public static partial class ChecksCoherencia
    {
        [Coherencia("WEB-MOUSE-SALTO")]
        static List<string> WebMouseSalto()
        {
            var f = new List<string>();
            const float dt = 1f / 60f;
            foreach (bool navegador in new[] { true, false })
            {
                string donde = navegador ? "navegador" : "escritorio";
                MiraDelMouse.Reiniciar();
                int c = 100;
                // Menu, sin capturar: el movimiento pasa tal cual (arrastres y orbitas lo necesitan).
                if (MiraDelMouse.Filtrar(new Vector2(40f, -12f), false, c++, dt, navegador) != new Vector2(40f, -12f)) f.Add($"{donde}: sin capturar el puntero el movimiento no pasa entero");
                // El cuadro de la captura llega con el salto medido en Chromium: no tiene que girar nada.
                var salto = new Vector2(-926f, 302f);
                if (MiraDelMouse.Filtrar(salto, true, c++, dt, navegador) != Vector2.zero) f.Add($"{donde}: el salto del cuadro de captura gira la camara");
                // Los cuadros de gracia que siguen tampoco giran.
                for (int i = 1; i < MiraDelMouse.CuadrosDeGracia; i++)
                    if (MiraDelMouse.Filtrar(salto, true, c++, dt, navegador) != Vector2.zero) f.Add($"{donde}: el cuadro {i} despues de capturar todavia deja pasar el salto");
                // Pasada la gracia, apuntar funciona: lento y rapido (un giro brusco de 150 px en un cuadro de 60 por segundo).
                if (MiraDelMouse.Filtrar(new Vector2(3f, 1f), true, c++, dt, navegador) != new Vector2(3f, 1f)) f.Add($"{donde}: pasada la gracia un movimiento chico no gira");
                if (MiraDelMouse.Filtrar(new Vector2(150f, -40f), true, c++, dt, navegador) != new Vector2(150f, -40f)) f.Add($"{donde}: pasada la gracia un giro brusco de mano no pasa");
                // Con cuadros lentos (10 por segundo) un giro rapido de 900 px en el cuadro sigue siendo de una mano.
                if (MiraDelMouse.Filtrar(new Vector2(900f, 0f), true, c++, 0.1f, navegador) != new Vector2(900f, 0f)) f.Add($"{donde}: con cuadros lentos se pierde un giro rapido verdadero");
                // Un salto imposible a mitad de partida: en el navegador se descarta, en el escritorio no se toca nada.
                var imposible = new Vector2(-2400f, 900f);
                var pasa = MiraDelMouse.Filtrar(imposible, true, c++, dt, navegador);
                if (navegador && pasa != Vector2.zero) f.Add("navegador: un salto de 2500 px en un cuadro gira la camara");
                if (!navegador && pasa != imposible) f.Add("escritorio: el filtro del navegador se aplica tambien en el escritorio");
                // Soltar y volver a capturar (pausa, Esc): la gracia vuelve a valer.
                MiraDelMouse.Filtrar(Vector2.zero, false, c++, dt, navegador);
                if (MiraDelMouse.Filtrar(salto, true, c++, dt, navegador) != Vector2.zero) f.Add($"{donde}: al volver a capturar el puntero el salto gira la camara");
            }
            MiraDelMouse.Reiniciar();
            return f;
        }
    }
}
