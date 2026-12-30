using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [HechoDe(ClaseDeTropa.Tanquista)]
    public sealed class HechoOruga : HechoDeArena
    {
        Soldier a1, a2;
        bool medido;
        int base1, base2;
        float desde = -1f;
        public override string Texto => "Con fuego igual sobre dos aliados y ya lejos, el blindado pierde entre 40% y 65% de lo que pierde el otro";
        public override float Segundos => 22f;
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-6f, 9f, 600); a2 = a.Aliado(6f, 9f, 600);
            var e1 = a.Enemigo(-6f, 32f, 900); var e2 = a.Enemigo(6f, 32f, 900);
            a.Disparale(e1, a1, 10, 1f); a.Disparale(e2, a2, 10, 1f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (medido || a.Obras("blindaje_oruga") == 0) return;
            if (a.DistanciaDelSujeto(a1.transform.position) <= 5f || a.DistanciaDelSujeto(a2.transform.position) <= 5f) return;
            medido = true; base1 = a.DanoA(a1); base2 = a.DanoA(a2); desde = a.T;
        }
        float Razon(Arena a)
        {
            if (!medido || a.T - desde < 4.5f || ObrasDeTropa.Marcado(a1) == ObrasDeTropa.Marcado(a2)) return -1f;
            float d1 = a.DanoA(a1) - base1, d2 = a.DanoA(a2) - base2;
            float suyo = ObrasDeTropa.Marcado(a1) ? d1 : d2, otro = ObrasDeTropa.Marcado(a1) ? d2 : d1;
            return otro >= 30f ? suyo / otro : -1f;
        }
        public override bool Cumplido(Arena a) { float r = Razon(a); return r >= 0.40f && r <= 0.65f && a.Obras("blindaje_oruga") == 1; }
        public override string Detalle(Arena a) => $"tramos={a.Obras("blindaje_oruga")} razon={Razon(a):0.00} dano={a.DanoA(a1)}/{a.DanoA(a2)}";
    }

    [HechoDe(ClaseDeTropa.PilotoDerribado)]
    public sealed class HechoBengala : HechoDeArena
    {
        Soldier a1, a2, perseguidor;
        bool llamados;
        public override string Texto => "Herido y perseguido, evade, lanza la bengala: dos aliados a 30 m llegan a menos de 5 m y el perseguidor queda marcado";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            a.Sujeto.Health.RestaurarVida(Mathf.Max(1, a.Sujeto.Health.MaxHealth / 2));
            perseguidor = a.Enemigo(0f, 8f, 900);
            a1 = a.Aliado(-30f, -8f); a2 = a.Aliado(30f, -8f);
            a.Caminar(perseguidor, 0f, -2f, 1.5f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (llamados) return;
            var o = ObrasDeTropa.Buscar("bengala", a.Sujeto.Id);
            if (o == null) return;
            llamados = true;
            var p = o.Pos - a.Origen;
            a.Caminar(a1, p.x - 2f, p.z, 5f); a.Caminar(a2, p.x + 2f, p.z, 5f);
        }
        bool Junto(Arena a, Soldier s) => a.DistanciaDelSujeto(s.transform.position) < 5f;
        public override bool Cumplido(Arena a) => llamados && Junto(a, a1) && Junto(a, a2) && ObrasDeTropa.Marcado(perseguidor) && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"bengala={a.Obras("bengala")} aliados={a.DistanciaDelSujeto(a1.transform.position):0.0}/{a.DistanciaDelSujeto(a2.transform.position):0.0} marcado={ObrasDeTropa.Marcado(perseguidor)}";
    }

    [HechoDe(ClaseDeTropa.ArtilleroDeAfuste)]
    public sealed class HechoAfuste : HechoDeArena
    {
        readonly Soldier[] e = new Soldier[3];
        readonly float[] metrosDentro = new float[3], sDentro = new float[3], metrosFuera = new float[3], sFuera = new float[3];
        Vector3 puesto; bool clavado; float corrido;
        public override string Texto => "Clava el afuste: tres enemigos que cruzan su sector avanzan la mitad que fuera de el y reciben dano";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            for (int i = 0; i < 3; i++) e[i] = a.Enemigo(-18f - i * 2f, 8f + i * 3f, 900);
        }
        public override void Paso(Arena a, float dt)
        {
            var o = ObrasDeTropa.Buscar("sector", a.Sujeto.Id);
            if (o != null && !clavado) { clavado = true; puesto = a.Sujeto.transform.position; }
            if (clavado) corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
            for (int i = 0; i < 3; i++)
            {
                if (e[i] == null || !e[i].Health.IsAlive) continue;
                var antes = e[i].transform.position;
                bool dentro = false;
                if (o != null && o.Objeto != null)
                {
                    var d = antes - o.Pos; d.y = 0f;
                    dentro = Vector3.Angle(o.Objeto.transform.forward, d) <= 45f && d.magnitude <= o.Radio;
                }
                Andar(e[i], dt);
                if (!clavado) continue;
                // Avance en su rumbo (+x). El juego puede correr de costado de golpe a un maniqui baleado: eso no es avanzar.
                float m = e[i].transform.position.x - antes.x;
                if (dentro) { metrosDentro[i] += m; sDentro[i] += dt; } else { metrosFuera[i] += m; sFuera[i] += dt; }
            }
        }
        static void Andar(Soldier s, float dt)
        {
            var motor = s.Motor;
            motor.SpeedMultiplier = 1f;
            // 3 m/s antes del freno: FactorDeBuff sigue contando (ahi esta el efecto del sector).
            float sinFreno = motor.MoveSpeed / Mathf.Max(0.01f, motor.FactorDeBuff);
            motor.SpeedMultiplier = 3f / Mathf.Max(0.1f, sinFreno);
            motor.LookTowards(s.transform.position + Vector3.right * 3f, dt);
            motor.Move(Vector3.right, dt);
        }
        float Razon(int i) => sDentro[i] >= 1.5f && sFuera[i] >= 1f ? (metrosDentro[i] / sDentro[i]) / Mathf.Max(0.01f, metrosFuera[i] / sFuera[i]) : -1f;
        public override bool Cumplido(Arena a)
        {
            if (!clavado || corrido > 1.5f) return false;
            for (int i = 0; i < 3; i++) { float r = Razon(i); if (r < 0f || r > 0.65f || a.DanoA(e[i]) <= 0) return false; }
            return true;
        }
        public override string Detalle(Arena a) => $"clavado={clavado} corrido={corrido:0.0} razon={Razon(0):0.00}/{Razon(1):0.00}/{Razon(2):0.00} dano={a.DanoA(e[0])}/{a.DanoA(e[1])}/{a.DanoA(e[2])}";
    }

    [HechoDe(ClaseDeTropa.LanzadorDeCarga)]
    public sealed class HechoBulto : HechoDeArena
    {
        Soldier aliado;
        int vida0;
        float minima = 999f, altura;
        public override string Texto => "Sin acercarse a menos de 15 m le manda por el aire un contenedor a un aliado encerrado, vacio y herido";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            aliado = a.Aliado(0f, 22f, 200, 0.3f);
            aliado.Weapon.RestaurarMunicion(0);
            vida0 = aliado.Health.Current;
            a.Muro(0f, 20.8f, 3f, 2.4f, 0.3f); a.Muro(0f, 23.4f, 3f, 2.4f, 0.3f);
            a.Muro(-1.6f, 22f, 0.3f, 2.4f, 2.9f); a.Muro(1.9f, 22f, 0.3f, 2.4f, 2.9f);
            a.Enemigo(0f, 44f, 900);
        }
        public override void Paso(Arena a, float dt)
        {
            minima = Mathf.Min(minima, a.DistanciaDelSujeto(aliado.transform.position));
            var o = ObrasDeTropa.Buscar("contenedor_vuelo", a.Sujeto.Id);
            if (o != null && o.Objeto != null) altura = Mathf.Max(altura, o.Objeto.transform.position.y - a.Origen.y);
        }
        public override bool Cumplido(Arena a) => a.Obras("entrega_bulto") > 0 && minima >= 15f && altura > 4f && aliado.Weapon.CurrentAmmo > 0 && aliado.Health.Current >= vida0 + 50;
        public override string Detalle(Arena a) => $"entregas={a.Obras("entrega_bulto")} minima={minima:0.0} altura={altura:0.0} vida={aliado.Health.Current - vida0} balas={aliado.Weapon.CurrentAmmo}";
    }
}
