using Unity.Cinemachine;
using UnityEngine;
using Zenject;

/// <summary>
/// Компонент, который указывает камере на объект, за которым надо следить
/// </summary>
public class PlayerCameraFollower : MonoBehaviour
{
    private CinemachineCamera _camera;
    private Transform _playerTransform;

    [Inject]
    public void Construct(IPlayer player)
    {
        _playerTransform = player.CarRigidBody.transform;
    }

    private void Awake()
    {
        _camera = GetComponent<CinemachineCamera>();
    }

    private void Start()
    {
        _camera.Follow = _playerTransform;
        _camera.LookAt = _playerTransform;
    }
}
