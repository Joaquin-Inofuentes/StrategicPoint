using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Bestiario;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Con una escuadra que no puede morir, la ola tiene que terminar igual: ningun tipo queda escondido, inalcanzable o imposible de matar.
        [Coherencia("COH-BES-17 bestiario: a todos los tipos los bots los pueden matar en la arena (ninguno deja la ola sin terminar)")]
        static List<string> BestiarioSinTrabas()
        {
            var f = new List<string>();
            try
            {
                ConArena("Estacion", a =>
                {
                    a.Automatico = true;
                    foreach (var s in a.Supervivientes) s.Salud.Invulnerable = true;
                    var reloj = typeof(ArenaDeOlas).GetProperty("Reloj");
                    foreach (var x in CatalogoDeEnemigos.Todos)
                    {
                        var z = InfectadoDeBestiario.Crear(a.transform, x, 3000 + x.Indice);
                        var p = a.Apariciones[x.Indice % a.Apariciones.Length].position;
                        z.Aparecer(x.Locomocion == Locomocion.Fijo ? Vector3.MoveTowards(a.Entradas[x.Indice % a.Entradas.Length].position, Vector3.zero, 5f) : p);
                        a.Especiales.Add(z);
                        float t = 0f;
                        for (; t < 90f && (z.Salud.IsAlive || z.PorVolver); t += 0.05f)
                        {
                            reloj.SetValue(a, ArenaDeOlas.SegundosDePreparacion);   // que no arranque ninguna ola
                            foreach (var s in a.Supervivientes) if (s.Reserva < 60) s.DarMunicion();
                            a.Paso(0.05f);
                        }
                        if (z.Salud.IsAlive) f.Add($"{x.Id} ({x.Mecanica}) sigue vivo a los 90 s: vida {z.Salud.Current}, en {z.transform.position}, oculto {z.Oculto}, bajo tierra {z.BajoTierra}");
                        a.Especiales.Remove(z); z.Retirar(); Object.DestroyImmediate(z.gameObject);
                        foreach (var e in a.Especiales.ToList()) { a.Especiales.Remove(e); e.Retirar(); Object.DestroyImmediate(e.gameObject); }
                        a.Horda.RetirarTodos(); CampoDePeligros.Activos.ForEach(q => q.Reloj = q.Vida);
                    }
                    return null;
                });
            }
            finally { CampoDePeligros.Limpiar(); }
            return f;
        }
    }
}
