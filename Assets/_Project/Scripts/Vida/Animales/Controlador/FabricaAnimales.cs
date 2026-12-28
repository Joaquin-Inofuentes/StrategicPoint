using System.Collections.Generic;
using SP.Combat;
using SP.Core;
using UnityEngine;

namespace SP.Vida.Fauna
{
    public sealed class FabricaAnimales : IFabricaVida<FichaAnimal>
    {
        public const string Carpeta = "Vida/Animales/";
        static CatalogoAnimales catalogo;
        static int proximoId = 900000;
        readonly Dictionary<string, Stack<GameObject>> libres = new Dictionary<string, Stack<GameObject>>();
        readonly VistaAnimales vista = new VistaAnimales();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { catalogo = null; proximoId = 900000; }

        static string Texto(string ruta) { var t = RecursosCache.Cargar<TextAsset>(ruta); return t != null ? t.text : null; }
        public static CatalogoAnimales Cargar() => catalogo ?? (catalogo = new CatalogoAnimales(f => Texto(Carpeta + "fichas/" + f), Texto(Carpeta + "conteo")));
        public static void Recargar() => catalogo = null;
        public ICatalogoVida<FichaAnimal> Catalogo => Cargar();

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null)
        {
            var f = Cargar().Buscar(id);
            if (f == null) return null;
            AnimalVida a;
            if (libres.TryGetValue(id, out var pila) && pila.Count > 0 && pila.Peek() != null)
            {
                var go = pila.Pop(); go.transform.SetParent(padre, false); go.transform.SetPositionAndRotation(posicion, giro); go.SetActive(true);
                a = go.GetComponent<AnimalVida>();
            }
            else
            {
                var go = new GameObject(f.Codigo + "_" + f.Nombre);
                go.transform.SetParent(padre, false); go.transform.SetPositionAndRotation(posicion, giro);
                a = go.AddComponent<AnimalVida>();
                a.Montar(f, vista.Armar(f, go.transform) as CuerpoAnimal);
            }
            a.Reiniciar_(proximoId++);
            return a.gameObject;
        }

        public void Devolver(GameObject instancia)
        {
            var a = instancia != null ? instancia.GetComponent<AnimalVida>() : null;
            if (a == null || !instancia.activeSelf) return;
            instancia.SetActive(false);
            if (!libres.TryGetValue(a.Ficha.Id, out var pila)) libres[a.Ficha.Id] = pila = new Stack<GameObject>();
            pila.Push(instancia);
        }
    }
}
