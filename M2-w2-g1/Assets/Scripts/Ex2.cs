using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex2 : MonoBehaviour
{
    public int numA;
    public int numB;
    public int numC;
    public int numD;

    // Start is called before the first frame update
    void Start()
    {
        int somma = numA + numB + numC + numD;
        int molti = numA * numB * numC * numD;
        int media = somma / 4;
        Debug.Log("somma"+somma);
        Debug.Log("moltiplicazione" + molti);
        Debug.Log("media" + media);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
