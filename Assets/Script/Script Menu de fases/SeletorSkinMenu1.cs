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

    [Header("Cadeado em cima da Skin Dourada")]
    [Tooltip("Arraste aqui o objeto do Cadeado que fica por cima do botão da Skin Dourada.")]
    public GameObject cadeadoSkinDourada;

    [Header("Chaves Necessárias para Desbloquear (100% do Jogo)")]
    public string[] chavesObrigatorias = new string[]
    {
        "Tutorial1Concluido",
        "Tutorial2Concluido",
        "Tutorial3Concluido",
        "Mundo1Concluido",
        "Mundo2Concluido",
        "Mundo3Concluido",
        "Mundo4Concluido"
    };

    private const string CHAVE_SKIN_ESCOLHIDA = "SkinSelecionada"; // 0 = Comum, 1 = Dourada

    void OnEnable()
    {
        AtualizarEstadoSkins();
    }

    public void AtualizarEstadoSkins()
    {
        bool desbloqueada = VerificarJogoZerado();

        if (botaoSkinDourada != null)
            botaoSkinDourada.interactable = desbloqueada;

        if (cadeadoSkinDourada != null)
            cadeadoSkinDourada.SetActive(!desbloqueada);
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
    }

    // Ligar no OnClick do botão Skin Dourada
    public void SelecionarSkinDourada()
    {
        if (!VerificarJogoZerado()) return;

        PlayerPrefs.SetInt(CHAVE_SKIN_ESCOLHIDA, 1);
        PlayerPrefs.Save();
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

