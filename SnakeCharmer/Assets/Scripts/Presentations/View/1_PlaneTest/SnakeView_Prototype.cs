using UnityEngine;
using Applications;
namespace Presentations.Prototype
{
    /// <summary>
    /// ヘビのView
    /// </summary>
    public class SnakeView_Prototype : MonoBehaviour, ISnakeView
    {
        /// <summary>
        /// アタッチされているオブジェクトの初期位置
        /// </summary>
        private Vector3 _initPosition;

        // 初期処理
        public void Awake()
        {
            _initPosition = transform.position;
        }

        /// <summary>
        /// 蛇の高さの描画を更新
        /// </summary>
        /// <param name="height"></param>
        public void HeightUpdate(float height)
        {
            Vector3 currentPosition = _initPosition;
            currentPosition.y += height;
            transform.position = currentPosition;
        }
    }
}
