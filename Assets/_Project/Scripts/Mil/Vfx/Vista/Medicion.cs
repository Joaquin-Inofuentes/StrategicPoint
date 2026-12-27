using System;
using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Corre una ficha con semilla fija y saca las muestras en t = 10 %, 40 % y 80 % de su duracion.
    public static class Medicion
    {
        // Las tajadas de todos los pasos, ordenadas en el tiempo (lo mismo que agenda FxMil en juego).
        public static List<(float t, PasoFx p, float fase)> Guion(FichaFx f)
        {
            var g = new List<(float, PasoFx, float)>();
            foreach (var p in f.Pasos)
            {
                int n = FamiliaFx.Tajadas(p);
                for (int k = 0; k < n; k++) g.Add((FamiliaFx.MomentoDeTajada(p, k), p, n <= 1 ? 0f : k / (float)(n - 1)));
            }
            g.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            return g;
        }

        // Medicion puramente en CPU (arnes sin Unity).
        public static InstanteFx[] EnCpu(FichaFx f, FamiliaFx receta, int variacion, LienzoCpu l)
        {
            l.Limpiar();
            l.Centro = Vector3.zero;
            var pedido = new PedidoFx(Vector3.zero, new Vector3(0f, 1f, 0f), 1f, null, null, variacion);
            foreach (var (t, p, fase) in Guion(f))
            {
                l.Ahora = t;
                receta.Pintar(l, f, p, pedido, fase);
            }
            var r = new InstanteFx[DescriptorFx.Instantes];
            for (int i = 0; i < r.Length; i++)
            {
                r[i] = new InstanteFx();
                l.Muestrear(f.Duracion * DescriptorFx.Momentos[i], r[i], true);
            }
            return r;
        }

        public static DescriptorFx DescriptorEnCpu(FichaFx f, FamiliaFx receta)
        {
            var l = new LienzoCpu();
            var corridas = new InstanteFx[DescriptorFx.Semillas][];
            for (int s = 0; s < corridas.Length; s++) corridas[s] = EnCpu(f, receta, s, l);
            return DescriptorFx.De(f.Id, f.FirmaDePasos(), corridas);
        }

        // Reglas de una ficha que no necesitan el motor. Lista vacia = pasa.
        public static List<string> Calidad(FichaFx f)
        {
            var e = new List<string>();
            int particulas = 0, luces = 0;
            if (f.Pasos.Count == 0) e.Add("sin pasos");
            if (!(f.Duracion > 0.05f && f.Duracion <= 12f)) e.Add("duracion " + f.Duracion);
            foreach (var p in f.Pasos)
            {
                foreach (var v in new[] { p.Retardo, p.Duracion, p.Velocidad, p.Abanico, p.Tamano, p.Vida, p.Gravedad, p.Arrastre, p.Radio, p.Alto, p.Giro, p.Subida })
                    if (float.IsNaN(v) || float.IsInfinity(v) || Mathf.Abs(v) > 100f) { e.Add("numero invalido en " + p.Tipo); break; }
                if (p.Cuenta < 1) e.Add(p.Tipo + " sin cuenta");
                if (!PaletaFx.Existe(p.Paleta)) e.Add("paleta desconocida: " + p.Paleta);
                if (p.Tipo <= TipoDePaso.Espiral)
                {
                    particulas += p.Cuenta;
                    if (!CapasFx.Existe(p.Capa)) e.Add("capa desconocida: " + p.Capa);
                    if (!(p.Tamano > 0f) || !(p.Vida > 0f)) e.Add(p.Tipo + " con tamano o vida nulos");
                    if (p.Capa == "Brillo" && p.Tamano > 3f) e.Add("brillo gigante");
                }
                else if (p.Tipo == TipoDePaso.Figura && p.Forma != "Anillo" && p.Forma != "Disco" && p.Forma != "Sector" && p.Forma != "Linea" && p.Forma != "Cupula") e.Add("figura desconocida: " + p.Forma);
                else if (p.Tipo == TipoDePaso.MallaQueCrece && Array.IndexOf(FormulasDeMalla.Nombres, p.Forma) < 0) e.Add("malla desconocida: " + p.Forma);
                else if (p.Tipo == TipoDePaso.Sello && !FormulasDeTextura.Existe(p.Forma)) e.Add("sello desconocido: " + p.Forma);
                else if (p.Tipo == TipoDePaso.Luz) luces++;
            }
            if (particulas > 400) e.Add("pide " + particulas + " particulas (tope 400)");
            if (luces > 1) e.Add(luces + " luces (tope 1)");
            return e;
        }
    }
}
