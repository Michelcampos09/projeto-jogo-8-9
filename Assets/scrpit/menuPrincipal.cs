using UnityEngine;

public class menuPrincipal : MonoBehaviour
{
    public GameObject painelControles;

    public void AbrirControles()
    {
        painelControles.SetActive(true);
    }

    public void FecharControles()
    {
        painelControles.SetActive(false);
    }
}