using UnityEngine;

public interface IPlayer
{
    public Rigidbody CarRigidBody { get; }
    public void SetSpawnPositionAndRotation(Vector3 spawnPosition, Quaternion spawnRotation);
    public void Activate();
    public void Deactivate();
    public void SetInput(PlayerInput input);
}
