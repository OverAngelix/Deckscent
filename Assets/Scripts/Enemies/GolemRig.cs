using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Poses du golem élémentaire (<see cref="ElementalGolem"/>), os par os (voir <see cref="BoneRig"/>).
    /// Un colosse lourd : épaules basses, poings pendants, genoux fléchis. Planche des poses :
    /// Deckscent > Planche des boss (docs/images/golem.png).
    /// </summary>
    public class GolemRig : BoneRig
    {
        public enum Pose
        {
            /// <summary>Endormi : statue à genoux, tête basse, poings au sol.</summary>
            Sommeil,
            /// <summary>En garde : voûté, poings pendants, jambes fléchies.</summary>
            Garde,
            /// <summary>Coup de poing droit, porté vers l'avant.</summary>
            Frapper,
            /// <summary>Lève les deux poings au-dessus de la tête (annonce l'onde de choc).</summary>
            LeverPoings,
            /// <summary>Abat les deux poings au sol : l'onde de choc.</summary>
            Abattre,
            /// <summary>Soulève un rocher au-dessus de sa tête (annonce le jet).</summary>
            Soulever,
            /// <summary>Jette le rocher vers l'avant.</summary>
            Jeter,
            /// <summary>Rugit, poitrine en avant, bras écartés (réveil, 2ᵉ phase).</summary>
            Rugir,
            /// <summary>Touché : rejeté en arrière.</summary>
            Touche,
            /// <summary>Mort : relâché (l'effondrement est animé par le golem).</summary>
            Mort,
        }

        static PoseDef[] _table;

        protected override PoseDef[] Table => _table ??= new[]
        {
            // Sommeil
            P(0.62f, 45f, Spine(35, 20, 10, 25, 10), Arms(65, 55, 70), Legs(85, 125, 40)),
            // Garde
            P(0.12f, 12f, Spine(12, 10, 5, -12, -5), Arms(62, 30, 35), Legs(25, 40, 15)),
            // Frapper
            P(0.14f, 20f, Spine(15, 10, 5, -15, -5, -35),
                new[] { ("Shoulder_L", V(0, 35, 60)), ("Elbow_L", V(-60, 0, 0)), ("Shoulder_R", V(0, -88, -8)), ("Elbow_R", V(-5, 0, 0)) },
                Legs(35, 45, 15)),
            // LeverPoings
            P(0.06f, -15f, Spine(-8, -10, -5, -20, -10), Arms(-55, 25, 70), Legs(15, 25, 10)),
            // Abattre
            P(0.4f, 40f, Spine(40, 30, 15, -25, -10), Arms(35, 80, 5), Legs(55, 85, 30)),
            // Soulever
            P(0.08f, -10f, Spine(-12, -10, 0, -15, -10), Arms(-65, 35, 50), Legs(20, 30, 10)),
            // Jeter
            P(0.15f, 30f, Spine(30, 20, 10, -15, -5), Arms(25, 88, 0), Legs(40, 45, 15)),
            // Rugir
            P(0.05f, -20f, Spine(-10, -15, -5, -30, -20), Arms(15, -25, 45), Legs(15, 20, 10)),
            // Touche
            P(0.05f, -18f, Spine(-10, -12, 0, 10, 15), Arms(65, 15, 40), Legs(15, 20, 5)),
            // Mort
            new PoseDef { Bones = Join(Spine(0, 0, 0, 20, 10), Arms(70, 20, 10), Legs(10, 10, 0)), Drop = 0.01f, Lean = 0f, Still = true },
        };

        static (string, Vector3)[] Join(params (string, Vector3)[][] parts) => P(0, 0, parts).Bones;

        public Pose Current => (Pose)CurrentIndex;

        public void SetPose(Pose pose, float duration = -1f) => SetPoseIndex((int)pose, duration);

        public void ApplyNow(Pose pose) => ApplyNowIndex((int)pose);
    }
}
