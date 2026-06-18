using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void ExitGame()
    {
        // Эта строка закрывает скомпилированную игру (ПК и Мобилки)
        Application.Quit();

        // Эта строка нужна только для проверки в самом Unity (в редакторе)
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
