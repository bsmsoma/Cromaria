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

    void Awake()
    {
        // Se esqueceu de arrastar no Inspector, busca automaticamente na cena
        if (controleJogador == null) controleJogador = FindFirstObjectByType<ControleJogador>();
        if (vidaJogador == null) vidaJogador = FindFirstObjectByType<VidaJogador>();

        if (textoVida == null)
        {
            Transform t = transform.Find("TextoVida");
            if (t != null) textoVida = t.GetComponent<TMP_Text>();
        }

        if (iconeTinta == null)
        {
            Transform t = transform.Find("IconeTinta");
            if (t != null) iconeTinta = t.GetComponent<Image>();
        }

        if (textoTinta == null)
        {
            Transform t = transform.Find("TextoTinta");
            if (t != null) textoTinta = t.GetComponent<TMP_Text>();
        }
    }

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