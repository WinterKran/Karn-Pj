using UnityEngine;

public class Chest : MonoBehaviour
{
    private bool isOpened = false;
    public GameObject doorKeyPrefab; // Prefab ของกุญแจประตู

    public Transform spawnPoint; // จุดเกิดของ Door Key

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null && inventory.hasChestKey)
            {
                isOpened = true;
                Debug.Log("Chest opened! You found the Door Key.");

                // สร้าง Door Key จาก Prefab
                Instantiate(doorKeyPrefab, spawnPoint.position, Quaternion.identity);

                // ทำลายหรือซ่อนกล่อง
                gameObject.SetActive(false);
            }
            else
            {
                // ไม่มีกุญแจกล่อง
                MessageUI messageUI = FindObjectOfType<MessageUI>();
                if (messageUI != null)
                    messageUI.ShowMessage("You need a Chest Key!", 3f);
            }
        }
    }
}
