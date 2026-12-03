using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    public string cenaInicial = "Fase1";

    public void Jogar()
    {
        SceneManager.LoadScene(cenaInicial);
    }
}