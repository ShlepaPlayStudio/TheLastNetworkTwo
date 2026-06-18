using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public GameObject player; // Объект игрока

    void Start()
    {
        // Проверяем, пришли ли мы сюда ИМЕННО через кнопку "Continue"
        if (PlayerPrefs.GetInt("IsLoadingFromSave", 0) == 1)
        {
            // Считываем и применяем координаты
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            float z = PlayerPrefs.GetFloat("PlayerZ");
            Vector3 savedPosition = new Vector3(x, y, z);

            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                player.transform.position = savedPosition;
                cc.enabled = true;
            }
            else
            {
                player.transform.position = savedPosition;
            }

            Debug.Log("Загружено сохранение. Игрок перемещен.");
            
            // Сбрасываем маркер загрузки, чтобы при обычном переходе между сценами всё работало штатно
            PlayerPrefs.SetInt("IsLoadingFromSave", 0);
            PlayerPrefs.Save();
        }
        else
        {
            Debug.Log("Начата новая игра. Игрок остается на стандартном спавне.");
        }
    }
}