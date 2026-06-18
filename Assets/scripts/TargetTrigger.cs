using UnityEngine;

public class TargetTrigger : MonoBehaviour
{
    // В это поле в Инспекторе перетащи тот объект, который должен ИСЧЕЗНУТЬ
    public GameObject objectToRemove; 

    public void ActivateTrigger()
    {
        if (objectToRemove != null)
        {
            Destroy(objectToRemove);
            Debug.Log("Мишень поражена, связанный объект удален!");
        }
        
        // Саму мишень тоже можно удалить, если хочешь
        // Destroy(gameObject); 
    }
}