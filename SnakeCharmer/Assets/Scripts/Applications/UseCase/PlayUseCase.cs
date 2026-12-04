using VContainer.Unity;
using Domains;

namespace Applications
{
    /// <summary>
    /// 息を吹いてヘビを動かすUseCaseクラス
    /// </summary>
    public class PlayUseCase : IPostFixedTickable
    {
        private Snake _model;

        /// <summary>
        /// 現在の声の大きさ
        /// </summary>
        private Voice _voice;

        public PlayUseCase(Snake model, Voice voice)
        {
            this._model = model;
            this._voice = voice;
        }

        /// <summary>
        /// UniRxで呼ばれるUpdate処理
        /// </summary>
        public void PostFixedTick()
        {
            ChangeHeight(_voice.Value);
        }

        /// <summary>
        /// 声の大きさによって蛇の高さを変えます
        /// </summary>
        /// <param name="volume"></param>
        public void ChangeHeight(VoiceVolume volume)
        {
            // 声が出ていれば上がり、出ていなければ下がる
            if (volume.Value != volume._min_volume)
            {
                _model.UpHeight(volume);
            }
            else
            {
                _model.DownHeight();
            }
        }
    }

}