using System.Collections.Generic;
using SP.Core;
using UnityEngine;

namespace SP.Vida.Plaga
{
    public sealed class FabricaZombi : IFabricaVida<FichaZombi>, IVistaVida<FichaZombi>
    {
        static FabricaZombi actual;
        static CatalogoZombi catalogo;
        public static FabricaZombi Actual => actual ??= new FabricaZombi();
        static int indice;
        readonly Stack<ZombiVida> libres = new Stack<ZombiVida>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { actual = null; catalogo = null; }

        public static CatalogoZombi Fichas
        {
            get
            {
                if (catalogo != null) return catalogo;
                var c = new CatalogoZombi();
                foreach (var par in Familias.Todas)
                {
                    var t = RecursosCache.Cargar<TextAsset>("Vida/Zombis/fichas/" + par.Key);
                    if (t != null) c.Agregar(par.Key, t.text);
                }
                return catalogo = c;
            }
        }

        public ICatalogoVida<FichaZombi> Catalogo => Fichas;

        public static int IndiceDe(FichaZombi f)
        {
            var todos = Fichas.Todos;
            for (int i = 0; i < todos.Count; i++) if (todos[i] == f) return i;
            return 0;
        }

        public ICuerpoVida Armar(FichaZombi ficha, Transform padre, int lod = 0)
        {
            var c = Familias.Todas[ficha.Familia].Armar(ficha, padre);
            c.Cerrar();
            return c;
        }

        public ZombiVida Nuevo(FichaZombi f, Vector3 posicion, Transform padre = null)
        {
            ZombiVida z = null;
            var tmp = new List<ZombiVida>();
            while (libres.Count > 0)
            {
                var x = libres.Pop();
                if (x == null) continue;
                if (x.Ficha.Id == f.Id) { z = x; break; }
                tmp.Add(x);
            }
            foreach (var x in tmp) libres.Push(x);
            if (z == null) z = ZombiVida.Crear(padre, f, indice++);
            z.transform.SetParent(padre, false);
            z.Aparecer(posicion);
            return z;
        }

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null)
        {
            var f = Fichas.Buscar(id);
            if (f == null) return null;
            var z = Nuevo(f, posicion, padre);
            z.transform.rotation = giro;
            return z.gameObject;
        }

        public void Devolver(GameObject instancia)
        {
            var z = instancia != null ? instancia.GetComponent<ZombiVida>() : null;
            if (z == null) return;
            z.Retirar();
            libres.Push(z);
        }
    }
}
