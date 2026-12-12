using UnityEngine;

public class TargetScript : MonoBehaviour
{
    private Animator myAnimator;
    public Vector3 origin;
    public AudioClip sfxHit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMouseDown()
    {
        Debug.Log("HIT!");
        gameObject.GetComponent<Collider>().enabled = false;
        myAnimator.SetTrigger("flip");
        AudioSource source = transform.parent.GetComponent<AudioSource>();
        source.pitch = Random.Range(0.8f, 1.1f);
        source.PlayOneShot(sfxHit, 0.2f);
    }

    public void AddPoints()
    {
        transform.parent.GetComponent<TargetGame>().points += 1;
        transform.parent.GetComponent<TargetGame>().activeTargets.Remove(origin);
        Destroy(gameObject);
    }
}
