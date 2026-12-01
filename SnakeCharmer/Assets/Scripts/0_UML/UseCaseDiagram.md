```mermaid
graph TB
    subgraph "SnakeChermer"
        User((ユーザー))
        CreateGame[ゲームを始める]
        BlowOnSnake[ふーっと息を吹きかける]
        Default[何もしていない]
    end
    User --> CreateGame
    User --> BlowOnSnake
    User --> Default
```