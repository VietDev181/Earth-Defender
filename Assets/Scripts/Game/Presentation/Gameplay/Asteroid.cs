using UnityEngine;

public class Asteroid : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotateSpeed = 60f;
    [SerializeField] private GameObject explosionEffect;

    private Transform earthTarget;
    private GameController gameController;
    private float speed;
    private int scoreValue;
    private bool isInitialized = false;

    public void Initialize(Transform earth, GameController controller, float moveSpeed, int score)
    {
        earthTarget = earth;
        gameController = controller;
        speed = moveSpeed;
        scoreValue = score;
        isInitialized = true;

        transform.LookAt(earthTarget);
    }

    private void Update()
    {
        if (!isInitialized || earthTarget == null) return;

        float distance = Vector3.Distance(transform.position, earthTarget.position);

        // càng gần → càng chậm
        float speedMultiplier = Mathf.Clamp01(distance / 10f);

        transform.position = Vector3.MoveTowards(
            transform.position,
            earthTarget.position,
            speed * speedMultiplier * Time.deltaTime
        );

        // Xoay cho đẹp
        transform.Rotate(Vector3.one * rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isInitialized) return; // 🔥 QUAN TRỌNG

        if (other.CompareTag("Earth"))
        {
            if (gameController == null)
            {
                Debug.LogError("gameController bị null!");
                return;
            }

            gameController.LoseLife();
            SpawnEffect();
            AsteroidPool.Instance.ReturnToPool("Asteroid", gameObject);
        }
    }

    public void DestroyByClick()
    {
        if (gameController != null)
        {
            gameController.AddScore(scoreValue);
        }

        SpawnEffect();
        AsteroidPool.Instance.ReturnToPool("Asteroid", gameObject);
    }

    private void SpawnEffect()
    {
        if (explosionEffect != null)
        {
            GameObject fx = Instantiate(explosionEffect, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }
    }

    private void OnDisable()
    {
        isInitialized = false;
    }
}