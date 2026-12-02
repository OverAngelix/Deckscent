using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Deckscent.Editor
{
    /// <summary>
    /// Menu Deckscent > Planche des boss : chaque pose du golem élémentaire (<see cref="GolemRig"/>)
    /// et du Slayer (<see cref="SlayerRig"/>) rendue côte à côte, avec le rendu gravure, dans
    /// docs/images/golem.png et slayer.png. Comme la planche du loup-garou (<see cref="WerewolfPlate"/>) :
    /// sert à régler les poses et à les documenter ; rendu dans l'éditeur, sans Play mode.
    /// </summary>
    public static class BossPlate
    {
        public const string GolemOutput = "docs/images/golem.png";
        public const string SlayerOutput = "docs/images/slayer.png";
        const int Tile = 320, Columns = 5;

        [MenuItem("Deckscent/Planche des boss (golem, Slayer)")]
        public static void RenderAll()
        {
            Render(RivalBuilder.GolemPath, typeof(GolemRig.Pose), GolemOutput, true);
            Render(RivalBuilder.SlayerPath, typeof(SlayerRig.Pose), SlayerOutput, true);
        }

        /// <summary>Allume ou coupe la passe « Gravure » des renderers (le temps de la planche).</summary>
        static void SetGravure(bool on)
        {
            foreach (var path in new[] { "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_Renderer.asset" })
            {
                var data = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.ScriptableRendererData>(path);
                if (data == null)
                    continue;
                foreach (var feature in data.rendererFeatures)
                    if (feature != null && feature.name == "Gravure" && feature.isActive != on)
                        feature.SetActive(on);
            }
        }

        /// <summary>La planche d'un boss, avec ou sans le post-process gravure (sans : pour lire les poses en les réglant).</summary>
        public static void Render(string prefabPath, Type poseEnum, string outputPath, bool gravure, float yaw = 200f)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("Planche des boss : construire d'abord les prefabs (" + prefabPath + ").");
                return;
            }
            var names = Enum.GetNames(poseEnum);
            var rows = (names.Length + Columns - 1) / Columns;
            var origin = new Vector3(0f, -200f, 0f);
            var temp = new GameObject("Planche des boss (temporaire)") { hideFlags = HideFlags.HideAndDontSave };
            var sheet = new Texture2D(Tile * Columns, Tile * rows, TextureFormat.RGB24, false);
            try
            {
                temp.transform.position = origin;
                var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
                floor.transform.SetParent(temp.transform, false);
                floor.transform.localScale = Vector3.one * 2f;
                floor.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/M_Gris_Sol.mat");
                var boss = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                boss.hideFlags = HideFlags.HideAndDontSave;
                boss.transform.SetParent(temp.transform, false);
                boss.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
                var lightGo = new GameObject("Lumière");
                lightGo.transform.SetParent(temp.transform, false);
                lightGo.transform.localPosition = new Vector3(-1.5f, 3.2f, -2.8f);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = Color.white;
                light.intensity = 5f;
                light.range = 12f;
                light.shadows = LightShadows.Hard;
                var camGo = new GameObject("Caméra");
                camGo.transform.SetParent(temp.transform, false);
                camGo.transform.localPosition = new Vector3(0f, 1.8f, -4.6f);
                camGo.transform.LookAt(origin + Vector3.up * 1.4f);
                var cam = camGo.AddComponent<Camera>();
                cam.fieldOfView = 50f;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 30f;

                var rig = boss.GetComponentInChildren<BoneRig>();
                var rock = boss.transform.Find("Rocher");
                // La massue du golem : rangée quand il tient le rocher (ElementalGolem.ShowWeapon).
                Transform weapon = null;
                if (rock != null)
                    foreach (var t in boss.GetComponentsInChildren<Transform>(true))
                        if (t.name == "Arme")
                            weapon = t;
                SetGravure(gravure);
                var rt = RenderTexture.GetTemporary(Tile, Tile, 24, RenderTextureFormat.ARGB32);
                var previous = RenderTexture.active;
                cam.targetTexture = rt;
                // Dans l'éditeur, un maillage riggé n'est redéformé qu'une fois par image : chaque pose
                // est « cuite » dans un maillage ordinaire, rendu à la place.
                var skins = boss.GetComponentsInChildren<SkinnedMeshRenderer>();
                var baked = new (MeshFilter filter, Mesh mesh)[skins.Length];
                for (var k = 0; k < skins.Length; k++)
                {
                    var copy = new GameObject("Cuit");
                    copy.transform.SetParent(skins[k].transform, false);
                    var filter = copy.AddComponent<MeshFilter>();
                    copy.AddComponent<MeshRenderer>().sharedMaterials = skins[k].sharedMaterials;
                    baked[k] = (filter, new Mesh());
                    skins[k].enabled = false;
                }
                for (var i = 0; i < names.Length; i++)
                {
                    rig.ApplyNowIndex(i);
                    if (rock != null)
                        rock.gameObject.SetActive(names[i] == "Soulever");
                    if (weapon != null)
                        weapon.gameObject.SetActive(names[i] != "Soulever");
                    for (var k = 0; k < skins.Length; k++)
                    {
                        skins[k].BakeMesh(baked[k].mesh, true);
                        baked[k].filter.sharedMesh = baked[k].mesh;
                    }
                    cam.Render();
                    RenderTexture.active = rt;
                    sheet.ReadPixels(new Rect(0, 0, Tile, Tile), i % Columns * Tile, (rows - 1 - i / Columns) * Tile);
                }
                foreach (var (_, mesh) in baked)
                    Object.DestroyImmediate(mesh);
                cam.targetTexture = null;
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(rt);
                sheet.Apply();
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
                var changed = DocFiles.SaveImageIfChanged(sheet, outputPath);
                Debug.Log("Planche des boss : " + (changed ? "mise à jour, " + outputPath : "rien n'a changé.") + " Poses : " + string.Join(", ", names));
            }
            finally
            {
                SetGravure(true);
                Object.DestroyImmediate(temp);
                Object.DestroyImmediate(sheet);
            }
        }
    }
}
