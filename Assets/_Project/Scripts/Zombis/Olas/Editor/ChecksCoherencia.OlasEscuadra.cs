using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Bestiario;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Red;
using SP.Tropa;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // OLA-ESC-*: las arenas de olas con la escuadra y el motor de la campana (OlasDirector). La caida de 10 s jugada en Play en las tres
    // arenas es UNI-CAIDA-PLAY-OLAS; el poligono y el bestiario jugados, los tutoriales jugados (JugarTutoriales).
    public static partial class ChecksCoherencia
    {
        static List<string> OlasConEscuadra(System.Action<ArenaDeOlas, MandoDeOlas, List<string>> prueba, string id = "Estacion")
        {
            var f = new List<string>();
            Sesion.Reiniciar(); ActorRegistry.Clear();
            var a = BuilderZombiOlas.Armar(id).Arena;
            a.ClaveDeRecord = AutoPartidaOlas.ClaveDeRecord;
            RecordDeOlas.Borrar(id, a.ClaveDeRecord);
            var aliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            bool reservas = WeaponHolder.ReservasActivas;
            try
            {
                Infectado.ComoSoldados = true;
                var mando = new MandoDeOlas(a);
                a.Reparto = (arena, i) =>
                {
                    var s = FabricaDeSoldados.Crear(new PedidoDeSoldado
                    {
                        Prefab = aliado, Padre = arena.transform, Nombre = "Soldado_" + (i + 1) + "_" + NivelZombi.Nombres[i], Bando = TeamId.Player,
                        Clase = OlasDirector.Clases[i], Vida = SupervivienteZombi.VidaMaxima, Punto = arena.Salidas[i].position, Rumbo = Quaternion.identity, RadioDeMalla = 1f,
                        Vision = OlasDirector.VistaDeCompanero, Ataque = OlasDirector.AlcanceDeCompanero,
                    });
                    var z = s.gameObject.AddComponent<SupervivienteZombi>();
                    z.Jugador = i; z.Nombre = NivelZombi.Nombres[i];
                    z.CargadoresDeMas = WeaponHolder.CargadoresDeReserva;   // como OlasDirector
                    z.Encarnar(s);
                    OlasDirector.AjustarArma(s);
                    z.Teletransportar(arena.Salidas[i].position);
                    return z;
                };
                // El puesto 0 hace de persona que no toca nada; el resto, los companeros de verdad.
                a.Manejo = (i, bot, dt) => i == 0 ? new ComandoDeJugador { Rumbo = a.Supervivientes[0].transform.eulerAngles.y } : mando.Companero(i, a.Supervivientes[i], dt);
                a.Preparar(7);
                prueba(a, mando, f);
            }
            finally
            {
                Infectado.ComoSoldados = false;
                WeaponHolder.ReservasActivas = reservas;
                BestiarioPoligono.Ficha = null;
                a.Desarmar();
                Infectado.Vivos.Clear();
                Sesion.Reiniciar(); ActorRegistry.Clear();
                RecordDeOlas.Borrar(id, AutoPartidaOlas.ClaveDeRecord);
            }
            return f;
        }

        // El arma de las arenas rinde como el fusil de las olas de siempre (34 de dano cada 0,12 s) y el ajuste es del soldado de la
        // arena: uno recien salido de la fabrica, como los de la campana y Sal Negra, queda sin tocar.
        [Coherencia("OLA-ESC-FUSIL")]
        static List<string> OlaEscFusil() => OlasConEscuadra((a, m, f) =>
        {
            var fusil = WeaponCatalog.Get(WeaponKind.Rifle);
            if (Mathf.RoundToInt(fusil.Damage * OlasDirector.DanoDeArena) != SupervivienteZombi.DanoPorTiro)
                f.Add($"el fusil de la arena da {fusil.Damage * OlasDirector.DanoDeArena:0.0} de dano y el de las olas daba {SupervivienteZombi.DanoPorTiro}");
            if (Mathf.Abs(fusil.Cooldown * OlasDirector.CadenciaDeArena - SupervivienteZombi.Cadencia) > 0.001f)
                f.Add($"el fusil de la arena tira cada {fusil.Cooldown * OlasDirector.CadenciaDeArena:0.000} s y el de las olas cada {SupervivienteZombi.Cadencia:0.000} s");
            for (int i = 0; i < a.Supervivientes.Count; i++)
            {
                var w = a.Supervivientes[i].Cuerpo != null ? a.Supervivientes[i].Cuerpo.Weapon : null;
                if (w == null) { f.Add($"el puesto {i} no tiene arma"); continue; }
                if (w.MultiplicadorDeDano != OlasDirector.DanoDeArena || w.MultiplicadorDeCadencia != OlasDirector.CadenciaDeArena || w.MultiplicadorDeModo != OlasDirector.ConoDeArena)
                    f.Add($"el puesto {i} no lleva el arma de la arena (dano x{w.MultiplicadorDeDano:0.00}, cadencia x{w.MultiplicadorDeCadencia:0.00}, cono x{w.MultiplicadorDeModo:0.00})");
            }
            var aliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            var otro = FabricaDeSoldados.Crear(new PedidoDeSoldado
            {
                Prefab = aliado, Padre = a.transform, Nombre = "Soldado_de_campana", Bando = TeamId.Player, Clase = ClaseDeTropa.Fusilero,
                Vida = 100, Punto = a.Salidas[0].position + Vector3.right * 3f, Rumbo = Quaternion.identity, RadioDeMalla = 1f,
            });
            if (otro.Weapon.MultiplicadorDeDano != 1f || otro.Weapon.MultiplicadorDeCadencia != 1f || otro.Weapon.MultiplicadorDeModo != 1f)
                f.Add("un soldado de la fabrica sale con el arma ya ajustada: el ajuste de la arena se filtro a los demas modos");
        });

        // Una bala del arma del soldado, tirada como la tira quien maneja (desde los ojos, al blanco), le pega al infectado que tiene
        // delante a cualquier distancia. Mide el defecto de las arenas: un infectado a 2 m, a la vista, y las balas al piso de atras.
        [Coherencia("OLA-ESC-BALA-CERCA")]
        static List<string> OlaEscBalaCerca() => OlasConEscuadra((a, m, f) =>
        {
            var (pool, objetos) = MilPool();
            try
            {
                var yo = a.Supervivientes[0];
                var w = yo.Cuerpo.Weapon;
                w.SetPool(pool);
                var fallas = new List<string>();
                int tiros = 0;
                var inf = a.Horda.Aparecer(yo.transform.position + Vector3.forward * 5f);
                foreach (float dt in new[] { 1f / 24f, 1f / 60f })
                    for (float d = 0.8f; d <= 12.01f; d += d < 3f ? 0.1f : 1.5f)
                    {
                        inf.Aparecer(yo.transform.position + Vector3.forward * d);   // el mismo, sano, a otra distancia
                        yo.Cuerpo.transform.rotation = Quaternion.identity;
                        Vector3 ojos = yo.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos;
                        Vector3 dir = (inf.transform.position + Vector3.up * inf.AlturaDeBlanco - ojos).normalized;
                        for (int i = 0; i < 40; i++) w.Tick(0.1f);   // enfria y cierra el cono
                        int antes = Projectile.SerieDeImpactosEnSoldado;
                        if (!w.TryFire(ojos, dir, 0f, ojos + dir * 0.4f)) { f.Add("el arma no disparo"); return; }
                        tiros++;
                        for (int k = 0; k < 6; k++)
                        {
                            SpatialGrid.Rebuild(); Physics.SyncTransforms();
                            foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) p.Tick(dt);
                        }
                        if (Projectile.SerieDeImpactosEnSoldado == antes || Projectile.UltimoSoldadoImpactado != inf.Anfitrion) fallas.Add($"{d:0.0} m a {1f / dt:0} cuadros");
                        foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) p.Tick(5f);   // la que erro, que termine
                    }
                if (fallas.Count > 0) f.Add($"{fallas.Count} de {tiros} balas pasaron de largo de un infectado que estaba delante: {string.Join(", ", fallas.Take(12))}");
            }
            finally
            {
                Projectile.ActiveInstances.Clear();
                SP.Presentation.DecalPool.ClearAll();
                foreach (var o in objetos) Object.DestroyImmediate(o);
                ProjectilePool.ReiniciarActivo();
            }
        });

        // El blanco del infectado (su soldado interno) esta siempre donde esta su cuerpo: lo que la campana le mueva a el (el empuje de una
        // explosion) se lo lleva el infectado, y un corrimiento viejo o imposible se descarta. Medido antes del arreglo: blancos a 10 m del cuerpo.
        [Coherencia("OLA-ESC-BLANCO")]
        static List<string> OlaEscBlanco() => OlasConEscuadra((a, m, f) =>
        {
            var yo = a.Supervivientes[0];
            var inf = a.Horda.Aparecer(yo.transform.position + Vector3.forward * 6f);
            var sitio = Vector3.up * SoldierMotor.PivoteSobrePiso;
            float Suelto() => (inf.Anfitrion.transform.position - (inf.transform.position + sitio)).magnitude;
            if (Suelto() > 0.01f) f.Add($"recien aparecido el blanco esta a {Suelto():0.00} m del cuerpo");
            // Empuje de una explosion: la campana corre al soldado interno 2 m; el paso de la horda se lo pasa al infectado.
            var antes = inf.transform.position;
            inf.Anfitrion.transform.position += Vector3.right * 2f;
            a.Horda.Paso(0.02f);
            if (Suelto() > 0.01f) f.Add($"tras un empuje de 2 m el blanco queda a {Suelto():0.00} m del cuerpo");
            float corrido = Vector3.Dot(inf.transform.position - antes, Vector3.right);
            if (corrido < 1.5f || corrido > 2.5f) f.Add($"el empuje de 2 m corrio al infectado {corrido:0.00} m (se esperaban unos 2)");
            // Un corrimiento imposible (el cuerpo que volo, el resto de una vida anterior): vuelve el blanco, el infectado no se teletransporta.
            antes = inf.transform.position;
            inf.Anfitrion.transform.position += new Vector3(9f, 3f, -4f);
            a.Horda.Paso(0.02f);
            if (Suelto() > 0.01f) f.Add($"tras un corrimiento de 10 m el blanco queda a {Suelto():0.00} m del cuerpo");
            if ((inf.transform.position - antes).magnitude > 1f) f.Add($"un corrimiento de 10 m del blanco teletransporto al infectado {(inf.transform.position - antes).magnitude:0.0} m");
            // El que vuelve de la reserva no trae el corrimiento de antes.
            inf.Anfitrion.transform.position += Vector3.forward * 7f;
            inf.Aparecer(yo.transform.position + Vector3.back * 5f);
            if (Suelto() > 0.01f) f.Add($"al reaparecer el blanco queda a {Suelto():0.00} m del cuerpo");
            if ((inf.transform.position - (yo.transform.position + Vector3.back * 5f)).magnitude > 0.01f) f.Add("al reaparecer el infectado no queda donde se lo puso");
        });

        // Los cuatro son soldados de la fabrica (los mismos de la campana y de Sal Negra) y los infectados son rivales para sus armas.
        [Coherencia("OLA-ESC-SOLDADOS")]
        static List<string> OlaEscSoldados()
        {
            var f = new List<string>();
            foreach (var id in MenuDeOlas.Arenas)
                f.AddRange(OlasConEscuadra((a, m, g) =>
                {
                    for (int i = 0; i < ArenaDeOlas.Jugadores; i++)
                    {
                        var s = a.Supervivientes[i];
                        if (!s.EsSoldado || s.Salud != s.Cuerpo.Health) { g.Add($"{id}: {s.Nombre} no es un soldado"); continue; }
                        if (s.Cuerpo.Clase != OlasDirector.Clases[i]) g.Add($"{id}: {s.Nombre} es {s.Cuerpo.Clase}");
                        if (s.GetComponent<CharacterController>() != null || s.GetComponent<CuerpoDeSuperviviente>() != null) g.Add($"{id}: {s.Nombre} arrastra el cuerpo viejo");
                        if (ActorRegistry.FindById(s.Cuerpo.Id) != s.Cuerpo) g.Add($"{id}: {s.Nombre} no esta en el registro");
                        if (s.Cuerpo.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length == 0) g.Add($"{id}: {s.Nombre} no trae el modelo de soldado");
                        if (!a.Horda.Supervivientes.Contains(s)) g.Add($"{id}: la horda no persigue a {s.Nombre}");
                    }
                    var inf = a.Horda.Aparecer(a.Supervivientes[0].transform.position + Vector3.forward * 6f);
                    var rival = inf.Anfitrion;
                    if (rival == null || rival.Team != TeamId.Enemy || inf.Id != rival.Id) { g.Add(id + ": el infectado no es un rival"); return; }
                    if (!ActorRegistry.All.Contains(rival)) g.Add(id + ": el infectado vivo no esta en el registro");
                    inf.Salud.TakeDamage(1, a.Supervivientes[0].Cuerpo.Id, true);
                    if (inf.Salud.IsAlive) g.Add(id + ": un tiro en la cabeza no tumba al infectado comun");
                }, id));
            return f;
        }

        // La tienda de chapas con soldados: la municion rearma el arma de la campana y el botiquin se abre ahi y cura a los que estan al lado.
        [Coherencia("OLA-ESC-COMPRAS")]
        static List<string> OlaEscCompras() => OlasConEscuadra((a, m, f) =>
        {
            var chapas = typeof(ArenaDeOlas).GetProperty("Chapas");
            var s = a.Supervivientes[0];
            chapas.SetValue(a, 500);
            if (a.HayHeridosCerca(s) || a.ComprarBotiquin(s) || a.Chapas != 500) f.Add("sin heridos el botiquin se ofrece o cobra");
            var herido = a.Supervivientes[1]; var lejos = a.Supervivientes[2];
            herido.Teletransportar(s.transform.position + Vector3.right * 2f + Vector3.up * SupervivienteZombi.AlturaDelPivoteViejo);
            lejos.Cuerpo.transform.position = s.transform.position + Vector3.right * (ArenaDeOlas.RadioDeBotiquin + 6f);
            herido.Salud.TakeDamage(60, -1); lejos.Salud.TakeDamage(60, -1);
            var usable = a.Usables.FirstOrDefault(u => (u.Donde() - a.Botiquin.position).sqrMagnitude < 0.01f);
            if (usable == null || !usable.Disponible(s)) f.Add("con un herido al lado el botiquin no se ofrece");
            typeof(ArenaDeOlas).GetProperty("Estado").SetValue(a, EstadoDeOlas.Ola);
            if (usable != null && !usable.Disponible(s)) f.Add("en plena ola el botiquin no se ofrece");
            if (!a.ComprarBotiquin(s)) f.Add("con un herido al lado el botiquin no cura");
            if (herido.Salud.Current < herido.Salud.MaxHealth) f.Add($"el herido de al lado quedo en {herido.Salud.Current}");
            if (lejos.Salud.Current >= lejos.Salud.MaxHealth) f.Add("cura al que esta lejos");
            if (a.Chapas != 500 - a.Precio(FormulaDeOlas.PrecioDeBotiquin)) f.Add($"el botiquin cobro {500 - a.Chapas}");
            typeof(ArenaDeOlas).GetProperty("Estado").SetValue(a, EstadoDeOlas.Preparacion);

            WeaponHolder.ReservasActivas = true;
            var w = s.Cuerpo.Weapon;
            w.LimitaMunicion = true;   // como al poseerlo (PlayerBrain.Possess): solo a quien maneja la persona se le acaban las balas
            s.Abastecer();             // y como OlasDirector al empezar: ya poseido, sale con la reserva doble
            int antes = a.Chapas;
            if (a.ComprarMunicion(s) || a.Chapas != antes) f.Add("con el arma llena la municion cobra");
            // Fuera de Play no hay balas en vuelo (ProjectilePool): se le sacan cinco del cargador.
            typeof(WeaponHolder).GetProperty("CurrentAmmo").SetValue(w, w.CurrentAmmo - 5);
            if (w.MunicionCompleta()) { f.Add("la prueba no logro gastar balas"); return; }
            if (s.Reserva >= SupervivienteZombi.ReservaMaxima) f.Add("gastada una bala la arena no ve el arma incompleta");
            if (!a.ComprarMunicion(s)) f.Add("con balas gastadas no vende municion");
            if (!w.MunicionCompleta() || s.Reserva != SupervivienteZombi.ReservaMaxima) f.Add("la municion comprada no rearma el arma");
            int doble = w.MagazineSize * WeaponHolder.CargadoresDeReserva * 2;
            if (w.ReservaActual != doble) f.Add($"la caja no deja la reserva doble: {w.ReservaActual} de {doble}");
            typeof(WeaponHolder).GetProperty("CurrentAmmo").SetValue(w, w.MagazineSize);
            var reservas = (int[])typeof(WeaponHolder).GetField("reservaPorArma", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(w);
            reservas[(int)w.CurrentWeaponKind] = doble / 2;
            if (s.Reserva >= SupervivienteZombi.ReservaMaxima || s.Reserva < SupervivienteZombi.ReservaMaxima / 2 - 1 || s.Reserva > SupervivienteZombi.ReservaMaxima / 2 + 1) f.Add($"con media reserva la arena lee {s.Reserva} de {SupervivienteZombi.ReservaMaxima}: la caja no se ofreceria a tiempo");
            if (a.Chapas != antes - a.Precio(FormulaDeOlas.PrecioDeMunicion)) f.Add($"la municion cobro {antes - a.Chapas}");
        });

        // Caer, morir a los 10 s por el reloj comun, volver al puesto al terminar la ola y terminar la partida cuando no queda nadie en pie.
        [Coherencia("OLA-ESC-CAIDA")]
        static List<string> OlaEscCaida() => OlasConEscuadra((a, m, f) =>
        {
            void Avanzar(float segundos) { for (float t = 0f; t < segundos - 0.001f; t += 0.05f) { CaidasDeCampana.Tick(0.05f); a.Paso(0.05f); } }
            CaidasDeCampana.Reiniciar();
            var s = a.Supervivientes[1];
            s.Salud.TakeDamage(100000, -1);
            s.Cuerpo.transform.position += Vector3.right * 60f;   // lejos: que no lo levante un companero
            Avanzar(0.05f);
            if (s.Estado != EstadoDeSuperviviente.Caido || s.Cuerpo.RestoDeCaida <= 0f) f.Add($"tumbado queda {s.Estado}, reloj {s.Cuerpo.RestoDeCaida:0.0}");
            if (a.Estado == EstadoDeOlas.Terminada) f.Add("con tres en pie la partida termino");
            Avanzar(9.4f);
            if (s.Estado != EstadoDeSuperviviente.Caido) f.Add($"a los 9,5 s ya esta {s.Estado}");
            Avanzar(1.1f);
            if (s.Estado != EstadoDeSuperviviente.Muerto || !s.Salud.MuerteDefinitiva) f.Add($"a los 10,5 s sin auxilio esta {s.Estado}");
            typeof(ArenaDeOlas).GetProperty("Ola").SetValue(a, 1);
            typeof(ArenaDeOlas).GetMethod("TerminarOla", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(a, null);
            Avanzar(0.05f);
            // Vuelve herido. No se pide el numero exacto (70): al recien levantado la campana le amortigua el primer golpe y queda entre 70 y el maximo.
            if (!s.EnPie || !s.Salud.IsAlive || s.Salud.Current < ArenaDeOlas.VidaAlVolver || s.Salud.Current >= s.Salud.MaxHealth) f.Add($"al terminar la ola el muerto no vuelve herido y en pie: {s.Estado}, vida {s.Salud.Current}");
            if (Vector3.Distance(s.transform.position, a.Puestos[1].position) > 3f) f.Add("el que vuelve no aparece en su puesto");

            var otro = a.Supervivientes[2];
            otro.Salud.TakeDamage(100000, -1); Avanzar(0.05f);
            int antes = a.Reanimados;
            if (!Reanimacion.Ejecutar(otro.Cuerpo, 0.5f)) f.Add("el auxilio de la campana no levanta al caido");
            Avanzar(0.05f);
            if (!otro.EnPie || a.Reanimados != antes + 1) f.Add($"levantado por la campana: {otro.Estado}, reanimados {a.Reanimados - antes}");

            foreach (var x in a.Supervivientes) { x.Salud.TakeDamage(100000, -1); x.Cuerpo.transform.position += Vector3.right * 60f; }
            Avanzar(0.05f);
            if (a.Estado != EstadoDeOlas.Terminada) f.Add("con los cuatro caidos la partida sigue");
        });

        // Los companeros: al caido va uno solo y el que esta al lado lo levanta; alejados del puesto vuelven, salvo que tengan una orden tuya;
        // en el poligono no tiran salvo que el bicho tenga agarrado a alguien.
        [Coherencia("OLA-ESC-COMPANEROS")]
        static List<string> OlaEscCompaneros() => OlasConEscuadra((a, m, f) =>
        {
            var caido = a.Supervivientes[0];
            for (int i = 1; i < 4; i++) a.Supervivientes[i].Teletransportar(a.Puestos[i].position + Vector3.up * SupervivienteZombi.AlturaDelPivoteViejo);
            caido.Salud.TakeDamage(100000, -1); caido.Paso(0.05f);
            int van = 0, usan = 0;
            for (int i = 1; i < 4; i++)
            {
                var c = m.Companero(i, a.Supervivientes[i], 0.05f);
                if (a.Supervivientes[i].Cuerpo.Brain.State == AiState.MovingToOrder) van++;
                if (c.Usar) usan++;
            }
            if (van + usan != 1) f.Add($"al caido van {van} y lo levantan {usan}: tiene que ir uno solo");
            var cerca = a.Supervivientes[2];
            cerca.Teletransportar(caido.transform.position + Vector3.right * 1.2f + Vector3.up * SupervivienteZombi.AlturaDelPivoteViejo);
            if (!m.Companero(2, cerca, 0.05f).Usar) f.Add("el que esta al lado no lo levanta");
            if (!cerca.Cuerpo.Motor.Retenido) f.Add("se mueve mientras lo levanta");
            m.Soltar(2, cerca);
            if (cerca.Cuerpo.Motor.Retenido || cerca.Cuerpo.Brain.Pasivo) f.Add("al tomar su mando queda clavado");
            Reanimacion.Ejecutar(caido.Cuerpo); caido.Paso(0.05f);

            var lejos = a.Supervivientes[3];
            lejos.Cuerpo.Brain.CancelOrder();
            int antes = m.Vueltas;
            m.Companero(3, lejos, 0.05f);
            if (m.Vueltas != antes) f.Add("en su puesto recibe la orden de volver");
            lejos.Cuerpo.transform.position = a.Puestos[3].position + (a.Puestos[0].position - a.Puestos[3].position).normalized * (MandoDeOlas.CorreaLarga + 2f) + Vector3.up * SoldierMotor.PivoteSobrePiso;
            m.Companero(3, lejos, 0.05f);
            if (m.Vueltas != antes + 1 || lejos.Cuerpo.Brain.State != AiState.MovingToOrder) f.Add($"lejos de su puesto no vuelve (ordenes {m.Vueltas - antes}, estado {lejos.Cuerpo.Brain.State})");
            var otro = a.Supervivientes[1];
            otro.Cuerpo.transform.position = a.Puestos[1].position + (a.Puestos[0].position - a.Puestos[1].position).normalized * (MandoDeOlas.CorreaLarga + 2f) + Vector3.up * SoldierMotor.PivoteSobrePiso;
            otro.Cuerpo.Brain.IssueMoveOrder(otro.transform.position);   // la orden de quien juega: quedate aca
            antes = m.Vueltas;
            m.Companero(1, otro, 0.05f);
            if (m.Vueltas != antes) f.Add("con una orden tuya lo manda de vuelta al puesto");

            BestiarioPoligono.Ficha = CatalogoDeEnemigos.Todos[0];
            m.Companero(1, otro, 0.05f);
            if (!otro.Cuerpo.Brain.Pasivo) f.Add("en el poligono el companero pelea por su cuenta");
            var z = Infectado.Crear<InfectadoAnzuelo>(a.transform, 950, "AnzueloDePrueba");
            z.Aparecer(a.Supervivientes[0].transform.position + Vector3.forward * 8f);
            a.Supervivientes[0].Agarrado(z);
            m.Companero(1, otro, 0.05f);
            if (otro.Cuerpo.Brain.Pasivo) f.Add("en el poligono, con alguien agarrado, el companero no pelea");
            a.Supervivientes[0].Soltado(z);
            BestiarioPoligono.Ficha = null;
            m.Companero(1, otro, 0.05f);
            if (otro.Cuerpo.Brain.Pasivo) f.Add("fuera del poligono queda sin pelear");
        });

        // El rumbo del bot al doblar una esquina cerrada. Con la regla vieja ("la primera esquina a mas de 0,4 m") ir a la esquina siguiente
        // alejaba de la anterior y se la volvia a elegir: el rumbo saltaba entre las dos cuadro por medio (lo que en el video se veia como la
        // camara apuntando a dos lados a la vez en la preparacion, sin enemigos). La regla nueva no vuelve a una esquina alcanzada.
        [Coherencia("OLA-ESC-ESQUINA")]
        static List<string> OlaEscEsquina()
        {
            var f = new List<string>();
            var camino = new[] { new Vector3(0f, 0f, 0f), new Vector3(5f, 0f, 0f), new Vector3(0.5f, 0f, 0.6f), new Vector3(0.5f, 0f, 4f) };
            const float dt = 1f / 30f, paso = SupervivienteZombi.Velocidad * dt;
            List<float> Caminar(bool conMemoria, out float falta)
            {
                var rumbos = new List<float>();
                var pos = new Vector3(3f, 0f, 0f);
                int sig = 1;
                for (int i = 0; i < 150; i++)
                {
                    int k = conMemoria ? (sig = BotDeOlas.EsquinaSiguiente(camino, camino.Length, pos, sig)) : BotDeOlas.EsquinaSinMemoria(camino, camino.Length, pos);
                    if (k >= camino.Length) break;
                    var d = camino[k] - pos; d.y = 0f;
                    if (k == camino.Length - 1 && d.magnitude < 0.3f) break;
                    rumbos.Add(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
                    pos += d.normalized * Mathf.Min(paso, d.magnitude);
                }
                falta = Vector3.Distance(pos, camino[camino.Length - 1]);
                return rumbos;
            }
            int viejo = SalVaivenes(Caminar(false, out float faltaVieja));
            if (viejo < 5) f.Add($"la prueba no ve el defecto en la regla vieja ({viejo} idas y vueltas, falta {faltaVieja:0.0} m)");
            int nuevo = SalVaivenes(Caminar(true, out float falta));
            if (nuevo > 0) f.Add($"al doblar la esquina el rumbo va y viene {nuevo} veces");
            if (falta > 0.5f) f.Add($"con la regla nueva no llega: le faltan {falta:0.0} m");
            // Camino recalculado en plena esquina: la que quedo a 0,5 m no se vuelve a buscar.
            var recalculado = new[] { new Vector3(4.5f, 0f, 0.05f), new Vector3(5f, 0f, 0f), new Vector3(0.5f, 0f, 0.6f) };
            if (BotDeOlas.EsquinaSiguiente(recalculado, 3, recalculado[0], 1, BotDeOlas.RadioAlRecalcular) != 2) f.Add("tras recalcular vuelve a la esquina que ya estaba doblando");
            if (BotDeOlas.EsquinaSiguiente(recalculado, 3, new Vector3(3f, 0f, 0f), 1, BotDeOlas.RadioAlRecalcular) != 1) f.Add("saltea una esquina que todavia no alcanzo");
            return f;
        }
    }
}
