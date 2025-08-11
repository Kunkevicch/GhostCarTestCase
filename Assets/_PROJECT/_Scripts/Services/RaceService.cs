using System;
using Zenject;

/// <summary>
/// Сервис обработки событий заезда
/// </summary>
public class RaceService : IRaceService, IInitializable, IDisposable
{
    private readonly IEventBus _eventBus;

    public RaceService(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    private int _currentRaceCount;

    public event Action<int> RaceChanged;

    public void Initialize()
    => _eventBus.AddListener<PlayerCrossedFinish>(OnPlayerCrossedFinish);

    public void Dispose()
    => _eventBus.RemoveListener<PlayerCrossedFinish>(OnPlayerCrossedFinish);

    private void OnPlayerCrossedFinish(PlayerCrossedFinish @event)
    {
        if (_currentRaceCount == 0)
        {
            _eventBus.SendMessage(new PlayerFinishedFirstTime());
        }
        else
        {
            _eventBus.SendMessage(new NewRaceStarted());
        }
        _currentRaceCount++;
        RaceChanged?.Invoke(_currentRaceCount);

    }
}
