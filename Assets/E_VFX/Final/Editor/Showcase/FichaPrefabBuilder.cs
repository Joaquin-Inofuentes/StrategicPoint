// VFXFinal · WP-18 · contrato v1
using System;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Showcase;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Editor.Showcase
{
    /// <summary>
    /// Genera <c>Prefabs/Showcase/Ficha.prefab</c> (plan, 7.3): placa de 1,60 x 1,00 m sobre un poste, centro a 1,40 m,
    /// inclinada 12 grados hacia atrás; textos TextMeshPro 3D (fuente LiberationSans SDF del proyecto: Latin-1, con ñ y
    /// tildes) e íconos por malla (M_Icono_Tilde / Cruz / Guion de la forja). Las medidas salen de
    /// <see cref="FichaLayout"/>. La ficha de cada estación se configura con su EffectDefinition en
    /// <see cref="Place"/> (la usa ShowcaseSceneBuilder).
    /// </summary>
    public static class FichaPrefabBuilder
    {
        public const string PrefabPath = ShowcaseBuildUtil.FinalRoot + "Prefabs/Showcase/Ficha.prefab";
        public const string FontPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        /// <summary>Crea o sobrescribe el prefab (conserva el GUID) y lo devuelve.</summary>
        public static GameObject Build(ILog log)
        {
            log = log ?? new NullLog();
            Scene preview = EditorSceneManager.NewPreviewScene();
            GameObject root = null;
            try
            {
                root = CreateHierarchy(log);
                SceneManager.MoveGameObjectToScene(root, preview);
                ShowcaseBuildUtil.EnsureFolder(ShowcaseBuildUtil.Directory(PrefabPath));
                GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath, out bool success);
                if (!success || saved == null)
                {
                    throw new InvalidOperationException("FichaPrefabBuilder: no se pudo guardar " + PrefabPath + ".");
                }

                log.Info("FichaPrefabBuilder: " + PrefabPath + " guardado.");
                return saved;
            }
            finally
            {
                if (root != null)
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }

                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        /// <summary>
        /// Instancia la ficha bajo "Vistas/" de la estación, al frente y a la derecha de su ancla de cámara
        /// (<see cref="FichaLayout.PlaceFromCamera"/>), la configura con la definición y la registra en la estación.
        /// Llamar con la estación ya ubicada en la escena.
        /// </summary>
        public static FichaView Place(GameObject prefab, StationRoot station, EffectDefinition definition, ILog log)
        {
            return Place(prefab, station, definition, FichaPlacement.Standard, log);
        }

        /// <summary>
        /// INT-5: igual, con el ajuste de la estación (<see cref="FichaPlacementTable"/>): distancia y ángulo respecto del
        /// ancla de cámara y altura de la placa (el poste se alarga o se acorta para que el pie siga en el suelo).
        /// </summary>
        public static FichaView Place(GameObject prefab, StationRoot station, EffectDefinition definition, FichaPlacement placement, ILog log)
        {
            if (prefab == null)
            {
                throw new ArgumentNullException(nameof(prefab));
            }

            if (station == null)
            {
                throw new ArgumentNullException(nameof(station));
            }

            Transform parent = station.Views != null ? station.Views.transform : station.transform;
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.name = "Ficha";
            station.GetCameraPose(out Vector3 cameraPosition, out Quaternion cameraRotation);
            FichaLayout.PlaceFromCamera(cameraPosition, cameraRotation, station.transform.position.y, placement, out Vector3 position, out Quaternion rotation);
            instance.transform.SetPositionAndRotation(position, rotation);
            ApplyPlateHeight(instance, placement);
            FichaView view = instance.GetComponent<FichaView>();
            if (view == null)
            {
                (log ?? new NullLog()).Error("FichaPrefabBuilder: el prefab de la ficha no tiene FichaView.");
                return null;
            }

            view.Configure(definition);
            station.SetFicha(view);
            return view;
        }

        /// <summary>
        /// INT-5: sube o baja la placa según el ajuste y estira el poste de 0 a la placa (el pie queda en el suelo). Registra
        /// los cambios en la instancia del prefab para que se guarden con la escena.
        /// </summary>
        private static void ApplyPlateHeight(GameObject instance, FichaPlacement placement)
        {
            float center = FichaLayout.PlateCenterHeightFor(placement);
            if (Mathf.Abs(center - FichaLayout.PlateCenterHeight) < 1e-4f)
            {
                return;
            }

            Transform board = instance.transform.Find("Placa");
            if (board != null)
            {
                board.localPosition = new Vector3(0f, center, 0f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(board);
            }

            Transform pole = instance.transform.Find("Poste");
            if (pole != null)
            {
                MeshFilter filter = pole.GetComponent<MeshFilter>();
                float height = Mathf.Max(0.1f, center - 0.05f);
                ShowcaseBuildUtil.Fit(pole, filter != null ? filter.sharedMesh : null, new Vector3(0f, height * 0.5f, 0.08f),
                    new Vector3(FichaLayout.PostWidth, height, FichaLayout.PostWidth));
                PrefabUtility.RecordPrefabInstancePropertyModifications(pole);
            }
        }

        /// <summary>Arma la jerarquía de la ficha (sin guardarla).</summary>
        internal static GameObject CreateHierarchy(ILog log)
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
            if (font == null)
            {
                log.Warn("FichaPrefabBuilder: no está " + FontPath + "; TMP usa su fuente por defecto.");
            }

            Material plate = ShowcaseBuildUtil.Unlit("MAT_Ficha_Placa", FichaLayout.PlateColor, log);
            Material tint = ShowcaseBuildUtil.Unlit("MAT_Ficha_Tinte", Color.white, log);
            Material separator = ShowcaseBuildUtil.Unlit("MAT_Ficha_Separador", FichaLayout.SeparatorColor, log);
            Material barBack = ShowcaseBuildUtil.Unlit("MAT_Ficha_BarraFondo", FichaLayout.BarBackColor, log);
            Material titular = ShowcaseBuildUtil.Unlit("MAT_Ficha_Titular", FichaLayout.TitularColor, log);
            Material pending = ShowcaseBuildUtil.Unlit("MAT_Ficha_Pendiente", FichaLayout.PendingColor, log);
            Material post = ShowcaseBuildUtil.Lit("MAT_Ficha_Poste", FichaLayout.PostColor, log);

            Mesh cube = ShowcaseBuildUtil.Primitive(PrimitiveType.Cube);
            Mesh quad = ShowcaseBuildUtil.ForgeMesh("M_Quad", PrimitiveType.Quad, ShowcaseBuildUtil.ThinAxis.Z, log);
            Mesh plateMesh = ShowcaseBuildUtil.ForgeMesh("M_Placa", PrimitiveType.Cube, ShowcaseBuildUtil.ThinAxis.Z, log);
            Mesh yes = IconMesh("M_Icono_Tilde", log);
            Mesh no = IconMesh("M_Icono_Cruz", log);
            Mesh na = IconMesh("M_Icono_Guion", log);

            var root = new GameObject("Ficha");
            FichaView view = root.AddComponent<FichaView>();

            GameObject foot = ShowcaseBuildUtil.MeshObject(root.transform, "Pie", cube, post);
            ShowcaseBuildUtil.Fit(foot.transform, cube, new Vector3(0f, FichaLayout.FootHeight * 0.5f, 0.08f),
                new Vector3(FichaLayout.FootSize, FichaLayout.FootHeight, FichaLayout.FootSize));
            float postHeight = FichaLayout.PlateCenterHeight - 0.05f;
            GameObject pole = ShowcaseBuildUtil.MeshObject(root.transform, "Poste", cube, post);
            ShowcaseBuildUtil.Fit(pole.transform, cube, new Vector3(0f, postHeight * 0.5f, 0.08f),
                new Vector3(FichaLayout.PostWidth, postHeight, FichaLayout.PostWidth));

            Transform board = ShowcaseBuildUtil.Child(root.transform, "Placa");
            board.localPosition = new Vector3(0f, FichaLayout.PlateCenterHeight, 0f);
            board.localRotation = Quaternion.Euler(FichaLayout.TiltDegrees, 0f, 0f);

            GameObject body = ShowcaseBuildUtil.MeshObject(board, "Cuerpo", plateMesh, plate);
            ShowcaseBuildUtil.Fit(body.transform, plateMesh, new Vector3(0f, 0f, FichaLayout.PlateThickness * 0.5f),
                new Vector3(FichaLayout.PlateWidth, FichaLayout.PlateHeight, FichaLayout.PlateThickness));

            float z1 = -FichaLayout.LayerOffset;
            float z2 = -FichaLayout.LayerOffset * 2f;
            float z3 = -FichaLayout.LayerOffset * 3f;

            var parts = new FichaParts();
            parts.Band = Panel(board, "Banda", quad, tint, FichaLayout.BandRect, z1);
            parts.Code = Text(board, "Codigo", FichaLayout.CodeRect, FichaLayout.CodeEm, FichaLayout.CodeEm, TextAlignmentOptions.Left, FontStyles.Bold, font, z2, false);
            parts.Number = Text(board, "Numero", FichaLayout.NumberRect, FichaLayout.NumberEm, FichaLayout.NumberEm, TextAlignmentOptions.Left, FontStyles.Bold, font, z2, false);

            parts.TitularBadge = Badge(board, "Titular", quad, titular, FichaLayout.TitularRect, FichaLayout.BadgeEm, font, z2, z3, out parts.Titular);

            parts.Name = Text(board, "Nombre", FichaLayout.NameRect, FichaLayout.NameEm, FichaLayout.NameMinEm, TextAlignmentOptions.Left, FontStyles.Bold, font, z1, false);
            parts.Description = Text(board, "Descripcion", FichaLayout.DescriptionRect, FichaLayout.DescriptionEm, FichaLayout.DescriptionMinEm, TextAlignmentOptions.TopLeft, FontStyles.Normal, font, z1, true);
            parts.Loop = Text(board, "Loop", FichaLayout.LoopRect, FichaLayout.LoopEm, FichaLayout.LoopEm, TextAlignmentOptions.Left, FontStyles.Normal, font, z1, false);

            Panel(board, "BarraFondo", quad, barBack, FichaLayout.BarRect, z1);
            Vector4 bar = FichaLayout.BarRect;
            Transform barPivot = ShowcaseBuildUtil.Child(board, "BarraPivote");
            barPivot.localPosition = new Vector3(bar.x - bar.z * 0.5f, bar.y, z2);
            var fillRect = new Vector4(bar.z * 0.5f, 0f, bar.z, bar.w * 0.7f);
            parts.BarFill = Panel(barPivot, "BarraRelleno", quad, tint, fillRect, 0f);
            parts.BarFillPivot = barPivot;

            parts.PendingBadge = Badge(board, "Pendiente", quad, pending, FichaLayout.PendingRect, FichaLayout.PendingEm, font, z1, z2, out parts.Pending);

            Panel(board, "SeparadorArriba", quad, separator, FichaLayout.SeparatorTopRect, z1);
            Panel(board, "SeparadorAbajo", quad, separator, FichaLayout.SeparatorBottomRect, z1);

            parts.CheckIcons = new MeshFilter[FichaLayout.CheckCount];
            parts.CheckLabels = new TMP_Text[FichaLayout.CheckCount];
            float iconScale = IconScale(yes, no, na);
            Transform checks = ShowcaseBuildUtil.Child(board, "Checklist");
            for (int i = 0; i < FichaLayout.CheckCount; i++)
            {
                Transform item = ShowcaseBuildUtil.Child(checks, "Item_" + i);
                Vector2 center = FichaLayout.CheckIconCenter(i);
                GameObject icon = ShowcaseBuildUtil.MeshObject(item, "Icono", na, tint);
                icon.transform.localPosition = new Vector3(center.x, center.y, z2);
                icon.transform.localScale = new Vector3(iconScale, iconScale, iconScale);
                NoShadows(icon.GetComponent<MeshRenderer>());
                parts.CheckIcons[i] = icon.GetComponent<MeshFilter>();
                parts.CheckLabels[i] = Text(item, "Etiqueta", FichaLayout.CheckLabelRect(i), FichaLayout.CheckEm, FichaLayout.CheckMinEm,
                    TextAlignmentOptions.Left, FontStyles.Normal, font, z1, false);
            }

            parts.Footer = Text(board, "PieDeFicha", FichaLayout.FooterRect, FichaLayout.FooterEm, FichaLayout.FooterMinEm, TextAlignmentOptions.Left, FontStyles.Normal, font, z1, false);
            parts.YesMesh = yes;
            parts.NoMesh = no;
            parts.NaMesh = na;
            view.SetParts(parts);
            view.Configure(null);
            return root;
        }

        private static Mesh IconMesh(string name, ILog log)
        {
            return ShowcaseBuildUtil.ForgeMesh(name, PrimitiveType.Quad, ShowcaseBuildUtil.ThinAxis.Z, log);
        }

        /// <summary>Escala uniforme para que el más grande de los tres íconos mida <see cref="FichaLayout.CheckIconSize"/>.</summary>
        private static float IconScale(Mesh yes, Mesh no, Mesh na)
        {
            float largest = 0f;
            Mesh[] meshes = { yes, no, na };
            for (int i = 0; i < meshes.Length; i++)
            {
                if (meshes[i] == null)
                {
                    continue;
                }

                Vector3 size = meshes[i].bounds.size;
                largest = Mathf.Max(largest, Mathf.Max(size.x, size.y));
            }

            return largest > 1e-4f ? FichaLayout.CheckIconSize / largest : FichaLayout.CheckIconSize;
        }

        /// <summary>Insignia: contenedor sin escala con un fondo y un texto centrado (se prende o apaga entera).</summary>
        private static GameObject Badge(Transform parent, string name, Mesh quad, Material material, Vector4 rect, float em,
            TMP_FontAsset font, float backgroundZ, float textZ, out TMP_Text text)
        {
            Transform badge = ShowcaseBuildUtil.Child(parent, name);
            badge.localPosition = new Vector3(rect.x, rect.y, 0f);
            var local = new Vector4(0f, 0f, rect.z, rect.w);
            Panel(badge, "Fondo", quad, material, local, backgroundZ);
            text = Text(badge, "Texto", local, em, em, TextAlignmentOptions.Center, FontStyles.Bold, font, textZ, false);
            return badge.gameObject;
        }

        private static MeshRenderer Panel(Transform parent, string name, Mesh quad, Material material, Vector4 rect, float z)
        {
            GameObject go = ShowcaseBuildUtil.MeshObject(parent, name, quad, material);
            ShowcaseBuildUtil.Fit(go.transform, quad, new Vector3(rect.x, rect.y, z), new Vector3(rect.z, rect.w, 0f));
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            NoShadows(renderer);
            return renderer;
        }

        private static TMP_Text Text(Transform parent, string name, Vector4 rect, float em, float minEm, TextAlignmentOptions alignment,
            FontStyles style, TMP_FontAsset font, float z, bool wrap)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            TextMeshPro text = go.AddComponent<TextMeshPro>();
            if (font != null)
            {
                text.font = font;
            }

            float size = em * FichaLayout.FontSizePerMeter;
            text.fontSize = size;
            text.enableAutoSizing = minEm < em;
            text.fontSizeMax = size;
            text.fontSizeMin = minEm * FichaLayout.FontSizePerMeter;
            text.alignment = alignment;
            text.fontStyle = style;
#if UNITY_6000_0_OR_NEWER
            text.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
#else
            text.enableWordWrapping = wrap;
#endif
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.richText = false;
            text.text = string.Empty;
            RectTransform rectTransform = text.rectTransform;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.sizeDelta = new Vector2(rect.z, rect.w);
            rectTransform.localPosition = new Vector3(rect.x, rect.y, z);
            rectTransform.localRotation = Quaternion.identity;
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                NoShadows(renderer);
            }

            return text;
        }

        private static void NoShadows(Renderer renderer)
        {
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
    }
}
