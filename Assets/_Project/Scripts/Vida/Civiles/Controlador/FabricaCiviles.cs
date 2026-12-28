using System.Collections.Generic;
using UnityEngine;

namespace SP.Vida.Gente
{
    public sealed class FabricaCiviles : IFabricaVida<FichaCivil>
    {
        readonly VistaCiviles vista = new VistaCiviles();
        readonly Dictionary<string, Stack<CivilVida>> reserva = new Dictionary<string, Stack<CivilVida>>();
        public ICatalogoVida<FichaCivil> Catalogo { get; }
        public FabricaCiviles(ICatalogoVida<FichaCivil> catalogo = null) => Catalogo = catalogo ?? CargaCiviles.Catalogo;

        public GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null)
        {
            var f = Catalogo.Buscar(id);
            if (f == null) return null;
            if (reserva.TryGetValue(id, out var pila))
                while (pila.Count > 0)
                {
                    var c = pila.Pop();
                    if (c == null) continue;
                    c.transform.SetParent(padre, false);
                    c.gameObject.SetActive(true);
                    c.Reiniciar(posicion, giro);
                    return c.gameObject;
                }
            var raiz = new GameObject("Civil " + f.Codigo + " " + f.Nombre);
            raiz.transform.SetParent(padre, false);
            raiz.transform.SetPositionAndRotation(posicion, giro);
            var cuerpo = (CuerpoCivil)vista.Armar(f, raiz.transform);
            CivilVida.Montar(raiz, cuerpo);
            return raiz;
        }

        public void Devolver(GameObject instancia)
        {
            if (instancia == null || !instancia.activeSelf) return;
            var c = instancia.GetComponent<CivilVida>();
            if (c == null) return;
            instancia.SetActive(false);
            if (!reserva.TryGetValue(c.Ficha.Id, out var pila)) reserva[c.Ficha.Id] = pila = new Stack<CivilVida>();
            pila.Push(c);
        }
    }
}
