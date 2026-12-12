using TMPro;
using UnityEngine;

public class CountdownScript : MonoBehaviour
{
    public float timeRemaining;
    public bool timerIsRunning = false;
    public TMP_Text text;
    private TargetGame game;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GameObject.Find("Timer").GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (timerIsRunning)
        {
            game = GameObject.Find("TargetGame(Clone)").GetComponent<TargetGame>();
            timeRemaining -= Time.deltaTime;
            DisplayText(timeRemaining);
        }
        if (timeRemaining <= 0)
        {
            DisplayText(0f);
            timerIsRunning = false;
        }
    }

    private void DisplayText(float time)
    {
        float minutes = Mathf.FloorToInt(time / 60);
        float seconds = Mathf.FloorToInt(time % 60);

        text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        text.text += ("<br>" + game.points.ToString() + "/15");
    }
}
