namespace Domains
{
    public class SnakeFactory
    {
        public Snake Create(SnakeInitValue initValue) => new Snake(initValue.Height, initValue.MaxSpeed);
    }
}