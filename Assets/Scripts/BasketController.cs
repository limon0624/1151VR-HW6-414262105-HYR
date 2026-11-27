using UnityEngine;

public class BasketController : MonoBehaviour
{
    [Header("九宮格設定")]
    public float cellSize = 1.5f;   // 格子間距（Step 1 設的 1.5）
    public int gridHalf = 1;        // 3x3：從中心往外 1 格

    [Header("移動")]
    public float moveSpeed = 20f;   // 滑過去的速度，數字越大越快

    [Header("遊戲管理")]
    public GameDirector director;   // 拖 Hierarchy 的 GameDirector 進來

    Vector3 targetPos;              // 籃子要去的位置

    void Start()
    {
        targetPos = transform.position;
    }

    void Update()
    {
        // 滑鼠左鍵按下（手機點螢幕也會觸發）
        if (Input.GetMouseButtonDown(0))
        {
            // 從相機往點擊位置射一條射線
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // 只打實體 Collider，忽略 Trigger（籃子自己、掉落物）
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, ~0, QueryTriggerInteraction.Ignore))
            {
                // 把點到的位置換算成「第幾格」
                int col = Mathf.RoundToInt(hit.point.x / cellSize);
                int row = Mathf.RoundToInt(hit.point.z / cellSize);

                // 限制在 -1 ~ 1 之間 → 不會跑出舞台
                col = Mathf.Clamp(col, -gridHalf, gridHalf);
                row = Mathf.Clamp(row, -gridHalf, gridHalf);

                // 格子中央的座標（高度不變）
                targetPos = new Vector3(col * cellSize, transform.position.y, row * cellSize);
            }
        }

        // 平滑移動到目標格
        transform.position = Vector3.MoveTowards(
            transform.position, targetPos, moveSpeed * Time.deltaTime);
    }

    // 有東西碰到籃子時觸發
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Apple"))
        {
            director.GetApple();          // 通知導演：加分
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Bomb"))
        {
            director.GetBomb();           // 通知導演：扣分
            Destroy(other.gameObject);
        }
    }
}