using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Poses du Slayer (<see cref="Slayer"/>), os par os (voir <see cref="BoneRig"/>). Un bretteur
    /// agile à la grande lame, tenue à deux mains. Planche des poses : Deckscent > Planche des boss
    /// (docs/images/slayer.png).
    /// </summary>
    public class SlayerRig : BoneRig
    {
        public enum Pose
        {
            /// <summary>Endormi : à genou, tête inclinée, en méditation.</summary>
            Sommeil,
            /// <summary>En garde : lame tenue à deux mains, en travers, jambes fléchies.</summary>
            Garde,
            /// <summary>Estoc : la lame portée droit devant, en fente.</summary>
            Estoc,
            /// <summary>Arme le moulinet : buste tourné, lame ramenée en arrière (annonce).</summary>
            Armer,
            /// <summary>Le moulinet : bras tendus, il tourne sur lui-même (la rotation est animée par le Slayer).</summary>
            Moulinet,
            /// <summary>Se ramasse avant le bond : accroupi, lame en arrière (annonce).</summary>
            Ramasse,
            /// <summary>En plein bond : lame au-dessus de la tête.</summary>
            Bond,
            /// <summary>Retombe en abattant la lame.</summary>
            Abattre,
            /// <summary>En garde haute : lame en travers devant lui, prêt à parer (annonce).</summary>
            Parade,
            /// <summary>Cri de guerre : lame levée (réveil, frénésie).</summary>
            Cri,
            /// <summary>Touché : rejeté en arrière.</summary>
            Touche,
            /// <summary>Mort : relâché.</summary>
            Mort,
        }

        static PoseDef[] _table;

        protected override PoseDef[] Table => _table ??= new[]
        {
            // Sommeil : un genou à terre (le droit), l'autre jambe pliée devant.
            P(0.55f, 25f, Spine(15, 10, 5, 30, 10), Arms(70, 45, 70),
                new[] { ("UpperLeg_L", V(-85, 0, 0)), ("LowerLeg_L", V(90, 0, 0)), ("UpperLeg_R", V(5, 0, 0)), ("LowerLeg_R", V(115, 0, 0)), ("Ankle_R", V(-30, 0, 0)) }),
            // Garde
            P(0.1f, 10f, Spine(10, 5, 0, -8, -5, 20),
                new[] { ("Shoulder_L", V(0, 70, 50)), ("Elbow_L", V(-80, 0, 0)), ("Shoulder_R", V(0, -55, -50)), ("Elbow_R", V(-75, 0, 0)), ("Hand_R", V(25, 0, 0)) },
                Legs(30, 45, 15)),
            // Estoc
            P(0.18f, 25f, Spine(20, 10, 5, -10, -5, -20),
                new[] { ("Shoulder_L", V(0, 25, 70)), ("Elbow_L", V(-30, 0, 0)), ("Shoulder_R", V(0, -88, -5)), ("Elbow_R", V(-5, 0, 0)), ("Hand_R", V(70, 0, 0)) },
                new[] { ("UpperLeg_L", V(-60, 0, 0)), ("LowerLeg_L", V(55, 0, 0)), ("UpperLeg_R", V(20, 0, 0)), ("LowerLeg_R", V(25, 0, 0)) }),
            // Armer (le moulinet)
            P(0.22f, 15f, Spine(10, 5, 0, -10, -5, 70),
                new[] { ("Shoulder_L", V(0, 60, 40)), ("Elbow_L", V(-60, 0, 0)), ("Shoulder_R", V(0, 25, -25)), ("Elbow_R", V(-25, 0, 0)) },
                Legs(45, 70, 25)),
            // Moulinet
            P(0.15f, 5f, Spine(10, 5, 0, -5, 0, -30),
                new[] { ("Shoulder_L", V(0, 30, 15)), ("Elbow_L", V(-15, 0, 0)), ("Shoulder_R", V(0, -30, -10)), ("Elbow_R", V(-5, 0, 0)) },
                Legs(40, 60, 20)),
            // Ramasse
            P(0.45f, 35f, Spine(35, 15, 5, -30, -15), Arms(45, -30, 25), Legs(70, 110, 40)),
            // Bond
            P(0.0f, -10f, Spine(-10, -5, 0, -15, -5), Arms(-70, 30, 50),
                new[] { ("UpperLeg_L", V(-70, 0, 0)), ("LowerLeg_L", V(90, 0, 0)), ("UpperLeg_R", V(-20, 0, 0)), ("LowerLeg_R", V(60, 0, 0)) }),
            // Abattre
            P(0.38f, 40f, Spine(40, 25, 10, -25, -10), Arms(30, 85, 0), Legs(60, 90, 30)),
            // Parade
            P(0.12f, 5f, Spine(5, 0, 0, -10, -5),
                new[] { ("Shoulder_L", V(0, 70, 35)), ("Elbow_L", V(-95, 0, 0)), ("Shoulder_R", V(0, -70, -35)), ("Elbow_R", V(-95, 0, 0)) },
                Legs(35, 50, 15)),
            // Cri
            P(0.05f, -15f, Spine(-10, -15, -5, -30, -20), Arms(-35, 15, 30), Legs(20, 30, 10)),
            // Touche
            P(0.05f, -18f, Spine(-10, -12, 0, 10, 15), Arms(65, 15, 40), Legs(15, 20, 5)),
            // Mort
            new PoseDef { Bones = P(0, 0, Spine(0, 0, 0, 20, 10), Arms(70, 20, 10), Legs(10, 10, 0)).Bones, Drop = 0.01f, Lean = 0f, Still = true },
        };

        public Pose Current => (Pose)CurrentIndex;

        public void SetPose(Pose pose, float duration = -1f) => SetPoseIndex((int)pose, duration);

        public void ApplyNow(Pose pose) => ApplyNowIndex((int)pose);
    }
}
