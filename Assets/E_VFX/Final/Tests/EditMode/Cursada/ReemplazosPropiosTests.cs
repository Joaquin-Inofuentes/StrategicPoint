// VFXFinal · WP-28b · pruebas de los reemplazos propios de los 9 assets de cursada de origen no confirmado.
// Las pruebas "Disco_*" miran Assets/E_VFX/Cursada del proyecto (se ignoran si W28 aún no está aplicado); el resto trabaja en
// carpetas temporales y no depende de nada del proyecto.
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Editor.Cursada;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    [Category("Cursada")]
    public sealed class ReemplazosPropiosTests
    {
        /// <summary>Variable de entorno que reemplaza la raíz revisada (para correr sin el Editor, como la de ArchitectureTests).</summary>
        private const string RaizOverride = "VFXFINAL_CURSADA_ROOT";

        private static string RaizProyecto
        {
            get
            {
                string forzada = Environment.GetEnvironmentVariable(RaizOverride);
                return !string.IsNullOrEmpty(forzada)
                    ? forzada
                    : Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? string.Empty, "Assets", "E_VFX", "Cursada");
            }
        }

        // ------------------------------------------------------------------ catálogo y generadores (sin disco del proyecto)

        [Test]
        public void Catalogo_TieneNueveArchivosConGuidYHashUnicos()
        {
            Assert.AreEqual(9, CursadaReemplazosCatalogo.Todos.Count);
            var guids = new HashSet<string>();
            var rutas = new HashSet<string>();
            var hashes = new HashSet<string>();
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                StringAssert.IsMatch("^[0-9a-f]{32}$", r.Guid, r.Id);
                StringAssert.IsMatch("^[0-9a-f]{64}$", r.Sha256Original, r.Id);
                Assert.IsTrue(guids.Add(r.Guid), "GUID repetido " + r.Id);
                Assert.IsTrue(rutas.Add(r.RutaRelativa), "ruta repetida " + r.Id);
                Assert.IsTrue(hashes.Add(r.Sha256Original), "hash repetido " + r.Id);
            }
        }

        [Test]
        public void Generadores_SonDeterministasYNoSonLosOriginales()
        {
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                byte[] a = Gen(r);
                byte[] b = r.Generar();
                CollectionAssert.AreEqual(a, b, r.Id + ": no es determinista");
                Assert.AreNotEqual(r.Sha256Original, CursadaReemplazosCatalogo.Sha256(a), r.Id + ": coincide con el original de cursada");
            }
        }

        [Test]
        public void Generadores_TienenLasDimensionesDelOriginal()
        {
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                byte[] datos = Gen(r);
                if (r.Tipo == TipoReemplazo.Png)
                {
                    Assert.IsTrue(PngCodec.TryLeerTamano(datos, out int w, out int h), r.Id);
                    Assert.AreEqual(r.Ancho, w, r.Id + " ancho");
                    Assert.AreEqual(r.Alto, h, r.Id + " alto");
                }
                else if (r.Tipo == TipoReemplazo.JpegGris)
                {
                    Assert.IsTrue(JpegGrisCodec.TryLeerTamano(datos, out int w, out int h, out int c), r.Id);
                    Assert.AreEqual(r.Ancho, w, r.Id + " ancho");
                    Assert.AreEqual(r.Alto, h, r.Id + " alto");
                    Assert.AreEqual(1, c, r.Id + " componentes (el original era de 1 canal)");
                }
            }
        }

        [Test]
        public void Generadores_Png_TienenAlfaRazonable()
        {
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                if (r.Tipo == TipoReemplazo.Png)
                {
                    AssertAlfa(r, Gen(r));
                }
            }
        }

        [Test]
        public void Generadores_Niebla_EsGrisParejaYRepite()
        {
            byte[] g = CursadaTexturasPropias.NieblaGris();
            const int n = 1024;
            double suma = 0.0;
            for (int i = 0; i < g.Length; i++)
            {
                suma += g[i];
            }

            double media = suma / g.Length;
            double var = 0.0;
            for (int i = 0; i < g.Length; i++)
            {
                var += (g[i] - media) * (g[i] - media);
            }

            Assert.That(media, Is.InRange(60.0, 150.0), "media de gris");
            Assert.That(Math.Sqrt(var / g.Length), Is.GreaterThan(25.0), "contraste");

            double costura = 0.0;
            double vecino = 0.0;
            for (int y = 0; y < n; y++)
            {
                costura += Math.Abs(g[(y * n)] - g[(y * n) + n - 1]);
                vecino += Math.Abs(g[(y * n) + 511] - g[(y * n) + 512]);
            }

            Assert.That(costura, Is.LessThan((vecino * 2.5) + n), "la textura debe repetir sin costura");
        }

        [Test]
        public void Cupula_EsUnHemisferioDeRadioUnoConNormalesAfuera()
        {
            string texto = System.Text.Encoding.UTF8.GetString(CursadaCupulaPropia.Fbx());
            AssertCupula(texto);
        }

        [Test]
        public void Cupula_FbxAscii_TieneLasSeccionesQueUnityNecesita()
        {
            string t = System.Text.Encoding.UTF8.GetString(CursadaCupulaPropia.Fbx());
            foreach (string clave in new[] { "FBXVersion: 7400", "GlobalSettings:", "Objects:", "Connections:", "Geometry: 1000", "Model: 2000", "Material: 3000", "LayerElementNormal", "LayerElementUV" })
            {
                StringAssert.Contains(clave, t);
            }
        }

        // ------------------------------------------------------------------ la herramienta, en carpetas temporales

        [Test]
        public void Aplicar_EscribeNueveArchivosYUnaSegundaCorridaNoCambiaNada()
        {
            string raiz = NuevaRaizConMetas(true);
            try
            {
                var metasAntes = LeerMetas(raiz);
                ResultadoReemplazos r1 = CursadaReemplazos.Aplicar(raiz, true);
                Assert.AreEqual(0, r1.Errores);
                Assert.AreEqual(9, r1.Escritos);
                foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
                {
                    Assert.IsTrue(File.Exists(Ruta(raiz, r)), r.Id);
                }

                ResultadoReemplazos r2 = CursadaReemplazos.Aplicar(raiz, true);
                Assert.AreEqual(0, r2.Escritos, "no es idempotente");
                Assert.AreEqual(0, r2.Errores);
                CollectionAssert.AreEquivalent(metasAntes, LeerMetas(raiz), "la herramienta tocó un .meta");
            }
            finally
            {
                Directory.Delete(raiz, true);
            }
        }

        [Test]
        public void Aplicar_SoloInforma_CuandoEscribirEsFalso()
        {
            string raiz = NuevaRaizConMetas(true);
            try
            {
                ResultadoReemplazos r = CursadaReemplazos.Aplicar(raiz, false);
                Assert.AreEqual(9, r.Escritos, "informa 9 cambios pendientes");
                foreach (Reemplazo it in CursadaReemplazosCatalogo.Todos)
                {
                    Assert.IsFalse(File.Exists(Ruta(raiz, it)), it.Id + " se escribió en modo informe");
                }
            }
            finally
            {
                Directory.Delete(raiz, true);
            }
        }

        [Test]
        public void Aplicar_RepisaUnArchivoModificadoSinTocarLosDemas()
        {
            string raiz = NuevaRaizConMetas(true);
            try
            {
                CursadaReemplazos.Aplicar(raiz, true);
                Reemplazo humo = CursadaReemplazosCatalogo.Todos[6];
                File.WriteAllBytes(Ruta(raiz, humo), new byte[] { 1, 2, 3 });
                ResultadoReemplazos r = CursadaReemplazos.Aplicar(raiz, true);
                Assert.AreEqual(1, r.Escritos);
                CollectionAssert.AreEqual(Gen(humo), File.ReadAllBytes(Ruta(raiz, humo)));
            }
            finally
            {
                Directory.Delete(raiz, true);
            }
        }

        [Test]
        public void Aplicar_SinMeta_NoEscribeNada()
        {
            string raiz = NuevaRaizConMetas(false);
            try
            {
                ResultadoReemplazos r = CursadaReemplazos.Aplicar(raiz, true);
                Assert.AreEqual(9, r.Errores);
                foreach (ResultadoReemplazo it in r.Items)
                {
                    Assert.AreEqual(EstadoReemplazo.FaltaMeta, it.Estado);
                }

                foreach (Reemplazo it in CursadaReemplazosCatalogo.Todos)
                {
                    Assert.IsFalse(File.Exists(Ruta(raiz, it)), it.Id);
                }
            }
            finally
            {
                Directory.Delete(raiz, true);
            }
        }

        [Test]
        public void Aplicar_ConGuidDistinto_NoEscribeEseArchivo()
        {
            string raiz = NuevaRaizConMetas(true);
            try
            {
                Reemplazo copo = CursadaReemplazosCatalogo.Todos[5];
                File.WriteAllText(Ruta(raiz, copo) + ".meta", "fileFormatVersion: 2\nguid: 00000000000000000000000000000001\n");
                ResultadoReemplazos r = CursadaReemplazos.Aplicar(raiz, true);
                Assert.AreEqual(1, r.Errores);
                Assert.AreEqual(EstadoReemplazo.GuidDistinto, r.Items[5].Estado);
                Assert.IsFalse(File.Exists(Ruta(raiz, copo)));
                Assert.AreEqual(8, r.Escritos);
            }
            finally
            {
                Directory.Delete(raiz, true);
            }
        }

        // ------------------------------------------------------------------ lo que quedó en el proyecto

        [Test]
        public void Disco_LosNueveArchivosTienenElGuidDeW28YYaNoSonLosOriginales()
        {
            string raiz = RaizProyectoOIgnorar();
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                string ruta = Ruta(raiz, r);
                Assert.IsTrue(File.Exists(ruta), r.Id + ": falta el archivo");
                Assert.AreEqual(r.Guid, CursadaReemplazosCatalogo.LeerGuid(ruta), r.Id + ": GUID distinto del de W28");
                Assert.AreNotEqual(r.Sha256Original, CursadaReemplazosCatalogo.Sha256(File.ReadAllBytes(ruta)), r.Id + ": sigue siendo el original de cursada (correr VFXFinal/Cursada/Generar reemplazos propios)");
            }
        }

        [Test]
        public void Disco_ElContenidoEsElQueGeneraElCodigo()
        {
            string raiz = RaizProyectoOIgnorar();
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                byte[] disco = File.ReadAllBytes(Ruta(raiz, r));
                if (r.Tipo == TipoReemplazo.JpegGris)
                {
                    Assert.IsTrue(JpegGrisCodec.TryLeerTamano(disco, out int w, out int h, out int c), r.Id);
                    Assert.AreEqual(r.Ancho, w);
                    Assert.AreEqual(r.Alto, h);
                    Assert.AreEqual(1, c);
                }
                else
                {
                    CollectionAssert.AreEqual(Gen(r), disco, r.Id + ": difiere de lo que genera el código");
                }
            }
        }

        [Test]
        public void Disco_AlfaYDimensionesDeLosPng()
        {
            string raiz = RaizProyectoOIgnorar();
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                if (r.Tipo == TipoReemplazo.Png)
                {
                    AssertAlfa(r, File.ReadAllBytes(Ruta(raiz, r)));
                }
            }
        }

        [Test]
        public void Disco_LaCupulaConservaElTamanoConElScaleDelMeta()
        {
            string raiz = RaizProyectoOIgnorar();
            Reemplazo c = CursadaReemplazosCatalogo.Todos[8];
            string meta = File.ReadAllText(Ruta(raiz, c) + ".meta");
            StringAssert.Contains("globalScale: " + (int)CursadaCupulaPropia.GlobalScaleDelMeta, meta, "cambió el globalScale del .meta de Cupula.fbx: regenerar con otro radio");
            AssertCupula(File.ReadAllText(Ruta(raiz, c)));
        }

        // ------------------------------------------------------------------ ayudas

        private static readonly Dictionary<string, byte[]> Cache = new Dictionary<string, byte[]>();

        /// <summary>Genera una vez por corrida (algunos reemplazos tardan segundos).</summary>
        private static byte[] Gen(Reemplazo r)
        {
            if (!Cache.TryGetValue(r.Id, out byte[] datos))
            {
                datos = r.Generar();
                Cache[r.Id] = datos;
            }

            return datos;
        }

        private static string RaizProyectoOIgnorar()
        {
            string raiz = RaizProyecto;
            if (!Directory.Exists(raiz))
            {
                Assert.Ignore("Assets/E_VFX/Cursada no existe: W28 todavía no está aplicado.");
            }

            return raiz;
        }

        private static string Ruta(string raiz, Reemplazo r)
        {
            return Path.Combine(raiz, r.RutaRelativa.Replace('/', Path.DirectorySeparatorChar));
        }

        private static string NuevaRaizConMetas(bool conMetas)
        {
            string raiz = Path.Combine(Path.GetTempPath(), "vfxf_w28b_" + System.Guid.NewGuid().ToString("N"));
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                string ruta = Ruta(raiz, r);
                Directory.CreateDirectory(Path.GetDirectoryName(ruta) ?? raiz);
                if (conMetas)
                {
                    File.WriteAllText(ruta + ".meta", "fileFormatVersion: 2\nguid: " + r.Guid + "\n");
                }
            }

            return raiz;
        }

        private static List<string> LeerMetas(string raiz)
        {
            var l = new List<string>();
            foreach (string f in Directory.GetFiles(raiz, "*.meta", SearchOption.AllDirectories))
            {
                l.Add(Path.GetFileName(f) + "=" + File.ReadAllText(f));
            }

            return l;
        }

        private static void AssertAlfa(Reemplazo r, byte[] png)
        {
            Assert.IsTrue(PngCodec.TryDecodificar(png, out ImagenRgba img), r.Id + ": no es un PNG legible");
            Assert.AreEqual(r.Ancho, img.Ancho, r.Id + " ancho");
            Assert.AreEqual(r.Alto, img.Alto, r.Id + " alto");
            int total = img.Ancho * img.Alto;
            int visibles = 0;
            int claros = 0;
            int amax = 0;
            int amin = 255;
            for (int i = 0; i < total; i++)
            {
                int a = img.Datos[(i * 4) + 3];
                amax = Math.Max(amax, a);
                amin = Math.Min(amin, a);
                visibles += a > 8 ? 1 : 0;
                claros += (img.Datos[i * 4] + img.Datos[(i * 4) + 1] + img.Datos[(i * 4) + 2]) / 3 > 20 ? 1 : 0;
            }

            double fraccion = (double)visibles / total;
            if (r.ConAlfa)
            {
                Assert.AreEqual(0, amin, r.Id + ": debe tener píxeles transparentes");
                Assert.That(fraccion, Is.InRange(0.03, 0.95), r.Id + ": cobertura del alfa");
                if (r.Id == "humo")
                {
                    Assert.That(amax, Is.InRange(100, 130), "humo: alfa máximo medio como el original");
                }
                else
                {
                    Assert.That(amax, Is.GreaterThanOrEqualTo(220), r.Id + ": alfa máximo");
                }
            }
            else
            {
                Assert.AreEqual(255, amin, r.Id + ": el original era opaco");
                Assert.That((double)claros / total, Is.InRange(0.05, 0.90), r.Id + ": debe ser un fogonazo sobre fondo oscuro, no negro ni lleno");
            }
        }

        private static void AssertCupula(string texto)
        {
            Assert.IsTrue(CursadaCupulaPropia.TryLeer(texto, out double[] v, out int[] idx), "FBX ilegible");
            Assert.AreEqual(0, v.Length % 3);
            Assert.AreEqual(0, idx.Length % 3);
            Assert.That(idx.Length / 3, Is.GreaterThanOrEqualTo(500), "triángulos");
            double rmax = 0.0;
            double ymin = double.MaxValue;
            double ymax = double.MinValue;
            for (int i = 0; i < v.Length; i += 3)
            {
                Assert.IsFalse(double.IsNaN(v[i] + v[i + 1] + v[i + 2]) || double.IsInfinity(v[i] + v[i + 1] + v[i + 2]));
                rmax = Math.Max(rmax, Math.Sqrt((v[i] * v[i]) + (v[i + 1] * v[i + 1]) + (v[i + 2] * v[i + 2])));
                ymin = Math.Min(ymin, v[i + 1]);
                ymax = Math.Max(ymax, v[i + 1]);
            }

            Assert.AreEqual(1.0, rmax * CursadaCupulaPropia.GlobalScaleDelMeta, 0.005, "radio en unidades de Unity");
            Assert.That(ymin, Is.GreaterThanOrEqualTo(-1e-9), "es un hemisferio superior");
            Assert.AreEqual(1.0, ymax * CursadaCupulaPropia.GlobalScaleDelMeta, 0.005, "altura");

            // G2b C-32: capa exterior (primera mitad, hacia afuera) + su gemela invertida (segunda mitad, hacia adentro), como el
            // Cupula.fbx original; sin la interior, Interior.mat (Cull Back) no se ve desde adentro de la cúpula.
            Assert.AreEqual(0, (idx.Length / 3) % 2, "capa exterior + capa interior gemela");
            int mitad = idx.Length / 2;
            for (int t = 0; t < idx.Length; t += 3)
            {
                Assert.That(idx[t + 2], Is.LessThan(0), "el último índice del polígono va negado");
                int a = idx[t];
                int b = idx[t + 1];
                int c = -idx[t + 2] - 1;
                double ax = v[a * 3];
                double ay = v[(a * 3) + 1];
                double az = v[(a * 3) + 2];
                double ux = v[b * 3] - ax;
                double uy = v[(b * 3) + 1] - ay;
                double uz = v[(b * 3) + 2] - az;
                double wx = v[c * 3] - ax;
                double wy = v[(c * 3) + 1] - ay;
                double wz = v[(c * 3) + 2] - az;
                double nx = (uy * wz) - (uz * wy);
                double ny = (uz * wx) - (ux * wz);
                double nz = (ux * wy) - (uy * wx);
                double cx = (ax + v[b * 3] + v[c * 3]) / 3.0;
                double cy = (ay + v[(b * 3) + 1] + v[(c * 3) + 1]) / 3.0;
                double cz = (az + v[(b * 3) + 2] + v[(c * 3) + 2]) / 3.0;
                double radial = (nx * cx) + (ny * cy) + (nz * cz);
                if (t < mitad)
                {
                    Assert.That(radial, Is.GreaterThan(0.0), "triángulo " + (t / 3) + " de la capa exterior mira hacia adentro");
                }
                else
                {
                    Assert.That(radial, Is.LessThan(0.0), "triángulo " + (t / 3) + " de la capa interior mira hacia afuera");
                }
            }
        }
    }
}
