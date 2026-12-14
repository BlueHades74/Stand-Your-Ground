using UnityEngine;
using UnityEngine.PlayerLoop;

public class DestroyAfterLifetime : MonoBehaviour
{
    private float timer = 0f;
    [SerializeField] private float lifetime = 5;
    [SerializeField] private GameObject explosion;

    private void Update()
    {
        if (timer <= lifetime)
        {
            timer += Time.deltaTime;
            return;
        }
        else
        {
            Instantiate(explosion, transform.position, transform.rotation);
            Destroy(gameObject);
        }


    }
}
