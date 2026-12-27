using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Rts;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-RTS-01 mapas: dos, simetricos, con recursos y camino entre las bases")]
        static string RtsMapas()
        {
            for (int i = 0; i < RtsMapa.Nombres.Length; i++)
            {
                var m = RtsMapa.Crear(i);
                if (!m.Conectados(m.Bases[0], m.Bases[1])) return m.Nombre + ": las bases no estan conectadas";
                foreach (var y in m.Yacimientos)
                {
                    if (m.Bloqueado(y.Punto.x, y.Punto.z, 1.5f)) return m.Nombre + ": yacimiento dentro de una roca " + y.Punto;
                    if (!m.Conectados(m.Bases[0], y.Punto)) return m.Nombre + ": yacimiento inalcanzable " + y.Punto;
                    if (!m.Yacimientos.Exists(o => o.Tipo == y.Tipo && (o.Punto + y.Punto).sqrMagnitude < 0.01f)) return m.Nombre + ": sin espejo " + y.Punto;
                }
                foreach (var b in m.Bases) if (m.Bloqueado(b.x, b.z, 5f)) return m.Nombre + ": base tapada";
            }
            return RtsMapa.Nombres.Length >= 2 ? null : "hace falta otro mapa";
        }

        [Coherencia("COH-RTS-02 catalogo y arbol de mejoras coherentes")]
        static string RtsArbol()
        {
            for (int i = 0; i < RtsCatalogo.Unidades.Length; i++) if ((int)RtsCatalogo.Unidades[i].Tipo != i) return "orden de unidades";
            for (int i = 0; i < RtsCatalogo.Edificios.Length; i++) if ((int)RtsCatalogo.Edificios[i].Tipo != i) return "orden de edificios";
            for (int i = 0; i < RtsCatalogo.Mejoras.Length; i++) if ((int)RtsCatalogo.Mejoras[i].Id != i) return "orden de mejoras";
            var b = new RtsBando { Chatarra = 9999, Combustible = 9999 };
            if (b.PuedeInvestigar(Mejora.Municion2, t => true)) return "deja saltear la previa";
            b.Hechas.Add(Mejora.Municion1);
            if (b.PuedeInvestigar(Mejora.Municion2, t => false)) return "deja saltear el edificio";
            if (!b.PuedeInvestigar(Mejora.Municion2, t => true)) return "no deja investigar";
            if (b.FactorDeDano <= 1f) return "la municion no sube el dano";
            int carga = b.Carga;
            b.Hechas.Add(Mejora.Cosecha);
            if (b.Carga <= carga) return "la cosecha no sube la carga";
            var pobre = new RtsBando { Chatarra = 10, Combustible = 0 };
            return pobre.Cobrar(new Costo(50, 0)) || pobre.Chatarra != 10 ? "cobra sin fondos" : null;
        }

        [Coherencia("COH-RTS-03 niebla: a la vista, explorado y sin explorar")]
        static string RtsNieblaDeGuerra()
        {
            var n = new RtsNiebla();
            var p = new Vector3(10f, 0f, -20f);
            if (n.Explorado(p)) return "arranca explorada";
            n.Revelar(p, 10f);
            if (!n.Visible(p) || n.Visible(p + Vector3.right * 20f)) return "mal radio";
            n.Apagar();
            return n.Visible(p) || !n.Explorado(p) ? "no queda como explorada" : null;
        }

        [Coherencia("COH-RTS-04 la escena esta en el build y el menu tiene la entrada")]
        static string RtsEntrada()
        {
            if (!File.Exists(BuilderRts.Ruta)) return "falta la escena";
            if (!System.Array.Exists(EditorBuildSettings.scenes, e => e.enabled && e.path == BuilderRts.Ruta)) return "no esta en el build";
            var escena = EditorSceneManager.OpenScene(BuilderRts.Ruta);
            foreach (var raiz in escena.GetRootGameObjects())
            {
                var d = raiz.GetComponent<RtsDirector>();
                if (d == null) continue;
                if (d.prefabAliado == null || d.prefabEnemigo == null || d.prefabVehiculo == null || d.prefabProyectil == null) return "prefabs sin asignar";
                return File.ReadAllText("Assets/_Project/Scripts/Presentation/MainMenuController.cs").Contains("SP.Rts.MenuRts.Agregar(") ? null : "el menu no tiene el boton";
            }
            return "la escena no tiene director";
        }

        // La campana favorece al bando del jugador (dano enemigo x0,5 de fabrica, entre otras); en el RTS los dos pegan igual.
        [Coherencia("COH-RTS-06 en el RTS un golpe azul y uno rojo sacan lo mismo")]
        static string RtsBandosIguales()
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            SP.Core.AjustesDeDano.ForzarParaPrueba(SP.Core.AjustesDeDano.PropioPorDefecto, SP.Core.AjustesDeDano.EnemigoPorDefecto);
            try
            {
                d.Preparar(0);
                var azul = d.Unidades.Find(u => u.Bando == TeamId.Player);
                var rojo = d.Unidades.Find(u => u.Bando == TeamId.Enemy);
                int vidaAzul = azul.Salud.Current, vidaRojo = rojo.Salud.Current;
                azul.Salud.TakeDamage(20, rojo.Soldado.Id);
                rojo.Salud.TakeDamage(20, azul.Soldado.Id);
                int alAzul = vidaAzul - azul.Salud.Current, alRojo = vidaRojo - rojo.Salud.Current;
                return alAzul == 20 && alRojo == 20 ? null : $"20 de dano: al azul le saca {alAzul} y al rojo {alRojo}";
            }
            finally
            {
                SP.Core.AjustesDeDano.Liberar();
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
            }
        }

        // Partida en edicion (sin fisica ni IA de soldados): economia, obra, produccion, niebla, torreta del arbol y final.
        [Coherencia("COH-RTS-05 partida minima: cobrar, construir, producir, investigar y ganar")]
        static string RtsPartidaMinima()
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            try
            {
                d.Preparar(0);
                if (d.Edificios.Count != 2 || d.Unidades.Count != 8) return $"arranque: {d.Edificios.Count} edificios, {d.Unidades.Count} unidades";
                if (d.CupoUsado(TeamId.Player) != 4 || d.CupoTotal(TeamId.Player) != 12) return "cupo inicial";
                if (d.Niebla(TeamId.Player).Visible(d.Mapa.Bases[1])) return "ve la base rival desde el arranque";
                var b = d.Bando(TeamId.Player);
                b.Chatarra = 2000; b.Combustible = 2000;
                if (d.Construir(TeamId.Player, TipoDeEdificio.Fabrica, new Vector3(-30f, 0f, -44f), null) != null) return "fabrica sin cuartel";
                if (d.PuedeUbicar(TipoDeEdificio.Cuartel, d.Mapa.Bases[0])) return "se puede construir encima del centro";
                var ia = new RtsIA(d, TeamId.Player, 1);
                var sitio = ia.Sitio(TipoDeEdificio.Cuartel, 12f);
                if (!sitio.HasValue) return "sin sitio para el cuartel";
                var obreros = d.Unidades.FindAll(u => u.Bando == TeamId.Player);
                var obra = d.Construir(TeamId.Player, TipoDeEdificio.Cuartel, sitio.Value, obreros);
                if (obra == null || obra.Listo || b.Chatarra != 1850) return "no cobra la obra";
                if (d.Entrenar(obra, TipoDeUnidad.Fusilero)) return "entrena en obra";
                var arsenal = d.CrearEdificio(TeamId.Player, TipoDeEdificio.Arsenal, ia.Sitio(TipoDeEdificio.Arsenal, -4f) ?? Vector3.zero, true);
                if (!d.Investigar(arsenal, Mejora.Municion1) || d.Investigar(arsenal, Mejora.Municion1)) return "investigacion";
                var centro = d.Buscar(TeamId.Player, TipoDeEdificio.Centro);
                int antes = d.Unidades.Count;
                if (!d.Entrenar(centro, TipoDeUnidad.Obrero)) return "no entrena";
                for (int i = 0; i < 400; i++) d.Avanzar(0.1f);
                if (d.Unidades.Count != antes + 1) return "no salio el obrero";
                if (!b.Tiene(Mejora.Municion1)) return "no termino la mejora";
                d.Buscar(TeamId.Enemy, TipoDeEdificio.Centro).Salud.TakeDamage(999999, -1);
                d.Avanzar(0.1f);
                return d.Terminada && d.Ganador == TeamId.Player ? null : "no declara ganador";
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                Object.DestroyImmediate(go);
                var raiz = GameObject.Find("RTS");
                if (raiz != null) Object.DestroyImmediate(raiz);
                SP.Ai.AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                Projectile.BandosIguales = false;
            }
        }
    }
}
