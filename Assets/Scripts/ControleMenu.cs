using UnityEngine;

//Quem controla as cenas
using UnityEngine.SceneManagement;

public class ControleMenu : MonoBehaviour
{
    public void ChamaCena(string nome)
    {
        SceneManager.LoadScene(nome);
    }
}
