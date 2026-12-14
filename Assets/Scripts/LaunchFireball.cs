using UnityEngine;

public class LaunchFireball : MonoBehaviour
{
    [SerializeField] private GameObject Fireball;
    [SerializeField] private Transform FirePoint;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float fireSpeed = 1.5f;

    private GameObject ball;
    private Rigidbody ballRb;
    private float time = 0f;

    private void Update()
    {
        time += Time.deltaTime;
    }

    public void Fire()
    {
        if (time < fireSpeed) return;

        ball = Instantiate(Fireball, FirePoint.position, FirePoint.rotation);

        ballRb = ball.GetComponent<Rigidbody>();

        ballRb.linearVelocity = transform.forward * moveSpeed;

        time = 0f;
    }
}
