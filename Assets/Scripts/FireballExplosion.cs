using UnityEngine;

public class FireballExplosion : MonoBehaviour
{
    [SerializeField] private float explosionRadius = 3f;
    [SerializeField] private float damage = 50f;
    [SerializeField] private LayerMask enemyLayer;

    private void Awake()
    {
        Explode();
    }

    private void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, enemyLayer);

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out EnemyHealth health))
            {
                health.TakeDamage(damage);
            }
        }
    }
}
