using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex5 : MonoBehaviour
{
    public int StartingNumber;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(StartingNumber);
        StartingNumber--;
        Debug.Log(StartingNumber);
        StartingNumber--;
        Debug.Log(StartingNumber);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
