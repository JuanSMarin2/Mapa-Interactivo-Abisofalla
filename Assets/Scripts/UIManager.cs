using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI Text1;
    [SerializeField] private TextMeshProUGUI Text2;
    
   [SerializeField] private string[] text1Strings = { "Texto 1 - Índice 0", "Texto 1 - Índice 1", "Texto 1 - Índice 2", 
                                       "Texto 1 - Índice 3", "Texto 1 - Índice 4", "Texto 1 - Índice 5",
                                       "Texto 1 - Índice 6", "Texto 1 - Índice 7", "Texto 1 - Índice 8",
                                       "Texto 1 - Índice 9" };
    
    [SerializeField] private string[] text2Strings = { "Texto 2 - Índice 0", "Texto 2 - Índice 1", "Texto 2 - Índice 2",
                                       "Texto 2 - Índice 3", "Texto 2 - Índice 4", "Texto 2 - Índice 5",
                                       "Texto 2 - Índice 6", "Texto 2 - Índice 7", "Texto 2 - Índice 8",
                                       "Texto 2 - Índice 9" };
    
    private int currentIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateTexts();
    }

    // Update is called once per frame
    void Update()
    {
        HandleNumberInput();
    }

    void HandleNumberInput()
    {
        // Teclas 1-9
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SetIndex(1);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            SetIndex(2);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            SetIndex(3);
        else if (Input.GetKeyDown(KeyCode.Alpha4))
            SetIndex(4);
        else if (Input.GetKeyDown(KeyCode.Alpha5))
            SetIndex(5);
        else if (Input.GetKeyDown(KeyCode.Alpha6))
            SetIndex(6);
        else if (Input.GetKeyDown(KeyCode.Alpha7))
            SetIndex(7);
        else if (Input.GetKeyDown(KeyCode.Alpha8))
            SetIndex(8);
        else if (Input.GetKeyDown(KeyCode.Alpha9))
            SetIndex(9);
        // Tecla 0
        else if (Input.GetKeyDown(KeyCode.Alpha0))
            SetIndex(0);
    }

    void SetIndex(int index)
    {
        if (index >= 0 && index < text1Strings.Length && index < text2Strings.Length)
        {
            currentIndex = index;
            UpdateTexts();
        }
    }

    void UpdateTexts()
    {
        if (Text1 != null)
            Text1.text = text1Strings[currentIndex];
        
        if (Text2 != null)
            Text2.text = text2Strings[currentIndex];
    }
}
