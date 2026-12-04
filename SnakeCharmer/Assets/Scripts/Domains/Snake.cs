using UniRx;
using UnityEngine;
namespace Domains{
    /// <summary>
    /// ヘビのModel
    /// </summary>
    public class Snake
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

        public Snake(float height, int max_speed)
        {
            _snakeHeight = new ReactiveProperty<SnakeHeight>(new SnakeHeight(height));
            _max_speed = max_speed;

        }

        /// <summary>
        /// 蛇の高さを上げます
        /// </summary>
        public void UpHeight(VoiceVolume volume)
        {
            _snakeHeight.Value = _snakeHeight.Value.Add(_max_speed * volume.Value * Time.deltaTime);
        }

        /// <summary>
        /// 蛇の高さを下げます
        /// </summary>
        public void DownHeight()
        {
            _snakeHeight.Value = _snakeHeight.Value.Add(-_max_speed * Time.deltaTime);
        }
    }
}
