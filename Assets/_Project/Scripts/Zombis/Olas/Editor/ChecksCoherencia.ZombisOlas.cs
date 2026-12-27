using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using SP.Red;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static string ConArena(string id, System.Func<ArenaDeOlas, string> prueba, int semilla = 7)
        {
            Sesion.Reiniciar();
            var juego = BuilderZombiOlas.Armar(id);
            var a = juego.Arena;
            a.ClaveDeRecord = AutoPartidaOlas.ClaveDeRecord;
            RecordDeOlas.Borrar(id, a.ClaveDeRecord);
            try
            {
                a.Preparar(semilla);
                return prueba(a);
            }
            finally
            {
                a.Desarmar();
                Infectado.Vivos.Clear();
                Sesion.Reiniciar();
                RecordDeOlas.Borrar(id, AutoPartidaOlas.ClaveDeRecord);
            }
        }

        // Diez olas seguidas con los cuatro bots (el primero ademas compra), sin trampas.
        static string DiezOlas(string id) => ConArena(id, a =>
        {
            a.Automatico = true;
            var olas = new List<string>();
            var estado = a.Estado;
            bool jefe = false;
            int maximo = 0;
            while (a.Superadas < AutoPartidaOlas.Olas && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 1800f)
            {
                a.Paso(0.05f);
                jefe |= a.Jefe != null;
                maximo = Mathf.Max(maximo, a.Horda.EnUso.Count);
                if (a.Estado == estado) continue;
                estado = a.Estado;
                if (estado == EstadoDeOlas.Preparacion) olas.Add($"{a.Superadas}@{a.Tiempo:0}s");
            }
            string resumen = $"{id}: olas {string.Join(" ", olas)} | bajas {a.Bajas} reanimados {a.Reanimados} compras {a.Compras} chapas {a.Chapas} max {maximo}";
            Debug.Log("[Zombis] supervivencia " + resumen);
            if (a.Superadas < AutoPartidaOlas.Olas) return "no aguanto 10 olas (" + a.Estado + ", ola " + a.Ola + ", pendientes " + a.Pendientes + ", vivos " + a.VivosDeLaOla + "): " + resumen;
            if (!jefe) return "sin jefe: " + resumen;
            if (a.Compras < 4) return "no compro: " + resumen;
            if (maximo > HordaZombi.Tope) return "paso el tope: " + resumen;
            return RecordDeOlas.Ola(id, a.ClaveDeRecord) == AutoPartidaOlas.Olas ? null : "record mal: " + RecordDeOlas.Ola(id, a.ClaveDeRecord);
        });

        [Coherencia("COH-ZOL-10 supervivencia: 10 olas en la estacion de servicio")]
        static string OlasEstacion() => DiezOlas("Estacion");

        [Coherencia("COH-ZOL-11 supervivencia: 10 olas en la playa ferroviaria")]
        static string OlasPlaya() => DiezOlas("Playa");

        [Coherencia("COH-ZOL-12 supervivencia: 10 olas en la represa")]
        static string OlasRepresa() => DiezOlas("Represa");

        [Coherencia("COH-ZOL-01 la formula crece con la ola y los jugadores; jefe cada 5 y marea despues")]
        static string OlasFormula()
        {
            for (int ola = 1; ola < 20; ola++)
                if (FormulaDeOlas.Cantidad(ola + 1, 4) <= FormulaDeOlas.Cantidad(ola, 4) || FormulaDeOlas.Salud(ola + 1, 4, Marea.Ninguna) <= FormulaDeOlas.Salud(ola, 4, Marea.Ninguna)) return "no crece en la ola " + ola;
            if (FormulaDeOlas.Cantidad(5, 1) >= FormulaDeOlas.Cantidad(5, 4) || FormulaDeOlas.Salud(5, 1, Marea.Ninguna) >= FormulaDeOlas.Salud(5, 4, Marea.Ninguna)) return "no escala con jugadores";
            for (int ola = 1; ola <= 15; ola++)
            {
                if (FormulaDeOlas.HayJefe(ola) != (ola % 5 == 0)) return "jefe en la ola " + ola;
                if ((FormulaDeOlas.MareaDe(ola, 3) == Marea.Ninguna) != (ola <= 5)) return "marea en la ola " + ola;
            }
            return FormulaDeOlas.MareaDe(6, 3) != FormulaDeOlas.MareaDe(11, 3) ? null : "la marea no cambia";
        }

        [Coherencia("COH-ZOL-06 las olas traen Zancudo y Odre; el Odre ciega y suma infectados al reventar")]
        static string OlasEspeciales() => ConArena("Estacion", a =>
        {
            for (int ola = 1; ola < 4; ola++) if (FormulaDeOlas.Zancudos(ola) != 0) return "zancudo antes de tiempo";
            if (FormulaDeOlas.Zancudos(6) < 1 || FormulaDeOlas.Odres(6) < 1) return "la ola 6 no trae zancudo u odre";
            typeof(ArenaDeOlas).GetProperty("Ola").SetValue(a, 5);
            a.EmpezarOla();
            InfectadoOdre odre = null; bool zancudo = false;
            foreach (var s in a.Supervivientes) s.Salud.Initialize(SupervivienteZombi.PrimerId + s.Jugador, 100000);
            for (int i = 0; i < 1200 && (odre == null || !zancudo); i++)
            {
                a.Paso(0.05f);
                foreach (var e in a.Especiales) { zancudo |= e is InfectadoZancudo; if (e is InfectadoOdre o && o.Salud.IsAlive) odre = o; }
            }
            if (odre == null || !zancudo) return "no aparecieron: odre " + (odre != null) + " zancudo " + zancudo;
            var yo = a.Supervivientes[0];
            odre.transform.position = yo.transform.position - Vector3.up + Vector3.forward * 1.5f;
            int antes = a.Pendientes;
            odre.Salud.TakeDamage(999, -1);
            a.Paso(0.05f);
            return a.Cegado(0) > 0f && a.Pendientes >= antes + 4 ? null : "sin ceguera u horda: " + a.Cegado(0) + " pendientes " + antes + " -> " + a.Pendientes;
        });

        [Coherencia("COH-ZOL-02 la barricada frena a los infectados, se rompe y se compra de nuevo")]
        static string OlasBarricada() => ConArena("Estacion", a =>
        {
            var b = a.Barricadas[0];
            if (b.EnPie) return "arranca puesta";
            if (!a.ComprarBarricada(0) || !b.EnPie || a.Chapas != FormulaDeOlas.ChapasIniciales - FormulaDeOlas.PrecioDeBarricada) return "compra mal: chapas " + a.Chapas;
            var yo = a.Supervivientes[0];
            yo.Teletransportar(b.Lugar.position - b.Lugar.forward * 5f + Vector3.up * 1.05f);
            var inf = a.Horda.Aparecer(b.Lugar.position + b.Lugar.forward * 4f);
            var objetivos = new List<SupervivienteZombi> { yo };
            for (int i = 0; i < 80; i++) { inf.Paso(0.05f, objetivos); b.Frenar(inf, Barricada.DanoPorInfectado * 0.05f); }
            if (b.Lugar.InverseTransformPoint(inf.transform.position).z < Barricada.MedioFondo - 0.05f) return "la paso";
            if (b.Vida >= Barricada.VidaMaxima) return "no la daña";
            for (int i = 0; i < 6000 && b.EnPie; i++) { inf.Paso(0.05f, objetivos); b.Frenar(inf, Barricada.DanoPorInfectado * 0.5f); }
            if (b.EnPie) return "no se rompe";
            for (int i = 0; i < 80; i++) { inf.Paso(0.05f, objetivos); b.Frenar(inf, 1f); }
            return b.Lugar.InverseTransformPoint(inf.transform.position).z < 0f ? null : "rota sigue frenando";
        });

        [Coherencia("COH-ZOL-03 compras: cobran el precio, piden chapas y la torreta dispara")]
        static string OlasCompras() => ConArena("Playa", a =>
        {
            var yo = a.Supervivientes[0];
            if (a.ComprarTorreta() || a.Torreta.Puesta) return "torreta sin chapas";
            if (a.ComprarMunicion(yo) || a.ComprarBotiquin(yo)) return "vendio lo que ya tenia";
            typeof(ArenaDeOlas).GetProperty("Chapas").SetValue(a, 500);
            if (!a.ComprarTorreta() || a.Chapas != 500 - FormulaDeOlas.PrecioDeTorreta) return "torreta: chapas " + a.Chapas;
            a.EmpezarOla();
            if (a.ComprarBarricada(0)) return "vendio barricada en plena ola";
            var inf = a.Horda.Aparecer(new Vector3(0f, 0f, 9f));
            Physics.SyncTransforms();
            for (int i = 0; i < 60 && inf.Salud.IsAlive; i++) a.Torreta.Paso(0.1f);
            return !inf.Salud.IsAlive && a.Torreta.Municion < Torreta.Balas ? null : "la torreta no mato: balas " + a.Torreta.Municion;
        });

        [Coherencia("COH-ZOL-04 cae todo el equipo: termina; el record solo mejora")]
        static string OlasRecord() => ConArena("Represa", a =>
        {
            string k = a.ClaveDeRecord;
            if (!RecordDeOlas.Anotar("Represa", 4, 200f, k) || RecordDeOlas.Anotar("Represa", 3, 900f, k) || RecordDeOlas.Anotar("Represa", 4, 100f, k)) return "record mal";
            if (!RecordDeOlas.Anotar("Represa", 4, 250f, k) || RecordDeOlas.Ola("Represa", k) != 4) return "no mejora el tiempo";
            foreach (var s in a.Supervivientes) s.Salud.TakeDamage(1000, -1);
            a.Paso(0.05f);
            if (a.Estado != EstadoDeOlas.Terminada) return "no termino: " + a.Estado;
            float t = a.Tiempo;
            a.Paso(1f);
            return a.Tiempo == t && RecordDeOlas.Ola("Represa", k) == 4 ? null : "sigue corriendo o piso el record";
        });

        [Coherencia("COH-ZOL-05 las tres arenas estan en la build y se entra desde el menu")]
        static string OlasMenu()
        {
            foreach (var id in MenuDeOlas.Arenas)
            {
                string ruta = BuilderZombiOlas.Ruta(id);
                if (!File.Exists(ruta)) return "falta " + ruta;
                bool esta = false;
                foreach (var e in EditorBuildSettings.scenes) esta |= e.enabled && e.path == ruta;
                if (!esta) return ruta + " no esta en la build";
                if (!ModoZombi.EsEscena(MenuDeOlas.Escena(id))) return "la escena no es del modo zombi: " + id;
            }
            return File.ReadAllText("Assets/_Project/Scripts/Zombis/Campana/MenuZombi.cs").Contains("MenuDeOlas.Abrir(raiz, modelo)") ? null : "el menu zombi no tiene el boton";
        }
    }
}
