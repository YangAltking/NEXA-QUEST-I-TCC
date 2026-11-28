using UnityEngine;
using UnityEngine.UI;

public class SeletorSkinMenu1 : MonoBehaviour
{
    [Header("Painel do Menu de Skins")]
    [Tooltip("Arraste aqui o objeto do Painel de Skins inteiro para poder abrir e fechar.")]
    public GameObject painelSkins;

    [Header("Botões das Skins")]
    public Button botaoSkinComum;
    public Button botaoSkinDourada;

    [Header("Brilho / Borda de Seleção")]
    public Color corBordaBrilhante = new Color(1f, 0.85f, 0.2f, 1f); // Dourado/Amarelo brilhante
    public Vector2 espessuraBorda = new Vector2(6f, 6f);

    [Header("Cadeado em cima da Skin Dourada")]
    [Tooltip("Arraste aqui o objeto do Cadeado que fica por cima do botão da Skin Dourada.")]
    public GameObject cadeadoSkinDourada;

    [Header("Chaves Necessárias para Desbloquear (100% do Jogo)")]
    public string[] chavesObrigatorias = new string[]
    {
        "Mundo4Concluido",
        "Mundo3Concluido",
        "Mundo2Concluido",
        "TutorialConcluido"
    };

    private const string CHAVE_SKIN_ESCOLHIDA = "SkinSelecionada"; // 0 = Comum, 1 = Dourada
    private Outline bordaComum;
    private Outline bordaDourada;

    void Awake()
    {
        ConfigurarBordas();
    }

    void OnEnable()
    {
        ConfigurarBordas();
        AtualizarEstadoSkins();
    }

    private void ConfigurarBordas()
    {
        if (botaoSkinComum != null)
        {
            bordaComum = botaoSkinComum.GetComponent<Outline>();
            if (bordaComum == null)
                bordaComum = botaoSkinComum.gameObject.AddComponent<Outline>();

            bordaComum.effectColor = corBordaBrilhante;
            bordaComum.effectDistance = espessuraBorda;
        }

        if (botaoSkinDourada != null)
        {
            bordaDourada = botaoSkinDourada.GetComponent<Outline>();
            if (bordaDourada == null)
                bordaDourada = botaoSkinDourada.gameObject.AddComponent<Outline>();

            bordaDourada.effectColor = corBordaBrilhante;
            bordaDourada.effectDistance = espessuraBorda;
        }
    }

    public void AtualizarEstadoSkins()
    {
        bool desbloqueada = VerificarJogoZerado();

        if (botaoSkinDourada != null)
            botaoSkinDourada.interactable = desbloqueada;

        if (cadeadoSkinDourada != null)
            cadeadoSkinDourada.SetActive(!desbloqueada);

        int skinAtual = PlayerPrefs.GetInt(CHAVE_SKIN_ESCOLHIDA, 0);
        if (skinAtual == 1 && !desbloqueada)
        {
            skinAtual = 0;
            PlayerPrefs.SetInt(CHAVE_SKIN_ESCOLHIDA, 0);
            PlayerPrefs.Save();
        }

        AtualizarBrilhoSelecao(skinAtual);
    }

    private void AtualizarBrilhoSelecao(int skinAtual)
    {
        if (bordaComum != null)
            bordaComum.enabled = (skinAtual == 0);

        if (bordaDourada != null)
            bordaDourada.enabled = (skinAtual == 1);
    }

    public bool VerificarJogoZerado()
    {
        foreach (string chave in chavesObrigatorias)
        {
            if (PlayerPrefs.GetInt(chave, 0) != 1)
                return false;
        }
        return true;
    }

    // Ligar no OnClick do botão Skin Comum
    public void SelecionarSkinComum()
    {
        PlayerPrefs.SetInt(CHAVE_SKIN_ESCOLHIDA, 0);
        PlayerPrefs.Save();
        AtualizarBrilhoSelecao(0);
    }

    // Ligar no OnClick do botão Skin Dourada
    public void SelecionarSkinDourada()
    {
        if (!VerificarJogoZerado()) return;

        PlayerPrefs.SetInt(CHAVE_SKIN_ESCOLHIDA, 1);
        PlayerPrefs.Save();
        AtualizarBrilhoSelecao(1);
    }

    // Ligar no OnClick do botão que ABRE o menu de skins
    public void AbrirMenuSkins()
    {
        if (painelSkins != null)
            painelSkins.SetActive(true);

        AtualizarEstadoSkins();
    }

    // Ligar no OnClick do botão de SAÍDA (X / Voltar) do menu de skins
    public void FecharMenuSkins()
    {
        if (painelSkins != null)
            painelSkins.SetActive(false);
    }
}