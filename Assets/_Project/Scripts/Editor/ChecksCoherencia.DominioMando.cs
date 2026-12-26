using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Efectos;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-DOM-14..18 (P5.4, P5.5, P5.6) y COH-EFX-33..35 (P5.7): sin modo Play, con tropa y tienda de mentira.
    public static partial class ChecksCoherencia
    {
        sealed class UnidadFalsa : ITropaDeDominio
        {
            public int Id { get; set; }
            public TeamId Bando { get; set; }
            public Vector3 Posicion { get; set; }
            public bool Viva { get; set; } = true;
            public bool Libre { get; set; } = true;
            public bool EsVehiculo { get; set; }
            public Vector3? Destino;
            public float SinOrden;
            public bool Ociosa => !Destino.HasValue;
            public void MoverA(Vector3 punto) { Destino = punto; SinOrden = 0f; }
            public void Seguir(Soldier lider, Vector3 punto) => MoverA(punto);

            // Camina; al llegar queda sin orden.
            public void Avanzar(float dt)
            {
                if (!Destino.HasValue) { SinOrden += dt; return; }
                Posicion = Vector3.MoveTowards(Posicion, Destino.Value, 5f * dt);
                if ((Posicion - Destino.Value).sqrMagnitude < 0.01f) Destino = null;
            }
        }

        // Compra con la Economia real y entrega en el acto en el cuartel.
        sealed class TiendaFalsa : ITiendaDeDominio
        {
            public readonly List<UnidadFalsa> Unidades = new List<UnidadFalsa>();
            public Economia Economia;
            public int Compradas, MaxSoldados, MaxVehiculos;
            readonly Dictionary<TipoDeCompra, int> porTipo = new Dictionary<TipoDeCompra, int>();
            int proximo = 100;

            public UnidadFalsa Sumar(TeamId bando, Vector3 en, bool vehiculo = false)
            {
                var u = new UnidadFalsa { Id = vehiculo ? -proximo++ : proximo++, Bando = bando, Posicion = en, EsVehiculo = vehiculo };
                Unidades.Add(u);
                return u;
            }

            public ConteoDeTropa Contar(TeamId bando, TipoDeCompra tipo)
            {
                var c = new ConteoDeTropa();
                foreach (var u in Unidades)
                    if (u.Viva && u.Bando == bando) { if (u.EsVehiculo) { c.Vehiculos++; c.Soldados += 2; } else c.Soldados++; }
                porTipo.TryGetValue(tipo, out c.DelTipo);
                return c;
            }

            public ResultadoDeCompra Comprar(TeamId bando, TipoDeCompra tipo, Vector3 punto)
            {
                var r = Economia.Comprar(bando, tipo, Contar(bando, tipo));
                if (r != ResultadoDeCompra.Ok) return r;
                Compradas++;
                porTipo.TryGetValue(tipo, out var n);
                porTipo[tipo] = n + 1;
                var item = CatalogoDeUnidades.Item(tipo);
                if (item.CupoDeSoldados > 0 || item.CupoDeVehiculos > 0) Sumar(bando, new Vector3(0f, 0f, 70f), item.CupoDeVehiculos > 0);
                var c = Contar(bando, tipo);
                MaxSoldados = Math.Max(MaxSoldados, c.Soldados);
                MaxVehiculos = Math.Max(MaxVehiculos, c.Vehiculos);
                return r;
            }

            public IReadOnlyList<ITropaDeDominio> Tropa(TeamId bando) => Unidades.FindAll(u => u.Viva && u.Bando == bando).ToArray();
        }

        static Vector3[] BanderasDePrueba() => new[] { new Vector3(0, 0, -50), new Vector3(-50, 0, 0), Vector3.zero, new Vector3(50, 0, 0), new Vector3(0, 0, 50) };

        static float Plano(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

        sealed class Objetos : IDisposable
        {
            public readonly List<GameObject> Lista = new List<GameObject>();
            public T Nuevo<T>() where T : Component
            {
                var go = new GameObject(typeof(T).Name + "DePrueba");
                Lista.Add(go);
                return go.AddComponent<T>();
            }
            public void Dispose() { foreach (var go in Lista) UnityEngine.Object.DestroyImmediate(go); }
        }

        [Coherencia("COH-DOM-14")]
        public static string Dom14_TodosALaBandera()
        {
            using var o = new Objetos();
            var t = new TiendaFalsa();
            var banderas = BanderasDePrueba();
            for (int i = 0; i < 12; i++) t.Sumar(TeamId.Player, new Vector3(i * 2 - 12, 0, -60));
            t.Sumar(TeamId.Player, new Vector3(10, 0, -60), true);
            var montado = t.Sumar(TeamId.Player, Vector3.zero);
            montado.Libre = false;
            var mando = o.Nuevo<MandoDeDominio>();
            mando.Configurar(TeamId.Player, banderas, t, () => t.Tropa(TeamId.Player), () => null);
            if (mando.TodosABandera(ReglasDeDominio.BanderaB) != 13) return "no ordeno a las 13 libres";
            for (int paso = 0; paso < 400; paso++)
            {
                // Una unidad pierde la orden a mitad de camino (combate): el mando la repite.
                if (paso == 40) t.Unidades[0].Destino = null;
                foreach (var u in t.Unidades) if (u.Libre) u.Avanzar(0.1f);
                mando.Tick(0.1f);
            }
            foreach (var u in t.Unidades)
                if (u.Libre && Plano(u.Posicion, banderas[1]) > ReglasDeDominio.RadioDeCaptura) return $"la unidad {u.Id} quedo a {Plano(u.Posicion, banderas[1]):F1} m";
            return montado.Destino.HasValue ? "ordeno a una montada" : null;
        }

        [Coherencia("COH-DOM-15")]
        public static string Dom15_Grupos()
        {
            using var o = new Objetos();
            var m = new Marcador();
            var t = new TiendaFalsa { Economia = new Economia(m) };
            var a = t.Sumar(TeamId.Player, Vector3.zero);
            var b = t.Sumar(TeamId.Player, Vector3.right);
            var mando = o.Nuevo<MandoDeDominio>();
            mando.Configurar(TeamId.Player, BanderasDePrueba(), t, () => t.Tropa(TeamId.Player), () => null);
            if (mando.Grupo(4).Count != 0) return "la escuadra inicial entro en la reserva";
            mando.AsignarGrupo(1, a.Id);
            mando.AsignarGrupo(1, b.Id);
            if (mando.ComprarYEnviar(TipoDeCompra.Fusilero, ReglasDeDominio.BanderaD) != ResultadoDeCompra.Ok) return "no compro";
            mando.Tick(1f);
            var nueva = t.Unidades[2];
            if (mando.Grupo(4).Count != 1 || mando.Grupo(4)[0] != nueva.Id) return "el recluta no entro en el grupo 4";
            if (!nueva.Destino.HasValue || Plano(nueva.Destino.Value, BanderasDePrueba()[3]) > 1f) return "el recluta no fue a su bandera";
            a.Viva = false;
            mando.ComprarYEnviar(TipoDeCompra.Asalto, -1);
            mando.Tick(1f);
            if (mando.Grupo(1).Count != 1 || mando.Grupo(1)[0] != b.Id) return "el grupo 1 no sobrevive a la baja";
            if (mando.Grupo(4).Count != 2) return "el segundo recluta no esta en la reserva";
            return mando.GrupoABandera(1, 0) == 1 ? null : "la orden de grupo no llega a sus miembros";
        }

        [Coherencia("COH-DOM-16")]
        public static List<string> Dom16_ComandanteGasta()
        {
            var fallas = new List<string>();
            foreach (NivelDificultad dificultad in Enum.GetValues(typeof(NivelDificultad)))
                foreach (int propias in new[] { 1, 3 })
                {
                    using var o = new Objetos();
                    var m = new Marcador();
                    for (int i = 0; i < propias; i++) m.FijarDueno(ReglasDeDominio.BanderaE - i, TeamId.Enemy);
                    var e = new Economia(m, Economia.FactorDeIngreso(dificultad));
                    var t = new TiendaFalsa { Economia = e };
                    var ia = o.Nuevo<ComandanteIA>();
                    ia.Configurar(TeamId.Enemy, m, e, BanderasDePrueba(), t, dificultad, () => t.Tropa(TeamId.Enemy));
                    for (int paso = 0; paso < 1800; paso++) { m.Tick(0.1f); e.Tick(0.1f); ia.Tick(0.1f); }
                    string caso = dificultad + " con " + propias + " banderas: ";
                    int gastado = e.TotalGastado(TeamId.Enemy), ingreso = e.TotalIngresado(TeamId.Enemy);
                    if (gastado < 0.8f * ingreso) fallas.Add(caso + "gasto " + gastado + " de " + ingreso);
                    if (t.MaxSoldados > CatalogoDeUnidades.TopeDeSoldados || t.MaxVehiculos > CatalogoDeUnidades.TopeDeVehiculos) fallas.Add(caso + "supero los topes");
                    if (t.MaxVehiculos == 0) fallas.Add(caso + "nunca compro vehiculos");
                }
            return fallas;
        }

        [Coherencia("COH-DOM-17")]
        public static string Dom17_NadieSinOrden()
        {
            using var o = new Objetos();
            // Sin meta ni reloj y con la A siempre del jugador (sin dominio total): la partida no termina durante la prueba.
            var m = new Marcador(int.MaxValue, 100000f);
            m.FijarDueno(ReglasDeDominio.BanderaE, TeamId.Enemy);
            m.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);
            var e = new Economia(m);
            var t = new TiendaFalsa { Economia = e };
            var banderas = BanderasDePrueba();
            var ia = o.Nuevo<ComandanteIA>();
            ia.Configurar(TeamId.Enemy, m, e, banderas, t, NivelDificultad.Medio, () => t.Tropa(TeamId.Enemy));
            float peor = 0f;
            bool ataco = false, defendio = false;
            for (int paso = 0; paso < 2400; paso++)
            {
                for (int i = 0; i < banderas.Length; i++)
                {
                    int enemigos = 0;
                    foreach (var u in t.Unidades) if (Plano(u.Posicion, banderas[i]) <= ReglasDeDominio.RadioDeCaptura) enemigos++;
                    // A los 150 s el jugador entra en la E.
                    int jugador = i == ReglasDeDominio.BanderaA ? 40 : i == ReglasDeDominio.BanderaE && paso > 1500 ? 1 : 0;
                    m.FijarPresencia(i, jugador, enemigos);
                }
                m.Tick(0.1f); e.Tick(0.1f); ia.Tick(0.1f);
                foreach (var u in t.Unidades) { u.Avanzar(0.1f); peor = Mathf.Max(peor, u.SinOrden); }
                if (m.BanderasDe(TeamId.Enemy) >= 2) ataco = true;
                if (paso > 1600) foreach (var esc in ia.Escuadras) if (esc.Objetivo == ReglasDeDominio.BanderaE) defendio = true;
            }
            if (peor > 10f) return $"una unidad estuvo {peor:F1} s sin orden";
            if (!ataco) return "no tomo ninguna bandera";
            foreach (var esc in ia.Escuadras) if (esc.Miembros.Count > ComandanteIA.TamanoDeEscuadra) return "escuadra de " + esc.Miembros.Count;
            return defendio ? null : "no defiende lo disputado";
        }

        [Coherencia("COH-DOM-18")]
        public static List<string> Dom18_Hud()
        {
            var fallas = new List<string>();
            using var o = new Objetos();
            var m = new Marcador();
            var e = new Economia(m);
            var t = new TiendaFalsa { Economia = e };
            var mando = o.Nuevo<MandoDeDominio>();
            mando.Configurar(TeamId.Player, BanderasDePrueba(), t, () => t.Tropa(TeamId.Player), () => null);
            var hud = o.Nuevo<DominioHud>();
            hud.Configurar(TeamId.Player, m, e, BanderasDePrueba(), t, mando);
            hud.AbrirTienda(true);
            var pantalla = new Rect(Vector2.zero, DominioHud.Referencia);
            foreach (RectTransform hijo in hud.Raiz) RevisarDentro(hijo, pantalla, fallas);

            var neutral = hud.ColorDeBandera(2);
            m.FijarDueno(ReglasDeDominio.BanderaC, TeamId.Player);
            for (int i = 0; i < 100; i++) { m.Tick(0.1f); e.Tick(0.1f); }
            hud.Tick(0.5f);
            if (hud.ColorDeBandera(2) == neutral) fallas.Add("la bandera C no cambia de color");
            if (!hud.TextoPuntos(TeamId.Player).StartsWith(m.Puntos(TeamId.Player) + " ")) fallas.Add("puntaje viejo: " + hud.TextoPuntos(TeamId.Player));
            if (!hud.TextoCreditos.Contains(e.Creditos(TeamId.Player).ToString())) fallas.Add("creditos viejos: " + hud.TextoCreditos);

            hud.FijarDestino(1);
            hud.Comprar(TipoDeCompra.Fusilero);
            if (t.Compradas != 1 || hud.UltimoSonido != SP.Presentation.SfxKind.CompraHecha) fallas.Add("la compra no llega a la tienda");
            hud.Comprar(TipoDeCompra.Blindado);
            if (hud.UltimoSonido != SP.Presentation.SfxKind.CompraRechazada || hud.TextoAviso != "CREDITOS INSUFICIENTES") fallas.Add("sin aviso de rechazo: " + hud.TextoAviso);
            for (int i = 0; i < 5; i++) m.FijarDueno(i, TeamId.Player);
            m.Tick(ReglasDeDominio.SegundosDeDominioTotal + 1f);
            if (!hud.ResultadoVisible || hud.UltimoSonido != SP.Presentation.SfxKind.VictoriaDominio) fallas.Add("sin cartel de victoria");
            return fallas;
        }

        // Todos los anclajes del HUD son de un punto: el rectangulo se calcula sobre el del padre, sin depender de la pantalla.
        static void RevisarDentro(RectTransform rt, Rect padre, List<string> fallas)
        {
            var ancla = padre.min + Vector2.Scale(rt.anchorMin, padre.size);
            var r = new Rect(ancla + rt.anchoredPosition - Vector2.Scale(rt.pivot, rt.sizeDelta), rt.sizeDelta);
            if (r.width > 0f && (r.xMin < padre.xMin - 0.5f || r.yMin < padre.yMin - 0.5f || r.xMax > padre.xMax + 0.5f || r.yMax > padre.yMax + 0.5f))
                fallas.Add($"{rt.parent.name}/{rt.name} se sale: {r}");
            foreach (RectTransform hijo in rt) RevisarDentro(hijo, r, fallas);
        }

        [Coherencia("COH-EFX-33")]
        public static string Efx33_Marcadores()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB33_Marcadores>();
            CB33_Marcadores.Orden(TipoDeOrden.Atacar, Vector3.zero);
            if (efecto.Instancias != 1 || efecto.UltimoColor != PaletaDeCampo.Enemigo) return "la orden no deja marca roja";
            for (int i = 0; i < 80; i++) CB33_Marcadores.Ruta(Vector3.zero, new Vector3(i % 10, 0f, i / 10), TipoDeOrden.Mover);
            if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
            banco.Correr(CB33_Marcadores.Segundos + 0.3f);
            if (efecto.Instancias != 0) return "las marcas no se van";
            return banco.Apagado("CB-33");
        }

        [Coherencia("COH-EFX-34")]
        public static string Efx34_Bandera()
        {
            CB34_Bandera.Olvidar();
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB34_Bandera>();
            var mastil = banco.Objeto(new Vector3(3f, 0f, 3f)).transform;
            CB34_Bandera.Crear(mastil, 0);
            CB34_Bandera.Crear(mastil, 0);
            if (efecto.Instancias != 1) return "banderas " + efecto.Instancias;
            CB34_Bandera.Estado(0, TeamId.Enemy, 0.5f);
            banco.Correr(0.5f);
            if (efecto.ColorDeBandera(0) != PaletaDeCampo.Enemigo || !Mathf.Approximately(efecto.AvanceDeBandera(0), 0.5f)) return "no refleja el estado";
            var error = banco.Apagado("CB-34");
            CB34_Bandera.Olvidar();
            return error;
        }

        [Coherencia("COH-EFX-35")]
        public static string Efx35_Refuerzos()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB35_Refuerzos>();
            CB35_Refuerzos.Entregar(Vector3.zero, TipoDeRefuerzo.Soldados);
            CB35_Refuerzos.Entregar(Vector3.right * 5f, TipoDeRefuerzo.Blindado, TeamId.Enemy);
            if (efecto.Instancias != 2) return "entregas " + efecto.Instancias;
            banco.Correr(CB35_Refuerzos.SegundosDeCaida + 0.3f);
            if (efecto.Aterrizajes != 1) return "el paracaidas no aterriza (" + efecto.Aterrizajes + ")";
            banco.Correr(CB35_Refuerzos.Segundos);
            if (efecto.Instancias != 0) return "las entregas no terminan";
            return banco.Apagado("CB-35");
        }
    }
}
