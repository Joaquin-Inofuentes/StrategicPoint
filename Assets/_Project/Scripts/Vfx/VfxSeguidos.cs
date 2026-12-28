using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Vfx
{
    // Lo que dura: estados sobre unidades, estelas detras de algo que se mueve y ambientes. Un dato por cosa; comparten las
    // capas de particulas, asi que 60 unidades quemandose siguen siendo los mismos draws.
    public sealed class VfxSeguidos
    {
        enum Clase { Estado, Estela, Ambiente }

        sealed class Seguido
        {
            public int Id, Tipo;
            public Clase Clase;
            public Transform Objetivo;
            public bool TeniaObjetivo;
            public Vector3 Centro, Tamano, Anterior;
            public float Resta, Resto, Fase, Escala, Alto;
        }

        readonly VfxNucleo n;
        readonly List<Seguido> vivos = new List<Seguido>(VfxNucleo.MaxSeguidos);
        int proximo = 1;

        // Las fichas se arman una vez y vuelven aca al terminar: pedir un efecto en plena partida no pide memoria.
        readonly Stack<Seguido> libres = new Stack<Seguido>(VfxNucleo.MaxSeguidos);

        public VfxSeguidos(VfxNucleo nucleo)
        {
            n = nucleo;
            for (int i = 0; i < VfxNucleo.MaxSeguidos; i++) libres.Push(new Seguido());
        }

        void Sacar(int i)
        {
            var s = vivos[i];
            vivos.RemoveAt(i);
            s.Objetivo = null; s.TeniaObjetivo = false; s.Centro = s.Tamano = s.Anterior = default;
            s.Resta = s.Resto = s.Fase = s.Escala = s.Alto = 0f;
            libres.Push(s);
        }

        public int Activos => vivos.Count;
        public bool Vivo(int id)
        {
            for (int i = 0; i < vivos.Count; i++) if (vivos[i].Id == id) return true;
            return false;
        }
        public void Quitar(int id) { for (int i = vivos.Count - 1; i >= 0; i--) if (vivos[i].Id == id) Sacar(i); }
        public void QuitarDe(Transform objetivo) { for (int i = vivos.Count - 1; i >= 0; i--) if (vivos[i].Objetivo == objetivo) Sacar(i); }
        public void QuitarEstado(Transform objetivo, EstadoVfx e) { for (int i = vivos.Count - 1; i >= 0; i--) if (vivos[i].Clase == Clase.Estado && vivos[i].Objetivo == objetivo && vivos[i].Tipo == (int)e) Sacar(i); }
        public void Limpiar() { for (int i = vivos.Count - 1; i >= 0; i--) Sacar(i); }

        public int Estado(Transform objetivo, EstadoVfx estado, float segundos, float alto, float escala)
        {
            if (objetivo == null) return 0;
            // Reaplicar el mismo estado solo lo renueva.
            Seguido s = null;   // sin lambda: Find con captura creaba basura en cada pedido
            for (int i = 0; i < vivos.Count; i++)
                if (vivos[i].Clase == Clase.Estado && vivos[i].Objetivo == objetivo && vivos[i].Tipo == (int)estado) { s = vivos[i]; break; }
            if (s == null && (s = Nuevo(Clase.Estado, (int)estado)) == null) return 0;
            Atar(s, objetivo, segundos, escala);
            s.Alto = Mathf.Clamp(alto, 0.3f, 8f);
            return s.Id;
        }

        public int Estela(Transform objetivo, EstelaVfx estela, float segundos, float escala)
        {
            if (objetivo == null) return 0;
            var s = Nuevo(Clase.Estela, (int)estela);
            if (s == null) return 0;
            Atar(s, objetivo, segundos, escala);
            return s.Id;
        }

        public int Ambiente(AmbienteVfx tipo, Vector3 centro, Vector3 tamano, Transform sigue, float segundos, float intensidad)
        {
            if (!VfxNucleo.Valido(centro) || !VfxNucleo.Valido(tamano)) return 0;
            var s = Nuevo(Clase.Ambiente, (int)tipo);
            if (s == null) return 0;
            Atar(s, sigue, segundos, intensidad);
            s.Centro = centro;
            s.Tamano = Vector3.Max(tamano, Vector3.one);
            return s.Id;
        }

        Seguido Nuevo(Clase clase, int tipo)
        {
            if (vivos.Count >= VfxNucleo.MaxSeguidos) return null;
            var s = libres.Count > 0 ? libres.Pop() : new Seguido();
            s.Id = proximo++; s.Clase = clase; s.Tipo = tipo; s.Fase = n.Entre(0f, 6.28f);
            vivos.Add(s);
            return s;
        }

        void Atar(Seguido s, Transform objetivo, float segundos, float escala)
        {
            s.Objetivo = objetivo;
            s.TeniaObjetivo = objetivo != null;
            s.Anterior = objetivo != null ? objetivo.position : Vector3.zero;
            s.Resta = segundos > 0f ? segundos : float.MaxValue;
            s.Escala = Mathf.Clamp(escala, 0.1f, 4f);
        }

        public void Tick(float dt)
        {
            for (int i = vivos.Count - 1; i >= 0; i--)
            {
                var s = vivos[i];
                s.Resta -= dt;
                if (s.Resta <= 0f || (s.TeniaObjetivo && (s.Objetivo == null || !s.Objetivo.gameObject.activeInHierarchy)))
                {
                    Sacar(i);
                    continue;
                }
                s.Fase += dt;
                if (s.Clase == Clase.Estado) VfxRecetas.Estado(n, (EstadoVfx)s.Tipo, s.Objetivo.position, s.Alto, s.Escala, s.Fase, Cuantos(s, dt, VfxRecetas.RitmoDe((EstadoVfx)s.Tipo)), s.Objetivo);
                else if (s.Clase == Clase.Estela) Avanzar(s, dt);
                else
                {
                    var centro = s.Objetivo != null ? s.Objetivo.position + s.Centro : s.Centro;
                    int c = Cuantos(s, dt, VfxRecetas.RitmoDe((AmbienteVfx)s.Tipo, s.Tamano) * s.Escala);
                    for (int k = 0; k < c; k++) VfxRecetas.Ambiente(n, (AmbienteVfx)s.Tipo, centro, s.Tamano);
                }
            }
        }

        static int Cuantos(Seguido s, float dt, float porSegundo)
        {
            s.Resto += dt * porSegundo;
            int c = Mathf.Min((int)s.Resto, 40);
            s.Resto -= (int)s.Resto;
            return c;
        }

        // La estela se reparte por el camino recorrido: no deja huecos aunque el objeto vaya rapido.
        void Avanzar(Seguido s, float dt)
        {
            var pos = s.Objetivo.position;
            var tramo = pos - s.Anterior;
            float largo = tramo.magnitude;
            s.Anterior = pos;
            if (largo < 0.02f || largo > 30f || !n.EnRango(pos)) return;
            s.Resto += largo * 3f;
            int c = Mathf.Min((int)s.Resto, 24);
            s.Resto -= (int)s.Resto;
            var vel = tramo / dt;
            for (int k = 0; k < c; k++) VfxRecetas.Estela(n, (EstelaVfx)s.Tipo, pos - tramo * ((k + 0.5f) / c), vel, s.Escala);
        }
    }
}
