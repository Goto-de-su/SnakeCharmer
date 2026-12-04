using UnityEngine;

[CreateAssetMenu(fileName = "ViewPrefabData", menuName = "Scriptable Objects/ViewPrefabData")]
public class ViewPrefabData : ScriptableObject
{
    [SerializeField] private SnakeView _snakeViewPrefab;

    public SnakeView SnakeViewPrefab => _snakeViewPrefab;
}
