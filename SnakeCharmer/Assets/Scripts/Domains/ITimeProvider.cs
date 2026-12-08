namespace Domains
{
    /// <summary>
    /// DomainクラスをUnityEngineに依存させないため
    /// </summary>
    public interface ITimeProvider
    {
        public float DeltaTime { get; }
    }
}
