using System;
using UnityEngine;
using SP.Core;

namespace SP.Historia
{
    // Que escenas ya se vieron (PlayerPrefs) y cuando la historia NO debe meterse (pruebas, grabaciones y pilotos automaticos).
    public static class ProgresoDeHistoria
    {
        const string PrefRadio = "sp_historia_radio";

        public static string Clave(CapituloDeCampana c, Momento m) => "sp_historia_visto_" + c.Id + "_" + (m == Momento.Antes ? "antes" : "despues");
        public static bool Visto(CapituloDeCampana c, Momento m) => PlayerPrefs.GetInt(Clave(c, m), 0) == 1;
        public static void MarcarVisto(CapituloDeCampana c, Momento m) { PlayerPrefs.SetInt(Clave(c, m), 1); PlayerPrefs.Save(); }

        public static bool RadioActiva
        {
            get => PlayerPrefs.GetInt(PrefRadio, 1) == 1;
            set { PlayerPrefs.SetInt(PrefRadio, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        // Un capitulo aparece en el diario cuando ya se vio alguna de sus escenas o se completo su nivel.
        public static bool Abierto(CapituloDeCampana c) => c.Numero == 0 || Visto(c, Momento.Antes) || Visto(c, Momento.Despues) || Completado(c);
        public static bool Disponible(CapituloDeCampana c, Momento m) => m == Momento.Antes ? Abierto(c) : Visto(c, m) || Completado(c);

        static bool Completado(CapituloDeCampana c)
        {
            switch (c.Id)
            {
                case "tutorial": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdTutorial);
                case "n2": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdOperacion);
                case "n3": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdNivel3);
                case "n4": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdNivel4);
                case "n5": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdNivel5);
                case "dominio": return ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdDominio) || ProgresoDeNiveles.EstaCompleto(ProgresoDeNiveles.IdBruma);
                case "moto": case "lancha": case "artillero": return PlayerPrefs.GetInt("sp_secuencia_" + c.Id, 0) == 1;
                default: return false;   // el nivel 1 y los de clima no guardan progreso propio: cuenta lo visto
            }
        }

        // Se puede jugar desde el diario: lo ya abierto y el capitulo que sigue al ultimo cerrado.
        public static bool Jugable(CapituloDeCampana c) => Abierto(c) || Disponible(GuionDeCampana.Capitulos[c.Numero - 1], Momento.Despues);

        static readonly string[] ArgumentosAutomaticos =
        {
            "-bot", "-autodemo", "-capturas", "-validar", "-pilotodominio", "-pruebaop", "-tomas", "-escena", "-juego", "-rafaga",
            "-spshot", "-spmetrics", "-zombiauto", "-olasauto", "-secuenciaauto", "-secuenciarecorrido", "-ambauto", RecorridoDeHistoria.Argumento, "-sinhistoria",
        };

        // -conhistoria: la historia sale aunque maneje el piloto (-bot), para que aparezca en el video.
        public const string ArgumentoConHistoria = "-conhistoria";
        public static bool EsForzada(string[] args) => Array.IndexOf(args, ArgumentoConHistoria) >= 0;

        public static void OlvidarVistas()
        {
            foreach (var c in GuionDeCampana.Capitulos) { PlayerPrefs.DeleteKey(Clave(c, Momento.Antes)); PlayerPrefs.DeleteKey(Clave(c, Momento.Despues)); }
            RegistroDeCampana.Olvidar();
        }

        public static bool EsAutomatico(string[] args, bool batch)
        {
            if (batch) return true;
            if (EsForzada(args)) return false;
            foreach (var a in args) if (Array.IndexOf(ArgumentosAutomaticos, a) >= 0) return true;
            return false;
        }
    }
}
