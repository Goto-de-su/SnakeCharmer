```mermaid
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
    
    SnakeController --> SnakePosition : 持っている
    SnakeHead --> SnakeController : 持っている
```