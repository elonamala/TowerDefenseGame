using UnityEngine;

public class TowerDefenseCamera : MonoBehaviour
{
    [SerializeField] private Transform levelRoot;
    [SerializeField] private float height = 90f;
    [SerializeField] private float backDistance = 55f;
    [SerializeField] private float moveSpeed = 40f;
    [SerializeField] private float zoomSpeed = 8f;
    [SerializeField] private float minZoom = 25f;
    [SerializeField] private float maxZoom = 120f;

    private Camera cam;
    private Vector3 cameraCenter;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
    }

    private void Start()
    {
        FindMapCenter();
        PositionCamera();
    }

    private void Update()
    {
        MoveCamera();
        ZoomCamera();
        PositionCamera();
    }

    private void FindMapCenter()
    {
        Renderer[] renderers;

        if (levelRoot != null)
        {
            renderers = levelRoot.GetComponentsInChildren<Renderer>();
        }
        else
        {
            renderers = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
        }

        if (renderers.Length == 0)
        {
            cameraCenter = Vector3.zero;
            cam.orthographicSize = 60f;
            return;
        }

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
        }

        cameraCenter = bounds.center;

        float mapSize = Mathf.Max(bounds.size.x, bounds.size.z);
        cam.orthographicSize = Mathf.Clamp(mapSize * 0.45f, minZoom, maxZoom);
    }

    private void MoveCamera()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = new Vector3(x, 0f, z).normalized;
        cameraCenter += move * moveSpeed * Time.deltaTime;
    }

    private void ZoomCamera()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0f)
        {
            cam.orthographicSize -= scroll * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        }
    }

    private void PositionCamera()
    {
        transform.position = cameraCenter + new Vector3(0f, height, -backDistance);
        transform.LookAt(cameraCenter);
    }
}