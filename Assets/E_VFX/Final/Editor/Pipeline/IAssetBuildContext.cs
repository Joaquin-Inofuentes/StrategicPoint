// VFXFinal · WP-19 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor
{
    /// <summary>
    /// Lo que recibe un <see cref="IEffectAssetBuilder"/> (anexo B 11.1 + contrato v1.1 D). Todas las rutas son
    /// relativas a <c>Assets/E_VFX/Final/</c> y deben caer en una carpeta generada (Shaders, VFXGraphs, Materials,
    /// Prefabs, Data, Textures, Meshes, Audio, Scenes). Todo es "cargar o crear": el GUID nunca cambia.
    /// </summary>
    public interface IAssetBuildContext
    {
        /// <summary>
        /// Material en <paramref name="relativePath"/> (<c>Materials/X.mat</c>) con el shader del grafo
        /// <paramref name="shaderGraphRelativePath"/>. Si ya existe se actualiza en el lugar; después corre
        /// <paramref name="setup"/>.
        /// </summary>
        Material Material(string relativePath, string shaderGraphRelativePath, System.Action<Material> setup);

        /// <summary>ScriptableObject (ViewConfig, instaladores, escenarios) cargado o creado; después corre <paramref name="setup"/>.</summary>
        T Data<T>(string relativePath, System.Action<T> setup) where T : ScriptableObject;

        /// <summary>
        /// Prefab construido por <paramref name="build"/> (un GameObject temporal que el contexto destruye) y guardado con
        /// <c>PrefabUtility.SaveAsPrefabAsset</c>: si existe se sobrescribe conservando el GUID.
        /// </summary>
        GameObject Prefab(string relativePath, System.Func<GameObject> build);

        /// <summary>Malla de la forja compartida (<c>Meshes/&lt;name&gt;.asset</c>). Lanza si no existe.</summary>
        Mesh Mesh(string name);

        /// <summary>Textura propia de <c>Textures/</c> por nombre de archivo sin extensión. Lanza si no existe.</summary>
        Texture2D Texture(string name);

        /// <summary>Audio de la forja compartida (<c>Audio/&lt;name&gt;.wav</c>). Lanza si no existe.</summary>
        AudioClip Audio(string name);

        /// <summary>Asset ya existente (por ejemplo un material de otro efecto). Lanza si no existe.</summary>
        T Load<T>(string relativePath) where T : UnityEngine.Object;

        /// <summary>
        /// Estación estándar del efecto (tarima, fondo, anclas, ViewScope, MockWorld) según su seed. Se guarda en
        /// <c>Prefabs/Stations/&lt;C&gt;_&lt;S&gt;_Station.prefab</c> al llamar <c>Save()</c>, que es obligatorio.
        /// </summary>
        StationBuilder Station(string effectCode);

        /// <summary>Instalador de modelo por defecto: <c>Data/Installers/Models/&lt;Tipo&gt;.asset</c> (cargado o creado).</summary>
        T ModelInstaller<T>() where T : DaVinci.VFXFinal.Composition.ModelInstallerAsset;

        /// <summary>Instalador compartido (WindCueInstaller, SoundCueInstaller): <c>Data/Installers/Shared/&lt;Tipo&gt;.asset</c>.</summary>
        T SharedInstaller<T>() where T : DaVinci.VFXFinal.Composition.InstallerAsset;

        /// <summary>Definición del catálogo (<c>Data/Catalog/&lt;C&gt;_&lt;S&gt;.asset</c>); null si todavía no existe.</summary>
        DaVinci.VFXFinal.Catalog.EffectDefinition Definition(string effectCode);

        ILog Log { get; }
    }
}
