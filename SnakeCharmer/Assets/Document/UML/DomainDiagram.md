```mermaid
classDiagram
    direction LR
    class Game{
        CurrentStatus : GameStatus
        Time : Time
        Score : int
    }
    class Snake{
        Height : float
        MaxSpeed : float
    }

    Game "1" *-- "1" Snake

    note for Game "GameStatusは<br/>「ゲーム準備中」<br/>「ゲーム進行中」<br/>「ゲーム終了」の3つ"
    note for Snake "スピードは上昇・下降を<br/>含めた速さ"
```