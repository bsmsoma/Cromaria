using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    public string proximaCena;
    public Color corInativo = new Color(0.3f, 0.3f, 0.3f, 1f);
    public Color corAtivo = Color.white;
    public AudioClip somAtivacao;

    private bool ativo = false;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        DefinirAtivo(false);
    }

    void Update()
    {
        if (ativo) return;
        if (ContadorOrbes.Instancia == null) return;

        if (ContadorOrbes.Instancia.TudoColetado)
        {
            DefinirAtivo(true);
        }
    }

    void DefinirAtivo(bool valor)
    {
        ativo = valor;

        if (ativo)
        {
            spriteRenderer.color = corAtivo;

            if (somAtivacao != null && Camera.main != null)
            {
                AudioSource.PlayClipAtPoint(somAtivacao, Camera.main.transform.position);
            }
        }
        else
        {
            spriteRenderer.color = corInativo;
        }
    }

    void OnTriggerEnter2D(Collider2D outro)
    {
        if (!ativo) return;
        if (!outro.CompareTag("Player")) return;

        SceneManager.LoadScene(proximaCena);
    }
}