using SP.Bestiario;
using SP.Core;
using UnityEngine.AI;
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
            // Diez sorteos (tipo y lugar), no uno: aparecer en un mal sitio no puede depender de la suerte. Pasos fijos, sin cuadros ni reloj.
            bool dios = ModoDios.Activo, forzado = AjustesDeDano.EstaForzado;
            try
            {
                ModoDios.Poner(false);
                if (!forzado) AjustesDeDano.ForzarParaPrueba(1f, 1f);
                for (int semilla = 1; semilla <= 10; semilla++)
                {
                    var mal = NeutralesConSemilla(escena, semilla);
                    if (mal != null) return $"sorteo {semilla}: {mal}";
                }
                return null;
            }
            finally
            {
                ModoDios.Poner(dios);
                if (!forzado) AjustesDeDano.Liberar();
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        // Todo lo global del que depende la prueba, en blanco: navegacion que haya dejado otra, enemigos, peligros, reserva, adaptativa y sesion.
        static void EnBlanco()
        {
            NavMesh.RemoveAllNavMeshData();
            Infectado.Vivos.Clear(); CampoDePeligros.Limpiar(); ReservaDeBestias.Vaciar();
            SP.Adaptativa.Adaptacion.Reiniciar(); Sesion.Reiniciar(); ActorRegistry.Clear();
        }

        static string NeutralesConSemilla(string escena, int semilla)
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + escena + ".unity", OpenSceneMode.Single);
            EnBlanco();
            ActorRegistry.EnsureAllRegistered();
            var n = NeutralesDeBestiario.Crear(new Bounds(Vector3.zero, new Vector3(160f, 20f, 160f)));
            n.Semilla = semilla;
            try
            {
                if (ActorRegistry.All.Count == 0) return "la escena no tiene soldados";
                for (float t = 0f; t < NeutralesDeBestiario.Primero + 20f && n.Bestias.Count == 0; t += 0.5f) n.Paso(0.5f);
                if (n.Bestias.Count == 0) return "no aparecio ninguna";
                var b = n.Bestias[0];
                int Vida() { int v = 0; foreach (var s in ActorRegistry.All) v += s.Health.Current; return v; }
                int antes = Vida();
                float tardo = 0f;
                for (; tardo < 60f && Vida() >= antes; tardo += 0.1f) { Physics.SyncTransforms(); n.Paso(0.1f); }
                bool lastima = Vida() < antes;
                var centro = b.transform.position + Vector3.up * b.AlturaDeBlanco;
                var desde = centro + Vector3.back * 4f;
                for (int i = 0; i < 400 && b.Salud.IsAlive; i++)
                {
                    b.Salud.Heal(0); Physics.SyncTransforms();
                    if (!NeutralesDeBestiario.Bala(desde, centro + Vector3.forward, 34, -1, null) && b.GetComponent<Collider>().enabled) return "la bala pasa de largo (" + b.Ficha.Id + ")";
                    if (!b.GetComponent<Collider>().enabled) break;   // enterrada: no se le puede tirar
                }
                Debug.Log($"[Bestiario] neutrales en {escena} #{semilla}: {b.Ficha.Id}, lastima a los {tardo:0}s ({lastima}), muerta {!b.Salud.IsAlive}");
                return lastima ? null : "no lastimo a nadie (" + b.Ficha.Id + " en " + b.transform.position + ")";
            }
            finally { n.Desarmar(); Object.DestroyImmediate(n.gameObject); EnBlanco(); }
        }

        [Coherencia("COH-BES-18 bestiario en Dominio (interruptor apagado): aparecen, lastiman soldados y las balas les pegan")]
        static string BestiasEnDominio() => NeutralesEn("SC_Dominio");

        [Coherencia("COH-BES-19 bestiario en un nivel de campaña de soldados: aparecen, lastiman y las balas les pegan")]
        static string BestiasEnCampanaDeSoldados() => NeutralesEn("SC_Blockout_01");
    }
}
