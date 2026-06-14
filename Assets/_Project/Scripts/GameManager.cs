using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;

    void Start()
    {
         Debug.Log("Paint Roll - Game started");

        if (gridManager == null)
        {
            Debug.LogWarning("GridManager is not assigned yet.");
        }
    }
}
