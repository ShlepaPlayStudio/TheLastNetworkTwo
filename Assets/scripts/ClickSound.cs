using UnityEngine;

public class ClickSound : MonoBehaviour
{
    public AudioSource audioSource; // Ссылка на компонент AudioSource
    public GameObject targetObject; // Ссылка на объект, который должен быть включен

    void Update()
    {
        // 1. Проверяем нажатие левой кнопки мыши (0)
        // 2. Проверяем, существует ли целевой объект и активен ли он в иерархии
        if (Input.GetMouseButtonDown(0) && targetObject != null && targetObject.activeInHierarchy)
        {
            PlaySound();
        }
    }

    void PlaySound()
    {
        if (audioSource != null)
        {
            // PlayOneShot позволяет звукам накладываться друг на друга при частом нажатии
            audioSource.PlayOneShot(audioSource.clip);
        }
    }
}
