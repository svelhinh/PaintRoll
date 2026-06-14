using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private Transform gridRoot;

    private void Awake()
    {
        if (gridRoot == null)
        {
            Debug.LogWarning("GridRoot is not assigned yet.");
        }
    }
}