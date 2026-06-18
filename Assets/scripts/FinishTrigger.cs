using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что коснулся именно игрок
        if (other.CompareTag("Player"))
        {
            Debug.Log("[Finish] Игрок коснулся финиша! Вызываем победу через Instance.");
            
            if (GameplayTimer.Instance != null)
            {
                GameplayTimer.Instance.PlayerWon();
            }
        }
    }
}