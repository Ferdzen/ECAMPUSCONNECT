using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameDisplay : MonoBehaviour
{
    public Text nomePlayerUI; // Se estiver usando TextMeshPro
    // public Text nameText; // Se estiver usando UI Text

    public string nomePlayer;

    private void Start()
    {

        nomePlayer = PhotonNetwork.NickName;
        
        // Defina o nome do jogador
        if (nomePlayerUI.text == "")
        {
            nomePlayerUI.text = nomePlayer;
        }
    }

    private void Update()
    {
        // Ajuste a posição do texto para estar acima da cabeça do jogador
        if (nomePlayerUI != null)
        {
            // A posição do texto pode precisar ser ajustada dependendo da câmera e da escala
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2);
            nomePlayerUI.transform.position = screenPosition;
        }
    }
}
