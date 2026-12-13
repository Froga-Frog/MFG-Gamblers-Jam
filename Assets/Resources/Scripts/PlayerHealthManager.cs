using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealthManager : MonoBehaviour
{

    public Dictionary<GameObject, int> playerHealth = new Dictionary<GameObject, int>();
    public GameObject wagerBet;
    private Animator animator;
    public TypeWriterEffect typeWriterEffect;
    public int gameChosen;
    public Animator TVAnimator;
    public float Dexterity; // Determines how many you have to get before time runs out
    public float Agility; // Determines how many times you need to press space
    public float Processing; // Determines how long you get to solve problem.
    public Animator infoAnimator;
    public Canvas uiCanvas;
    public AudioSource sfxSource;
    public AudioClip sfxWager;

    public GameObject overclock;
    void Start()
    {
        animator = GetComponent<Animator>();
        List<GameObject> children = new List<GameObject>();
        foreach (Transform child in transform) // Get all children of this GameObject
        {
            children.Add(child.gameObject);
        }

        foreach (GameObject child in children) // Add all children to the dictionary
        {
            playerHealth.Add(child, 1); // Every limb starts level 1.
        }
        CalculateStats();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void MakeWager(GameObject wager)
    {
        wagerBet = wager;
        animator.SetBool("isUp", false);
        typeWriterEffect.Next();

        // Whenever we make a wager we need to make sure we have new games
        List<GameSelectScript> selectionButtons = new List<GameSelectScript>();

        selectionButtons.Add(GameObject.Find("Game1").GetComponent<GameSelectScript>());
        selectionButtons.Add(GameObject.Find("Game2").GetComponent<GameSelectScript>());
        selectionButtons.Add(GameObject.Find("Game3").GetComponent<GameSelectScript>());

        foreach (GameSelectScript button in selectionButtons)
        {
            button.GenerateRandomGame();
        }
        sfxSource.PlayOneShot(sfxWager);
    }

    public void LostGame()
    {
        wagerBet.GetComponent<LimbScript>().myLevel -= 1;
        playerHealth[wagerBet] -= 1;
        CalculateStats();
    }

    public void WonGame()
    {
        wagerBet.GetComponent<LimbScript>().myLevel += 1;
        playerHealth[wagerBet] += 1;
        CalculateStats();
    }

    public void CalculateStats()
    {
        // Reset all stats to 0
        Dexterity = 0;
        Agility = 0;
        Processing = 0;

        // We need to create a new list containing the LimbScript of each limb
        List<LimbScript> limbs = new List<LimbScript>();
        foreach (Transform child in transform)
        {
            if (!child.gameObject.name.Contains("Torso")) // ignore torso
            {
                limbs.Add(child.GetComponent<LimbScript>()); // limbs now contains each script
            }  
        }

        // Using a foreach loop , check LimbScript.gameObject.name and what it contains, then we will decide which stat we will change
        foreach(LimbScript limb in limbs)
        {
            // We will then add in increments of 0.5 depending on the level of our limb.
            if (limb.name.Contains("Head"))
            {
                Processing += 0.5f * limb.myLevel; // Add 0.5 once, twice, or not at all
            } else if (limb.name.Contains("Arm"))
            {
                Dexterity += 0.5f * limb.myLevel;
            } else if (limb.name.Contains("Leg"))
            {
                Agility += 0.5f * limb.myLevel;
            }
        }

        if (Processing == 1f && Dexterity == 2f && Agility == 2f) // We are ready to OVERCLOCK
        {
            overclock.SetActive(true);
        }
        
        // -1 = Dead, if any limb reaches -1, you die.
        //  0 = Critical, we won't add anything
        //  1 = Healthy, we will add 0.5
        //  2 = Upgraded, we will add 1
        //  3 = OVERCLOCKED, special state, will decide what this does later and or if we will implement it
    }

    public void SetUpGame()
    {
        if (gameChosen == 0) // Dexterity
        {
            TVAnimator.SetBool("tvIsDown", true);
            var info = Instantiate(Resources.Load("Prefabs/InfoGraphics/InfoGraphic-Cursor"),uiCanvas.transform);
            infoAnimator = info.GetComponent<Animator>();
            infoAnimator.SetTrigger("clickTargets");
        }else if (gameChosen == 1) // Agility
        {
            TVAnimator.SetBool("tvIsDown", true);
            var info = Instantiate(Resources.Load("Prefabs/InfoGraphics/InfoGraphic-Space"),uiCanvas.transform);
            infoAnimator = info.GetComponent<Animator>();
            infoAnimator.SetTrigger("mashSpace");

        }else if (gameChosen == 2) // Luck (SCRAPPED)
        {
            TVAnimator.SetBool("tvIsDown", true);
            
        }
        else if (gameChosen ==3) // Processor
        {
            TVAnimator.SetBool("tvIsDown", true);
            var info = Instantiate(Resources.Load("Prefabs/InfoGraphics/InfoGraphic-Nums"), uiCanvas.transform);
            infoAnimator = info.GetComponent<Animator>();
            infoAnimator.SetTrigger("pressNums");
        }
    }
    public void LoadEnding()
    {
        SceneManager.LoadScene("The End");
    }
}
