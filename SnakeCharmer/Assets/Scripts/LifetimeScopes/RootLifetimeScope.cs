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
        [Header("ヘビの初期値データ")]
        [SerializeField] private SnakeInitValue _snakeInitValue;
        [Header("ViewのPrefabリスト")]
        [SerializeField] private ViewPrefabData _prefabData;
        [Header("Viewを持つPrefab")]
        [SerializeField] private SnakeView _snakeView;
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<Voice>(Lifetime.Scoped);
            builder.RegisterInstance(_snakeInitValue);
            builder.Register<SnakeFactory>(Lifetime.Scoped);
            builder.Register<Snake>(container =>
            {
                SnakeFactory factory = container.Resolve<SnakeFactory>();
                SnakeInitValue initValue = container.Resolve<SnakeInitValue>();
                return factory.Create(initValue);
            }, Lifetime.Scoped);

            builder.RegisterEntryPoint<SnakePresenter>();
            builder.RegisterEntryPoint<InputPresenter>();
            builder.RegisterEntryPoint<PlayUseCase>();

            builder.Register<KeyBordInputSystem>(Lifetime.Scoped).As<IInput>();

            builder.RegisterInstance(_prefabData);
            builder.RegisterComponentInNewPrefab(_prefabData.SnakeViewPrefab, Lifetime.Scoped).As<ISnakeView>();
        }
    }
}