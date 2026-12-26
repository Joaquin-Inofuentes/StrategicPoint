using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada;
using DaVinci.VFXFinal.Cursada.Catalog;
using DaVinci.VFXFinal.Cursada.Controller;
using DaVinci.VFXFinal.Cursada.View;
using DaVinci.VFXFinal.Game.UI;
using DaVinci.VFXFinal.Integration.SP.Cursada;
using DaVinci.VFXFinal.Settings;
using SP.EditorTools;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Coherencia
{
    // P2.1 / P2.2 (7.A): sin nieve y los efectos de cursada sobre objetos del nivel. Escenario sintetico, sin Play.
    // Vive del lado de los efectos (I-2: el juego no los nombra). ChecksCoherencia.CorrerTodos las encuentra por [Coherencia].
    public static class CoherenciaNieve
    {
        static readonly string[] ProhibidasNie = { "nieve", "nevad", "snow" };
        static readonly string[] EnContextoNie = { "CU-01", "CU-02", "CU-03", "CU-04", "CU-05", "CU-06", "CU-09", "CU-10" };

        // Un piso, un vehiculo y una torre de cubos, con todos los efectos aplicados.
        static void ConEscenarioDeCursada(Action<CursadaWorld> prueba)
        {
            var creados = new List<GameObject>();
            CursadaWorld mundo = null;
            try
            {
                var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piso.transform.position = new Vector3(0f, -0.5f, 0f);
                piso.transform.localScale = new Vector3(60f, 1f, 60f);
                creados.Add(piso);
                var vehiculo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                vehiculo.transform.position = new Vector3(8f, 0.75f, 0f);
                vehiculo.transform.localScale = new Vector3(2.6f, 1.5f, 4f);
                creados.Add(vehiculo);
                var torre = GameObject.CreatePrimitive(PrimitiveType.Cube);
                torre.transform.position = new Vector3(-8f, 2.5f, 0f);
                torre.transform.localScale = new Vector3(2f, 5f, 2f);
                creados.Add(torre);
                var camara = new GameObject("CamaraCoh").AddComponent<Camera>();
                creados.Add(camara.gameObject);
                var foco = new GameObject("FocoCoh");
                creados.Add(foco);
                Physics.SyncTransforms();

                mundo = CursadaGameInstallers.BuildContext(camara, foco.transform, null);
                if (mundo == null) throw new Exception("falta VFXF_CursadaBinding");
                mundo.AddClima();
                mundo.AddBarro(new Vector3(0f, 0f, 6f), 3f);
                mundo.AddCharco(new Vector3(0f, 0f, -6f), 1.5f);
                mundo.AddNiebla(new Vector3(6f, 0f, 9f));
                mundo.AddAcumulado(vehiculo.transform, CursadaAmbiente.Ruta);
                mundo.AddParabrisas(vehiculo.transform);
                mundo.AddBaliza(torre.transform);
                mundo.AddContorno(torre.GetComponent<MeshRenderer>());
                mundo.AddHumo(vehiculo.transform);
                mundo.Tick(Vector3.zero, Vector3.zero, true, CursadaAmbiente.Ciudad);
                prueba(mundo);
            }
            finally
            {
                mundo?.Dispose();
                foreach (var go in creados)
                    if (go != null) UnityEngine.Object.DestroyImmediate(go);
            }
        }

        static bool DiceNieve(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return false;
            foreach (var p in ProhibidasNie)
                if (texto.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        [Coherencia("COH-NIE-01")]
        public static List<string> Nie01_SinPuestoNevado()
        {
            var fallas = new List<string>();
            ConEscenarioDeCursada(mundo =>
            {
                foreach (var t in mundo.Root.GetComponentsInChildren<Transform>(true))
                    if (DiceNieve(t.name) || t.name.Contains("Patrullero") || t.name.Contains("Vitrina"))
                        fallas.Add("sigue existiendo " + t.name);
            });
            if (typeof(SpCursadaEnContexto).Assembly.GetType("DaVinci.VFXFinal.Integration.SP.Cursada.SpCursadaShowcase") != null)
                fallas.Add("sigue existiendo SpCursadaShowcase");
            return fallas;
        }

        [Coherencia("COH-NIE-02")]
        public static List<string> Nie02_InterruptoresEnContexto()
        {
            var fallas = new List<string>();
            if (CursadaSwitches.Count != 10) fallas.Add("interruptores: " + CursadaSwitches.Count);
            ConEscenarioDeCursada(mundo =>
            {
                var objetos = new List<GameObject>();
                foreach (var codigo in EnContextoNie)
                {
                    mundo.ObjectsOf(codigo, objetos);
                    if (objetos.Count == 0) { fallas.Add(codigo + ": sin objetos"); continue; }
                    if (!objetos.Exists(o => o.activeSelf)) fallas.Add(codigo + ": no enciende");
                    mundo.SetStationVisible(codigo, false);
                    if (objetos.Exists(o => o.activeSelf)) fallas.Add(codigo + ": no apaga");
                    mundo.SetStationVisible(codigo, true);
                    if (!objetos.Exists(o => o.activeSelf)) fallas.Add(codigo + ": no vuelve");
                }
                mundo.Tick(Vector3.zero, Vector3.zero, false, CursadaAmbiente.Ciudad);
                mundo.ObjectsOf("CU-04", objetos);
                if (objetos.Exists(o => o.activeSelf)) fallas.Add("CU-04: encendida sin alerta");
                if (!mundo.Stamp(1, new Vector3(0f, 0f, 6f), 0.3f)) fallas.Add("CU-06: la pisada sobre el barro no se sella");
                if (mundo.Stamp(2, new Vector3(20f, 0f, 20f), 0.3f)) fallas.Add("CU-06: sella fuera del barro");
            });
            // CU-07 y CU-08 son pasadas de pantalla: las filtra el instalador.
            var ajustes = DaVinci.VFXFinal.Integration.SP.Bootstrap.SpSettingsHub.Service;
            if (ajustes == null)
            {
                var binding = CursadaBindingAsset.Load();
                if (binding == null || binding.PixelateMaterial == null || binding.DitherMaterial == null)
                    fallas.Add("CU-07/CU-08: sin material de pasada");
                if (!CursadaGameInstallers.PasadaEncendida(null, CursadaPass.Pixelate)) fallas.Add("CU-07: apagada sin ajustes");
            }
            return fallas;
        }

        [Coherencia("COH-NIE-03")]
        public static List<string> Nie03_TextosSinNieve()
        {
            var textos = new List<string>();
            for (int i = 0; i < CursadaSwitches.Count; i++) textos.Add(CursadaSwitches.Name(i));
            foreach (var info in CursadaCatalog.All())
            {
                textos.Add(info.Name);
                textos.Add(info.Where);
            }
            foreach (var pagina in OptionsCatalog.Build())
                foreach (var fila in pagina.Rows)
                {
                    textos.Add(fila.Label);
                    textos.Add(fila.Hint);
                }
            var fallas = new List<string>();
            foreach (var t in textos)
                if (DiceNieve(t)) fallas.Add(t);
            return fallas;
        }

        [Coherencia("COH-NIE-04")]
        public static List<string> Nie04_SinAlbedoBlanco()
        {
            var fallas = new List<string>();
            ConEscenarioDeCursada(mundo =>
            {
                foreach (var r in mundo.Root.GetComponentsInChildren<Renderer>(true))
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) continue;
                        foreach (var propiedad in new[] { "_BaseColor", "_Color", "_Color_1" })
                        {
                            if (!m.HasProperty(propiedad)) continue;
                            Color.RGBToHSV(m.GetColor(propiedad), out _, out float s, out float v);
                            if (v > 0.85f && s < 0.1f) fallas.Add(r.name + " " + m.name + " " + propiedad);
                        }
                    }
            });
            return fallas;
        }
    }
}
