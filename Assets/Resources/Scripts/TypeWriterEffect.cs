using System.Collections;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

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
    public Animator gameSelectAnimator;
    public Animator playerHealth;
    public ScreenColorScript screenColor;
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
        } else if (currentIndex == 6)
        {
            leftButton.interactable = false;
        }else if( currentIndex == 7)
        {
            playerHealth.SetBool("isUp", true);
        }
        else if (currentIndex == 8)
        {
            gameSelectAnimator.SetBool("gamePopUp", true);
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
                if (currentIndex == 11 || currentIndex == 12) // Last statement during lose/win text
                {
                    if (currentIndex == 12) // If we lost
                    {
                        StartCoroutine(WaitForSecondsThenDamage(2f));
                    }
                    else
                    {
                        StartCoroutine(WaitForSecondsThenUpgrade(2f));
                    }
                }
                yield return punctuationDelay;
            }
            else
            {
                yield return simpleDelay;
            }
        }

    }
    private IEnumerator WaitForSecondsThenDamage(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        screenColor.bloom.tint.value = Color.red;
        screenColor.bloom.intensity.value = 5f;
        ParticleSystem ps = Instantiate(Resources.Load<ParticleSystem>("Prefabs/Sparks/Sparks"));
        GameObject cam = GameObject.Find("Camera");
        Destroy(ps, 5);
        cam.GetComponent<Animation>().Play();
        AudioSource playerSFX = GameObject.Find("PlayerHurtAudio").GetComponent<AudioSource>();
        playerSFX.clip = Resources.Load<AudioClip>("Art Assets/Audio/SFX/Hurt");
        playerSFX.Play();
        yield return new WaitForSeconds(seconds / 2);
        currentIndex = 7;
        // We need to check if that limb we just hurt is now on -1, if so, we gotta die.
        Next();
    }
    
    private IEnumerator WaitForSecondsThenUpgrade(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        ParticleSystem ps = Instantiate(Resources.Load<ParticleSystem>("Prefabs/Sparks/Sparks"));
        screenColor.bloom.tint.value = Color.blue;
        screenColor.bloom.intensity.value = 5f;
        GameObject cam = GameObject.Find("Camera");
        Destroy(ps, 5);
        cam.GetComponent<Animation>().Play();
        AudioSource playerSFX = GameObject.Find("PlayerHurtAudio").GetComponent<AudioSource>();
        playerSFX.clip = Resources.Load<AudioClip>("Art Assets/Audio/SFX/Upgrade");
        playerSFX.Play();
        yield return new WaitForSeconds(seconds / 2);
        currentIndex = 7;
        Next();
    }
}
