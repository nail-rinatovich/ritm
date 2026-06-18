using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class LaneController : MonoBehaviour
{
    [Header("Настройки графики")]
    public GameObject notePrefab;    // Префаб шарика для этой линии
    public Transform spawnPoint;     // Точка появления сверху
    public Transform targetZone;     // Зона нажатия внизу

    [Header("Клавиша управления")]
    public Key inputKey;             // Какую кнопку нажимать (выберем в инспекторе)

    [Header("Тайминги")]
    public float spawnInterval = 1.5f;
    public float perfectDistance = 0.4f;

    private List<GameObject> activeNotes = new List<GameObject>();
    private float timer;

    void Update()
    {
        // 1. Автоматический спавн шариков на этой дорожке
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            if (notePrefab != null)
            {
                GameObject newNote = Instantiate(notePrefab, spawnPoint.position, Quaternion.identity);
                activeNotes.Add(newNote);
            }
            timer = 0f;
        }

        // 2. Очистка списка от пропущенных шариков
        // Если шарик удалился сам (в NoteMover), сбрасываем комбо игроку
        // 2. Безопасная очистка списка от пропущенных шариков
        for (int i = activeNotes.Count - 1; i >= 0; i--)
        {
            // Проверяем, был ли объект уничтожен на сцене скриптом NoteMover
            if (activeNotes[i] == null || !activeNotes[i])
            {
                activeNotes.RemoveAt(i);

                // Проверяем, что GameManager успел инициализироваться перед сбросом комбо
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ResetCombo(); // Игрок пропустил шарик
                }
            }
        }


        // 3. Считывание нажатия заданной клавиши
        // 3. Считывание нажатия заданной клавиши
        if (inputKey != Key.None && Keyboard.current != null && Keyboard.current[inputKey].wasPressedThisFrame)
        {
            if (activeNotes.Count > 0)
            {
                // Ищем шарик, который ближе всего к зоне нажатия
                GameObject closestNote = null;
                float minDistance = float.MaxValue;

                foreach (GameObject note in activeNotes)
                {
                    if (note != null && targetZone != null)
                    {
                        float dist = Mathf.Abs(note.transform.position.y - targetZone.position.y);
                        if (dist < minDistance)
                        {
                            minDistance = dist;
                            closestNote = note;
                        }
                    }
                }

                // Проверяем попадание по самому ближнему шарику
                if (closestNote != null)
                {
                    if (minDistance <= perfectDistance)
                    {
                        if (GameManager.Instance != null) GameManager.Instance.AddScore(100);

                        activeNotes.Remove(closestNote);
                        Destroy(closestNote);
                    }
                    else
                    {
                        // Если промахнулся, пишем в консоль расстояние, чтобы понять, насколько промахнулись
                        Debug.Log($"Мимо! Дистанция до шарика: {minDistance:F2}, а должна быть меньше {perfectDistance}");
                        if (GameManager.Instance != null) GameManager.Instance.ResetCombo();
                    }
                }
            }
            else
            {
                if (GameManager.Instance != null) GameManager.Instance.ResetCombo();
            }
        }
    }
    }

