using System;
using SP.Combat;
using SP.Core;
using SP.Dominio;

namespace SP.EditorTools
{
    // COH-DOM-01..06 (7.H): reglas puras de Dominio. Cada metodo lanza una excepcion si falla.
    public static partial class ChecksCoherencia
    {
        const TeamId DomJ = TeamId.Player, DomE = TeamId.Enemy;

        // COH-DOM-01
        [Coherencia("COH-DOM-01")]
        public static void Dom01_BanderaSola()
        {
            var m = new Marcador();
            m.FijarDueno(ReglasDeDominio.BanderaA, DomJ);
            DomCerca(m.PuntosPorSegundo(DomJ), 1, "una bandera sin presencia");
            m.Tick(10f);
            DomCerca(m.PuntosExactos(DomJ), 10, "10 s sin presencia");
            m.FijarPresencia(ReglasDeDominio.BanderaA, 1, 0);
            DomCerca(m.PuntosPorSegundo(DomJ), 2, "una bandera con presencia");
            m.Tick(10f);
            DomCerca(m.PuntosExactos(DomJ), 30, "10 s con presencia");
            DomCerca(m.PuntosExactos(DomE), 0, "el rival no suma");
        }

        // COH-DOM-02
        [Coherencia("COH-DOM-02")]
        public static void Dom02_MultiplicadorYCentral()
        {
            int[] orden = { ReglasDeDominio.BanderaA, ReglasDeDominio.BanderaB, ReglasDeDominio.BanderaD, ReglasDeDominio.BanderaE };
            var m = new Marcador();
            float[] mult = { 1f, 1.25f, 1.5f, 1.75f };
            for (int n = 0; n < 4; n++)
            {
                m.FijarDueno(orden[n], DomJ);
                DomCerca(m.PuntosPorSegundo(DomJ), mult[n] * (n + 1), (n + 1) + " banderas");
            }
            m.FijarDueno(ReglasDeDominio.BanderaC, DomJ);
            DomCerca(m.PuntosPorSegundo(DomJ), 2f * 6, "las 5 (C vale 2)");

            var c = new Marcador();
            c.FijarDueno(ReglasDeDominio.BanderaC, DomE);
            DomCerca(c.PuntosPorSegundo(DomE), 2, "C sola");
            c.FijarPresencia(ReglasDeDominio.BanderaC, 0, 2);
            DomCerca(c.PuntosPorSegundo(DomE), 4, "C sola con presencia");
        }

        // COH-DOM-03
        [Coherencia("COH-DOM-03")]
        public static void Dom03_Captura()
        {
            var m = new Marcador();
            var b = m.Banderas[ReglasDeDominio.BanderaB];
            int neutralizadas = 0, capturadas = 0;
            m.Neutralizada += (x, t) => neutralizadas++;
            m.Capturada += (x, t) => capturadas++;

            m.FijarPresencia(b.Id, 1, 0);
            DomCerca(m.PuntosPorSegundo(DomJ), 0, "antes del primer tick");
            m.Tick(7.9f);
            DomExigir(b.Dueno == null && b.Tomando == DomJ, "a los 7,9 s todavia no es de nadie");
            DomCerca(m.PuntosPorSegundo(DomJ), 2, "puntos por tomar");
            m.Tick(0.15f);
            DomExigir(b.Dueno == DomJ && capturadas == 1 && b.Tomando == null, "un soldado toma en 8 s");

            // ventaja 5 topea en 3: 100 / 37,5 = 2,67 s por tramo
            m.FijarPresencia(b.Id, 0, 5);
            m.Tick(2.6f);
            DomExigir(b.Dueno == DomJ && neutralizadas == 0, "primero neutraliza");
            m.Tick(0.15f);
            DomExigir(b.Dueno == null && neutralizadas == 1 && capturadas == 1, "neutral antes de tomar");
            m.Tick(2.65f);
            DomExigir(b.Dueno == DomE && capturadas == 2, "toma con ventaja 3");

            m.FijarPresencia(b.Id, 1, 0);
            m.Tick(2f);
            DomCerca(b.Progreso, 75, "neutralizando");
            m.FijarPresencia(b.Id, 2, 2);
            m.Tick(5f);
            DomExigir(b.Disputada && b.Tomando == null, "disputada");
            DomCerca(b.Progreso, 75, "disputa congelada");
            m.FijarPresencia(b.Id, 0, 0);
            m.Tick(2f);
            DomCerca(b.Progreso, 85, "vuelve 5 %/s al dueno");

            var n = new Marcador();
            var f = n.Banderas[0];
            n.FijarPresencia(0, 1, 0);
            n.Tick(4f);
            n.FijarPresencia(0, 0, 0);
            n.Tick(2f);
            DomCerca(f.Progreso, 40, "neutral vuelve hacia 0");
            n.FijarPresencia(0, 0, 1);   // 40 para borrar lo ajeno (3,2 s) y 100 propios (8 s)
            n.Tick(11.1f);
            DomExigir(f.Dueno == null && f.Aspirante == DomE, "borra el progreso ajeno primero");
            n.Tick(0.15f);
            DomExigir(f.Dueno == DomE, "toma despues de borrar");
        }

        // COH-DOM-04
        [Coherencia("COH-DOM-04")]
        public static void Dom04_IngresosYPremios()
        {
            var m = new Marcador();
            var e = new Economia(m);
            DomExigir(e.Creditos(DomJ) == 200 && e.Creditos(DomE) == 200, "iniciales");
            e.Tick(4.9f);
            DomExigir(e.Creditos(DomJ) == 200, "no paga antes de 5 s");
            e.Tick(0.1f);
            DomExigir(e.Creditos(DomJ) == 210, "base 10");
            m.FijarDueno(ReglasDeDominio.BanderaA, DomJ);
            m.FijarDueno(ReglasDeDominio.BanderaC, DomJ);
            e.Tick(5f);
            DomExigir(e.Creditos(DomJ) == 210 + 10 + 16 + 4, "2 banderas con C");
            int c = e.Creditos(DomJ);
            e.PremiarBaja(DomJ, TipoDeBaja.Infanteria);
            e.PremiarBaja(DomJ, TipoDeBaja.Especial);
            e.PremiarBaja(DomJ, TipoDeBaja.Vehiculo);
            DomExigir(e.Creditos(DomJ) == c + 60, "premios por bajas");

            var m2 = new Marcador();
            var e2 = new Economia(m2);
            m2.FijarDueno(0, DomE);
            m2.FijarPresencia(0, 3, 0);
            m2.Tick(3f);
            DomExigir(e2.Creditos(DomJ) == 220, "neutralizar +20");
            m2.Tick(3f);
            DomExigir(e2.Creditos(DomJ) == 270, "capturar +50");

            var dificil = new Economia(new Marcador(), Economia.FactorDeIngreso(NivelDificultad.Dificil));
            var facil = new Economia(new Marcador(), Economia.FactorDeIngreso(NivelDificultad.Facil));
            dificil.Tick(25f);
            facil.Tick(25f);
            DomExigir(dificil.Creditos(DomE) == 260 && facil.Creditos(DomE) == 240, "dificultad +-20 % al enemigo");
            DomExigir(dificil.Creditos(DomJ) == 250 && facil.Creditos(DomJ) == 250, "el jugador no cambia");
        }

        // COH-DOM-05
        [Coherencia("COH-DOM-05")]
        public static void Dom05_ComprasRechazadas()
        {
            var m = new Marcador();
            var e = new Economia(m);
            var vacia = new ConteoDeTropa();
            DomExigir(e.Comprar(DomJ, TipoDeCompra.Blindado, vacia) == ResultadoDeCompra.SinCreditos && e.Creditos(DomJ) == 200, "sin creditos no cobra");
            DomExigir(e.Comprar(DomJ, TipoDeCompra.Fusilero, new ConteoDeTropa { Soldados = 14 }) == ResultadoDeCompra.TopeDeSoldados, "tope 14");
            DomExigir(e.Comprar(DomJ, TipoDeCompra.VehiculoLigero, new ConteoDeTropa { Soldados = 13 }) == ResultadoDeCompra.TopeDeSoldados, "la tripulacion cuenta");
            DomExigir(e.Comprar(DomJ, TipoDeCompra.VehiculoLigero, new ConteoDeTropa { Vehiculos = 3 }) == ResultadoDeCompra.TopeDeVehiculos, "tope 3");
            DomExigir(e.Comprar(DomJ, TipoDeCompra.Torreta, vacia) == ResultadoDeCompra.SinBanderaPropia, "torreta sin bandera");
            m.FijarDueno(0, DomJ);
            DomExigir(e.Comprar(DomJ, TipoDeCompra.Torreta, new ConteoDeTropa { DelTipo = 2 }) == ResultadoDeCompra.TopeDelTipo, "tope de torretas");
            DomExigir(e.Comprar(DomE, TipoDeCompra.Oficial, new ConteoDeTropa { DelTipo = 1 }) == ResultadoDeCompra.TopeDelTipo, "un solo oficial");
            DomExigir(e.Comprar(DomJ, TipoDeCompra.Dron, vacia) == ResultadoDeCompra.NoDisponibleParaElBando, "especiales solo enemigos");
            DomExigir(e.Comprar(DomJ, TipoDeCompra.Torreta, vacia) == ResultadoDeCompra.Ok && e.Creditos(DomJ) == 50 && e.TotalGastado(DomJ) == 150, "compra valida cobra");
            DomExigir(e.Comprar(DomE, TipoDeCompra.Dron, vacia) == ResultadoDeCompra.Ok && e.Creditos(DomE) == 130, "el enemigo compra especiales");
            for (int i = 0; i < CatalogoDeUnidades.Todos.Count; i++)
                DomExigir((int)CatalogoDeUnidades.Todos[i].Tipo == i, "catalogo en el orden del enum");

            var r = new RescateDeFusilero();
            DomExigir(!r.Tick(7f, 0) && !r.Tick(1f, 1) && !r.Tick(7.9f, 0) && r.Tick(0.1f, 0) && !r.Tick(1f, 0), "fusilero gratis a los 8 s sin tropa");
        }

        // COH-DOM-06
        [Coherencia("COH-DOM-06")]
        public static void Dom06_FinDePartida()
        {
            var meta = new Marcador(100, 600f);
            meta.FijarDueno(0, DomJ);
            meta.Tick(99f);
            DomExigir(meta.Fase == FaseDePartida.EnJuego, "antes de la meta");
            meta.Tick(2f);
            DomExigir(meta.Ganador == DomJ && meta.Motivo == MotivoDeFin.Meta, "meta");
            int congelado = meta.Puntos(DomJ);
            meta.Tick(10f);
            DomExigir(meta.Puntos(DomJ) == congelado, "terminada no suma");

            var tiempo = new Marcador(10000, 20f);
            tiempo.FijarDueno(4, DomE);
            tiempo.Tick(20f);
            DomExigir(tiempo.Ganador == DomE && tiempo.Motivo == MotivoDeFin.Tiempo, "tiempo");

            var total = new Marcador(100000, 600f);
            for (int i = 0; i < 5; i++) total.FijarDueno(i, DomJ);
            total.Tick(29.9f);
            DomExigir(total.Fase == FaseDePartida.EnJuego, "dominio aun no");
            total.Tick(0.2f);
            DomExigir(total.Ganador == DomJ && total.Motivo == MotivoDeFin.DominioTotal, "dominio total 30 s");

            var corte = new Marcador(100000, 600f);
            for (int i = 0; i < 5; i++) corte.FijarDueno(i, DomJ);
            corte.Tick(20f);
            corte.FijarDueno(1, null);
            corte.Tick(1f);
            DomExigir(corte.SegundosDeDominio(DomJ) == 0f, "perder una reinicia la cuenta");

            var subita = new Marcador(10000, 10f);
            subita.FijarDueno(0, DomJ);
            subita.FijarDueno(4, DomE);
            subita.Tick(12f);
            DomExigir(subita.Fase == FaseDePartida.MuerteSubita && subita.Ganador == null, "empate: muerte subita");
            subita.FijarPresencia(1, 0, 1);
            subita.Tick(9f);
            DomExigir(subita.Ganador == DomE && subita.Motivo == MotivoDeFin.MuerteSubita, "gana la proxima captura");

            var corta = Marcador.PartidaCorta();
            DomExigir(corta.Meta == 1200 && corta.Duracion == 360f, "partida corta");
        }

        static void DomExigir(bool ok, string que)
        {
            if (!ok) throw new Exception("Dominio: " + que);
        }

        static void DomCerca(double real, double esperado, string que)
            => DomExigir(Math.Abs(real - esperado) < 0.01, $"{que}: esperado {esperado}, real {real}");
    }
}
