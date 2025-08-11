using TMPro;
using UnityEngine;
using Zenject;

/// <summary>
/// Класс для отрисовки заезда, показа кнопки.
/// </summary>
public class UIController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _raceText;

    private IEventBus _eventBus;
    private IRaceService _raceService;

    [Inject]
    public void Construct(IEventBus eventBus, IRaceService raceService)
    {
        _eventBus = eventBus;
        _raceService = raceService;
    }

    private void OnEnable()
    {
        _raceService.RaceChanged += OnRaceChanged;
    }

    private void OnDisable()
    {
        _raceService.RaceChanged -= OnRaceChanged;
    }

    private void OnRaceChanged(int raceCount)
    => _raceText.text = raceCount.ToString();

    public void StartGame()
    => _eventBus.SendMessage(new GameStarted());
}
