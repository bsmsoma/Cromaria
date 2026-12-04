using System.Collections;
using UnityEngine;

// Monstro de tinta: patrulha, causa dano por contato (via VidaJogador, tag "Enemy")
// e só toma dano de projéteis da mesma cor que ele.
[RequireComponent(typeof(Rigidbody2D))]
public class Inimigo : MonoBehaviour
{
    [Header("Cor")]
    public InkColor cor = InkColor.Vermelho;

    [Header("Vida")]
    public int vidaMaxima = 3;
    private int vidaAtual;

    [Header("Patrulha")]
    [Tooltip("Pontos visitados em sequência. Se vazio, vai e volta usando o deslocamento abaixo.")]
    public Transform[] pontosPatrulha;
    [Tooltip("Usado quando não há pontos: vai da posição inicial até inicial + deslocamento e volta.")]
    public Vector2 deslocamentoPatrulha = new Vector2(3f, 0f);
    public float velocidade = 2f;
    public float esperaNosPontos = 0.5f;

    [Header("Drop")]
    public GameObject orbePrefab;

    [Header("Audio")]
    public AudioClip somMorte;

    [Header("Feedback")]
    public float duracaoPiscar = 0.1f;

    private Rigidbody2D fisica;
    private SpriteRenderer spriteRenderer;
    private Vector2[] rota;
    private int indiceAlvo;
    private float esperarAte;
    private bool morreu;

    private Transform alvoPlayer;

    void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        fisica.bodyType = RigidbodyType2D.Kinematic;
        fisica.gravityScale = 0f;
        fisica.freezeRotation = true;

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (!CompareTag("Enemy"))
        {
            Debug.LogWarning($"Inimigo '{name}' está sem a tag Enemy; o player não vai tomar dano dele.");
        }
        if (orbePrefab == null)
        {
            // GDD 3.3: todo monstro dropa 1 orbe obrigatoriamente
            Debug.LogWarning($"Inimigo '{name}' está sem orbePrefab; a fase não vai poder ser concluída.");
        }
    }

    void Start()
    {
        vidaAtual = vidaMaxima;
        AplicarCor();
        MontarRota();

        GameObject jogador = GameObject.FindWithTag("Player");

        if (jogador != null)
        {
            alvoPlayer = jogador.transform;
        }
        else
        {
            Debug.LogWarning($"Inimigo '{name}' não encontrou nenhum objeto com a tag Player.");
        }
    }

    void OnValidate()
    {
        // Atualiza a cor no editor ao trocar no Inspector
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        AplicarCor();
    }

    void AplicarCor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = RegrasTinta.ParaCorUnity(cor);
        }
    }

    void MontarRota()
    {
        Vector2 inicio = fisica.position;

        if (pontosPatrulha != null && pontosPatrulha.Length > 0)
        {
            rota = new Vector2[pontosPatrulha.Length];
            for (int i = 0; i < pontosPatrulha.Length; i++)
            {
                rota[i] = pontosPatrulha[i] != null ? (Vector2)pontosPatrulha[i].position : inicio;
            }
        }
        else if (deslocamentoPatrulha != Vector2.zero)
        {
            rota = new[] { inicio + deslocamentoPatrulha, inicio };
        }
        else
        {
            rota = new Vector2[0]; // parado
        }

        indiceAlvo = 0;
    }

    void FixedUpdate()
    {
        if (morreu) return;
        if (alvoPlayer == null) return;

        Vector2 novaPosicao = Vector2.MoveTowards(fisica.position, alvoPlayer.position, velocidade * Time.fixedDeltaTime);
        fisica.MovePosition(novaPosicao);
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (morreu) return;

        Projetil projetil = outro.GetComponent<Projetil>();
        if (projetil == null) return;

        if (RegrasTinta.Vence(projetil.corTinta, cor))
        {
            TomarDano(1);
        }
        else
        {
            // Cor errada: só um feedback de que não funcionou
            StartCoroutine(Piscar(Color.gray));
        }
    }

    public void TomarDano(int quantidade)
    {
        if (morreu) return;

        vidaAtual -= quantidade;
        if (vidaAtual <= 0)
        {
            Morrer();
        }
        else
        {
            StartCoroutine(Piscar(Color.white));
        }
    }

    IEnumerator Piscar(Color corPiscar)
    {
        if (spriteRenderer == null) yield break;

        spriteRenderer.color = corPiscar;
        yield return new WaitForSeconds(duracaoPiscar);
        if (!morreu) AplicarCor();
    }

    void Morrer()
    {
        morreu = true;

        if (orbePrefab != null)
        {
            Instantiate(orbePrefab, transform.position, Quaternion.identity);
        }

        if (somMorte != null && Camera.main != null)
        {
            AudioSource.PlayClipAtPoint(somMorte, Camera.main.transform.position);
        }

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        // Mostra a rota de patrulha no editor
        Gizmos.color = RegrasTinta.ParaCorUnity(cor);
        Vector3 inicio = transform.position;

        if (pontosPatrulha != null && pontosPatrulha.Length > 0)
        {
            Vector3 anterior = pontosPatrulha[pontosPatrulha.Length - 1] != null
                ? pontosPatrulha[pontosPatrulha.Length - 1].position
                : transform.position;
            foreach (Transform p in pontosPatrulha)
            {
                if (p == null) continue;
                Gizmos.DrawLine(anterior, p.position);
                Gizmos.DrawWireSphere(p.position, 0.15f);
                anterior = p.position;
            }
        }
        else if (!Application.isPlaying)
        {
            Gizmos.DrawLine(inicio, inicio + (Vector3)deslocamentoPatrulha);
            Gizmos.DrawWireSphere(inicio + (Vector3)deslocamentoPatrulha, 0.15f);
        }
    }
}
