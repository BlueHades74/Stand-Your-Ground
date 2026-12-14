using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.SocialPlatforms.Impl;
using System;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float health = 20f;
    [SerializeField] private int scoreFromKill = 100;

    public static event Action<int> OnEnemyKilled;

    private void LateUpdate()
    {
        if (health <= 0)
        {
            OnEnemyKilled?.Invoke(scoreFromKill);
            Destroy(gameObject);
        }
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
    }
}
