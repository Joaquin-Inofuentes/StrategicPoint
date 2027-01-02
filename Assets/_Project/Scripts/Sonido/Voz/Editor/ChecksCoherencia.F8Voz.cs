using System.Collections.Generic;
using System.Linq;
using SP.Sonido.Voz;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("F8-VOZ-AVISOS rachas, logros y cambios de modo o vista no piden voz; el dialogo si")]
        static List<string> F8VozAvisos()
        {
            var f = new List<string>();
            var piden = Enumerable.Range(2, 4).Select(SP.Presentation.RachaDeBajas.NombreDeRacha).Concat(new[]
            {
                "¡HEADSHOT!", "HEADSHOT", "LOGRO · CUCHILLADA LETAL", "VISTA RTS", "VISTA FPS", "VISTA TÁCTICA · DIRIGÍ A TU EQUIPO",
                "TORRETA EN AUTOMATICO", "TORRETA BAJO TU CONTROL", "MODO DIOS APAGADO",
                "MODO DIOS: NADIE DE TU BANDO RECIBE DAÑO · PEGAS x3 · TODO x2 MAS RAPIDO  ·  [F4] PARA APAGAR",
            });
            foreach (var t in piden) if (Dialogo.LoDicho(t) != null) f.Add("pide voz: " + t);
            foreach (var t in new[] { "MODO DIOS", "EN LA RADIO NO SE CAMBIA DE VISTA", "¡TANQUE ENEMIGO A LA VISTA!", "KES MURIO: NADIE LLEGO A LEVANTARLO" })
                if (Dialogo.LoDicho(t) != t) f.Add("se callo de mas: " + t);
            return f;
        }

        [Coherencia("F8-VOZ-RTS en el RTS solo suena el acuse de mover o atacar; al salir vuelve todo")]
        static List<string> F8VozRts()
        {
            var f = new List<string>();
            var salida = new F4HSalida();
            float t = 100f;
            var c = new ControladorDeVoz(new ArmadoDeFrases(_ => true, ""), _ => true, salida, () => t);
            c.Quien = () => QuienHabla.En(SP.Rts.RtsDirector.Escena);
            foreach (PrioridadDeVoz p in System.Enum.GetValues(typeof(PrioridadDeVoz)))
                c.Recibir(new DialogoEvent(null, "Aviso", "aviso " + p, p));
            c.Recibir(new DialogoEvent("Historia/n1_a1", "Aldana", "radio", PrioridadDeVoz.Historia, true));
            if (salida.Sonaron.Count != 0 || c.SinVoz.Count != 0) f.Add("en el RTS sono un dialogo");
            c.Orden();
            if (salida.Sonaron.Count != 1 || !salida.Sonaron[0].Contains("orden_")) f.Add("en el RTS la orden no tiene voz");
            c.Quien = () => QuienHabla.En("SC_MainMenu");
            salida.Sonando = false; t += 20f;
            c.Recibir(new DialogoEvent(null, "Aviso", "de vuelta", PrioridadDeVoz.Aviso));
            if (salida.Sonaron.Count != 2) f.Add("al salir del RTS no volvieron las voces");
            return f;
        }
    }
}
