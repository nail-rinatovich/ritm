using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic; // ОБЯЗАТЕЛЬНО для работы со списками

public class RhythmController : MonoBehaviour
{
    public Transform targetZone;
    public float perfectDistance = 0.4f; // Чуть увеличили для удобства

    // Список всех живых шариков на этой дорожке
    private List<GameObject> activeNotes = new List<GameObject>();

    void Update()
    {
        // Очищаем список от шариков, которые уже удалились (улетели за экран)
        activeNotes.RemoveAll(note => note == null);

        // Проверяем нажатие стрелки ВНИЗ
        if (Keyboard.current != null && Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            // Если на сцене есть хотя бы один шарик
            if (activeNotes.Count > 0)
            {
                // Берём самый первый (нижний) шарик в списке
                GameObject closestNote = activeNotes[0];

                if (closestNote != null)
                {
                    // Считаем дистанцию до цели
                    float distance = Mathf.Abs(closestNote.transform.position.y - targetZone.position.y);

                    if (distance <= perfectDistance)
                    {
                        Debug.Log("ТОЧНО В ЦЕЛЬ! +100 очков");
                        activeNotes.Remove(closestNote);
                        Destroy(closestNote);
                    }
                    else
                    {
                        Debug.Log("Мимо! Рано или поздно.");
                    }
                }
            }
            else
            {
                Debug.Log("Нажатие впустую! Шариков нет.");
            }
        }
    }

    // Спавнер теперь просто добавляет новый шарик в наш список
    public void RegisterNewNote(GameObject noteClone)
    {
        activeNotes.Add(noteClone);
    }
}
