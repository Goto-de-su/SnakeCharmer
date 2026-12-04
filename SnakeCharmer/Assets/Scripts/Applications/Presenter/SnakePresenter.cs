using UniRx;
using VContainer.Unity;

/// <summary>
/// ヘビのPresenter
/// </summary>
public class SnakePresenter : IStartable
{
    private Snake _model;
    private ISnakeView _view;

    public SnakePresenter(Snake model, ISnakeView view)
    {
        this._model = model;
        this._view = view;
    }

    public void Start()
    {
        _model.SnakeHeight.Select(SnakeHeight => SnakeHeight.Value).Subscribe(_view.HeightUpdate);
    }
}
