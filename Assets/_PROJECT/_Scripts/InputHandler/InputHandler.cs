using System;
using Zenject;

public class InputHandler : IInputHandler, IInitializable, IDisposable
{
    private readonly PlayerInput _input;
    private readonly IEventBus _eventBus;

    public InputHandler(IEventBus eventBus)
    {
        _eventBus = eventBus;
        _input = new();
    }

    public PlayerInput Input => _input;

    public void Initialize()
    => _eventBus.AddListener<GameStarted>(OnGameStarted);

    public void Dispose()
    {
        _input.Disable();
        _eventBus.RemoveListener<GameStarted>(OnGameStarted);
    }

    private void OnGameStarted(GameStarted @event)
    => _input.Enable();
}

public interface IInputHandler
{
    public PlayerInput Input { get; }
}