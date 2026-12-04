using UniRx;
using UnityEngine;

public interface IInput
{
    public IReadOnlyReactiveProperty<float> OnPlayingObservable { get; }

    void SetupVolumeInput();
}
