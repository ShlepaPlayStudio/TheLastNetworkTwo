using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class AutoTranslator : MonoBehaviour
{
    public static AutoTranslator Instance;
    public string currentLanguage = "en"; 

    private Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        // Базовые кнопки
        { "Play", "Играть" },
        { "Exit", "Выход" },
        { "Options", "Настройки" },
        { "Back", "Назад" },
        { "Menu", "Меню" },
        { "Settings", "Настройки" },
        { "Start", "Старт" },
        
        // Фразы с первой фотографии:
        { "ShlepaPlayStudio presents", "ShlepaPlayStudio представляет" },
        { "press to start", "нажмите, чтобы начать" },

        // Фразы со второй фотографии (Главное меню):
        { "credits", "авторы" },
        { "interaction - E jump - SPACE move - W A S D crouch - CTRL shoot - left mouse button", "взаимодействие - E прыжок - ПРОБЕЛ двигатся - W A S D присесть - CTRL стрелять - левая  кнопка мышки" },
        { "chapter 1", "глава 1" },
        { "new game", "новая игра" },
        { "continue", "загрузится" },
        { "Controls", "управление" },
        { "version 1.0", "версия 1.0" },

        // Фразы с третьей фотографии (Настройки):
        { "graphics", "графика" },
        { "language", "язык" },

        // Фразы с четвёртой фотографии (Управление и подсказки):
        { "interaction", "взаимодействие" },
        { "jump", "прыжок" },
        { "move", "движение" },
        { "crouch", "присесть" },
        { "shoot", "выстрел" },
        { "Objects for interaction are illuminated by light", "Объекты для взаимодействия подсвечиваются светом" },

        // Фразы с пятой фотографии (Субтитры в начале игры):
        { "Hi, this is your first night at your new job, and your task is simple: you need to replace the bomb near the electric tower. Just don't get caught by the security guards. Bye for now.", "Привет, это твоя первая ночь на новой работе, и твоя задача проста: тебе нужно заменировать бомбу возле электрической башни. Только не попадись охранникам. Пока." },

        // Фразы с шестой фотографии (Субтитры про пистолет):
        { "Oh, this gun, I need to take it with me, it might come in handy.", "Оу, этот пистолет, мне нужно взять его с собой, он может пригодиться." },

        // Фразы с седьмой фотографии (Экран смерти):
        { "dead", "мертв" },
        { "run faster", "беги быстрее" },

        // Фразы с восьмой фотографии (Экран победы):
        { "you win", "ты победил" }
    };

    private Dictionary<TMP_Text, string> originalTexts = new Dictionary<TMP_Text, string>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SwitchToEnglish() => TranslateAllSceneText("en");
    public void SwitchToRussian() => TranslateAllSceneText("ru");

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        originalTexts.Clear(); 
        TranslateAllSceneText(currentLanguage); 
    }

    public void TranslateAllSceneText(string targetLang)
    {
        currentLanguage = targetLang;
        
        // Более глубокий поиск, который находит ВСЕ тексты в Unity 6, включая UI и Canvas
        TMP_Text[] allTexts = Resources.FindObjectsOfTypeAll<TMP_Text>();
        Debug.Log($"[AutoTranslator] Кнопка нажата! Всего текстов найдено в системе: {allTexts.Length}");

        foreach (TMP_Text textComponent in allTexts)
        {
            // Пропускаем системные ассеты Unity и пустые строки
            if (textComponent == null || textComponent.gameObject.hideFlags != HideFlags.None || string.IsNullOrWhiteSpace(textComponent.text)) continue;

            if (!originalTexts.ContainsKey(textComponent))
            {
                originalTexts.Add(textComponent, textComponent.text);
            }

            string original = originalTexts[textComponent].Trim();

            if (textComponent.font != null)
            {
                textComponent.font.atlasPopulationMode = AtlasPopulationMode.Dynamic;
            }

            if (targetLang == "en")
            {
                textComponent.text = original;
            }
            else if (targetLang == "ru")
            {
                if (dictionary.ContainsKey(original))
                {
                    Debug.Log($"[AutoTranslator] Перевожу: {original} -> {dictionary[original]}");
                    textComponent.text = dictionary[original];
                }
            }

            textComponent.ForceMeshUpdate();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}