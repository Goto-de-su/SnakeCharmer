using System;
using UniRx;
using UnityEngine.InputSystem;
using Applications;

namespace Presentations
{
    /// <summary>
    /// キーボード入力
    /// </summary>
    public class KeyBordInputSystem : IInput, IDisposable
    {
        /// <summary>
        /// 声の大きさ
        /// </summary>
        private InputAction _volume_Action;

        /// <summary>
        /// ボタンに対応する声の値
        /// </summary>
        private string _middle_volume = "0.5";
        private string _low_volume = "0.3";
        private string _hight_volume = "0.8";
        /// <summary>
        /// 対応するボタン
        /// </summary>
        private string _middle_key = "s";
        private string _low_key = "a";
        private string _hight_key = "d";

        /// <summary>
        /// ボタンを声の値として発火させる
        /// </summary>
        private readonly ReactiveProperty<float> _onPlayingSubject = new ReactiveProperty<float>(0f);
        public IReadOnlyReactiveProperty<float> OnPlayingObservable => _onPlayingSubject;

        public KeyBordInputSystem()
        {
            this.SetupVolumeInput();
        }

        public void SetupVolumeInput()
        {
            _volume_Action = new InputAction("volume", type: InputActionType.Value);
            _volume_Action.AddBinding("<Keyboard>/" + _middle_key, processors: "scale(factor = " + _middle_volume + ")");
            _volume_Action.AddBinding("<Keyboard>/" + _low_key, processors: "scale(factor = " + _low_volume + ")");
            _volume_Action.AddBinding("<Keyboard>/" + _hight_key, processors: "scale(factor = " + _hight_volume + ")");

            // 値が変わったときの処理
            _volume_Action.performed += value => _onPlayingSubject.Value = value.ReadValue<float>();
            _volume_Action.canceled += _ => _onPlayingSubject.Value = 0f;

            _volume_Action.Enable();
        }

        public void Dispose()
        {
            _volume_Action.Disable();
            _volume_Action.Dispose();

            _onPlayingSubject.Dispose();
        }
    }
}
