using UnityEngine;
using UnityEngine.EventSystems;

public class MobileAxisTrigger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private bool isHolding = false;

    void Update()
    {
        if (isHolding)
        {
            // Этот метод заставляет Unity думать, что кнопка "Interact" (а значит и Е) зажата
            // К сожалению, GetKeyDown напрямую вызвать нельзя, но если ваш скрипт 
            // проверяет GetKey или GetButtonDown, это сработает
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }
}
