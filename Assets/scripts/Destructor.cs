using UnityEngine;

public class Destructor : MonoBehaviour
{
    [Tooltip("Время в секундах, через которое объект будет удален")]
    public float lifetime = 60f;

    void Start()
    {
        // Удаляет объект (gameObject), на котором висит скрипт, через указанное время
        Destroy(gameObject, lifetime);
    }
}