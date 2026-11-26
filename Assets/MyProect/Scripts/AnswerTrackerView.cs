using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AnswerTrackerView : MonoBehaviour
{
    [SerializeField] private TMP_Text _outputText;

    public void Display(int counter)
    {
        _outputText.text = counter.ToString();
    }

}
