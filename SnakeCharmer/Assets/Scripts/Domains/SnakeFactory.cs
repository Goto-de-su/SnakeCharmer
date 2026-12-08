namespace Domains
{
    public class SnakeFactory
    {
        public Snake Create(SnakeHeightFactory snakeHeightFactory, ITimeProvider timeprovider, SnakeInitValue initValue) 
            => new Snake(snakeHeightFactory, timeprovider, initValue.Height, initValue.MaxSpeed);
    }
}