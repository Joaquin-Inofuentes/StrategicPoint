using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.AmetralladorPesado)]
    public sealed class HechoYunque : HechoDeArena
    {
        public override string Texto => "Con tres enemigos a 24 m monta el tripode sin moverse despues y les multiplica la dispersion";
        public override void Montar(Arena a) { a.Enemigo(-3f, 24f, 900); a.Enemigo(0f, 24f, 900); a.Enemigo(3f, 24f, 900); }
        Vector3 puesto; bool montado; float corrido;
        public override void Paso(Arena a, float dt)
        {
            if (a.Obras("tripode") == 0) return;
            if (!montado) { montado = true; puesto = a.Sujeto.transform.position; }
            corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
        }
        public override bool Cumplido(Arena a)
        {
            int suprimidos = 0;
            foreach (var e in a.Enemigos) if (ObrasDeTropa.FactorDeDispersion(e) > 1.5f) suprimidos++;
            return montado && corrido < 0.6f && suprimidos >= 2 && a.DanoDelSujeto() > 40;
        }
        public override string Detalle(Arena a) => $"tripode={a.Obras("tripode")} corrido={corrido:0.0} dano={a.DanoDelSujeto()}";
    }

    [HechoDe(ClaseDeTropa.Morterista)]
    public sealed class HechoParabola : HechoDeArena
    {
        Soldier pegado, lejano;
        float alturaMaxima;
        Vector3 caida;
        public override string Texto => "Se aparta del enemigo pegado sin tirarle cerca y bombardea en arco (>3 m de alto) al grupo de 26 m";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            pegado = a.Enemigo(0f, 5f, 900); lejano = a.Enemigo(0f, 28f, 900); a.Enemigo(1.5f, 29f, 900);
            a.Muro(0f, 14f, 8f, 2.6f, 0.5f);   // el tiro tenso no pasa
        }
        public override void Paso(Arena a, float dt)
        {
            var activos = Projectile.ActiveInstances;
            for (int i = 0; i < activos.Count; i++)
                if (activos[i] != null && activos[i].gameObject.activeInHierarchy && activos[i].Gravity > 0f) { alturaMaxima = Mathf.Max(alturaMaxima, activos[i].transform.position.y - a.Origen.y); caida = activos[i].transform.position - a.Origen; }
        }
        public override bool Cumplido(Arena a) => a.DanoA(lejano) >= 45 && alturaMaxima > 3f && a.DistanciaDelSujeto(pegado.transform.position) >= 8f && a.Obras("salva_mortero") > 0;
        public override string Detalle(Arena a) => $"danoLejos={a.DanoA(lejano)} arco={alturaMaxima:0.0} separado={a.DistanciaDelSujeto(pegado.transform.position):0.0} ultimaBala={caida}";
    }

    [HechoDe(ClaseDeTropa.Antitanque)]
    public sealed class HechoPuas : HechoDeArena
    {
        Soldier blindado; Vector3 tiro; bool tiro_;
        public override string Texto => "Ignora a los blandos cercanos, le saca 120+ al blindado y se corre 4 m despues del tiro";
        public override void Montar(Arena a)
        {
            a.Enemigo(-6f, 14f, 100); a.Enemigo(7f, 16f, 100); blindado = a.Enemigo(0f, 26f, 900);
        }
        public override void Paso(Arena a, float dt) { if (!tiro_ && a.Obras("estela_cohete") > 0) { tiro_ = true; tiro = a.Sujeto.transform.position; } }
        public override bool Cumplido(Arena a) => tiro_ && a.DanoA(blindado) >= 120 && a.DistanciaDelSujeto(tiro) >= 4f;
        public override string Detalle(Arena a) => $"danoBlindado={a.DanoA(blindado)} corrido={(tiro_ ? a.DistanciaDelSujeto(tiro) : 0f):0.0}";
    }

    [HechoDe(ClaseDeTropa.GranaderoRotativo)]
    public sealed class HechoRepique : HechoDeArena
    {
        Soldier a1, a2;
        public override string Texto => "Le pega a dos enemigos tapados por un muro a 17 m descargando de a tres";
        public override float Segundos => 24f;
        public override void Montar(Arena a) { a1 = a.Enemigo(-1f, 17f, 900); a2 = a.Enemigo(1f, 17.5f, 900); a.Muro(0f, 14.5f, 7f, 2.2f, 0.4f); }
        public override bool Cumplido(Arena a) => a.DanoA(a1) >= 30 && a.DanoA(a2) >= 30 && a.Obras("rafaga40") > 0 && a.Conducta.Arma.Proyectiles >= 3 * a.Conducta.Arma.Disparos && a.Conducta.Arma.Disparos > 0;
        public override string Detalle(Arena a) => $"dano={a.DanoA(a1)}/{a.DanoA(a2)} proyectiles={a.Conducta.Arma.Proyectiles}/{a.Conducta.Arma.Disparos}";
    }

    [HechoDe(ClaseDeTropa.ObservadorDeArtilleria)]
    public sealed class HechoTrueno : HechoDeArena
    {
        Soldier e1, e2; int anunciados;
        public override string Texto => "Sin disparar ni acercarse a menos de 20 m, anuncia tres impactos y con ellos le saca 60+ a un grupo tapado a 36 m";
        public override void Paso(Arena a, float dt) { if (a.DanoA(e1) + a.DanoA(e2) == 0) anunciados = Mathf.Max(anunciados, a.Obras("salva_artilleria")); }
        public override float Segundos => 16f;
        public override void Montar(Arena a) { e1 = a.Enemigo(0f, 36f, 900); e2 = a.Enemigo(1.5f, 37f, 900); a.Muro(0f, 30f, 10f, 3f, 0.5f); }
        public override bool Cumplido(Arena a) => anunciados == 3 && a.DanoA(e1) + a.DanoA(e2) >= 60 && a.Conducta.Arma.Disparos == 0 && a.DistanciaDelSujeto(e1.transform.position) >= 20f;
        public override string Detalle(Arena a) => $"anunciados={anunciados} dano={a.DanoA(e1) + a.DanoA(e2)} disparos={a.Conducta.Arma.Disparos}";
    }
}
