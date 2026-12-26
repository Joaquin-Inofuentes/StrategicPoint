using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Enemigos;

namespace SP.EditorTools
{
    // Comprobaciones del paquete P1.3.
    public static partial class ChecksCoherencia
    {
        // COH-ENE-00: Aplicar sobre un soldado que no se puede convertir lo deja intacto y vivo. Lanza si falla.
        [Coherencia("COH-ENE-00")]
        public static void EnemigosAplicarNoTocaNada()
        {
            var go = new GameObject("Enemigo_Coherencia");
            try
            {
                go.AddComponent<BoxCollider>();
                go.AddComponent<Health>();
                var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cuerpo.transform.SetParent(go.transform, false);
                var s = go.AddComponent<Soldier>();
                s.Configure("Enemigo_Coherencia", TeamId.Player, default, 100);   // no elegible: Aplicar no lo toca
                int componentes = go.GetComponents<Component>().Length, hijos = go.transform.childCount;

                var creados = new EnemigoDeCampo[]
                {
                    EnemigoDron.Aplicar(s), EnemigoFogonero.Aplicar(s), EnemigoMortero.Aplicar(s),
                    EnemigoMula.Aplicar(s), EnemigoZapador.Aplicar(s), EnemigoOficial.Aplicar(s)
                };

                foreach (var e in creados) if (e != null) throw new System.Exception("COH-ENE-00: un esqueleto convirtio al soldado (" + e.GetType().Name + ")");
                if (go.GetComponents<Component>().Length != componentes || go.transform.childCount != hijos || go.name != "Enemigo_Coherencia")
                    throw new System.Exception("COH-ENE-00: el soldado quedo modificado");
                if (!cuerpo.GetComponent<Renderer>().enabled) throw new System.Exception("COH-ENE-00: se oculto el cuerpo");
                if (!s.Health.IsAlive || s.Health.Current != 100) throw new System.Exception("COH-ENE-00: el soldado no quedo vivo e intacto");
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
