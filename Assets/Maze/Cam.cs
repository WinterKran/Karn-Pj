using UnityEngine;

public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        // ทำให้ UI หันเข้าหากล้องเสมอ
        transform.forward = Camera.main.transform.forward;
    }
}
