using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class GameSelectScript : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler
{
    public int myTypeOfGame; // 0 = dexterity, 1 = agility, 2 = luck, 3 = processor
    public Image Image;
    private Animator myAnimator;
    public bool isHighlighted;
    public TMP_Text text;
    public PlayerHealthManager playerManager;
    public TypeWriterEffect typeWriterEffect;
    public Image infoGraphic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.GetComponent<Button>().interactable = true;
        GenerateRandomGame();
        myAnimator = transform.parent.GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isHighlighted)
        {
            AssignProperText();
        }
        if (myTypeOfGame == 2) // Luck is scrapped so stop it from spawning, no timne to take it out of the code
        {
            GenerateRandomGame();
        }
    }

    public void GenerateRandomGame()
    {
        myTypeOfGame = Random.Range(0, 4);
        AssignProperImage();
    }

    public void AssignProperImage()
    {
        if (myTypeOfGame == 0)
        {
            Image.sprite = Resources.Load<Sprite>("Art Assets/UI Sprites/Icons/Dexterity");
        }
        else if (myTypeOfGame == 1)
        {
            Image.sprite = Resources.Load<Sprite>("Art Assets/UI Sprites/Icons/Agility");
        }
        else if (myTypeOfGame == 2)
        {
            Image.sprite = Resources.Load<Sprite>("Art Assets/UI Sprites/Icons/Luck");
        }
        else if (myTypeOfGame == 3)
        {
            Image.sprite = Resources.Load<Sprite>("Art Assets/UI Sprites/Icons/Processor");
        }
    }

    public void AssignProperText()
    {
        text.text = "";
        if (myTypeOfGame == 0)
        {
            text.text = "DEXTERITY<br>" +
                "ARE YOU ACCURATE, CHILD?";
        }
        else if (myTypeOfGame == 1)
        {
            text.text = "AGILITY<br>" +
                "PROVE YOUR ROBOTIC ABILITIES.";
        }
        else if (myTypeOfGame == 3)
        {
            text.text = "PROCESSOR<br>" +
                "HOW FAST ARE YOU?";
        }
    }

    public void PickGame()
    {
        playerManager.gameChosen = myTypeOfGame;
        myAnimator.SetBool("gamePopUp", false);
        typeWriterEffect.Next();
        text.text = "";
        playerManager.SetUpGame();
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHighlighted = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHighlighted = false;
    }
}
