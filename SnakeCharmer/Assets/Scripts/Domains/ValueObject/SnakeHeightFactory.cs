namespace Domains
{
    public class SnakeHeightFactory
    {
        /// <summary>
        /// 値の最大値・最小値
        /// </summary>
        private readonly float _max_value;
        private readonly float _min_value;

        public SnakeHeightFactory(SnakeHeightRangeValue snakeHeightRangeValue)
        {
            _max_value = snakeHeightRangeValue.Max_Value;
            _min_value = snakeHeightRangeValue.Min_Value;
        }
        public SnakeHeight Create(float height) => new SnakeHeight(_max_value, _min_value, height);
    }
}
