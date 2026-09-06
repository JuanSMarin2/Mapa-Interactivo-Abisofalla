using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CityGraphicManager : MonoBehaviour
{
    [Header("Items")]
    [SerializeField] private List<Transform> items = new List<Transform>();
    [SerializeField] private float startOffsetY = 5f;

    [Header("Tween")]
    [SerializeField] private float moveDuration = 0.6f;
    [SerializeField] private float delayBetweenItems = 0.15f;
    [SerializeField] private Ease moveEase = Ease.OutCubic;

    [Header("Fade In")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float waitAfterMoveSeconds = 0.5f;
    [SerializeField] private float fadeDuration = 0.6f;

    private readonly List<Vector3> targetPositions = new List<Vector3>();

    private void Awake()
    {
        CacheTargets();
        PlaceItemsAbove();
        PrepareFadeImage();
    }

    private void Start()
    {
        PlaySequence();
    }

    private void CacheTargets()
    {
        targetPositions.Clear();
        for (int i = 0; i < items.Count; i++)
        {
            Transform item = items[i];
            targetPositions.Add(item != null ? item.position : Vector3.zero);
        }
    }

    private void PlaceItemsAbove()
    {
        for (int i = 0; i < items.Count; i++)
        {
            Transform item = items[i];
            if (item == null) continue;

            Vector3 startPos = targetPositions[i];
            startPos.y += startOffsetY;
            item.position = startPos;
        }
    }

    private void PrepareFadeImage()
    {
        if (fadeImage == null) return;

        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;
    }

    private void PlaySequence()
    {
        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < items.Count; i++)
        {
            Transform item = items[i];
            if (item == null) continue;

            Vector3 target = targetPositions[i];
            float delay = i * delayBetweenItems;

            sequence.Insert(delay, item.DOMove(target, moveDuration).SetEase(moveEase));
        }

        sequence.AppendInterval(waitAfterMoveSeconds);

        if (fadeImage != null)
        {
            sequence.Append(fadeImage.DOFade(1f, fadeDuration));
        }
    }
}
