using UniRx;

/// <summary>
/// ヘビのPresenter
/// </summary>
public class SnakeController
{
    private Snake _model;
    public IReadOnlyReactiveProperty<SnakeHeight> SnakeHeight => _model.SnakeHeight;

    private KeyBordInputSystem _input;

    /// <summary>
    /// 直前に入力されたボリューム
    /// </summary>
    private VoiceVolume _current_volume;

    public SnakeController(Snake model)
    {
        // メンバ変数の初期化
        _current_volume = new VoiceVolume(0f);

        // 購読の登録
        _model = model;

        _input = new KeyBordInputSystem();
        _input.OnPlayingObservable.Subscribe(GetVolume);
    }
    
    /// <summary>
    /// 入力の音量を取得
    /// </summary>
    /// <param name="volume"></param>
    private void GetVolume(float volume)
    {
        _current_volume = new VoiceVolume(volume);
    }
}