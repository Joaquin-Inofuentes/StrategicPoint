// VFXFinal · WP-16c · contrato v1
// Forja de mallas propias: catálogo de nombres y despacho. Cada malla es una función pura y determinista (semilla fija)
// que devuelve un RawMesh; MeshForge.Unity.cs lo convierte en UnityEngine.Mesh. Las medidas, pivotes y canales de cada
// malla están en Docs/FORJAS.md.
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Nombres de los assets de malla (Meshes/&lt;nombre&gt;.asset).</summary>
    public static class MeshNames
    {
        public const string Tarima = "M_Tarima";
        public const string Fondo = "M_Fondo";
        public const string Placa = "M_Placa";
        public const string IconoTilde = "M_Icono_Tilde";
        public const string IconoCruz = "M_Icono_Cruz";
        public const string IconoGuion = "M_Icono_Guion";
        public const string Quad = "M_Quad";
        public const string MuroPanel = "M_Muro_Panel";
        public const string MuroPrefracturado = "M_Muro_Prefracturado";
        public const string VidrioEsquirlas = "M_Vidrio_Esquirlas";
        public const string TerrenoParche = "M_Terreno_Parche";
        public const string PastoMata = "M_Pasto_Mata";
        public const string Arbusto = "M_Arbusto";
        public const string ArbolConifera = "M_Arbol_Conifera";
        public const string LlamaCruz = "M_Llama_Cruz";
        public const string EscombroConcretoA = "M_Escombro_Concreto_A";
        public const string EscombroConcretoB = "M_Escombro_Concreto_B";
        public const string EscombroConcretoC = "M_Escombro_Concreto_C";
        public const string AstillaMadera = "M_Astilla_Madera";
        public const string TerronTierra = "M_Terron_Tierra";
        public const string EsquirlaMetal = "M_Esquirla_Metal";
        public const string SoldadoCabeza = "M_Soldado_Maniqui_Cabeza";
        public const string SoldadoTorso = "M_Soldado_Maniqui_Torso";
        public const string SoldadoPelvis = "M_Soldado_Maniqui_Pelvis";
        public const string SoldadoBrazo = "M_Soldado_Maniqui_Brazo";
        public const string SoldadoAntebrazo = "M_Soldado_Maniqui_Antebrazo";
        public const string SoldadoMuslo = "M_Soldado_Maniqui_Muslo";
        public const string SoldadoPierna = "M_Soldado_Maniqui_Pierna";
        public const string SoldadoCasco = "M_Soldado_Maniqui_Casco";
        public const string Granada = "M_Granada";
        public const string Proyectil = "M_Proyectil";
        public const string Crater = "M_Crater";
        public const string Trazadora = "M_Trazadora";
        public const string Barril = "M_Barril";
        public const string Cajon = "M_Cajon";
        public const string SacoArena = "M_Saco_Arena";

        /// <summary>Prefijo de las piezas del muro prefracturado: M_Muro_Prefracturado_E{etapa}_{indice:00}.</summary>
        public const string MuroPiezaPrefix = "M_Muro_Prefracturado_E";
    }

    public static partial class MeshForge
    {
        /// <summary>Todos los nombres de malla que genera la forja, en el orden de construcción (incluye las piezas del muro).</summary>
        public static IReadOnlyList<string> AllNames()
        {
            var names = new List<string>(BaseNames());
            IReadOnlyList<WallPiece> pieces = WallPieces();
            for (int i = 0; i < pieces.Count; i++)
            {
                names.Add(pieces[i].Name);
            }

            return names;
        }

        private static string[] BaseNames()
        {
            return new[]
            {
                MeshNames.Quad, MeshNames.Tarima, MeshNames.Fondo, MeshNames.Placa,
                MeshNames.IconoTilde, MeshNames.IconoCruz, MeshNames.IconoGuion,
                MeshNames.MuroPanel, MeshNames.MuroPrefracturado, MeshNames.VidrioEsquirlas, MeshNames.TerrenoParche,
                MeshNames.PastoMata, MeshNames.Arbusto, MeshNames.ArbolConifera, MeshNames.LlamaCruz,
                MeshNames.EscombroConcretoA, MeshNames.EscombroConcretoB, MeshNames.EscombroConcretoC,
                MeshNames.AstillaMadera, MeshNames.TerronTierra, MeshNames.EsquirlaMetal,
                MeshNames.SoldadoCabeza, MeshNames.SoldadoTorso, MeshNames.SoldadoPelvis, MeshNames.SoldadoBrazo,
                MeshNames.SoldadoAntebrazo, MeshNames.SoldadoMuslo, MeshNames.SoldadoPierna, MeshNames.SoldadoCasco,
                MeshNames.Granada, MeshNames.Proyectil, MeshNames.Crater, MeshNames.Trazadora,
                MeshNames.Barril, MeshNames.Cajon, MeshNames.SacoArena,
            };
        }

        /// <summary>Construye la malla cruda de un nombre del catálogo. Lanza ArgumentException si no existe.</summary>
        public static RawMesh BuildRaw(string name)
        {
            switch (name)
            {
                case MeshNames.Quad: return Finish(Quad(), name);
                case MeshNames.Tarima: return Finish(Tarima(), name);
                case MeshNames.Fondo: return Finish(Fondo(), name);
                case MeshNames.Placa: return Finish(Placa(), name);
                case MeshNames.IconoTilde: return Finish(IconoTilde(), name);
                case MeshNames.IconoCruz: return Finish(IconoCruz(), name);
                case MeshNames.IconoGuion: return Finish(IconoGuion(), name);
                case MeshNames.MuroPanel: return Finish(MuroPanel(), name);
                case MeshNames.MuroPrefracturado: return Finish(MuroPrefracturadoCompleto(), name);
                case MeshNames.VidrioEsquirlas: return Finish(VidrioEsquirlas(), name);
                case MeshNames.TerrenoParche: return Finish(TerrenoParche(), name);
                case MeshNames.PastoMata: return Finish(PastoMata(), name);
                case MeshNames.Arbusto: return Finish(Arbusto(), name);
                case MeshNames.ArbolConifera: return Finish(ArbolConifera(), name);
                case MeshNames.LlamaCruz: return Finish(LlamaCruz(), name);
                case MeshNames.EscombroConcretoA: return Finish(EscombroConcreto(0), name);
                case MeshNames.EscombroConcretoB: return Finish(EscombroConcreto(1), name);
                case MeshNames.EscombroConcretoC: return Finish(EscombroConcreto(2), name);
                case MeshNames.AstillaMadera: return Finish(AstillaMadera(), name);
                case MeshNames.TerronTierra: return Finish(TerronTierra(), name);
                case MeshNames.EsquirlaMetal: return Finish(EsquirlaMetal(), name);
                case MeshNames.SoldadoCabeza: return Finish(SoldadoCabeza(), name);
                case MeshNames.SoldadoTorso: return Finish(SoldadoTorso(), name);
                case MeshNames.SoldadoPelvis: return Finish(SoldadoPelvis(), name);
                case MeshNames.SoldadoBrazo: return Finish(SoldadoBrazo(), name);
                case MeshNames.SoldadoAntebrazo: return Finish(SoldadoAntebrazo(), name);
                case MeshNames.SoldadoMuslo: return Finish(SoldadoMuslo(), name);
                case MeshNames.SoldadoPierna: return Finish(SoldadoPierna(), name);
                case MeshNames.SoldadoCasco: return Finish(SoldadoCasco(), name);
                case MeshNames.Granada: return Finish(Granada(), name);
                case MeshNames.Proyectil: return Finish(Proyectil(), name);
                case MeshNames.Crater: return Finish(Crater(), name);
                case MeshNames.Trazadora: return Finish(Trazadora(), name);
                case MeshNames.Barril: return Finish(Barril(), name);
                case MeshNames.Cajon: return Finish(Cajon(), name);
                case MeshNames.SacoArena: return Finish(SacoArena(), name);
            }

            if (name != null && name.StartsWith(MeshNames.MuroPiezaPrefix, StringComparison.Ordinal))
            {
                IReadOnlyList<WallPiece> pieces = WallPieces();
                for (int i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i].Name == name)
                    {
                        return Finish(WallPieceMesh(pieces[i]), name);
                    }
                }
            }

            throw new ArgumentException("MeshForge: no existe la malla '" + name + "'.", nameof(name));
        }

        /// <summary>Construye todo el catálogo (las piezas del muro se calculan una sola vez).</summary>
        public static List<RawMesh> BuildAll()
        {
            var all = new List<RawMesh>();
            string[] names = BaseNames();
            for (int i = 0; i < names.Length; i++)
            {
                all.Add(BuildRaw(names[i]));
            }

            IReadOnlyList<WallPiece> pieces = WallPieces();
            for (int i = 0; i < pieces.Count; i++)
            {
                all.Add(Finish(WallPieceMesh(pieces[i]), pieces[i].Name));
            }

            return all;
        }

        /// <summary>Cierra una malla: nombre y tangentes (de UV0 y los normales ya definidos).</summary>
        private static RawMesh Finish(RawMesh mesh, string name)
        {
            mesh.Name = name;
            mesh.ComputeTangents();
            return mesh;
        }

        private static ColorD Gray(double v, double a) => new ColorD(v, v, v, a);
    }
}
