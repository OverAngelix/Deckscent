using UnityEditor;
using UnityEngine;

namespace Deckscent.Editor
{
    /// <summary>
    /// Construit le prefab de l'annonce des succès (<see cref="AchievementToast"/>) dans
    /// Assets/Resources/AnnonceSucces.prefab : une toile en surimpression (au-dessus du HUD et
    /// des menus), à l'échelle de l'écran Godot (1152 × 648). Relancer écrase le prefab.
    /// Voir docs/succes.md.
    /// </summary>
    public static class AchievementBuilder
    {
        public const string PrefabPath = "Assets/Resources/AnnonceSucces.prefab";

        [MenuItem("Deckscent/Construire l'annonce des succès")]
        public static void Build()
        {
            PrototypeBuilder.EnsureFolder("Assets/Resources");
            var root = new GameObject("AnnonceSucces", typeof(RectTransform));
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 60;
            var scaler = root.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1152f, 648f);
            scaler.matchWidthOrHeight = 0.5f;
            var toast = root.AddComponent<AchievementToast>();
            var (ink, texts) = MenuBuilder.Layer(root.transform, null, true);
            var so = new SerializedObject(toast);
            so.FindProperty("ink").objectReferenceValue = ink;
            so.FindProperty("texts").objectReferenceValue = texts;
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            Debug.Log("Deckscent : annonce des succès construite (" + PrefabPath + ").");
        }
    }
}
