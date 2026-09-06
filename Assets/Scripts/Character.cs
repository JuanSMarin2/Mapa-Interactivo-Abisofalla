using System;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    private enum Shape
    {
        Square,
        Circle
    }

    private enum State
    {
        Idle,
        Walk,
        Dead
    }

    private static readonly List<Character> Active = new List<Character>();

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float lifetime = 8f;

    [Header("Animation")]
    [SerializeField] private float animSpeed = 2.5f;
    [SerializeField] private float idleBob = 0.05f;
    [SerializeField] private float walkBob = 0.1f;
    [SerializeField] private float limbSwing = 30f;

    [Header("Rendering")]
    [SerializeField] private int orderInLayer = 5;

    [Header("Death")]
    [SerializeField] private float deathDuration = 0.6f;
    [SerializeField] private float deathFallDistance = 0.3f;
    [SerializeField] private float puddleScale = 0.5f;

    private Vector3 moveDirection = Vector3.right;
    private float lifetimeRemaining;
    private float groundY;
    private State state = State.Walk;
    private float deathStartTime;
    private bool puddleSpawned;

    private Transform modelRoot;
    private Transform body;
    private Transform head;
    private Transform armL;
    private Transform armR;
    private Transform legL;
    private Transform legR;

    private static Sprite squareSprite;
    private static Sprite circleSprite;

    public Action<Character> OnDestroyed;

    public static void Vanish()
    {
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            if (Active[i] != null)
            {
                Active[i].VanishImmediate();
            }
        }
    }

    public static void Kill()
    {
        for (int i = Active.Count - 1; i >= 0; i--)
        {
            if (Active[i] != null)
            {
                Active[i].EnterDeath();
            }
        }
    }

    public void Initialize(float speed, float life, Vector3 direction, int sortingOrder)
    {
        moveSpeed = speed;
        lifetime = life;
        Vector3 planar = new Vector3(direction.x, 0f, 0f);
        moveDirection = planar == Vector3.zero ? Vector3.right : planar.normalized;
        orderInLayer = sortingOrder;
        ApplySorting();
    }

    private void Awake()
    {
        BuildProceduralModel();
        lifetimeRemaining = lifetime;
        groundY = transform.position.y;
        state = State.Walk;
    }

    private void OnEnable()
    {
        if (!Active.Contains(this))
        {
            Active.Add(this);
        }
    }

    private void OnDisable()
    {
        Active.Remove(this);
    }

    private void Update()
    {
        if (state != State.Dead)
        {
            Vector3 delta = moveDirection * moveSpeed * Time.deltaTime;
            transform.position += new Vector3(delta.x, 0f, 0f);
            transform.position = new Vector3(transform.position.x, groundY, transform.position.z);
            AnimateAlive();
        }
        else
        {
            AnimateDeath();
        }

        lifetimeRemaining -= Time.deltaTime;
        if (lifetimeRemaining <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void AnimateAlive()
    {
        float t = Time.time * animSpeed;
        if (state == State.Idle)
        {
            float bob = Mathf.Sin(t) * idleBob;
            modelRoot.localPosition = new Vector3(0f, bob, 0f);
            ApplyLimbSwing(0f);
        }
        else
        {
            float bob = Mathf.Abs(Mathf.Sin(t)) * walkBob;
            modelRoot.localPosition = new Vector3(0f, bob, 0f);
            float swing = Mathf.Sin(t) * limbSwing;
            ApplyLimbSwing(swing);
        }
    }

    private void ApplyLimbSwing(float swing)
    {
        armL.localRotation = Quaternion.Euler(0f, 0f, swing);
        armR.localRotation = Quaternion.Euler(0f, 0f, -swing);
        legL.localRotation = Quaternion.Euler(0f, 0f, -swing);
        legR.localRotation = Quaternion.Euler(0f, 0f, swing);
    }

    private void AnimateDeath()
    {
        float elapsed = Time.time - deathStartTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, deathDuration));
        float tilt = Mathf.Lerp(0f, 90f, t);
        float drop = Mathf.Lerp(0f, deathFallDistance, t);
        modelRoot.localRotation = Quaternion.Euler(0f, 0f, tilt);
        modelRoot.localPosition = new Vector3(0f, -drop, 0f);

        if (!puddleSpawned && t >= 1f)
        {
            SpawnPuddle();
            puddleSpawned = true;
        }
    }

    private void EnterDeath()
    {
        if (state == State.Dead)
        {
            return;
        }

        state = State.Dead;
        deathStartTime = Time.time;
    }

    private void VanishImmediate()
    {
        Destroy(gameObject);
    }

    private void SpawnPuddle()
    {
        GameObject puddle = new GameObject("Puddle");
        puddle.name = "Puddle";
        puddle.transform.SetParent(transform, false);
        puddle.transform.localPosition = new Vector3(0f, -0.45f, 0f);
        puddle.transform.localScale = new Vector3(puddleScale, puddleScale, 1f);

        var renderer = puddle.AddComponent<SpriteRenderer>();
        renderer.sprite = GetCircleSprite();
        renderer.color = new Color(0.5f, 0f, 0f);
        renderer.sortingOrder = orderInLayer;
    }

    private void BuildProceduralModel()
    {
        modelRoot = new GameObject("ModelRoot").transform;
        modelRoot.SetParent(transform, false);

        body = CreatePart("Body", Shape.Square, new Vector3(0f, 0.2f, 0f), new Vector3(0.5f, 0.7f, 1f));
        head = CreatePart("Head", Shape.Circle, new Vector3(0f, 0.85f, 0f), new Vector3(0.35f, 0.35f, 1f));

        armL = CreatePart("ArmL", Shape.Square, new Vector3(-0.35f, 0.4f, 0f), new Vector3(0.15f, 0.5f, 1f));
        armR = CreatePart("ArmR", Shape.Square, new Vector3(0.35f, 0.4f, 0f), new Vector3(0.15f, 0.5f, 1f));
        legL = CreatePart("LegL", Shape.Square, new Vector3(-0.15f, -0.2f, 0f), new Vector3(0.2f, 0.6f, 1f));
        legR = CreatePart("LegR", Shape.Square, new Vector3(0.15f, -0.2f, 0f), new Vector3(0.2f, 0.6f, 1f));

        ApplyRandomColors();
        ApplySorting();
    }

    private Transform CreatePart(string partName, Shape shape, Vector3 localPos, Vector3 localScale)
    {
        GameObject part = new GameObject(partName);
        part.name = partName;
        part.transform.SetParent(modelRoot, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;
        var renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = shape == Shape.Circle ? GetCircleSprite() : GetSquareSprite();
        renderer.sortingOrder = orderInLayer;
        return part.transform;
    }

    private void ApplyRandomColors()
    {
        Color[] palette =
        {
            new Color(0.15f, 0.55f, 0.7f),
            new Color(0.8f, 0.6f, 0.2f),
            new Color(0.2f, 0.7f, 0.3f),
            new Color(0.7f, 0.25f, 0.3f),
            new Color(0.4f, 0.3f, 0.7f)
        };

        Color bodyColor = palette[UnityEngine.Random.Range(0, palette.Length)];
        Color headColor = palette[UnityEngine.Random.Range(0, palette.Length)];
        Color limbColor = palette[UnityEngine.Random.Range(0, palette.Length)];

        SetColor(body, bodyColor);
        SetColor(head, headColor);
        SetColor(armL, limbColor);
        SetColor(armR, limbColor);
        SetColor(legL, limbColor);
        SetColor(legR, limbColor);
    }

    private void SetColor(Transform target, Color color)
    {
        var renderer = target.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.color = color;
            renderer.sortingOrder = orderInLayer;
        }
    }

    private void ApplySorting()
    {
        if (modelRoot == null)
        {
            return;
        }

        var renderers = modelRoot.GetComponentsInChildren<SpriteRenderer>();
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].sortingOrder = orderInLayer;
        }
    }

    private Sprite GetSquareSprite()
    {
        if (squareSprite == null)
        {
            squareSprite = CreateSprite(TextureShape.Square);
        }

        return squareSprite;
    }

    private Sprite GetCircleSprite()
    {
        if (circleSprite == null)
        {
            circleSprite = CreateSprite(TextureShape.Circle);
        }

        return circleSprite;
    }

    private enum TextureShape
    {
        Square,
        Circle
    }

    private Sprite CreateSprite(TextureShape shape)
    {
        const int size = 32;
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;

        Color32 clear = new Color32(0, 0, 0, 0);
        Color32 solid = new Color32(255, 255, 255, 255);
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = (size - 2) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                if (shape == TextureShape.Square)
                {
                    texture.SetPixel(x, y, solid);
                }
                else
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    texture.SetPixel(x, y, dist <= radius ? solid : clear);
                }
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void OnDestroy()
    {
        if (OnDestroyed != null)
        {
            OnDestroyed(this);
        }
    }
}
