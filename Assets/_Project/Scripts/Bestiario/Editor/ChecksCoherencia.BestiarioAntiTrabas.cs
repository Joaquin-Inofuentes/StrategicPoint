using System.Collections.Generic;
using UnityEngine;
using SP.Bestiario;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-BES-21 bestiario: en 10 semillas de 6 olas ninguna ola queda trabada (A05-01)")]
        static List<string> BestiarioOlasSinTrabarse()
        {
            var f = new List<string>();
            BestiarioEnOlas.Activo = true;
            try
            {
                for (int semilla = 1; semilla <= 10; semilla++)
                {
                    AntiTrabas.Reiniciar(); SP.Adaptativa.Adaptacion.Reiniciar(); ReservaDeBestias.Vaciar();
                    ConArena("Estacion", a =>
                    {
                        a.Automatico = true;
                        float peor = 0f;
                        while (a.Superadas < 6 && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 2400f)
                        {
                            a.Paso(0.05f);
                            if (a.Estado == EstadoDeOlas.Ola) peor = Mathf.Max(peor, a.TiempoDeLaOla);
                            if (peor > 300f) break;
                        }
                        Debug.Log($"[Bestiario] semilla {semilla}: olas {a.Superadas} ({a.Estado}), ola mas larga {peor:0}s, rescates {AntiTrabas.Rescates}, retiros {AntiTrabas.Retiros}");
                        if (peor > 300f) f.Add($"semilla {semilla}: la ola {a.Ola} lleva {peor:0}s con {a.VivosDeLaOla} vivos");
                        return null;
                    }, semilla);
                    CampoDePeligros.Limpiar();
                }
            }
            finally { BestiarioEnOlas.Activo = false; CampoDePeligros.Limpiar(); ReservaDeBestias.Vaciar(); AntiTrabas.Reiniciar(); }
            return f;
        }

        [Coherencia("COH-BES-22 bestiario: un enemigo fuera de la arena vuelve a la vista, y si no hay caso se retira")]
        static string BestiarioFueraDeLaArena() => ConArena("Estacion", a =>
        {
            AntiTrabas.Reiniciar();
            var z = InfectadoDeBestiario.Crear(a.transform, CatalogoDeEnemigos.Todos[0], 3500);
            z.Aparecer(new Vector3(70f, 0f, 70f));
            for (float t = 0f; t < AntiTrabas.Segundos + 0.5f; t += 0.1f) AntiTrabas.Paso(a, 0.1f);
            if (z.transform.position.magnitude > 30f) return "no lo trajo: " + z.transform.position;
            for (float t = 0f; t < AntiTrabas.Segundos * AntiTrabas.Intentos + 1f; t += 0.1f) AntiTrabas.Paso(a, 0.1f);
            string mal = z.Salud.IsAlive ? "no lo retiro" : null;
            z.Retirar(); AntiTrabas.Reiniciar();
            return mal;
        });
    }
}
