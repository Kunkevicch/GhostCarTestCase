using System;
using UnityEngine;
using Zenject;

public class RecordService : IInitializable, IDisposable, ITickable
{
    private readonly IEventBus _eventBus;
    private readonly IPlayer _player;

    private bool _isNeedRecord;

    private float _currentTime = 0;
    private float _timer = 0;

    private const float RECORD_FREQUENCY = 0.15f;

    private GhostData _recordedData = new();

    public RecordService(IEventBus eventBus, IPlayer player)
    {
        _eventBus = eventBus;
        _player = player;
    }

    public void Initialize()
    {
        _eventBus.AddListener<GameStarted>(OnGameStarted);
        _eventBus.AddListener<PlayerFinishedFirstTime>(OnPlayerFinishedFirstTime);
    }

    public void Dispose()
    {
        _eventBus.RemoveListener<GameStarted>(OnGameStarted);
        _eventBus.RemoveListener<PlayerFinishedFirstTime>(OnPlayerFinishedFirstTime);
    }

    public void Tick()
    {
        if (!_isNeedRecord)
            return;
        _timer += Time.deltaTime;
        _currentTime += Time.deltaTime;
        if (_timer >= RECORD_FREQUENCY)
        {
            GhostDataListItem ghostDataItem = new(_player.CarRigidBody.transform.position, _player.CarRigidBody.transform.rotation, _currentTime);
            _recordedData.AddDataItem(ghostDataItem);
            _timer = 0;
        }

    }

    private void OnGameStarted(GameStarted @event)
    {
        _isNeedRecord = true;
    }

    private void OnPlayerFinishedFirstTime(PlayerFinishedFirstTime @event)
    {
        _isNeedRecord = false;
        GhostDataListItem ghostDataItem = new(_player.CarRigidBody.position, _player.CarRigidBody.rotation, _currentTime);
        _recordedData.AddDataItem(ghostDataItem);
        _eventBus.SendMessage(new RecordFinished(_recordedData));
        Dispose();
    }
}
