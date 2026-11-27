using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float fallSpeed = 3f;   // 掉落速度（之後由產生器設定）

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // 給它一個固定往下的速度
        rb.linearVelocity = Vector3.down * fallSpeed;
    }

    void Update()
    {
        // 把世界座標換成「畫面座標」：畫面最下緣 y = 0，最上緣 y = 1
        Vector3 viewPos = Camera.main.WorldToViewportPoint(transform.position);

        // 掉到畫面下緣以下 → 刪除
        if (viewPos.y < -0.1f)
        {
            Destroy(gameObject);
        }
    }
}