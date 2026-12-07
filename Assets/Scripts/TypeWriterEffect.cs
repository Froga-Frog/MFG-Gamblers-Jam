using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class TypeWriterEffect : MonoBehaviour
{
    private TMP_Text textBox;
    private int visibleCharacters;
    private Coroutine Coroutine;
    private WaitForSeconds simpleDelay;
    private WaitForSeconds punctuationDelay;

    [Header("Typewriter Settings")]
    [SerializeField] private float charactersPerSecond = 20;
    [SerializeField] private float punctuationPause = 0.5f;
    [SerializeField] private string textToType;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        textBox = GetComponent<TMP_Text>();

        simpleDelay = new WaitForSeconds(1 / charactersPerSecond);
        punctuationDelay = new WaitForSeconds(punctuationPause);
    }
    void Start()
    {
        SetText(textToType);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetText(string text)
    {

        if (Coroutine != null)
        {
            StopCoroutine(Coroutine);
        }
        textBox.text = text;
        textBox.maxVisibleCharacters = 0;
        visibleCharacters = 0;

        Coroutine = StartCoroutine(Typewriter());
    }
    private IEnumerator Typewriter()
    {
        TMP_TextInfo textInfo = textBox.textInfo;

        while (visibleCharacters < textInfo.characterCount + 1)
        {

            char character = textInfo.characterInfo[visibleCharacters].character;
            textBox.maxVisibleCharacters = visibleCharacters++;

            if ((character == '?' || character == '.') || character == '!')
            {
                yield return punctuationDelay;
            }
            else
            {
                yield return simpleDelay;
            }
        }

    }
}
