using UnityEngine;
using SP.Core;

namespace SP.Rts
{
    // Quieto: la carga corre mientras vea al apuntado a tiro; al llenarse, un tiro y cae.
    public sealed class TiroDeFrancotirador
    {
        readonly CombateRts combate;
        readonly RtsUnidad u;
        readonly VistaDeFrancotirador vista;
        CargaDeFrancotirador carga;
        SP.Actors.Soldier apuntado;

        public float UltimoTiro { get; private set; } = -100f;

        public TiroDeFrancotirador(CombateRts combate, RtsUnidad u)
        {
            this.combate = combate;
            this.u = u;
            vista = new VistaDeFrancotirador(u);
        }

        public void Cortar(float dt)
        {
            cortes++;
            carga.Avanzar(dt, -1);
            vista.Cargar(null, 0f);
        }

        public void Quitar() => vista.Quitar();
        int cortes, tiros, cuadros;
        public string Describir() => $"carga={carga.Fraccion:0.0} cortes={cortes} cuadros={cuadros} tiros={tiros}";

        public void Apuntar(SP.Actors.Soldier otro, RtsUnidad enemigo, float dt)
        {
            var yo = u.Soldado;
            cuadros++;
            // Se queda con el que ya apuntaba mientras lo vea: cambiar de blanco vacia la carga.
            var blanco = SeVe(apuntado) ? apuntado : SeVe(otro) ? otro : null;
            // Si al apuntado lo bajo otro, no se perdio de vista: la punteria sigue en el siguiente.
            if (blanco != null && blanco != apuntado && apuntado != null && !apuntado.Health.IsAlive) carga.Heredar(blanco.Id);
            if (blanco != null || apuntado != null && apuntado.Health.IsAlive) apuntado = blanco;
            if (blanco != null) yo.Motor.LookTowards(blanco.transform.position, dt);
            // Entre que cae uno y aparece el otro la carga espera; al perder de vista a uno vivo se vacia.
            if (blanco == null && apuntado != null && !apuntado.Health.IsAlive) { vista.Cargar(null, 0f); return; }
            bool dispara = carga.Avanzar(dt, blanco != null ? blanco.Id : -1);
            vista.Cargar(blanco != null && (enemigo == null || !enemigo.Oculta) ? blanco.transform : null, carga.Fraccion);
            if (!dispara) return;
            UltimoTiro = Time.time;
            tiros++;
            var boca = yo.transform.position + Vector3.up * 0.5f + yo.transform.forward * 0.9f;
            vista.Disparo(combate.Director, boca, blanco.transform.position);
            blanco.Health.Ejecutar(yo.Id, true);
        }

        bool SeVe(SP.Actors.Soldier s)
        {
            if (s == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) return false;
            var p = s.transform.position;
            float x = p.x - u.Posicion.x, z = p.z - u.Posicion.z, alcance = u.Ficha.Alcance;
            return x * x + z * z <= alcance * alcance && combate.Director.Niebla(u.Bando).Visible(p)
                   && NavService.HayLineaDeTiro(u.Posicion + Vector3.up * Coberturas.AlturaDeLaBocaDePie, Coberturas.PuntoDeTiro(s), u.Raiz, s.transform);
        }
    }
}
