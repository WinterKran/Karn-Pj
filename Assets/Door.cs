using UnityEngine;

public class Door : MonoBehaviour
{
    private bool isOpen = false;

    void OnCollisionEnter(Collision collision)
    {
        if (isOpen) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerInventory inventory = collision.gameObject.GetComponent<PlayerInventory>();

            if (inventory != null && inventory.hasDoorKey)
            {
                isOpen = true;
                Debug.Log("Door opened!");

                // ปิดประตู: หายไป
                transform.root.gameObject.SetActive(false);
            }
            else
            {
                // แสดงข้อความว่าไม่มี Door Key
                MessageUI messageUI = FindObjectOfType<MessageUI>();
                if (messageUI != null)
                {
                    messageUI.ShowMessage("You need a Door Key!", 3f);
                }
            }
        }
    }
}
