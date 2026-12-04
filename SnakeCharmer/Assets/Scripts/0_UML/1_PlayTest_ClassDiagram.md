```mermaid
まだ何も変えてない
classDiagram
    class SnakePosition{
        - _snakeHeight : ReactiveProperty~SnakeHeight~
        + SnakeHeight : IReadOnlyReactiveProperty~SnakeHeight~ 
        - _max_speed : int
        + ChangeHeight(VoiceVolume volume) : void
        - UpHeight(VoiceVolume volume) : void
        - DownHeight() : void
    }
    class SnakeController{
        + SnakeHeight :IReadOnlyReactiveProperty~SnakeHeight~
        - _current_volume : VoiceVolume
        + Tick() : void
        - GetVolume(float volume) : void
    }
    class SnakeHead{
        - _initPosition : Vector3
        + Start() : void
        + Update() : void
        - HeightUpdate(SnakeHeight height) : void
    }
    
    SnakePosition --> SnakeController : 保持
    SnakeController --> SnakeHead : 保持
```