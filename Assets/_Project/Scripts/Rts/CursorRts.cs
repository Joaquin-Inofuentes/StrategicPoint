using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace SP.Rts
{
    // Los cursores, pintados por codigo. Con el dedo no hay cursor; al salir vuelve el del sistema.
    public sealed class CursorRts
    {
        const int Lado = 32;
        static readonly Color32 Verde = new Color32(97, 242, 122, 255), Rojo = new Color32(245, 82, 66, 255), Azul = new Color32(102, 178, 255, 255),
            Oro = new Color32(255, 204, 61, 255), Blanco = new Color32(245, 247, 255, 255), Borde = new Color32(10, 12, 18, 255), Nada = default;

        readonly Dictionary<TipoDeCursor, Texture2D> texturas = new Dictionary<TipoDeCursor, Texture2D>();
        readonly RtsControles c;
        public TipoDeCursor Puesto { get; private set; }

        public CursorRts(RtsControles controles) { c = controles; }

        public ContextoDeCursor Contexto(Vector2 pantalla, bool sobreElHud)
        {
            var x = new ContextoDeCursor { HayUnidades = c.Seleccion.Count > 0, SobreElHud = sobreElHud, Modo = c.Modo };
            foreach (var u in c.Seleccion) x.HayInfanteria |= u.Vehiculo == null;
            if (!c.Suelo(pantalla, out var p)) { x.FueraDelMapa = true; return x; }
            var debajo = c.EntidadEn(pantalla);
            x.Enemigo = debajo != null && debajo.Bando != c.Director.Vista;
            x.PuedeEntrar = debajo != null && c.Guarnicion.Admite(debajo, c.Seleccion);
            x.SobreRoca = c.Director.Mapa.Bloqueado(p.x, p.z, 0.5f);
            x.FueraDelMapa = Mathf.Abs(p.x) > RtsMapa.Medio || Mathf.Abs(p.z) > RtsMapa.Medio;
            x.PuedeConstruir = c.Modo == ModoDeClic.Construir && c.Director.PuedeUbicar(c.Obra, new Vector3(Mathf.Round(p.x), 0f, Mathf.Round(p.z)));
            return x;
        }

        public void Actualizar()
        {
            var m = Mouse.current;
            if (m == null || !c.LeerEntrada || c.Pausado || c.Director.Terminada || SP.Player.PerfilesEnPantalla.EsTactil) { Poner(TipoDeCursor.Normal); return; }
            bool sobreElHud = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            Poner(CursorPorObjetivo.De(Contexto(m.position.ReadValue(), sobreElHud)));
        }

        public void Poner(TipoDeCursor t)
        {
            if (t == Puesto) return;
            Puesto = t;
            if (t == TipoDeCursor.Normal) { Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); return; }
            var centro = t == TipoDeCursor.Mover ? new Vector2(16f, 30f) : new Vector2(16f, 16f);
            Cursor.SetCursor(Textura(t), centro, CursorMode.Auto);
        }

        public void Soltar()
        {
            Poner(TipoDeCursor.Normal);
            foreach (var t in texturas.Values) RtsMundo.Quitar(t);
            texturas.Clear();
        }

        public Texture2D Textura(TipoDeCursor t)
        {
            if (texturas.TryGetValue(t, out var tx) && tx != null) return tx;
            tx = new Texture2D(Lado, Lado, TextureFormat.RGBA32, false) { name = "Cursor" + t, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[Lado * Lado];
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++) px[y * Lado + x] = Pixel(t, x - 15.5f, y - 15.5f);
            Bordear(px);
            tx.SetPixels32(px);
            tx.Apply(false);
            return texturas[t] = tx;
        }

        // x, y desde el centro, con y hacia arriba.
        static Color32 Pixel(TipoDeCursor t, float x, float y)
        {
            float r = Mathf.Sqrt(x * x + y * y), ax = Mathf.Abs(x), ay = Mathf.Abs(y);
            switch (t)
            {
                case TipoDeCursor.Mover:   // flecha hacia abajo: la punta marca el destino
                    return (y < 0f && ax < 11f + y * 0.8f && y > -14f) || (y >= 0f && y < 13f && ax < 4f) ? Verde : Nada;
                case TipoDeCursor.Atacar:
                    return (r > 8f && r < 11f) || (ax < 1.6f && ay > 4f && ay < 15f) || (ay < 1.6f && ax > 4f && ax < 15f) || r < 2f ? Rojo : Nada;
                case TipoDeCursor.Cubrir:   // escudo
                    return y < 12f && y > -13f && ax < (y > -1f ? 11f : 11f + (y + 1f) * 0.9f) ? (ax < 2f && y > -7f && y < 8f ? Blanco : Oro) : Nada;
                case TipoDeCursor.Entrar:   // puerta y flecha
                    if (x > 3f && x < 14f && ay < 14f) return x < 6f || x > 11f || ay > 11f ? Blanco : Nada;
                    return (x > -15f && x < -3f && ay < 3f) || (x >= -5f && x < 5f && ay < 5f - x) ? Verde : Nada;
                case TipoDeCursor.Patrullar:   // anillo cortado con dos puntas
                    if (r > 8f && r < 12f && ay > 2.5f) return Azul;
                    // A la derecha la punta baja; a la izquierda sube.
                    float alto = x > 0f ? y : -y;
                    return alto > -6f && alto <= 2.5f && Mathf.Abs(ax - 10f) < (alto + 6f) * 0.75f ? Azul : Nada;
                case TipoDeCursor.Reunion:   // bandera
                    if (x > -7f && x < -4f && ay < 14f) return Blanco;
                    return x >= -4f && x < 12f && Mathf.Abs(y - 7f) < 7f - (x + 4f) * 0.4f ? Verde : Nada;
                case TipoDeCursor.NoSePuede:
                    return (r > 9f && r < 13f) || (r <= 9f && Mathf.Abs(x + y) < 2.6f) ? Rojo : Nada;
                default: return Nada;
            }
        }

        // Filo oscuro para que se lea sobre cualquier suelo.
        static void Bordear(Color32[] px)
        {
            var antes = (Color32[])px.Clone();
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                {
                    if (antes[y * Lado + x].a != 0) continue;
                    bool toca = (x > 0 && antes[y * Lado + x - 1].a != 0) || (x < Lado - 1 && antes[y * Lado + x + 1].a != 0)
                        || (y > 0 && antes[(y - 1) * Lado + x].a != 0) || (y < Lado - 1 && antes[(y + 1) * Lado + x].a != 0);
                    if (toca) px[y * Lado + x] = Borde;
                }
        }
    }
}
