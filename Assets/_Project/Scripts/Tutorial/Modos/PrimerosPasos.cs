using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Tutorial.Modos
{
    // Un paso: que hacer y como se sabe que se hizo. Preparar() se llama al entrar al paso (toma la linea de base) y devuelve
    // la condicion, que se consulta cada cuadro. La condicion mira estado real del juego, nunca el reloj.
    public sealed class Paso
    {
        public readonly string Titulo, Texto, Teclas;
        public readonly Func<Func<bool>> Preparar;

        public Paso(string titulo, string texto, string teclas, Func<Func<bool>> preparar)
        {
            Titulo = titulo; Texto = texto; Teclas = teclas; Preparar = preparar;
        }
    }

    // Los primeros pasos de un modo (sin escena: lo conducen el cartel en juego y las pruebas).
    public sealed class PrimerosPasos
    {
        public readonly string Id, Nombre;
        public readonly IReadOnlyList<Paso> Pasos;
        public readonly bool Reanudable;          // sigue en otra escena desde el paso donde quedo (bestiario)
        public int Indice { get; private set; }
        public bool Terminado { get; private set; }
        public bool Saltado { get; private set; }
        public Paso Actual => Terminado ? null : Pasos[Indice];
        Func<bool> condicion;

        public PrimerosPasos(string id, string nombre, IReadOnlyList<Paso> pasos, bool reanudable = false)
        {
            Id = id; Nombre = nombre; Pasos = pasos; Reanudable = reanudable;
            if (reanudable) Indice = Mathf.Clamp(GuardadoDeModos.PasoGuardado(id), 0, pasos.Count - 1);
        }

        // Devuelve true si en esta llamada se cumplio el paso actual.
        public bool Revisar()
        {
            if (Terminado) return false;
            if (condicion == null) condicion = Pasos[Indice].Preparar();
            if (!condicion()) return false;
            condicion = null;
            if (++Indice >= Pasos.Count) Terminar(false);
            else
            {
                if (Reanudable) GuardadoDeModos.GuardarPaso(Id, Indice);
                SP.Metricas.TutorialMedido.Paso(Id, Indice, Pasos.Count);   // fase 3: un evento por paso alcanzado
            }
            return true;
        }

        // Saltar solo anota que ya se vio: no toca la partida.
        public void Saltar() { if (!Terminado) Terminar(true); }

        void Terminar(bool saltado)
        {
            Terminado = true; Saltado = saltado;
            Indice = Mathf.Min(Indice, Pasos.Count - 1);
            SP.Metricas.TutorialMedido.Fin(Id, !saltado, Indice, Pasos.Count);
            GuardadoDeModos.Marcar(Id);
        }
    }

    public static class GuardadoDeModos
    {
        public static readonly string[] Ids = { "moba", "rts", "bandera", "moto", "lancha", "artillero", "vias", "temporal", "bestiario", "poligono" };
        public static string Clave(string id) => "sp_tutmodo_" + id;
        static string ClaveDePaso(string id) => Clave(id) + "_paso";

        public static bool Visto(string id) => PlayerPrefs.GetInt(Clave(id), 0) == 1;
        public static int PasoGuardado(string id) => PlayerPrefs.GetInt(ClaveDePaso(id), 0);
        public static void GuardarPaso(string id, int paso) { PlayerPrefs.SetInt(ClaveDePaso(id), paso); PlayerPrefs.Save(); }
        public static void Marcar(string id) { PlayerPrefs.SetInt(Clave(id), 1); PlayerPrefs.DeleteKey(ClaveDePaso(id)); PlayerPrefs.Save(); }

        public static void Reactivar()
        {
            foreach (var id in Ids) { PlayerPrefs.DeleteKey(Clave(id)); PlayerPrefs.DeleteKey(ClaveDePaso(id)); }
            PlayerPrefs.Save();
        }

        public static bool HayVistos
        {
            get { foreach (var id in Ids) if (Visto(id)) return true; return false; }
        }
    }
}
