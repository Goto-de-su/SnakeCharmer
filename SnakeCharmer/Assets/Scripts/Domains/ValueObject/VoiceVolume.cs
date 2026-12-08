using System;
namespace Domains
{
    /// <summary>
    /// 声の大きさを定義する値オブジェクト
    /// </summary>
    public readonly struct VoiceVolume
    {
        private readonly float _value;
        public float Value => _value;

        /// <summary>
        /// 値の最大値・最小値
        /// </summary>
        public readonly float _max_volume;
        public readonly float _min_volume;

        public VoiceVolume(float value)
        {
            // 初期値
            _max_volume = 1f;
            _min_volume = 0f;
            

            // バリデーション
            this._value = Math.Clamp(value, _min_volume, _max_volume);
        }
    }
}
