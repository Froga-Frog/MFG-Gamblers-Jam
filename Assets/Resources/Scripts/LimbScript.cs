using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LimbScript : MonoBehaviour
{
    public int myLevel = 1;
    private Image myImage;
    private PlayerHealthManager playerManager;
    private Button button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myImage = transform.GetChild(0).GetComponent<Image>();
        button = gameObject.GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {
        if (myLevel == -1)
        {
            button.interactable = false;
            // Then you DIE
        } else if (myLevel == 0)
        {
            // Limb is critical
            myImage.color = Color.maroon;
        } else if (myLevel == 1)
        {
            // Limb is normal
            myImage.color = Color.white;
        } else if (myLevel == 2)
        {
            // Limb is upgraded
            myImage.color = Color.teal;
            button.interactable = false;
        }
    }

    public void DisableSiblings()
    {
        foreach (Transform child in gameObject.transform.parent.transform)
        {
            if (child.name != "Torso")
            {
                child.GetComponent<Button>().interactable = false;
            }
        }
    }
}
