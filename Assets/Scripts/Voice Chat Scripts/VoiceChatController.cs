using UnityEngine;
using Photon.Pun;
using Photon.Voice.Unity;
using Photon.Voice.PUN;
using System;

public class VoiceChatController : MonoBehaviourPun
{
    private Recorder recorder;
    private PunVoiceClient voiceClient;

    void Start()
    {

        // Encontra o componente Recorder no prefab do jogador
        recorder = GetComponent<Recorder>();

        voiceClient = PunVoiceClient.Instance;

        // Garantir que o UserId seja único para cada instância do jogador
        string uniqueUserId = System.Guid.NewGuid().ToString();
        voiceClient.Client.UserId = uniqueUserId;

        // Conectando ao Photon Voice
        if (!voiceClient.ConnectUsingSettings())
        {
            Debug.LogError("Failed to connect Photon Voice using settings.");
        }

        if (recorder == null)
        {
            Debug.LogError("Recorder não encontrado no jogador.");
            return;
        }

        // Desativa a gravação inicialmente
        recorder.TransmitEnabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Habilita a transmissão do microfone
            recorder.TransmitEnabled = true;
            Debug.Log("Microfone ativado");
        }

        if (Input.GetKeyUp(KeyCode.F))
        {
            // Desabilita a transmissão do microfone
            recorder.TransmitEnabled = false;
            Debug.Log("Microfone desativado");
        }
    }

    

}
