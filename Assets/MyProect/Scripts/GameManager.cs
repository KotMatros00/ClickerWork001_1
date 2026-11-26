using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject _menuScreen;
    [SerializeField] private GameObject _playScreen;
    [SerializeField] private NumberParity _numberParity;
    [SerializeField] private Timer _timer;
    [SerializeField] private Button _evenNumberButton;
    [SerializeField] private Button _oddNumberButton;
    [SerializeField] private Button _restartButton;

    private void Start()
    {
        SwitchToMenuScreen();
    }
    public void OnGameStart()
    {
        SwitchToPlayScreen();
        RestartTimerAndNumberParity();
        SwitchButtonsToPlayGameState();
    }
    public void OnGameEnd()
    {
        StopTimerAndNumberParity();
        SwitchButtonsToEndGameState();
    }
    public void OnMainMenu()
    {
        StopTimerAndNumberParity();
        SwitchToMenuScreen();
        SwitchButtonsToEndGameState();
    }
    private void SwitchToMenuScreen()
    {
        _menuScreen.SetActive(true);
        _playScreen.SetActive(false);

    }
    private void SwitchToPlayScreen()
    {
        _menuScreen.SetActive(false);
        _playScreen.SetActive(true);

    }
    public void OnGameRestart()
    {
        RestartTimerAndNumberParity();
        SwitchButtonsToPlayGameState();
    }
    private void RestartTimerAndNumberParity()
    {
        _numberParity.ResetAnswerCounters();
        _timer.Restart();
        _numberParity.Restart();
    }
    private void StopTimerAndNumberParity()
    {
        _timer.Stop();
        _numberParity.Clear();
    }
    private void SwitchButtonsToPlayGameState()
    {
        _evenNumberButton.interactable = true;
        _oddNumberButton.interactable = true;
        _restartButton.interactable = false;
    }
    private void SwitchButtonsToEndGameState()
    {
        _evenNumberButton.interactable= false;
        _oddNumberButton.interactable = false;
        _restartButton.interactable = true;
    }
}
