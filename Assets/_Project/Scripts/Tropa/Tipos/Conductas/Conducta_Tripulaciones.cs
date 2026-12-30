using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    // Lleva la cuenta del castigo de cada companero y le cuelga un tramo de oruga (-40% de dano) al mas golpeado.
    [ConductaDe(ClaseDeTropa.Tanquista)]
    public sealed class Conducta_Tanquista : ConductaDeTipo
    {
        const float Cerca = 1.9f, Colgar = 2.6f, Espera = 10f, Factor = 0.6f, CastigoMinimo = 12f;
        static readonly AccionGoap[] acciones =
        {
            Acto("llegar al castigado", 1f).Requiere(H.AliadoHerido).Requiere(H.ConCarga).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("colgar tramo", 1f).Requiere(H.JuntoAlAliado).Requiere(H.ConCarga).Produce(H.Hecho),
            Acto("barrer con el subfusil", 2f).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("espiar por el periscopio", 4f).Requiere(H.Enemigo).Produce(H.Hecho),
        };
        const int Cupo = 16;
        readonly Soldier[] quien = new Soldier[Cupo];
        readonly int[] vida = new int[Cupo];
        readonly float[] castigo = new float[Cupo];
        readonly bool[] blindado = new bool[Cupo];
        int anotados, tramos = 3, elegido = -1;
        float colgando, proximo;
        Vector3 mirador;
        bool retirandose;

        void Anotar()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 30f) continue;
                int k = 0;
                while (k < anotados && quien[k] != s) k++;
                if (k == anotados) { if (k == Cupo) continue; quien[k] = s; vida[k] = s.Health.Current; castigo[k] = 0f; blindado[k] = false; anotados++; continue; }
                if (s.Health.Current < vida[k]) castigo[k] += vida[k] - s.Health.Current;
                vida[k] = s.Health.Current;
            }
        }

        int MasCastigado()
        {
            int mejor = -1;
            for (int k = 0; k < anotados; k++)
                if (!blindado[k] && Vivo_(quien[k]) && castigo[k] >= CastigoMinimo && Distancia(quien[k].transform.position) <= 30f && (mejor < 0 || castigo[k] > castigo[mejor])) mejor = k;
            return mejor;
        }

        void Soltar() { Yo.Motor.Retenido = false; colgando = 0f; }
        public override void AlMorir() => Soltar();

        protected override bool Decidir(float dt)
        {
            Anotar();
            var cerca = Enemigo(45f, 0f, false);
            if (elegido >= 0 && !Vivo_(quien[elegido])) { elegido = -1; Soltar(); }
            if (elegido < 0 && tramos > 0 && Reloj >= proximo) elegido = MasCastigado();
            if (cerca == null && elegido < 0) { Soltar(); return false; }

            ulong h = 0;
            if (tramos > 0) h |= H.ConCarga;
            if (elegido >= 0) h |= H.AliadoHerido;
            if (elegido >= 0 && Distancia(quien[elegido].transform.position) <= Cerca) h |= H.JuntoAlAliado;
            if (cerca != null) h |= H.Enemigo;
            if (cerca != null && Distancia(cerca.transform.position) <= Ficha.Alcance && Ve(cerca)) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "llevando_eslabones"; Soltar(); Ir(quien[elegido].transform.position, Cerca - 0.2f, dt, true); return true;
                case 1:
                    Estado = "colgando"; Frenar(); Yo.Motor.Retenido = true;
                    Mirar(quien[elegido].transform.position, dt); Gesticular();
                    colgando += dt;
                    if (colgando >= Colgar)
                    {
                        Blindar(elegido);
                        var lejosDe = cerca != null ? cerca.transform.position : quien[elegido].transform.position + Yo.transform.forward;
                        mirador = Lejos(lejosDe, 7f); retirandose = true; proximo = Reloj + Espera; elegido = -1; Soltar();
                    }
                    return true;
                case 2:
                    Estado = "barriendo"; Soltar(); Frenar(); Disparar(cerca, dt); return true;
                case 3:
                    Soltar();
                    if (retirandose) { Estado = "a_cubierto"; if (Ir(mirador, 0.6f, dt, true)) retirandose = false; return true; }
                    Estado = "espiando"; Frenar(); Mirar(cerca.transform.position, dt); return true;
            }
            Soltar();
            return false;
        }

        void Blindar(int k)
        {
            var s = quien[k];
            blindado[k] = true; tramos--;
            ObrasDeTropa.Marcar(s, Factor, 60f);
            var tramo = ObrasDeTropa.Grupo("Tramo_De_Oruga", s.transform.position);
            for (int i = 0; i < 5; i++)
            {
                var b = ObrasDeTropa.Bloque("Eslabon", s.transform.position + new Vector3((i - 2) * 0.13f, 0.28f, 0.3f), new Vector3(0.11f, 0.16f, 0.06f), Tinta.GrisOscuro);
                b.transform.SetParent(tramo.transform, true);
            }
            var o = ObrasDeTropa.Crear("blindaje_oruga", Yo, s.transform.position, 1f, 60f, tramo);
            o.AlAvanzar = (ob, paso) => { if (s != null && ob.Objeto != null) { ob.Objeto.transform.position = s.transform.position; ob.Objeto.transform.rotation = s.transform.rotation; } };
        }
    }

    // Evade hasta ganar distancia, tira la bengala, marca a sus perseguidores y espera donde los suyos lo buscan.
    [ConductaDe(ClaseDeTropa.PilotoDerribado)]
    public sealed class Conducta_PilotoDerribado : ConductaDeTipo
    {
        const float Seguro = 14f, SeguroHerido = 8f, Marca = 18f;   // malherido se conforma con menos aire: si espera a estar lejos de todos, no la tira nunca
        static readonly AccionGoap[] acciones =
        {
            Acto("evadir", 1f).Requiere(H.MuyCerca).Requiere(H.Desplegado, false).Produce(H.MuyCerca, false),
            Acto("lanzar bengala", 1f).Requiere(H.MuyCerca, false).Requiere(H.AliadoHerido).Requiere(H.Listo).Produce(H.Hecho),
            Acto("esperar el rescate", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
            Acto("tirar con la pistola", 3f).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("alejarse", 4f).Requiere(H.MuyCerca, false).Requiere(H.AliadoHerido, false).Requiere(H.EnRango, false).Produce(H.Hecho),
        };
        Obra bengala;
        float lanzando, listaDesde;

        protected override bool Decidir(float dt)
        {
            bool encendida = bengala != null && !bengala.Terminada;
            var enemigo = Enemigo(40f, 0f, false);
            bool caido = Yo.Health.Current < Yo.Health.MaxHealth * 0.7f;
            if (enemigo == null && !encendida) { lanzando = 0f; return false; }
            ulong h = 0;
            if (enemigo != null && Distancia(enemigo.transform.position) < (caido ? SeguroHerido : Seguro)) h |= H.MuyCerca;
            // Una vez que empezo a alzar la pistola la termina: el que se le viene encima ya no la frena.
            if (lanzando > 0f) h &= ~H.MuyCerca;
            if (caido || lanzando > 0f) h |= H.AliadoHerido;
            if (encendida) h |= H.Desplegado;
            if (Reloj >= listaDesde) h |= H.Listo;
            if (enemigo != null && Distancia(enemigo.transform.position) <= Ficha.Alcance && !caido) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "evadiendo"; lanzando = 0f;
                    Ir(Lejos(enemigo.transform.position, 6f), 0.5f, dt, true); return true;
                case 1:
                    Estado = "lanzando_bengala"; Frenar(); Gesticular();
                    lanzando += dt;
                    if (lanzando >= 0.9f) { Encender(); lanzando = 0f; listaDesde = Reloj + 30f; }
                    return true;
                case 2:
                    Estado = "esperando_rescate"; Frenar(); Agacharse(false);
                    if (enemigo != null) Mirar(enemigo.transform.position, dt);
                    return true;
                case 3: Estado = "defendiendose"; Frenar(); Disparar(enemigo, dt); return true;
                case 4:
                    Estado = "alejandose";
                    if (Distancia(enemigo.transform.position) < Ficha.Alcance + 4f) Ir(Lejos(enemigo.transform.position, 6f), 0.5f, dt, true); else Frenar();
                    return true;
            }
            return false;
        }

        void Encender()
        {
            var donde = Yo.transform.position;
            var luz = ObrasDeTropa.Bloque("Bengala", donde + Vector3.up * 2f, new Vector3(0.35f, 0.35f, 0.35f), Tinta.Naranja);
            var humo = ObrasDeTropa.Bloque("Estela", donde + Vector3.up * 1.2f, new Vector3(0.07f, 1.4f, 0.07f), Tinta.Rojo);
            humo.transform.SetParent(luz.transform, true);
            bengala = ObrasDeTropa.Crear("bengala", Yo, donde, 5f, 25f, luz);
            bengala.AlAvanzar = (o, paso) => { if (o.Objeto != null) o.Objeto.transform.position = o.Pos + Vector3.up * Mathf.Min(7f, 2f + o.Edad * 8f); };
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo) continue;
                var d = s.transform.position - donde; d.y = 0f;
                if (s.Team != Yo.Team) { if (d.magnitude <= Marca) ObrasDeTropa.Marcar(s, 1.25f, 15f); }
                else if (d.magnitude <= 60f && s.Brain != null && s.Brain.GoapAcudirA(donde)) bengala.Usos++;
            }
        }
    }

    // Clava el afuste, fija un sector de 90 grados sobre las rutas enemigas y no dispara ni mira fuera de el.
    [ConductaDe(ClaseDeTropa.ArtilleroDeAfuste)]
    public sealed class Conducta_ArtilleroDeAfuste : ConductaDeTipo
    {
        const float Clavado = 1.5f, Lento = 0.5f, MedioAngulo = 45f;
        static readonly AccionGoap[] acciones =
        {
            Acto("arrimar el afuste", 2f).Requiere(H.Desplegado, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("clavar el afuste", 1f).Requiere(H.EnRango).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("barrer el sector", 1f).Requiere(H.Desplegado).Requiere(H.Observado).Produce(H.Hecho),
            Acto("guardar el sector", 2f).Requiere(H.Desplegado).Requiere(H.Observado, false).Produce(H.Hecho),
        };
        const int Cupo = 16;
        readonly Soldier[] frenados = new Soldier[Cupo];
        Obra sector;
        Vector3 rumbo = Vector3.forward;
        float clavando, sinEnemigos;

        bool Dentro(Vector3 p)
        {
            var d = p - sector.Pos; d.y = 0f;
            return d.magnitude <= Ficha.Alcance && Vector3.Angle(rumbo, d) <= MedioAngulo;
        }

        bool Apuntable(Soldier s) => Vivo_(s) && s.Team != Yo.Team && Dentro(s.transform.position) && Ve(s);

        // Rutas: el sector que mas puntos del recorrido previsto de cada enemigo cubre.
        Vector3 ElegirSector()
        {
            var todos = ActorRegistry.All; Vector3 mejor = Yo.transform.forward; int nota = 0;
            for (int k = 0; k < 8; k++)
            {
                var u = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                int puntos = 0;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!Vivo_(s) || s.Team == Yo.Team) continue;
                    for (int m = 0; m <= 10; m++)
                    {
                        var d = s.transform.position + s.transform.forward * (m * 4f) - Yo.transform.position; d.y = 0f;
                        if (d.magnitude <= Ficha.Alcance && Vector3.Angle(u, d) <= MedioAngulo) puntos++;
                    }
                }
                if (puntos > nota) { nota = puntos; mejor = u; }
            }
            mejor.y = 0f;
            return mejor.normalized;
        }

        protected override bool Decidir(float dt)
        {
            var cerca = Enemigo(45f, 0f, false);
            sinEnemigos = cerca == null ? sinEnemigos + dt : 0f;
            bool clavado = sector != null && !sector.Terminada;
            if (cerca == null && (!clavado || sinEnemigos > 3f)) { Levantar(); return false; }
            Soldier blanco = null;
            if (clavado)
            {
                // Barre: cada 0,8 s pasa al siguiente de los que estan dentro.
                var todos = ActorRegistry.All; int dentro = 0;
                for (int i = 0; i < todos.Count; i++) if (Apuntable(todos[i])) dentro++;
                int turno = dentro > 0 ? (int)(Reloj / 0.8f) % dentro : 0;
                for (int i = 0; i < todos.Count && blanco == null; i++) if (Apuntable(todos[i]) && turno-- == 0) blanco = todos[i];
            }
            ulong h = 0;
            if (clavado) h |= H.Desplegado;
            if (cerca != null && Distancia(cerca.transform.position) <= 34f) h |= H.EnRango;
            if (blanco != null) h |= H.Observado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "arrimando"; Yo.Motor.Retenido = false; clavando = 0f; Ir(cerca.transform.position, 30f, dt); return true;
                case 1:
                    Estado = "clavando"; Frenar(); Yo.Motor.Retenido = true; Mirar(cerca.transform.position, dt); Gesticular();
                    clavando += dt;
                    if (clavando >= Clavado) Clavar();
                    return true;
                case 2: Sostener(); Estado = "barriendo_sector"; Disparar(blanco, dt); return true;
                case 3: Sostener(); Estado = "guardando_sector"; Mirar(Yo.transform.position + rumbo * 5f, dt); Apuntar(); return true;
            }
            return false;
        }

        void Sostener() { Frenar(); Yo.Motor.Retenido = true; sector.Restante = 0.5f; }

        void Clavar()
        {
            clavando = 0f;
            rumbo = ElegirSector();
            var marca = new GameObject("Sector_Prohibido");
            var suelo = Yo.transform.position + Vector3.down * (SoldierMotor.PivoteSobrePiso - 0.03f);
            marca.transform.position = suelo;
            marca.transform.rotation = Quaternion.LookRotation(rumbo);
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var u = Quaternion.Euler(0f, lado * MedioAngulo, 0f) * rumbo;
                var linea = ObrasDeTropa.Bloque("Limite", suelo + u * 7f, new Vector3(0.12f, 0.04f, 12f), Tinta.Rojo);
                linea.transform.rotation = Quaternion.LookRotation(u);
                linea.transform.SetParent(marca.transform, true);
            }
            sector = ObrasDeTropa.Crear("sector", Yo, Yo.transform.position, Ficha.Alcance, 0.5f, marca);
            sector.Autor = this;
            sector.AlAvanzar = Frenar_;
            sector.AlTerminar = o => SoltarFrenados();
        }

        // Quien esta en el sector marcha a la mitad.
        void Frenar_(Obra o, float dt)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == o.Bando || s.Motor == null) continue;
                int k = System.Array.IndexOf(frenados, s);
                if (Dentro(s.transform.position))
                {
                    if (k < 0) { k = System.Array.IndexOf(frenados, null); if (k < 0) continue; frenados[k] = s; }
                    s.Motor.FactorDeBuff = Lento;
                }
                else if (k >= 0) { Restituir(s); frenados[k] = null; }
            }
        }

        static void Restituir(Soldier s) { if (s != null && s.Motor != null && Mathf.Approximately(s.Motor.FactorDeBuff, Lento)) s.Motor.FactorDeBuff = 1f; }
        void SoltarFrenados() { for (int k = 0; k < Cupo; k++) { Restituir(frenados[k]); frenados[k] = null; } }

        void Levantar()
        {
            Yo.Motor.Retenido = false; clavando = 0f;
            if (sector != null) { ObrasDeTropa.Retirar(sector); sector = null; }
        }
        public override void AlMorir() => Levantar();
    }

    // No pelea: busca al aliado herido o sin municion y le manda el contenedor por el aire desde lejos.
    [ConductaDe(ClaseDeTropa.LanzadorDeCarga)]
    public sealed class Conducta_LanzadorDeCarga : ConductaDeTipo
    {
        const float Cerca = 17f, Lejano = 30f, Lanzado = 1.5f, Vuelo = 2.2f, Recarga = 20f;
        static readonly AccionGoap[] acciones =
        {
            Acto("guardar distancia", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("acercarse al alcance", 2f).Requiere(H.AliadoHerido).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("catapultar el contenedor", 1f).Requiere(H.AliadoHerido).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Requiere(H.ConCarga).Produce(H.Hecho),
            Acto("recargar a resguardo", 2f).Requiere(H.MuyCerca, false).Requiere(H.ConCarga, false).Produce(H.Hecho),
        };
        Soldier destino;
        float lanzando, cargadoDesde;

        static bool Vacio(Soldier s) => s.Weapon != null && s.Weapon.CurrentAmmo <= 0;

        Soldier Necesitado()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = 0f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 50f) continue;
                float v = (float)s.Health.Current / Mathf.Max(1, s.Health.MaxHealth);
                float n = (v < 0.6f ? 1f - v : 0f) + (Vacio(s) ? 0.5f : 0f);
                if (n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            if (lanzando <= 0f) destino = Necesitado();
            else if (!Vivo_(destino)) { destino = null; lanzando = 0f; }
            var enemigo = Enemigo(45f, 0f, false);
            if (destino == null && (enemigo == null || Distancia(enemigo.transform.position) > 15f)) return false;
            var amenaza = enemigo != null && Distancia(enemigo.transform.position) < 15f ? enemigo : null;
            ulong h = 0;
            float d = destino != null ? Distancia(destino.transform.position) : 99f;
            if (amenaza != null || d < Cerca) h |= H.MuyCerca;
            if (destino != null) h |= H.AliadoHerido;
            if (d <= Lejano) h |= H.EnRango;
            if (Reloj >= cargadoDesde) h |= H.ConCarga;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "despegandose"; lanzando = 0f;
                    Ir(Lejos(amenaza != null ? amenaza.transform.position : destino.transform.position, 6f), 0.5f, dt, true); return true;
                case 1: Estado = "buscando_angulo"; lanzando = 0f; Ir(destino.transform.position, Lejano - 2f, dt, true); return true;
                case 2:
                    // Se planta de espaldas al destino y lo catapulta por encima de la cabeza.
                    Estado = "catapultando"; Frenar(); Mirar(Yo.transform.position * 2f - destino.transform.position, dt); Gesticular();
                    lanzando += dt;
                    if (lanzando >= Lanzado) { Lanzar(destino); lanzando = 0f; cargadoDesde = Reloj + Recarga; }
                    return true;
                case 3: Estado = "cargando"; Frenar(); return true;
            }
            return false;
        }

        void Lanzar(Soldier s)
        {
            var quien = Yo;
            var desde = quien.transform.position + Vector3.up * 1.2f;
            var bulto = ObrasDeTropa.Bloque("Contenedor", desde, new Vector3(0.8f, 0.8f, 0.8f), Tinta.Caqui);
            var tela = ObrasDeTropa.Bloque("Paracaidas", desde + Vector3.up * 1.5f, new Vector3(1.9f, 0.25f, 1.9f), Tinta.Naranja);
            tela.transform.SetParent(bulto.transform, true);
            var o = ObrasDeTropa.Crear("contenedor_vuelo", quien, desde, 1.2f, Vuelo, bulto);
            bool derribado = false;
            o.AlAvanzar = (ob, paso) =>
            {
                var fin = s != null ? s.transform.position : ob.Pos;
                float k = Mathf.Clamp01(ob.Edad / Vuelo);
                var p = Vector3.Lerp(ob.Pos, fin, k) + Vector3.up * (8f * 4f * k * (1f - k));
                if (ob.Objeto != null) ob.Objeto.transform.position = p;
                var balas = Projectile.ActiveInstances;
                for (int i = 0; i < balas.Count; i++)
                    if (balas[i] != null && balas[i].BandoDelDueno != ob.Bando && (balas[i].transform.position - p).sqrMagnitude < ob.Radio * ob.Radio) derribado = true;
                if (derribado) ob.Restante = 0f;
            };
            o.AlTerminar = ob => { if (!derribado) Entregar(ob, s); };
        }

        static void Entregar(Obra vuelo, Soldier s)
        {
            if (!Vivo_(s)) return;
            s.Health.Heal(50);
            if (s.Weapon != null) s.Weapon.RestaurarMunicion(s.Weapon.MagazineSize);
            var lado = s.transform.position + Vector3.right * 1.1f + Vector3.down * (SoldierMotor.PivoteSobrePiso - 0.4f);
            var parapeto = ObrasDeTropa.Bloque("Parapeto", lado, new Vector3(0.5f, 0.8f, 0.8f), Tinta.Caqui, true);
            var bulto = ObrasDeTropa.Crear("entrega_bulto", null, s.transform.position, 1.5f, 30f, parapeto); bulto.Duenio = vuelo.Duenio; bulto.Bando = vuelo.Bando;
        }
    }
}
