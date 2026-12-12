using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LimbScript : MonoBehaviour
{
    public int myLevel = 1;
    private Image myImage;
    private PlayerHealthManager playerManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myImage = transform.GetChild(0).GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        if (myLevel == -1)
        {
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
        }
    }
}
