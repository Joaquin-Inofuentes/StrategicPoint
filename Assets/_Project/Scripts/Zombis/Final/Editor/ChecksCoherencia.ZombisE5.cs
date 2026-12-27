using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-ZOM-70 capitulos 6 y 7 en la build, con titulo, cinematicas completas y epilogo que cambia segun quien llego")]
        static string ZombisCierreDeHistoria()
        {
            for (int c = 6; c <= 7; c++)
            {
                string ruta = BuilderZombiCampana.Ruta(c);
                if (!File.Exists(ruta)) return "falta " + ruta;
                if (!EditorBuildSettings.scenes.Any(e => e.enabled && e.path == ruta)) return "no esta en la build " + ruta;
                if (MenuZombi.Titulos.Length < c) return "sin titulo " + c;
            }
            var todos = HistoriaDelFinal.Epilogo(4, new[] { true, true, true, true });
            var tres = HistoriaDelFinal.Epilogo(3, new[] { true, false, true, true });
            var uno = HistoriaDelFinal.Epilogo(1, new[] { false, false, true, false });
            if (todos[1].Texto == tres[1].Texto || tres[1].Texto == uno[1].Texto) return "el epilogo no cambia";
            if (!tres[1].Texto.Contains("Tano") || uno[1].Quien != "Malena") return "el epilogo no nombra bien a quienes faltan";
            var piezas = new[] { HistoriaDelFinal.IntroDeLaCuenca, HistoriaDelFinal.FinalDeLaCuenca, HistoriaDelFinal.IntroDeCompuertas, HistoriaDelFinal.FinalDeCompuertas, todos, tres, uno };
            foreach (var guion in piezas)
            {
                float total = 0f;
                foreach (var t in guion)
                {
                    total += t.Segundos;
                    if (string.IsNullOrEmpty(t.Texto) || string.IsNullOrEmpty(t.Voz) || t.Desde == t.MiraA) return "toma incompleta " + t.Voz;
                }
                if (total < 20f || total > 60f) return "duracion " + total + " " + guion[0].Voz;
            }
            return null;
        }

        [Coherencia("COH-ZOM-71 antenas: arrancan desalineadas, girandolas se resuelve la cadena y reiniciar las devuelve")]
        static string ZombisAntenas() => EnCapitulo(6, (juego, n) =>
        {
            var c = (NivelCuenca)n;
            var a = c.Antenas;
            if (a.Alineadas != 0) return "arranca alineada";
            var inicial = (int[])a.Puesta.Clone();
            for (int k = 0; k < 3; k++) for (int v = 0; v < 8 && a.Puesta[k] != a.Solucion[k]; v++) a.Girar(k);
            if (!a.Resuelto) return "alineadas y sin resolver";
            a.Reiniciar();
            return a.Puesta.SequenceEqual(inicial) && !a.Resuelto ? null : "reiniciar no volvio atras";
        });

        [Coherencia("COH-ZOM-72 bateria: uno solo no la mueve, entre dos llega a la caja y se suelta si el que la lleva cae")]
        static string ZombisBateria() => EnCapitulo(6, (juego, n) =>
        {
            var c = (NivelCuenca)n;
            var yo = n.Supervivientes[0]; var otro = n.Supervivientes[1];
            Vector3 origen = c.Bateria.position;
            yo.Teletransportar(origen + new Vector3(0f, 0.7f, -1f));
            c.Carga.Agarrar(yo);
            yo.Teletransportar(origen + new Vector3(0f, 0.7f, -3f));
            c.Carga.Paso(new[] { yo }, 0.05f);
            if (c.Carga.Portador != yo || c.Bateria.position != origen) return "se movio con uno solo";
            otro.Teletransportar(yo.transform.position + Vector3.right * 1.5f);
            c.Carga.Paso(new[] { yo, otro }, 0.05f);
            if (c.Carga.Socio != otro || c.Bateria.position == origen) return "entre dos no se movio";
            yo.Salud.TakeDamage(500, -1); yo.Paso(0.05f);
            c.Carga.Paso(new[] { yo, otro }, 0.05f);
            if (c.Carga.Portador != null) return "no se solto al caer";
            yo.Reponer(c.Bateria.position, 100);
            c.Carga.Agarrar(yo);
            var meta = c.CajaDeRadio.position;
            yo.Teletransportar(meta + Vector3.left * 0.7f); otro.Teletransportar(meta + Vector3.right * 0.7f);
            c.Carga.Reiniciar(); c.Carga.Agarrar(yo);
            if (c.Carga.Portador != yo) return "no se pudo volver a agarrar";
            c.Carga.Forzar();
            return c.Carga.Resuelto && Vector3.Distance(c.Bateria.position, meta) < 0.1f ? null : "no quedo en la caja";
        });

        [Coherencia("COH-ZOM-73 El Mojon: seco casi no sufre, el hidrante solo lo moja cerca, mojado cae y resuelve la etapa")]
        static string ZombisMojon() => EnCapitulo(6, (juego, n) =>
        {
            var c = (NivelCuenca)n;
            n.ForzarPuzle(); n.ForzarPuzle(); n.ForzarPuzle();   // puerta+antenas, bateria
            if (c.Actual == null || c.Actual.Puzle != c.Jefatura) { n.ForzarPuzle(); }
            var j = c.Mojon;
            if (j == null || !j.Salud.IsAlive) return "no aparecio: etapa " + c.EtapaActual;
            j.Salud.TakeDamage(100, -1);
            int seco = InfectadoMojon.Vida - j.Salud.Current;
            if (seco <= 0 || seco > 30) return "seco sufre " + seco;
            j.transform.position = c.Hidrantes[0].position + new Vector3(30f, -0.9f, 0f);
            c.Jefatura.Abrir(0);
            c.Jefatura.Paso(n.Supervivientes, 0.1f);
            if (j.Mojado > 0f) return "lo mojo de lejos";
            j.transform.position = c.Hidrantes[1].position + new Vector3(3f, -0.9f, 0f);
            c.Jefatura.Abrir(1);
            c.Jefatura.Paso(n.Supervivientes, 0.1f);
            if (j.Mojado <= 0f) return "no lo mojo";
            int antes = j.Salud.Current;
            j.Salud.TakeDamage(100, -1);
            if (antes - j.Salud.Current != 100) return "mojado no entra el golpe";
            j.Salud.TakeDamage(InfectadoMojon.Vida, -1);
            c.Jefatura.Paso(n.Supervivientes, 0.1f);
            return c.Jefatura.Resuelto ? null : "muerto y sin resolver";
        });

        [Coherencia("COH-ZOM-74 relevo: sin presion la traba no gira, bombeando si, y el mando solo anda al final; el asedio sube las compuertas")]
        static string ZombisRelevo() => EnCapitulo(7, (juego, n) =>
        {
            var c = (NivelCompuertas)n;
            var yo = n.Supervivientes[0]; var otro = n.Supervivientes[1];
            var sostener = new ComandoDeJugador { Usar = true };
            var equipo = new List<SupervivienteZombi> { yo, otro };
            var r = c.Relevo;
            void Poner(SupervivienteZombi s, Transform t) => s.Teletransportar(new Vector3(t.position.x, 1.05f, t.position.z - 0.9f));
            Poner(yo, c.RuedaDeTraba);
            Sesion.Actual.EnviarComando(0, sostener);
            for (int i = 0; i < 40; i++) r.Paso(equipo, 0.1f);
            if (r.Traba > 0f) return "giro sin presion";
            if (r.Mando.Bajar()) return "el mando anduvo sin traba";
            Poner(otro, c.BombaDeMano);
            Sesion.Actual.EnviarComando(1, sostener);
            for (int i = 0; i < 300 && r.Traba < 1f; i++) r.Paso(equipo, 0.1f);
            if (r.Traba < 1f) return "con relevo no se libero: " + r.Traba + " presion " + r.Presion;
            if (!r.Mando.Bajar() || !r.Resuelto) return "el mando no resolvio";
            float y = c.Compuertas[0].localPosition.y;
            c.Asedio.Forzar();
            if (c.Compuertas[0].localPosition.y <= y + 4f) return "las compuertas no subieron";
            return c.Final.Length > HistoriaDelFinal.FinalDeCompuertas.Length ? null : "sin epilogo";
        });
    }
}
