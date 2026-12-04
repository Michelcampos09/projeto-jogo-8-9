using UnityEngine;
using TMPro;

public class TriggerExemplo : MonoBehaviour
{
    public static int moedas = 0;

    void Awake()
    {
        moedas = 0;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            moedas++;
            GameObject.Find("TextoMoedas").GetComponent<TextMeshProUGUI>().text = "Moedas: " + moedas;
            Destroy(gameObject);
        }
    }
}