using UnityEngine;

public class SaveTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Отмечаем, что автосохранение теперь существует
            PlayerPrefs.SetInt("HasAutosave", 1);

            // 2. Сохраняем позицию игрока
            PlayerPrefs.SetFloat("PlayerX", other.transform.position.x);
            PlayerPrefs.SetFloat("PlayerY", other.transform.position.y);
            PlayerPrefs.SetFloat("PlayerZ", other.transform.position.z);

            // 3. Сохраняем имя текущей сцены (чтобы знать, какой уровень загружать)
            PlayerPrefs.SetString("SavedScene", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

            // Принудительно записываем данные на диск
            PlayerPrefs.Save();

            Debug.Log("Игра сохранена!");
            gameObject.SetActive(false); // Отключаем триггер, чтобы не срабатывал дважды
        }
    }
}