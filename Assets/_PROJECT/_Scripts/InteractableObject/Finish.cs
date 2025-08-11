using UnityEngine;
using Zenject;


// Объект финиш. у которого есть триггер, при контактировании с которым
// система будет оповещена о том, что игрок завершил один круг
public class Finish : MonoBehaviour
{
    private bool _isActive;

    private IEventBus _eventBus;

    [Inject]
    public void Construct(IEventBus eventBus)
    {
        _eventBus = eventBus;
    }

    private void OnEnable()
    {
        _eventBus.AddListener<GameStarted>(OnGameStarted);
    }

    private void OnDisable()
    {
        _eventBus.RemoveListener<GameStarted>(OnGameStarted);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActive)
            return;

        if (other.TryGetComponent(out IPlayer player))
        {
            _eventBus.SendMessage(new PlayerCrossedFinish());
        }
    }

    private void OnGameStarted(GameStarted @event) 
    => _isActive = true;
}
