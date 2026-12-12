using System.Collections;
using System.Collections.Generic;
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
    private bool hasNotInstantiatedTargets = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerManager = GameObject.Find("Player Health").GetComponent<PlayerHealthManager>();
        getPositions();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameIsOn && hasNotInstantiatedTargets)
        {
            foreach (Vector3 position in activeTargets)
            {
                StartCoroutine(WaitForSecond(position));
            }
            hasNotInstantiatedTargets = false;
        }
    }

    public IEnumerator WaitForSecond(Vector3 pos)
    {
        yield return new WaitForSeconds(1f);
        Instantiate(Resources.Load("Prefabs/Targets/Dot"), pos, new Quaternion(0f, 0f, 0f, 0f), transform);
    }
    public void StartGame()
    {
        gameIsOn = true;
    }

    public void getPositions()
    {
        numberOfObjects = Random.Range(4, 9);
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
