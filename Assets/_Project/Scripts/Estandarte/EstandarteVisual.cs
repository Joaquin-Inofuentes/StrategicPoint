using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Dominio;

namespace SP.Estandarte
{
    // La bandera que se ve: pedestal en la base, asta y pano (en la espalda del portador cuando va llevada), luz del color
    // del bando y una columna alta cuando no esta en casa. Todo por codigo, sin colliders.
    public class EstandarteVisual : MonoBehaviour
    {
        Transform asta, pano, columna;
        Light luz;

        public static EstandarteVisual Crear(Transform padre, Estandarte e, Material material)
        {
            var raiz = new GameObject("Estandarte_" + e.Dueno);
            raiz.transform.SetParent(padre, false);
            var v = raiz.AddComponent<EstandarteVisual>();
            var pedestal = Pieza(PrimitiveType.Cylinder, "Pedestal", raiz.transform, material);
            pedestal.position = e.Casa + Vector3.up * 0.06f;
            pedestal.localScale = new Vector3(ReglasDeBandera.RadioDeBase * 1.4f, 0.05f, ReglasDeBandera.RadioDeBase * 1.4f);
            v.asta = new GameObject("Asta").transform;
            v.asta.SetParent(raiz.transform, false);
            var palo = Pieza(PrimitiveType.Cylinder, "Palo", v.asta, material);
            palo.localPosition = new Vector3(0f, 1.6f, 0f);
            palo.localScale = new Vector3(0.12f, 1.6f, 0.12f);
            v.pano = new GameObject("Pivote").transform;
            v.pano.SetParent(v.asta, false);
            v.pano.localPosition = new Vector3(0f, 2.65f, 0f);
            var tela = Pieza(PrimitiveType.Cube, "Tela", v.pano, material);
            tela.localPosition = new Vector3(0.75f, 0f, 0f);
            tela.localScale = new Vector3(1.5f, 0.95f, 0.05f);
            v.columna = Pieza(PrimitiveType.Cylinder, "Columna", v.asta, material);
            v.columna.localPosition = new Vector3(0f, 10f, 0f);
            v.columna.localScale = new Vector3(0.08f, 6f, 0.08f);
            v.luz = new GameObject("Luz").AddComponent<Light>();
            v.luz.transform.SetParent(v.asta, false);
            v.luz.transform.localPosition = new Vector3(0f, 2.6f, 0f);
            v.luz.type = LightType.Point;
            v.luz.range = 9f;
            v.luz.intensity = 3f;
            v.luz.shadows = LightShadows.None;
            v.luz.color = Bandera.ColorDe(e.Dueno);
            return v;
        }

        public void Mostrar(Estandarte e, Soldier portador)
        {
            if (portador != null)
            {
                var t = portador.transform;
                asta.position = t.position - t.forward * 0.35f;
                asta.rotation = Quaternion.Euler(-12f, t.eulerAngles.y + 90f, 0f);
            }
            else
            {
                asta.position = e.Posicion;
                asta.rotation = e.Estado == EstadoDeEstandarte.Tirado ? Quaternion.Euler(0f, 0f, 55f) : Quaternion.identity;
            }
            pano.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 3f + (int)e.Dueno) * 18f, 0f);
            columna.gameObject.SetActive(e.Estado != EstadoDeEstandarte.EnBase);
        }

        static Transform Pieza(PrimitiveType tipo, string nombre, Transform padre, Material material)
        {
            var g = GameObject.CreatePrimitive(tipo);
            g.name = nombre;
            var c = g.GetComponent<Collider>();
            c.enabled = false;
            Destroy(c);
            g.transform.SetParent(padre, false);
            if (material != null) g.GetComponent<MeshRenderer>().sharedMaterial = material;
            return g.transform;
        }
    }
}
