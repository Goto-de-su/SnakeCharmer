using UniRx;
using UnityEngine;

/// <summary>
/// ヘビのModel
/// </summary>
public class SnakePosition
{
    /// <summary>
    /// ツボ底から測った、蛇の高さ
    /// </summary>
    private ReactiveProperty<SnakeHeight> _snakeHeight;
    public IReadOnlyReactiveProperty<SnakeHeight> SnakeHeight => _snakeHeight;

    /// <summary>
    /// 蛇の高さが変わるスピード
    /// </summary>
    private int _max_speed;
    
    public SnakePosition()
    {
        _snakeHeight = new ReactiveProperty<SnakeHeight>(new SnakeHeight(0f));
        _max_speed = 5;
    }

    /// <summary>
    /// 声の大きさによって蛇の高さを変えます
    /// </summary>
    /// <param name="volume"></param>
    public void ChangeHeight(VoiceVolume volume)
    {
        // 声が出ていれば上がり、出ていなければ下がる
        if(volume.Value != volume._min_volume)
        {
            this.UpHeight(volume);
        }
        else
        {
            this.DownHeight();
        }
    }

    /// <summary>
    /// 蛇の高さを上げます
    /// </summary>
    private void UpHeight(VoiceVolume volume)
    {
        _snakeHeight.Value = _snakeHeight.Value.Add(_max_speed * volume.Value * Time.deltaTime);
    }

    /// <summary>
    /// 蛇の高さを下げます
    /// </summary>
    private void DownHeight()
    {
        _snakeHeight.Value = _snakeHeight.Value.Add(- _max_speed * Time.deltaTime);
    }
}
