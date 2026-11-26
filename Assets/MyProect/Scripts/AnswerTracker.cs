using UnityEngine;

public class AnswerTracker : MonoBehaviour
{
     [SerializeField] private AnswerTrackerView _view;

    private int _counter = 0;

    public void Reset()
    {
        _view.Display(_counter = 0);

    }
    public void Track()
    {
        _view.Display(_counter++);
    }
}
