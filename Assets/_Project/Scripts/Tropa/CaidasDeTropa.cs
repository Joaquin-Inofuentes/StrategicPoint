using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Red;

namespace SP.Tropa
{
    public static class ReglasDeCaida
    {
        public const float SegundosCaido = 10f;       // tirado y auxiliable; despues muere de verdad
        public const float SegundosDeAuxilio = 0.5f;  // el reloj espera mientras alguien lo este levantando
        public const float SegundosDeDespedida = 1.2f;   // entre la muerte y retirar el cuerpo
    }

    // Caidos de una partida: 10 s auxiliables y despues muerte definitiva. La misma regla para los dos bandos y en todos los modos. La crean Dominio
    // (con Bandera y Horda), RTS y CaidasDeCampana (todo lo demas).
    // No sabe de pantalla: avisa por eventos. Decide quien tiene la autoridad.
    public sealed class CaidasDeTropa
    {
        sealed class Caido { public Soldier Quien; public float Resta; public bool Muerto; public int Vuelta; }

        readonly List<Caido> caidos = new List<Caido>(32);
        readonly Stack<Caido> sueltos = new Stack<Caido>(32);   // cada caida pedia una ficha nueva
        readonly Func<Soldier, bool> enUso;            // el cuerpo que mira la camara no se retira todavia
        readonly Action<Soldier> retirar;

        public event Action<Soldier> Levantado, MurioDeVerdad;
        public static event Action<Soldier> AlguienMurioDeVerdad;   // presentacion
        public int Auxiliables { get { int n = 0; foreach (var c in caidos) if (!c.Muerto) n++; return n; } }
        public int Muertos { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => AlguienMurioDeVerdad = null;

        public CaidasDeTropa(Func<Soldier, bool> enUso = null, Action<Soldier> retirar = null)
        {
            this.enUso = enUso;
            this.retirar = retirar ?? FabricaDeSoldados.Retirar;
        }

        // 'resta': lo que le quedaba al guardar la partida.
        public void Caer(Soldier s, float resta = ReglasDeCaida.SegundosCaido)
        {
            if (s == null || s.Health == null || s.Health.IsAlive || s.Health.MuerteDefinitiva) return;
            for (int i = 0; i < caidos.Count; i++)
            {
                if (caidos[i].Quien != s) continue;
                if (!caidos[i].Muerto && caidos[i].Vuelta == s.Health.Vueltas) return;
                // Lo levantaron (o volvio en un punto de control) y cayo de nuevo antes del paso siguiente: es otra caida, con sus 10 s.
                sueltos.Push(caidos[i]); caidos.RemoveAt(i);
                break;
            }
            resta = Mathf.Clamp(resta, 0f, ReglasDeCaida.SegundosCaido);
            s.RestoDeCaida = resta;
            var ficha = sueltos.Count > 0 ? sueltos.Pop() : new Caido();
            ficha.Quien = s; ficha.Resta = resta; ficha.Muerto = false; ficha.Vuelta = s.Health.Vueltas;
            caidos.Add(ficha);
        }

        public void Tick(float dt)
        {
            if (dt <= 0f || !Sesion.TengoAutoridad) return;
            for (int i = caidos.Count - 1; i >= 0; i--)
            {
                if (i >= caidos.Count) continue;   // un aviso vacio la lista
                var c = caidos[i];
                var s = c.Quien;
                if (s == null || s.Health == null) { caidos.RemoveAt(i); continue; }
                if (s.Health.IsAlive)
                {
                    caidos.RemoveAt(i);
                    sueltos.Push(c);
                    if (c.Muerto) continue;   // lo repuso un punto de control
                    s.RestoDeCaida = -1f;
                    Levantado?.Invoke(s);
                    continue;
                }
                if (!c.Muerto && s.Auxilio > 0f) { s.Auxilio -= dt; continue; }
                c.Resta -= dt;
                if (!c.Muerto) s.RestoDeCaida = Mathf.Max(0f, c.Resta);
                if (c.Resta > 0f) continue;
                if (!c.Muerto) { Morir(c); continue; }
                if (enUso != null && enUso(s)) continue;
                caidos.Remove(c);
                sueltos.Push(c);
                retirar(s);
            }
        }

        void Morir(Caido c)
        {
            c.Muerto = true;
            c.Resta = ReglasDeCaida.SegundosDeDespedida;
            c.Quien.RestoDeCaida = -1f;
            c.Quien.Health.MorirDeVerdad();
            Muertos++;
            MurioDeVerdad?.Invoke(c.Quien);
            Anunciar(c.Quien);
        }

        // El invitado no lleva relojes: cuando el anfitrion le dice que alguien murio, avisa igual.
        public static void Anunciar(Soldier s) => AlguienMurioDeVerdad?.Invoke(s);

        // Ronda nueva: los que seguian tirados se van ya.
        public void RetirarTodos()
        {
            var copia = caidos.ToArray();
            caidos.Clear();
            foreach (var c in copia)
            {
                if (c.Quien == null) continue;
                if (!c.Muerto && c.Quien.Health.IsAlive) { c.Quien.RestoDeCaida = -1f; continue; }
                if (!c.Muerto) Morir(c);
                if (enUso != null && enUso(c.Quien)) { c.Resta = 0f; caidos.Add(c); }
                else retirar(c.Quien);
            }
        }

        public void Olvidar() => caidos.Clear();

        public void Soltar(Soldier s)
        {
            for (int i = caidos.Count - 1; i >= 0; i--) if (caidos[i].Quien == s) { sueltos.Push(caidos[i]); caidos.RemoveAt(i); }
        }
    }
}
