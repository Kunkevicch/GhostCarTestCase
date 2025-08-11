//Начало игры, кнопка старта нажата
public readonly struct GameStarted{}

// Игрок пересек финишную черту
public readonly struct PlayerCrossedFinish{}

//Игрок в первый раз пересек финишную черту
public readonly struct PlayerFinishedFirstTime{}

// Игрок проехал финишную черту и начался новый круг
public readonly struct NewRaceStarted{}

// Событие окончания записи движения и последующего вызова спавна призрака
public readonly struct RecordFinished
{
    public readonly GhostData RecordedData;
    public RecordFinished(GhostData recordedData)
    {
        RecordedData = recordedData;
    }
}