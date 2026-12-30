using System;
using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    public enum TipoDePeligro { Proyectil, Marca, Charco, Fuego, Mina, Telarana }

    public sealed class Peligro
    {
        public TipoDePeligro Tipo;
        public Vector3 Pos, Vel;
        public float Radio, Vida, Demora, Reloj, Tic;
        public int Dano, Autor;
        public bool SoloALaVista;
        public float Empuje;   // metros que aparta al que alcanza (onda)
        public GameObject Dibujo;
        public Color Color;
        public int Id;          // para que un cliente en red reconozca el mismo peligro entre fotos
        internal long Clave;    // de que pila de dibujos salio (tipo, radio y color)
        internal bool Guardado; // ya volvio a la reserva: un segundo retiro (el tope lo saco mientras se lo procesaba) no lo guarda dos veces
    }

    // Lo que queda suelto en la arena (proyectiles, marcas, charcos, minas, telas) y lo comun a todo el bestiario. Lo avanza la autoridad con
    // Paso(dt): no depende de que el enemigo que lo creo siga vivo.
    public static class CampoDePeligros
    {
        public static readonly List<Peligro> Activos = new List<Peligro>();
        public static Action<Vector3, int> AlPedirCrias;   // lo resuelve quien aloja la partida (la horda o la sala de prueba)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Limpiar()
        {
            foreach (var p in Activos) Borrar(p);
            Activos.Clear(); AlPedirCrias = null; creados = 0;
        }

        public const int Tope = 32;        // peligros sueltos a la vez: el mas viejo se va
        public const float Aviso = 0.8f;   // ni los charcos ni el fuego lastiman antes (R10)

        // Los dibujos se guardan apagados y se reusan (R5). La clave es un numero (tipo, radio en centimetros y color): armar el nombre
        // como texto en cada peligro, y leerlo del objeto al guardarlo, pedia memoria en cada ataque.
        static readonly Dictionary<long, Stack<GameObject>> dibujos = new Dictionary<long, Stack<GameObject>>();
        // Las fichas tambien: nadie las guarda despues de crearlas (solo se les ajusta Empuje o SoloALaVista en el acto).
        static readonly Stack<Peligro> fichas = new Stack<Peligro>();

        static Transform reserva;

        static long ClaveDe(TipoDePeligro tipo, float radio, Color color)
        {
            Color32 c = color;
            return ((long)tipo << 48) | ((long)(Mathf.RoundToInt(radio * 100f) & 0xFFFFFF) << 24) | ((long)c.r << 16) | ((long)c.g << 8) | c.b;
        }

        static void Borrar(Peligro p)
        {
            if (p.Guardado) return;
            p.Guardado = true;
            var go = p.Dibujo;
            p.Dibujo = null;
            fichas.Push(p);
            if (go == null) return;
            go.SetActive(false);
            if (reserva == null) reserva = new GameObject("ReservaDePeligros").transform;
            go.transform.SetParent(reserva, false);   // fuera de la raiz de la escena: en la raiz solo lo que esta a la vista
            if (!dibujos.TryGetValue(p.Clave, out var pila)) dibujos[p.Clave] = pila = new Stack<GameObject>();
            pila.Push(go);
        }

        static GameObject Reusar(long clave)
        {
            if (dibujos.TryGetValue(clave, out var pila))
                while (pila.Count > 0) { var g = pila.Pop(); if (g != null) { g.transform.SetParent(null, false); g.SetActive(true); return g; } }
            return null;
        }

        static int creados;

        public static Peligro Crear(TipoDePeligro tipo, Vector3 pos, float radio, float vida, int dano, int autor, Color color, float demora = 0f, Vector3 vel = default)
        {
            var p = fichas.Count > 0 ? fichas.Pop() : new Peligro();   // antes de retirar al mas viejo: ese puede estar a medio procesar en Paso
            if (Activos.Count >= Tope) { var viejo = Activos[0]; Activos.RemoveAt(0); Borrar(viejo); }
            p.Guardado = false;
            p.Tipo = tipo; p.Pos = pos; p.Radio = radio; p.Vida = vida; p.Dano = dano; p.Autor = autor; p.Demora = demora; p.Vel = vel; p.Color = color; p.Id = ++creados;
            p.Reloj = p.Tic = p.Empuje = 0f; p.SoloALaVista = false;
            p.Clave = ClaveDe(tipo, radio, color);
            if (tipo == TipoDePeligro.Marca && dano > 0) p.Demora += InfectadoDeBestiario.MargenDeRed();   // con jugadores remotos se avisa antes
            var go = p.Dibujo = Reusar(p.Clave);
            if (go != null) { go.transform.position = pos; Activos.Add(p); return p; }
            go = p.Dibujo = new GameObject($"Peligro_{tipo}_{radio:0.00}_{ColorUtility.ToHtmlStringRGB(color)}");
            go.transform.position = pos;
            var mat = KitDeEnemigo.Material("peligro_" + ColorUtility.ToHtmlStringRGB(color), color * 0.7f, 0.6f, 0f, color * 1.6f);
            switch (tipo)
            {
                case TipoDePeligro.Proyectil: KitDeEnemigo.Pieza(go.transform, "Bala", MallaProcedural.Capsula(0.16f, 0.34f, 8, 2), mat, Vector3.zero); break;
                case TipoDePeligro.Mina: KitDeEnemigo.Pieza(go.transform, "Mina", MallaProcedural.Cupula(0.22f, 8, 3), mat, Vector3.zero); break;
                default:
                    KitDeEnemigo.Pieza(go.transform, "Borde", MallaProcedural.Anillo(radio, 0.12f, 24), mat, new Vector3(0f, 0.07f, 0f));
                    if (tipo == TipoDePeligro.Charco || tipo == TipoDePeligro.Fuego)
                        for (int i = 0; i < 7; i++)
                        {
                            float a = i * 2.4f, r = radio * 0.75f * Mathf.Sqrt((i + 0.5f) / 7f);
                            KitDeEnemigo.Pieza(go.transform, "Mancha", tipo == TipoDePeligro.Fuego ? MallaProcedural.TroncoDeCono(0.14f, 0.005f, 0.45f, 5) : MallaProcedural.Cilindro(0.32f, 0.04f, 8), mat,
                                new Vector3(Mathf.Cos(a) * r, tipo == TipoDePeligro.Fuego ? 0.22f : 0.03f, Mathf.Sin(a) * r));
                        }
                    if (tipo == TipoDePeligro.Telarana)
                        for (int i = 0; i < 4; i++) KitDeEnemigo.Pieza(go.transform, "Hilo", MallaProcedural.Caja(new Vector3(radio * 2f, 0.02f, 0.03f)), mat, new Vector3(0f, 0.05f, 0f), new Vector3(0f, i * 45f, 0f));
                    break;
            }
            Activos.Add(p);
            return p;
        }

        static readonly List<Peligro> anteriores = new List<Peligro>();

        // Cliente en red: deja en Activos exactamente los de la autoridad, en su orden. Aca solo se ven: el dano lo decide ella (Paso no corre).
        public static void Replicar(IReadOnlyList<(int id, TipoDePeligro tipo, Vector3 pos, float radio, Color color)> fotos)
        {
            anteriores.Clear(); anteriores.AddRange(Activos); Activos.Clear();
            foreach (var f in fotos)
            {
                int i = anteriores.FindIndex(x => x.Id == f.id);
                Peligro p;
                if (i >= 0) { p = anteriores[i]; anteriores.RemoveAt(i); Activos.Add(p); }
                else { p = Crear(f.tipo, f.pos, f.radio, float.MaxValue, 0, -1, f.color); p.Id = f.id; }
                p.Pos = f.pos;
                if (p.Dibujo != null) p.Dibujo.transform.position = f.pos;
            }
            foreach (var p in anteriores) Borrar(p);
        }

        public static float Plana(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        static void Danar(Vector3 centro, float radio, int dano, int autor, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            for (int i = 0; i < objetivos.Count; i++)
                if (objetivos[i].EnPie && Plana(centro, objetivos[i].transform.position) <= radio) objetivos[i].Salud.TakeDamage(dano, autor);
        }

        public static void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                var v = vivos[i];
                v.Aceleron = Mathf.Max(0f, v.Aceleron - dt); v.Resguardo = Mathf.Max(0f, v.Resguardo - dt); v.Velado = Mathf.Max(0f, v.Velado - dt);
            }
            for (int i = Activos.Count - 1; i >= 0; i--)
            {
                if (i >= Activos.Count) continue;
                var p = Activos[i];
                p.Reloj += dt;
                bool fuera = p.Reloj >= p.Vida;
                switch (p.Tipo)
                {
                    case TipoDePeligro.Proyectil:
                        var sig = p.Pos + p.Vel * dt;
                        if (!Vision.Libre(p.Pos, sig)) { fuera = true; break; }
                        p.Pos = sig;
                        if (p.Dibujo != null) p.Dibujo.transform.position = sig;
                        for (int j = 0; j < objetivos.Count; j++)
                            if (objetivos[j].EnPie && Vector3.Distance(sig, objetivos[j].transform.position) <= p.Radio) { objetivos[j].Salud.TakeDamage(p.Dano, p.Autor); fuera = true; break; }
                        break;
                    case TipoDePeligro.Marca:
                        if (p.Reloj < p.Demora) break;
                        if (!p.SoloALaVista) Danar(p.Pos, p.Radio, p.Dano, p.Autor, objetivos);
                        else
                            for (int j = 0; j < objetivos.Count; j++)
                                if (objetivos[j].EnPie && Plana(p.Pos, objetivos[j].transform.position) <= p.Radio && SP.Zombis.Vision.Libre(p.Pos + Vector3.up, objetivos[j].transform.position)) objetivos[j].Salud.TakeDamage(p.Dano, p.Autor);
                        if (p.Empuje > 0f)
                            for (int j = 0; j < objetivos.Count; j++)
                            {
                                Vector3 d = objetivos[j].transform.position - p.Pos; d.y = 0f;
                                if (objetivos[j].EnPie && d.magnitude <= p.Radio && d.magnitude > 0.1f) objetivos[j].Arrastrar(d.normalized * p.Empuje);
                            }
                        fuera = true;
                        break;
                    case TipoDePeligro.Charco:
                    case TipoDePeligro.Fuego:
                        if (p.Reloj < Aviso) break;
                        p.Tic += dt;
                        if (p.Tic < 0.5f) break;
                        p.Tic = 0f;
                        Danar(p.Pos, p.Radio, p.Dano, p.Autor, objetivos);
                        if (p.Tipo == TipoDePeligro.Fuego)   // el fuego tambien quema a la horda
                            for (int j = vivos.Count - 1; j >= 0; j--)
                                if (vivos[j].Salud.IsAlive && Plana(p.Pos, vivos[j].transform.position) <= p.Radio) vivos[j].Salud.TakeDamage(p.Dano * 2, p.Autor);
                        break;
                    case TipoDePeligro.Mina:
                        if (p.Reloj < p.Demora) break;
                        for (int j = 0; j < objetivos.Count; j++)
                            if (objetivos[j].EnPie && Plana(p.Pos, objetivos[j].transform.position) <= p.Radio) { Danar(p.Pos, p.Radio + 1f, p.Dano, p.Autor, objetivos); fuera = true; break; }
                        break;
                    case TipoDePeligro.Telarana:
                        for (int j = 0; j < objetivos.Count; j++)
                        {
                            Vector3 d = p.Pos - objetivos[j].transform.position; d.y = 0f;
                            if (objetivos[j].EnPie && d.magnitude <= p.Radio && d.magnitude > 0.2f) objetivos[j].Arrastrar(d.normalized * (2.6f * dt));
                        }
                        break;
                }
                if (!fuera) continue;
                Activos.Remove(p);
                Borrar(p);
            }
        }
    }
}
