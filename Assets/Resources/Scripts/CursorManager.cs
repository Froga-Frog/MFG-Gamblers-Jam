using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CursorManager : MonoBehaviour
{
    public Vector2 cursorPosition;
    public bool isLookingAcross = true;
    [UnitHeaderInspectable("Cursor Manager")]
    [SerializeField] private Transform[] targets;
    public int currentTargetIndex = 1; // controls which target the cursor is currently looking at

    public float marginOfError;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        cursorPosition = Input.mousePosition;
        LookAt(targets[currentTargetIndex]);
        if ((cursorPosition.y < Screen.height - (Screen.height - 100)) && isLookingAcross)
        {
            currentTargetIndex = 0;
        }
        else if ((cursorPosition.y > Screen.height - 100) && !isLookingAcross)
        {
            currentTargetIndex = 1;
        }
    }
    public void LookAt(Transform target)
    {
        Vector3 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.AngleAxis(angle / 3.5f, Vector3.left);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 7f);
        if (Mathf.Abs(transform.rotation.eulerAngles.x - rotation.eulerAngles.x) < marginOfError)
        {
            isLookingAcross = !isLookingAcross;
        }
    }
}
