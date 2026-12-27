using System;

namespace SP.Secuencias
{
    // Las tres misiones en vehiculo, en orden. Sus escenas no empiezan con "SC_" a proposito: el clima, la luz legible y los efectos
    // automaticos de la campana solo tocan escenas "SC_*" y estas misiones traen su propio ambiente.
    public static class Catalogo
    {
        public static readonly string[] Escenas = { "Secuencia_Moto", "Secuencia_Lancha", "Secuencia_Artillero" };
        public static readonly string[] Nombres = { "MOTO: SENDERO QUEMADO", "LANCHA: RÍO ABAJO", "HELICÓPTERO: PUERTA ABIERTA" };
        public static readonly Type[] Tipos = { typeof(MisionMoto), typeof(MisionLancha), typeof(MisionArtillero) };

        public static bool Completada(int i) => UnityEngine.PlayerPrefs.GetInt("sp_secuencia_" + Escenas[i].Substring("Secuencia_".Length).ToLowerInvariant(), 0) == 1;
    }
}
