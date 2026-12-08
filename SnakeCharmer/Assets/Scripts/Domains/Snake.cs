using UniRx;
namespace Domains{
    /// <summary>
    /// ヘビのModel
    /// </summary>
    public class Snake
    {
        private SnakeHeightFactory _snakeHeightFactory;
        private ITimeProvider _timeProvider;
        /// <summary>
        /// ツボ底から測った、蛇の高さ
        /// </summary>
        private ReactiveProperty<SnakeHeight> _snakeHeight;
        public IReadOnlyReactiveProperty<SnakeHeight> SnakeHeight => _snakeHeight;

        /// <summary>
        /// 蛇の高さが変わるスピード
        /// </summary>
        private int _max_speed;

        public Snake(SnakeHeightFactory snakeHeightFactory, ITimeProvider timeProvider, float height, int max_speed)
        {
            _snakeHeightFactory = snakeHeightFactory;
            _timeProvider = timeProvider;
            _snakeHeight = new ReactiveProperty<SnakeHeight>(_snakeHeightFactory.Create(height));
            _max_speed = max_speed;

        }

        /// <summary>
        /// 蛇の高さを上げます
        /// </summary>
        public void UpHeight(VoiceVolume volume)
        {
            _snakeHeight.Value = _snakeHeight.Value.Add(_max_speed * volume.Value * _timeProvider.DeltaTime);
        }

        /// <summary>
        /// 蛇の高さを下げます
        /// </summary>
        public void DownHeight()
        {
            _snakeHeight.Value = _snakeHeight.Value.Add(-_max_speed * _timeProvider.DeltaTime);
        }
    }
}
