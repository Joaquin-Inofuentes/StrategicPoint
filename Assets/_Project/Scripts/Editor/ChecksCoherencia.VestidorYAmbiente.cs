using System.Collections.Generic;
using System.IO;
using SP.Core;
using SP.Efectos;
using SP.Presentation;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-EFX-31/32/36 (P4.8), COH-AUD-C (P4.11) y COH-NIV-V (P4.7).
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-EFX-31")]
        public static string Efx31_Vapor()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB31_Vapor>();
            var fuga = banco.Objeto(new Vector3(0f, 0.5f, 0f)).AddComponent<PuntoDeVapor>();
            fuga.gas = true;
            var cano = banco.Objeto(new Vector3(10f, 0.5f, 0f)).AddComponent<PuntoDeVapor>();
            cano.tipo = TipoDeVapor.Tuberia;
            CB31_Vapor.Registrar(fuga);
            CB31_Vapor.Registrar(cano);
            try
            {
                banco.Correr(2f);
                if (efecto.Instancias != 2 || efecto.Chorros != 1 || efecto.Particulas == 0) return $"fuentes {efecto.Instancias}, chorros {efecto.Chorros}, particulas {efecto.Particulas}";
                if (efecto.Particulas > efecto.Tope.Particulas) return "supero el tope";
                if (!InfluenciaDeCampo.Hay(TipoDeInfluencia.Humo)) return "el vapor no tapa la vista";
                if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Aceite, fuga.transform.position)) return "no deja gas inflamable";
                InfluenciaDeCampo.Encender(fuga.transform.position, 1f);
                if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Fuego, fuga.transform.position)) return "el gas no se enciende";
                EventBus.Instance.Publish(new GrenadeExplodedEvent(0, cano.transform.position + Vector3.right * 2f));
                banco.Correr(1f);
                if (efecto.Chorros != 2) return "la tuberia impactada no pierde";
                return banco.Apagado("CB-31");
            }
            finally
            {
                CB31_Vapor.Olvidar(fuga);
                CB31_Vapor.Olvidar(cano);
            }
        }

        [Coherencia("COH-EFX-32")]
        public static string Efx32_LucesTacticas()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB32_LucesTacticas>();
            CB32_LucesTacticas.RegistrarPortador(banco.Objeto(new Vector3(0f, 1f, 0f)).transform, false);
            CB32_LucesTacticas.RegistrarPortador(banco.Objeto(new Vector3(4f, 1f, 0f)).transform, true);
            try
            {
                banco.Correr(1f);
                if (efecto.Linternas != 1 || efecto.Laseres != 1) return $"linternas {efecto.Linternas}, laseres {efecto.Laseres}";
                for (int i = 0; i < 40; i++) CB32_LucesTacticas.RegistrarPortador(banco.Objeto(new Vector3(i, 1f, 8f)).transform, false);
                banco.Correr(1f);
                if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
                CB32_LucesTacticas.QuitarAnotados();
                banco.Correr(1f);
                if (efecto.Instancias != 0) return "quedan haces sin portador";
                return banco.Apagado("CB-32");
            }
            finally { CB32_LucesTacticas.QuitarAnotados(); }
        }

        [Coherencia("COH-EFX-36")]
        public static string Efx36_LenteSucia()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB36_LenteSucia>();
            CB36_LenteSucia.Prueba = Vector3.zero;
            try
            {
                EventBus.Instance.Publish(new GrenadeExplodedEvent(0, new Vector3(40f, 0f, 0f)));
                if (efecto.Instancias != 0) return "una explosion lejana ensucia";
                EventBus.Instance.Publish(new GrenadeExplodedEvent(0, new Vector3(2f, 0f, 0f)));
                if (efecto.Instancias == 0) return "una explosion cercana no ensucia";
                for (int i = 0; i < 20; i++) EventBus.Instance.Publish(new GrenadeExplodedEvent(0, Vector3.zero));
                if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
                banco.Director.Tick(2.1f);
                // La lluvia del bioma puede dejar una gota nueva en el mismo paso.
                if (efecto.Instancias > 1) return "no se limpia sola";
                return banco.Apagado("CB-36");
            }
            finally { CB36_LenteSucia.Prueba = null; }
        }

        // COH-AUD-C: cada SfxKind del lote C da un clip > 0,1 s, pico <= 0,95, sin continua; las camas cierran el lazo.
        [Coherencia("COH-AUD-C")]
        public static List<string> AudioLoteC()
        {
            var fallas = new List<string>();
            for (var kind = SfxKind.AmbienteBosqueLluvia; kind <= SfxKind.AlarmaIndustrial; kind++)
            {
                var clip = SfxSinteticoDeCampo.Generar(kind);
                if (clip == null) { fallas.Add(kind + ": sin clip"); continue; }
                if (clip.length <= 0.1f) fallas.Add($"{kind}: dura {clip.length:F3} s");
                var d = new float[clip.samples * clip.channels];
                clip.GetData(d, 0);
                float pico = 0f;
                double suma = 0;
                foreach (var v in d)
                {
                    if (float.IsNaN(v) || float.IsInfinity(v)) { fallas.Add(kind + ": muestras no finitas"); break; }
                    pico = Mathf.Max(pico, Mathf.Abs(v));
                    suma += v;
                }
                if (pico > 0.95f || pico < 0.2f) fallas.Add($"{kind}: pico {pico:F3}");
                double media = suma / d.Length;
                if (System.Math.Abs(media) > 0.005) fallas.Add($"{kind}: componente continua {media:F4}");
                bool lazo = kind <= SfxKind.AmbienteValleViento;
                float salto = Mathf.Abs(d[0] - d[d.Length - 1]);
                if (lazo && salto > 0.25f) fallas.Add($"{kind}: salto en la costura del lazo {salto:F3}");
            }
            if (AmbienteDeBioma.CamaDe("SC_MainMenu", BiomaDeCampo.Bosque) != null) fallas.Add("hay ambiente en el menu");
            if (AmbienteDeBioma.CamaDe("SC_Nivel4", BiomaDeCampo.Industrial) != SfxKind.AmbienteIndustria) fallas.Add("la refineria no suena a industria");
            return fallas;
        }

        [Coherencia("COH-NIV-V")]
        public static List<string> Niv_Vestido()
        {
            var fallas = new List<string>();
            foreach (var escena in NivelesNuevosBuilder.Escenas)
            {
                if (!File.Exists(KitDePlano.Dir + escena + ".unity")) { fallas.Add(escena + ": no esta generada"); continue; }
                foreach (var f in VestidorDeNivel.Comprobar(escena)) fallas.Add(escena + ": " + f);
            }
            return fallas;
        }
    }
}
