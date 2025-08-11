using UnityEngine;
using Zenject;

/// <summary>
/// ¬ходна€ точка в сцену
/// </summary>
public class EntryPoint : MonoBehaviour
{
    [SerializeField] private Transform _spawnPosition;

    private IPlayer _player;
    private IInputHandler _inputHandler;


    [Inject]
    public void Construct(IPlayer player, IInputHandler inputHandler)
    {
        _player = player;
        _inputHandler = inputHandler;
    }

    private void Start()
    {
        _player.Deactivate();
        _player.SetSpawnPositionAndRotation(_spawnPosition.position, _spawnPosition.rotation);

        _player.SetInput(_inputHandler.Input);
        _player.Activate();
    }
}
