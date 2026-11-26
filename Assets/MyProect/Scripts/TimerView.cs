using UnityEngine;
using UnityEngine.UI;

public class TimerView : MonoBehaviour
{
    [SerializeField] private Slider _timerSlider;

    public void Display(float startTime, float remainingTime)
    {
        // start - макс время
        // remaining - оставшеейся время
        float progress = remainingTime / startTime;
        _timerSlider.value = progress;
    }
}
