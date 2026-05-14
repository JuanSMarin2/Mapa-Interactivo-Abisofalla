using UnityEngine;

public class Beat : MonoBehaviour
{
    [Header("Beat Settings")]
    [SerializeField] private float beatSpeed = 4f;
    [SerializeField] private float beatAmount = 0.2f;

    private Vector3 _originalScale;
    private bool _isBeating = true;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    private void Update()
    {
        if (!_isBeating) return;

        float scaleOffset = Mathf.Sin(Time.time * beatSpeed) * beatAmount;
        transform.localScale = _originalScale + Vector3.one * scaleOffset;
    }

    public void StopBeat()
    {
        _isBeating = false;
        transform.localScale = _originalScale;
    }

    public void StartBeat()
    {
        _isBeating = true;
    }
}
