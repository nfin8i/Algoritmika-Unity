using UnityEngine;

public class Destroy : MonoBehaviour
{
    // Ётот скрипт уничтожает объект сразу после начала игры.
    void Start()
    {
        Destroy(gameObject, 5.0f); // ”ничтожает текущий объект (примитив) через 5 секунд
    }
}