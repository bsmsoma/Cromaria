using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDJogador : MonoBehaviour
{
    [Header("Referências do Jogador")]
    public ControleJogador controleJogador;
    public VidaJogador vidaJogador;

    [Header("Elementos da HUD")]
    public TMP_Text textoVida;
    public Image iconeTinta;
    public TMP_Text textoTinta;

    void Update()
    {
        if (vidaJogador != null && textoVida != null)
        {
            textoVida.text = "Vida: " + vidaJogador.vidaAtual + " / " + vidaJogador.vidaMaxima;
        }

        if (controleJogador != null)
        {
            if (iconeTinta != null)
            {
                iconeTinta.color = RegrasTinta.ParaCorUnity(controleJogador.TintaAtual);
            }

            if (textoTinta != null)
            {
                textoTinta.text = "Tinta: " + controleJogador.TintaAtual;
            }
        }
    }
}