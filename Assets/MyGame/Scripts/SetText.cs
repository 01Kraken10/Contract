using UnityEngine;
using TMPro;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SetText : MonoBehaviour
{
    public TMP_Text _Text;

    public List<TextEntry> AllTexts = new();
    public Dictionary<string, string> AllTextsDic = new();

    public static SetText Instance;

    [Header("Typewriter Settings")]
    public float charactersPerSecond = 20f;
    public float interpunctuationDelay = 0.5f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        foreach (var entry in AllTexts)
        {
            AllTextsDic[entry.id] = entry.text;
        }
    }

    public void Set(string id)
    {
        if (_Text != null && AllTextsDic.ContainsKey(id))
        {
            _Text.text = AllTextsDic[id];
            _Text.maxVisibleCharacters = 0;
        }
        else
        {
            Debug.LogError($"text key {id} Doesnt find");
        }
    }

    /// <summary>
    /// Подсчёт времени вывода текста (с задержками на знаках препинания)
    /// </summary>
    private float CalculateTextTime(string text)
    {
        float baseTime = text.Length / charactersPerSecond;
        int punctuationCount = 0;

        foreach (char c in text)
        {
            if (c == '?' || c == '.' || c == ',' || c == ':' || c == ';' || c == '!' || c == '-')
                punctuationCount++;
        }

        return baseTime + punctuationCount * interpunctuationDelay;
    }

#if UNITY_EDITOR
    [ContextMenu("Calculate All Text Times")]
    public void CalculateAllTimes()
    {
        foreach (var entry in AllTexts)
        {
            float time = CalculateTextTime(entry.text);
            Debug.Log($"[SetText] ID: {entry.id} | Символов: {entry.text.Length} | Время вывода: {time:F2} сек");
        }
    }
#endif

    [System.Serializable]
    public struct TextEntry
    {
        public string id;
        [TextArea(1, 90)]
        public string text;
    }
}
