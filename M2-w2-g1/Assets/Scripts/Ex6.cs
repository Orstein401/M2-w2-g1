using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex6 : MonoBehaviour
{
    public int numA;
    public int numB;

    void Start()
    {
        if (numA < numB)
        {
            Debug.Log(numB+" è maggiore di "+numA);
        }
        else {
            Debug.Log(numA+" è maggiore di "+numB);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
