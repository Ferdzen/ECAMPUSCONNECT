using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerCameraPlayer : MonoBehaviourPun
{
    private Transform player;
    private Vector2 velocidade;

    public float smoothTimeX;
    public float smoothTimeY;

    void Start()
    {
        // Inicialmente, tentar encontrar o player
        FindPlayer();
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            float posX = Mathf.SmoothDamp(transform.position.x, player.position.x, ref velocidade.x, smoothTimeX);
            float posY = Mathf.SmoothDamp(transform.position.y, player.position.y, ref velocidade.y, smoothTimeY);

            transform.position = new Vector3(posX, posY, transform.position.z);
            //Debug.Log("Usando camera do player");
        }
    }

    public void FindPlayer()
    {
        // Tentar encontrar o player instanciado na cena
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        foreach (GameObject p in players)
        {
            if (p.GetComponent<PhotonView>().IsMine)
            {
                player = p.transform;
                break;
            }
        }

        // Se não encontrar, tentar novamente depois de um curto intervalo
        if (player == null)
        {
            Invoke("FindPlayer", 0.5f);
        }
    }
}
