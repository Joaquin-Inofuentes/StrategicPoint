using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Vehicles;

namespace SP.Red
{
    // Los objetos que ya vienen en la escena, con un nombre que da igual en todas las maquinas (hash del camino con indices de hermano).
    // El anfitrion recorre el catalogo de a tandas y manda lo que cambio (prendido, dibujo, colision, lugar, destruido); el invitado lo copia.
    // Asi puertas, portones, torres y destruibles se replican sin que ningun nivel sepa de la red.
    public sealed class CatalogoDeEscena
    {
        const int PorPaso = 1500, CambiosPorPaso = 120;
        const byte Prendido = 1, Dibujo = 2, Choque = 4, Destruido = 8, ConLugar = 16;

        sealed class Objeto
        {
            public int Clave;
            public Transform T;
            public Renderer Dibujo;
            public Collider Choque;
            public byte Estado;
            public Vector3 Lugar;
            public Quaternion Giro;
            public Vector3 Escala;
            public bool Cambiado, Movido;
            public float Proximo;      // un objeto que se mueve sin parar no llena la red
        }

        readonly List<Objeto> todos = new List<Objeto>();
        readonly Dictionary<int, Objeto> porClave = new Dictionary<int, Objeto>();
        readonly Dictionary<Transform, int> claves = new Dictionary<Transform, int>();
        int cursor;

        public int Cantidad => todos.Count;
        public int Aplicados { get; private set; }
        public int SinPar { get; private set; }

        public CatalogoDeEscena(Scene escena)
        {
            var raices = escena.GetRootGameObjects();
            for (int i = 0; i < raices.Length; i++) Recorrer(raices[i].transform, 17, i, false);
        }

        static int Mezclar(int h, string s, int i)
        {
            unchecked
            {
                foreach (char c in s) h = (h ^ c) * 16777619;
                return (h ^ (i + 1)) * 16777619;
            }
        }

        void Recorrer(Transform t, int h, int indice, bool ajeno)
        {
            h = Mezclar(h, t.name, indice);
            while (porClave.ContainsKey(h)) h = Mezclar(h, "", 0);   // dos caminos con el mismo hash: pasa igual en todas las maquinas
            claves[t] = h;
            // Soldados y vehiculos van por la foto; la interfaz, las camaras y las particulas son de cada maquina.
            bool cuerpo = t.GetComponent<Soldier>() != null || t.GetComponent<Vehicle>() != null;
            ajeno |= cuerpo || t.GetComponent<Canvas>() != null || t.GetComponent<Camera>() != null || t.GetComponent<ParticleSystem>() != null || t.GetComponent<Animator>() != null;
            if (cuerpo) porClave[h] = new Objeto { Clave = h, T = t };
            if (!ajeno)
            {
                var o = new Objeto { Clave = h, T = t, Dibujo = t.GetComponent<Renderer>(), Choque = t.GetComponent<Collider>() };
                Leer(o, out o.Estado); o.Lugar = t.localPosition; o.Giro = t.localRotation; o.Escala = t.localScale;
                porClave[h] = o; todos.Add(o);
            }
            for (int i = 0; i < t.childCount; i++) Recorrer(t.GetChild(i), h, i, ajeno);
        }

        static void Leer(Objeto o, out byte estado)
        {
            estado = Destruido;
            if (o.T == null) return;
            estado = (byte)((o.T.gameObject.activeSelf ? Prendido : 0) | (o.Dibujo != null && o.Dibujo.enabled ? Dibujo : 0) | (o.Choque != null && o.Choque.enabled ? Choque : 0));
        }

        public int ClaveDe(Transform t) => claves.TryGetValue(t, out int h) ? h : 0;
        public Transform Buscar(int clave) => porClave.TryGetValue(clave, out var o) ? o.T : null;

        // Anfitrion. 'todo': lo que cambio desde que cargo la escena, para el que recien entra.
        public byte[] Cambios(bool todo, float ahora)
        {
            var lista = new List<Objeto>();
            int n = todo ? todos.Count : Mathf.Min(PorPaso, todos.Count);
            for (int k = 0; k < n && (todo || lista.Count < CambiosPorPaso); k++)
            {
                var o = todos[todo ? k : cursor];
                if (!todo) cursor = (cursor + 1) % todos.Count;
                if ((o.Estado & Destruido) != 0) { if (todo) lista.Add(o); continue; }
                Leer(o, out byte e);
                bool movio = o.T != null && ((o.T.localPosition - o.Lugar).sqrMagnitude > 0.0025f || Quaternion.Angle(o.T.localRotation, o.Giro) > 1f || (o.T.localScale - o.Escala).sqrMagnitude > 0.0025f);
                if (movio && !todo && ahora < o.Proximo && e == o.Estado) continue;
                if (e != o.Estado || movio)
                {
                    o.Estado = e; o.Cambiado = true; o.Movido |= movio;
                    if (movio) { o.Lugar = o.T.localPosition; o.Giro = o.T.localRotation; o.Escala = o.T.localScale; o.Proximo = ahora + 0.4f; }
                    if (!todo) { lista.Add(o); continue; }
                }
                if (todo && o.Cambiado) lista.Add(o);
            }
            if (lista.Count == 0) return null;
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            w.Write((ushort)Mathf.Min(lista.Count, ushort.MaxValue));
            foreach (var o in lista)
            {
                w.Write(o.Clave);
                w.Write((byte)(o.Estado | (o.Movido ? ConLugar : 0)));
                if (!o.Movido) continue;
                Escribir(w, o.Lugar);
                w.Write(o.Giro.x); w.Write(o.Giro.y); w.Write(o.Giro.z); w.Write(o.Giro.w);
                Escribir(w, o.Escala);
            }
            w.Flush();
            return m.ToArray();
        }

        // Invitado.
        public void Aplicar(BinaryReader r)
        {
            int n = r.ReadUInt16();
            for (int i = 0; i < n; i++)
            {
                int clave = r.ReadInt32();
                byte e = r.ReadByte();
                Vector3 lugar = default, escala = default; Quaternion giro = default;
                bool conLugar = (e & ConLugar) != 0;
                if (conLugar) { lugar = LeerVector(r); giro = new Quaternion(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); escala = LeerVector(r); }
                if (!porClave.TryGetValue(clave, out var o)) { SinPar++; continue; }
                if (o.T == null) continue;
                Aplicados++;
                if ((e & Destruido) != 0) { Object.Destroy(o.T.gameObject); continue; }
                if (conLugar) { o.T.localPosition = lugar; o.T.localRotation = giro; o.T.localScale = escala; }
                if (o.Dibujo != null) o.Dibujo.enabled = (e & Dibujo) != 0;
                if (o.Choque != null) o.Choque.enabled = (e & Choque) != 0;
                bool prendido = (e & Prendido) != 0;
                if (o.T.gameObject.activeSelf != prendido) o.T.gameObject.SetActive(prendido);
            }
        }

        // Prendidos o destruidos distinto que al cargar: huella para comparar maquinas en las pruebas.
        public ulong Huella()
        {
            ulong h = 1469598103934665603UL;
            foreach (var o in todos)
            {
                if (o.Dibujo == null && o.Choque == null) continue;
                Leer(o, out byte e);
                unchecked { h = (h ^ (uint)o.Clave) * 1099511628211UL; h = (h ^ (byte)(e & (Prendido | Destruido))) * 1099511628211UL; }
            }
            return h;
        }

        public static void Escribir(BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); }
        public static Vector3 LeerVector(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    }
}
