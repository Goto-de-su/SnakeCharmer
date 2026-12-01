using UniRx;
using UnityEngine;

/// <summary>
/// ヘビのView
/// </summary>
public class SnakeHead : MonoBehaviour, ISnakeView
{
    /// <summary>
    /// アタッチされているオブジェクトの初期位置
    /// </summary>
    private Vector3 _initPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        _initPosition = transform.position;   
    }

    /// <summary>
    /// 蛇の高さの描画を更新
    /// </summary>
    /// <param name="height"></param>
    public void HeightUpdate(SnakeHeight height)
    {
        Vector3　currentPosition = _initPosition;
        currentPosition.y += height.Value;
        transform.position = currentPosition;
    }
}
