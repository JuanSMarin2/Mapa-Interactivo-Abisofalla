using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class LineGraphicManager : MonoBehaviour
{
    [System.Serializable]
    public class DropGroup
    {
        [SerializeField] private List<Transform> items = new List<Transform>();

        public IReadOnlyList<Transform> Items => items;
    }

    [Header("Groups")]
    [SerializeField] private List<DropGroup> groups = new List<DropGroup>();
    [SerializeField] private float startOffsetY = 5f;

    [Header("Tween")]
    [SerializeField] private float moveDuration = 0.6f;
    [SerializeField] private float delayBetweenGroups = 0.2f;
    [SerializeField] private Ease moveEase = Ease.OutCubic;

    private readonly Dictionary<Transform, Vector3> targetPositions = new Dictionary<Transform, Vector3>();

    private void Awake()
    {
        CacheTargets();
        PlaceItemsAbove();
    }

    private void CacheTargets()
    {
        targetPositions.Clear();

        for (int g = 0; g < groups.Count; g++)
        {
            IReadOnlyList<Transform> items = groups[g].Items;
            for (int i = 0; i < items.Count; i++)
            {
                Transform item = items[i];
                if (item == null || targetPositions.ContainsKey(item)) continue;

                targetPositions[item] = item.position;
            }
        }
    }

    private void PlaceItemsAbove()
    {
        foreach (KeyValuePair<Transform, Vector3> pair in targetPositions)
        {
            Transform item = pair.Key;
            Vector3 startPos = pair.Value;
            startPos.y += startOffsetY;
            item.position = startPos;
        }
    }

    private void PlaySequence()
    {
        Sequence sequence = DOTween.Sequence();

        for (int g = 0; g < groups.Count; g++)
        {
            IReadOnlyList<Transform> items = groups[g].Items;
            float delay = g * delayBetweenGroups;

            for (int i = 0; i < items.Count; i++)
            {
                Transform item = items[i];
                if (item == null || !targetPositions.TryGetValue(item, out Vector3 target)) continue;

                sequence.Insert(delay, item.DOMove(target, moveDuration).SetEase(moveEase));
            }
        }
    }

    public void Play()
    {
        PlaySequence();
    }
}
