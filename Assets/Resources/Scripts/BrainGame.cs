using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.LightTransport;

public class BrainGame : MonoBehaviour
{
    public List<string> questions1 = new List<string>();
    public List<string> questions2 = new List<string>();
    public List<string> questions3 = new List<string>();

    public TMP_Text text;

    public bool gameIsOn = true;
    private PlayerHealthManager playerManager;
    public int correctAnswer;
    private bool hasQuestion = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager = GameObject.Find("Player Health").GetComponent<PlayerHealthManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameIsOn)
        {
            if (Input.GetKeyDown("1"))
            {
                if (correctAnswer == 1)
                {

                }
                else
                {

                }
            } else if (Input.GetKeyDown("2"))
            {
                if (correctAnswer == 2)
                {

                }
            } else if (Input.GetKeyDown("3"))
            {
                if (correctAnswer == 3)
                {

                }
            }
        }
        if (gameIsOn && hasQuestion == false)
        {
            NewQuestion();
        }
    }

    public void NewQuestion()
    {
        hasQuestion = true;
        int randomIndex = 5;
        Debug.Log("Random Index:" + randomIndex);
        List<string> questionPool = new List<string>();
        if (playerManager.Processing == 0)
        {
            questionPool = questions1;
            questions1.Remove(questions1[randomIndex]);
        } else if (playerManager.Processing == 0.5f)
        {
            questionPool = questions2;
            questions2.Remove(questions2[randomIndex]);
        } else if (playerManager.Processing == 1f)
        {
            questionPool = questions2;
            questions3.Remove(questions3[randomIndex]);
        }

        if ((randomIndex + 1) == 1 || (randomIndex + 1) == 4) // Then key 1 is the answer
        {
            correctAnswer = 1;
        } else if ((randomIndex + 1) == 2 || (randomIndex + 1 ) == 5) // Then key 2 is the answer
        {
            correctAnswer = 2;
        } else if ((randomIndex + 1) == 3 || (randomIndex + 1) == 6) // Then key 3 is the answer
        {
            correctAnswer = 3;
        }

        text.text = questionPool[randomIndex];

    }
}
