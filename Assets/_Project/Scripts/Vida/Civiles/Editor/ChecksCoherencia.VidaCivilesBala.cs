using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Vida;
using SP.Vida.Gente;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // Balas del juego (arma de un soldado -> ProjectilePool -> Projectile.Tick) contra civiles. Nada de TakeDamage a mano.
    public static partial class ChecksCoherencia
    {
        // Bus de eventos vacio mientras dura una prueba (sin escuchas que dejo otra, p. ej. una mina ya destruida); al soltarlo
        // vuelven exactamente las suscripciones que habia.
        sealed class BusDevuelto : System.IDisposable
        {
            readonly List<(System.Collections.IDictionary dic, List<System.Collections.DictionaryEntry> previas)> copias = new List<(System.Collections.IDictionary, List<System.Collections.DictionaryEntry>)>();
            public BusDevuelto()
            {
                foreach (var campo in new[] { "handlers", "subscriberCounts" })
                {
                    var dic = (System.Collections.IDictionary)typeof(EventBus).GetField(campo, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(EventBus.Instance);
                    var previas = new List<System.Collections.DictionaryEntry>();
                    var e = dic.GetEnumerator();
                    while (e.MoveNext()) previas.Add(e.Entry);
                    copias.Add((dic, previas));
                }
                EventBus.Instance.ClearAll();
            }
            public void Dispose()
            {
                foreach (var (dic, previas) in copias)
                {
                    dic.Clear();
                    foreach (var e in previas) dic.Add(e.Key, e.Value);
                }
            }
        }

        static System.IDisposable BusAparte() => new BusDevuelto();

        struct SondaDeBus { }

        [Coherencia("VIDA-CIV-BUS las pruebas de bala dejan las suscripciones del EventBus como estaban")]
        static List<string> VidaCivBus()
        {
            var f = new List<string>(); int sondas = 0, tiros = 0;
            using (EventBus.Instance.Subscribe<SondaDeBus>(_ => sondas++))
            using (EventBus.Instance.Subscribe<ShotFiredEvent>(_ => tiros++))
            {
                VidaCivBalaDeArma(); VidaCivBalaTipos();
                int durante = tiros;
                EventBus.Instance.Publish(new SondaDeBus());
                EventBus.Instance.Publish(new ShotFiredEvent(-1));
                if (sondas != 1) f.Add("una suscripcion previa se perdio (sonda " + sondas + ")");
                if (durante != 0) f.Add("los tiros de la prueba llegaron a oyentes de afuera");
                if (tiros != durante + 1) f.Add("el oyente previo de disparos recibio " + (tiros - durante) + " de 1");
            }
            return f;
        }

        static void CivVolar(int cuadros = 8)
        {
            for (int i = 0; i < cuadros; i++)
            {
                SpatialGrid.Rebuild(); Physics.SyncTransforms();
                foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) p.Tick(1f / 120f);
            }
        }

        [Coherencia("VIDA-CIV-BALA un disparo de un arma del juego asusta, hiere y mata a un civil; vivo frena la bala y muerto no")]
        static List<string> VidaCivBalaDeArma()
        {
            var f = new List<string>(); var errores = new List<string>();
            void Log(string m, string pila, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errores.Add(m); }
            var fabrica = new FabricaCiviles(); var padre = new GameObject("civbala").transform;
            var (pool, objetos) = MilPool();
            var bus = BusAparte();
            Soldier tirador = null, detras = null;
            var vivosAntes = new List<CivilVida>(CivilVida.Vivos);
            Application.logMessageReceived += Log;
            try
            {
                SentidosCiviles.Conectar();
                tirador = MilSoldado(TeamId.Player, new Vector3(0f, 0.9f, 0f));
                detras = MilSoldado(TeamId.Enemy, new Vector3(0f, 0.9f, 9f));
                var arma = tirador.gameObject.AddComponent<WeaponHolder>();
                arma.Bootstrap();
                var civil = fabrica.Crear(CargaCiviles.Catalogo.Todos[0].Id, new Vector3(0f, 0f, 5f), Quaternion.Euler(0f, 180f, 0f), padre).GetComponent<CivilVida>();
                if (!CivilVida.Vivos.Contains(civil)) CivilVida.Vivos.Add(civil);   // en edicion no corre OnEnable
                int muertes = RegistroCivil.Muertes;
                // El punto de mira se toma con el civil de pie: los tres tiros van a la misma linea, con el enemigo detras.
                var mira = civil.Cuerpo.Nodo(Hueso.Columna2).position + Vector3.up * 0.15f;
                bool Disparar()
                {
                    for (int i = 0; i < 40; i++) arma.Tick(0.1f);   // enfria y baja la dispersion
                    var boca = new Vector3(0f, 1.15f, 0.6f);
                    bool salio = arma.TryFire(boca, mira - boca);
                    CivVolar();
                    return salio;
                }
                int vida = civil.Salud.Current, vidaDetras = detras.Health.Current;
                if (!Disparar()) { f.Add("el arma no disparo"); return f; }
                if (civil.Estado == "rutina") f.Add("el disparo (ShotFiredEvent) no lo hizo reaccionar");
                if (civil.Salud.Current != vida - SentidosCiviles.DanoDeBala) f.Add($"la primera bala dejo la vida en {civil.Salud.Current} de {vida}");
                if (detras.Health.Current != vidaDetras) f.Add("la bala atraveso al civil vivo");
                civil.Paso(0.1f);
                if (civil.Estado != "herido") f.Add("tras el balazo esta en " + civil.Estado + ", no herido");
                Disparar(); civil.Paso(0.1f);
                if (civil.Salud.IsAlive || civil.Estado != "muerto") f.Add($"la segunda bala no lo mato (vida {civil.Salud.Current}, {civil.Estado})");
                if (RegistroCivil.Muertes != muertes + 1) f.Add("la muerte no quedo registrada una sola vez");
                for (int i = 0; i < 40; i++) civil.Paso(0.1f);
                if (civil.GetComponent<CapsuleCollider>().enabled) f.Add("el muerto sigue con capsula");
                Disparar();
                if (detras.Health.Current >= vidaDetras) f.Add("con el civil muerto la bala no llega al enemigo de atras");
                if (RegistroCivil.Muertes != muertes + 1) f.Add("la muerte se conto dos veces");
            }
            finally
            {
                Application.logMessageReceived -= Log;
                SentidosCiviles.Desconectar();
                bus.Dispose();
                CivilVida.Vivos.Clear(); CivilVida.Vivos.AddRange(vivosAntes);
                Projectile.ActiveInstances.Clear();
                MilQuitar(tirador); MilQuitar(detras);
                DecalPool.ClearAll();
                foreach (var o in objetos) Object.DestroyImmediate(o);
                Object.DestroyImmediate(padre.gameObject);
                ProjectilePool.ReiniciarActivo();
            }
            foreach (var e in errores) f.Add("error en consola: " + e);
            return f;
        }

        [Coherencia("VIDA-CIV-BALA-TIPOS una bala al torso hiere a cada uno de los tipos de civil (su malla la frena)")]
        static List<string> VidaCivBalaTipos()
        {
            var f = new List<string>(); var fabrica = new FabricaCiviles(); var padre = new GameObject("civtipos").transform;
            var (pool, objetos) = MilPool();
            var bus = BusAparte();
            try
            {
                SentidosCiviles.Conectar();
                foreach (var ficha in CargaCiviles.Catalogo.Todos)
                {
                    var go = fabrica.Crear(ficha.Id, Vector3.zero, Quaternion.identity, padre);
                    var civil = go.GetComponent<CivilVida>();
                    var torso = civil.Cuerpo.Nodo(Hueso.Columna2).position + Vector3.up * (ficha.Alto * 0.08f);
                    int vida = civil.Salud.Current;
                    pool.Spawn(torso + Vector3.forward * 4f, Vector3.back, -1, TeamId.Enemy, 10);
                    CivVolar(5);
                    if (civil.Salud.Current >= vida) f.Add(ficha.Id + ": la bala al torso lo atraviesa");
                    Object.DestroyImmediate(go);
                }
            }
            finally
            {
                SentidosCiviles.Desconectar();
                bus.Dispose();
                Projectile.ActiveInstances.Clear();
                DecalPool.ClearAll();
                foreach (var o in objetos) Object.DestroyImmediate(o);
                Object.DestroyImmediate(padre.gameObject);
                ProjectilePool.ReiniciarActivo();
            }
            return f;
        }

        [Coherencia("VIDA-CIV-OPCION civiles en CONTENIDO: de fabrica segun la tabla medida y el boton apaga y prende")]
        static List<string> VidaCivOpcion()
        {
            var f = new List<string>(); var panel = new GameObject("Ajustes", typeof(RectTransform));
            int? previa = PlayerPrefs.HasKey(GenteDeNivel.Clave) ? PlayerPrefs.GetInt(GenteDeNivel.Clave) : (int?)null;
            bool activa = GenteDeNivel.Activa;
            try
            {
                SP.UI.PanelAjustesExtra.Preparar(panel);
                var b = SP.Core.BuscarHijo.Ruta(panel.transform, SP.UI.PanelAjustesExtra.BotonCiviles)?.GetComponent<UnityEngine.UI.Button>();
                if (b == null) { f.Add("falta el boton"); return f; }
                GenteDeNivel.Activa = true;
                foreach (var e in GenteDeNivel.Escenas)
                    if (GenteDeNivel.Puebla(e) != (System.Array.IndexOf(GenteDeNivel.DeFabrica, e) >= 0)) f.Add(e + ": no respeta la tabla de fabrica");
                if (GenteDeNivel.Puebla("SC_Dominio")) f.Add("puebla un nivel sin integracion");
                CivTopeDeTabla(TablaConNombres(MedirEscenas.Versionada), f);
                b.onClick.Invoke();
                if (PlayerPrefs.GetInt(GenteDeNivel.Clave, 1) != 0) f.Add("el boton no apaga");
                foreach (var e in GenteDeNivel.Escenas) if (GenteDeNivel.Puebla(e)) f.Add(e + ": poblaria apagado");
                b.onClick.Invoke();
                if (PlayerPrefs.GetInt(GenteDeNivel.Clave, 0) != 1) f.Add("el boton no vuelve a prender");
            }
            finally
            {
                GenteDeNivel.Activa = activa;
                if (previa.HasValue) PlayerPrefs.SetInt(GenteDeNivel.Clave, previa.Value); else PlayerPrefs.DeleteKey(GenteDeNivel.Clave);
                PlayerPrefs.Save();
                Object.DestroyImmediate(panel);
            }
            return f;
        }
    }
}
