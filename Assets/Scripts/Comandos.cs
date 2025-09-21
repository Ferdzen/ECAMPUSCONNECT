using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Comandos : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //getRaw = captura apenas o toque ao botão, tendo os valores -1 0 1
        //getAxis = captura com precisão a pressão que o botão foi pressionado
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Espaço pressionado!");
        }
    }
}
