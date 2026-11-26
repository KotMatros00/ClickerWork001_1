using UnityEngine;
using TMPro;

public class NumberParityView : MonoBehaviour
{
    [SerializeField] private TMP_Text _outputView;

    public void Clear()
    {
        _outputView.text = string.Empty;
    }
    public void Display(int number)
    {
      
        _outputView.text = number.ToString();
    }
}
