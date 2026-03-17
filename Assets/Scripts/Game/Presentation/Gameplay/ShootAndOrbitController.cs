using UnityEngine;

public class ShootAndOrbitController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform earthTarget;
    [SerializeField] private AudioService audioService;

    [Header("Orbit Settings")]
    [SerializeField] private float orbitDistance = 12f;
    [SerializeField] private float rotationSpeed = 0.25f;
    [SerializeField] private float minVertical = -75f;
    [SerializeField] private float maxVertical = 75f;

    [Header("Input Settings")]
    [SerializeField] private float dragThreshold = 8f;

    private float orbitX;
    private float orbitY;
    private Vector3 lastMousePos;
    private Vector3 mouseDownPos;

    private void Start()
    {
        UpdateCameraTransform();
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mouseDownPos = Input.mousePosition;
            lastMousePos = Input.mousePosition;
        }

        // Drag → xoay camera
        if (Input.GetMouseButton(0))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;

            if (delta.magnitude > 0.05f)
            {
                orbitX -= delta.x * rotationSpeed;
                orbitY += delta.y * rotationSpeed;
                orbitY = Mathf.Clamp(orbitY, minVertical, maxVertical);

                lastMousePos = Input.mousePosition;
                UpdateCameraTransform();
            }
        }

        // Click → phá asteroid
        if (Input.GetMouseButtonUp(0))
        {
            float drag = Vector3.Distance(Input.mousePosition, mouseDownPos);

            if (drag < dragThreshold)
            {
                HandleClickDestroy();
            }
        }
    }

    private void HandleClickDestroy()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Asteroid asteroid = hit.collider.GetComponent<Asteroid>();

            if (asteroid != null)
            {
                asteroid.DestroyByClick();
                audioService?.PlayClick();
            }
        }
    }

    private void UpdateCameraTransform()
    {
        Quaternion rot = Quaternion.Euler(orbitY, orbitX, 0f);

        transform.position = earthTarget.position + rot * new Vector3(0f, 0f, -orbitDistance);
        transform.LookAt(earthTarget);
    }
}