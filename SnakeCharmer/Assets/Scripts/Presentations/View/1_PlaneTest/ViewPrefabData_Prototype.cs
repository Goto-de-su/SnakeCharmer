using UnityEngine;
namespace Presentations.Prototype
{
    [CreateAssetMenu(fileName = "ViewPrefabData_Prototype", menuName = "Scriptable Objects/ViewPrefabData_Prototype")]
    public class ViewPrefabData_Prototype : ScriptableObject
    {
        [SerializeField] private SnakeView_Prototype _snakeViewPrefab;

        public SnakeView_Prototype SnakeViewPrefab => _snakeViewPrefab;
    }
}
