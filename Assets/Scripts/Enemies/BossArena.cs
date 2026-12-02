using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Deckscent
{
    /// <summary>
    /// Scènes de test des boss (Assets/Scenes/Bosses/, demande de l'utilisateur) : au lancement,
    /// recommence le donjon au sous-sol voulu, remplit la mission pour que le jeu pose l'antre, et
    /// pose le joueur à quelques pas du boss, tourné vers lui. Sans rien poser ni explorer.
    /// </summary>
    public class BossArena : MonoBehaviour
    {
        [Tooltip("Sous-sol simulé : il choisit le boss (1 loup-garou, 2 golem élémentaire, 3 Slayer ; 4 à 6 : les mêmes, renforcés).")]
        [SerializeField, Min(1)] int floor = 1;
        [Tooltip("Nombre de pas entre le joueur et le boss à l'arrivée (le boss se réveille à 5 cases s'il voit le joueur).")]
        [SerializeField, Range(1, 12)] int distance = 6;
        [Tooltip("Le donjon (trouvé dans la scène si vide).")]
        [SerializeField] Dungeon dungeon;
        [Tooltip("Le joueur (trouvé dans la scène si vide).")]
        [SerializeField] PlayerController player;

        IEnumerator Start()
        {
            if (dungeon == null)
                dungeon = FindAnyObjectByType<Dungeon>();
            if (player == null)
                player = FindAnyObjectByType<PlayerController>();
            if (dungeon == null || player == null)
            {
                Debug.LogError("Arène du boss : il faut un Donjon et un joueur dans la scène.", this);
                yield break;
            }
            // Une image : le joueur et le Spawner ont démarré sur l'étage 1.
            yield return null;
            dungeon.StartAtFloor(floor);
            player.PlaceAtStart();
            // Mission remplie d'emblée : le MissionTracker pose l'antre (sinon on la pose ici).
            var mission = new Mission(new[] { new MissionGoal(GoalKind.Turns, 1) });
            dungeon.SetMission(mission);
            mission.SetTurn(1);
            if (dungeon.Board.BossLair == null && !dungeon.TryPlaceBossLair(player.Cell))
            {
                Debug.LogError("Arène du boss : pas de place pour l'antre.", this);
                yield break;
            }
            yield return null;
            var bosses = GridEntity.AllOf<Boss>();
            if (bosses.Count == 0)
            {
                Debug.LogError("Arène du boss : l'antre est posée mais aucun boss n'est apparu (prefab manquant sur le Spawner ?).", this);
                yield break;
            }
            var boss = bosses[0];
            var blocked = new HashSet<Vector2Int>();
            foreach (var e in GridEntity.All)
                if (e != boss && e.BlocksPlayer)
                    blocked.Add(e.Cell);
            var path = GridPath.Find(dungeon.Maze, player.Cell, boss.Cell, 200, blocked);
            if (path.Count == 0)
            {
                Debug.LogWarning("Arène du boss : pas de chemin jusqu'au boss, le joueur reste au départ.", this);
                yield break;
            }
            // Le chemin va du premier pas jusqu'au boss : on s'arrête `distance` pas avant lui.
            var index = path.Count - 1 - distance;
            var cell = index >= 0 ? path[index] : player.Cell;
            // Tourné vers le boss (l'axe le plus long), sinon vers le pas suivant du chemin.
            var delta = boss.Cell - cell;
            var toward = Mathf.Abs(delta.x) >= Mathf.Abs(delta.y)
                ? new Vector2Int(System.Math.Sign(delta.x), 0)
                : new Vector2Int(0, System.Math.Sign(delta.y));
            var facing = System.Array.IndexOf(Grid.Dirs, toward);
            if (facing < 0)
                facing = System.Array.IndexOf(Grid.Dirs, path[index + 1] - cell);
            player.PlaceAt(cell, facing);
        }
    }
}
