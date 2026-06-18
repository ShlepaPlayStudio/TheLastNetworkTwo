using UnityEngine;

public class ClickSoundTwo : MonoBehaviour
{
    public AudioSource audioSource; // Ссылка на компонент AudioSource
    public GameObject targetObject; // Ссылка на объект, который должен быть включен

    // МЕТОД СТАЛ ПУБЛИЧНЫМ — теперь его можно вызвать через событие UI-кнопки OnClick
    public void PlaySoundIfActive()
    {
        // Проверяем, существует ли целевой объект и активен ли он прямо сейчас
        if (targetObject != null && targetObject.activeInHierarchy)
        {
            if (audioSource != null)
            {
                // Воспроизводим звук (звуки могут накладываться при частом клике)
                audioSource.PlayOneShot(audioSource.clip);
            }
        }
        else
        {
            Debug.Log("Звук не сыграл: targetObject не задан или выключен.");
        }
    }
}
