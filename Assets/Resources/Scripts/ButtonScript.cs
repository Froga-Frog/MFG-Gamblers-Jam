using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    public TypeWriterEffect typeWriterEffect;
    public HandSlamScript handSlamScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (typeWriterEffect.currentIndex == 6 && !typeWriterEffect.isDead)
        {
            GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
            GetComponent<UnityEngine.UI.Button>().onClick.AddListener(handSlamScript.TriggerSlamHand);
        }
    }
}
