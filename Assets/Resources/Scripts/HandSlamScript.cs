using UnityEngine;

public class HandSlamScript : MonoBehaviour
{
    private Camera camera;
    private AudioSource audioSource;
    public Animator animator;
    private CursorManager cursorManager;

    public Animator playerHealthUI;

    public TypeWriterEffect typeWriterEffect;
    public AudioSource ambienceSource;
    public AudioSource Music;
    public AudioSource Ambience;
    public FlickerLight flickerLight;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        camera = Camera.main;
        audioSource = GetComponent<AudioSource>();
        cursorManager = camera.GetComponent<CursorManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SlamHand()
    { 
        cursorManager.currentTargetIndex = 1;
        audioSource.Play();
        ambienceSource.Stop();
        flickerLight.StopFlickering();
    }

    public void TriggerSlamHand()
    {
        animator.SetTrigger("Slam");
    }

    public void ApplyCameraShake()
    {
        camera.GetComponent<Animation>().Play();
    }

    public void TriggerNext()
    {
        playerHealthUI.gameObject.SetActive(true); // Make sure its active
        typeWriterEffect.Next();
        playerHealthUI.SetBool("isUp", true);
    }
    public void TriggerAmbience2()
    {
        Music.Play();
    }

    public void StopAmbience()
    {
        Ambience.Stop();
    }
}
