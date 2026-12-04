using System;
using UniRx;
using VContainer.Unity;
using Domains;

namespace Applications
{
    /// <summary>
    /// ヘビのPresenter
    /// </summary>
    public class SnakePresenter : IStartable, IDisposable
    {
        private Snake _model;
        private ISnakeView _view;

        private readonly CompositeDisposable _disposable = new();

        public SnakePresenter(Snake model, ISnakeView view)
        {
            this._model = model;
            this._view = view;
        }

        public void Start()
        {
            _model.SnakeHeight.Select(snakeHeight => snakeHeight.Value)
                .Subscribe(_view.HeightUpdate)
                .AddTo(_disposable);
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}