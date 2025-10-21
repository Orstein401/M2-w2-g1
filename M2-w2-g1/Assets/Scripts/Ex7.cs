using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex7 : MonoBehaviour
{
    public int numA;
    public int numB;

    void Start()
    {
        if (numA < numB)
        {
            Debug.Log(numA + " è minore");
        }
        else
        {
            Debug.Log(numB+ " è minore");
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}

