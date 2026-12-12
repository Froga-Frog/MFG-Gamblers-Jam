using UnityEngine;

public class DisplayTVGame : MonoBehaviour
{
    public PlayerHealthManager playerManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartTVGame()
    {
        int typeOfGame = playerManager.gameChosen;
        if (typeOfGame == 0)
        {
            Instantiate(Resources.Load("Prefabs/Minigames/TargetGame")); 
        } else if (typeOfGame == 1)
        {
            Instantiate(Resources.Load("Prefabs/Minigames/Agility Game"));
        } else if (typeOfGame == 2)
        {

        } else if (typeOfGame == 3)
        {
            Instantiate(Resources.Load("Prefabs/Minigames/Memory Game"));
        }
    }
}
