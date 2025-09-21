using UnityEngine;
using UnityEngine.UI;

public class Captura : MonoBehaviour
{

    [Header("Player")]
    public InputField playerNome;
    private string playerNomeTemp;
    private string playerNomeSalva;
    //public GameObject myPlayer;

    [Header("Sala")]
    public InputField nomeSala;
    private string nomeSalaTemp;
    private string nomeSalaSalva;

    // Start is called before the first frame update
    void Start()
    {
        playerNomeTemp = "Player" + Random.Range(1000, 10000);
        nomeSalaTemp = "Sala " + Random.Range(1000, 10000);
    }

    public void CapturaDados()
    {

        if (string.IsNullOrEmpty(playerNome.text))
        {
            playerNome.text = playerNomeTemp; // Se o campo estiver vazio, defina um valor padrão
        }
        playerNomeSalva = playerNome.text;

        if (string.IsNullOrEmpty(nomeSala.text))
        {
            nomeSala.text = nomeSalaTemp; // Se o campo estiver vazio, defina um valor padrão
        }
        nomeSalaSalva = nomeSala.text;

        // Salvando os dados
        PlayerPrefs.SetString("nomeSala", nomeSalaSalva);
        PlayerPrefs.SetString("nomePlayer", playerNomeSalva);
        PlayerPrefs.Save();

        Debug.Log("Dados salvos: Nome da Sala - " + nomeSalaSalva + ", Nome do Jogador - " + playerNomeSalva);
    }
}
