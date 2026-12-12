using Unity.VisualScripting;
using UnityEngine;

public class AgilityGame : MonoBehaviour
{
    private bool gameIsOn = false;
    public Transform playerRunner;
    public Transform enemyRunner;
    public PlayerHealthManager playerManager;
    public Animator gameAnimator;
    private Animator televisionAnim;

    public AudioClip countdownSFX;
    public AudioClip countdownSFX_GO;
    public AudioClip sfxStep;

    [UnityEngine.Range(0f, 1f)] public float stepVolume = 0.5f;
    private AudioSource audioSource;
    public void PlayCountdownSFX()
    {
        AudioSource.PlayClipAtPoint(countdownSFX, Camera.main.transform.position, countdownVolume);
    }

    [UnityEngine.Range(0f, 1f)] public float countdownVolume = 0.5f;

    public void PlayCountdownSFX_GO()
    {
        AudioSource.PlayClipAtPoint(countdownSFX_GO, Camera.main.transform.position);
    }

    private TypeWriterEffect typeWriter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager = GameObject.Find("Player Health").GetComponent<PlayerHealthManager>();
        gameAnimator = GetComponent<Animator>();
        televisionAnim = GameObject.Find("television").GetComponent<Animator>();
        typeWriter = GameObject.Find("Type Writer").GetComponent<TypeWriterEffect>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameIsOn)
        {
            enemyRunner.localPosition += new Vector3(0.1f * (5 * Time.deltaTime), 0f, 0f);
            if (enemyRunner.localPosition.x + 0.1f * (5 * Time.deltaTime) >= 1.5f)
            {
                StopGame(false);
                playerRunner.localPosition = new Vector3(1.5f, enemyRunner.localPosition.y, enemyRunner.localPosition.z);
            }
            if (Input.GetKeyDown("space") && (playerRunner.localPosition.x + (0.1f * playerManager.Agility)) < 1.5f)
            {
                playerRunner.localPosition += new Vector3(0.1f * playerManager.Agility, 0f, 0f);
                audioSource.pitch = Random.Range(0.8f, 1.2f);
                audioSource.PlayOneShot(sfxStep, stepVolume);
            } else if (Input.GetKeyDown("space") && (playerRunner.localPosition.x + (0.1f * playerManager.Agility)) >= 1.5f)
            {
                playerRunner.localPosition = new Vector3(1.5f, playerRunner.localPosition.y, playerRunner.localPosition.z);
                audioSource.pitch = Random.Range(0.8f, 1.2f);
                audioSource.PlayOneShot(sfxStep, stepVolume);
                StopGame(true);
            }
        } else if (playerManager.infoAnimator == null)
        {
            Debug.Log("ahhhh");
            typeWriter.Next();
            Destroy(gameObject);
        }
    }
    private void StopGame(bool won)
    {
        gameAnimator.SetTrigger("finish");
        gameIsOn = false;
        // logic that shuts down current game
        if (won)
        {
            typeWriter.currentIndex = 10;
            Debug.Log("Player Won Game!");
            playerManager.WonGame();
        } else
        {
            typeWriter.currentIndex = 11;
            Debug.Log("Player Did NOT Win Game!");
            playerManager.LostGame();
        }
        
    }

    public void StartGame()
    {
        gameIsOn = true;
    }

    public void ResetTV()
    {
        televisionAnim.SetBool("tvIsDown", false);
        playerManager.infoAnimator.SetTrigger("finish");
    }
}
