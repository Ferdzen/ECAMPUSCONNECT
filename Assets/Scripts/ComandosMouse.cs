using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComandosMouse : MonoBehaviour
{
    //Variável que recebe a textura
    public Texture2D mousePonteiro;
    // Start is called before the first frame update
    void Start()
    {
        //Função que realiza mudança do ponteiro
        Cursor.SetCursor(mousePonteiro, Vector2.zero, CursorMode.Auto);
    }

    // Update is called once per frame
    void Update()
    {
        //Referente aos botões do mouse
        //0 = botão da esquerda
        //1 = botão da direita
        //2 = scroll do mouse
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Botão esquerdo do mouse pressionado");
        }

        if (Input.GetMouseButtonDown(1))
        {
            Debug.Log("Botão direito do mouse pressionado");
        }
        //captura um clique
        if (Input.GetMouseButtonDown(2))
        {
            Debug.Log("Botão Scroll do mouse pressionado");
        }

        //captura pressão do clique
        if (Input.GetMouseButton(0))
        {
            Debug.Log("Botão Esquerdo do mouse pressionado (capturando a pressão do clique)");
        }
    }
}
