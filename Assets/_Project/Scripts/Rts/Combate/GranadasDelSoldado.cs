using UnityEngine;

namespace SP.Rts
{
    // Las granadas de un soldado en combate: cuando tira (poco) y como se corre de las que caen a su alcance.
    public sealed class GranadasDelSoldado
    {
        readonly CombateRts combate;
        readonly RtsUnidad u;
        readonly EsquivaDeGranada esquiva = new EsquivaDeGranada();
        float proxima;

        public GranadasDelSoldado(CombateRts combate, RtsUnidad u) { this.combate = combate; this.u = u; }

        public void Tirar(RtsUnidad enemigo)
        {
            var director = combate.Director;
            var arma = u.Soldado.Weapon;
            int b = (int)u.Bando;
            if (arma == null || director.Tiempo < combate.GranadaDelBando[b] || director.Tiempo < proxima) return;
            var e = enemigo.Posicion;
            combate.Contar(u, e, RtsCatalogo.RadioDeGrupo, out int juntos, out _);
            combate.Contar(u, e, SP.Combat.Granada.RadioDeExplosion + 1f, out _, out int propios);
            bool aCubierto = combate.Cobertura.Evaluar(e, u.Posicion) == EstadoDeCobertura.Cubierto;
            float dx = e.x - u.Posicion.x, dz = e.z - u.Posicion.z;
            if (!ReglasDeCombate.PuedeGranada(director.Tiempo, combate.GranadaDelBando[b], proxima, Mathf.Sqrt(dx * dx + dz * dz), juntos, aCubierto, propios, arma.Granadas)) return;
            if (!u.Soldado.Brain.OrdenLanzarGranada(e)) { proxima = director.Tiempo + 2f; return; }
            combate.GranadaDelBando[b] = director.Tiempo + RtsCatalogo.SegundosDeGranadaPorBando;
            proxima = director.Tiempo + RtsCatalogo.SegundosDeGranadaPorUnidad;
        }

        // Una granada a su alcance real: se corre una vez, unos metros y hacia una cobertura. True si empieza a correr.
        public bool Esquivar(RtsUnidad enemigo, out Vector3 p, out bool aCubierto)
        {
            p = default;
            aCubierto = false;
            if (!esquiva.Nueva(u.Raiz, out var bomba)) return false;
            combate.Esquivadas++;
            float radio = SP.Combat.Granada.RadioDeExplosion;
            var contra = enemigo != null ? enemigo.Posicion : u.Posicion - u.Raiz.forward * 10f;
            aCubierto = combate.Cobertura.Buscar(u.Soldado.Id, u.Posicion, u.Posicion, radio + 2f, contra, 0f, 60f, out p, bomba, radio);
            if (!aCubierto)
            {
                var lejos = u.Posicion - bomba; lejos.y = 0f;
                p = bomba + (lejos.sqrMagnitude > 0.01f ? lejos.normalized : -u.Raiz.forward) * (radio + 0.7f);
            }
            esquiva.Ir(p);
            return true;
        }

        public bool Yendo(float dt, out Vector3 meta) => esquiva.Yendo(u.Posicion, dt, out meta);
    }
}
