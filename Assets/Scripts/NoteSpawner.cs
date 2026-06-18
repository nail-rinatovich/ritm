using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public GameObject notePrefab;
    public Transform spawnPoint;
    public float spawnInterval = 2f;

    private RhythmController controller;
    private float timer;

    void Start()
    {
        controller = GetComponent<RhythmController>();

        if (notePrefab == null)
        {
            Debug.LogError("КРИТИЧЕСКАЯ ОШИБКА: Забыл перетащить префаб шарика в поле Note Prefab!");
        }
    }

        void Update()
        {
            timer += Time.deltaTime;

            if (timer >= spawnInterval)
            {
                if (notePrefab != null)
                {
                    GameObject newNote = Instantiate(notePrefab, spawnPoint.position, Quaternion.identity);

                    // Регистрируем шарик в списке контроллера
                    controller.RegisterNewNote(newNote);
                }
                timer = 0f;
            }
        }

    }


