using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;

public class NetworkControllerCriaEntra : MonoBehaviourPunCallbacks
{
    //[Header("GO")]
    //public GameObject criarSala;

    [Header("Player")]
    public InputField playerNome;
    private string playerNomeTemp;
    public GameObject myPlayer;

    [Header("Sala")]
    public InputField nomeSala;
    private string nomeSalaTemp;

    void Start()
    {
        playerNomeTemp = "Player" + Random.Range(1000, 10000);
        nomeSalaTemp = "Sala " + Random.Range(1000, 10000);
    }

    public void CriarSala()
    {
        if (!PhotonNetwork.IsConnected)
        {
            // Inicia a conexão ao Photon
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            // Se já está conectado, cria a sala
            CriarSalaNoPhoton();
        }
    }

    void CriarSalaNoPhoton()
    {
        if (!string.IsNullOrEmpty(playerNome.text))
        {
            PhotonNetwork.NickName = playerNome.text;
        }
        else
        {
            PhotonNetwork.NickName = playerNomeTemp;
        }

        nomeSalaTemp = nomeSala.text.Trim();

        if (string.IsNullOrEmpty(nomeSalaTemp))
        {
            Debug.LogError("O nome da sala não pode ser vazio");
            return;
        }

        RoomOptions roomOptions = new RoomOptions() { MaxPlayers = 20 };

        if (PhotonNetwork.IsConnectedAndReady)
        {
            PhotonNetwork.JoinOrCreateRoom(nomeSalaTemp, roomOptions, TypedLobby.Default);
        }
        else
        {
            Debug.LogError("Não está conectado ao Photon");
        }
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("OnConnectedToMaster");

        // Tenta criar a sala agora que estamos conectados
        CriarSalaNoPhoton();
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("OnCreatedRoom");
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("OnJoinedRoom");
        Debug.Log("Nome Sala: " + PhotonNetwork.CurrentRoom.Name);
        Debug.Log("Nome Jogador: " + PhotonNetwork.NickName);
        Debug.Log("Players na sala: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to create room: " + message);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("OnDisconnected: " + cause);
    }
}
