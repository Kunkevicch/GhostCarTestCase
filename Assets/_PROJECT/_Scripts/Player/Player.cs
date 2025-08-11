using Ashsvp;
using UnityEngine;

public class Player : MonoBehaviour, IPlayer
{
    private SimcadeVehicleController _controller;
    private void Awake()
    {
        _controller = GetComponent<SimcadeVehicleController>();
        CarRigidBody = GetComponent<Rigidbody>();
    }
    public Rigidbody CarRigidBody { get; private set; }

    public void SetSpawnPositionAndRotation(Vector3 spawnPosition, Quaternion spawnRotation)
    {
        CarRigidBody.isKinematic = true;
        transform.position = spawnPosition;
        transform.rotation = spawnRotation;
        CarRigidBody.isKinematic = false;
    }

    public void Activate()
    => gameObject.SetActive(true);

    public void Deactivate()
    => gameObject.SetActive(false);

    public void SetInput(PlayerInput input)
    => _controller.SetInput(input);
}
