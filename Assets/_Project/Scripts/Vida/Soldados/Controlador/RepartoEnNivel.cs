using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Tropa
{
    // Integracion: en los niveles de campaña y en Dominio convierte soldados comunes de ambos bandos en tipos de la tropa,
    // con tope por tipo y por bando. Apagado de fabrica: se prende con -tropa en la linea de comandos o PlayerPrefs SP.Tropa=1.
    // No renombra a nadie (las misiones buscan por nombre): SoldierClasses lo reconoce por su componente.
    public sealed class RepartoEnNivel : MonoBehaviour
    {
        public const string Clave = "SP.Tropa";
        public const int TopePorTipo = 1, TopePorBando = 10;
        public static bool Forzado;                 // pruebas
        public static int Convertidos { get; private set; }
        static readonly Dictionary<string, int> porTipo = new Dictionary<string, int>();
        static readonly int[] porBando = new int[4];
        static int siguienteAliado, siguienteEnemigo = 30;
        float proximo;

        public static bool Activo => Forzado || PlayerPrefs.GetInt(Clave, 0) == 1 || Array.IndexOf(Environment.GetCommandLineArgs(), "-tropa") >= 0;

        public static bool EscenaValida(string escena) =>
            escena == "SC_Gameplay" || escena == "SC_Operacion" || escena.StartsWith("SC_Nivel", StringComparison.Ordinal) || escena.StartsWith("SC_Dominio", StringComparison.Ordinal);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            porTipo.Clear(); Array.Clear(porBando, 0, porBando.Length); Convertidos = 0;
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
            AlCargar(SceneManager.GetActiveScene(), LoadSceneMode.Single);
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (modo == LoadSceneMode.Single) { porTipo.Clear(); Array.Clear(porBando, 0, porBando.Length); }
            if (!Activo || !EscenaValida(escena.name)) return;
            var go = new GameObject("RepartoDeTropa");
            SceneManager.MoveGameObjectToScene(go, escena);
            go.AddComponent<RepartoEnNivel>();
        }

        // Solo soldados de linea con cerebro propio: ni civiles, ni prisioneros, ni enemigos especiales, ni el que maneja el jugador.
        public static bool Elegible(Soldier s)
        {
            if (s == null || !s.gameObject.activeInHierarchy || s.Health == null || !s.Health.IsAlive || s.Encarcelado) return false;
            if (s.Role == RoleType.Civilian || s.Brain == null || !s.Brain.enabled || s.Brain.Anulado || s.Brain.Pasivo || s.Brain.IsPossessedByPlayer) return false;
            if (s.GetComponent<SoldadoVivo>() != null) return false;
            if (s.Team == TeamId.Enemy && !SP.Enemigos.KitDeEnemigo.PuedeConvertir(s)) return false;
            if (s.name.StartsWith("Pesado", StringComparison.Ordinal) || s.name.StartsWith("Escudero", StringComparison.Ordinal) || s.name.StartsWith("Perro", StringComparison.Ordinal)) return false;
            var anim = s.GetComponentInChildren<Animator>(true);
            return anim != null && anim.isHuman;
        }

        public static bool Convertir(Soldier s)
        {
            if (!Elegible(s)) return false;
            int bando = Mathf.Clamp((int)s.Team, 0, porBando.Length - 1);
            if (porBando[bando] >= TopePorBando) return false;
            var tipos = RepartoDeTropa.Catalogo.Todos;
            if (tipos.Count == 0) return false;
            ref int cursor = ref (s.Team == TeamId.Player ? ref siguienteAliado : ref siguienteEnemigo);
            for (int i = 0; i < tipos.Count; i++)
            {
                var f = tipos[cursor++ % tipos.Count];
                porTipo.TryGetValue(f.Id + "/" + bando, out int n);
                if (n >= TopePorTipo || RepartoDeTropa.Catalogo.EsVariante(f.Id)) continue;
                porTipo[f.Id + "/" + bando] = n + 1;
                porBando[bando]++; Convertidos++;
                int max = s.Health.MaxHealth, vida = s.Health.Current;
                s.gameObject.AddComponent<SoldadoVivo>().Iniciar(f);
                s.Health.RestaurarVida(Mathf.Min(vida, max));   // el balance del nivel no cambia
                GameLog.Line($"[tropa] {s.name} pasa a ser {f.Rotulo}");
                return true;
            }
            return false;
        }

        void Update()
        {
            if (Time.time < proximo) return;
            proximo = Time.time + 1f;
            var todos = ActorRegistry.All;
            // De a uno por pasada: armar un cuerpo cuesta unos milisegundos.
            for (int i = 0; i < todos.Count; i++)
                if (Convertir(todos[i])) return;
        }
    }
}
