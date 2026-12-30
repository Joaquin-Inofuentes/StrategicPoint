using System.Collections.Generic;
using SP.Bestiario;
using SP.Zombis;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-BES-16 bestiario en la campaña: viene apagado; prendido respeta el tope y el capitulo 1 se termina")]
        static string BestiarioEnLaCampana()
        {
            if (BestiarioEnCampana.Activo) return "tiene que venir apagado";
            try
            {
                BestiarioEnCampana.Activo = true;
                return ConCapitulo((juego, n) =>
                {
                    n.Automatico = true;
                    n.Empezar();
                    var vistos = new HashSet<InfectadoDeBestiario>();
                    int maximo = 0;
                    while (n.Fase != FaseDelNivel.Completado && n.Tiempo < 900f && n.Derrotas < 3)
                    {
                        // La alarma corta las apariciones: el que guia espera a la segunda bestia antes de seguir (el bot, segun lo rapido que juegue, llegaba antes).
                        // Con 100 s sin que aparezca sigue igual, y la prueba falla abajo.
                        n.Automatico = n.Fase == FaseDelNivel.Refugio || vistos.Count >= 2 || n.Tiempo > 100f;
                        n.Paso(0.05f);
                        int vivos = 0;
                        foreach (var e in n.Especiales) if (e is InfectadoDeBestiario b) { vistos.Add(b); if (b.Salud.IsAlive) vivos++; }
                        maximo = Mathf.Max(maximo, vivos);
                    }
                    Debug.Log($"[Bestiario] campaña: {n.Fase} en {n.Tiempo:0}s, derrotas {n.Derrotas}, bestias {vistos.Count}, a la vez {maximo}");
                    if (maximo > BestiarioEnCampana.Tope) return "paso el tope: " + maximo;
                    if (vistos.Count < 2) return "no aparecieron: " + vistos.Count;
                    return n.Fase == FaseDelNivel.Completado ? null : $"no termino: {n.Fase} a los {n.Tiempo:0}s, derrotas {n.Derrotas}";
                });
            }
            finally { BestiarioEnCampana.Activo = false; CampoDePeligros.Limpiar(); }
        }
    }
}
