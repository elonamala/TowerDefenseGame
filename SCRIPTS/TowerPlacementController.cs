using UnityEngine;

public class TowerPlacementController : MonoBehaviour
{
    [Header("Tower Menu Slots")]
    [Tooltip("Size = 3. Slot 0 = Tower 1, Slot 1 = Tower 2, Slot 2 = Tower 3")]
    [SerializeField] private GameObject[] towerPrefabs;

    [Header("Setup References")]
    [SerializeField] private Camera playerCamera;

    [SerializeField] private GameObject towerMenu;

    private TowerPlacementArea hoveredArea;
    private TowerPlacementArea selectedArea; 
    private int selectedTowerIndex = 0;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

       
        if (towerMenu != null)
            towerMenu.SetActive(false);
    }

    private void Update()
    {
        FindAreaUnderMouse();

        if (hoveredArea != null)
        {
            hoveredArea.SetHovered();
        }

        
        if (Input.GetMouseButtonDown(0) && hoveredArea != null)
        {
            if (!hoveredArea.HasTower)
            {
                selectedArea = hoveredArea;

                if (towerMenu != null)
                {
                    towerMenu.SetActive(true); 
                }
            }
        }
    }

    
    public void SetSelectedTower(int index)
    {
        if (index >= 0 && index < towerPrefabs.Length)
        {
            selectedTowerIndex = index;

            
            if (selectedArea != null && !selectedArea.HasTower)
            {
                BuildTheTower();

                if (towerMenu != null)
                {
                    towerMenu.SetActive(false); 

                    
                    if (UnityEngine.EventSystems.EventSystem.current != null)
                    {
                        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
                    }
                }
            }
        }
    }

    private void FindAreaUnderMouse()
    {
        hoveredArea = null;
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f))
        {
            hoveredArea = hit.collider.GetComponent<TowerPlacementArea>();
        }
    }

    private void BuildTheTower()
    {
        if (towerPrefabs == null || towerPrefabs.Length <= selectedTowerIndex || towerPrefabs[selectedTowerIndex] == null)
        {
            Debug.LogWarning($"Cannot place tower! No prefab assigned in slot {selectedTowerIndex}.");
            return;
        }

        GameObject tower = Instantiate(
            towerPrefabs[selectedTowerIndex],
            selectedArea.GetTowerPosition(),
            Quaternion.identity
        );

        TowerController towerController = tower.GetComponent<TowerController>();
        if (towerController != null)
        {
            towerController.PlaceTower();
        }

        selectedArea.MarkOccupied();
        selectedArea = null; // Clear it out so it's ready for your next click!
    }
}