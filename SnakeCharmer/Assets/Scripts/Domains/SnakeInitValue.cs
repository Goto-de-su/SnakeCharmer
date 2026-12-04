using UnityEngine;

namespace Domains
{
    [CreateAssetMenu(fileName = "SnakeInitValue", menuName = "Scriptable Objects/SnakeInitValue")]
    public class SnakeInitValue : ScriptableObject
    {
        [SerializeField] private float height;
        [SerializeField] private int max_speed;

        public float Height => height;
        public int MaxSpeed => max_speed;
    }
}
