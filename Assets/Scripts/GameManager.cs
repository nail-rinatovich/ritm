using UnityEngine;
using UnityEngine.UI; // ОБЯЗАТЕЛЬНО для работы с Text (Legacy)

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Настройки очков")]
    public int score = 0;
    public int combo = 0;

    [Header("Ссылки на элементы UI Text (Legacy)")]
    public Text scoreText; // Сюда перетащим объект ScoreText
    public Text comboText; // Сюда перетащим объект ComboText

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Обновляем текст на старте игры, чтобы там были нули
        UpdateUI();
    }

    public void AddScore(int points)
    {
        score += points;
        combo++;

        UpdateUI(); // Обновляем интерфейс
    }

    public void ResetCombo()
    {
        combo = 0;

        UpdateUI(); // Обновляем интерфейс
    }

    // Отдельный метод, который обновляет буквы на экране
    private void UpdateUI()
    {
        // Проверяем, привязали ли мы текстовые объекты в инспекторе
        if (scoreText != null)
        {
            scoreText.text = "СЧЁТ: " + score;
        }

        if (comboText != null)
        {
            // Если комбо больше 0, показываем его, иначе прячем или пишем 0
            comboText.text = combo > 0 ? "КОМБО: " + combo + " 🔥" : "КОМБО: 0";
        }
    }
}
