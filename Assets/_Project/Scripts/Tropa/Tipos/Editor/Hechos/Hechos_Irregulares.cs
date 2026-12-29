using System;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.VecinoArmado)]
    public sealed class HechoHorca : HechoDeArena
    {
        Soldier a1, a2, enemigo;
        int previo, danoSolo;
        float t, juntos = -1f, caido = -1f;
        public override string Texto => "Solo no hace dano: corre hasta dos aliados lejanos y en menos de 4 s derriba con ellos a un enemigo de 200";
        public override void Montar(Arena a)
        {
            // Los suyos quedan atras y el enemigo adelante: uno comun lo enfrenta solo.
            a1 = a.Aliado(-9f, -6f, 300); a2 = a.Aliado(-7.5f, -8f, 300);
            enemigo = a.Enemigo(0f, 9f, 200);
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            bool acompanado = a.DistanciaDelSujeto(a1.transform.position) <= 8f && a.DistanciaDelSujeto(a2.transform.position) <= 8f;
            if (acompanado && juntos < 0f) juntos = t;
            int dano = a.DanoDelSujeto();
            if (juntos < 0f) danoSolo += dano - previo;
            previo = dano;
            if (caido < 0f && !enemigo.Health.IsAlive) caido = t;
        }
        public override bool Cumplido(Arena a) => danoSolo == 0 && juntos >= 0f && caido >= 0f && caido - juntos < 4f && a.DanoDelSujeto() >= 150 && a.BajasDelSujeto() >= 1;
        public override string Detalle(Arena a) => $"danoSolo={danoSolo} juntos={juntos:0.0} caido={caido:0.0} dano={a.DanoDelSujeto()}";
    }

    [HechoDe(ClaseDeTropa.Guerrillero)]
    public sealed class HechoPoncho : HechoDeArena
    {
        Soldier perseguidor;
        float caido = -1f, quieto, distanciaAlCaer, andado;
        int antesDeCaer, porElCable;
        Vector3 sitio;
        public override string Texto => "El que lo persigue cruza el cable: pierde 40 y queda 3 s clavado, con el guerrillero ya a mas de 10 m";
        public override float Segundos => 16f;
        public override void Montar(Arena a) { perseguidor = a.Enemigo(0f, 14f, 900); }
        public override void Paso(Arena a, float dt)
        {
            bool atado = perseguidor.Motor.Atado;
            if (!atado && a.DanoA(perseguidor) > 0)
            {
                var d = a.Sujeto.transform.position - perseguidor.transform.position; d.y = 0f;
                if (d.magnitude > 2f)
                {
                    float paso = 3f * dt;
                    perseguidor.transform.position += d.normalized * paso;
                    perseguidor.transform.rotation = Quaternion.LookRotation(d.normalized);
                    andado += paso;
                }
            }
            if (atado && caido < 0f && a.Obras("tropiezo") > 0)
            {
                caido = a.T; sitio = perseguidor.transform.position;
                porElCable = a.DanoA(perseguidor) - antesDeCaer;
                distanciaAlCaer = a.DistanciaDelSujeto(sitio);
            }
            else if (atado && caido >= 0f && Vector3.Distance(perseguidor.transform.position, sitio) < 0.05f) quieto += dt;
            antesDeCaer = a.DanoA(perseguidor);
        }
        public override bool Cumplido(Arena a) => andado >= 8f && porElCable >= 40 && quieto >= 2.85f && distanciaAlCaer >= 10f;
        public override string Detalle(Arena a) => $"andado={andado:0.0} cable={porElCable} quieto={quieto:0.0} a={distanciaAlCaer:0.0} dano={a.DanoA(perseguidor)}";
    }

    [HechoDe(ClaseDeTropa.Mercenario)]
    public sealed class HechoBotin : HechoDeArena
    {
        Soldier facil, caro;
        float primeroFacil = -1f, primeroCaro = -1f, baja = -1f;
        int caroAlCaer, tras;
        public override string Texto => "Pega a la vez a dos enemigos en lados opuestos y, al caer el facil, sigue tirando al otro sin pausa para recargar";
        public override float Segundos => 12f;
        public override void Montar(Arena a) { facil = a.Enemigo(-10f, 1f, 120); caro = a.Enemigo(10f, 1f, 900); }
        public override void Paso(Arena a, float dt)
        {
            if (primeroFacil < 0f && a.DanoA(facil) > 0) primeroFacil = a.T;
            if (primeroCaro < 0f && a.DanoA(caro) > 0) primeroCaro = a.T;
            if (baja < 0f && !facil.Health.IsAlive) { baja = a.T; caroAlCaer = a.DanoA(caro); }
            if (baja >= 0f && a.T - baja <= 1.6f) tras = a.DanoA(caro) - caroAlCaer;
        }
        public override bool Cumplido(Arena a) => primeroFacil >= 0f && primeroCaro >= 0f && Mathf.Abs(primeroFacil - primeroCaro) <= 0.5f && a.BajasDelSujeto() >= 1 && tras >= 70;
        public override string Detalle(Arena a) => $"primeros={primeroFacil:0.00}/{primeroCaro:0.00} baja={baja:0.00} despues={tras} dano={a.DanoA(facil)}/{a.DanoA(caro)}";
    }

    [HechoDe(ClaseDeTropa.Saboteador)]
    public sealed class HechoTonel : HechoDeArena
    {
        const float Vuelta = 5f, DeFrente = 2f;
        Soldier guardia, hostigador, aliado;
        float fuego, contra, trabadoEn = -1f, distanciaAlTrabar = 99f;
        int disparosTrasTraba;
        Vector3 antes;
        public override string Texto => "Se cuela entre dos vigias sin que lo vean moverse y le traba el arma al que hostiga, sin atarlo ni herir a nadie";
        public override float Segundos => 20f;
        public override void Montar(Arena a)
        {
            aliado = a.Aliado(9f, 1f, 600);
            guardia = a.Enemigo(-4f, 9f, 300); hostigador = a.Enemigo(3f, 9f, 300);
            antes = a.Sujeto.transform.position;
        }
        public override void Paso(Arena a, float dt)
        {
            // Los dos miran al frente 2 s y le dan la espalda 3 s, una y otra vez.
            float rumbo = Mathf.Repeat(a.T, Vuelta) < DeFrente ? 180f : 0f;
            var s = a.Sujeto.transform.position;
            bool movio = Vector3.Distance(s, antes) > 0.02f; antes = s;
            contra -= dt;
            foreach (var e in a.Enemigos)
            {
                if (trabadoEn >= 0f && e == hostigador) continue;
                e.transform.rotation = Quaternion.RotateTowards(e.transform.rotation, Quaternion.Euler(0f, rumbo, 0f), 360f * dt);
                var hacia = s - e.transform.position; hacia.y = 0f;
                if (movio && contra <= 0f && hacia.magnitude > 2.5f && Vector3.Angle(e.transform.forward, hacia) < 45f) { contra = 0.3f; a.Sujeto.Health.TakeDamage(10, e.Id); }
            }
            bool trabado = a.Obras("traba") > 0;
            if (trabado && trabadoEn < 0f) { trabadoEn = a.T; distanciaAlTrabar = a.DistanciaDelSujeto(hostigador.transform.position); }
            fuego += dt;
            if (fuego >= 0.8f && !trabado) { fuego = 0f; aliado.Health.TakeDamage(5, hostigador.Id); if (trabadoEn >= 0f) disparosTrasTraba++; }
        }
        public override bool Cumplido(Arena a) => trabadoEn >= 0f && a.T - trabadoEn >= 2f && distanciaAlTrabar < 2f && disparosTrasTraba == 0 && a.DanoA(aliado) > 0
            && a.DanoA(a.Sujeto) == 0 && a.DanoDelSujeto() == 0 && !hostigador.Motor.Atado;
        public override string Detalle(Arena a) => $"trabado={trabadoEn:0.0} a={distanciaAlTrabar:0.0} danoSujeto={a.DanoA(a.Sujeto)} danoAliado={a.DanoA(aliado)} separado={a.DistanciaDelSujeto(hostigador.transform.position):0.0}";
    }

    [HechoDe(ClaseDeTropa.Centinela)]
    public sealed class HechoVigia : HechoDeArena
    {
        Soldier a1, a2, intruso;
        Vector3 puesto;
        float corrido;
        bool alarma, antesDeDisparar, avisadosATiempo;
        public override string Texto => "Toca la campana antes de disparar: los dos aliados de espaldas miran al intruso antes de que llegue a 15 m, sin dejar el puesto";
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-4f, 4f); a2 = a.Aliado(4f, 4f);
            intruso = a.Enemigo(1.5f, -27f, 300);
            intruso.transform.rotation = Quaternion.identity;
            a.Caminar(intruso, 1.5f, -5f, 2.5f);
            puesto = a.Sujeto.transform.position;
        }
        static bool Mira(Soldier s, Soldier objetivo)
        {
            var d = objetivo.transform.position - s.transform.position; d.y = 0f;
            return Vector3.Angle(s.transform.forward, d) < 30f;
        }
        public override void Paso(Arena a, float dt)
        {
            corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
            if (!alarma && a.Obras("alarma") > 0) { alarma = true; antesDeDisparar = a.Conducta.Arma.Disparos == 0; }
            if (alarma && a.DistanciaDelSujeto(intruso.transform.position) > 15f && Mira(a1, intruso) && Mira(a2, intruso)) avisadosATiempo = true;
        }
        public override bool Cumplido(Arena a) => antesDeDisparar && avisadosATiempo && corrido < 3f && a.DanoA(intruso) > 0;
        public override string Detalle(Arena a) => $"alarma={alarma} antesDeTirar={antesDeDisparar} avisados={avisadosATiempo} corrido={corrido:0.0} dano={a.DanoA(intruso)}";
    }

    [HechoDe(ClaseDeTropa.Recluta)]
    public sealed class HechoNovato : HechoDeArena
    {
        const float Caida = 8f;
        Soldier mentor, cercano, marcado;
        float inicial, aLosCuatro;
        int alCaer = -1;
        public override string Texto => "Pegado a un veterano tira al mismo blanco, a los 5 s afina a la mitad y lo conserva cuando el veterano cae";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            mentor = a.Aliado(-3.8f, 0.5f, 100);
            cercano = a.Enemigo(-2f, 9f, 900); marcado = a.Enemigo(4f, 13f, 4000);   // que no se muera a mitad de la prueba
            marcado.Health.CapasDeCabeza = 999;   // en partida un tiro en la cabeza mata al toque: aca se mide a quien le tira
            a.Disparale(mentor, marcado, 4, 0.5f);
            inicial = a.Conducta.Arma.Espec.Dispersion;
        }
        public override void Paso(Arena a, float dt)
        {
            if (a.T <= 4f) aLosCuatro = a.Conducta.Arma.Espec.Dispersion;
            if (a.T >= Caida && alCaer < 0)
            {
                alCaer = a.DanoDelSujeto();
                mentor.Health.TakeDamage(1000, -1);
            }
        }
        int Despues(Arena a) => alCaer < 0 ? 0 : a.DanoDelSujeto() - alCaer;
        public override bool Cumplido(Arena a) => inicial > 0f && aLosCuatro >= inicial && a.Conducta.Arma.Espec.Dispersion <= inicial * 0.55f
            && alCaer > 0 && Despues(a) >= 40 && a.DanoA(cercano) == 0;
        public override string Detalle(Arena a) => $"dispersion={inicial:0.0}/{aLosCuatro:0.0}/{a.Conducta.Arma.Espec.Dispersion:0.0} antes={alCaer} despues={Despues(a)} alOtro={a.DanoA(cercano)}";
    }
}
