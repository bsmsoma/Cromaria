using UnityEngine;

public class EfeitoCorMundo : MonoBehaviour
{
    public SpriteRenderer[] alvos;
    public Color corFinal = new Color(0.45f, 0.75f, 0.95f, 1f);
    public float duracao = 2f;

    private Color[] coresIniciais;
    private bool ativado = false;
    private float tempo = 0f;

    void Start()
    {
        coresIniciais = new Color[alvos.Length];

        for (int i = 0; i < alvos.Length; i++)
        {
            coresIniciais[i] = alvos[i].color;
        }
    }

    void Update()
    {
        if (!ativado)
        {
            if (ContadorOrbes.Instancia != null && ContadorOrbes.Instancia.TudoColetado)
            {
                ativado = true;
            }

            return;
        }

        if (tempo >= duracao) return;

        tempo += Time.deltaTime;
        float t = Mathf.Clamp01(tempo / duracao);

        for (int i = 0; i < alvos.Length; i++)
        {
            alvos[i].color = Color.Lerp(coresIniciais[i], corFinal, t);
        }
    }
}