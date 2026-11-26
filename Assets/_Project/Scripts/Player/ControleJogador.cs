using UnityEngine;
using UnityEngine.InputSystem;

public class ControleJogador : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidade = 5f;
    public Rigidbody2D fisica;
    private Vector2 direcao;
    public Vector2 UltimaDirecao { get; private set; } = Vector2.down;

    [Header("Tinta Atual")]
    public SpriteRenderer indicadorTinta;
    public InkColor TintaAtual { get; private set; } = InkColor.Vermelho;

    [Header("Ataque")]
    public GameObject projetilPrefab;
    public float tempoEntreTiros = 0.3f;
    public float distanciaSpawnTiro = 0.6f;
    private float proximoTiro = 0f;

    [Header("Áudio (Opcional por enquanto)")]
    public AudioSource audioSource;
    public AudioClip somAtaque;

    void Start()
    {
        fisica = GetComponent<Rigidbody2D>();
        TrocarTinta(InkColor.Vermelho);
    }

    void Update()
    {
        fisica.linearVelocity = direcao * velocidade;

        if (direcao != Vector2.zero)
        {
            UltimaDirecao = direcao;
        }

        LerTrocaDeTinta();
    }

    public void OnMove(InputAction.CallbackContext input)
    {
        Vector2 entrada = input.ReadValue<Vector2>();

        // Trava em 4 direções puras (sem diagonal), como pede o GDD
        if (entrada.x != 0f)
        {
            entrada.y = 0f;
        }

        direcao = entrada;
    }

    // Chamado pelo Player Input (Events -> Player -> Attack)
    public void OnAttack(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            Atirar();
        }
    }

    void Atirar()
    {
        if (Time.time < proximoTiro) return;
        if (projetilPrefab == null) return;

        proximoTiro = Time.time + tempoEntreTiros;

        Vector3 posicaoSpawn = transform.position + (Vector3)(UltimaDirecao * distanciaSpawnTiro);
        GameObject novoTiro = Instantiate(projetilPrefab, posicaoSpawn, Quaternion.identity);

        Projetil scriptProjetil = novoTiro.GetComponent<Projetil>();
        if (scriptProjetil != null)
        {
            scriptProjetil.Configurar(UltimaDirecao, TintaAtual);
        }

        if (audioSource != null && somAtaque != null)
        {
            audioSource.PlayOneShot(somAtaque);
        }
    }

    void LerTrocaDeTinta()
    {
        var teclado = Keyboard.current;
        if (teclado == null) return;

        if (teclado.digit1Key.wasPressedThisFrame) TrocarTinta(InkColor.Vermelho);
        else if (teclado.digit2Key.wasPressedThisFrame) TrocarTinta(InkColor.Verde);
        else if (teclado.digit3Key.wasPressedThisFrame) TrocarTinta(InkColor.Azul);
    }

    void TrocarTinta(InkColor novaTinta)
    {
        TintaAtual = novaTinta;

        if (indicadorTinta != null)
        {
            indicadorTinta.color = RegrasTinta.ParaCorUnity(novaTinta);
        }
    }
}