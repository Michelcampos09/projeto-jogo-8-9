using UnityEngine;
using UnityEngine.SceneManagement;

public class Bandeira : MonoBehaviour
{
    public string proximaCena = "Level2";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(proximaCena);
        }
    }
}