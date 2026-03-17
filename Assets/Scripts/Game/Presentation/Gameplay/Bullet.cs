using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifetime = 4f;

    private Vector3 direction;

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;
        transform.forward = direction;
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Asteroid tag cũng handle bullet tag — destroy bullet nếu hit anything khác Asteroid
        if (!other.CompareTag("Asteroid"))
            Destroy(gameObject);
    }
}
