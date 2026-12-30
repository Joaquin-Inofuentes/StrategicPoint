using System.Collections.Generic;
using UnityEngine;
using SP.Red;

namespace SP.Zombis
{
    // Reserva reciclada de infectados con tope fijo. Sin Director todavia: mantiene 'Objetivo' vivos apareciendo por puntos fijos.
    public sealed class HordaZombi : MonoBehaviour
    {
        public const int Tope = 40;
        public const float SegundosDeCuerpoEnElPiso = 1.5f;
        const float Intervalo = 0.1f;

        public int Objetivo = Tope;
        public Transform[] Puntos;
        public readonly List<SupervivienteZombi> Supervivientes = new List<SupervivienteZombi>();

        readonly List<Infectado> reserva = new List<Infectado>();
        readonly List<Infectado> enUso = new List<Infectado>();
        float espera;
        int punto;

        public IReadOnlyList<Infectado> EnUso => enUso;
        public int Creados => reserva.Count + enUso.Count;
        public int Bajas { get; private set; }
        public int CuantosVivos()
        {
            int n = 0;
            for (int i = 0; i < enUso.Count; i++) if (enUso[i].Salud.IsAlive) n++;
            return n;
        }

        public void Paso(float dt)
        {
            if (!Sesion.TengoAutoridad) return;
            espera -= dt;
            while (espera <= 0f && enUso.Count < Mathf.Min(Objetivo, Tope) && Puntos != null && Puntos.Length > 0)
            {
                Aparecer(Puntos[punto++ % Puntos.Length].position);
                espera += Intervalo;
            }
            if (espera < 0f) espera = 0f;

            // Con la escuadra de campana: el blanco de cada infectado (comunes y especiales), de vuelta a su cuerpo antes de moverse.
            if (Infectado.ComoSoldados) for (int i = 0; i < Infectado.Vivos.Count; i++) Infectado.Vivos[i].Anclar();

            for (int i = enUso.Count - 1; i >= 0; i--)
            {
                var inf = enUso[i];
                inf.Paso(dt, Supervivientes);
                if (inf.Muerto < SegundosDeCuerpoEnElPiso) continue;
                inf.Retirar();
                enUso.RemoveAt(i);
                reserva.Add(inf);
                Bajas++;
            }
        }

        public void RetirarTodos()
        {
            foreach (var inf in enUso) { inf.Retirar(); reserva.Add(inf); }
            enUso.Clear();
        }

        // Null si ya hay 'Tope' en uso.
        public Infectado Aparecer(Vector3 posicion)
        {
            if (enUso.Count >= Tope) return null;
            Infectado inf;
            if (reserva.Count > 0) { inf = reserva[reserva.Count - 1]; reserva.RemoveAt(reserva.Count - 1); }
            else inf = Infectado.Crear(transform, Creados);
            enUso.Add(inf);
            inf.Aparecer(posicion);
            return inf;
        }
    }
}
