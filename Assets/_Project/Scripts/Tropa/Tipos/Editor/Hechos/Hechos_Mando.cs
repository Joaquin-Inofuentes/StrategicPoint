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

    [HechoDe(ClaseDeTropa.Teniente)]
    public sealed class HechoSable : HechoDeArena
    {
        readonly Soldier[] mios = new Soldier[3], suyos = new Soldier[3];
        readonly int[] alPeligroso = new int[3];
        float reloj, fuego, respuesta;
        bool ordenado, logrado;
        public override string Texto => "Tres aliados repartidos pasan a tirarle al enemigo que mas dano hacia, y cae primero";
        public override void Montar(Arena a)
        {
            mios[0] = a.Aliado(-6f, 4f, 400); mios[1] = a.Aliado(-1.5f, 3f, 400); mios[2] = a.Aliado(6f, 4f, 400);
            suyos[0] = a.Enemigo(-9f, 17f, 600); suyos[1] = a.Enemigo(2f, 20f, 250); suyos[2] = a.Enemigo(10f, 16f, 600);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt; fuego += dt; respuesta += dt;
            if (fuego >= 0.8f)
            {
                fuego = 0f;
                for (int i = 0; i < 3; i++)
                    if (suyos[i].Health.IsAlive && mios[i].Health.IsAlive) mios[i].Health.TakeDamage(i == 1 ? 11 : 3, suyos[i].Id);
            }
            var o = ObrasDeTropa.Buscar("orden_foco", a.Sujeto.Id);
            int foco = o != null ? o.Usos : -1;
            if (foco == suyos[1].Id) ordenado = true;
            if (respuesta < 0.5f) return;
            respuesta = 0f;
            for (int i = 0; i < 3; i++)
            {
                var blanco = suyos[i];
                for (int j = 0; j < 3; j++) if (suyos[j].Id == foco) blanco = suyos[j];
                if (!mios[i].Health.IsAlive || !blanco.Health.IsAlive) continue;
                if (blanco == suyos[1] && ordenado) alPeligroso[i]++;
                blanco.Health.TakeDamage(7, mios[i].Id);
            }
        }
        public override bool Cumplido(Arena a)
        {
            if (ordenado && !suyos[1].Health.IsAlive && suyos[0].Health.IsAlive && suyos[2].Health.IsAlive && a.Sujeto.Health.IsAlive
                && alPeligroso[0] > 0 && alPeligroso[1] > 0 && alPeligroso[2] > 0 && reloj <= 12f) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"ordenado={ordenado} vidaPeligroso={suyos[1].Health.Current} tirosDeCada={alPeligroso[0]}/{alPeligroso[1]}/{alPeligroso[2]} t={reloj:0.0}";
    }

    [HechoDe(ClaseDeTropa.Sargento)]
    public sealed class HechoMegafono : HechoDeArena
    {
        const float MuroZ = 7f;
        readonly float[] xs = new float[4];
        Soldier enemigo;
        float reloj, enLinea = -1f;
        bool logrado;
        public override string Texto => "Cuatro aliados desperdigados quedan en linea de a 2 m tras el muro en menos de 12 s y el queda delante";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            a.Aliado(-9f, -3f, 300); a.Aliado(8f, -5f, 300); a.Aliado(-10f, 3f, 300); a.Aliado(11f, 2f, 300);
            enemigo = a.Enemigo(0f, 27f, 900);
            a.Muro(0f, MuroZ, 10f, 1.3f, 0.6f);
            a.Disparale(enemigo, a.Aliados[0], 3, 1f); a.Disparale(enemigo, a.Sujeto, 3, 1.5f);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            var todas = ObrasDeTropa.Todas;
            for (int i = 0; i < todas.Count; i++)
            {
                var o = todas[i];
                if (o.Tipo != "puesto" || o.Duenio != a.Sujeto.Id) continue;
                for (int j = 0; j < a.Aliados.Count; j++)
                {
                    var s = a.Aliados[j];
                    if (s.Id != o.Usos || !s.Health.IsAlive) continue;
                    var p = s.transform.position; var destino = new Vector3(o.Pos.x, p.y, o.Pos.z);
                    s.transform.position = Vector3.MoveTowards(p, destino, 4f * dt);
                }
            }
        }
        bool Linea(Arena a)
        {
            for (int i = 0; i < 4; i++)
            {
                var p = a.Aliados[i].transform.position - a.Origen;
                if (!a.Aliados[i].Health.IsAlive || p.z > MuroZ - 0.5f || p.z < MuroZ - 2.2f || Mathf.Abs(p.x) > 5.5f) return false;
                xs[i] = p.x;
            }
            Array.Sort(xs);
            for (int i = 1; i < 4; i++) { float d = xs[i] - xs[i - 1]; if (d < 1.6f || d > 2.4f) return false; }
            return true;
        }
        public override bool Cumplido(Arena a)
        {
            bool linea = Linea(a);
            if (linea && enLinea < 0f) enLinea = reloj;
            if (linea && enLinea <= 12f && a.Obras("puesto") >= 4 && a.Sujeto.Health.IsAlive && a.Sujeto.transform.position.z - a.Origen.z > MuroZ + 0.8f) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"puestos={a.Obras("puesto")} lineaA={enLinea:0.0} sargentoZ={a.Sujeto.transform.position.z - a.Origen.z:0.0} t={reloj:0.0}";
    }

    [HechoDe(ClaseDeTropa.Abanderado)]
    public sealed class HechoEstandarte : HechoDeArena
    {
        readonly Soldier[] juntos = new Soldier[3];
        Soldier aislado;
        bool logrado;
        public override string Texto => "Camina hasta cubrir a tres aliados desperdigados (dispersion x0,7) y el cuarto aislado no la recibe";
        public override void Montar(Arena a)
        {
            juntos[0] = a.Aliado(-7f, 12f); juntos[1] = a.Aliado(7f, 13f); juntos[2] = a.Aliado(0f, 20f);
            aislado = a.Aliado(-24f, -4f);
            a.Enemigo(0f, 40f, 900);
        }
        public override bool Cumplido(Arena a)
        {
            if (logrado) return true;
            foreach (var s in juntos) if (ObrasDeTropa.FactorDeDispersion(s) > 0.71f || a.DistanciaDelSujeto(s.transform.position) > 10f) return false;
            logrado = ObrasDeTropa.FactorDeDispersion(aislado) > 0.99f && a.Obras("aura_bandera") > 0 && a.DistanciaDelSujeto(a.Origen) >= 6f && a.Sujeto.Health.IsAlive;
            return logrado;
        }
        public override string Detalle(Arena a) => $"disp={ObrasDeTropa.FactorDeDispersion(juntos[0]):0.0}/{ObrasDeTropa.FactorDeDispersion(juntos[1]):0.0}/{ObrasDeTropa.FactorDeDispersion(juntos[2]):0.0} aislado={ObrasDeTropa.FactorDeDispersion(aislado):0.0} camino={a.DistanciaDelSujeto(a.Origen):0.0}";
    }

    [HechoDe(ClaseDeTropa.PoliciaMilitar)]
    public sealed class HechoSilbato : HechoDeArena
    {
        Soldier amparado, corredor, paseante;
        float parado, distancia = 99f;
        bool llego, logrado;
        public override string Texto => "Al que corre hacia un aliado lo deja clavado 3 s a menos de 8 m, sin herirlo, y no llega";
        public override void Montar(Arena a)
        {
            amparado = a.Aliado(9f, 1f, 300);
            corredor = a.Enemigo(9f, 27f, 300); paseante = a.Enemigo(-9f, 24f, 300);
        }
        void Mover(Soldier s, float velocidad, float dt)
        {
            var p = s.transform.position; var destino = new Vector3(amparado.transform.position.x, p.y, amparado.transform.position.z);
            if (!s.Motor.Atado && s.Health.IsAlive && Vector3.Distance(p, destino) > 1.2f) s.transform.position = Vector3.MoveTowards(p, destino, velocidad * dt);
        }
        public override void Paso(Arena a, float dt)
        {
            Mover(corredor, 4f, dt); Mover(paseante, 0.8f, dt);
            if (Vector3.Distance(corredor.transform.position, amparado.transform.position) < 2.5f) llego = true;
            var o = ObrasDeTropa.Buscar("alto", a.Sujeto.Id);
            if (corredor.Motor.Atado && o != null && o.Usos == corredor.Id)
            {
                if (parado == 0f) distancia = a.DistanciaDelSujeto(corredor.transform.position);
                parado += dt;
            }
            else if (!logrado) parado = 0f;
        }
        public override bool Cumplido(Arena a)
        {
            if (parado >= 2.85f && distancia < 8f && !llego && a.DanoA(corredor) == 0 && a.Sujeto.Health.IsAlive && amparado.Health.IsAlive) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"parado={parado:0.0} dist={distancia:0.0} llego={llego} dano={a.DanoA(corredor)}";
    }

    [HechoDe(ClaseDeTropa.Mensajero)]
    public sealed class HechoPaloma : HechoDeArena
    {
        Soldier emisor, aislado, tirador;
        ArmaDeTropa arma;
        float reloj, vuelta = -1f;
        bool llego, logrado;
        public override string Texto => "Lleva el parte a un aliado a 30 m y vuelve junto al emisor en menos de 12 s, bajo fuego y sin parar a tirar";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            emisor = a.Aliado(0f, -3f, 300); aislado = a.Aliado(0f, 27f, 300);
            tirador = a.Enemigo(-18f, 12f, 900);
            a.Muro(0f, 12f, 1f, 2.2f, 16f);
            var e = EspecDeArma.Fusil; e.Cadencia = 1.5f; e.Dano = 10; e.Dispersion = 0f;
            arma = ArmaDeTropa.Para(tirador, e);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            arma.Tick(dt);
            var boca = tirador.transform.position + Vector3.up * 0.5f + tirador.transform.forward * 0.65f;
            if (reloj > 0.5f && a.Sujeto.Health.IsAlive) arma.TryFire(boca, arma.Apuntar(boca, ConductaDeTipo.Centro(a.Sujeto)));
            var o = ObrasDeTropa.Buscar("parte", a.Sujeto.Id);
            if (o != null && o.Usos == aislado.Id && a.DistanciaDelSujeto(aislado.transform.position) <= 4f) llego = true;
            if (llego && vuelta < 0f && a.DistanciaDelSujeto(emisor.transform.position) <= 4f) vuelta = reloj;
        }
        public override bool Cumplido(Arena a)
        {
            if (vuelta >= 0f && vuelta <= 12f && arma.Disparos > 0 && a.Conducta.Arma.Disparos == 0 && a.Sujeto.Health.IsAlive) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"llego={llego} vueltaA={vuelta:0.0} tirosRecibibles={arma.Disparos} vida={a.Sujeto.Health.Current} t={reloj:0.0}";
    }

    [HechoDe(ClaseDeTropa.OperadorDeDron)]
    public sealed class HechoZangano : HechoDeArena
    {
        Soldier presa; Vector3 puesto;
        float corrido, alturaDelDron;
        bool conPuesto, dronEncima, marcadaAntes, golpeSinMarca, logrado;
        public override string Texto => "Sin moverse y sin verlo, a 30 m, lleva el dron sobre un enemigo entre tres muros, lo marca y recien despues lo dana";
        public override void Montar(Arena a)
        {
            presa = a.Enemigo(0f, 30f, 400);
            a.Muro(0f, 28.4f, 5f, 2.6f, 0.4f); a.Muro(-2.4f, 30.2f, 0.4f, 2.6f, 3.2f); a.Muro(2.4f, 30.2f, 0.4f, 2.6f, 3.2f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (!conPuesto) { conPuesto = true; puesto = a.Sujeto.transform.position; }
            corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
            var d = ObrasDeTropa.Buscar("dron", a.Sujeto.Id);
            if (d != null)
            {
                var v = d.Pos - presa.transform.position; v.y = 0f;
                if (v.magnitude < 1.5f) { dronEncima = true; alturaDelDron = d.Pos.y - a.Origen.y; }
            }
            var m = ObrasDeTropa.Buscar("marca_dron", a.Sujeto.Id);
            if (a.DanoA(presa) == 0) { if (m != null && m.Usos == presa.Id) marcadaAntes = true; }
            else if (!marcadaAntes) golpeSinMarca = true;
        }
        public override bool Cumplido(Arena a)
        {
            if (dronEncima && alturaDelDron > 3f && marcadaAntes && !golpeSinMarca && a.DanoA(presa) >= 60 && corrido < 2f && a.Conducta.Arma.Disparos == 0
                && a.DistanciaDelSujeto(presa.transform.position) >= 28f && !a.Conducta.Ve(ConductaDeTipo.Centro(presa)) && a.Sujeto.Health.IsAlive) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"encima={dronEncima} altura={alturaDelDron:0.0} marcaAntes={marcadaAntes} dano={a.DanoA(presa)} corrido={corrido:0.0}";
    }
}
