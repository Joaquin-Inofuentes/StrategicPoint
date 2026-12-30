using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.Paramedico)]
    public sealed class HechoPlasma : HechoDeArena
    {
        Soldier cercano, lejano;
        float reloj, mayorDelCercano;
        bool lejanoPrimero, decidido;
        public override string Texto => "Con un aliado cercano al 80 % y otro lejano al 10 %, va primero al lejano y lo sube a 60+";
        public override void Montar(Arena a)
        {
            cercano = a.Aliado(-3f, 3f); lejano = a.Aliado(6f, 14f);
            MontajeDeSanidad.Herir(cercano, 80); MontajeDeSanidad.Herir(lejano, 10);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            // Siguen bajo fuego: un rasguno cada tanto corta la regeneracion sola del juego.
            if (reloj >= 6f) { reloj = 0f; cercano.Health.TakeDamage(2, -1); lejano.Health.TakeDamage(2, -1); }
            if (decidido) return;
            mayorDelCercano = Mathf.Max(mayorDelCercano, cercano.Health.Current);
            if (lejano.Health.Current < 60) return;
            decidido = true;
            lejanoPrimero = mayorDelCercano <= 80f && a.Obras("transfusion") > 0 && a.DistanciaDelSujeto(lejano.transform.position) <= 2.5f;
        }
        public override bool Cumplido(Arena a) => decidido && lejanoPrimero && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"lejano={lejano.Health.Current} cercanoMax={mayorDelCercano:0} primeroElGrave={lejanoPrimero}";
    }

    [HechoDe(ClaseDeTropa.Camillero)]
    public sealed class HechoTrineo : HechoDeArena
    {
        Soldier herido, tirador;
        GameObject muro;
        Vector3 inicio;
        public override string Texto => "Arrastra 6 m o mas a un herido expuesto hasta dejarlo detras del muro, sin que el tirador lo vea";
        public override float Segundos => 15f;
        float Arrastrado() { var d = herido.transform.position - inicio; d.y = 0f; return d.magnitude; }
        float AlMuro() { var c = muro.GetComponent<Collider>(); var p = herido.transform.position; p.y = c.bounds.center.y; return Mathf.Sqrt(c.bounds.SqrDistance(p)); }
        bool Visto() => !SoldadoDeSanidad.Tapado(tirador.transform.position + Vector3.up * 0.7f, herido.transform.position);
        public override void Montar(Arena a)
        {
            tirador = a.Enemigo(3f, 22f, 900);
            herido = a.Aliado(5f, 9f);
            MontajeDeSanidad.Herir(herido, 20);
            muro = a.Muro(-1.5f, 3f, 5f, 2.4f, 0.5f);
            inicio = herido.transform.position;
            a.Disparale(tirador, herido, 1, 3f);
        }
        public override bool Cumplido(Arena a) => a.Obras("camilla") > 0 && herido.Health.IsAlive && a.Sujeto.Health.IsAlive && Arrastrado() >= 6f && AlMuro() <= 2f && !Visto();
        public override string Detalle(Arena a) => $"arrastrado={Arrastrado():0.0} alMuro={AlMuro():0.0} visto={Visto()} camilla={a.Obras("camilla")} en={herido.transform.position - a.Origen}";
    }

    [HechoDe(ClaseDeTropa.Municionero)]
    public sealed class HechoCartucho : HechoDeArena
    {
        public override string Texto => "Tres aliados separados con el arma vacia quedan con el cargador lleno en menos de 14 s";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            a.Aliado(-5f, 4f); a.Aliado(5f, 7f); a.Aliado(0f, 12f);
            foreach (var s in a.Aliados) s.Weapon.RestaurarMunicion(0);
        }
        static int Llenos(Arena a)
        {
            int n = 0;
            foreach (var s in a.Aliados) if (s.Weapon.CurrentAmmo >= s.Weapon.MagazineSize) n++;
            return n;
        }
        bool vaciados;
        public override void Paso(Arena a, float dt)
        {
            // En Play el arma del maniqui se llena sola en su Start: se vuelve a vaciar en el primer cuadro.
            if (vaciados) return;
            vaciados = true;
            foreach (var s in a.Aliados) s.Weapon.RestaurarMunicion(0);
        }
        public override bool Cumplido(Arena a) => a.Aliados.Count == 3 && Llenos(a) == 3 && a.Obras("reparto") >= 3 && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"llenos={Llenos(a)} repartos={a.Obras("reparto")}";
    }

    [HechoDe(ClaseDeTropa.Radiooperador)]
    public sealed class HechoEstatica : HechoDeArena
    {
        Soldier enemigo, observador, lejano;
        float t, logrado = -1f;
        public override string Texto => "Un enemigo que solo ve un observador: un aliado a 35 m y de espaldas queda mirandolo en menos de 3 s";
        public override float Segundos => 5f;
        float Angulo() { var d = enemigo.transform.position - lejano.transform.position; d.y = 0f; return Vector3.Angle(lejano.transform.forward, d); }
        public override void Montar(Arena a)
        {
            enemigo = a.Enemigo(0f, 20f, 900);
            a.Muro(0f, 8f, 6f, 3f, 0.5f);
            observador = a.Aliado(10f, 14f);
            lejano = a.Aliado(-20f, -28f);
            var v = enemigo.transform.position - observador.transform.position; v.y = 0f;
            observador.transform.rotation = Quaternion.LookRotation(v);
            var w = lejano.transform.position - enemigo.transform.position; w.y = 0f;
            lejano.transform.rotation = Quaternion.LookRotation(w);
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            bool sinVerlo = SoldadoDeSanidad.Tapado(a.Sujeto.transform.position + Vector3.up * 0.7f, enemigo.transform.position + Vector3.up * 0.3f);
            if (logrado < 0f && sinVerlo && a.Obras("enlace") > 0 && Angulo() < 12f) logrado = t;
        }
        public override bool Cumplido(Arena a) => logrado >= 0f && logrado <= 3f && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"angulo={Angulo():0} logrado={logrado:0.00} enlaces={a.Obras("enlace")}";
    }

    [HechoDe(ClaseDeTropa.Abastecedor)]
    public sealed class HechoCantimplora : HechoDeArena
    {
        Soldier uno, dos;
        int vidaUno, vidaDos, ganoUno, ganoDos;
        float cajaX, cajaZ;
        Obra caja;
        public override string Texto => "Planta una sola caja y se va a 10 m; dos heridos caminan hasta ella y le quedan 2 usos";
        public override float Segundos => 15f;
        public override void Montar(Arena a)
        {
            uno = a.Aliado(-6f, 6f); dos = a.Aliado(6f, 6f);
            MontajeDeSanidad.Herir(uno, 40); MontajeDeSanidad.Herir(dos, 40);
            vidaUno = uno.Health.Current; vidaDos = dos.Health.Current;
        }
        public override void Paso(Arena a, float dt)
        {
            // Un salto grande de vida es la caja (la regeneracion sola sube de a poco).
            if (uno.Health.Current - vidaUno >= 25) { ganoUno = uno.Health.Current - vidaUno; a.Caminar(dos, cajaX, cajaZ, 3f); }
            if (dos.Health.Current - vidaDos >= 25) ganoDos = dos.Health.Current - vidaDos;
            vidaUno = uno.Health.Current; vidaDos = dos.Health.Current;
            if (caja != null) return;
            caja = ObrasDeTropa.Buscar("caja_viveres", a.Sujeto.Id);
            if (caja == null) return;
            cajaX = caja.Pos.x - a.Origen.x; cajaZ = caja.Pos.z - a.Origen.z;
            a.Caminar(uno, cajaX, cajaZ, 3f);
        }
        public override bool Cumplido(Arena a) => caja != null && !caja.Terminada && a.Obras("caja_viveres") == 1 && ganoUno >= 25 && ganoDos >= 25 && caja.Usos == 2 && a.DistanciaDelSujeto(caja.Pos) >= 10f;
        public override string Detalle(Arena a) => $"gano={ganoUno}/{ganoDos} usos={(caja != null ? caja.Usos : -1)} lejosDeLaCaja={(caja != null ? a.DistanciaDelSujeto(caja.Pos) : 0f):0.0}";
    }
}
