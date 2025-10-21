using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex3 : MonoBehaviour
{
    public int num;
    // Start is called before the first frame update
    void Start()
    {
        if (num % 2 == 0)
        {
            Debug.Log("Il numero è pari");
        }
        else
        {
            Debug.Log("Il numero è dispari");
        }   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
