using UnityEngine;
using UnityEngine.SceneManagement;

public class loadSync : MonoBehaviour
{
    public void Jogar()
    {
        SceneManager.LoadScene("Level1");
    }

    public void Sair()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
    public void VoltarMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}