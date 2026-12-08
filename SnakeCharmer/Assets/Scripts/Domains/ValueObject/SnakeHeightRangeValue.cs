using UnityEngine;

[CreateAssetMenu(fileName = "SnakeHeightRangeValue", menuName = "Scriptable Objects/SnakeHeightRangeValue")]
public class SnakeHeightRangeValue : ScriptableObject
{
    [SerializeField] private float max_value;
    [SerializeField] private float min_value;

    public float Max_Value => max_value;
    public float Min_Value => min_value;
}
