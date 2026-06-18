using UnityEngine;

public class GlobalInputBridge : MonoBehaviour
{
    private static bool virtualEPressed = false;

    void Update()
    {
        // В самом конце кадра сбрасываем нажатие, имитируя GetKeyDown
        if (virtualEPressed)
        {
            Invoke(nameof(ResetKey), 0f);
        }
    }

    private void ResetKey() => virtualEPressed = false;

    // Эту функцию вызовет наша UI кнопка при клике
    public void ClickVirtualE()
    {
        virtualEPressed = true;
    }

    // Перехватываем системный метод Unity. 
    // Если в вашей игре где-то вызывается оригинальный Input, этот метод его подменит.
    public static bool GetKeyDown(KeyCode key)
    {
        if (key == KeyCode.E && virtualEPressed) return true;
        return Input.GetKeyDown(key);
    }
}
