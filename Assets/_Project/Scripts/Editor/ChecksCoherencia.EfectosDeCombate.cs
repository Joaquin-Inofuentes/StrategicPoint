using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Presentation;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-EFX-17..25 (P3.7, P3.8, P3.12): disparador, vida, influencia y apagado, sin modo Play. Usan el Banco de P2.8.
    public static partial class ChecksCoherencia
    {
        static GameObject CuboDeCombate(string nombre, Vector3 centro, Vector3 tamano)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = nombre;
            go.transform.position = centro;
            go.transform.localScale = tamano;
            Physics.SyncTransforms();
            return go;
        }

        [Coherencia("COH-EFX-17")]
        public static string Efx17_Estela()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB17_EstelaDeCohete>();
            efecto.Lanzamiento(new Vector3(0f, 1.3f, 0f), Vector3.forward, TeamId.Enemy);
            if (efecto.Instancias != 1) return "el lanzamiento no deja marca";
            if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Luz, Vector3.up)) return "el rebufo no delata (sin zona de luz)";
            if (!InfluenciaDeCampo.RuidoNuevo(new Vector3(20f, 0f, 0f), 0, out _, out _)) return "el rebufo no se oye";
            banco.Correr(3.3f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Luz, Vector3.up)) return "la marca no se va a los 3 s";
            return banco.Apagado("CB-17");
        }

        [Coherencia("COH-EFX-18")]
        public static string Efx18_Rebotes()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB18_Rebotes>();
            var chapa = CuboDeCombate("Chapa", new Vector3(0f, 1f, 5f), new Vector3(4f, 2f, 0.2f));
            try
            {
                var punto = new Vector3(0f, 1f, 4.9f);
                var col = chapa.GetComponent<Collider>();
                Projectile.AvisarImpacto(punto, Vector3.back, Vector3.forward, col, TeamId.Player);
                if (efecto.Instancias != 0) return "un tiro de frente rebota";
                Projectile.AvisarImpacto(punto, Vector3.back, new Vector3(1f, 0f, 0.2f).normalized, col, TeamId.Player);
                if (efecto.Instancias != 1 || efecto.UltimaDireccion.z >= 0f) return "el rasante no sale desviado";
                banco.Correr(0.5f);
                if (efecto.Instancias != 0) return "el trazo no se apaga";
                return banco.Apagado("CB-18");
            }
            finally { UnityEngine.Object.DestroyImmediate(chapa); }
        }

        [Coherencia("COH-EFX-19")]
        public static string Efx19_Supresion() => ConInfluencia(creados =>
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB19_Supresion>();
            var s = SoldadoDeInfluencia(creados, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), false);
            creados.Add(CuboDeCombate("Muro", new Vector3(0f, 0.6f, 0.9f), new Vector3(2f, 1.2f, 0.4f)));
            ActorRegistry.Register(s);
            var a = new Vector3(-6f, 1f, -0.8f);
            var b = new Vector3(6f, 1f, -0.8f);
            efecto.PasoDeBala(a, b, 1, TeamId.Enemy);
            if (efecto.NivelDe(s) > 0f) return "el fuego propio suprime";
            efecto.PasoDeBala(a, b, 2, TeamId.Player);
            efecto.PasoDeBala(a, b, 2, TeamId.Player);
            efecto.PasoDeBala(a, b, 3, TeamId.Player);
            if (!Mathf.Approximately(efecto.NivelDe(s), CB19_Supresion.Entra)) return "dos balas dan nivel " + efecto.NivelDe(s);
            if (InfluenciaDeCampo.FactorDeCombate(s.transform.position) >= 1f) return "suprimido y sin penalidad";
            banco.Correr(4f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.FactorDeCombate(s.transform.position) < 1f) return "la supresion no se va";
            return banco.Apagado("CB-19");
        });

        [Coherencia("COH-EFX-20")]
        public static string Efx20_Sacos()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB20_Astillado>();
            var saco = CuboDeCombate("SacoDeArena", new Vector3(0f, 0.5f, 5f), new Vector3(2f, 1f, 0.6f));
            try
            {
                var marca = saco.AddComponent<ObstacleMarker>();
                marca.ConfigurarVida(300);
                marca.ConfigurarSinRegistro();
                marca.ConfigurarSinNavMesh();
                var col = saco.GetComponent<Collider>();
                for (int i = 0; i < 3; i++)
                {
                    Projectile.AvisarImpacto(new Vector3(-0.6f + i * 0.6f, 0.5f, 4.7f), Vector3.back, Vector3.forward, col, TeamId.Player);
                    banco.Correr(0.4f);
                }
                if (marca.CurrentHealth != 195 || marca.Stage != 1) return "3 fugas dejan al saco con " + marca.CurrentHealth + " de 300";
                if (efecto.Fugas != 3) return "hay " + efecto.Fugas + " chorros";
                banco.Correr(6f, 0.2f);
                if (efecto.Instancias != 0) return "los chorros no se agotan";
                return banco.Apagado("CB-20");
            }
            finally { UnityEngine.Object.DestroyImmediate(saco); }
        }

        [Coherencia("COH-EFX-21")]
        public static string Efx21_Metralla()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB21_Metralla>();
            var muro = CuboDeCombate("Muro", new Vector3(3f, 1f, 0f), new Vector3(0.5f, 3f, 8f));
            try
            {
                EventBus.Instance.Publish(new GrenadeExplodedEvent(-1, new Vector3(0f, 0.2f, 0f)));
                if (efecto.Instancias != 1 || efecto.Alcances.Count < 8) return "la granada no tira metralla";
                bool alguno = false, frenado = false;
                foreach (var l in efecto.Alcances)
                {
                    if (l > Granada.RadioDeExplosion + 0.01f) return "un trazo pasa el radio real: " + l;
                    alguno |= l > Granada.RadioDeExplosion - 0.01f;
                    frenado |= l < 4f;
                }
                if (!alguno || !frenado) return "los trazos no muestran el radio ni la pared";
                banco.Correr(2f);
                if (efecto.Instancias != 0) return "el estallido no termina";
                return banco.Apagado("CB-21");
            }
            finally { UnityEngine.Object.DestroyImmediate(muro); }
        }

        [Coherencia("COH-EFX-22")]
        public static string Efx22_Humo()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB22_HumoTactico>();
            CB22_HumoTactico.Lanzar(Vector3.zero, 4f, 10f);
            banco.Correr(3f);
            var centro = efecto.CentroDe(0);
            if (centro.sqrMagnitude < 0.1f) return "el humo no deriva con el viento";
            var medio = centro + Vector3.up;
            if (!InfluenciaDeCampo.TapaLaVision(medio + Vector3.left * 8f, medio + Vector3.right * 8f)) return "el humo no tapa la vista";
            banco.Correr(8f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Hay(TipoDeInfluencia.Humo)) return "el humo no se disipa";
            return banco.Apagado("CB-22");
        }

        [Coherencia("COH-EFX-23")]
        public static string Efx23_Lanzallamas()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB23_Lanzallamas>();
            var boca = new Vector3(0f, 1.3f, 0f);
            for (int i = 0; i < 10; i++) CB23_Lanzallamas.Emitir(boca, Vector3.forward, 0.1f);
            if (efecto.Instancias != 1) return "un chorro quieto deja " + efecto.Instancias + " parches";
            bool fuego = false;
            for (float z = 2f; z <= 9f; z += 0.5f) fuego |= InfluenciaDeCampo.Consultar(TipoDeInfluencia.Fuego, new Vector3(0f, 0.3f, z));
            if (!fuego) return "el parche no es zona de fuego";
            banco.Correr(8.5f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Hay(TipoDeInfluencia.Fuego)) return "el fuego no se apaga a los 8 s";
            return banco.Apagado("CB-23");
        }

        [Coherencia("COH-EFX-24")]
        public static string Efx24_Mortero()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB24_Mortero>();
            CB24_Mortero.Anunciar(Vector3.zero, 1.8f);
            if (efecto.Avisos != 1 || !InfluenciaDeCampo.HaciaAfuera(new Vector3(1f, 0.5f, 0f), out _)) return "sin aviso esquivable";
            banco.Correr(1.8f);
            CB24_Mortero.Impactar(Vector3.zero);
            if (efecto.Avisos != 0 || InfluenciaDeCampo.Hay(TipoDeInfluencia.Peligro)) return "el aviso sigue despues del impacto";
            if (efecto.Instancias != 1) return "sin columna de impacto";
            banco.Correr(3.5f);
            if (efecto.Instancias != 0) return "el impacto no termina";
            return banco.Apagado("CB-24");
        }

        [Coherencia("COH-EFX-25")]
        public static string Efx25_Bengala()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB25_Bengala>();
            CB25_Bengala.Lanzar(Vector3.zero);
            banco.Correr(2f);
            if (efecto.Instancias != 1 || !InfluenciaDeCampo.Consultar(TipoDeInfluencia.Luz, Vector3.up)) return "la bengala no alumbra";
            banco.Correr(32f, 0.5f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Hay(TipoDeInfluencia.Luz)) return "la bengala no se apaga";
            return banco.Apagado("CB-25");
        }

        // F13: una malla iluminada con normales anuladas pinta NaN; el bloom lo convierte en un destello blanco que tapa media pantalla.
        [Coherencia("COH-EFX-37")]
        public static string Efx37_BengalaSinNaN()
        {
            var normales = CB25_Bengala.Tela().normals;
            if (normales.Length == 0) return "el paracaidas no tiene normales";
            foreach (var n in normales)
                if (!(Mathf.Abs(n.magnitude - 1f) < 0.01f)) return "normal degenerada en el paracaidas de la bengala: " + n;
            return null;
        }
    }
}
