using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;

namespace SP.EditorTools
{
    // Comprobaciones de P3.5 (ZAPADOR) y P3.6 (OFICIAL INHIBIDOR).
    public static partial class ChecksCoherencia
    {
        static Soldier ZoSoldado(string nombre, TeamId bando, Vector3 pos, int vida, List<GameObject> creados)
        {
            var go = new GameObject(nombre);
            creados.Add(go);
            go.transform.position = pos;
            go.AddComponent<BoxCollider>();
            go.AddComponent<Health>();
            var s = go.AddComponent<Soldier>();
            s.Configure(nombre, bando, default, vida);
            s.Bootstrap();
            s.Health.Initialize(s.Id, vida);
            ActorRegistry.Register(s);
            return s;
        }

        static void ZoExigir(bool condicion, string motivo, List<string> fallas) { if (!condicion) fallas.Add(motivo); }

        static void ZoLimpiar(List<GameObject> creados)
        {
            foreach (var m in new List<MinaDeZapador>(MinaDeZapador.Activas)) if (m != null) Object.DestroyImmediate(m.gameObject);
            foreach (var go in creados)
                if (go != null) { ActorRegistry.Unregister(go.GetComponent<Soldier>()); Object.DestroyImmediate(go); }
        }

        static void ZoModelo(EnemigoDeCampo e, List<string> fallas)
        {
            ZoExigir(e.Modelo != null && e.Modelo.GetComponentsInChildren<MeshRenderer>(true).Length >= 8, "modelo con menos de 8 piezas", fallas);
            foreach (var r in e.GetComponentsInChildren<Renderer>(true))
                if (r.enabled && !r.transform.IsChildOf(e.Modelo)) fallas.Add("renderer humano visible: " + r.name);
        }

        [Coherencia("COH-ENE-05")]
        public static List<string> Ene05_Zapador()
        {
            var fallas = new List<string>();
            var creados = new List<GameObject>();
            try
            {
                var aliado = ZoSoldado("ZoAliado", TeamId.Player, new Vector3(0f, 0f, 16f), 100000, creados);
                var z = EnemigoZapador.Aplicar(ZoSoldado("ZoEnemigo", TeamId.Enemy, Vector3.zero, 100, creados));
                if (z == null) { fallas.Add("no se pudo convertir"); return fallas; }
                ZoModelo(z, fallas);
                var estados = new HashSet<EnemigoZapador.Estado>();
                float menorAviso = float.MaxValue;
                int ataques = 0;
                for (int i = 0; i < 1200; i++)   // 60 s
                {
                    z.Tick(0.05f);
                    foreach (var m in new List<MinaDeZapador>(MinaDeZapador.Activas)) m.Tick(0.05f);
                    estados.Add(z.EstadoActual);
                    if (z.Ataques > ataques) { ataques = z.Ataques; menorAviso = Mathf.Min(menorAviso, z.AnticipacionDelUltimoAtaque); }
                }
                ZoExigir(estados.Contains(EnemigoZapador.Estado.Plantando) && estados.Contains(EnemigoZapador.Estado.Lanzando), "no planta o no lanza", fallas);
                ZoExigir(z.MinasPuestas > 0 && z.CargasLanzadas > 0, "sin minas o sin cargas", fallas);
                ZoExigir(MinaDeZapador.Vigentes <= MinaDeZapador.Maximo, "tope de minas", fallas);
                ZoExigir(aliado.Health.Current < 100000, "no hizo dano", fallas);
                ZoExigir(menorAviso >= KitDeEnemigo.AvisoMinimo - 0.001f, "ataque sin aviso de 0,8 s", fallas);

                // Contrajuego: mina desactivada a tiros desde lejos, sin dano al tirador; y con una explosion.
                var mina = MinaDeZapador.Crear(new Vector3(30f, 0f, 10f), z.Soldado.Id);
                int antes = aliado.Health.Current;
                EventBus.Instance.Publish(new EnvironmentHitEvent(aliado.Id, default, new Vector3(30f, 0f, 10f)));
                ZoExigir(mina != null && mina.Detonada, "el tiro no desactiva la mina", fallas);
                ZoExigir(aliado.Health.Current == antes, "la mina lejana dano al tirador", fallas);
                var otra = MinaDeZapador.Crear(new Vector3(40f, 0f, 10f), z.Soldado.Id);
                MinaDeZapador.Explosion(new Vector3(41f, 0f, 10f), 4f);
                ZoExigir(otra != null && otra.Detonada, "la explosion no hace estallar la mina", fallas);

                // Pisarla avisa antes de estallar.
                var pisada = MinaDeZapador.Crear(aliado.transform.position, z.Soldado.Id);
                if (pisada != null)
                {
                    for (int i = 0; i < 80 && !pisada.Detonada; i++) pisada.Tick(0.05f);
                    ZoExigir(pisada.Detonada && pisada.Aviso >= KitDeEnemigo.AvisoMinimo, "la mina pisada no avisa y estalla", fallas);
                }

                for (int i = 0; i < 2; i++) EnemigoZapador.Aplicar(ZoSoldado("ZoExtra" + i, TeamId.Enemy, new Vector3(5f * i, 0f, -5f), 100, creados));
                ZoExigir(EnemigoZapador.Aplicar(ZoSoldado("ZoCuarto", TeamId.Enemy, new Vector3(-5f, 0f, -5f), 100, creados)) == null, "supera el tope de 3", fallas);

                z.Soldado.Health.TakeDamage(10000, aliado.Id);
                for (int i = 0; i < 60; i++) z.Tick(0.05f);
                ZoExigir(z.Muerto && z.CargasEnVuelo == 0, "no muere o deja cargas sin liberar", fallas);
            }
            finally { ZoLimpiar(creados); }
            return fallas;
        }

        [Coherencia("COH-ENE-06")]
        public static List<string> Ene06_Oficial()
        {
            var fallas = new List<string>();
            var creados = new List<GameObject>();
            var previo = EnemigoOficial.Refuerzos;
            try
            {
                int tandas = 0;
                EnemigoOficial.Refuerzos = (p, n) => { tandas++; return n; };
                var aliado = ZoSoldado("ZoAliado", TeamId.Player, new Vector3(0f, 0f, 24f), 100000, creados);
                var o = EnemigoOficial.Aplicar(ZoSoldado("ZoEnemigo", TeamId.Enemy, Vector3.zero, 100, creados));
                if (o == null) { fallas.Add("no se pudo convertir"); return fallas; }
                ZoModelo(o, fallas);
                ZoExigir(EnemigoOficial.Aplicar(ZoSoldado("ZoSegundo", TeamId.Enemy, new Vector3(3f, 0f, 0f), 100, creados)) == null, "supera el tope de 1", fallas);
                var estados = new HashSet<EnemigoOficial.Estado>();
                float menorAviso = float.MaxValue;
                int ataques = 0;
                for (int i = 0; i < 1200; i++)
                {
                    o.Tick(0.05f);
                    estados.Add(o.EstadoActual);
                    if (o.Ataques > ataques) { ataques = o.Ataques; menorAviso = Mathf.Min(menorAviso, o.AnticipacionDelUltimoAtaque); }
                }
                ZoExigir(estados.Contains(EnemigoOficial.Estado.Radio) && estados.Contains(EnemigoOficial.Estado.Apuntando), "no llama o no apunta", fallas);
                ZoExigir(tandas >= 3, "no llama refuerzos cada 20 s: " + tandas, fallas);
                ZoExigir(aliado.Health.Current < 100000, "no hizo dano", fallas);
                ZoExigir(menorAviso >= KitDeEnemigo.AvisoMinimo - 0.001f, "ataque sin aviso de 0,8 s", fallas);
                var pos = o.transform.position;
                ZoExigir(EnemigoOficial.FactorDeDispersion(pos + Vector3.right * 10f) < 1f && EnemigoOficial.FactorDeDispersion(pos + Vector3.right * 20f) == 1f, "aura de punteria", fallas);
                ZoExigir(EnemigoOficial.InterferenciaEn(pos + Vector3.right * 20f) > 0f && EnemigoOficial.InterferenciaEn(pos + Vector3.right * 30f) == 0f, "radio de interferencia", fallas);

                // Contrajuego: muerto corta refuerzos, punteria e interferencia.
                o.Soldado.Health.TakeDamage(10000, aliado.Id);
                ZoExigir(EnemigoOficial.InterferenciaEn(pos) == 0f && EnemigoOficial.FactorDeDispersion(pos) == 1f, "muerto sigue dando aura", fallas);
                int alMorir = tandas;
                for (int i = 0; i < 800; i++) o.Tick(0.05f);
                ZoExigir(o.Muerto && tandas == alMorir, "muerto sigue llamando refuerzos", fallas);
            }
            finally { EnemigoOficial.Refuerzos = previo; ZoLimpiar(creados); }
            return fallas;
        }
    }
}
