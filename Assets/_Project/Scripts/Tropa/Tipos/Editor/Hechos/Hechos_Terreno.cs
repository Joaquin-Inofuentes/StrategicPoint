using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.Machetero)]
    public sealed class HechoLiana : HechoDeArena
    {
        const float Cortina = 7f;
        const int Matas = 15;
        Soldier enemigo, aliado;
        Vector3 hueco;
        bool abierto, paso;
        float cercaAlCaer = 99f;
        public override string Texto => "Corta una cortina de maleza, un aliado pasa por el hueco y el derriba de cerca al enemigo del otro lado";
        public override float Segundos => 20f;
        public override void Montar(Arena a)
        {
            for (int i = 0; i < Matas; i++)
            {
                var p = a.Origen + new Vector3(i - Matas / 2, 1f, Cortina);
                var go = ObrasDeTropa.Bloque("Maleza", p, new Vector3(0.95f, 2f, 0.5f), Tinta.Verde, true);
                go.transform.SetParent(a.Raiz, true);
                ObrasDeTropa.Crear("maleza", null, p, 0.6f, 600f, go);
            }
            Physics.SyncTransforms();
            aliado = a.Aliado(2.5f, -3f);
            enemigo = a.Enemigo(0f, 11f, 200);
        }
        public override void Paso(Arena a, float dt)
        {
            var senda = ObrasDeTropa.Buscar("senda", a.Sujeto.Id);
            if (senda != null && !abierto) { abierto = true; hueco = senda.Pos; }
            if (abierto && !paso && aliado.Health.IsAlive)
            {
                // El aliado espera su hueco: primero se pone enfrente y despues cruza derecho.
                var p = aliado.transform.position;
                bool enfrente = Mathf.Abs(p.x - hueco.x) < 0.1f || p.z > hueco.z - 1.3f;
                var meta = enfrente ? new Vector3(hueco.x, p.y, a.Origen.z + Cortina + 2.5f) : new Vector3(hueco.x, p.y, a.Origen.z + Cortina - 2f);
                aliado.transform.position = Vector3.MoveTowards(p, meta, 4f * dt);
                paso = aliado.transform.position.z > a.Origen.z + Cortina + 2f;
            }
            if (!enemigo.Health.IsAlive && cercaAlCaer > 98f) cercaAlCaer = a.DistanciaDelSujeto(enemigo.transform.position);
        }
        public override bool Cumplido(Arena a) => abierto && a.Obras("senda") > 0 && paso && a.BajasDelSujeto() > 0 && cercaAlCaer < 2.5f && a.Conducta.Arma.Disparos == 0;
        public override string Detalle(Arena a) => $"maleza={ObrasDeTropa.Contar("maleza")}/{Matas} aliadoPaso={paso} bajas={a.BajasDelSujeto()} cerca={cercaAlCaer:0.0} dano={a.DanoA(enemigo)}";
    }
}
