using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Dominio
{
    public struct ResultadoDeSimulacion
    {
        public TeamId Ganador;
        public MotivoDeFin Motivo;
        public float Segundos;
        public int PuntosJugador, PuntosEnemigo, Compras, Capturas, Bajas;
        public bool Termino;
    }

    // DOMINIO sin escena: el mismo Marcador, Economia y catalogo, con tropas abstractas que caminan y se disparan.
    // Determinista por semilla y con la misma estrategia en los dos bandos; sirve para afinar numeros (no usa la IA real).
    public static class SimulacionDeDominio
    {
        sealed class Tropa
        {
            public TipoDeCompra Tipo;
            public TeamId Bando;
            public Vector3 Posicion, Destino;
            public float Vida, Dps, Alcance, Velocidad, Dano;
            public bool Vehiculo;
            public int Numero;
        }

        const float Paso = 0.5f;

        public static ResultadoDeSimulacion Correr(int semilla, int meta = ReglasDeDominio.MetaNormal, float duracion = ReglasDeDominio.DuracionNormal, float limite = 900f)
        {
            var azar = new System.Random(semilla);
            var marcador = new Marcador(meta, duracion);
            var economia = new Economia(marcador);
            var tropas = new List<Tropa>();
            var pendientes = new List<(float cuando, TeamId bando, TipoDeCompra tipo)>();
            var indices = new int[2];
            var numeros = new int[2];
            var objetivos = new List<int>();
            var r = new ResultadoDeSimulacion();
            marcador.Capturada += (b, t) => r.Capturas++;
            var bandos = new[] { TeamId.Player, TeamId.Enemy };
            foreach (var bando in bandos)
                for (int i = 0; i < DominioDirector.TropaInicialDelRival; i++)
                    Entregar(tropas, bando, TipoDeCompra.Fusilero, numeros, azar);

            float t_ = 0f, relojDeOrdenes = 0f;
            while (marcador.Fase != FaseDePartida.Terminada && t_ < limite)
            {
                t_ += Paso;
                foreach (var bando in bandos)
                {
                    int lado = (int)bando;
                    if (!EstrategiaDeDominio.SiguienteCompra(ref indices[lado],
                            tipo => CatalogoDeUnidades.Validar(tipo, bando, economia.Creditos(bando), Conteo(tropas, pendientes, bando, tipo), marcador.BanderasDe(bando)), out var compra)) continue;
                    if (economia.Comprar(bando, compra, Conteo(tropas, pendientes, bando, compra)) != ResultadoDeCompra.Ok) continue;
                    indices[lado]++;
                    r.Compras++;
                    pendientes.Add((t_ + CatalogoDeUnidades.Item(compra).SegundosDeEntrega, bando, compra));
                }
                for (int i = pendientes.Count - 1; i >= 0; i--)
                {
                    var p = pendientes[i];
                    if (p.cuando > t_) continue;
                    pendientes.RemoveAt(i);
                    if (p.tipo == TipoDeCompra.ApoyoMortero) Mortero(tropas, p.bando, marcador);
                    else Entregar(tropas, p.bando, p.tipo, numeros, azar);
                }

                relojDeOrdenes -= Paso;
                if (relojDeOrdenes <= 0f)
                {
                    relojDeOrdenes = 6f;
                    foreach (var bando in bandos)
                    {
                        EstrategiaDeDominio.Objetivos(bando, marcador.Banderas, MapaDeDominio.Cuartel(bando), objetivos);
                        foreach (var u in tropas)
                            if (u.Bando == bando && u.Velocidad > 0f)
                                u.Destino = MapaDeDominio.Bandera(EstrategiaDeDominio.Destino(bando, u.Numero, objetivos, marcador.Banderas))
                                    + new Vector3((float)azar.NextDouble() * 6f - 3f, 0f, (float)azar.NextDouble() * 6f - 3f);
                    }
                }

                // Disparos simultaneos y despues movimiento de quien no tiene a nadie a tiro.
                foreach (var u in tropas)
                {
                    Tropa blanco = null;
                    float mejor = u.Alcance * u.Alcance;
                    foreach (var o in tropas)
                    {
                        if (o.Bando == u.Bando) continue;
                        float d = (o.Posicion - u.Posicion).sqrMagnitude;
                        if (d <= mejor) { mejor = d; blanco = o; }
                    }
                    if (blanco != null) blanco.Dano += u.Dps * Paso * (0.4f + 1.2f * (float)azar.NextDouble()) * (blanco.Vehiculo && u.Tipo != TipoDeCompra.Asalto && !u.Vehiculo ? 0.4f : 1f);
                    else if (u.Velocidad > 0f) u.Posicion = Vector3.MoveTowards(u.Posicion, u.Destino, u.Velocidad * Paso);
                }
                for (int i = tropas.Count - 1; i >= 0; i--)
                {
                    var u = tropas[i];
                    u.Vida -= u.Dano; u.Dano = 0f;
                    if (u.Vida > 0f) continue;
                    tropas.RemoveAt(i);
                    r.Bajas++;
                    economia.PremiarBaja(ReglasDeDominio.Rival(u.Bando), u.Vehiculo ? TipoDeBaja.Vehiculo : TipoDeBaja.Infanteria);
                }

                foreach (var b in marcador.Banderas)
                {
                    int jugador = 0, enemigo = 0;
                    var centro = MapaDeDominio.Bandera(b.Id);
                    foreach (var u in tropas)
                    {
                        if ((u.Posicion - centro).sqrMagnitude > ReglasDeDominio.RadioDeCaptura * ReglasDeDominio.RadioDeCaptura) continue;
                        int peso = u.Vehiculo ? ReglasDeDominio.PresenciaVehiculo : ReglasDeDominio.PresenciaSoldado;
                        if (u.Bando == TeamId.Player) jugador += peso; else enemigo += peso;
                    }
                    marcador.FijarPresencia(b.Id, jugador, enemigo);
                }
                marcador.Tick(Paso);
                economia.Tick(Paso);
            }
            r.Termino = marcador.Fase == FaseDePartida.Terminada;
            r.Ganador = marcador.Ganador ?? TeamId.Player;
            r.Motivo = marcador.Motivo;
            r.Segundos = t_;
            r.PuntosJugador = marcador.Puntos(TeamId.Player);
            r.PuntosEnemigo = marcador.Puntos(TeamId.Enemy);
            return r;
        }

        static void Entregar(List<Tropa> tropas, TeamId bando, TipoDeCompra tipo, int[] numeros, System.Random azar)
        {
            var item = CatalogoDeUnidades.Item(tipo);
            var u = new Tropa { Tipo = tipo, Bando = bando, Vida = 150f, Dps = 16f, Alcance = 16f, Velocidad = 3.2f, Numero = numeros[(int)bando]++ };
            switch (tipo)
            {
                case TipoDeCompra.Asalto: u.Dps = 24f; u.Alcance = 14f; break;
                case TipoDeCompra.Medico: u.Dps = 12f; break;
                case TipoDeCompra.Francotirador: u.Dps = 20f; u.Alcance = 30f; u.Velocidad = 2.8f; break;
                case TipoDeCompra.Torreta: u.Vida = 250f; u.Dps = 30f; u.Alcance = 25f; u.Velocidad = 0f; break;
                case TipoDeCompra.VehiculoLigero: u.Vehiculo = true; u.Vida = TiendaDeUnidades.VidaDeLigero * 2.5f; u.Dps = 28f; u.Alcance = 20f; u.Velocidad = 8f; break;
                case TipoDeCompra.Blindado: u.Vehiculo = true; u.Vida = TiendaDeUnidades.VidaDeBlindado * 3f; u.Dps = 45f; u.Alcance = 24f; u.Velocidad = 5f; break;
            }
            var entrega = MapaDeDominio.Cuartel(bando) + new Vector3((float)azar.NextDouble() * 10f - 5f, 0f, 0f);
            if (item.Categoria == CategoriaDeCompra.Torreta) entrega = MapaDeDominio.Bandera(bando == TeamId.Player ? ReglasDeDominio.BanderaA : ReglasDeDominio.BanderaE);
            u.Posicion = u.Destino = entrega;
            tropas.Add(u);
        }

        static void Mortero(List<Tropa> tropas, TeamId bando, Marcador marcador)
        {
            var objetivos = new List<int>();
            EstrategiaDeDominio.Objetivos(bando, marcador.Banderas, MapaDeDominio.Cuartel(bando), objetivos);
            var punto = MapaDeDominio.Bandera(objetivos[0]);
            foreach (var u in tropas)
                if (u.Bando != bando && (u.Posicion - punto).sqrMagnitude <= TiendaDeUnidades.RadioDeMortero * TiendaDeUnidades.RadioDeMortero)
                    u.Dano += TiendaDeUnidades.DanoDeMortero;
        }

        static ConteoDeTropa Conteo(List<Tropa> tropas, List<(float cuando, TeamId bando, TipoDeCompra tipo)> pendientes, TeamId bando, TipoDeCompra tipo)
        {
            var c = new ConteoDeTropa();
            foreach (var u in tropas)
            {
                if (u.Bando != bando) continue;
                if (u.Vehiculo) { c.Vehiculos++; c.Soldados += CatalogoDeUnidades.TripulantesPorVehiculo; }
                else if (u.Tipo != TipoDeCompra.Torreta) c.Soldados++;
                if (u.Tipo == tipo) c.DelTipo++;
            }
            foreach (var p in pendientes)
            {
                if (p.bando != bando) continue;
                var it = CatalogoDeUnidades.Item(p.tipo);
                c.Soldados += it.CupoDeSoldados;
                c.Vehiculos += it.CupoDeVehiculos;
                if (p.tipo == tipo) c.DelTipo++;
            }
            return c;
        }
    }
}
