using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class MemoryGame : MonoBehaviour
{
    private PlayerHealthManager playerManager;
    public bool gameIsOn = false;
    public List<Vector3> possiblePositions = new List<Vector3>();
    public List<Vector3> activeTargets = new List<Vector3>();
    private int numberOfObjects;
    private bool hasInstantiatedTargets = false;
    private int correctAnswer;
    private TypeWriterEffect typeWriter;
    private int myAnswer;
    private bool hasAskedQuestion;
    private List<string> possibleAnswers = new List<string>();
    private Animator televisionAnim;
    private TMP_Text chosenText;
    private bool hasAnswered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager = GameObject.Find("Player Health").GetComponent<PlayerHealthManager>();
        getPositions();
        typeWriter = GameObject.Find("Type Writer").GetComponent<TypeWriterEffect>();
        for (int i = 0; i < 10; i++)
        {
            possibleAnswers.Add(i.ToString());   
        }
        televisionAnim = GameObject.Find("television").GetComponent<Animator>();
        chosenText = GameObject.Find("Input Text").GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameIsOn && !hasInstantiatedTargets)
        {
            foreach (Vector3 position in activeTargets)
            {
                StartCoroutine(WaitForSecond(position));
            }
            hasInstantiatedTargets = true;
            
        }
        if (gameIsOn && hasInstantiatedTargets && transform.childCount == 0)
        {
            var myInput = Input.inputString;
            if (hasAskedQuestion == false)
            {
                typeWriter.currentIndex = 12;
                typeWriter.Next();
                hasAskedQuestion = true;
            }
            if (myInput != null && possibleAnswers.Contains(myInput) && !hasAnswered) // If its a valid answer, then continue
            {
                hasAnswered = true;
                chosenText.text = myInput;
                chosenText.gameObject.SetActive(false);
                chosenText.gameObject.SetActive(true);
                int.TryParse(myInput, out myAnswer);
                StartCoroutine(Finish());
                
            }
                
        } else if (!gameIsOn && playerManager.infoAnimator == null)
        {
            typeWriter.Next();
            Destroy(gameObject);
        }
    }

    private void EndGame(bool won)
    {
        televisionAnim.SetBool("tvIsDown", false);
        playerManager.infoAnimator.SetTrigger("finish");
        gameIsOn = false;
        if (won)
        {
            typeWriter.currentIndex = 10;
            playerManager.WonGame();
        } else
        {
            typeWriter.currentIndex = 11;
            playerManager.LostGame();
        }
    }

    private IEnumerator Finish()
    {

        yield return new WaitForSeconds(2f);
        chosenText.GetComponent<Animator>().SetTrigger("away");
        if (myAnswer == correctAnswer)
        {
            EndGame(true);
        }
        else
        {
            EndGame(false);
        }
    }

    public IEnumerator WaitForSecond(Vector3 pos)
    {
        yield return new WaitForSeconds(1f);
        Instantiate(Resources.Load("Prefabs/Targets/Dot"), pos, new Quaternion(0f, 0f, 0f, 0f), transform);
        var objectToDestroy = GameObject.Find("Countdown");
        if (objectToDestroy != null)
        {
            Destroy(objectToDestroy);
        }


    }
    public void StartGame()
    {
        gameIsOn = true;
    }

    public void getPositions()
    {
        numberOfObjects = Random.Range(4, 9);
        correctAnswer = numberOfObjects;
        for (int i = 0; i < numberOfObjects; i++)
        {
            int randomIndex = Random.Range(0, 9);
            Vector3 chosenPos = possiblePositions[randomIndex];
            while (activeTargets.Contains(chosenPos))
            {
                randomIndex = Random.Range(0, 9);
                chosenPos = possiblePositions[randomIndex]; // We have to sort
            }
            activeTargets.Add(chosenPos);
        }
        SortObjects();
    }
    public void SortObjects()
    {
        for (int i = 0; i < activeTargets.Count; i++)
        {
            for (int j = 0; j < activeTargets.Count - 1; j++)
            {
                if (activeTargets[j].x > activeTargets[j + 1].x)
                {
                    var temp = activeTargets[j + 1];
                    activeTargets[j + 1] = activeTargets[j];
                    activeTargets[j] = temp;
                }
            }
        }
    }
}
