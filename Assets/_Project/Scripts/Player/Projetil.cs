using UnityEngine;

public class Projetil : MonoBehaviour
{
    public float velocidade = 10f;
    public float tempoDeVida = 2f;

    // O Dev B vai ler essa variável quando o projétil acertar o monstro!
    public InkColor corTinta;

    private Rigidbody2D fisica;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Configurar(Vector2 direcao, InkColor cor)
    {
        corTinta = cor;

        if (spriteRenderer != null)
        {
            spriteRenderer.color = RegrasTinta.ParaCorUnity(cor);
        }

        if (fisica != null)
        {
            fisica.linearVelocity = direcao.normalized * velocidade;
        }

        Destroy(gameObject, tempoDeVida);
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.gameObject.tag == "Wall")
        {
            Destroy(gameObject);
        }
        else if (colisao.gameObject.tag == "Enemy")
        {
            // Pequeno atraso de 0.02s para garantir que o script do monstro (Dev B)
            // consiga ler a corTinta antes do projétil sumir.
            Destroy(gameObject, 0.02f);
        }
    }
}