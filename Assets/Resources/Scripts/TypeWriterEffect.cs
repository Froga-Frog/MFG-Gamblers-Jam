using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
    public AudioClip sfxHeadRing;
    [UnityEngine.Range(0f, 1f)] public float headRingVolume = 0.5f;
    public bool isDead;
    public bool end;
    public GameObject game1;
    public GameObject game2;
    public GameObject game3;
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
        if (currentIndex == 7 && isDead && end)
        {
            Animator anim = GameObject.Find("End Canvas").GetComponent<Animator>();
            anim.SetTrigger("end");
        }
        if (currentIndex == 7 && isDead && !end)
        {
            Debug.Log("Loading new scene");
            SceneManager.LoadScene("Main");
        }
    }

    public void Next()
    {
        if (currentIndex == 5)
        {
            rightButton.interactable = false;
        } 
        else if (currentIndex == 6)
        {
            leftButton.interactable = false;
            
        }
        else if (currentIndex == 6 && isDead && end)
        {
            Debug.Log("ahh");
            Animator anim = GameObject.Find("End Canvas").GetComponent<Animator>();
            anim.SetTrigger("end");
        }
        
        else if (currentIndex == 7)
        {
            playerHealth.SetBool("isUp", true);
            PlayerHealthManager manager = playerHealth.GetComponent<PlayerHealthManager>();
            foreach(Transform child in manager.gameObject.transform)
            {
                if (child.name != "Torso")
                {
                    child.gameObject.GetComponent<Button>().interactable = true;
                }
                
            }
            if (manager.Dexterity == 2f && manager.Agility == 2f && manager.Processing == 1f)
            {
                manager.overclock.SetActive(true);
                return;
            }
        }
        else if (currentIndex == 8)
        {
            gameSelectAnimator.SetBool("gamePopUp", true);
            game1.GetComponent<Button>().interactable = true;
            game2.GetComponent<Button>().interactable = true;
            game3.GetComponent<Button>().interactable = true;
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
        screenColor.bloom.intensity.value = 20f;
        ParticleSystem ps = Instantiate(Resources.Load<ParticleSystem>("Prefabs/Sparks/Sparks"));
        GameObject cam = GameObject.Find("Camera");
        Destroy(ps, 5);
        cam.GetComponent<Animation>().Play();
        AudioSource playerSFX = GameObject.Find("PlayerHurtAudio").GetComponent<AudioSource>();
        playerSFX.clip = Resources.Load<AudioClip>("Art Assets/Audio/SFX/Hurt");
        playerSFX.Play();
        GameObject wagered = playerHealth.gameObject.GetComponent<PlayerHealthManager>().wagerBet;
        if (wagered.name.Contains("Head"))
        {
            playerSFX.PlayOneShot(sfxHeadRing, headRingVolume);
        }
        yield return new WaitForSeconds(seconds / 2);
        currentIndex = 7;
        if (playerHealth.gameObject.GetComponent<PlayerHealthManager>().wagerBet.GetComponent<LimbScript>().myLevel == -1)
        {
            SceneManager.LoadScene("Dead");
        }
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
