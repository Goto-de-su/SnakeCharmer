using UniRx;
using VContainer.Unity;
/// <summary>
/// 入力と入力を保持するクラスを繋ぐPresenter
/// </summary>
public class InputPresenter : IStartable
{
    private KeyBordInputSystem _input;
    private Voice _model;

    public InputPresenter(KeyBordInputSystem input, Voice model)
    {
        this._input = input;
        this._model = model;
    }

    public void Start()
    {
        _input.OnPlayingObservable.Subscribe(value =>
        {
            _model.Value = new VoiceVolume(value);
        });
    }
}
