using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class PlayerHealthManager : MonoBehaviour
{

    public Dictionary<GameObject, int> playerHealth = new Dictionary<GameObject, int>();
    public GameObject wagerBet;
    private Animator animator;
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
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void MakeWager(GameObject wager)
    {
        wagerBet = wager;
        animator.SetBool("isUp", false);
    }
}
