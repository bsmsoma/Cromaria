using UnityEngine;
using TMPro;

public class ContadorOrbes : MonoBehaviour
{
    public static ContadorOrbes Instancia;

    public int orbesNecessarias = 5;
    public TextMeshProUGUI textoContador;

    private int orbesColetadas = 0;

    public bool TudoColetado
    {
        get
        {
            return orbesColetadas >= orbesNecessarias;
        }
    }

    void Awake()
    {
        Instancia = this;
    }

    void Start()
    {
        AtualizarTexto();
    }

    public void AdicionarOrbe()
    {
        orbesColetadas++;
        AtualizarTexto();
    }

    void AtualizarTexto()
    {
        if (textoContador != null)
        {
            textoContador.text = $"{orbesColetadas} / {orbesNecessarias}";
        }
    }
}