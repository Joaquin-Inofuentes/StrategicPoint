using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.Minador)]
    public sealed class HechoSiembra : HechoDeArena
    {
        Soldier e1, e2;
        public override string Texto => "Dos enemigos avanzan por carriles distintos: cada uno pisa una mina propia (80+) sin que el sujeto dispare";
        public override float Segundos => 22f;
        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-2.5f, 22f, 300); e2 = a.Enemigo(2.5f, 26f, 300);
            a.Caminar(e1, -2.5f, -6f, 1.5f); a.Caminar(e2, 2.5f, -6f, 1.5f);
        }
        public override bool Cumplido(Arena a) => a.Obras("mina_estallada") >= 2 && a.DanoA(e1) >= 80 && a.DanoA(e2) >= 80 && a.Conducta.Arma.Disparos == 0;
        public override string Detalle(Arena a) => $"sembradas={a.Obras("mina_siembra")} estalladas={a.Obras("mina_estallada")} dano={a.DanoA(e1)}/{a.DanoA(e2)} disparos={a.Conducta.Arma.Disparos}";
    }

    [HechoDe(ClaseDeTropa.Desminador)]
    public sealed class HechoEscoba : HechoDeArena
    {
        Soldier aliado;
        readonly Obra[] minas = new Obra[3];
        int explotadas;
        Vector3 meta;

        public override string Texto => "Un companero cruza un pasillo con tres minas enemigas: el sujeto las retira y el companero llega intacto";
        public override float Segundos => 22f;

        public override void Montar(Arena a)
        {
            aliado = a.Aliado(0f, -3f);
            meta = a.P(0f, 17f);
            a.Caminar(aliado, 0f, 17f, 1.3f);
            for (int i = 0; i < 3; i++)
            {
                var p = a.P(i == 0 ? 0f : i == 1 ? 0.6f : -0.6f, 6f + i * 4f);
                p.y = a.Origen.y;
                var g = Obraje.Grupo("Mina_Enemiga", p);
                Obraje.Pieza(g, Vector3.up * 0.04f, new Vector3(0.34f, 0.08f, 0.34f), Tinta.GrisOscuro);
                Obraje.Pieza(g, Vector3.up * 0.1f, new Vector3(0.1f, 0.05f, 0.1f), Tinta.Rojo);
                var o = ObrasDeTropa.Crear("mina_enemiga", null, p, 1.5f, 120f, g);
                o.Bando = TeamId.Enemy;
                o.AlAvanzar = (obra, dt) =>
                {
                    var todos = ActorRegistry.All;
                    for (int k = 0; k < todos.Count; k++)
                    {
                        var s = todos[k];
                        if (!ConductaDeTipo.Vivo_(s) || Obraje.Lejania(s.transform.position, obra.Pos) > obra.Radio) continue;
                        explotadas++;
                        s.Health.TakeDamage(80, -1);
                        ObrasDeTropa.Retirar(obra);
                        return;
                    }
                };
                minas[i] = o;
            }
        }

        public override bool Cumplido(Arena a) =>
            a.Obras("mina_desactivada") >= 3 && explotadas == 0 && a.DanoA(aliado) == 0 && Obraje.Lejania(aliado.transform.position, meta) < 0.5f && a.Sujeto.Health.IsAlive;

        public override string Detalle(Arena a) =>
            $"desactivadas={a.Obras("mina_desactivada")} explotadas={explotadas} danoAliado={a.DanoA(aliado)} falta={Obraje.Lejania(aliado.transform.position, meta):0.0}";
    }

    [HechoDe(ClaseDeTropa.Demoledor)]
    public sealed class HechoMecha : HechoDeArena
    {
        Soldier e1, e2;
        Obra muro;
        float separacion = -1f;

        public override string Texto => "Vuela con una sola carga el muro y a los dos enemigos que tapa, detonando desde 8 m o mas";
        public override float Segundos => 18f;

        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-1f, 17.4f, 300); e2 = a.Enemigo(1f, 17.6f, 300);
            var go = a.Muro(0f, 16f, 6f, 2.2f, 0.5f);
            muro = ObrasDeTropa.Crear("muro_rompible", null, a.Origen + new Vector3(0f, 0f, 16f), 0.35f, 999f, go);
        }

        public override void Paso(Arena a, float dt)
        {
            if (separacion < 0f && a.Obras("explosion_mecha") > 0) separacion = a.DistanciaDelSujeto(muro.Pos);
        }

        public override bool Cumplido(Arena a) => a.Obras("explosion_mecha") == 1 && muro.Terminada && a.DanoA(e1) >= 80 && a.DanoA(e2) >= 80 && separacion >= 8f;
        public override string Detalle(Arena a) => $"explosiones={a.Obras("explosion_mecha")} muroRoto={muro.Terminada} dano={a.DanoA(e1)}/{a.DanoA(e2)} separacion={separacion:0.0}";
    }

    [HechoDe(ClaseDeTropa.Fortificador)]
    public sealed class HechoMurallaDeSacos : HechoDeArena
    {
        Soldier aliado, tirador;
        ArmaDeTropa fusil;
        Vector3 sitio;
        float desde = -1f, corrido;
        int dano0, tiros0;

        public override string Texto => "Un tirador a 25 m castiga a un companero quieto: el sujeto levanta un parapeto, se va a mas de 8 m y el companero no pierde mas vida";
        public override float Segundos => 20f;

        public override void Montar(Arena a)
        {
            aliado = a.Aliado(5f, 4f, 300); tirador = a.Enemigo(5f, 29f, 900);
            sitio = aliado.transform.position;
            var espec = EspecDeArma.Fusil; espec.Dispersion = 0f; espec.Cadencia = 1.1f;
            fusil = ArmaDeTropa.Para(tirador, espec);
        }

        public override void Paso(Arena a, float dt)
        {
            fusil.Tick(dt);
            var centro = aliado.transform.position + Vector3.up * 0.2f;
            var boca = tirador.transform.position + Vector3.up * 0.5f + Obraje.Plano(centro - tirador.transform.position).normalized * 0.65f;
            if (aliado.Health.IsAlive) fusil.TryFire(boca, fusil.Apuntar(boca, centro));
            corrido = Mathf.Max(corrido, Obraje.Lejania(aliado.transform.position, sitio));
            bool lejos = a.Obras("parapeto_muralla") > 0 && a.DistanciaDelSujeto(aliado.transform.position) > 8f;
            if (!lejos) desde = -1f;
            else if (desde < 0f) { desde = a.T; dano0 = a.DanoA(aliado); tiros0 = fusil.Disparos; }
        }

        public override bool Cumplido(Arena a) =>
            desde >= 0f && a.T - desde >= 4f && fusil.Disparos - tiros0 >= 3 && dano0 > 0 && a.DanoA(aliado) == dano0 && corrido < 0.3f && aliado.Health.IsAlive;

        public override string Detalle(Arena a) =>
            $"parapetos={a.Obras("parapeto_muralla")} danoAliado={a.DanoA(aliado)} antes={dano0} tiros={fusil.Disparos - tiros0} lejos={(desde >= 0f ? a.T - desde : 0f):0.0}s dist={a.DistanciaDelSujeto(aliado.transform.position):0.0}";
    }

    [HechoDe(ClaseDeTropa.Mecanico)]
    public sealed class HechoTuerca : HechoDeArena
    {
        Soldier aliado, enemigo;
        Obra tripode, traba;
        ArmaDeTropa fusil;

        public override string Texto => "A un tripode a punto de vencer le suma 30 s y le destraba el arma a un companero, que vuelve a tirar";
        public override float Segundos => 18f;

        public override void Montar(Arena a)
        {
            aliado = a.Aliado(4f, 7f); enemigo = a.Enemigo(10f, 24f, 900);
            var p = a.P(-4f, 5f); p.y = a.Origen.y;
            var g = Obraje.Grupo("Tripode_Aliado", p);
            Obraje.Pieza(g, new Vector3(0f, 0.3f, 0f), new Vector3(0.06f, 0.6f, 0.06f), Tinta.Metal);
            Obraje.Pieza(g, new Vector3(0f, 0.03f, 0f), new Vector3(0.7f, 0.05f, 0.08f), Tinta.Metal);
            Obraje.Pieza(g, new Vector3(0f, 0.03f, 0f), new Vector3(0.08f, 0.05f, 0.7f), Tinta.Metal);
            Obraje.Pieza(g, new Vector3(0f, 0.68f, 0.1f), new Vector3(0.14f, 0.16f, 0.5f), Tinta.Negro);
            tripode = ObrasDeTropa.Crear("tripode", null, p, 1f, 12f, g);
            traba = ObrasDeTropa.Crear("traba", null, aliado.transform.position, 0.5f, 60f);
            var espec = EspecDeArma.Fusil; espec.Dispersion = 0f; espec.Cadencia = 0.5f;
            fusil = ArmaDeTropa.Para(aliado, espec);
        }

        public override void Paso(Arena a, float dt)
        {
            fusil.Tick(dt);
            if (!traba.Terminada || !aliado.Health.IsAlive) return;
            var centro = enemigo.transform.position + Vector3.up * 0.2f;
            var boca = aliado.transform.position + Vector3.up * 0.5f + Obraje.Plano(centro - aliado.transform.position).normalized * 0.65f;
            fusil.TryFire(boca, fusil.Apuntar(boca, centro));
        }

        public override bool Cumplido(Arena a) => !tripode.Terminada && tripode.Restante >= 30f && traba.Terminada && a.Obras("arreglo_tuerca") >= 2 && a.DanoDe(aliado) > 0;
        public override string Detalle(Arena a) => $"tripode={(tripode.Terminada ? -1f : tripode.Restante):0.0}s destrabado={traba.Terminada} arreglos={a.Obras("arreglo_tuerca")} danoDelCompanero={a.DanoDe(aliado)}";
    }

    [HechoDe(ClaseDeTropa.Lanzallamas)]
    public sealed class HechoBrasa : HechoDeArena
    {
        readonly Soldier[] e = new Soldier[3];
        readonly int[] alApagar = new int[3];
        bool roceando, apagado;

        public override string Texto => "Tres enemigos pasan por un hueco de 3 m: el suelo ardiendo los sigue quemando despues de que deja de rociar";
        public override float Segundos => 18f;

        public override void Montar(Arena a)
        {
            a.Muro(-5f, 10f, 7f, 2.4f, 0.5f); a.Muro(5f, 10f, 7f, 2.4f, 0.5f);
            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? -0.5f : i == 1 ? 0.5f : 0f, z = 20f + i * 2f;
                e[i] = a.Enemigo(x, z, 300);
                a.Caminar(e[i], x, 1f, 1.6f);
            }
        }

        public override void Paso(Arena a, float dt)
        {
            bool sale = a.Obras("chorro_brasa") > 0;
            if (roceando && !sale && !apagado)
            {
                apagado = true;
                for (int i = 0; i < 3; i++) alApagar[i] = a.DanoA(e[i]);
            }
            roceando = sale;
        }

        int Despues(Arena a, int i) => apagado ? a.DanoA(e[i]) - alApagar[i] : 0;
        public override bool Cumplido(Arena a) => apagado && Despues(a, 0) >= 10 && Despues(a, 1) >= 10 && Despues(a, 2) >= 10 && a.DanoA(e[0]) >= 20 && a.DanoA(e[1]) >= 20 && a.DanoA(e[2]) >= 20;
        public override string Detalle(Arena a) => $"fuego={a.Obras("fuego_brasa")} apagado={apagado} danoDespues={Despues(a, 0)}/{Despues(a, 1)}/{Despues(a, 2)} total={a.DanoA(e[0])}/{a.DanoA(e[1])}/{a.DanoA(e[2])}";
    }
}
