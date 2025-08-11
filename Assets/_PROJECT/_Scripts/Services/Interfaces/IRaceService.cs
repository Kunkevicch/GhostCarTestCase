using System;

public interface IRaceService
{
    public event Action<int> RaceChanged;
}
