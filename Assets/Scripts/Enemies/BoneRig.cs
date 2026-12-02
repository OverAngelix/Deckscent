using System;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Animation **procédurale** d'un personnage Synty riggé (aucun pack n'a d'animations, choix de
    /// l'utilisateur) : la même méthode que <see cref="WerewolfRig"/>, pour les boss du pack Fantasy
    /// Rivals (golem élémentaire, Slayer). On part de la pose de référence du modèle (T-pose) et on
    /// tourne quelques os **dans le repère du personnage** (x à sa droite, y en haut, z devant lui),
    /// on passe d'une pose à l'autre en douceur, une respiration s'ajoute par-dessus.
    ///
    /// Repères pour lire les tables : +x penche vers l'avant (buste, cou) ou replie le genou ;
    /// −x lève la cuisse ou relève la tête ; bras gauche : +z le baisse, +y le porte en avant ;
    /// bras droit : −z le baisse, −y le porte en avant ; coude : −x le plie vers l'avant.
    ///
    /// Une sous-classe donne ses poses (<see cref="Table"/>) ; sans le pack (pas de squelette), le
    /// secours en formes simples se penche selon la pose.
    /// </summary>
    public abstract class BoneRig : MonoBehaviour
    {
        [Tooltip("Racine du squelette du modèle Synty. Vide : secours en formes simples.")]
        [SerializeField] Transform skeleton;
        [Tooltip("Corps du secours en formes simples, penché selon la pose quand le modèle manque.")]
        [SerializeField] Transform fallbackBody;
        [Tooltip("Durée d'un passage de pose par défaut (secondes).")]
        [SerializeField, Min(0.01f)] float blendTime = 0.2f;
        [Tooltip("Amplitude de la respiration (degrés de buste).")]
        [SerializeField, Range(0f, 10f)] float breathing = 2f;
        [Tooltip("Respirations par seconde.")]
        [SerializeField, Min(0f)] float breathRate = 0.4f;

        /// <summary>Os animés, du parent vers l'enfant (chaque os hérite de la rotation de son parent).</summary>
        protected static readonly string[] Bones =
        {
            "Spine_01", "Spine_02", "Spine_03", "Neck", "Head",
            "Shoulder_L", "Elbow_L", "Hand_L", "Shoulder_R", "Elbow_R", "Hand_R",
            "UpperLeg_L", "LowerLeg_L", "Ankle_L", "UpperLeg_R", "LowerLeg_R", "Ankle_R",
        };

        /// <summary>Une pose : rotations des os (degrés, repère du personnage), descente du bassin (m), penchée du secours (°).</summary>
        protected struct PoseDef
        {
            public (string bone, Vector3 euler)[] Bones;
            public float Drop, Lean;
            public bool Still; // pas de respiration (mort)
        }

        /// <summary>Les poses, dans l'ordre de l'énumération de la sous-classe.</summary>
        protected abstract PoseDef[] Table { get; }

        static readonly Dictionary<Type, Vector3[][]> Cache = new Dictionary<Type, Vector3[][]>();

        protected static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        /// <summary>Jambes fléchies (cuisse levée vers l'avant, genou replié, cheville) : même angle des deux côtés.</summary>
        protected static (string, Vector3)[] Legs(float thigh, float knee, float ankle) => new[]
        {
            ("UpperLeg_L", V(-thigh, 0f, 0f)), ("LowerLeg_L", V(knee, 0f, 0f)), ("Ankle_L", V(-ankle, 0f, 0f)),
            ("UpperLeg_R", V(-thigh, 0f, 0f)), ("LowerLeg_R", V(knee, 0f, 0f)), ("Ankle_R", V(-ankle, 0f, 0f)),
        };

        /// <summary>Bras symétriques : baissés de `down`° (négatif : levés), portés en avant de `forward`°, coudes pliés de `elbow`°.</summary>
        protected static (string, Vector3)[] Arms(float down, float forward, float elbow) => new[]
        {
            ("Shoulder_L", V(0f, forward, down)), ("Elbow_L", V(-elbow, 0f, 0f)),
            ("Shoulder_R", V(0f, -forward, -down)), ("Elbow_R", V(-elbow, 0f, 0f)),
        };

        /// <summary>Buste penché de `a`, `b`, `c` (trois vertèbres), cou et tête.</summary>
        protected static (string, Vector3)[] Spine(float a, float b, float c, float neck, float head, float twist = 0f) => new[]
        {
            ("Spine_01", V(a, twist * 0.3f, 0f)), ("Spine_02", V(b, twist * 0.4f, 0f)), ("Spine_03", V(c, twist * 0.3f, 0f)),
            ("Neck", V(neck, -twist * 0.4f, 0f)), ("Head", V(head, -twist * 0.3f, 0f)),
        };

        protected static PoseDef P(float drop, float lean, params (string, Vector3)[][] parts)
        {
            var all = new List<(string, Vector3)>();
            foreach (var p in parts)
                all.AddRange(p);
            return new PoseDef { Bones = all.ToArray(), Drop = drop, Lean = lean };
        }

        Transform[] _bones;
        Quaternion[] _bind;
        Transform _hips;
        Vector3 _hipsBind;
        Vector3[] _from, _current;
        Vector3[][] _poses;
        float _blend = 1f, _blendDuration = 0.2f, _time, _dropFrom, _drop, _leanFrom, _lean;

        /// <summary>Indice de la pose en cours.</summary>
        public int CurrentIndex { get; private set; }
        /// <summary>Vrai si le modèle Synty est animé (squelette trouvé).</summary>
        public bool Rigged => _bones != null;

        void Awake() => Init();

        void Init()
        {
            BuildTable();
            if (_bones != null || skeleton == null)
                return;
            var found = new Dictionary<string, Transform>();
            foreach (var t in skeleton.GetComponentsInChildren<Transform>(true))
                found.TryAdd(t.name, t);
            if (!found.TryGetValue("Hips", out _hips))
                return;
            _bones = new Transform[Bones.Length];
            _bind = new Quaternion[Bones.Length];
            for (var i = 0; i < Bones.Length; i++)
            {
                found.TryGetValue(Bones[i], out _bones[i]);
                if (_bones[i] != null)
                    _bind[i] = _bones[i].localRotation;
            }
            _hipsBind = _hips.localPosition;
            _current = (Vector3[])_poses[CurrentIndex].Clone();
            _from = (Vector3[])_current.Clone();
        }

        void BuildTable()
        {
            if (_poses != null)
                return;
            if (Cache.TryGetValue(GetType(), out _poses))
                return;
            var index = new Dictionary<string, int>();
            for (var i = 0; i < Bones.Length; i++)
                index[Bones[i]] = i;
            var table = Table;
            _poses = new Vector3[table.Length][];
            for (var p = 0; p < table.Length; p++)
            {
                var angles = new Vector3[Bones.Length];
                foreach (var (bone, euler) in table[p].Bones)
                    angles[index[bone]] = euler;
                _poses[p] = angles;
            }
            Cache[GetType()] = _poses;
        }

        /// <summary>Passe à la pose n° `pose` en `duration` secondes (négatif : la durée par défaut).</summary>
        protected void SetPoseIndex(int pose, float duration)
        {
            CurrentIndex = pose;
            _blend = 0f;
            _blendDuration = duration < 0f ? blendTime : Mathf.Max(0.001f, duration);
            if (_current != null)
                Array.Copy(_current, _from, _current.Length);
            _dropFrom = _drop;
            _leanFrom = _lean;
        }

        /// <summary>Nombre de poses.</summary>
        public int PoseCount => Table.Length;

        /// <summary>Prend la pose tout de suite, sans transition (planche des poses, dans l'éditeur aussi).</summary>
        public void ApplyNowIndex(int pose)
        {
            Init();
            SetPoseIndex(pose, 0.001f);
            _blend = 1f;
            Apply();
        }

        void LateUpdate()
        {
            _time += Time.deltaTime;
            if (_blend < 1f)
                _blend = Mathf.Min(1f, _blend + Time.deltaTime / _blendDuration);
            Apply();
        }

        void Apply()
        {
            var table = Table;
            var t = _blend * _blend * (3f - 2f * _blend);
            _lean = Mathf.Lerp(_leanFrom, table[CurrentIndex].Lean, t);
            _drop = Mathf.Lerp(_dropFrom, table[CurrentIndex].Drop, t);
            if (_bones == null)
            {
                if (fallbackBody != null)
                    fallbackBody.localRotation = Quaternion.Euler(_lean, 0f, 0f);
                return;
            }
            var to = _poses[CurrentIndex];
            for (var i = 0; i < _current.Length; i++)
                _current[i] = Vector3.Lerp(_from[i], to[i], t);
            var breath = table[CurrentIndex].Still ? 0f : Mathf.Sin(_time * breathRate * Mathf.PI * 2f) * breathing;

            var frame = skeleton.rotation;
            var inverse = Quaternion.Inverse(frame);
            for (var i = 0; i < _bones.Length; i++)
            {
                var bone = _bones[i];
                if (bone == null)
                    continue;
                bone.localRotation = _bind[i];
                var euler = _current[i];
                if (i == 2)
                    euler.x -= breath; // le haut du buste se gonfle
                if (euler == Vector3.zero)
                    continue;
                bone.rotation = frame * Quaternion.Euler(euler) * inverse * bone.rotation;
            }
            _hips.localPosition = _hipsBind;
            _hips.position += skeleton.TransformVector(Vector3.down * _drop);
        }
    }
}
