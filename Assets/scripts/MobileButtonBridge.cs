using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel; // Важно добавить эту строчку в самый верх

public class MobileButtonBridge : MonoBehaviour
{
    public void TriggerVirtualE()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            // Используем корректный метод создания события нажатия для Unity 6
            using (StateEvent.From(keyboard, out var inputEvent))
            {
                // Зажимаем клавишу E
                keyboard.eKey.WriteValueIntoEvent(1f, inputEvent);
                InputSystem.QueueEvent(inputEvent);
                
                // Сразу отпускаем её в следующем событии
                keyboard.eKey.WriteValueIntoEvent(0f, inputEvent);
                InputSystem.QueueEvent(inputEvent);
            }
        }
    }
}
