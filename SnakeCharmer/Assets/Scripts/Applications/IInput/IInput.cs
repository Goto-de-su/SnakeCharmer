using UniRx;

namespace Applications{
    public interface IInput
    {
        public IReadOnlyReactiveProperty<float> OnPlayingObservable { get; }

        void SetupVolumeInput();
    }
}
