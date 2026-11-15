using UniRx;

/// <summary>
/// ヘビのPresenter
/// </summary>
public class SnakeController
{
    private SnakePosition _model;
    public IReadOnlyReactiveProperty<SnakeHeight> SnakeHeight => _model.SnakeHeight;

    private KeyBordInputSystem _input;

    /// <summary>
    /// 直前に入力されたボリューム
    /// </summary>
    private VoiceVolume _current_volume;

    public SnakeController()
    {
        // メンバ変数の初期化
        _current_volume = new VoiceVolume(0f);

        // 購読の登録
        _model = new SnakePosition();

        _input = new KeyBordInputSystem();
        _input.OnPlayingObservable.Subscribe(GetVolume);
    }

    /// <summary>
    /// 毎フレーム処理
    /// </summary>
    public void Tick()
    {
        // 蛇の高さを変化
        _model.ChangeHeight(_current_volume);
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