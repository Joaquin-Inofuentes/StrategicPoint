using System.Collections.Generic;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    public interface IVistaDePieza
    {
        Transform Boca { get; }
        void Estado(int estado, float progreso);
        void Disparo();
        void Dano(float vida01);
    }

    public sealed class VistaDePiezas : IVistaMil<FichaDePieza>
    {
        public GameObject Armar(FichaDePieza ficha, Transform padre, int lod = 0)
        {
            var go = new GameObject(ficha.Id);
            go.transform.SetParent(padre, false);
            var v = go.AddComponent<VistaPiezaMil>();
            v.Configurar(ficha.Id, lod);
            return go;
        }
    }

    // Componente del prefab: arma malla y colision desde la ficha (el prefab no guarda mallas).
    [ExecuteAlways]
    public sealed class VistaPiezaMil : MonoBehaviour, IVistaDePieza
    {
        [SerializeField] string id;
        [SerializeField] int lod;

        readonly Dictionary<Grupo, Transform> nodos = new Dictionary<Grupo, Transform>();
        readonly Dictionary<Grupo, Quaternion> giros = new Dictionary<Grupo, Quaternion>();
        readonly Dictionary<Grupo, Vector3> reposo = new Dictionary<Grupo, Vector3>();
        float retroceso, recorrido;

        public string Id => id;
        public FichaDePieza Ficha { get; private set; }
        public PlanoDePieza Plano { get; private set; }
        public Transform Boca { get; private set; }
        public int EstadoActual { get; private set; }
        public float Vida01 { get; private set; } = 1f;

        public void Configurar(string idDeFicha, int nivel = 0)
        {
            if (Plano != null && (id != idDeFicha || lod != nivel)) Desarmar();
            id = idDeFicha; lod = nivel; Asegurar();
        }

        void OnEnable() => Asegurar();

        public bool Asegurar()
        {
            if (Plano != null && Boca != null) return true;
            if (string.IsNullOrEmpty(id)) return false;
            Ficha = CatalogoDePiezas.Actual.Buscar(id);
            if (Ficha == null) return false;
            Desarmar();
            Plano = ArmadoDePieza.Armar(Ficha, transform, lod, nodos);
            if (Plano == null) return false;
            foreach (var kv in nodos) { giros[kv.Key] = kv.Value.localRotation; reposo[kv.Key] = kv.Value.localPosition; }
            var cano = Plano.Buscar("TurretBarrel");
            var padre = cano != null ? nodos[cano] : transform;
            Boca = ArmadoDePieza.Nodo(padre, "Boca", Plano.Boca - (cano != null ? cano.Pivote : Vector3.zero));
            return true;
        }

        void Desarmar()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var h = transform.GetChild(i).gameObject;
                if ((h.hideFlags & HideFlags.DontSave) != 0) SP.Ambiente.KitDeAmbiente.Borrar(h);
            }
            nodos.Clear(); giros.Clear(); reposo.Clear(); Plano = null; Boca = null; retroceso = 0f; recorrido = 0f; EstadoActual = 0; Vida01 = 1f;
        }

        public Transform Nodo(string nombre)
        {
            foreach (var kv in nodos) if (kv.Key.Nombre == nombre) return kv.Value;
            return null;
        }

        // Pose del estado: 'progreso' 0..1 interpola hacia el estado pedido.
        public void Estado(int estado, float progreso)
        {
            EstadoActual = estado;
            float f = Mathf.Clamp01(progreso) * Mathf.Clamp(estado, 0, 1);
            int estados = Ficha != null ? Mathf.Max(2, Ficha.Entero("estados", 2)) : 2;
            if (estado > 0 && estados > 2) f = Mathf.Clamp01(progreso) * Mathf.Clamp01(estado / (float)(estados - 1));
            foreach (var kv in nodos)
            {
                var g = kv.Key; var t = kv.Value; if (t == null) continue;
                switch (g.Movimiento)
                {
                    case Mov.Desliza: t.localPosition = reposo[g] + g.Eje.normalized * (g.Cantidad * f); break;
                    case Mov.Rota: t.localRotation = Quaternion.AngleAxis(g.Cantidad * f, g.Eje) * giros[g]; break;
                    case Mov.Muestra: t.gameObject.SetActive(estado > 0); break;
                    case Mov.Oculta: t.gameObject.SetActive(estado == 0); break;
                }
            }
        }

        public void Disparo() { retroceso = 1f; Aplicar(); }

        public void Dano(float vida01)
        {
            Vida01 = Mathf.Clamp01(vida01);
            foreach (var kv in nodos)
                if (kv.Key.Movimiento == Mov.Dano && kv.Value != null) kv.Value.gameObject.SetActive(Vida01 < 0.5f);
        }

        // Animaciones continuas: ruedas segun lo andado, rotores y retroceso.
        public void Tick(float dt, float velocidad = 0f)
        {
            recorrido += velocidad * dt;
            foreach (var kv in nodos)
            {
                var g = kv.Key; var t = kv.Value; if (t == null) continue;
                if (g.Movimiento == Mov.Rueda && velocidad != 0f) t.localRotation = Quaternion.AngleAxis(recorrido * Mathf.Rad2Deg / Mathf.Max(0.1f, t.localPosition.y), Vector3.right) * giros[g];
                else if (g.Movimiento == Mov.Giro) t.Rotate(g.Eje, (g.Cantidad == 0f ? 2f : g.Cantidad) * 360f * dt, Space.Self);
            }
            if (retroceso > 0f) { retroceso = Mathf.Max(0f, retroceso - dt * 6f); Aplicar(); }
        }

        void Aplicar()
        {
            foreach (var kv in nodos)
                if (kv.Key.Movimiento == Mov.Retroceso && kv.Value != null)
                    kv.Value.localPosition = reposo[kv.Key] + kv.Key.Eje.normalized * (kv.Key.Cantidad * retroceso);
        }

        public void Reiniciar()
        {
            if (Plano == null) return;
            retroceso = 0f; recorrido = 0f; Estado(0, 1f); Dano(1f); Aplicar();
            foreach (var kv in nodos) if (kv.Value != null) { kv.Value.localRotation = giros[kv.Key]; kv.Value.localPosition = reposo[kv.Key]; }
        }
    }
}
