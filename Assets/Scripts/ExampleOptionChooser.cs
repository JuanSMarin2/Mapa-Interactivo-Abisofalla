using System.Collections;
using UnityEngine;

public class ExampleOptionChooser : MonoBehaviour
{

    [SerializeField] private GameObject optionARoot;
    [SerializeField] private GameObject optionACon;

    [SerializeField] private GameObject Camera;


    [SerializeField] private GameObject optionBRoot;
    [SerializeField] private GameObject optionBCon;

    [SerializeField] private GameObject continueButton;


private void Start()
    {
        // Initially disable both options
        optionARoot.SetActive(false);
        optionACon.SetActive(false);
        optionBRoot.SetActive(false);
        optionBCon.SetActive(false);
        continueButton.SetActive(false);
    }




    public void ChooseOption(int option)
    {
        switch (option)
        {
            case 1:
                optionACon.SetActive(true);
                optionARoot.SetActive(true);
                break;
            case 2:
                optionBCon.SetActive(true);
                optionBRoot.SetActive(true);
                break;
            default:
             
                break;
        }

        continueButton.SetActive(true);
        StartCoroutine(CameraMovement());

    }

    private IEnumerator CameraMovement()
    {
        for (float i = 0; i < 1.2f; i += 0.1f)
        {
            Camera.transform.position += new Vector3(0, -i, 0f);
            yield return null; // Wait for the next frame
        }
    }

}
