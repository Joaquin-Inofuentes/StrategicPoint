using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.EscuderoDePaves)]
    public sealed class HechoPaves : HechoDeArena
    {
        Soldier aliado, tirador;
        ArmaDeTropa fusil;
        float inicioZ, sujetoZ;
        public override string Texto => "Un aliado detras camina 10 m hacia un tirador que no deja de tirarle y no pierde vida";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            sujetoZ = a.Sujeto.transform.position.z;
            aliado = a.Aliado(0f, -1.5f);
            tirador = a.Enemigo(0f, 22f, 9000);
            inicioZ = aliado.transform.position.z;
            a.Caminar(aliado, 0f, 8.8f, 1f);
            fusil = ArmaDeTropa.Para(tirador, new EspecDeArma { Dano = 8, Rafaga = 1, Perdigones = 1, Cargador = 200, Cadencia = 0.6f, Dispersion = 0.3f, Velocidad = 1f, Recarga = 2f, Alcance = 40f });
        }
        public override void Paso(Arena a, float dt)
        {
            fusil.Tick(dt);
            if (!aliado.Health.IsAlive) return;
            var objetivo = ConductaDeTipo.Centro(aliado);
            var boca = tirador.transform.position + Vector3.up * 0.5f + AyudaEspeciales.Plano(objetivo - tirador.transform.position) * 0.65f;
            fusil.TryFire(boca, fusil.Apuntar(boca, objetivo));
        }
        float Caminado => aliado.transform.position.z - inicioZ;
        public override bool Cumplido(Arena a) => Caminado >= 10f && a.DanoA(aliado) == 0 && fusil.Disparos >= 12 && a.Obras("paves") > 0 && a.Sujeto.transform.position.z - sujetoZ >= 7f;
        public override string Detalle(Arena a) => $"caminado={Caminado:0.0} danoAliado={a.DanoA(aliado)} tiros={fusil.Disparos} avanceSujeto={a.Sujeto.transform.position.z - sujetoZ:0.0}";
    }

    [HechoDe(ClaseDeTropa.GuiaDePerro)]
    public sealed class HechoSabueso : HechoDeArena
    {
        Soldier aliado, tirador;
        float reloj, sujeto, t;
        int previo;
        Vector3 base_, antes;
        public override string Texto => "El perro sujeta 4 s al tirador de 18 m (quieto y sin hacer dano) mientras el guia se queda a mas de 12 m";
        public override void Montar(Arena a)
        {
            aliado = a.Aliado(-4f, 3f, 300);
            tirador = a.Enemigo(2f, 18f, 900);
            base_ = antes = tirador.transform.position;
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            bool atado = tirador.Motor.Atado;
            if (!atado)
            {
                // Libre: se mueve de costado y le pega al aliado.
                reloj += dt;
                var p = tirador.transform.position; p.x = base_.x + Mathf.Sin(t * 1.5f); tirador.transform.position = p;
                if (reloj >= 0.7f) { reloj = 0f; aliado.Health.TakeDamage(5, tirador.Id); }
            }
            int dano = a.DanoA(aliado);
            bool quieto = AyudaEspeciales.Separacion(tirador.transform.position, antes) < 0.02f;
            sujeto = atado && quieto && dano == previo && a.DistanciaDelSujeto(tirador.transform.position) >= 12f && a.Obras("perro") > 0 ? sujeto + dt : 0f;
            previo = dano; antes = tirador.transform.position;
        }
        public override bool Cumplido(Arena a) => sujeto >= 4f && a.DanoA(aliado) > 0 && a.DanoA(tirador) > 0 && tirador.Health.IsAlive;
        public override string Detalle(Arena a) => $"sujetado={sujeto:0.0} danoAliado={a.DanoA(aliado)} mordidas={a.DanoA(tirador)} guiaA={a.DistanciaDelSujeto(tirador.transform.position):0.0}";
    }

    [HechoDe(ClaseDeTropa.Descontaminador)]
    public sealed class HechoFiltro : HechoDeArena
    {
        Soldier a1, a2;
        Obra nube;
        Vector3 centro;
        float reloj, t, disipada = -1f, sinPerder, distancia = 99f;
        int alDisipar;
        public override string Texto => "Dos aliados en una nube de gas que les quita vida: la disipa en menos de 8 s y dejan de perder";
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-0.9f, 10f, 200); a2 = a.Aliado(0.9f, 10.5f, 200);
            a.Enemigo(0f, 40f, 900);
            centro = a.P(0f, 10f, 0f);
            var go = ObrasDeTropa.Grupo("Nube", centro);
            for (int i = 0; i < 9; i++)
            {
                var b = ObrasDeTropa.Bloque("Voluta", centro + new Vector3((i % 3 - 1) * 1.8f, 0.3f + (i % 2) * 0.5f, (i / 3 - 1) * 1.8f), new Vector3(0.7f, 0.45f, 0.7f), Tinta.Verde);
                b.transform.SetParent(go.transform, true);
            }
            nube = ObrasDeTropa.Crear("gas", null, centro, 3.5f, 60f, go);
            nube.AlAvanzar = Quemar;
        }
        void Quemar(Obra o, float dt)
        {
            reloj += dt;
            if (reloj < 0.5f) return;
            reloj = 0f;
            if (AyudaEspeciales.Separacion(a1.transform.position, o.Pos) <= o.Radio) a1.Health.TakeDamage(4, -1);
            if (AyudaEspeciales.Separacion(a2.transform.position, o.Pos) <= o.Radio) a2.Health.TakeDamage(4, -1);
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            if (disipada < 0f && nube.Terminada) { disipada = t; alDisipar = a.DanoA(a1) + a.DanoA(a2); distancia = a.DistanciaDelSujeto(centro); }
            if (disipada >= 0f) sinPerder = a.DanoA(a1) + a.DanoA(a2) == alDisipar ? sinPerder + dt : 0f;
        }
        public override bool Cumplido(Arena a) => disipada >= 0f && disipada < 8f && alDisipar > 0 && sinPerder >= 2f && distancia < 5f && a.Obras("descontaminado") > 0 && a1.Health.IsAlive && a2.Health.IsAlive;
        public override string Detalle(Arena a) => $"disipada={disipada:0.0} dano={alDisipar} sinPerder={sinPerder:0.0} desde={distancia:0.0}";
    }

    [HechoDe(ClaseDeTropa.CazadorDeTanques)]
    public sealed class HechoGarrocha : HechoDeArena
    {
        Soldier pesado, l1, l2;
        Vector3 puesto;
        int vidaAntes, golpes;
        float movidoAntes, distanciaDelGolpe = 99f;
        public override string Texto => "Deja acercarse a un pesado de 500 y lo elimina de un unico golpe, con dos ligeros en pie";
        public override void Montar(Arena a)
        {
            puesto = a.Sujeto.transform.position;
            pesado = a.Enemigo(11f, 3f, 500);
            l1 = a.Enemigo(-5f, 8f, 100); l2 = a.Enemigo(6f, 9f, 100);
            a.Muro(2.2f, 1.2f, 1.6f, 1.1f, 0.4f);
            vidaAntes = pesado.Health.Current;
            a.Caminar(pesado, -11f, 3f, 1.5f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (a.DistanciaDelSujeto(pesado.transform.position) > 6f) movidoAntes = Mathf.Max(movidoAntes, a.DistanciaDelSujeto(puesto));
            int vida = pesado.Health.Current;
            if (vida < vidaAntes) { golpes++; distanciaDelGolpe = a.DistanciaDelSujeto(pesado.transform.position); }
            vidaAntes = vida;
        }
        public override bool Cumplido(Arena a) => !pesado.Health.IsAlive && golpes == 1 && distanciaDelGolpe < 4f && movidoAntes < 0.6f
            && l1.Health.IsAlive && l2.Health.IsAlive && a.DanoA(l1) + a.DanoA(l2) == 0 && a.Obras("estocada") > 0;
        public override string Detalle(Arena a) => $"pesado={pesado.Health.Current} golpes={golpes} a={distanciaDelGolpe:0.0} movidoAntes={movidoAntes:0.0} ligeros={a.DanoA(l1)}/{a.DanoA(l2)}";
    }

    [HechoDe(ClaseDeTropa.GuardiaDeElite)]
    public sealed class HechoGranadera : HechoDeArena
    {
        Soldier protegido, testigo, atacante;
        float reloj, t, peorDispersion;
        int golpes, propioAntes;
        public override string Texto => "Con dispersion x2,2 encima sigue en 1,0, se pone junto a su protegido, reparte con el cada golpe y tira al que se acerca";
        public override void Montar(Arena a)
        {
            testigo = a.Aliado(-7f, 2f, 500);
            protegido = a.Aliado(0f, 5f, 600);
            atacante = a.Enemigo(0f, 24f, 900);
            a.Caminar(atacante, 0f, 13f, 1f);
        }
        public override void Paso(Arena a, float dt)
        {
            ObrasDeTropa.PonerDispersion(a.Sujeto, 2.2f, 1f);
            t += dt;
            if (t > 0.5f) peorDispersion = Mathf.Max(peorDispersion, a.Conducta.Arma.FactorDeDispersion);
            if (t < 3f) { propioAntes = a.DanoA(a.Sujeto); return; }
            reloj += dt;
            // El mismo golpe al protegido y a un testigo lejano: la referencia de cuanto duele sin escolta.
            if (reloj >= 0.8f) { reloj = 0f; golpes++; protegido.Health.TakeDamage(10, atacante.Id); testigo.Health.TakeDamage(10, atacante.Id); }
        }
        int Guardia(Arena a) => a.DanoA(a.Sujeto) - propioAntes;
        // Cada uno se lleva mas o menos la mitad de lo que se lleva el testigo.
        bool Repartido(Arena a) => Guardia(a) > 0 && a.DanoA(protegido) * 10 <= a.DanoA(testigo) * 6 && Guardia(a) * 10 >= a.DanoA(testigo) * 4;
        public override bool Cumplido(Arena a) => golpes >= 6 && Repartido(a) && peorDispersion > 0f && peorDispersion < 1.01f
            && AyudaEspeciales.Separacion(a.Sujeto.transform.position, protegido.transform.position) <= 2f && a.DanoDe(a.Sujeto) > 0;
        public override string Detalle(Arena a) => $"golpes={golpes} testigo={a.DanoA(testigo)} protegido={a.DanoA(protegido)} guardia={Guardia(a)} dispersion={peorDispersion:0.0} dano={a.DanoDelSujeto()}";
    }

    [HechoDe(ClaseDeTropa.Interrogador)]
    public sealed class HechoFarol : HechoDeArena
    {
        Soldier solo, o1, o2;
        public override string Texto => "Deja vivo y sin un rasguno al enemigo aislado, deslumbrado y a su lado, y quedan marcados los dos que no veia";
        public override void Montar(Arena a)
        {
            o1 = a.Enemigo(8f, 22f, 200); o2 = a.Enemigo(9.2f, 22.5f, 200);
            solo = a.Enemigo(-4f, 13f, 200);
            a.Muro(8f, 19f, 6f, 2.8f, 0.5f);
        }
        public override bool Cumplido(Arena a) => solo.Health.IsAlive && a.DanoA(solo) == 0 && ObrasDeTropa.FactorDeDispersion(solo) >= 3f
            && a.DistanciaDelSujeto(solo.transform.position) <= 2f && ObrasDeTropa.Marcado(o1) && ObrasDeTropa.Marcado(o2) && a.Obras("confesion") > 0 && a.DanoDelSujeto() == 0;
        public override string Detalle(Arena a) => $"danoAislado={a.DanoA(solo)} dispersion={ObrasDeTropa.FactorDeDispersion(solo):0.0} a={a.DistanciaDelSujeto(solo.transform.position):0.0} marcados={(ObrasDeTropa.Marcado(o1) ? 1 : 0) + (ObrasDeTropa.Marcado(o2) ? 1 : 0)}";
    }
}
