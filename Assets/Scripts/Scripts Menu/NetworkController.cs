using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UIElements;

public class NetworkController : MonoBehaviourPunCallbacks
{

    [Header("Player")]
    private string playerNome;
    public GameObject myPlayer;
    public Transform spawnPoint;    // Local de spawn do player na cena
    public Text nomePlayerCanva;

    [Header("Sala")]
    public Text nomeSalaCanva;
    private string nomeSala;

    void Start()
    {
        PhotonNetwork.AuthValues = new AuthenticationValues(Guid.NewGuid().ToString());
        // Garante um UserId único para cada jogador
        string userId = GenerateUniqueUserId();
        PhotonNetwork.AuthValues = new AuthenticationValues(userId);

        PhotonNetwork.ConnectUsingSettings();

        // Recupera os valores salvos no PlayerPrefs
        playerNome = PlayerPrefs.GetString("nomePlayer", "PlayerDefault");
        nomeSala = PlayerPrefs.GetString("nomeSala", "SalaDefault");

        // Atualiza o texto no Canvas com o nome da sala
        nomeSalaCanva.text = "SALA: " + nomeSala;

        // Atualiza o texto no Canvas com o nome do player
        nomePlayerCanva.text = "NOME: " + playerNome;
    }

    private string GenerateUniqueUserId()
    {
        string userId = Guid.NewGuid().ToString();
        Debug.Log("Generated UserId: " + userId);
        return userId;
    }

    public override void OnConnected()
    {
        Debug.Log("OnConnected");
    }

    public void CriarouEntrarSala()
    {
        // Define o nome do jogador, usando playerNome salvo
        if (!string.IsNullOrEmpty(playerNome))
        {
            PhotonNetwork.NickName = playerNome;
        }
        else
        {
            Debug.LogError("O nome do jogador não pode ser vazio");
            return;
        }

        // Verifica se o nome da sala é válido
        if (string.IsNullOrEmpty(nomeSala))
        {
            Debug.LogError("O nome da sala não pode ser vazio");
            return;
        }

        // Cria ou entra na sala com o nome especificado
        RoomOptions roomOptions = new RoomOptions() { MaxPlayers = 20 };
        PhotonNetwork.JoinOrCreateRoom(nomeSala, roomOptions, TypedLobby.Default);
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("OnConnectedToMaster");
        Debug.Log("Conectado ao Master com UserId: " + PhotonNetwork.AuthValues.UserId);
        Debug.Log("Servidor: " + PhotonNetwork.CloudRegion + " Ping: " + PhotonNetwork.GetPing());

        CriarouEntrarSala();
    }

    public override void OnCreatedRoom()
    {
        Debug.Log("OnCreatedRoom");
        Debug.Log("Nome Sala: " + PhotonNetwork.CurrentRoom.Name);
        //Debug.Log("Nome Jogador: " + PhotonNetwork.NickName);
        //Debug.Log("Players na sala: " + PhotonNetwork.CurrentRoom.PlayerCount);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("OnJoinedRoom");
        Debug.Log("Nome Sala: " + PhotonNetwork.CurrentRoom.Name);
        Debug.Log("Nome Jogador: " + PhotonNetwork.NickName);
        Debug.Log("Players na sala: " + PhotonNetwork.CurrentRoom.PlayerCount);

        // Verificar a existência de uma instância existente
        var existingPlayers = GameObject.FindGameObjectsWithTag("Player");
        if (existingPlayers.Length > 0)
        {
            Debug.Log("Instâncias existentes encontradas. Limpando...");
            foreach (var player in existingPlayers)
            {
                PhotonNetwork.Destroy(player);
            }
        }


        //Instantiate(myPlayer, spawnPoint.position, spawnPoint.rotation);
        PhotonNetwork.Instantiate("playerPrefab", spawnPoint.position, Quaternion.identity);

        //Debug.Log("Instanciando jogador: " + myPlayer.GetComponent<PhotonView>().Owner.NickName);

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