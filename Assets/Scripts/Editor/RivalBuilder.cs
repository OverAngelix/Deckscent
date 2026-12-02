using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Deckscent.Editor
{
    /// <summary>
    /// Construit les prefabs des boss du pack Synty POLYGON Fantasy Rivals : le golem élémentaire
    /// (sous-sol 2) et le Slayer (sous-sol 3), docs/monstres/golem.md et slayer.md. Comme le
    /// loup-garou (<see cref="BossBuilder"/>) : modèle riggé dépaqueté, sans Animator (poses os par
    /// os : <see cref="GolemRig"/>, <see cref="SlayerRig"/>), matériau toon tiré de l'atlas, arme
    /// dans la main droite, secours en formes simples si le pack manque. Relancer écrase les prefabs.
    /// </summary>
    public static class RivalBuilder
    {
        const string EnemyDir = "Assets/Prefabs/Enemies";
        const string Toon = "Deckscent/Toon";
        const string Rivals = "Assets/Synty/PolygonFantasyRivals/";
        const string RivalsTexture = Rivals + "Textures/FantasyRivals_01_A.png";
        const string Rock = "Assets/Synty/PolygonDungeon/Prefabs/Environments/Rocks/SM_Env_RockPile_Rounded_01.prefab";

        public const string GolemPath = EnemyDir + "/GolemElementaire.prefab";
        public const string SlayerPath = EnemyDir + "/Slayer.prefab";
        public const string DangerPath = "Assets/Materials/M_Danger.mat";

        /// <summary>Lueur propre des boss : ils se voient dans le noir, comme le loup-garou.</summary>
        const float Glow = 0.3f;

        /// <summary>
        /// Tenue de la lame du Slayer dans la main droite (position et rotation locales à l'os Hand_R) :
        /// la poignée au creux du poing, la lame vers l'avant quand le bras est tendu de côté (T-pose),
        /// le tranchant vers le bas.
        /// </summary>
        public static readonly Vector3 SlayerGripPosition = new Vector3(0.076f, 0.019f, 0.087f);
        public static readonly Vector3 SlayerGripRotation = new Vector3(74.4f, 270f, 142f);

        /// <summary>
        /// Tenue de la massue du golem dans la main droite (même squelette : même rotation), la tête vers
        /// l'avant et à 45° vers l'extérieur quand le bras est tendu (au repos, elle pend vers l'avant et le bas). Il la range quand il soulève un rocher (choix de l'utilisateur).
        /// </summary>
        public static readonly Vector3 GolemGripPosition = new Vector3(0.088f, 0.006f, 0.074f);
        public static readonly Vector3 GolemGripRotation = new Vector3(74.4f, 270f, 187f);

        [MenuItem("Deckscent/Construire les prefabs des boss Rivals (golem, Slayer)")]
        public static void BuildAll()
        {
            PrototypeBuilder.EnsureFolder(EnemyDir);
            BuildDanger();
            BuildGolem();
            BuildSlayer();
            AssetDatabase.SaveAssets();
            Debug.Log("Deckscent : prefabs du golem élémentaire et du Slayer construits.");
        }

        /// <summary>Branche le golem et le Slayer sur le Spawner des scènes Main et Test_Donjon.</summary>
        [MenuItem("Deckscent/Ajouter les boss Rivals aux scènes")]
        public static void AddToScenes()
        {
            if (SceneManager.GetActiveScene().isDirty)
            {
                Debug.LogError("Deckscent : la scène ouverte a des changements non enregistrés. Enregistrer ou annuler, puis relancer.");
                return;
            }
            if (AssetDatabase.LoadAssetAtPath<GameObject>(GolemPath) == null || AssetDatabase.LoadAssetAtPath<GameObject>(SlayerPath) == null)
                BuildAll();
            foreach (var path in new[] { "Assets/Scenes/Main.unity", PrototypeBuilder.DemoScenePath })
            {
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                foreach (var spawner in Object.FindObjectsByType<Spawner>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    Wire(spawner);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            Debug.Log("Deckscent : golem et Slayer branchés sur le Spawner des scènes.");
        }

        public const string BossScenesDir = "Assets/Scenes/Bosses";

        /// <summary>
        /// Une scène de test par boss (copie de Test_Donjon + <see cref="BossArena"/>) : on arrive
        /// directement devant l'antre du sous-sol voulu. Relancer écrase les scènes.
        /// </summary>
        [MenuItem("Deckscent/Construire les scènes de test des boss")]
        public static void BuildBossScenes()
        {
            if (SceneManager.GetActiveScene().isDirty)
            {
                Debug.LogError("Deckscent : la scène ouverte a des changements non enregistrés. Enregistrer ou annuler, puis relancer.");
                return;
            }
            var previous = SceneManager.GetActiveScene().path;
            PrototypeBuilder.EnsureFolder(BossScenesDir);
            foreach (var (name, floor) in new[] { ("Boss_LoupGarou", 1), ("Boss_Golem", 2), ("Boss_Slayer", 3) })
            {
                var path = $"{BossScenesDir}/{name}.unity";
                AssetDatabase.DeleteAsset(path);
                AssetDatabase.CopyAsset(PrototypeBuilder.DemoScenePath, path);
                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                var arena = new GameObject("Arène du boss").AddComponent<BossArena>();
                var so = new SerializedObject(arena);
                so.FindProperty("floor").intValue = floor;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
            if (!string.IsNullOrEmpty(previous))
                EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
            Debug.Log("Deckscent : scènes de test des boss construites (" + BossScenesDir + ").");
        }

        public static void Wire(Spawner spawner)
        {
            var so = new SerializedObject(spawner);
            so.FindProperty("golemPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ElementalGolem>(GolemPath);
            so.FindProperty("slayerPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Slayer>(SlayerPath);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Les cases rouges qui annoncent une attaque : rouge saturé, sans éclairage (il sort du papier).</summary>
        static Material BuildDanger()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(DangerPath);
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (mat == null)
            {
                mat = new Material(shader) { name = "M_Danger" };
                AssetDatabase.CreateAsset(mat, DangerPath);
            }
            else
                mat.shader = shader;
            mat.SetColor("_BaseColor", new Color(1f, 0.06f, 0.04f));
            EditorUtility.SetDirty(mat);
            return mat;
        }

        // --- Golem -----------------------------------------------------------------------

        static void BuildGolem()
        {
            var stone = PrototypeBuilder.SaveMaterial("M_Toon_Gris_Golem", Toon, m =>
            {
                m.SetColor("_BaseColor", new Color(0.55f, 0.55f, 0.55f));
                m.SetFloat("_TextureStrength", 0f);
                m.SetFloat("_Glow", Glow);
            });
            var root = new GameObject("GolemElementaire");
            var (model, decor, fallback, body) = Model(root, Rivals + "Prefabs/Characters/SM_Chr_BR_ElementalGolem_01.prefab",
                Rivals + "Prefabs/Weapons/SM_Wep_ElementalGolem_01.prefab", GolemGripPosition, GolemGripRotation, 1.45f);

            // Secours : un colosse de blocs (bassin, torse large, tête petite, gros poings).
            Shape("Torse", PrimitiveType.Cube, stone, body, new Vector3(0f, 0.6f, 0f), new Vector3(1.3f, 1f, 0.8f));
            Shape("Tête", PrimitiveType.Cube, stone, body, new Vector3(0f, 1.3f, 0.15f), new Vector3(0.45f, 0.4f, 0.45f));
            foreach (var side in new[] { -1f, 1f })
            {
                Shape("Bras", PrimitiveType.Cube, stone, body, new Vector3(side * 0.85f, 0.3f, 0.1f), new Vector3(0.4f, 1f, 0.4f));
                Shape("Poing", PrimitiveType.Cube, stone, body, new Vector3(side * 0.9f, -0.3f, 0.15f), new Vector3(0.55f, 0.5f, 0.55f));
                Shape("Jambe", PrimitiveType.Cube, stone, fallback.transform, new Vector3(side * 0.35f, 0.5f, 0f), new Vector3(0.45f, 1f, 0.5f));
            }

            // Le rocher qu'il soulève au-dessus de sa tête (caché au repos).
            var rock = new GameObject("Rocher");
            rock.transform.SetParent(root.transform, false);
            rock.transform.localPosition = new Vector3(0f, 3.05f, 0.1f);
            var rockFallback = new GameObject("Secours");
            Shape("Bloc", PrimitiveType.Sphere, stone, rockFallback.transform, new Vector3(0f, 0.4f, 0f), new Vector3(1f, 0.8f, 0.9f));
            var rockDecor = BossBuilder.FitSynty("Décor", Rock, 1f, 0.8f, 0.25f);
            BossBuilder.Pair(rock, rockDecor, rockFallback);
            foreach (var r in rock.GetComponentsInChildren<Renderer>(true))
                r.shadowCastingMode = ShadowCastingMode.Off;
            rock.transform.GetChild(0).localPosition += Vector3.down * 0.4f;
            rock.transform.GetChild(1).localPosition += Vector3.down * 0.4f;

            var rig = AddRig<GolemRig>(model, decor, body);
            var renderers = model.GetComponentsInChildren<Renderer>(true);
            var golem = root.AddComponent<ElementalGolem>();
            var so = new SerializedObject(golem);
            so.FindProperty("maxHealth").intValue = 14;
            so.FindProperty("damage").intValue = 2; // coup de poing
            so.FindProperty("defense").intValue = 1;
            so.FindProperty("slamDamage").intValue = 3;
            so.FindProperty("rockDamage").intValue = 3;
            so.FindProperty("nativeFloor").intValue = 2;
            so.FindProperty("rig").objectReferenceValue = rig;
            so.FindProperty("heldRock").objectReferenceValue = rock.transform;
            so.FindProperty("weapon").objectReferenceValue = decor != null ? Find(decor.transform, "Arme") : null;
            BossFields(so, root, renderers);
            so.ApplyModifiedPropertiesWithoutUndo();
            rock.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(root, GolemPath);
            Object.DestroyImmediate(root);
        }

        // --- Slayer ----------------------------------------------------------------------

        static void BuildSlayer()
        {
            var cloth = PrototypeBuilder.SaveMaterial("M_Toon_Gris_Slayer", Toon, m =>
            {
                m.SetColor("_BaseColor", new Color(0.5f, 0.5f, 0.52f));
                m.SetFloat("_TextureStrength", 0f);
                m.SetFloat("_Glow", Glow);
            });
            var root = new GameObject("Slayer");
            var (model, decor, fallback, body) = Model(root, Rivals + "Prefabs/Characters/SM_Chr_BR_Slayer_01.prefab",
                Rivals + "Prefabs/Weapons/SM_Wep_Slayer_01.prefab", SlayerGripPosition, SlayerGripRotation, 1.2f);

            // Secours : un corps élancé et une longue lame.
            Shape("Buste", PrimitiveType.Capsule, cloth, body, new Vector3(0f, 0.45f, 0f), new Vector3(0.6f, 0.5f, 0.4f));
            Shape("Tête", PrimitiveType.Sphere, cloth, body, new Vector3(0f, 1.05f, 0f), Vector3.one * 0.3f);
            Shape("Lame", PrimitiveType.Cube, cloth, body, new Vector3(0.45f, 0.5f, 0.5f), new Vector3(0.06f, 0.08f, 1.6f));
            foreach (var side in new[] { -1f, 1f })
                Shape("Jambe", PrimitiveType.Capsule, cloth, fallback.transform, new Vector3(side * 0.15f, 0.5f, 0f), new Vector3(0.2f, 0.5f, 0.2f));

            var rig = AddRig<SlayerRig>(model, decor, body);
            var renderers = model.GetComponentsInChildren<Renderer>(true);
            var slayer = root.AddComponent<Slayer>();
            var so = new SerializedObject(slayer);
            so.FindProperty("maxHealth").intValue = 16;
            so.FindProperty("damage").intValue = 2; // taille
            so.FindProperty("defense").intValue = 1;
            so.FindProperty("whirlDamage").intValue = 3;
            so.FindProperty("leapDamage").intValue = 4;
            so.FindProperty("counterDamage").intValue = 3;
            so.FindProperty("nativeFloor").intValue = 3;
            so.FindProperty("rig").objectReferenceValue = rig;
            BossFields(so, root, renderers);
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, SlayerPath);
            Object.DestroyImmediate(root);
        }

        // --- Outils ----------------------------------------------------------------------

        /// <summary>
        /// Le modèle : le personnage Synty dépaqueté (seule sa peau, pas les autres du pack), sans
        /// Animator, matériau toon de l'atlas, arme dans la main droite ; et la place du secours.
        /// </summary>
        static (GameObject model, GameObject decor, GameObject fallback, Transform body) Model(GameObject root, string character,
            string weapon, Vector3 gripPosition, Vector3 gripRotation, float scale)
        {
            var model = new GameObject("Modèle");
            model.transform.SetParent(root.transform, false);
            var skin = PrototypeBuilder.SaveMaterial("M_Toon_Rivaux", Toon, m =>
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(RivalsTexture);
                m.SetColor("_BaseColor", Color.white);
                m.SetTexture("_BaseMap", texture);
                m.SetFloat("_TextureGain", texture != null ? 2.5f : 1f);
                m.SetFloat("_TextureSaturation", 0f);
                m.SetFloat("_Glow", Glow);
            });

            GameObject decor = null;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(character);
            if (prefab != null)
            {
                decor = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                PrefabUtility.UnpackPrefabInstance(decor, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                var animator = decor.GetComponent<Animator>();
                if (animator != null)
                    Object.DestroyImmediate(animator);
                // Le prefab porte toutes les peaux du pack : on ne garde que celle qui est allumée.
                foreach (var smr in decor.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (!smr.gameObject.activeSelf)
                    {
                        Object.DestroyImmediate(smr.gameObject);
                        continue;
                    }
                    var mats = smr.sharedMaterials;
                    for (var i = 0; i < mats.Length; i++)
                        mats[i] = skin;
                    smr.sharedMaterials = mats;
                    smr.updateWhenOffscreen = true; // ses poses sortent des bornes du T-pose
                    smr.shadowCastingMode = ShadowCastingMode.On;
                }
                decor.transform.SetParent(model.transform, false);
                decor.transform.localScale = Vector3.one * scale;

                // L'arme, dans la main droite.
                var hand = Find(decor.transform, "Hand_R");
                var weaponPrefab = weapon != null ? AssetDatabase.LoadAssetAtPath<GameObject>(weapon) : null;
                if (hand != null && weaponPrefab != null)
                {
                    var w = (GameObject)PrefabUtility.InstantiatePrefab(weaponPrefab);
                    PrefabUtility.UnpackPrefabInstance(w, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                    w.name = "Arme";
                    w.transform.SetParent(hand, false);
                    w.transform.localPosition = gripPosition;
                    w.transform.localRotation = Quaternion.Euler(gripRotation);
                    w.transform.localScale = Vector3.one;
                    foreach (var r in w.GetComponentsInChildren<Renderer>(true))
                    {
                        var mats = r.sharedMaterials;
                        for (var i = 0; i < mats.Length; i++)
                            mats[i] = skin;
                        r.sharedMaterials = mats;
                    }
                }
            }
            else
                Debug.LogWarning($"Deckscent : {character} introuvable, seul le secours sera visible.");

            var fallback = new GameObject("Secours");
            fallback.transform.SetParent(model.transform, false);
            fallback.transform.localScale = Vector3.one * scale;
            var body = new GameObject("Corps").transform;
            body.SetParent(fallback.transform, false);
            body.localPosition = new Vector3(0f, 1f, 0f);

            var choice = model.AddComponent<DecorFallback>();
            var cso = new SerializedObject(choice);
            cso.FindProperty("decor").objectReferenceValue = decor;
            cso.FindProperty("fallback").objectReferenceValue = fallback;
            cso.ApplyModifiedPropertiesWithoutUndo();
            decor?.SetActive(true);
            fallback.SetActive(decor == null);
            return (model, decor, fallback, body);
        }

        static T AddRig<T>(GameObject model, GameObject decor, Transform body) where T : BoneRig
        {
            var rig = model.AddComponent<T>();
            var rso = new SerializedObject(rig);
            rso.FindProperty("skeleton").objectReferenceValue = decor != null ? decor.transform : null;
            rso.FindProperty("fallbackBody").objectReferenceValue = body;
            rso.ApplyModifiedPropertiesWithoutUndo();
            return rig;
        }

        static void BossFields(SerializedObject so, GameObject root, Renderer[] renderers)
        {
            so.FindProperty("sounds").objectReferenceValue = PrototypeBuilder.AddSoundEmitter(root, 1f);
            so.FindProperty("dangerMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>(DangerPath);
            var list = so.FindProperty("tinted");
            list.arraySize = renderers.Length;
            for (var i = 0; i < renderers.Length; i++)
                list.GetArrayElementAtIndex(i).objectReferenceValue = renderers[i];
        }

        static Transform Find(Transform parent, string name)
        {
            foreach (var t in parent.GetComponentsInChildren<Transform>(true))
                if (t.name == name)
                    return t;
            return null;
        }

        static GameObject Shape(string name, PrimitiveType type, Material material, Transform parent, Vector3 position, Vector3 scale)
            => BossBuilder.Shape(name, type, material, parent, position, scale);
    }
}
