using System;
using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Algo de la plaga que se puede romper a tiros (huevo, quiste, vejiga, lengua...): es un Infectado quieto, asi balas y bots lo ven.
    public sealed class ObjetoPlaga : Infectado
    {
        static readonly List<ObjetoPlaga> objetos = new List<ObjetoPlaga>();
        static int creados = 5000;
        static int vidaPorArmar; static float radioPorArmar; static Mesh mallaPorArmar; static Material matPorArmar;

        public static IReadOnlyList<ObjetoPlaga> Activos => objetos;
        int vida;
        public float Segundos = 10f, Reloj_;
        public int Autor;
        public Action<ObjetoPlaga, IReadOnlyList<SupervivienteZombi>> AlPasarObjeto;
        public Action<ObjetoPlaga, bool> AlTerminar;   // true = lo rompieron
        public Vector3 Velocidad_;
        public float Gravedad_;
        public int Rebotes;

        public override int VidaInicial => vida;
        public Transform Modelo_ => modelo;   // para que cada ataque le cuelgue sus piezas

        public static ObjetoPlaga Crear(Vector3 pos, int vida, float radio, Mesh malla, Color color, float segundos, int autor)
        {
            vidaPorArmar = vida; radioPorArmar = radio; mallaPorArmar = malla;
            matPorArmar = KitDeEnemigo.Material("plaga_luz_" + ColorUtility.ToHtmlStringRGB(color), color * 0.55f, 0.7f, 0f, color * 1.4f);
            var o = Infectado.Crear<ObjetoPlaga>(null, creados++, "ObjetoPlaga");
            var c = o.GetComponent<CapsuleCollider>(); c.radius = radio; c.height = radio * 2f; c.center = new Vector3(0f, radio, 0f);
            o.Segundos = segundos; o.Autor = autor; o.Aparecer(pos);
            objetos.Add(o);
            return o;
        }

        protected override void ArmarModelo(int indice)
        {
            vida = vidaPorArmar;
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            KitDeEnemigo.Pieza(modelo, "p", mallaPorArmar, matPorArmar, new Vector3(0f, radioPorArmar, 0f));
        }

        public override float AlturaDeBlanco => GetComponent<CapsuleCollider>().radius;
        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos) { }
        public override void Empujar(Vector3 desde) { }
        protected override void Update() { }

        public static void PasoTodos(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            for (int i = objetos.Count - 1; i >= 0; i--)
            {
                if (i >= objetos.Count) continue;
                var o = objetos[i];
                if (o == null) { objetos.RemoveAt(i); continue; }
                o.Reloj_ += dt;
                if (o.Gravedad_ != 0f || o.Velocidad_ != Vector3.zero)
                {
                    o.Velocidad_.y -= o.Gravedad_ * dt;
                    var p = o.transform.position + o.Velocidad_ * dt;
                    if (p.y <= CampoDeEfectos.Piso && o.Velocidad_.y < 0f)
                    {
                        p.y = CampoDeEfectos.Piso;
                        if (o.Rebotes > 0) { o.Rebotes--; o.Velocidad_ = new Vector3(o.Velocidad_.x * 0.6f, -o.Velocidad_.y * 0.5f, o.Velocidad_.z * 0.6f); }
                        else o.Velocidad_ = Vector3.zero;
                    }
                    o.transform.position = p;
                }
                if (o.Salud.IsAlive) o.AlPasarObjeto?.Invoke(o, objetivos);
                bool roto = !o.Salud.IsAlive;
                if (!roto && o.Reloj_ < o.Segundos) continue;
                objetos.RemoveAt(i);
                o.AlTerminar?.Invoke(o, roto);
                o.Retirar();
                CampoDeEfectos.Destruir(o.gameObject);
            }
        }

        public void Terminar() => Segundos = 0f;

        public static void LimpiarTodos()
        {
            foreach (var o in objetos) if (o != null) { o.Retirar(); CampoDeEfectos.Destruir(o.gameObject); }
            objetos.Clear();
            creados = 5000;
        }
    }
}
