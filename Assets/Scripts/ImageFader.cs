using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageFader : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image targetImage;

    [Header("Images")]
    [SerializeField] private List<Sprite> images = new List<Sprite>();
    [SerializeField] private int startIndex = 0;
    [SerializeField] private bool loop = true;

    private int currentIndex = -1;

    private void Awake()
    {
        if (images == null || images.Count == 0)
        {
            return;
        }

        currentIndex = Mathf.Clamp(startIndex, 0, images.Count - 1);
        ApplyCurrentImage();
    }

    public void Next()
    {
        if (!CanChangeImage())
        {
            return;
        }

        int nextIndex = currentIndex + 1;
        if (nextIndex >= images.Count)
        {
            if (!loop)
            {
                return;
            }

            nextIndex = 0;
        }

        currentIndex = nextIndex;
        ApplyCurrentImage();
    }

    public void Prev()
    {
        if (!CanChangeImage())
        {
            return;
        }

        int prevIndex = currentIndex - 1;
        if (prevIndex < 0)
        {
            if (!loop)
            {
                return;
            }

            prevIndex = images.Count - 1;
        }

        currentIndex = prevIndex;
        ApplyCurrentImage();
    }

    private bool CanChangeImage()
    {
        if (targetImage == null)
        {
            Debug.LogWarning("ImageFader: TargetImage no esta asignado.", this);
            return false;
        }

        if (images == null || images.Count == 0)
        {
            Debug.LogWarning("ImageFader: No hay imagenes asignadas.", this);
            return false;
        }

        return true;
    }

    private void ApplyCurrentImage()
    {
        if (targetImage == null)
        {
            return;
        }

        targetImage.sprite = images[currentIndex];
    }
}
