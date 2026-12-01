using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class RootLifetimeScope : LifetimeScope
{
    [Header("Viewを持つPrefab")]
    [SerializeField] private SnakeView _snakeView;
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<Voice>(Lifetime.Scoped);
        builder.RegisterEntryPoint<Snake>().AsSelf(); ;

        builder.RegisterEntryPoint<SnakePresenter>();
        builder.RegisterEntryPoint<InputPresenter>();

        builder.Register<KeyBordInputSystem>(Lifetime.Scoped);

        builder.RegisterInstance(_snakeView).As<ISnakeView>();
        
    }
}
