using SP.Bestiario;
using SP.Core;
using SP.Red;
using SP.Zombis;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Abre la escena real, suelta las bestias y comprueba las dos direcciones: ellas lastiman soldados y las balas las matan.
        static string NeutralesEn(string escena)
        {
            if (NeutralesDeBestiario.Activo) return "tiene que venir apagado";
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + escena + ".unity", OpenSceneMode.Single);
            Sesion.Reiniciar(); ActorRegistry.Clear(); ActorRegistry.EnsureAllRegistered();
            var n = NeutralesDeBestiario.Crear(new Bounds(Vector3.zero, new Vector3(160f, 20f, 160f)));
            try
            {
                if (ActorRegistry.All.Count == 0) return "la escena no tiene soldados";
                for (float t = 0f; t < NeutralesDeBestiario.Primero + 20f && n.Bestias.Count == 0; t += 0.5f) n.Paso(0.5f);
                if (n.Bestias.Count == 0) return "no aparecio ninguna";
                var b = n.Bestias[0];
                int Vida() { int v = 0; foreach (var s in ActorRegistry.All) v += s.Health.Current; return v; }
                int antes = Vida();
                for (float t = 0f; t < 60f && Vida() >= antes; t += 0.1f) { Physics.SyncTransforms(); n.Paso(0.1f); }
                bool lastima = Vida() < antes;
                var centro = b.transform.position + Vector3.up * b.AlturaDeBlanco;
                var desde = centro + Vector3.back * 4f;
                for (int i = 0; i < 400 && b.Salud.IsAlive; i++)
                {
                    b.Salud.Heal(0); Physics.SyncTransforms();
                    if (!NeutralesDeBestiario.Bala(desde, centro + Vector3.forward, 34, -1, null) && b.GetComponent<Collider>().enabled) return "la bala pasa de largo (" + b.Ficha.Id + ")";
                    if (!b.GetComponent<Collider>().enabled) break;   // enterrada: no se le puede tirar
                }
                Debug.Log($"[Bestiario] neutrales en {escena}: {b.Ficha.Id}, lastima {lastima}, muerta {!b.Salud.IsAlive}");
                return lastima ? null : "no lastimo a nadie (" + b.Ficha.Id + " en " + b.transform.position + ")";
            }
            finally { n.Desarmar(); Object.DestroyImmediate(n.gameObject); ActorRegistry.Clear(); Sesion.Reiniciar(); EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); }
        }

        [Coherencia("COH-BES-18 bestiario en Dominio (interruptor apagado): aparecen, lastiman soldados y las balas les pegan")]
        static string BestiasEnDominio() => NeutralesEn("SC_Dominio");

        [Coherencia("COH-BES-19 bestiario en un nivel de campaña de soldados: aparecen, lastiman y las balas les pegan")]
        static string BestiasEnCampanaDeSoldados() => NeutralesEn("SC_Blockout_01");
    }
}
