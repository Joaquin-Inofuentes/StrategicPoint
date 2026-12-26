using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Efectos
{
    // Que efectos estan encendidos: bloque "CAMPO DE BATALLA" del panel (un bit por grupo apagado y una intensidad, D7),
    // "-campooff CB-07,CB-12" (sin lista apaga todos) y "-vfxoff" (no existe nada, R14).
    public static class AjustesDeCampo
    {
        public const string ArgumentoApagar = "-campooff";
        public const string ArgumentoVfxOff = "-vfxoff";

        static readonly HashSet<string> apagados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        static bool todos;

        // Cambia cada vez que cambia algo; el director lo mira para encender y apagar.
        public static int Version { get; private set; }
        public static int MascaraDeGruposApagados { get; private set; }
        public static float Intensidad { get; private set; } = 1f;

        public static bool GrupoEncendido(GrupoDeCampo grupo) => (MascaraDeGruposApagados & (1 << (int)grupo)) == 0;

        public static bool Encendido(string codigo)
        {
            var ficha = CatalogoDeCampo.Buscar(codigo);
            return ficha != null && !todos && !apagados.Contains(codigo) && GrupoEncendido(ficha.Grupo);
        }

        // Lo llama el puente del panel (CampoInstallers).
        public static void FijarPanel(int mascaraDeGruposApagados, float intensidad)
        {
            intensidad = Mathf.Clamp01(intensidad);
            if (mascaraDeGruposApagados == MascaraDeGruposApagados && Mathf.Approximately(intensidad, Intensidad)) return;
            MascaraDeGruposApagados = mascaraDeGruposApagados;
            Intensidad = intensidad;
            Version++;
        }

        public static void Fijar(string codigo, bool encendido)
        {
            if (encendido ? apagados.Remove(codigo) : apagados.Add(codigo)) Version++;
        }

        public static void LeerLinea(string[] args)
        {
            todos = false;
            apagados.Clear();
            for (int i = 0; args != null && i < args.Length; i++)
            {
                if (!string.Equals(args[i], ArgumentoApagar, StringComparison.OrdinalIgnoreCase)) continue;
                if (i + 1 >= args.Length || args[i + 1].StartsWith("-", StringComparison.Ordinal)) { todos = true; continue; }
                foreach (var codigo in args[i + 1].Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                    apagados.Add(codigo.Trim());
            }
            Version++;
        }

        public static bool TieneVfxOff(string[] args)
        {
            for (int i = 0; args != null && i < args.Length; i++)
                if (string.Equals(args[i], ArgumentoVfxOff, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            MascaraDeGruposApagados = 0;
            Intensidad = 1f;
            LeerLinea(Environment.GetCommandLineArgs());
        }
    }
}
