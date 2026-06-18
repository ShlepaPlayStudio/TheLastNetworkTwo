using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class buttonTrigger : MonoBehaviour
{
    // Сюда в инспекторе перетащите объект, который должен исчезнуть
    public GameObject targetObject;

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что в зону вошел именно объект с тегом Player
        if (other.CompareTag("Player"))
        {
            if (targetObject != null)
            {
                targetObject.SetActive(false); // Выключает объект
                // Destroy(targetObject); // Используйте это, если объект нужно удалить навсегда
            }
        }
    }
}