using UnityEngine;
using UnityEngine.SceneManagement; // Нужен для смены сцен

public class SimpleTeleport : MonoBehaviour
{
    [SerializeField] private string sceneName; // Сюда пишем имя сцены

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, коснулся ли объект с тегом Player
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
