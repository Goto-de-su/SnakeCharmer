using System;
using UniRx;
using VContainer.Unity;
using Domains;

namespace Applications
{
    /// <summary>
    /// 入力と入力を保持するクラスを繋ぐPresenter
    /// </summary>
    public class InputPresenter : IStartable, IDisposable
    {
        private IInput _input;
        private Voice _model;

        private readonly CompositeDisposable _disposable = new();

        public InputPresenter(IInput input, Voice model)
        {
            this._input = input;
            this._model = model;
        }

        public void Start()
        {
            _input.OnPlayingObservable.Subscribe(value =>
            {
                _model.Value = new VoiceVolume(value);
            }).AddTo(_disposable);
        }

        public void Dispose()
        {
            _disposable.Dispose();
        }
    }
}
