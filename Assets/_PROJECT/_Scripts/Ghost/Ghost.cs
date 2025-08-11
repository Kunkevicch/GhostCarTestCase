using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour, IGhost
{
    private List<GhostDataListItem> _ghostList = new();
    private bool _isPlaying;
    private int _currentPlaybackIndex;
    private float _currentTime;

    // Поля, указывающие на текущую позицию и предыдущую
    private GhostDataListItem _currentTarget;
    private GhostDataListItem _previousTarget;

    public void Play()
    {
        _currentPlaybackIndex = 1;
        _currentTime = 0f;
        _isPlaying = true;

        // Инициализация первых точек интерполяции
        _previousTarget = _ghostList[0];
        _currentTarget = _ghostList[1];
        transform.SetPositionAndRotation(_previousTarget.position, _previousTarget.rotation);
    }

    private void Update()
    {
        if (!_isPlaying || _ghostList.Count < 2) return;

        _currentTime += Time.deltaTime;
        ReplayProcess();
    }

    private void ReplayProcess()
    {
        // проверка необходимости перехода к следующей точке
        while (_currentTime >= _currentTarget.timeBeforePlayerFinished &&
               _currentPlaybackIndex < _ghostList.Count - 1)
        {
            _currentPlaybackIndex++;
            _previousTarget = _currentTarget;
            _currentTarget = _ghostList[_currentPlaybackIndex];
        }

        // Проверка достижения конца записи
        if (_currentPlaybackIndex >= _ghostList.Count - 1)
        {
            // Фиксируем последнюю позицию
            transform.SetPositionAndRotation(_currentTarget.position, _currentTarget.rotation);
            _isPlaying = false;
            return;
        }

        // Интерполируем между двумя точками значение времени, за которое призрак должен дойти из предыдущей точки к следующей
        float segmentDuration = _currentTarget.timeBeforePlayerFinished - _previousTarget.timeBeforePlayerFinished;
        float timeInSegment = _currentTime - _previousTarget.timeBeforePlayerFinished;
        float lerpFactor = Mathf.Clamp01(timeInSegment / segmentDuration);

        //перемещаем Transform персонажа
        transform.SetPositionAndRotation(
            Vector3.Lerp(_previousTarget.position, _currentTarget.position, lerpFactor),
            Quaternion.Lerp(_previousTarget.rotation, _currentTarget.rotation, lerpFactor)
        );
    }
    public void Activate() => gameObject.SetActive(true);
    public void Deactivate() => gameObject.SetActive(false);
    public void SetData(GhostData data) => _ghostList = data.GetData();
    public void SetPosition(Vector3 position) => transform.position = position;
}