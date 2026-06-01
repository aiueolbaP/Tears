using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    [Header("Prefabs de Inventario")]
    [SerializeField] private GameObject neutralInventoryPrefab;
    [SerializeField] private GameObject humanInventoryPrefab;
    [SerializeField] private GameObject demonInventoryPrefab;

    [Header("Configuración Canvas")]
    [SerializeField] private Transform canvasTransform; 

    private GameObject currentInventoryInstance = null;
    private bool isOpen = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            isOpen = !isOpen;

            if (isOpen)
            {
                OpenInventory();
            }
            else
            {
                CloseInventory();
            }
        }
    }

    private void OpenInventory()
    {
        GameObject prefabToSpawn = neutralInventoryPrefab;
        string currentPath = GameManager.Instance.GetPlayerPath(); 

        if (currentPath == "Human")
        {
            prefabToSpawn = humanInventoryPrefab;
        }
        else if (currentPath == "Demon")
        {
            prefabToSpawn = demonInventoryPrefab;
        }

        
        if (prefabToSpawn != null && canvasTransform != null)
        {
            currentInventoryInstance = Instantiate(prefabToSpawn, canvasTransform);
            currentInventoryInstance.SetActive(true);

            
            Time.timeScale = 0f; 
        }
    }

    private void CloseInventory()
    {
        
        if (currentInventoryInstance != null)
        {
            Destroy(currentInventoryInstance);
        }

      
        Time.timeScale = 1f; 
    }
}