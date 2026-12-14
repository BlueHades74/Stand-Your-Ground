using UnityEngine;

public class ExplosionLifetime : MonoBehaviour
{
    [SerializeField] private float explosionTime = 3f;
    private float time = 0f;

    private AudioSource explosion;

    private void Awake()
    {
        explosion = gameObject.GetComponent<AudioSource>();
        explosion.time = 0.5f;
        explosion.Play();
    }

    private void LateUpdate()
    {
        time += Time.deltaTime;

        if (time >= explosionTime) Destroy(gameObject);
    }
}
