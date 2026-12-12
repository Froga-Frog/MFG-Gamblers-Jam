using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class InfoGraphicScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisableSelf()
    {
        Destroy(gameObject);
    }
}
