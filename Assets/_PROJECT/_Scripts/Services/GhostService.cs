using System;
using Zenject;

/// <summary>
/// Обработка событий и бизнес-логики, связанной с призраком
/// </summary>
public class GhostService : IInitializable, IDisposable
{
    private readonly IEventBus _eventBus;
    private readonly IGhost _ghost;

    private GhostData _recordedData;
    public GhostService(IEventBus eventBus, Ghost ghost)
    {
        _eventBus = eventBus;
        _ghost = ghost;
    }

    public void Initialize()
    {
        _eventBus.AddListener<RecordFinished>(OnRecordFinished);
        _eventBus.AddListener<NewRaceStarted>(OnNewRaceStarted);
    }

    public void Dispose()
    {
        _eventBus.RemoveListener<RecordFinished>(OnRecordFinished);
        _eventBus.RemoveListener<NewRaceStarted>(OnNewRaceStarted);
    }

    private void OnRecordFinished(RecordFinished @event)
    {
        _eventBus.RemoveListener<RecordFinished>(OnRecordFinished);
        _recordedData = @event.RecordedData;
        SetData(_recordedData);
        ActivateGhost();
    }

    private void SetData(GhostData recordedData)
    => _ghost.SetData(recordedData);

    private void OnNewRaceStarted(NewRaceStarted @event)
    => ActivateGhost();

    private void ActivateGhost()
    {
        _ghost.Deactivate();
        _ghost.SetPosition(_recordedData.GetData()[0].position);
        _ghost.Activate();
        _ghost.Play();
    }
}
