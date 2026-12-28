using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Tropa
{
    // Catalogo cargado del proyecto, clases por tipo y el enganche con SoldierClasses (por prefijo del nombre).
    public static class RepartoDeTropa
    {
        public const string Prefijo = "SOL-";
        static CatalogoDeTropa catalogo;
        static Dictionary<string, Type> clases;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar() => catalogo = null;

        public static string Texto(string ruta)
        {
            var t = RecursosCache.Cargar<TextAsset>("Vida/Soldados/" + ruta);
            return t != null ? t.text : null;
        }

        public static CatalogoDeTropa Catalogo => catalogo ?? (catalogo = new CatalogoDeTropa(f => Texto("fichas/" + f), Texto("conteo")));

        public static Dictionary<string, Type> Clases
        {
            get
            {
                if (clases != null) return clases;
                clases = new Dictionary<string, Type>(StringComparer.Ordinal);
                foreach (var t in typeof(SoldadoVida).Assembly.GetTypes())
                {
                    if (t.IsAbstract || !typeof(SoldadoVida).IsAssignableFrom(t)) continue;
                    var a = (TipoDeTropaAttribute)Attribute.GetCustomAttribute(t, typeof(TipoDeTropaAttribute));
                    if (a != null) clases[a.Id] = t;
                }
                return clases;
            }
        }

        public static SoldadoVida CrearClase(string id)
        {
            if (!Clases.TryGetValue(id, out var t)) throw new InvalidOperationException("no hay clase para el tipo " + id);
            return (SoldadoVida)Activator.CreateInstance(t);
        }

        public static FichaDeSoldado FichaDe(Soldier s)
        {
            if (s == null || !s.name.StartsWith(Prefijo, StringComparison.Ordinal) || s.name.Length < 6) return null;
            return Catalogo.PorCodigo(s.name.Substring(0, 6));
        }

        // Enganche de SoldierClasses.Para: la definicion (nombre del HUD, malla, armas) de un soldado de la tropa.
        public static bool TryDef(Soldier s, out SoldierClasses.Def def)
        {
            def = default;
            var vivo = s != null ? s.GetComponent<SoldadoVivo>() : null;
            var f = vivo != null && vivo.Ficha != null ? vivo.Ficha : FichaDe(s);
            if (f == null) return false;
            var clase = vivo != null && vivo.Conducta != null ? vivo.Conducta : CrearClase(f.Id);
            uint c = f.Color;
            def = new SoldierClasses.Def
            {
                Nombre = f.Rotulo, Malla = f.Malla, Loadout = clase.ArmasDelJuego, Enemigo = s.Team == TeamId.Enemy,
                Color = new Color(((c >> 16) & 255) / 255f, ((c >> 8) & 255) / 255f, (c & 255) / 255f),
            };
            return true;
        }
    }

    // Crea y recicla soldados de la tropa sobre los prefabs de soldado.
    public sealed class FabricaDeTropa : IFabricaVida<FichaDeSoldado>
    {
        readonly GameObject aliado, enemigo;
        readonly Dictionary<string, Stack<GameObject>> libres = new Dictionary<string, Stack<GameObject>>();
        int numero;
        public int Creados { get; private set; }

        public FabricaDeTropa(GameObject prefabAliado, GameObject prefabEnemigo) { aliado = prefabAliado; enemigo = prefabEnemigo != null ? prefabEnemigo : prefabAliado; }

        public ICatalogoVida<FichaDeSoldado> Catalogo => RepartoDeTropa.Catalogo;

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null) => Crear(id, posicion, giro, padre, TeamId.Player);

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre, TeamId bando)
        {
            var f = RepartoDeTropa.Catalogo.Buscar(id);
            if (f == null) return null;
            string clave = id + "/" + bando;
            GameObject go;
            if (libres.TryGetValue(clave, out var pila) && pila.Count > 0)
            {
                go = pila.Pop();
                go.transform.SetPositionAndRotation(posicion, giro);
                go.transform.SetParent(padre, true);
                go.SetActive(true);
                var s0 = go.GetComponent<Soldier>();
                s0.Health.Initialize(s0.Id, f.Vida);
                ActorRegistry.Register(s0);
                if (s0.Brain != null) s0.Brain.ResetearTrasRevivir(true);
                go.GetComponent<SoldadoVivo>().Iniciar(f);
                return go;
            }
            go = UnityEngine.Object.Instantiate(bando == TeamId.Player ? aliado : enemigo, posicion, giro, padre);
            go.name = f.Rotulo + " (" + (++numero) + ")";
            Creados++;
            var s = go.GetComponent<Soldier>();
            s.Configure(go.name, bando, RoleType.Assault, f.Vida);
            s.Bootstrap();
            ActorRegistry.Register(s);
            if (s.Weapon != null && ProjectilePool.Activo != null) s.Weapon.SetPool(ProjectilePool.Activo);
            if (s.Brain != null) s.Brain.enabled = true;
            go.AddComponent<SoldadoVivo>().Iniciar(f);
            return go;
        }

        public void Devolver(GameObject instancia)
        {
            if (instancia == null) return;
            var v = instancia.GetComponent<SoldadoVivo>();
            var s = instancia.GetComponent<Soldier>();
            if (v == null || s == null) return;
            v.Soltar();
            ActorRegistry.Unregister(s);
            instancia.SetActive(false);
            string clave = v.Ficha.Id + "/" + s.Team;
            if (!libres.TryGetValue(clave, out var pila)) libres[clave] = pila = new Stack<GameObject>();
            pila.Push(instancia);
        }
    }
}
