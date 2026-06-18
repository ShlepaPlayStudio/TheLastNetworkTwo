using UnityEngine;

public class ForceShowCursor : MonoBehaviour
{
    private void Start()
    {
        // Принудительно показываем курсор мыши
        Cursor.visible = true;

        // Полностью разблокируем его, чтобы он свободно двигался по экрану
        Cursor.lockState = CursorLockMode.None;
    }
}
