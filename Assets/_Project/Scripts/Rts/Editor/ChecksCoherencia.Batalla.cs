using UnityEngine;
using SP.Rts;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Una roca de 6 x 6 en el centro y el enemigo al este.
        static ModeloDeCobertura UnaRoca()
        {
            var m = new ModeloDeCobertura();
            m.Cajas.Add(new CajaDeCobertura(0f, 0f, 3f, 3f, 3f));
            return m;
        }

        [Coherencia("F8-BATALLA-01 el puesto queda detras del obstaculo, con tiro desde el borde")]
        static string BatallaPuesto()
        {
            var m = UnaRoca();
            var enemigo = new Vector3(15f, 0f, 0f);
            var desde = new Vector3(-10f, 0f, 0f);
            if (!m.Buscar(1, desde, desde, 14f, enemigo, 4f, 30f, out var p)) return "no encontro puesto";
            if (m.Evaluar(p, enemigo) != EstadoDeCobertura.Cubierto) return "el puesto no cubre: " + p;
            if (!m.Libre(p)) return "puesto dentro de la roca: " + p;
            if (m.Evaluar(new Vector3(-3.75f, 0f, 0f), enemigo) != EstadoDeCobertura.SinTiro) return "pegado atras y al medio no deberia tener tiro";
            if (m.Evaluar(new Vector3(8f, 0f, 0f), enemigo) != EstadoDeCobertura.Descubierto) return "a campo abierto cuenta como cubierto";
            return m.Evaluar(p, new Vector3(-20f, 0f, 0f)) == EstadoDeCobertura.Cubierto ? "flanqueado y sigue contando como cubierto" : null;
        }

        [Coherencia("F8-BATALLA-02 dos soldados no comparten puesto y se libera al soltarlo")]
        static string BatallaReservas()
        {
            var m = UnaRoca();
            var enemigo = new Vector3(15f, 0f, 0f);
            var desde = new Vector3(-10f, 0f, 0f);
            if (!m.Buscar(1, desde, desde, 14f, enemigo, 4f, 30f, out var a)) return "no encontro el primero";
            m.Reservar(1, a);
            if (!m.Buscar(2, desde, desde, 14f, enemigo, 4f, 30f, out var b)) return "no encontro el segundo";
            if (Vector3.Distance(a, b) < ModeloDeCobertura.SeparacionEntrePuestos) return "comparten puesto: " + a + " " + b;
            m.Soltar(1);
            return m.Buscar(2, desde, desde, 14f, enemigo, 4f, 30f, out b) && (a - b).sqrMagnitude < 0.01f ? null : "el puesto soltado no vuelve a estar libre";
        }

        [Coherencia("F8-BATALLA-03 no se mueve salvo flanqueo o sin tiro, y se retira una sola vez con muy poca vida")]
        static string BatallaDecisiones()
        {
            if (ReglasDeCombate.DebeReubicarse(0f, 0f, 60f)) return "cambia de lugar porque si";
            if (ReglasDeCombate.DebeReubicarse(9f, 9f, 1f)) return "cambia recien llegado";
            if (!ReglasDeCombate.DebeReubicarse(3f, 0f, 10f) || !ReglasDeCombate.DebeReubicarse(0f, 4f, 10f)) return "flanqueado o sin tiro no se mueve";
            if (ReglasDeCombate.DebeRetirarse(60, 150, false, Orden.AtacarMover)) return "huye con vida de sobra";
            if (!ReglasDeCombate.DebeRetirarse(20, 150, false, Orden.AtacarMover)) return "no se retira malherido";
            if (ReglasDeCombate.DebeRetirarse(20, 150, true, Orden.AtacarMover)) return "se retira dos veces";
            return ReglasDeCombate.DebeRetirarse(20, 150, false, Orden.Mover) || ReglasDeCombate.DebeRetirarse(20, 150, false, Orden.Mantener) ? "desobedece la orden" : null;
        }

        [Coherencia("F8-BATALLA-04 granadas: solo contra grupos o cubiertos, con enfriamiento y sin propios")]
        static string BatallaGranadas()
        {
            if (ReglasDeCombate.PuedeGranada(100f, 0f, 0f, 15f, 2, false, 0, 3)) return "tira contra dos al descubierto";
            if (!ReglasDeCombate.PuedeGranada(100f, 0f, 0f, 15f, 3, false, 0, 3)) return "no tira contra un grupo";
            if (!ReglasDeCombate.PuedeGranada(100f, 0f, 0f, 15f, 1, true, 0, 3)) return "no tira contra un cubierto";
            if (ReglasDeCombate.PuedeGranada(100f, 105f, 0f, 15f, 5, true, 0, 3)) return "ignora el enfriamiento del bando";
            if (ReglasDeCombate.PuedeGranada(100f, 0f, 105f, 15f, 5, true, 0, 3)) return "ignora el enfriamiento de la unidad";
            if (ReglasDeCombate.PuedeGranada(100f, 0f, 0f, 15f, 5, true, 1, 3)) return "tira sobre un propio";
            return ReglasDeCombate.PuedeGranada(100f, 0f, 0f, 4f, 5, true, 0, 3) ? "tira encima suyo" : null;
        }

        [Coherencia("F8-BATALLA-05 francotirador: carga, dispara, se corta al perderlo y ve mas que el resto")]
        static string BatallaFrancotirador()
        {
            var c = new CargaDeFrancotirador();
            for (float t = 0f; t < RtsCatalogo.CargaDeFrancotirador - 0.3f; t += 0.1f) if (c.Avanzar(0.1f, 7)) return "dispara antes de tiempo";
            if (c.Fraccion <= 0.5f) return "no carga";
            c.Avanzar(0.1f, -1);
            if (c.Fraccion > 0f) return "no se corta al perderlo de vista";
            int tiros = 0;
            for (float t = 0f; t < RtsCatalogo.CargaDeFrancotirador + 0.3f; t += 0.1f) if (c.Avanzar(0.1f, 7)) tiros++;
            if (tiros != 1) return "tiros tras una carga: " + tiros;
            var f = RtsCatalogo.De(TipoDeUnidad.Francotirador);
            foreach (var o in RtsCatalogo.Unidades)
                if (o != f && (o.Alcance >= f.Alcance || o.Vision >= f.Vision)) return o.Nombre + " ve o alcanza tanto como el francotirador";
            return f.Productor == TipoDeEdificio.Cuartel && f.Costo.Chatarra > 0 ? null : "sin costo en el cuartel";
        }
    }
}
