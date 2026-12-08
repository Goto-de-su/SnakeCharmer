using UnityEngine;
using Domains;

namespace Tests
{
    /// <summary>
    /// 試験用の時間クラス
    /// </summary>
    public class FakeTimeProvider : ITimeProvider
    {
        public float DeltaTime { get; set; }
    }
}
