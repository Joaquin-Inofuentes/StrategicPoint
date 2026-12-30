using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.Rastreador)]
    public sealed class HechoRastro : HechoDeArena
    {
        Soldier a1, a2, amigo;
        bool visto1, visto2;
        public override string Texto => "Encuentra y marca a dos enemigos tapados y separados 30 m, sin disparar, y vuelve con la retaguardia";
        public override float Segundos => 24f;
        public override void Montar(Arena a)
        {
            amigo = a.Aliado(0f, -4f);
            a1 = a.Enemigo(-15f, 18f); a2 = a.Enemigo(15f, 18f);
            a.Muro(-15f, 14f, 9f, 2.6f, 0.5f); a.Muro(15f, 14f, 9f, 2.6f, 0.5f);
        }
        static bool LoVe(Arena a, Soldier e) => ObrasDeTropa.Marcado(e) && Terreno_Recon.Libre(a.Sujeto.transform.position + Terreno_Recon.Ojo, ConductaDeTipo.Centro(e));
        public override void Paso(Arena a, float dt)
        {
            if (!visto1 && LoVe(a, a1)) visto1 = true;
            if (!visto2 && LoVe(a, a2)) visto2 = true;
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && visto1 && visto2 && a.Obras("marca_explorador") == 2
            && a.DistanciaDelSujeto(amigo.transform.position) < 5f && a.Conducta.Arma.Disparos == 0 && a.DanoDelSujeto() == 0;
        public override string Detalle(Arena a) => $"marcados={visto1}/{visto2} marcas={a.Obras("marca_explorador")} alAliado={a.DistanciaDelSujeto(amigo.transform.position):0.0} disparos={a.Conducta.Arma.Disparos}";
    }

    [HechoDe(ClaseDeTropa.TiradorDeNido)]
    public sealed class HechoSigilo : HechoDeArena
    {
        Soldier amigo, tirador, senuelo;
        ArmaDeTropa fusil;
        Vector3 nido;
        float distancia = -1f;
        public override string Texto => "Elimina de un solo tiro, a mas de 45 m, al que hostiga a un aliado (no al senuelo) y se muda 5 m";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            amigo = a.Aliado(-7f, 9f, 400);
            tirador = a.Enemigo(3f, 55f);
            senuelo = a.Enemigo(-9f, 40f);
            var espec = EspecDeArma.Fusil; espec.Dano = 4; espec.Cadencia = 1f; espec.Dispersion = 0f; espec.Alcance = 70f;
            fusil = ArmaDeTropa.Para(tirador, espec);
        }
        public override void Paso(Arena a, float dt)
        {
            if (distancia < 0f && a.Conducta.Arma.Disparos > 0) { nido = a.Sujeto.transform.position; distancia = a.DistanciaDelSujeto(tirador.transform.position); }
            if (!tirador.Health.IsAlive) return;
            // Si sobrevive al primer tiro, se ensania con quien se lo hizo.
            var blanco = distancia >= 0f ? a.Sujeto : amigo;
            var boca = tirador.transform.position + Vector3.up * 0.5f + (blanco.transform.position - tirador.transform.position).normalized * 0.8f;
            fusil.Tick(dt);
            fusil.TryFire(boca, fusil.Apuntar(boca, ConductaDeTipo.Centro(blanco)));
        }
        float Corrido(Arena a) => distancia < 0f ? 0f : a.DistanciaDelSujeto(nido);
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && distancia >= 45f && !tirador.Health.IsAlive && tirador.Health.LastAttackerId == a.Sujeto.Id
            && a.Conducta.Arma.Disparos == 1 && a.DanoA(senuelo) == 0 && a.DanoA(amigo) > 0 && Corrido(a) >= 5f;
        public override string Detalle(Arena a) => $"tiroA={distancia:0.0} disparos={a.Conducta.Arma.Disparos} tirador={tirador.Health.Current} senuelo={a.DanoA(senuelo)} corrido={Corrido(a):0.0}";
    }

    [HechoDe(ClaseDeTropa.Telemetrista)]
    public sealed class HechoParalaje : HechoDeArena
    {
        Soldier a1, a2, a3, e1, e2;
        float sostenido;
        public override string Texto => "Se pone detras de la linea y, sin disparar, corrige a los dos aliados que tiran al mismo enemigo y no al tercero";
        public override float Segundos => 12f;
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-4f, -4f); a2 = a.Aliado(0f, -3f); a3 = a.Aliado(4f, -4f);
            e1 = a.Enemigo(-3f, 26f, 900); e2 = a.Enemigo(6f, 26f, 900);
            a.Disparale(a1, e1, 2, 0.8f); a.Disparale(a2, e1, 2, 1f); a.Disparale(a3, e2, 2, 0.9f);
        }
        static bool Corregidos(Soldier x, Soldier y, Soldier z) => ObrasDeTropa.FactorDeDispersion(x) <= 0.65f && ObrasDeTropa.FactorDeDispersion(y) <= 0.65f
            && Mathf.Abs(ObrasDeTropa.FactorDeDispersion(z) - 1f) < 0.01f;
        public override void Paso(Arena a, float dt)
        {
            bool atras = a.Sujeto.transform.position.z <= Mathf.Min(a1.transform.position.z, a3.transform.position.z);
            sostenido = atras && Corregidos(a1, a2, a3) ? sostenido + dt : 0f;
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && sostenido >= 1f && a.Conducta.Arma.Disparos == 0;
        public override string Detalle(Arena a) => $"disp={ObrasDeTropa.FactorDeDispersion(a1):0.00}/{ObrasDeTropa.FactorDeDispersion(a2):0.00}/{ObrasDeTropa.FactorDeDispersion(a3):0.00} sostenido={sostenido:0.0} z={a.Sujeto.transform.position.z - a.Origen.z:0.0}";
    }

    [HechoDe(ClaseDeTropa.ComandoNocturno)]
    public sealed class HechoLechuza : HechoDeArena
    {
        const float Vista = 15f;
        Soldier delante, trasero;
        bool visto, porLaEspalda;
        float desde = -1f, proximoGolpe;
        public override string Texto => "Rodea por fuera de su vista y mata de un virote, por la espalda, al centinela trasero; el otro no lo ve";
        public override float Segundos => 24f;
        public override void Montar(Arena a)
        {
            delante = a.Enemigo(-3f, 16f); trasero = a.Enemigo(1.5f, 20f);
        }
        static float Angulo(Arena a, Soldier s)
        {
            var d = a.Sujeto.transform.position - s.transform.position; d.y = 0f;
            return Vector3.Angle(s.transform.forward, d);
        }
        public override void Paso(Arena a, float dt)
        {
            proximoGolpe -= dt;
            foreach (var e in a.Enemigos)
            {
                if (!e.Health.IsAlive || a.DistanciaDelSujeto(e.transform.position) > Vista || Angulo(a, e) > 60f) continue;
                visto = true;
                if (proximoGolpe <= 0f) { proximoGolpe = 0.5f; a.Sujeto.Health.TakeDamage(12, e.Id); }
            }
            if (desde < 0f && !trasero.Health.IsAlive)
            {
                desde = a.DistanciaDelSujeto(trasero.transform.position);
                porLaEspalda = Angulo(a, trasero) >= 120f && trasero.Health.LastAttackerId == a.Sujeto.Id;
            }
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && !visto && porLaEspalda && desde <= 14f && delante.Health.IsAlive && a.DanoA(delante) == 0;
        public override string Detalle(Arena a) => $"visto={visto} espalda={porLaEspalda} desde={desde:0.0} trasero={trasero.Health.Current} delante={delante.Health.Current}";
    }

    [HechoDe(ClaseDeTropa.Paracaidista)]
    public sealed class HechoCaida : HechoDeArena
    {
        Soldier enemigo;
        float altura, reloj, cuando = -1f;
        bool detras;
        public override string Texto => "Salta a mas de 6 m, cae del otro lado de un muro sin abertura y le pega por la espalda antes de 8 s";
        public override float Segundos => 8f;
        public override void Montar(Arena a) { a.Muro(0f, 10f, 80f, 3.5f, 0.5f); enemigo = a.Enemigo(0f, 17f, 900); }
        public override void Paso(Arena a, float dt)
        {
            altura = Mathf.Max(altura, a.Sujeto.transform.position.y - a.Origen.y - Arena.Pivote);
            reloj += dt;   // no a.T: en Play la arena ya viene andando desde antes del hecho
            if (cuando >= 0f || a.DanoA(enemigo) < 30) return;
            cuando = reloj;
            detras = a.Sujeto.transform.position.z - a.Origen.z > 10f && Vector3.Dot(a.Sujeto.transform.position - enemigo.transform.position, enemigo.transform.forward) < 0f;
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && altura > 6f && detras && cuando >= 0f && cuando < 8f && a.DanoDelSujeto() >= 30;
        public override string Detalle(Arena a) => $"altura={altura:0.0} detras={detras} dano={a.DanoA(enemigo)} a={cuando:0.0}s";
    }
}
