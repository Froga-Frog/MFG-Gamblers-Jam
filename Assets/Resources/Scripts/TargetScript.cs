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
        AudioSource.PlayClipAtPoint(sfxHit, Camera.main.transform.position);
    }

    public void AddPoints()
    {
        transform.parent.GetComponent<TargetGame>().points += 1;
        transform.parent.GetComponent<TargetGame>().activeTargets.Remove(origin);
        Destroy(gameObject);
    }
}
