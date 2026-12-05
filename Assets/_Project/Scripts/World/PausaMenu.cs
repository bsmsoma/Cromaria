using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu de pausa: ESC abre/fecha. A interface é criada por código, então basta este
// componente em um objeto da cena (feito pelo AddPausaMenu no Editor).
public class PausaMenu : MonoBehaviour
{
    [Header("Cenas")]
    public string cenaMenuInicial = "Menu";

    private GameObject raiz;
    private bool pausado;
    private VidaJogador vida;

    void Awake()
    {
        vida = FindFirstObjectByType<VidaJogador>();
        ConstruirUI();
        raiz.SetActive(false);
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null || !teclado.escapeKey.wasPressedThisFrame) return;

        if (pausado)
        {
            Continuar();
        }
        else if (PodePausar())
        {
            Pausar();
        }
    }

    // Não abre o pause se o Game Over já estiver na tela.
    bool PodePausar()
    {
        return !(vida != null && vida.painelGameOver != null && vida.painelGameOver.activeSelf);
    }

    void Pausar()
    {
        pausado = true;
        raiz.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continuar()
    {
        pausado = false;
        raiz.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ReiniciarFase()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrMenuInicial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(cenaMenuInicial);
    }

    // ---------- Construção da interface ----------

    void ConstruirUI()
    {
        raiz = new GameObject("CanvasPausa");
        raiz.transform.SetParent(transform, false);

        Canvas canvas = raiz.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        CanvasScaler scaler = raiz.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        raiz.AddComponent<GraphicRaycaster>();

        // Fundo escurecido, cobre a tela inteira
        Image fundo = CriarImagem("Fundo", raiz.transform, new Color(0f, 0f, 0f, 0.7f));
        Esticar((RectTransform)fundo.transform);

        // Painel escuro: o texto branco fica legível
        Image painel = CriarImagem("Painel", raiz.transform, new Color(0.10f, 0.10f, 0.14f, 0.97f));
        ((RectTransform)painel.transform).sizeDelta = new Vector2(640, 760);

        CriarTexto("Titulo", painel.transform, "PAUSA", 72, new Vector2(0, 320), new Vector2(560, 100));

        // Instruções dos controles (amarelo para destacar no fundo escuro)
        TextMeshProUGUI instrucoes = CriarTexto("Instrucoes", painel.transform,
            "Movimento: W A S D ou setas\n" +
            "Atirar: clique esquerdo do mouse\n" +
            "Trocar tinta: 1 Vermelho, 2 Verde, 3 Azul\n" +
            "Pausar: ESC",
            30, new Vector2(0, 130), new Vector2(580, 260));
        instrucoes.color = new Color(1f, 0.92f, 0.4f, 1f);

        CriarBotao("BotaoContinuar", painel.transform, "Continuar", new Vector2(0, -40), Continuar);
        CriarBotao("BotaoReiniciar", painel.transform, "Reiniciar Fase", new Vector2(0, -140), ReiniciarFase);
        CriarBotao("BotaoMenu", painel.transform, "Menu Inicial", new Vector2(0, -240), IrMenuInicial);
        CriarTexto("Dica", painel.transform, "Pressione ESC para continuar", 26, new Vector2(0, -340), new Vector2(560, 50));

        GarantirEventSystem();
    }

    static Image CriarImagem(string nome, Transform pai, Color cor)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        Image img = go.AddComponent<Image>();
        img.color = cor;
        return img;
    }

    static TextMeshProUGUI CriarTexto(string nome, Transform pai, string texto, float tamanho, Vector2 posicao, Vector2 tamanhoCaixa)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        t.text = texto;
        t.fontSize = tamanho;
        t.alignment = TextAlignmentOptions.Center;
        t.color = Color.white;
        RectTransform rt = (RectTransform)go.transform;
        rt.sizeDelta = tamanhoCaixa;
        rt.anchoredPosition = posicao;
        return t;
    }

    static void CriarBotao(string nome, Transform pai, string texto, Vector2 posicao, Action acao)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform));
        go.transform.SetParent(pai, false);

        Image img = go.AddComponent<Image>();
        img.color = new Color(0.22f, 0.22f, 0.30f, 1f);

        Button botao = go.AddComponent<Button>();
        botao.targetGraphic = img;
        ColorBlock cores = botao.colors;
        cores.highlightedColor = new Color(0.36f, 0.36f, 0.50f, 1f);
        cores.pressedColor = new Color(0.14f, 0.14f, 0.20f, 1f);
        cores.selectedColor = cores.highlightedColor;
        botao.colors = cores;
        botao.onClick.AddListener(() => acao());

        RectTransform rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(440, 80);
        rt.anchoredPosition = posicao;

        CriarTexto("Texto", go.transform, texto, 40, Vector2.zero, new Vector2(440, 80));
    }

    static void Esticar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void GarantirEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }
}
