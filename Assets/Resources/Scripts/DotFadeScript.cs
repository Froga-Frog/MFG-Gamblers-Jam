using UnityEngine;

public class DotFadeScript : MonoBehaviour
{
    private float time;
    private PlayerHealthManager playerManager;
    private Animator myAnim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager = GameObject.Find("Player Health").GetComponent<PlayerHealthManager>();
        time = 2 * (playerManager.Processing + 0.5f);
        myAnim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if (time <= 0)
        {
            myAnim.SetTrigger("Fade");
        }
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

}
