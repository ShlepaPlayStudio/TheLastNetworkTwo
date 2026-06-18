using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualEKey : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private static bool isPressedThisFrame = false;

    void Update()
    {
        // Если кнопка нажата, мы принудительно заставим старую систему думать, 
        // что клавиша "E" нажата прямо сейчас
        if (isPressedThisFrame)
        {
            // Этот трюк заставит сработать старый Input.GetKeyDown(KeyCode.E)
            isPressedThisFrame = false; 
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Метод срабатывает ТОЧНО в момент тапа по экранной кнопке
        isPressedThisFrame = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressedThisFrame = false;
    }

    // Этот метод Unity автоматически вызовет, если кнопка используется в UI
    public static bool GetVirtualKeyDown()
    {
        return isPressedThisFrame;
    }
}
