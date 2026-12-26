using System;
using System.Collections.Generic;
using SP.Core;
using SP.Efectos;
using SP.Vehicles;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-CTX-01/02, COH-VES-01 y COH-EFX-01a..e (P2.3, P2.4, P2.5). Sin modo Play.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-CTX-01")]
        public static List<string> Ctx01_BiomaYSuperficie()
        {
            var fallas = new List<string>();
            var n1 = new ContextoDeNivel("SC_Gameplay");
            var n2 = new ContextoDeNivel("SC_Operacion");
            void Caso(ContextoDeNivel c, float x, float z, BiomaDeCampo bioma, SuperficieDeCampo superficie)
            {
                var p = new Vector3(x, 0f, z);
                var b = c.BiomaEn(p);
                var s = c.SuperficieSinCollider(p);
                if (b != bioma || s != superficie) fallas.Add($"{c.Escena} ({x},{z}): {b}/{s}, se esperaba {bioma}/{superficie}");
            }
            Caso(n1, 0f, 0f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Tierra);
            Caso(n1, 4f, 110f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Tierra);
            Caso(n1, 30f, 200f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Tierra);
            Caso(n1, 8f, 260f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Tierra);
            Caso(n2, 0f, -350f, BiomaDeCampo.Bosque, SuperficieDeCampo.Tierra);     // camino de aproximacion
            Caso(n2, 0f, -200f, BiomaDeCampo.Bosque, SuperficieDeCampo.Barro);      // cuartel
            Caso(n2, 0f, -15f, BiomaDeCampo.Bosque, SuperficieDeCampo.Asfalto);     // calle de salida
            Caso(n2, 0f, 80f, BiomaDeCampo.Ruta, SuperficieDeCampo.Asfalto);        // autopista
            Caso(n2, -150f, 200f, BiomaDeCampo.Ruta, SuperficieDeCampo.Tierra);     // desierto junto a la ruta
            Caso(n2, 290f, 228f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Asfalto);   // calle principal
            Caso(n2, 312f, 218f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Hormigon);  // plaza
            Caso(n2, 350f, 260f, BiomaDeCampo.Ciudad, SuperficieDeCampo.Hormigon);  // manzana
            return fallas;
        }

        [Coherencia("COH-CTX-02")]
        public static List<string> Ctx02_Paleta()
        {
            var fallas = new List<string>();
            foreach (var (nombre, c, esLuz) in PaletaDeCampo.Todos())
            {
                float max = Mathf.Max(c.r, c.g, c.b), min = Mathf.Min(c.r, c.g, c.b);
                if (min > 0.95f) fallas.Add(nombre + ": blanco puro");
                if (!esLuz && max > 0f && (max - min) / max > 0.8f) fallas.Add(nombre + ": saturacion > 0,8");
            }
            return fallas;
        }

        [Coherencia("COH-VES-01")]
        public static List<string> Ves01_Vestido()
        {
            var fallas = new List<string>();
            foreach (var escena in new[] { "SC_Operacion", "SC_Gameplay", "SC_Nivel3" })
            {
                int semilla = VestidoDeContexto.SemillaDe(escena);
                var a = VestidoDeContexto.Generar(escena, semilla);
                var b = VestidoDeContexto.Generar(escena, semilla);
                if (a.Sitios.Count == 0 || a.Sitios.Count != b.Sitios.Count) { fallas.Add(escena + ": cantidad de sitios distinta o cero"); continue; }
                var porTramo = new Dictionary<int, int>();
                for (int i = 0; i < a.Sitios.Count; i++)
                {
                    var s = a.Sitios[i];
                    if (s.Centro != b.Sitios[i].Centro || s.Radio != b.Sitios[i].Radio) fallas.Add($"{escena}: la semilla no repite el sitio {i}");
                    if (ContextoDeNivel.EnRutaDeVehiculos(escena, s.Centro, s.Radio)) fallas.Add($"{escena}: {s.Tipo} sobre una ruta en {s.Centro}");
                    if (!VestidoDeContexto.LejosDeObjetivos(escena, s.Centro, s.Radio)) fallas.Add($"{escena}: {s.Tipo} pegado a una puerta u objetivo en {s.Centro}");
                    porTramo.TryGetValue(s.Tramo, out int n);
                    porTramo[s.Tramo] = n + 1;
                }
                foreach (var t in porTramo)
                    if (t.Value > VestidoDeContexto.MaximoPorTramo) fallas.Add($"{escena}: {t.Value} sitios en el tramo {t.Key}");
            }
            return fallas;
        }

        [Coherencia("COH-EFX-01a")]
        public static string Efx01a_DosCintas() => ConHuellas((director, huellas) =>
        {
            var tanque = TanqueDePrueba(new Vector3(0f, 1f, 0f));
            Manejar(director, tanque, 30f, 0.2f);
            if (huellas.Instancias < 150) return $"{huellas.Instancias} segmentos en 30 m";
            var v = new List<Vector3>();
            huellas.CopiarVertices(v);
            float izq = 0f, der = 0f; int ni = 0, nd = 0;
            foreach (var p in v)
                if (p.x < 0f) { izq += p.x; ni++; } else { der += p.x; nd++; }
            if (ni == 0 || nd == 0) return "no hay dos cintas";
            float separacion = der / nd - izq / ni, trocha = 2.2f - CintaDeSuelo.AnchoDeOruga;
            return Mathf.Abs(separacion - trocha) <= trocha * 0.1f ? null : $"separacion {separacion:0.00} m, trocha {trocha:0.00}";
        });

        [Coherencia("COH-EFX-01b")]
        public static string Efx01b_SigueLaRampa() => ConHuellas((director, huellas) =>
        {
            var rampa = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rampa.name = "Rampa";
            rampa.transform.SetPositionAndRotation(new Vector3(0f, 4f, 10f), Quaternion.Euler(-20f, 0f, 0f));
            rampa.transform.localScale = new Vector3(8f, 0.5f, 24f);
            Physics.SyncTransforms();
            var arriba = rampa.transform.up;
            var cara = rampa.transform.position + arriba * 0.25f;
            var frente = rampa.transform.forward;
            var tanque = TanqueDePrueba(cara - frente * 8f + Vector3.up);
            tanque.transform.rotation = Quaternion.LookRotation(frente, arriba);
            director.Tick(0.05f);
            for (int i = 0; i < 40; i++)
            {
                tanque.transform.position += frente * 0.3f;
                director.Tick(0.05f);
            }
            var v = new List<Vector3>();
            huellas.CopiarVertices(v);
            int sobre = 0;
            foreach (var p in v)
            {
                float d = Vector3.Dot(p - cara, arriba);
                if (Mathf.Abs(d) <= 0.05f) sobre++;
                else if (p.y > 0.1f) return $"vertice a {d:0.000} m de la rampa en {p}";
            }
            return sobre >= 100 ? null : $"solo {sobre} vertices sobre la rampa";
        });

        [Coherencia("COH-EFX-01c")]
        public static string Efx01c_Caducan() => ConHuellas((director, huellas) =>
        {
            var tanque = TanqueDePrueba(new Vector3(0f, 1f, 0f));
            Manejar(director, tanque, 10f, 0.2f);
            if (huellas.Instancias == 0) return "no dejo huellas";
            director.Tick(125f);
            return huellas.Instancias == 0 ? null : $"quedan {huellas.Instancias} a los 125 s";
        });

        [Coherencia("COH-EFX-01d")]
        public static string Efx01d_Tope() => ConHuellas((director, huellas) =>
        {
            var tanques = new Vehicle[6];
            for (int i = 0; i < 6; i++) tanques[i] = TanqueDePrueba(new Vector3(-20f + i * 6f, 1f, 0f));
            // 5 minutos de juego a 10 cuadros por segundo, ida y vuelta.
            void Paso(int k)
            {
                float dz = (k / 200) % 2 == 0 ? 0.4f : -0.4f;
                for (int i = 0; i < 6; i++) tanques[i].transform.position += new Vector3(0f, 0f, dz);
                director.Tick(0.1f);
            }
            for (int k = 0; k < 1000; k++) Paso(k);
            long antes = GC.GetTotalMemory(true);
            for (int k = 1000; k < 3000; k++)
            {
                Paso(k);
                if (huellas.Instancias > CintaDeSuelo.TopeGlobal) return $"{huellas.Instancias} segmentos";
            }
            long crecio = GC.GetTotalMemory(true) - antes;
            return crecio <= 256 * 1024 ? null : $"la memoria crecio {crecio} bytes";
        });

        [Coherencia("COH-EFX-01e")]
        public static string Efx01e_Quieto() => ConHuellas((director, huellas) =>
        {
            TanqueDePrueba(new Vector3(0f, 1f, 0f));
            for (int i = 0; i < 100; i++) director.Tick(0.1f);
            if (huellas.Instancias != 0) return $"quieto emitio {huellas.Instancias}";
            return RecursosCache.Cargar<Shader>("Shaders/SP_CintaDeSuelo") != null ? null : "falta el shader en Resources";
        });

        static string ConHuellas(Func<DirectorDeEfectos, CB01_HuellasDeOruga, string> prueba)
        {
            var piso = new GameObject("Piso");
            piso.AddComponent<BoxCollider>().size = new Vector3(400f, 1f, 400f);
            piso.transform.position = new Vector3(0f, -0.5f, 0f);
            DirectorDeEfectos director = null;
            try
            {
                Physics.SyncTransforms();
                AjustesDeCampo.LeerLinea(new[] { "juego" });
                director = DirectorDeEfectos.Crear("SC_TestLevel");
                var huellas = DirectorDeEfectos.Efecto<CB01_HuellasDeOruga>();
                return huellas == null ? "CB-01 no esta encendido" : prueba(director, huellas);
            }
            finally
            {
                if (director != null)
                {
                    director.Desarmar();
                    UnityEngine.Object.DestroyImmediate(director.gameObject);
                }
                AjustesDeCampo.Reiniciar();
                foreach (var v in vehiculosDePrueba)
                    if (v != null) UnityEngine.Object.DestroyImmediate(v.gameObject);
                vehiculosDePrueba.Clear();
                if (piso != null) UnityEngine.Object.DestroyImmediate(piso);
            }
        }

        static readonly List<Vehicle> vehiculosDePrueba = new List<Vehicle>();

        static Vehicle TanqueDePrueba(Vector3 posicion)
        {
            var go = new GameObject("Tanque_Prueba");
            go.transform.position = posicion;
            go.AddComponent<BoxCollider>().size = new Vector3(2.2f, 1.2f, 3.6f);
            var v = go.AddComponent<Vehicle>();
            vehiculosDePrueba.Add(v);
            CintaDeSuelo.Registrar(v);
            return v;
        }

        static void Manejar(DirectorDeEfectos director, Vehicle tanque, float metros, float paso)
        {
            director.Tick(0.05f);
            for (float d = 0f; d < metros - 0.001f; d += paso)
            {
                tanque.transform.position += tanque.transform.forward * paso;
                director.Tick(0.05f);
            }
        }
    }
}
