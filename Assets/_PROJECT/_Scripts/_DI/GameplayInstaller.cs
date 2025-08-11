using Zenject;
using UnityEngine;

public class GameplayInstaller : MonoInstaller
{
    [SerializeField] private Player _player;
    [SerializeField] private Ghost _ghost;

    public override void InstallBindings()
    {
        BindSystem();
        BindServices();
        BindGameplayObjects();
    }

    private void BindSystem()
    {
        Container
            .BindInterfacesAndSelfTo<EventBus>()
            .AsSingle()
            .NonLazy();

        Container
            .BindInterfacesAndSelfTo<InputHandler>()
            .AsSingle()
            .NonLazy();
    }

    private void BindServices()
    {
        Container
            .BindInterfacesAndSelfTo<GhostService>()
            .AsSingle()
            .NonLazy();

        Container
            .BindInterfacesAndSelfTo<RaceService>()
            .AsSingle()
            .NonLazy();

        Container
            .BindInterfacesAndSelfTo<RecordService>()
            .AsSingle()
            .NonLazy();
    }

    private void BindGameplayObjects()
    {
        Container
            .BindInterfacesAndSelfTo<Player>()
            .FromComponentInNewPrefab(_player)
            .AsSingle()
            .NonLazy();

        Container.BindInterfacesAndSelfTo<Ghost>()
            .FromComponentInNewPrefab(_ghost)
            .AsSingle()
            .NonLazy();
    }
}