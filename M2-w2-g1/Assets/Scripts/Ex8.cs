using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex8 : MonoBehaviour
{
    public int voto;
    // Start is called before the first frame update
    void Start()
    {
        if (voto <= 4)
        {
            Debug.Log("voto F");
        }
        else if (voto == 5)
        {
            Debug.Log("voto D");
        }
        else if (voto == 6)
        {
            Debug.Log("voto C");
        }
        else if (voto <= 8)
        {
            Debug.Log("voto B");
        }
        else if (voto == 9)
        {
            Debug.Log("voto A");
        }
        else
        {
            Debug.Log("voto A+");
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
