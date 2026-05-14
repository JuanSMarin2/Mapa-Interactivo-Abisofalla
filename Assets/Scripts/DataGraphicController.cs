using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DataGraphicController : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private GameObject graphicRoot;
    [SerializeField] private Image graphic1Image;
    [SerializeField] private Image graphic2Image;
    [SerializeField] private TextMeshProUGUI x1Text;
    [SerializeField] private TextMeshProUGUI x2Text;

    [Header("Data")]
    [SerializeField] private List<float> x1Values = new List<float>();
    [SerializeField] private List<float> x2Values = new List<float>();

    [Header("Timing")]
    [SerializeField] private float holdSeconds = 3f;
    [SerializeField] private float transitionSeconds = 2f;

    [Header("Scale Conversion")]
    [Tooltip("Y units that represent a fixed amount of value.")]
    [SerializeField] private float yUnitsPerStep = 0.5f;
    [Tooltip("Value units represented by the step in Y.")]
    [SerializeField] private float valueUnitsPerStep = 100f;

    private Coroutine graphicRoutine;
    private float x1MaxValue;
    private float x2MaxValue;

    public void StartGraphic()
    {
        if (graphicRoot != null)
        {
            graphicRoot.SetActive(true);
        }

        if (graphicRoutine != null)
        {
            StopCoroutine(graphicRoutine);
        }

        graphicRoutine = StartCoroutine(PlayGraphic());
    }

    private IEnumerator PlayGraphic()
    {
        int count = Mathf.Min(x1Values.Count, x2Values.Count);
        if (count <= 0)
        {
            yield break;
        }

        x1MaxValue = GetMaxValue(x1Values);
        x2MaxValue = GetMaxValue(x2Values);

        float currentX1 = x1Values[0];
        float currentX2 = x2Values[0];
        ApplyVisuals(currentX1, currentX2);

        for (int i = 0; i < count - 1; i++)
        {
            yield return new WaitForSeconds(holdSeconds);

            float startX1 = currentX1;
            float startX2 = currentX2;
            float targetX1 = x1Values[i + 1];
            float targetX2 = x2Values[i + 1];

            float elapsed = 0f;
            while (elapsed < transitionSeconds)
            {
                elapsed += Time.deltaTime;
                float t = transitionSeconds > 0f ? Mathf.Clamp01(elapsed / transitionSeconds) : 1f;
                currentX1 = Mathf.Lerp(startX1, targetX1, t);
                currentX2 = Mathf.Lerp(startX2, targetX2, t);
                ApplyVisuals(currentX1, currentX2);
                yield return null;
            }

            currentX1 = targetX1;
            currentX2 = targetX2;
            ApplyVisuals(currentX1, currentX2);
        }
    }

    private void ApplyVisuals(float x1Value, float x2Value)
    {
        if (graphic1Image != null)
        {
            //graphic1Image.transform.localScale = Vector3.one;
            graphic1Image.fillAmount = ValueToFill(x1Value, x1MaxValue);
        }

        if (graphic2Image != null)
        {
            //graphic2Image.transform.localScale = Vector3.one;
            graphic2Image.fillAmount = ValueToFill(x2Value, x2MaxValue);
        }

        if (x1Text != null)
        {
            x1Text.text = x1Value.ToString("0.##");
        }

        if (x2Text != null)
        {
            x2Text.text = x2Value.ToString("0.##");
        }
    }

    private float ValueToFill(float value, float maxValue)
    {
        if (maxValue <= 0f)
        {
            return 0f;
        }

        return Mathf.Clamp01(value / maxValue);
    }

    private static float GetMaxValue(List<float> values)
    {
        float maxValue = 0f;
        for (int i = 0; i < values.Count; i++)
        {
            if (values[i] > maxValue)
            {
                maxValue = values[i];
            }
        }

        return maxValue;
    }
}
