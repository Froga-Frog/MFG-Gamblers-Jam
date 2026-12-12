using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class TargetGame : MonoBehaviour
{
    public List<Vector3> possiblePositions = new List<Vector3>(); // 0-3 = Type 1, 4-6 = Type 2, 7-9 = Type 3
    public List<Vector3> activeTargets = new List<Vector3>(); // This will store our active target positions
    public int points;
    public bool gameIsOn = false;
    private GameObject target1;
    private GameObject target2;
    private GameObject target3;
    public float elapsedTime;
    private PlayerHealthManager playerManager;
    public float totalTime;
    private TypeWriterEffect typeWriter;
    private CountdownScript countdown;

    public AudioClip countdownSFX;

    public void PlayCountdownSFX()
    {
        AudioSource.PlayClipAtPoint(countdownSFX, Camera.main.transform.position, countdownVolume);
    }

    [UnityEngine.Range(0f, 1f)] public float countdownVolume = 0.5f;

    public AudioClip countdownSFX_GO;

    public void PlayCountdownSFX_GO()
    {
        AudioSource.PlayClipAtPoint(countdownSFX_GO, Camera.main.transform.position);
    }
    private bool gameHasStarted = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target1 = Resources.Load<GameObject>("Prefabs/Targets/Target-Type1");
        target2 = Resources.Load<GameObject>("Prefabs/Targets/Target-Type1");
        target3 = Resources.Load<GameObject>("Prefabs/Targets/Target-Type1");
        playerManager = GameObject.Find("Player Health").GetComponent<PlayerHealthManager>();
        typeWriter = GameObject.Find("Type Writer").GetComponent<TypeWriterEffect>();
        countdown = GetComponent<CountdownScript>();
        countdown.timeRemaining = 45f * playerManager.Dexterity;
    }

    // Update is called once per frame
    void Update()
    {
        countdown.timerIsRunning = gameIsOn;
        if (gameIsOn)
        {
            gameHasStarted = true;
            elapsedTime += Time.deltaTime;
            if (activeTargets.Count <= 4 && elapsedTime >= 1f)
            {
                elapsedTime = 0;
                InstantiateNewTarget();
            }
            if (points >= 15f)
            {
                EndGame(true);
            } else if (countdown.timeRemaining <= 0)
            {
                EndGame(false);
            }
        }
        if (activeTargets.Count <= 0 && !gameIsOn && gameHasStarted)
        {
            Debug.Log("Ending Game...");
            typeWriter.Next();
            countdown.text.text = "";
            Destroy(gameObject);
        }
    }

    public void InstantiateNewTarget()
    {
        int randomIndex = Random.Range(0, 9);
        Vector3 chosenPos = possiblePositions[randomIndex]; // We know where we will spawn it, so lets see if thats taken
        while (activeTargets.Contains(chosenPos)) // If its taken, roll till it isn't
        {
            genNewPos();
        }
        activeTargets.Add(chosenPos); // We will have to search for and remove it when we add the points for clicking it away.
        if (randomIndex <= 3)
        {
            var clone = Instantiate(target1,chosenPos,target1.transform.rotation,transform);
            clone.GetComponent<TargetScript>().origin = chosenPos;
            
        } else if (randomIndex > 3 && randomIndex <= 6)
        {
            var clone = Instantiate(target2, chosenPos, target2.transform.rotation, transform);
            clone.GetComponent<TargetScript>().origin = chosenPos;
        } else if (randomIndex > 6 && randomIndex <= 9)
        {
            var clone = Instantiate(target3, chosenPos, target3.transform.rotation, transform);
            clone.GetComponent<TargetScript>().origin = chosenPos;
        }
        

        void genNewPos()
        {
            randomIndex = Random.Range(0, 9);
            chosenPos = possiblePositions[randomIndex];
        }
    }
    public void EndGame(bool won)
    {
        gameIsOn = false;
        playerManager.infoAnimator.SetTrigger("finish");
        if (won)
        {
            typeWriter.currentIndex = 10;
            playerManager.WonGame();
        } else
        {
            typeWriter.currentIndex = 11;
            playerManager.LostGame();
        }
        foreach (Transform child in transform)
        {
            if (!child.name.Contains("Countdown")) // Ignore countdown
            {
                Debug.Log("Triggering Anim on" + child.name);
                child.GetComponent<Animator>().SetTrigger("flip");
            }
        }
    }

    public void StartGame()
    {
        playerManager.TVAnimator.SetBool("tvIsDown", false);
        gameIsOn = true;
        countdown.timerIsRunning = true;
    }
}
