// VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios
// Catálogo de los 9 archivos de origen no confirmado y lógica idempotente (sin UnityEngine) que escribe el reemplazo propio
// con el mismo nombre de archivo. El .meta NUNCA se toca: el GUID y las importaciones quedan como las dejó W28. Si falta el
// .meta o su GUID no es el esperado, el archivo se omite y se informa (escribir sin .meta haría que Unity inventara otro GUID).
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace DaVinci.VFXFinal.Editor.Cursada
{
    public enum TipoReemplazo
    {
        Png,
        JpegGris,
        FbxAscii,
    }

    public sealed class Reemplazo
    {
        public Reemplazo(string id, string ruta, string guid, TipoReemplazo tipo, int ancho, int alto, bool conAlfa, string sha256Original, Func<byte[]> generar)
        {
            Id = id;
            RutaRelativa = ruta;
            Guid = guid;
            Tipo = tipo;
            Ancho = ancho;
            Alto = alto;
            ConAlfa = conAlfa;
            Sha256Original = sha256Original;
            Generar = generar;
        }

        public string Id { get; }

        /// <summary>Ruta bajo Assets/E_VFX/Cursada/, con barras normales.</summary>
        public string RutaRelativa { get; }

        public string Guid { get; }

        public TipoReemplazo Tipo { get; }

        /// <summary>Dimensiones del original (0 en el FBX).</summary>
        public int Ancho { get; }

        public int Alto { get; }

        public bool ConAlfa { get; }

        /// <summary>SHA-256 del archivo de cursada que se reemplaza (para comprobar que ya no está).</summary>
        public string Sha256Original { get; }

        public Func<byte[]> Generar { get; }
    }

    public static class CursadaReemplazosCatalogo
    {
        public const string RaizAssets = "Assets/E_VFX/Cursada/";

        public static readonly IReadOnlyList<Reemplazo> Todos = new List<Reemplazo>
        {
            new Reemplazo("impact181", "Parcial 2/F_Fogonazo/impact (181).png", "ca81efd3ee72eaf4c9f5d2cfb98d0e5a", TipoReemplazo.Png, 256, 256, false,
                "d6a7d09ba651a3912f4f0b0c65be3a15b222808c85420a97630b01279da5b2bc", () => PngCodec.Codificar(CursadaTexturasPropias.ImpactoNaranja())),
            new Reemplazo("impact65", "Parcial 2/F_Fogonazo/impact (65).png", "13a791b2f4c29634290aad46c3dd135f", TipoReemplazo.Png, 256, 256, false,
                "168a19b9f0db9ed12b2cd2e54200bfc8fbdbe428fb039c766a243f04a61d219e", () => PngCodec.Codificar(CursadaTexturasPropias.ImpactoDorado())),
            new Reemplazo("fogonazo", "Parcial 2/F_Fogonazo/Fogonazo.png", "1490c79ed1e3e8443832fe3b899eca1d", TipoReemplazo.Png, 256, 256, true,
                "8bd5f023c074e9cdff1cc075d1bae015b2bbd1b6aa011080dd154d688f64f5cd", () => PngCodec.Codificar(CursadaTexturasPropias.Fogonazo())),
            new Reemplazo("sangre", "Parcial 2/F_Sangre/VFX_S_Sangre.png", "2f3a78d305fb4944fbcba3b4f309d36f", TipoReemplazo.Png, 445, 280, true,
                "7fb6f2db3651679926af64087a8127c0e35b4837fb8eef2a3185211c602ee126", () => PngCodec.Codificar(CursadaTexturasPropias.Sangre())),
            new Reemplazo("nieve", "Shaders/particulas/nieve.png", "8510dbbbb611f154cb6691efd06ad343", TipoReemplazo.Png, 168, 155, true,
                "d92b10f07c873160aa28a063e876c5bb7c4cb725839996e1869a66ca52afc38f", () => PngCodec.Codificar(CursadaTexturasPropias.Nieve())),
            new Reemplazo("copo", "Shaders/particulas/copo de nieve.png", "7a7bda3053e42b543a63397f6391e863", TipoReemplazo.Png, 187, 232, true,
                "9977f4e72650d2c661e5051ec38b2c3922d716406139794d43970eb5178da947", () => PngCodec.Codificar(CursadaTexturasPropias.Copo())),
            new Reemplazo("humo", "Shaders/particulas/Neblina/smoke (3).png", "8e3272285d88f9142816541dda4d0021", TipoReemplazo.Png, 128, 128, true,
                "8805b14ce743e0eae79a318483af5b7481e1553d7a4b15678fc8a975e6dce4da", () => PngCodec.Codificar(CursadaTexturasPropias.Humo())),
            new Reemplazo("niebla", "Shaders/Transparentes/Niebladesplazamiento/836f54b5ec6effccfe450922f05ed3fdc8013bc8.jpeg", "0785bb6700fce6044849e096692ce4fe",
                TipoReemplazo.JpegGris, 1024, 1024, false, "3ca4e142d4e4640e80d523511c7f81a77b713d8ca80599abbb8577e4917ac936",
                () => JpegGrisCodec.Codificar(CursadaTexturasPropias.NieblaGris(), 1024, 1024, 90)),
            new Reemplazo("cupula", "Shaders/Transparentes/Niebladesplazamiento/Cupula.fbx", "bfce20aa4ad6e2f45915f71fba20744c", TipoReemplazo.FbxAscii, 0, 0, false,
                "53e4380e8ed8db5adf6b1f20f33b57277f0a16dd731b16831cb4ec3e10fd7f3b", () => CursadaCupulaPropia.Fbx()),
        };

        public static string Sha256(byte[] datos)
        {
            using (SHA256 h = SHA256.Create())
            {
                byte[] d = h.ComputeHash(datos);
                var c = new char[d.Length * 2];
                const string hex = "0123456789abcdef";
                for (int i = 0; i < d.Length; i++)
                {
                    c[i * 2] = hex[d[i] >> 4];
                    c[(i * 2) + 1] = hex[d[i] & 15];
                }

                return new string(c);
            }
        }

        /// <summary>Lee el GUID del .meta de un archivo; null si falta o no tiene.</summary>
        public static string LeerGuid(string rutaArchivo)
        {
            string meta = rutaArchivo + ".meta";
            if (!File.Exists(meta))
            {
                return null;
            }

            Match m = Regex.Match(File.ReadAllText(meta), @"^guid:\s*([0-9a-f]{32})\s*$", RegexOptions.Multiline);
            return m.Success ? m.Groups[1].Value : null;
        }
    }

    public enum EstadoReemplazo
    {
        SinCambios,
        Escrito,
        OriginalReemplazado,
        FaltaMeta,
        GuidDistinto,
        ErrorEscritura,
    }

    public sealed class ResultadoReemplazo
    {
        public string Id;
        public string Ruta;
        public EstadoReemplazo Estado;
        public string Detalle;
    }

    public sealed class ResultadoReemplazos
    {
        public readonly List<ResultadoReemplazo> Items = new List<ResultadoReemplazo>();

        public int Escritos
        {
            get
            {
                int n = 0;
                foreach (ResultadoReemplazo r in Items)
                {
                    n += r.Estado == EstadoReemplazo.Escrito || r.Estado == EstadoReemplazo.OriginalReemplazado ? 1 : 0;
                }

                return n;
            }
        }

        public int Errores
        {
            get
            {
                int n = 0;
                foreach (ResultadoReemplazo r in Items)
                {
                    n += r.Estado == EstadoReemplazo.FaltaMeta || r.Estado == EstadoReemplazo.GuidDistinto || r.Estado == EstadoReemplazo.ErrorEscritura ? 1 : 0;
                }

                return n;
            }
        }
    }

    public static class CursadaReemplazos
    {
        /// <summary>
        /// Genera los 9 reemplazos bajo <paramref name="raizCursada"/> (carpeta Assets/E_VFX/Cursada). Con
        /// <paramref name="escribir"/> en false sólo informa qué cambiaría. Es idempotente: una segunda corrida no escribe nada.
        /// </summary>
        public static ResultadoReemplazos Aplicar(string raizCursada, bool escribir, Action<string> log = null)
        {
            var res = new ResultadoReemplazos();
            foreach (Reemplazo r in CursadaReemplazosCatalogo.Todos)
            {
                string ruta = Path.Combine(raizCursada, r.RutaRelativa.Replace('/', Path.DirectorySeparatorChar));
                var item = new ResultadoReemplazo { Id = r.Id, Ruta = r.RutaRelativa };
                res.Items.Add(item);

                string guid = CursadaReemplazosCatalogo.LeerGuid(ruta);
                if (guid == null)
                {
                    item.Estado = EstadoReemplazo.FaltaMeta;
                    item.Detalle = "no hay .meta (¿W28 no aplicado?): no se escribe para no cambiar el GUID";
                }
                else if (guid != r.Guid)
                {
                    item.Estado = EstadoReemplazo.GuidDistinto;
                    item.Detalle = "el .meta tiene GUID " + guid + " y se esperaba " + r.Guid;
                }
                else
                {
                    byte[] nuevo = r.Generar();
                    byte[] actual = File.Exists(ruta) ? File.ReadAllBytes(ruta) : null;
                    if (actual != null && CursadaReemplazosCatalogo.Sha256(actual) == CursadaReemplazosCatalogo.Sha256(nuevo))
                    {
                        item.Estado = EstadoReemplazo.SinCambios;
                    }
                    else
                    {
                        bool eraOriginal = actual != null && CursadaReemplazosCatalogo.Sha256(actual) == r.Sha256Original;
                        item.Estado = eraOriginal ? EstadoReemplazo.OriginalReemplazado : EstadoReemplazo.Escrito;
                        item.Detalle = nuevo.Length + " bytes";
                        if (escribir)
                        {
                            try
                            {
                                File.WriteAllBytes(ruta, nuevo);
                            }
                            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                            {
                                item.Estado = EstadoReemplazo.ErrorEscritura;
                                item.Detalle = e.Message;
                            }
                        }
                    }
                }

                log?.Invoke(item.Id + ": " + item.Estado + (string.IsNullOrEmpty(item.Detalle) ? string.Empty : " (" + item.Detalle + ")"));
            }

            return res;
        }
    }
}
