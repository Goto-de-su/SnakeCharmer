using UnityEngine;
using VContainer;
using VContainer.Unity;
using Domains;
using Applications;
using Presentations;

namespace LifetimeScopes
{
    public class RootLifetimeScope : LifetimeScope
    {
        [Header("ViewのPrefabリスト")]
        [SerializeField] private ViewPrefabData _prefabData;
        [Header("Viewを持つPrefab")]
        [SerializeField] private SnakeView _snakeView;
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<Voice>(Lifetime.Scoped);
            builder.Register<Snake>(Lifetime.Scoped);

            builder.RegisterEntryPoint<SnakePresenter>();
            builder.RegisterEntryPoint<InputPresenter>();
            builder.RegisterEntryPoint<PlayUseCase>();

            builder.Register<KeyBordInputSystem>(Lifetime.Scoped).As<IInput>();

            builder.RegisterInstance(_prefabData);
            builder.RegisterComponentInNewPrefab(_prefabData.SnakeViewPrefab, Lifetime.Scoped).As<ISnakeView>();
        }
    }
}