using UnityEngine;

public enum KeyType
{
    Chest,
    Door
}

public class KeyPickup : MonoBehaviour
{
    public KeyType keyType;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            if (inventory != null)
            {
                switch (keyType)
                {
                    case KeyType.Chest:
                        inventory.hasChestKey = true;
                        Debug.Log("Picked up Chest Key!");
                        break;

                    case KeyType.Door:
                        inventory.hasDoorKey = true;
                        Debug.Log("Picked up Door Key!");
                        break;
                }

                Destroy(gameObject); // ทำลายกุญแจ
            }
        }
    }
}
