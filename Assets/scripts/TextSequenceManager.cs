using System.Collections;
using UnityEngine;

public class TextSequenceManager : MonoBehaviour
{
    [Header("Настройки элементов UI")]
    [SerializeField] private RectTransform[] textElements; // Массив ваших текстов
    [SerializeField] private GameObject actionButton;      // Объект кнопки

    [Header("Настройки времени")]
    [SerializeField] private float slideDuration = 0.5f;   // Время выезда/заезда
    [SerializeField] private float displayDuration = 5.0f; // Сколько секунд текст стоит на экране

    [Header("Позиции для ТЕКСТА (X и Y)")]
    [SerializeField] private Vector2 textStartPos = new Vector2(0, -1000);  // Откуда вылетает текст
    [SerializeField] private Vector2 textTargetPos = new Vector2(0, 200);   // КУДА ПРИЛЕТАЕТ ТЕКСТ (настрой тут!)
    [SerializeField] private Vector2 textExitPos = new Vector2(0, 1000);    // Куда улетает текст после 5 сек

    [Header("Позиции для КНОПКИ (X и Y)")]
    [SerializeField] private Vector2 btnStartPos = new Vector2(0, -1000);   // Откуда вылетает кнопка
    [SerializeField] private Vector2 btnTargetPos = new Vector2(0, -300);   // КУДА ПРИЛЕТАЕТ КНОПКА (настрой тут!)

    private void Start()
    {
        // Выключаем всё на старте
        foreach (var text in textElements)
        {
            text.gameObject.SetActive(false);
        }
        actionButton.SetActive(false);

        // Запуск цепочки
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // Цикл по текстам
        foreach (var text in textElements)
        {
            text.anchoredPosition = textStartPos;
            text.gameObject.SetActive(true);

            // Выезд текста в его целевую точку
            yield return StartCoroutine(MoveUIElement(text, textStartPos, textTargetPos, slideDuration));

            yield return new WaitForSeconds(displayDuration);

            // Уезд текста дальше
            yield return StartCoroutine(MoveUIElement(text, textTargetPos, textExitPos, slideDuration));

            text.gameObject.SetActive(false);
        }

        // Появление кнопки
        actionButton.SetActive(true);
        RectTransform btnTransform = actionButton.GetComponent<RectTransform>();
        btnTransform.anchoredPosition = btnStartPos;
        
        // Кнопка плавно выезжает в свою целевую точку
        yield return StartCoroutine(MoveUIElement(btnTransform, btnStartPos, btnTargetPos, slideDuration));
    }

    private IEnumerator MoveUIElement(RectTransform element, Vector2 from, Vector2 to, float duration)
    {
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            float progress = time / duration;
            float smoothProgress = Mathf.SmoothStep(0, 1, progress); 
            
            element.anchoredPosition = Vector2.Lerp(from, to, smoothProgress);
            yield return null;
        }
        element.anchoredPosition = to;
    }
}