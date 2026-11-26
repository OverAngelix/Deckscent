using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Pose d'un personnage Synty (POLYGON Fantasy Characters) sans animation dans les packs : les
    /// bras quittent la pose en A et tombent le long du corps, avant-bras un peu en avant, et le
    /// buste respire lentement. Les os sont trouvés par leur nom (Shoulder_L, Elbow_L…). Aussi
    /// dans l'éditeur, pour les captures.
    /// </summary>
    [ExecuteAlways]
    public class NpcPose : MonoBehaviour
    {
        [Tooltip("Écart des bras vers l'extérieur (0 = collés au corps).")]
        [SerializeField, Range(0f, 1f)] float armSpread = 0.18f;
        [Tooltip("Avant-bras portés vers l'avant (0 = bras tendus, 1 = coudes à angle droit).")]
        [SerializeField, Range(0f, 1.5f)] float forearmForward = 0.6f;
        [Tooltip("Tête penchée en avant, vers l'étal (degrés).")]
        [SerializeField, Range(-20f, 30f)] float headTilt = 8f;
        [Tooltip("Amplitude de la respiration (degrés de buste).")]
        [SerializeField, Range(0f, 5f)] float breath = 1.2f;
        [Tooltip("Durée d'une respiration (secondes).")]
        [SerializeField, Min(0.5f)] float breathPeriod = 4f;

        Transform _shoulderL, _shoulderR, _elbowL, _elbowR, _handL, _handR, _spine, _head;
        Quaternion[] _rest;
        Transform[] _bones;

        void OnEnable()
        {
            _shoulderL = Find("Shoulder_L");
            _shoulderR = Find("Shoulder_R");
            _elbowL = Find("Elbow_L");
            _elbowR = Find("Elbow_R");
            _handL = Find("Hand_L");
            _handR = Find("Hand_R");
            _spine = Find("Spine_02");
            _head = Find("Head");
            _bones = new[] { _shoulderL, _shoulderR, _elbowL, _elbowR, _spine, _head };
            _rest = new Quaternion[_bones.Length];
            for (var i = 0; i < _bones.Length; i++)
                if (_bones[i] != null)
                    _rest[i] = _bones[i].localRotation;
        }

        void OnDisable()
        {
            // Rend la pose d'origine (dans l'éditeur, le prefab reste propre).
            if (_bones == null)
                return;
            for (var i = 0; i < _bones.Length; i++)
                if (_bones[i] != null)
                    _bones[i].localRotation = _rest[i];
        }

        Transform Find(string name)
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == name)
                    return t;
            return null;
        }

        void LateUpdate()
        {
            if (_bones == null)
                return;
            for (var i = 0; i < _bones.Length; i++)
                if (_bones[i] != null)
                    _bones[i].localRotation = _rest[i];

            var t = Application.isPlaying ? Time.unscaledTime : 0f;
            var breathe = Mathf.Sin(t * Mathf.PI * 2f / breathPeriod) * breath;
            if (_spine != null)
                _spine.rotation = Quaternion.AngleAxis(breathe, transform.right) * _spine.rotation;

            var down = -transform.up;
            Aim(_shoulderL, _elbowL, down - transform.right * armSpread);
            Aim(_shoulderR, _elbowR, down + transform.right * armSpread);
            Aim(_elbowL, _handL, down + transform.forward * forearmForward - transform.right * armSpread * 0.5f);
            Aim(_elbowR, _handR, down + transform.forward * forearmForward + transform.right * armSpread * 0.5f);
            if (_head != null)
                _head.rotation = Quaternion.AngleAxis(headTilt + breathe * 0.5f, transform.right) * _head.rotation;
        }

        /// <summary>Tourne `bone` pour que son enfant `child` soit dans la direction `dir` (monde).</summary>
        static void Aim(Transform bone, Transform child, Vector3 dir)
        {
            if (bone == null || child == null)
                return;
            var current = child.position - bone.position;
            if (current.sqrMagnitude < 1e-6f)
                return;
            bone.rotation = Quaternion.FromToRotation(current, dir.normalized) * bone.rotation;
        }
    }
}
