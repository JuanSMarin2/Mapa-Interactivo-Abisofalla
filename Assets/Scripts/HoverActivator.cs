using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HoverActivator : MonoBehaviour
{
    [SerializeField] private List<GameObject> targets;
    [SerializeField] private float duration = 0.2f;
    [SerializeField] private Vector3 hiddenScale = Vector3.zero;
    [SerializeField] private Vector2 hoverExitAreaSize = Vector2.zero;
    [SerializeField] private Vector2 hoverExitAreaOffset = Vector2.zero;
    [SerializeField] private Color gizmoColor = new Color(1f, 0.85f, 0f, 0.7f);

    private Dictionary<GameObject, Vector3> originalScales = new Dictionary<GameObject, Vector3>();
    private Dictionary<GameObject, Coroutine> coroutines = new Dictionary<GameObject, Coroutine>();
    private Camera cachedCamera;
    private bool isHoverActive;
    private static int activeHoverCount;

    private void Awake()
    {
        cachedCamera = Camera.main;

        foreach (var target in targets)
        {
            if (target == null) continue;

            originalScales[target] = target.transform.localScale;
            target.transform.localScale = hiddenScale;
            target.SetActive(false);
        }
    }

    private void OnMouseEnter()
    {
        if (isHoverActive)
            return;

        bool canBypassHoverLock = CompareTag("Data");
        if (activeHoverCount > 0 && !canBypassHoverLock)
            return;

        isHoverActive = true;
        activeHoverCount++;

        foreach (var target in targets)
        {
            if (target == null) continue;

            if (coroutines.ContainsKey(target) && coroutines[target] != null)
                StopCoroutine(coroutines[target]);

            target.SetActive(true);
            coroutines[target] = StartCoroutine(ScaleRoutine(target, hiddenScale, originalScales[target]));
        }
    }

    private void Update()
    {
        if (!isHoverActive)
            return;

        if (IsMouseInsideHoverExitArea())
            return;

        isHoverActive = false;
        activeHoverCount = Mathf.Max(0, activeHoverCount - 1);

        foreach (var target in targets)
        {
            if (target == null) continue;

            if (coroutines.ContainsKey(target) && coroutines[target] != null)
                StopCoroutine(coroutines[target]);

            coroutines[target] = StartCoroutine(
                ScaleRoutine(target, target.transform.localScale, hiddenScale, true)
            );
        }
    }

    private void OnDisable()
    {
        if (!isHoverActive)
            return;

        isHoverActive = false;
        activeHoverCount = Mathf.Max(0, activeHoverCount - 1);
    }

    private bool IsMouseInsideHoverExitArea()
    {
        if (cachedCamera == null)
            cachedCamera = Camera.main;

        if (cachedCamera == null)
            return false;

        GetEffectiveHoverArea(out Vector2 areaSize, out Vector2 areaOffset);

        Vector2 halfSize = areaSize * 0.5f;
        Vector3 worldCenter = transform.position + new Vector3(areaOffset.x, areaOffset.y, 0f);

        Vector3 mouseScreenPosition = Input.mousePosition;
        mouseScreenPosition.z = Mathf.Abs(cachedCamera.transform.position.z - worldCenter.z);
        Vector3 mouseWorldPosition = cachedCamera.ScreenToWorldPoint(mouseScreenPosition);

        bool insideX = mouseWorldPosition.x >= worldCenter.x - halfSize.x && mouseWorldPosition.x <= worldCenter.x + halfSize.x;
        bool insideY = mouseWorldPosition.y >= worldCenter.y - halfSize.y && mouseWorldPosition.y <= worldCenter.y + halfSize.y;

        return insideX && insideY;
    }

    private void GetEffectiveHoverArea(out Vector2 areaSize, out Vector2 areaOffset)
    {
        if (hoverExitAreaSize.x > 0f && hoverExitAreaSize.y > 0f)
        {
            areaSize = hoverExitAreaSize;
            areaOffset = hoverExitAreaOffset;
            return;
        }

        if (TryGetColliderArea(out Vector2 colliderSize, out Vector2 colliderOffset))
        {
            areaSize = colliderSize;
            areaOffset = colliderOffset;
            return;
        }

        areaSize = Vector2.one;
        areaOffset = Vector2.zero;
    }

    private bool TryGetColliderArea(out Vector2 colliderSize, out Vector2 colliderOffset)
    {
        Collider2D collider2D = GetComponent<Collider2D>();
        if (collider2D != null)
        {
            Bounds bounds = collider2D.bounds;
            colliderSize = new Vector2(bounds.size.x, bounds.size.y);
            Vector3 localCenter = transform.InverseTransformPoint(bounds.center);
            colliderOffset = new Vector2(localCenter.x, localCenter.y);
            return true;
        }

        Collider collider3D = GetComponent<Collider>();
        if (collider3D != null)
        {
            Bounds bounds = collider3D.bounds;
            colliderSize = new Vector2(bounds.size.x, bounds.size.y);
            Vector3 localCenter = transform.InverseTransformPoint(bounds.center);
            colliderOffset = new Vector2(localCenter.x, localCenter.y);
            return true;
        }

        colliderSize = Vector2.zero;
        colliderOffset = Vector2.zero;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = gizmoColor;

        GetEffectiveHoverArea(out Vector2 areaSize, out Vector2 areaOffset);

        Vector3 center = transform.position + new Vector3(areaOffset.x, areaOffset.y, 0f);
        Vector3 size = new Vector3(areaSize.x, areaSize.y, 0.05f);

        Gizmos.DrawWireCube(center, size);
    }

    private void OnValidate()
    {
        hoverExitAreaSize.x = Mathf.Max(0f, hoverExitAreaSize.x);
        hoverExitAreaSize.y = Mathf.Max(0f, hoverExitAreaSize.y);
    }

    private IEnumerator ScaleRoutine(GameObject target, Vector3 from, Vector3 to, bool deactivateOnEnd = false)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, time / duration);
            target.transform.localScale = Vector3.Lerp(from, to, t);
            yield return null;
        }

        target.transform.localScale = to;

        if (deactivateOnEnd)
            target.SetActive(false);
    }
}