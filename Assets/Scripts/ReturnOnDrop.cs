using UnityEngine;

public class ReturnOnDrop : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    public void ReturnToSpawn()
    {
        transform.position = spawnPoint.position;
    }
}
