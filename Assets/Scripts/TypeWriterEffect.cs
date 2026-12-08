using System.Collections;
using System.ComponentModel.Design.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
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
    [SerializeField] private string[] possibleText;
    private AudioSource audioSource;
    public int currentIndex = 0;
    public UnityEngine.UI.Button leftButton;
    public UnityEngine.UI.Button rightButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        textBox = GetComponent<TMP_Text>();

        simpleDelay = new WaitForSeconds(1 / charactersPerSecond);
        punctuationDelay = new WaitForSeconds(punctuationPause);
    }
    void Start()
    {
        SetText(possibleText[0]);
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Next()
    {
        if (currentIndex == 5)
        {
            rightButton.interactable = false;
        }
        SetText(possibleText[currentIndex]);
    }

    public void SetText(string text)
    {
        if (Coroutine != null)
        {
            StopCoroutine(Coroutine);
        }
        textBox.maxVisibleCharacters = 0;
        visibleCharacters = 0;

        textBox.text = text;
        currentIndex++;
        Coroutine = StartCoroutine(Typewriter());
    }
    private IEnumerator Typewriter()
    {
        TMP_TextInfo textInfo = textBox.textInfo;

        while (visibleCharacters < textInfo.characterCount + 1)
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }
            char character = textInfo.characterInfo[visibleCharacters].character;
            textBox.maxVisibleCharacters = visibleCharacters++;
            audioSource.pitch = Random.Range(0.6f, 1.4f);
            audioSource.PlayOneShot(audioSource.clip);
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
