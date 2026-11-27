using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameOverText;

    [Header("遊戲設定")]
    public float gameTime = 60f;     // 倒數秒數
    public int appleScore = 10;      // 接到蘋果 +10
    public int bombPenalty = 20;     // 接到炸彈 -20

    [Header("時間到要停止的物件")]
    public ItemFactory factory;
    public BasketController basket;

    int score = 0;
    float timeLeft;
    bool isGameOver = false;

    void Start()
    {
        timeLeft = gameTime;
        gameOverText.gameObject.SetActive(false);   // 一開始先隱藏
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        // 倒數計時
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            GameOver();
        }

        UpdateUI();
    }

    // ===== 給籃子呼叫的函式 =====
    public void GetApple()
    {
        if (isGameOver) return;
        score += appleScore;
        UpdateUI();
    }

    public void GetBomb()
    {
        if (isGameOver) return;
        score -= bombPenalty;
        if (score < 0) score = 0;    // 分數不會變負的
        UpdateUI();
    }

    // ===== 更新畫面文字 =====
    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);   // 無條件進位，59.3 秒顯示 60
    }

    // ===== 時間到 =====
    void GameOver()
    {
        isGameOver = true;

        factory.enabled = false;   // 停止產生物件
        basket.enabled = false;    // 籃子不能再移動

        // 把畫面上還在掉的物件全部刪掉
        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Apple")) Destroy(g);
        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Bomb")) Destroy(g);

        gameOverText.text = "Time's Up!\nScore: " + score;
        gameOverText.gameObject.SetActive(true);
    }
}