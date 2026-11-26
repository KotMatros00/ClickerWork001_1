using UnityEngine;

public class NumberParity : MonoBehaviour
{
    [SerializeField] private NumberParityView _view;
    [SerializeField] private AnswerTracker _correctTracker;
    [SerializeField] private AnswerTracker _inccorrectTracker;
    [SerializeField] private int _lowerBound = 1;
    [SerializeField] private int _upperBound = 100;

    private int _number;

    public void Restart()
    {
        _number = Random.Range(_lowerBound, _upperBound);
        _view.Display(_number);
    }
    public void Clear()
    {
        _view.Clear();
    }
    public void OnEvenButtonClick()
    {
        if(_number % 2  == 0)
        {
            _view.Display(_number);
        }    
    }

    public void OnOddButtonClick()
    {
        if( _number % 2 == 1)
        {
            _view.Display(_number);
        }
    }
}
