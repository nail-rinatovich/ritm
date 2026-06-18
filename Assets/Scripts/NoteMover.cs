using UnityEngine;

public class NoteMover : MonoBehaviour
{
    public float speed = 5f; // Скорость падения шарика

    void Update()
    {
        // Движение строго вниз по оси Y
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // Если шарик улетел далеко вниз за экран, уничтожаем его
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
            Debug.Log("Промах! Шарик упущен.");
        }
    }
}
