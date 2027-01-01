using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace SP.Player
{
    // Los dedos de un perfil: botones, stick, mirar y los gestos de la vista desde arriba. Es logica pura sobre una lista de toques; lo que
    // produce sale por EntradaTactilVirtual (las mismas ordenes que teclado y mouse).
    public sealed class MandoDePerfil
    {
        public const float MilimetrosDeArrastre = 3f, MilimetrosPorPasoDeZoom = 7f, SegundosDeToque = 0.45f;
        const int IdDeArrastre = 100000;
        enum Rol { Ignorado, Boton, Stick, Mirar, Cuadro, Mundo, Camara }
        struct Dedo { public Rol Rol; public int Boton; public Vector2 Origen, Anterior; public float Desde; }

        readonly Dictionary<int, Dedo> dedos = new Dictionary<int, Dedo>();
        readonly List<int> idos = new List<int>();
        readonly List<ToqueTactil> libres = new List<ToqueTactil>();
        public Vector2[] Centro = new Vector2[0];
        public float[] Radio = new float[0];
        public bool[] Apretado = new bool[0];
        public PerfilTactil Perfil { get; private set; }
        Vector2? toquePendiente;   // toque corto: se aprieta un cuadro y se suelta al siguiente
        bool toqueBajo, huboPellizco;
        float pellizco, separacion;

        // true cuando el toque corto tiene que ser clic izquierdo (hay una obra o una orden armada, o nada elegido).
        public static Func<bool> ToqueEsIzquierdo;

        public void Acomodar(PerfilTactil p, DisposicionTactil d)
        {
            Perfil = p;
            int n = p.Botones.Length;
            if (Centro.Length != n) { Centro = new Vector2[n]; Radio = new float[n]; Apretado = new bool[n]; }
            float r = d.Diametro * 0.5f, paso = d.Diametro * 1.12f, m = d.Diametro * 0.18f;
            // La fila de arriba: desde la pausa hacia la izquierda; si no entra antes del objetivo, baja un renglon.
            float x = d.Centro[(int)BotonTactil.Pausa].x - paso, y = d.Centro[(int)BotonTactil.Pausa].y - p.BajarFila * d.Diametro;
            // En Captura de puestos el marcador ocupa el centro de arriba: la fila sale del borde izquierdo.
            bool porIzquierda = SP.Dominio.DominioDirector.Activo != null;
            if (porIzquierda) { x = d.Segura.xMin + m + r; y = d.Segura.yMax - m - r; paso = -paso; }
            for (int i = 0; i < n; i++)
            {
                var l = p.Botones[i].Lugar;
                if (l == LugarTactil.Fila)
                {
                    if (!porIzquierda && x - r < d.Objetivo.xMax) { x = d.Centro[(int)BotonTactil.Pausa].x; y -= paso; }
                    // Por la izquierda entran tres antes del marcador; los demas bajan un renglon.
                    if (porIzquierda && y > d.Segura.yMax - m - r - 1f && x > d.Segura.xMin + m + r - 2.5f * paso) { x = d.Segura.xMin + m + r - 2f * paso; y -= d.Diametro; }
                    Centro[i] = new Vector2(x, y); Radio[i] = r; x -= paso;
                }
                else if (l == LugarTactil.Seleccionar)
                {
                    Radio[i] = r * 1.3f;
                    Centro[i] = new Vector2(d.Segura.xMin + m + Radio[i], Mathf.Max(d.Segura.yMin + m, d.Fichas.yMax + m, d.Alto * p.PisoDeSeleccionar) + Radio[i]);
                }
                else { Centro[i] = d.Centro[(int)l]; Radio[i] = d.Radio[(int)l]; }
            }
        }

        public void Soltar()
        {
            dedos.Clear(); toquePendiente = null; toqueBajo = false; huboPellizco = false; pellizco = 0f; separacion = 0f;
            for (int i = 0; i < Apretado.Length; i++) Apretado[i] = false;
        }

        int BotonEn(Vector2 p)
        {
            for (int i = 0; i < Centro.Length; i++) { float r = Radio[i] * 1.1f; if ((p - Centro[i]).sqrMagnitude <= r * r) return i; }
            return -1;
        }

        bool Seleccionando()
        {
            for (int i = 0; i < Apretado.Length; i++) if (Apretado[i] && Perfil.Botones[i].Lugar == LugarTactil.Seleccionar) return true;
            return false;
        }

        // Procesa los toques del cuadro y devuelve los que NO son suyos (para MandoTactil, en la campana a pie o en vehiculo).
        public List<ToqueTactil> Procesar(IList<ToqueTactil> toques, DisposicionTactil d, Func<Vector2, bool> sobreInterfaz, float ahora)
        {
            libres.Clear();
            for (int i = 0; i < Apretado.Length; i++) Apretado[i] = false;
            idos.Clear(); idos.AddRange(dedos.Keys);
            float mm = Mathf.Max(0.5f, d.PixelesPorMm);
            // Primero los botones: SELECCIONAR tiene que estar tomado antes de repartir el resto.
            for (int n = 0; n < toques.Count; n++)
            {
                var t = toques[n];
                idos.Remove(t.Id);
                if (!dedos.TryGetValue(t.Id, out var dedo))
                {
                    dedo = new Dedo { Origen = t.Pos, Anterior = t.Pos, Desde = ahora, Boton = BotonEn(t.Pos) };
                    if (dedo.Boton >= 0) dedo.Rol = Rol.Boton;
                    else if (sobreInterfaz != null && sobreInterfaz(t.Pos)) dedo.Rol = Rol.Ignorado;
                    else if (Perfil.Stick && d.ZonaStick.Contains(t.Pos) && !Hay(Rol.Stick)) dedo.Rol = Rol.Stick;
                    else if (Perfil.Gestos) dedo.Rol = Rol.Mundo;
                    else if (Perfil.Mirar) dedo.Rol = Rol.Mirar;
                    else dedo.Rol = Rol.Ignorado;
                    dedos[t.Id] = dedo;
                }
                if (dedo.Rol == Rol.Boton && dedo.Boton < Apretado.Length) Apretado[dedo.Boton] = true;
            }
            int mundo = Repartir(toques, d, mm, out var a, out var b);
            if (Perfil.Gestos) Camara(toques, mundo, a, b, mm);
            foreach (var id in idos) Levantar(id, ahora, mm);
            Toque();
            for (int i = 0; i < Apretado.Length; i++)
            {
                if (!Apretado[i]) continue;
                var bt = Perfil.Botones[i];
                if (bt.Raton.HasValue) EntradaTactilVirtual.Boton(bt.Raton.Value);
                if (bt.Tecla != null) EntradaTactilVirtual.Tecla(bt.Tecla());
            }
            return libres;
        }

        // Lo que hace cada dedo segun su rol; devuelve cuantos hay sobre el mundo (y donde estan los dos primeros).
        int Repartir(IList<ToqueTactil> toques, DisposicionTactil d, float mm, out Vector2 a, out Vector2 b)
        {
            bool sel = Perfil.Gestos && Seleccionando();
            int mundo = 0; a = default; b = default;
            for (int n = 0; n < toques.Count; n++)
            {
                var t = toques[n];
                var dedo = dedos[t.Id];
                Vector2 paso = t.Pos - dedo.Anterior, total = t.Pos - dedo.Origen;
                bool lejos = total.magnitude > MilimetrosDeArrastre * mm;
                switch (dedo.Rol)
                {
                    case Rol.Boton:   // con el pulgar en FUEGO se sigue apuntando
                        // Arrastrar desde ÓRDENES elige en el radial: se entrega como un dedo de mirar (en el centro, lejos de los botones).
                        if (Perfil.Botones[dedo.Boton].Arrastra) libres.Add(new ToqueTactil(t.Id + IdDeArrastre, new Vector2(d.Ancho * 0.5f, d.Alto * 0.6f) + total));
                        if (Perfil.Mirar && Perfil.Botones[dedo.Boton].Lugar == LugarTactil.Disparar) EntradaTactilVirtual.Girar(paso / mm * 7f);
                        break;
                    case Rol.Stick:
                        var v = Vector2.ClampMagnitude(total / Mathf.Max(1f, d.StickRadio), 1f);
                        Direccion(v, 0.35f);
                        if (v.magnitude >= MandoTactil.UmbralDeCorrer && v.y > 0.3f) EntradaTactilVirtual.Tecla(Key.LeftShift);
                        break;
                    case Rol.Mirar:
                        EntradaTactilVirtual.Girar(paso / mm * 7f);
                        break;
                    case Rol.Mundo:
                        if (sel && !Hay(Rol.Cuadro)) dedo.Rol = Rol.Cuadro;
                        else { if (mundo == 0) a = t.Pos; else b = t.Pos; mundo++; if (lejos && !sel) dedo.Rol = Rol.Camara; }
                        break;
                    case Rol.Camara:
                        if (mundo == 0) a = t.Pos; else b = t.Pos;
                        mundo++;
                        break;
                }
                if (dedo.Rol == Rol.Cuadro) { EntradaTactilVirtual.Puntero(t.Pos); EntradaTactilVirtual.Boton(MouseButton.Left); }
                dedo.Anterior = t.Pos;
                dedos[t.Id] = dedo;
                if (dedo.Rol != Rol.Boton && !Perfil.Gestos && !Perfil.Stick && !Perfil.Mirar) libres.Add(t);
            }
            return mundo;
        }

        void Direccion(Vector2 v, float umbral)
        {
            if (v.y > umbral) EntradaTactilVirtual.Tecla(Key.W);
            if (v.y < -umbral) EntradaTactilVirtual.Tecla(Key.S);
            if (v.x > umbral) EntradaTactilVirtual.Tecla(Key.D);
            if (v.x < -umbral) EntradaTactilVirtual.Tecla(Key.A);
        }

        // Un dedo arrastrando mueve la camara; dos, acercan o alejan.
        void Camara(IList<ToqueTactil> toques, int mundo, Vector2 a, Vector2 b, float mm)
        {
            if (mundo >= 2)
            {
                huboPellizco = true;
                float s = Vector2.Distance(a, b);
                if (separacion > 0f) pellizco += s - separacion;
                separacion = s;
                EntradaTactilVirtual.Puntero((a + b) * 0.5f);
                float paso = MilimetrosPorPasoDeZoom * mm;
                while (pellizco >= paso) { EntradaTactilVirtual.Rueda(1f); pellizco -= paso; }
                while (pellizco <= -paso) { EntradaTactilVirtual.Rueda(-1f); pellizco += paso; }
                return;
            }
            separacion = 0f; pellizco = 0f;
            if (mundo == 0) { huboPellizco = false; return; }
            if (huboPellizco) return;
            for (int n = 0; n < toques.Count; n++)
            {
                var dedo = dedos[toques[n].Id];
                if (dedo.Rol != Rol.Camara) continue;
                Vector2 paso = toques[n].Pos - lastCamara.GetValueOrDefault(toques[n].Id, dedo.Origen), total = toques[n].Pos - dedo.Origen;
                lastCamara[toques[n].Id] = toques[n].Pos;
                // Se arrastra el mapa: la camara va al reves que el dedo.
                if (Perfil.PanConTeclas) Direccion(-total / (MilimetrosDeArrastre * mm), 1f);
                else { EntradaTactilVirtual.Puntero(toques[n].Pos); EntradaTactilVirtual.Boton(MouseButton.Middle); EntradaTactilVirtual.Girar(paso); }
            }
        }
        readonly Dictionary<int, Vector2> lastCamara = new Dictionary<int, Vector2>();

        void Levantar(int id, float ahora, float mm)
        {
            var dedo = dedos[id];
            dedos.Remove(id); lastCamara.Remove(id);
            if (dedo.Rol == Rol.Mundo && !huboPellizco && ahora - dedo.Desde <= SegundosDeToque
                && (dedo.Anterior - dedo.Origen).magnitude <= MilimetrosDeArrastre * mm) toquePendiente = dedo.Anterior;
        }

        void Toque()
        {
            if (!toquePendiente.HasValue) return;
            EntradaTactilVirtual.Puntero(toquePendiente.Value);
            if (toqueBajo) { toqueBajo = false; toquePendiente = null; return; }   // este cuadro va suelto
            EntradaTactilVirtual.Boton(Perfil.ToqueIzquierdo || (ToqueEsIzquierdo != null && ToqueEsIzquierdo()) ? MouseButton.Left : MouseButton.Right);
            toqueBajo = true;
        }

        bool Hay(Rol r)
        {
            foreach (var kv in dedos) if (kv.Value.Rol == r) return true;
            return false;
        }
    }
}
