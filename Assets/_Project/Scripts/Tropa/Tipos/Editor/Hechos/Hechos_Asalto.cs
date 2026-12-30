using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.FusileroDeSalto)]
    public sealed class HechoBayoneta : HechoDeArena
    {
        const float Ciclo = 5f, Camina = 3f;
        Soldier companero, tirador;
        float quieto, caminando, cubierto, medido, antes = -1f;
        public override string Texto => "Con un companero que avanza a tramos: lo cubre (dispersion enemiga >1,5) y gana 10 m solo cuando el otro esta quieto";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            companero = a.Aliado(3f, 0f, 400); tirador = a.Enemigo(0f, 30f, 900);
            a.Disparale(tirador, companero, 3, 1f);
        }
        public override void Paso(Arena a, float dt)
        {
            float t = a.T % Ciclo;
            bool corre = t < Camina;
            if (corre && companero.Health.IsAlive) companero.transform.position += Vector3.forward * 2.2f * dt;
            float d = a.DistanciaDelSujeto(tirador.transform.position);
            if (antes >= 0f)
            {
                if (corre && t > 0.35f) caminando += antes - d; else if (!corre) quieto += antes - d;
            }
            antes = d;
            if (corre && t > 1.2f)
            {
                medido += dt;
                if (ObrasDeTropa.FactorDeDispersion(tirador) > 1.5f) cubierto += dt;
            }
        }
        public override bool Cumplido(Arena a) => quieto >= 10f && caminando < 1.5f && medido > 2f && cubierto >= 0.7f * medido && a.DanoDelSujeto() > 0;
        public override string Detalle(Arena a) => $"ganaQuieto={quieto:0.0} ganaMientrasCorre={caminando:0.0} cubierto={cubierto:0.0}/{medido:0.0}s dano={a.DanoDelSujeto()}";
    }

    [HechoDe(ClaseDeTropa.GranaderoDeMano)]
    public sealed class HechoCascote : HechoDeArena
    {
        Soldier e1, e2;
        GameObject muro;
        Obra granada;
        int lanzadas, d1, d2;
        float lanzadaEn = -1f, suelo = -1f, estallo = -1f, desde = 99f;
        public override string Texto => "Desde 16 m o menos, una sola granada de mano cocinada saca 60+ a dos enemigos tras un muro y estalla apenas toca el suelo";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-0.8f, 15f, 900); e2 = a.Enemigo(0.8f, 15.6f, 900);
            muro = a.Muro(0f, 12f, 7f, 2.2f, 0.4f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (estallo >= 0f) return;
            var o = ObrasDeTropa.Buscar("granada_mano", a.Sujeto.Id);
            if (o != null)
            {
                if (o != granada) { granada = o; lanzadas++; lanzadaEn = a.T; desde = a.DistanciaDelSujeto(o.Pos + (e1.transform.position - o.Pos)); }
                if (suelo < 0f && o.Pos.y - a.Origen.y <= 0.15f) suelo = a.T;
            }
            else if (granada != null) { estallo = a.T; d1 = a.DanoA(e1); d2 = a.DanoA(e2); }
        }
        public override bool Cumplido(Arena a) => estallo >= 0f && lanzadas == 1 && suelo >= 0f && estallo - suelo < 0.3f && d1 >= 60 && d2 >= 60 && desde <= 16f && muro != null;
        public override string Detalle(Arena a) => $"lanzadas={lanzadas} lanzada={lanzadaEn:0.0}s suelo={suelo:0.00}s estallo={estallo:0.00}s dano={d1}/{d2} desde={desde:0.0}m";
    }

    [HechoDe(ClaseDeTropa.Brechero)]
    public sealed class HechoAriete : HechoDeArena
    {
        Soldier encerrado;
        float fondo, logrado = -1f;
        public override string Texto => "Enemigo encerrado entre muros: rompe el del frente, entra por el hueco y queda a menos de 3 m danandolo en menos de 10 s";
        public override float Segundos => 11f;
        public override void Montar(Arena a)
        {
            encerrado = a.Enemigo(0f, 11f, 900);
            for (int i = -1; i <= 1; i++)
            {
                var m = a.Muro(i * 1.45f, 8f, 1.43f, 2f, 0.35f);
                ObrasDeTropa.Crear("muro_rompible", null, m.transform.position, 0.75f, 999f, m);
            }
            a.Muro(-2.4f, 10.3f, 0.35f, 2f, 4.9f); a.Muro(2.4f, 10.3f, 0.35f, 2f, 4.9f); a.Muro(0f, 12.7f, 5.1f, 2f, 0.35f);
            fondo = a.Origen.z + 8.2f;
        }
        public override void Paso(Arena a, float dt)
        {
            if (logrado < 0f && ObrasDeTropa.Contar("muro_rompible") < 3 && a.Sujeto.transform.position.z > fondo
                && a.DistanciaDelSujeto(encerrado.transform.position) < 3f && a.DanoA(encerrado) > 0) logrado = a.T;
        }
        public override bool Cumplido(Arena a) => logrado >= 0f && logrado < 10f;
        public override string Detalle(Arena a) => $"paredes={ObrasDeTropa.Contar("muro_rompible")}/3 dentro={a.Sujeto.transform.position.z > fondo} dist={a.DistanciaDelSujeto(encerrado.transform.position):0.0} dano={a.DanoA(encerrado)} en={logrado:0.0}s";
    }

    [HechoDe(ClaseDeTropa.TiradorDesignado)]
    public sealed class HechoHorquilla : HechoDeArena
    {
        Soldier sano1, sano2, herido1, herido2;
        public override string Texto => "Entre dos heridos y dos sanos (mas lejos), derriba a los dos heridos de un tiro cada uno y no toca a los sanos";
        public override void Montar(Arena a)
        {
            sano1 = a.Enemigo(-6f, 39f, 900); sano2 = a.Enemigo(6f, 40f, 900);
            herido1 = a.Enemigo(-2f, 31f, 200); herido2 = a.Enemigo(2.5f, 32f, 200);
            herido1.Health.TakeDamage(140, -1); herido2.Health.TakeDamage(140, -1);   // recien heridos: aun no se regeneran
        }
        public override bool Cumplido(Arena a) => !herido1.Health.IsAlive && !herido2.Health.IsAlive && a.BajasDelSujeto() == 2
            && a.Conducta.Arma.Proyectiles == 2 && a.DanoA(sano1) + a.DanoA(sano2) == 0;
        public override string Detalle(Arena a) => $"heridos={herido1.Health.Current}/{herido2.Health.Current} sanos={a.DanoA(sano1) + a.DanoA(sano2)} tiros={a.Conducta.Arma.Proyectiles} bajas={a.BajasDelSujeto()}";
    }

    [HechoDe(ClaseDeTropa.AmetralladorLigero)]
    public sealed class HechoCadena : HechoDeArena
    {
        Soldier a1, a2, a3;
        Vector3 inicio, antes, marca;
        float quieto, quietoMaximo, rapido, ventana, t, avance;
        bool empezo;
        public override string Texto => "Avanza 8 m sin correr ni detenerse (mas de 0,5 s) hacia tres enemigos en abanico y les pega a los tres";
        public override float Segundos => 13f;
        public override void Montar(Arena a) { a1 = a.Enemigo(-8f, 18f, 900); a2 = a.Enemigo(0f, 20f, 900); a3 = a.Enemigo(8f, 18f, 900); }
        public override void Paso(Arena a, float dt)
        {
            var p = a.Sujeto.transform.position;
            if (!empezo) { empezo = true; inicio = antes = marca = p; return; }
            var d = p - antes; d.y = 0f; antes = p; t += dt;
            if (t < 0.3f) { marca = p; return; }
            if (avance < 8f)
            {
                quieto = d.magnitude < 0.3f * dt ? quieto + dt : 0f;
                quietoMaximo = Mathf.Max(quietoMaximo, quieto);
                ventana += dt;
                if (ventana >= 0.5f) { var v = p - marca; v.y = 0f; rapido = Mathf.Max(rapido, v.magnitude / ventana); ventana = 0f; marca = p; }
                avance = p.z - inicio.z;
            }
        }
        public override bool Cumplido(Arena a) => avance >= 8f && rapido <= 1.5f && quietoMaximo <= 0.5f && a.DanoA(a1) >= 14 && a.DanoA(a2) >= 14 && a.DanoA(a3) >= 14;
        public override string Detalle(Arena a) => $"avance={avance:0.0} maxVel={rapido:0.00} maxQuieto={quietoMaximo:0.00}s dano={a.DanoA(a1)}/{a.DanoA(a2)}/{a.DanoA(a3)}";
    }

    [HechoDe(ClaseDeTropa.LanzacohetesMultiple)]
    public sealed class HechoGranizo : HechoDeArena
    {
        const float CaraDelMuro = -1.8f;
        readonly Soldier[] fila = new Soldier[4];
        float detras = -1f;
        public override string Texto => "Con un muro a la espalda y cuatro enemigos en fila: se corre, y una sola andanada de 4 cohetes los dana a los cuatro";
        public override float Segundos => 15f;
        public override void Montar(Arena a)
        {
            a.Muro(0f, -2f, 14f, 2.5f, 0.4f);
            for (int i = 0; i < 4; i++) fila[i] = a.Enemigo(4f, 18f + i * 2f, 900);
        }
        public override void Paso(Arena a, float dt)
        {
            if (detras < 0f && a.Conducta.Arma.Proyectiles > 0) detras = a.Sujeto.transform.position.z - (a.Origen.z + CaraDelMuro);
        }
        public override bool Cumplido(Arena a)
        {
            foreach (var e in fila) if (a.DanoA(e) < 40) return false;
            return a.Obras("andanada") == 1 && a.Conducta.Arma.Proyectiles == 4 && detras >= 4f;
        }
        public override string Detalle(Arena a) => $"dano={a.DanoA(fila[0])}/{a.DanoA(fila[1])}/{a.DanoA(fila[2])}/{a.DanoA(fila[3])} cohetes={a.Conducta.Arma.Proyectiles} espacio={detras:0.0}m";
    }
}
