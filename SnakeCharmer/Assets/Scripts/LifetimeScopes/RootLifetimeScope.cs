using UnityEngine;
using VContainer;
using VContainer.Unity;
using Domains;
using Applications;
using Presentations;
using UnityEngine.Networking;

namespace LifetimeScopes
{
    public class RootLifetimeScope : LifetimeScope
    {
        [Header("ヘビの初期値データ")]
        [SerializeField] private SnakeInitValue _snakeInitValue;
        [SerializeField] private SnakeHeightRangeValue _snakeHeightRangeValue;
        [Header("ViewのPrefabリスト")]
        [SerializeField] private ViewPrefabData _prefabData;
        [Header("Viewを持つPrefab")]
        [SerializeField] private SnakeView _snakeView;
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<Voice>(Lifetime.Scoped);
            builder.RegisterInstance(_snakeInitValue);
            builder.RegisterInstance(_snakeHeightRangeValue);
            builder.Register<SnakeFactory>(Lifetime.Scoped);
            builder.Register<SnakeHeightFactory>(Lifetime.Scoped);
            builder.Register<Snake>(container =>
            {
                SnakeFactory snakeFactory = container.Resolve<SnakeFactory>();
                SnakeInitValue initValue = container.Resolve<SnakeInitValue>();
                SnakeHeightFactory snakeHeightFactory = container.Resolve<SnakeHeightFactory>();
                ITimeProvider timeProvider = container.Resolve<ITimeProvider>();
                return snakeFactory.Create(snakeHeightFactory, timeProvider, initValue);
            }, Lifetime.Scoped);

            builder.RegisterEntryPoint<SnakePresenter>();
            builder.RegisterEntryPoint<InputPresenter>();
            builder.RegisterEntryPoint<PlayUseCase>();

            builder.Register<KeyBordInputSystem>(Lifetime.Scoped).As<IInput>();
            builder.Register<UnityTimeProvider>(Lifetime.Scoped).As<ITimeProvider>();

            builder.RegisterInstance(_prefabData);
            builder.RegisterComponentInNewPrefab(_prefabData.SnakeViewPrefab, Lifetime.Scoped).As<ISnakeView>();
        }
    }
}