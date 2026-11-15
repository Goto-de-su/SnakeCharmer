using UniRx;
using UnityEngine;

/// <summary>
/// ヘビのView
/// </summary>
public class SnakeHead : MonoBehaviour
{
    private SnakeController _presenter;

    /// <summary>
    /// アタッチされているオブジェクトの初期位置
    /// </summary>
    private Vector3 _initPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        _initPosition = transform.position;

        _presenter = new SnakeController();
        _presenter.SnakeHeight.Subscribe(HeightUpdate);      
    }

    public void Update()
    {
        _presenter.Tick();
    }

    /// <summary>
    /// 蛇の高さの描画を更新
    /// </summary>
    /// <param name="height"></param>
    private void HeightUpdate(SnakeHeight height)
    {
        Vector3　currentPosition = _initPosition;
        currentPosition.y += height.Value;
        transform.position = currentPosition;
    }
}
