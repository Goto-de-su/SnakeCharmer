using System;
namespace Domains
{
    /// <summary>
    /// 蛇の高さを定義する値オブジェクト
    /// </summary>
    public readonly struct SnakeHeight
    {
        private readonly float _value;
        public float Value => _value;

        /// <summary>
        /// 値の最大値・最小値
        /// </summary>
        private readonly float _max_value;
        private readonly float _min_value;

        public SnakeHeight(float max_value, float min_value, float value)
        {
            // 初期値の代入
            _max_value = max_value;
            _min_value = min_value;

            // バリデーション
            this._value = Math.Clamp(value, _min_value, _max_value);
        }

        /// <summary>
        /// 計算用関数
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SnakeHeight Add(float value)
        {
            return new SnakeHeight(_max_value, _min_value, this._value + value);
        }
    }

}