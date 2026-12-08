using UnityEngine;
using Domains;

namespace Applications
{
    public class UnityTimeProvider : ITimeProvider
    {
        public float DeltaTime => Time.deltaTime;
    }
}
