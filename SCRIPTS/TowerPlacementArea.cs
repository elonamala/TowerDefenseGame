using UnityEngine;

public class TowerPlacementArea : MonoBehaviour
{
    [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0.25f);
    [SerializeField] private Color hoverColor = Color.green;
    [SerializeField] private Color occupiedColor = Color.red;
    [SerializeField] private float colorSpeed = 8f;
    [SerializeField] private float towerYOffset = 2f;

    private Renderer areaRenderer;
    private bool hasTower;
    private bool isHovered;

    public bool HasTower => hasTower;

    private void Awake()
    {
        areaRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        if (areaRenderer != null)
        {
            Color targetColor = normalColor;

            if (hasTower)
                targetColor = occupiedColor;
            else if (isHovered)
                targetColor = hoverColor;

            areaRenderer.material.color = Color.Lerp(
                areaRenderer.material.color,
                targetColor,
                Time.deltaTime * colorSpeed
            );
        }

        isHovered = false;
    }

    public void SetHovered()
    {
        if (!hasTower)
            isHovered = true;
    }

    public Vector3 GetTowerPosition()
    {
        Bounds bounds = areaRenderer.bounds;
        return bounds.center + Vector3.up * (bounds.extents.y + towerYOffset);
    }

    public void MarkOccupied()
    {
        hasTower = true;
    }
}