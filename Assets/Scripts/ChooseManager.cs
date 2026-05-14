using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseManager : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button buttonA;
    [SerializeField] private Button buttonB;

    [SerializeField] private Beat beatA;
    [SerializeField] private Beat beatB;

    [Header("Objects To Activate")]
    [SerializeField] private List<GameObject> objectsForA;
    [SerializeField] private List<GameObject> objectsForB;
    [SerializeField] private List<GameObject> objectsForGameOver;

    [Header("Game Over Settings")]
    [SerializeField] private float gameOverDuration = 2f;

    private void Awake()
    {
        // Asegurar que TODOS los objetos comiencen desactivados
        DeactivateList(objectsForA);
        DeactivateList(objectsForB);
        DeactivateList(objectsForGameOver);
    }

    public void MakeChoice(int choice)
    {
        // Stop beats
        beatA.StopBeat();
        beatB.StopBeat();

        // Disable interaction
        buttonA.interactable = false;
        buttonB.interactable = false;

        switch (choice)
        {
            case 1: // A
                ActivateList(objectsForA);
                break;

            case 2: // B
                ActivateList(objectsForB);
                break;

            case 0: // GameOver
                StartCoroutine(GameOverRoutine());
                break;
        }
    }

    private void ActivateList(List<GameObject> list)
    {
        foreach (GameObject go in list)
        {
            if (go != null)
                go.SetActive(true);
        }
    }

    private void DeactivateList(List<GameObject> list)
    {
        foreach (GameObject go in list)
        {
            if (go != null)
                go.SetActive(false);
        }
    }

    private IEnumerator GameOverRoutine()
    {
        ActivateList(objectsForGameOver);

        yield return new WaitForSeconds(gameOverDuration);

        DeactivateList(objectsForGameOver);

        // Reactivar botones
        buttonA.interactable = true;
        buttonB.interactable = true;

        beatA.StartBeat();
        beatB.StartBeat();
    }
}
