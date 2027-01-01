using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    [ConductaDe(ClaseDeTropa.AmetralladorPesado)]
    public sealed class Conducta_AmetralladorPesado : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("acercarse", 2f).Requiere(H.Enemigo).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("montar", 1f).Requiere(H.Enemigo).Requiere(H.EnRango).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("barrer", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
        };
        Obra tripode;
        float montando;

        protected override bool Decidir(float dt)
        {
            if (Retoma) Levantar();
            var blanco = Enemigo(Ficha.Alcance + 20f);
            if (blanco == null) { Levantar(); return false; }
            ulong h = H.Enemigo;
            if (Distancia(blanco.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            if (tripode != null && !tripode.Terminada) h |= H.Desplegado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "avanzando"; Levantar(); Ir(blanco.transform.position, Ficha.Alcance * 0.85f, dt); return true;
                case 1:
                    Estado = "montando"; Frenar(); Mirar(blanco.transform.position, dt); Gesticular();
                    montando += dt;
                    if (montando >= 2.2f)
                    {
                        tripode = ObrasDeTropa.Crear("tripode", Yo, Yo.transform.position, 1f, 40f);
                        montando = 0f;
                    }
                    return true;
                case 2:
                    Estado = "barriendo"; Frenar();
                    // La rafaga larga desordena la punteria de todo lo que tiene delante.
                    if (Disparar(blanco, dt)) Suprimir(blanco.transform.position);
                    return true;
            }
            return false;
        }

        void Suprimir(Vector3 donde)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && (todos[i].transform.position - donde).sqrMagnitude < 36f)
                    ObrasDeTropa.PonerDispersion(todos[i], 2.2f, 2.5f);
        }

        void Levantar() { montando = 0f; if (tripode != null) { ObrasDeTropa.Retirar(tripode); tripode = null; } }
    }

    [ConductaDe(ClaseDeTropa.Morterista)]
    public sealed class Conducta_Morterista : ConductaDeTipo
    {
        const float Minima = 8f;
        static readonly AccionGoap[] acciones =
        {
            Acto("apartarse", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("arrimarse", 3f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("tirar", 1f).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Produce(H.Hecho),
        };

        // El blanco del mortero es el grupo mas apretado fuera del radio minimo, no el primero que aparece.
        Soldier Grupo()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = 0f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d < Minima || d > Ficha.Alcance + 15f) continue;
                int vecinos = 0;
                for (int j = 0; j < todos.Count; j++)
                    if (Vivo_(todos[j]) && todos[j].Team != Yo.Team && (todos[j].transform.position - s.transform.position).sqrMagnitude < 12f) vecinos++;
                float n = vecinos * 100f - d;
                if (mejor == null || n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var cerca = Enemigo(Minima, 0f, false);
            var lejos = Grupo();
            if (cerca == null && lejos == null) return false;
            ulong h = H.Enemigo;
            if (cerca != null) h |= H.MuyCerca;
            if (lejos != null && Distancia(lejos.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            int acto = Planear(acciones, h, H.Hecho, H.Hecho);
            if (acto == 0) { Estado = "apartandose"; Ir(Lejos(cerca.transform.position, 6f), 0.5f, dt, true); return true; }
            if (lejos == null) { Estado = "esperando"; Frenar(); return true; }
            if (acto == 1) { Estado = "acercandose"; Ir(lejos.transform.position, Ficha.Alcance * 0.9f, dt); return true; }
            Estado = "bombardeando"; Frenar(); Agacharse(false);
            var tubo = ObrasDeTropa.Buscar("mortero", Yo.Id);
            if (tubo == null) tubo = ObrasDeTropa.Crear("mortero", Yo, Yo.transform.position, 1f, 6f);
            tubo.Restante = 6f;
            if (Disparar(lejos.transform.position + Vector3.down * 0.6f, dt)) { var o = ObrasDeTropa.Crear("salva_mortero", Yo, lejos.transform.position, 3.5f, 8f); o.Usos = 1; }
            return true;
        }
    }

    [ConductaDe(ClaseDeTropa.Antitanque)]
    public sealed class Conducta_Antitanque : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("acechar", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("reubicar", 1f).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("tirar", 1f).Requiere(H.EnRango).Requiere(H.Listo).Produce(H.Hecho),
        };
        Vector3 nuevoSitio;
        bool porMoverse;

        // El mas blindado a la vista: la vida maxima manda, no la cercania.
        Soldier Blindado()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; int vida = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > Ficha.Alcance + 20f || s.Health.MaxHealth <= vida) continue;
                mejor = s; vida = s.Health.MaxHealth;
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            // Los vehiculos primero; sin ellos, el soldado que mas aguanta.
            var carro = VehiculoRival(Ficha.Alcance + 20f);
            var presa = carro == null ? Blindado() : null;
            if (carro == null && presa == null) return false;
            var donde = carro != null ? carro.transform.position + Vector3.up * 0.6f : Centro(presa);
            ulong h = 0;
            if (Distancia(donde) <= Ficha.Alcance && Ve(donde, carro != null ? carro.transform : null)) h |= H.EnRango;
            if (!porMoverse) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "acechando"; Ir(donde, Ficha.Alcance * 0.8f, dt); return true;
                case 1:
                    Estado = "reubicandose";
                    if (Ir(nuevoSitio, 0.6f, dt, true)) porMoverse = false;
                    return true;
                case 2:
                    Estado = "apuntando"; Frenar();
                    if (Disparar(donde, dt))
                    {
                        porMoverse = true;
                        var lado = Vector3.Cross(Vector3.up, (donde - Yo.transform.position).normalized);
                        nuevoSitio = Yo.transform.position + lado * ((Arma.Disparos & 1) == 0 ? -6f : 6f);
                        ObrasDeTropa.Crear("estela_cohete", Yo, Yo.transform.position, 1f, 20f);
                    }
                    return true;
            }
            return false;
        }
    }

    [ConductaDe(ClaseDeTropa.GranaderoRotativo)]
    public sealed class Conducta_GranaderoRotativo : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("cerrar distancia", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("salir del cuerpo a cuerpo", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("descarga", 1f).Requiere(H.EnRango).Requiere(H.MuyCerca, false).Produce(H.Hecho),
        };
        const float Reparto = 6f;
        bool alOtro;

        // Una descarga a cada uno: el que este pegado al blanco recibe la siguiente.
        Soldier Vecino(Soldier de)
        {
            var todos = ActorRegistry.All; Soldier mejor = de; float d0 = Reparto * Reparto;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == de || !Vivo_(s) || s.Team != de.Team) continue;
                float d = (s.transform.position - de.transform.position).sqrMagnitude;
                if (d < d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 15f, 0f, false);   // no necesita verlo: tira por encima
            if (blanco == null) return false;
            if (alOtro) blanco = Vecino(blanco);
            float d = Distancia(blanco.transform.position);
            ulong h = 0;
            if (d <= Ficha.Alcance) h |= H.EnRango;
            if (d < 5f) h |= H.MuyCerca;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "cerrando"; Ir(blanco.transform.position, Ficha.Alcance * 0.75f, dt); return true;
                case 1: Estado = "despegandose"; Ir(Lejos(blanco.transform.position, 6f), 0.5f, dt, true); return true;
                case 2:
                    Estado = "descargando"; Frenar();
                    if (Arma.Recargando) { Gesticular(); return true; }
                    if (Disparar(blanco.transform.position + Vector3.down * 0.5f, dt)) { alOtro = !alOtro; ObrasDeTropa.Crear("rafaga40", Yo, blanco.transform.position, 2.4f, 10f); }
                    return true;
            }
            return false;
        }
    }

    [ConductaDe(ClaseDeTropa.ObservadorDeArtilleria)]
    public sealed class Conducta_ObservadorDeArtilleria : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("guardar distancia", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("observar", 2f).Requiere(H.MuyCerca, false).Requiere(H.Listo, false).Produce(H.Hecho),
            Acto("pedir fuego", 1f).Requiere(H.MuyCerca, false).Requiere(H.Listo).Produce(H.Hecho),
        };
        float proximoPedido, pidiendo;

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance, 0f, false);
            if (blanco == null) return false;
            ulong h = 0;
            if (Distancia(blanco.transform.position) < 20f) h |= H.MuyCerca;
            if (Reloj >= proximoPedido) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "alejandose"; pidiendo = 0f; Ir(Lejos(blanco.transform.position, 8f), 0.6f, dt, true); return true;
                case 1: Estado = "observando"; Frenar(); Mirar(blanco.transform.position, dt); Gesticular(); return true;
                case 2:
                    Estado = "pidiendo_fuego"; Frenar(); Mirar(blanco.transform.position, dt); Apuntar();
                    pidiendo += dt;
                    if (pidiendo >= Ficha.Aviso) { pidiendo = 0f; proximoPedido = Reloj + 9f; Salva(blanco.transform.position); }
                    return true;
            }
            return false;
        }

        // Tres obuses que caen 3 s despues, cada medio segundo, alrededor del punto marcado.
        void Salva(Vector3 punto)
        {
            var quien = Yo;
            for (int i = 0; i < 3; i++)
            {
                var donde = punto + new Vector3((i - 1) * 2f, 0f, (i % 2) * 1.5f);
                var marca = ObrasDeTropa.Bloque("Marca_Artilleria", donde + Vector3.down * 0.75f, new Vector3(1.2f, 0.05f, 1.2f), Tinta.Rojo);
                var o = ObrasDeTropa.Crear("salva_artilleria", quien, donde, 3.5f, 3f + i * 0.5f, marca);
                o.AlTerminar = obra =>
                {
                    ObrasDeTropa.Explotar(obra, obra.Pos, obra.Radio, 40);
                    if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.Explosion(obra.Pos, 1.4f);
                };
            }
        }
    }
}
