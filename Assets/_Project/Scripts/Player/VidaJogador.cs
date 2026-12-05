using UnityEngine;
using UnityEngine.SceneManagement;

public class VidaJogador : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 3;
    public int vidaAtual;

    [Header("Dano e Invencibilidade")]
    public float tempoInvencivel = 1f;
    private float proximoDano = 0f;
    private SpriteRenderer spriteRenderer;

    [Header("Game Over")]
    public GameObject painelGameOver;
    private bool morreu = false;

    void Awake()
    {
        // Se esqueceu de arrastar no Inspector, procura o painel pelo nome em toda a cena.
        // (Não usar FindFirstObjectByType<Canvas>: a cena tem mais de um Canvas e o errado podia ser pego.)
        if (painelGameOver == null)
        {
            Transform[] todos = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Transform t in todos)
            {
                if (t.name == "PainelGameOver")
                {
                    painelGameOver = t.gameObject;
                    break;
                }
            }
        }

        // Começa escondido, já no Awake, para não aparecer nem por um frame
        if (painelGameOver != null)
        {
            painelGameOver.SetActive(false);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;
        vidaAtual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(false);
        }
        else
        {
            Debug.LogWarning("VidaJogador: PainelGameOver não foi atribuído e não foi encontrado no Canvas!");
        }
    }

    public void TomarDano(int quantidade)
    {
        if (morreu) return;
        if (Time.time < proximoDano) return;

        proximoDano = Time.time + tempoInvencivel;
        vidaAtual -= quantidade;
        if (vidaAtual < 0) vidaAtual = 0;

        Debug.Log($"[VidaJogador] Tomou {quantidade} de dano! Vida restante: {vidaAtual}");

        // Pisca vermelho igual ao script do professor
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1, 0, 0, 1);
            Invoke("FimDano", 0.25f);
        }

        if (vidaAtual <= 0)
        {
            Morrer();
        }
    }

    void FimDano()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1, 1, 1, 1);
        }
    }

    void Morrer()
    {
        morreu = true;
        Time.timeScale = 0f;
        Debug.Log("[VidaJogador] GAME OVER! O jogador morreu.");

        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true);
        }
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Funciona tanto se o monstro do Dev B for colisor sólido quanto Is Trigger
    void OnCollisionStay2D(Collision2D colisao)
    {
        if (colisao.gameObject.tag == "Enemy")
        {
            TomarDano(1);
        }
    }

    void OnTriggerStay2D(Collider2D colisao)
    {
        if (colisao.gameObject.tag == "Enemy")
        {
            TomarDano(1);
        }
    }
}