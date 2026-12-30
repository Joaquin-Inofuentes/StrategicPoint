using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Vfx
{
    // Escena galeria: una fila de puestos, cada uno repite un efecto con su nombre. Las capturas usan los mismos puestos.
    public sealed class VfxGaleriaDemo : MonoBehaviour
    {
        public sealed class Puesto
        {
            public string Nombre;
            public Action<Vector3> Lanzar;
        }

        public const float Paso = 7f;
        float reloj = 99f;
        public Transform[] Unidades;   // munecos para estados

        static Puesto P(string n, Action<Vector3> a) => new Puesto { Nombre = n, Lanzar = a };

        public static List<(string, List<Puesto>)> Paginas()
        {
            var impactos = new List<Puesto>();
            foreach (SuperficieVfx s in Enum.GetValues(typeof(SuperficieVfx)))
                impactos.Add(P(s.ToString(), p => Vfx.Impacto(s, p + Vector3.up * 0.8f, Vector3.up, 2f)));
            var explosiones = new List<Puesto>();
            foreach (ExplosionVfx t in Enum.GetValues(typeof(ExplosionVfx)))
                explosiones.Add(P(t.ToString(), p => Vfx.Explosion(t, p, 1f)));
            var habilidades = new List<Puesto>();
            var colores = new[] { new Color(1f, 0.6f, 0.2f), new Color(0.4f, 0.95f, 0.45f), new Color(0.4f, 0.8f, 1f), new Color(1f, 0.85f, 0.3f), new Color(0.75f, 0.45f, 1f) };
            foreach (HabilidadVfx h in Enum.GetValues(typeof(HabilidadVfx)))
                habilidades.Add(P(h.ToString(), p => Vfx.Habilidad(h, p, 2.5f, colores[(int)h % colores.Length])));
            var avisos = new List<Puesto>
            {
                P("Aviso circular", p => Vfx.AvisoCircular(p, 2.5f, 2f)),
                P("Aviso cono", p => Vfx.AvisoCono(p + Vector3.back * 2f, Vector3.forward, 4.5f, 60f, 2f)),
                P("Aviso linea", p => Vfx.AvisoLinea(p + Vector3.back * 2.5f, Vector3.forward, 5f, 1.4f, 2f)),
                P("Orden", p => Vfx.Orden(p)),
                P("Orden ataque", p => Vfx.Orden(p, true)),
                P("Rayo", p => Vfx.Rayo(p + new Vector3(-2f, 3.5f, 0f), p + new Vector3(1.5f, 0.2f, 0f))),
                P("Trazadores", p => { for (int i = 0; i < 4; i++) Vfx.Trazador(p + new Vector3(-3f, 0.6f + i * 0.4f, 0f), p + new Vector3(3f, 0.8f + i * 0.3f, 0f)); }),
                P("Numeros", p => { Vfx.Numero(p + Vector3.up, 25); Vfx.Numero(p + Vector3.up * 2f, 90, true); Vfx.Numero(p + Vector3.up * 1.5f + Vector3.right, 40, false, true); }),
            };
            return new List<(string, List<Puesto>)> { ("impactos", impactos), ("explosiones", explosiones), ("habilidades", habilidades), ("avisos", avisos) };
        }

        List<(string, List<Puesto>)> cache;

        public static Vector3 Lugar(int pagina, int i) => new Vector3((i % 4) * Paso, 0f, pagina * 40f + (i / 4) * Paso);

        void Start()
        {
            for (int i = 0; Unidades != null && i < Unidades.Length; i++)
                Vfx.Estado(Unidades[i], (EstadoVfx)(i % Enum.GetValues(typeof(EstadoVfx)).Length), 0f);
            var ambientes = (AmbienteVfx[])Enum.GetValues(typeof(AmbienteVfx));
            for (int i = 0; i < ambientes.Length; i++)
                Vfx.Ambiente(ambientes[i], Lugar(5, i) + Vector3.up * 2f, new Vector3(5f, 4f, 5f));
        }

        void Update()
        {
            reloj += Time.deltaTime;
            if (reloj < 2.5f) return;
            reloj = 0f;
            var paginas = cache ?? (cache = Paginas());   // se arma una vez: rearmarla era basura periodica
            for (int k = 0; k < paginas.Count; k++)
                for (int i = 0; i < paginas[k].Item2.Count; i++) paginas[k].Item2[i].Lanzar(Lugar(k, i));
        }
    }
}
