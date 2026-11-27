using UnityEngine;
using TMPro;

// 一個關卡的參數
[System.Serializable]
public class LevelSetting
{
    public string name;          // 關卡名稱
    public float startTime;      // 第幾秒開始
    public float interval;       // 產生間隔（秒）
    public float speed;          // 掉落速度
    [Range(0f, 1f)]
    public float bombRate;       // 炸彈機率
}

public class ItemFactory : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("關卡設定（startTime 由小到大排）")]
    public LevelSetting[] levels = new LevelSetting[]
    {
        new LevelSetting { name = "Easy",   startTime = 0f,  interval = 1.0f, speed = 3f, bombRate = 0.15f },
        new LevelSetting { name = "Normal", startTime = 20f, interval = 0.7f, speed = 5f, bombRate = 0.25f },
        new LevelSetting { name = "Hard",   startTime = 40f, interval = 0.4f, speed = 7f, bombRate = 0.40f },
    };

    [Header("目前參數（自動更新，Play 時可觀察）")]
    public float interval;
    public float speed;
    public float bombRate;

    [Header("產生位置")]
    public float cellSize = 1.5f;     // 和九宮格間距一樣
    public float spawnHeight = 8f;    // 產生高度（在畫面上方外面）

    [Header("UI（可不填）")]
    public TextMeshProUGUI levelText;

    float timer = 0f;        // 產生用的計時器
    float elapsed = 0f;      // 遊戲經過的總時間
    int currentLevel = -1;   // 目前第幾關（-1 = 還沒開始）

    void Update()
    {
        // 1. 計算經過時間，判斷現在是哪一關
        elapsed += Time.deltaTime;
        UpdateLevel();

        // 2. 每隔 interval 秒產生一個物件
        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void UpdateLevel()
    {
        // 找出「startTime 已經到了」的最後一關
        int idx = 0;
        for (int i = 0; i < levels.Length; i++)
        {
            if (elapsed >= levels[i].startTime)
                idx = i;
        }

        // 關卡改變時才套用新參數
        if (idx != currentLevel)
        {
            currentLevel = idx;
            LevelSetting lv = levels[idx];

            interval = lv.interval;
            speed = lv.speed;
            bombRate = lv.bombRate;

            if (levelText != null)
                levelText.text = "Level: " + lv.name;

            Debug.Log("進入關卡：" + lv.name);
        }
    }

    void Spawn()
    {
        // 1. 決定產生蘋果還是炸彈
        GameObject prefab;
        if (Random.value < bombRate)
            prefab = bombPrefab;
        else
            prefab = applePrefab;

        // 2. 隨機選一格（-1、0、1）
        int col = Random.Range(-1, 2);
        int row = Random.Range(-1, 2);
        Vector3 pos = new Vector3(col * cellSize, spawnHeight, row * cellSize);

        // 3. 產生物件，並把掉落速度交給它
        GameObject item = Instantiate(prefab, pos, Quaternion.identity);
        item.GetComponent<ItemController>().fallSpeed = speed;
    }
}