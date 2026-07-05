using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class RandomCubeOutcomeManager : MonoBehaviour
{
    [SerializeField] private bool randomizeOnStart = true;
    [SerializeField] private string cubeNamePrefix = "Cube";

    private readonly List<CubeOutcomeTrigger> cubeTriggers = new();

    private void Start()
    {
        if (randomizeOnStart)
        {
            RandomizeOutcomes();
        }
    }

    [ContextMenu("Randomize Cube Outcomes")]
    public void RandomizeOutcomes()
    {
        CollectCubes();

        if (cubeTriggers.Count < 4)
        {
            Debug.LogWarning("Need at least 4 cube colliders to assign 2 Level 2 Light and 2 Level 2 Heavy outcomes.");
            return;
        }

        foreach (CubeOutcomeTrigger trigger in cubeTriggers)
        {
            trigger.Configure(CubeOutcomeType.Empty);
        }

        List<int> indexes = new();
        for (int i = 0; i < cubeTriggers.Count; i++)
        {
            indexes.Add(i);
        }

        Shuffle(indexes);

        cubeTriggers[indexes[0]].Configure(CubeOutcomeType.Level2Heavy);
        cubeTriggers[indexes[1]].Configure(CubeOutcomeType.Level2Heavy);
        cubeTriggers[indexes[2]].Configure(CubeOutcomeType.Level2Light);
        cubeTriggers[indexes[3]].Configure(CubeOutcomeType.Level2Light);

        for (int i = 4; i < indexes.Count; i++)
        {
            cubeTriggers[indexes[i]].Configure(CubeOutcomeType.Doom);
        }

        Debug.Log($"Cube outcomes randomized: 2 Heavy, 2 Light, {cubeTriggers.Count - 4} Doom.");
    }

    private void CollectCubes()
    {
        cubeTriggers.Clear();

        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child == transform || !child.name.StartsWith(cubeNamePrefix))
            {
                continue;
            }

            if (!child.TryGetComponent(out Collider _))
            {
                continue;
            }

            if (!child.TryGetComponent(out CubeOutcomeTrigger trigger))
            {
                trigger = child.gameObject.AddComponent<CubeOutcomeTrigger>();
            }

            cubeTriggers.Add(trigger);
        }
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int swapIndex = Random.Range(0, i + 1);
            (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
        }
    }
}
