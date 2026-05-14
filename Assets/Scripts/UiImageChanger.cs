using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiImageChanger : MonoBehaviour
{
    [Serializable]
    private class NamedImage
    {
        public string name;
        public Sprite image;
    }

    [SerializeField] private Image sourceImage;
    [SerializeField] private List<NamedImage> images = new List<NamedImage>();

    private Dictionary<string, Sprite> imageByName = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);

    private void Awake()
    {
        RebuildLookup();
    }

    public void ChangeImage(string imageName)
    {
        if (sourceImage == null)
        {
            Debug.LogWarning("UiImageChanger: SourceImage no está asignado.", this);
            return;
        }

        if (string.IsNullOrWhiteSpace(imageName))
        {
            Debug.LogWarning("UiImageChanger: El nombre de imagen está vacío.", this);
            return;
        }

        if (imageByName.Count == 0)
            RebuildLookup();

        if (!imageByName.TryGetValue(imageName, out Sprite sprite))
        {
            Debug.LogWarning($"UiImageChanger: No se encontró imagen con nombre '{imageName}'.", this);
            return;
        }

        sourceImage.sprite = sprite;
    }

    private void RebuildLookup()
    {
        imageByName.Clear();

        foreach (var entry in images)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.name) || entry.image == null)
                continue;

            imageByName[entry.name] = entry.image;
        }
    }
}
