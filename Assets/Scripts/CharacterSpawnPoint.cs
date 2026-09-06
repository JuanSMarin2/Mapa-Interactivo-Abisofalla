using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterSpawnPoint : MonoBehaviour
{
    [Header("Spawn Area")]
    [SerializeField] private Vector2 spawnArea = new Vector2(4f, 2f);
    [SerializeField] private bool moveRight = true;

    [Header("Spawn Rules")]
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private bool limitEnabled = false;
    [SerializeField] private int maxSimultaneous = 10;

    [Header("Character Settings")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float lifetime = 8f;
    [SerializeField] private int orderInLayer = 5;

    private readonly List<Character> activeCharacters = new List<Character>();
    private Coroutine spawnRoutine;

    private void OnEnable()
    {
        spawnRoutine = StartCoroutine(SpawnLoop());
    }

    private void OnDisable()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
        }
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Mathf.Max(0.05f, spawnInterval));
            TrySpawn();
        }
    }

    private void TrySpawn()
    {
        if (limitEnabled && activeCharacters.Count >= maxSimultaneous)
        {
            return;
        }

        Vector3 pos = GetRandomSpawnPosition();
        GameObject obj = new GameObject("Character");
        obj.transform.position = pos;
        Character character = obj.AddComponent<Character>();
        character.Initialize(moveSpeed, lifetime, moveRight ? Vector3.right : Vector3.left, orderInLayer);
        character.OnDestroyed += HandleCharacterDestroyed;
        activeCharacters.Add(character);
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float xOffset = Random.Range(-spawnArea.x * 0.5f, spawnArea.x * 0.5f);
        float yOffset = Random.Range(-spawnArea.y * 0.5f, spawnArea.y * 0.5f);
        Vector3 center = transform.position;
        return new Vector3(center.x + xOffset, center.y + yOffset, center.z);
    }

    private void HandleCharacterDestroyed(Character character)
    {
        if (character == null)
        {
            return;
        }

        character.OnDestroyed -= HandleCharacterDestroyed;
        activeCharacters.Remove(character);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.7f);
        Vector3 center = transform.position;
        Vector3 size = new Vector3(spawnArea.x, spawnArea.y, 0.01f);
        Gizmos.DrawWireCube(center, size);
    }

    public void Vanish()
    {
        Character.Vanish();
    }

    public void Kill()
    {
        Character.Kill();
    }
}
