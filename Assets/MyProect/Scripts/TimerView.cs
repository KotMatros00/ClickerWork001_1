using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimerView : MonoBehaviour
{
    [SerializeField] private Slider _timerSlider;
    [SerializeField] private TMP_Text _timeText;

    public void Display(float startTime, float remainingTime)
    {
        // start - макс время
        // remaining - оставшеейся время
        float progress = remainingTime / startTime;
        _timerSlider.value = progress;

        if(remainingTime <= 0)
        {
            _timeText.text = "Время вышло!";
        }
        else
        {
            _timeText.text = Mathf.CeilToInt(remainingTime).ToString();
        }
    }
}
