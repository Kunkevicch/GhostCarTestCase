using UnityEngine;

public interface IGhost
{
    void Activate();
    void Deactivate();
    void Play();
    void SetData(GhostData data);
    void SetPosition(Vector3 position);
}