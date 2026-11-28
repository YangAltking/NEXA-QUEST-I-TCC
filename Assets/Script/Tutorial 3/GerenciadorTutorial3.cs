using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class DadosNoticiaTutorial3
{
    [Header("Lado Esquerdo: Fonte Oficial do Governo")]
    public string tituloFonteOficial;
    [TextArea(4, 8)]
    public string textoFonteOficial;
    public Sprite imagemFonteOficial;

    [Header("Lado Direito: Notícia para Checar")]
    public string mancheteNoticia;
    [TextArea(4, 8)]
    public string corpoNoticia;
    public Sprite imagemNoticia;

    [Header("Gabarito")]
    [Tooltip("Marque TRUE se a notícia bate com a fonte oficial (Lançar). Desmarque (FALSE) se for falsa/distorcida (Mandar para Revisão).")]
    public bool noticiaVerdadeira = true;
}

public class GerenciadorTutorial3 : MonoBehaviour
{
    [Header("Bloqueio Durante Diálogo")]
    [Tooltip("Arraste o GameObject do Painel de Diálogo para cá.")]
    public GameObject painelDialogo;

    [Header("Lista de Notícias")]
    public List<DadosNoticiaTutorial3> listaNoticias;
    public bool embaralharOrdem = true;

    [Header("UI - Lado Esquerdo (Fonte Oficial)")]
    public TextMeshProUGUI textoTituloFonte;
    public TextMeshProUGUI textoCorpoFonte;
    public Image imagemFonteUI;

    [Header("UI - Lado Direito (Notícia)")]
    public TextMeshProUGUI textoMancheteNoticia;
    public TextMeshProUGUI textoCorpoNoticia;
    public Image imagemNoticiaUI;

    [Header("UI - Botões de Decisão")]
    public Button botaoLancar;
    public Button botaoRevisao;

    [Header("UI - Cronômetro, Progresso e Feedback")]
    public TextMeshProUGUI textoCronometro;
    public TextMeshProUGUI textoContadorNoticias;
    public TextMeshProUGUI textoFeedbackErro;
    public float tempoTotalSegundos = 240f;
    public float penalidadeErroSegundos = 45f;

    [Header("Fim do Desafio e Navegação")]
    public GameObject painelVitoria;
    public GameObject painelDerrota;
    public GameObject painelPause;
    public string nomeCenaMapa = "Mundo1";

    private List<DadosNoticiaTutorial3> filaNoticias;
    private DadosNoticiaTutorial3 noticiaAtual;
    private float tempoRestante;
    private int noticiasChecadas = 0;
    private int totalNoticias = 0;
    private bool jogoAtivo = true;

    private bool DialogoEstaAtivo => painelDialogo != null && painelDialogo.activeInHierarchy;

    void Start()
    {
        // Só libera o tempo se NÃO houver diálogo aberto na tela
        if (!DialogoEstaAtivo)
            Time.timeScale = 1f;

        tempoRestante = tempoTotalSegundos;
        totalNoticias = listaNoticias.Count;

        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (painelDerrota != null) painelDerrota.SetActive(false);
        if (painelPause != null) painelPause.SetActive(false);
        if (textoFeedbackErro != null) textoFeedbackErro.gameObject.SetActive(false);

        if (botaoLancar != null)
        {
            botaoLancar.onClick.RemoveAllListeners();
            botaoLancar.onClick.AddListener(() => AvaliarDecisao(true));
        }

        if (botaoRevisao != null)
        {
            botaoRevisao.onClick.RemoveAllListeners();
            botaoRevisao.onClick.AddListener(() => AvaliarDecisao(false));
        }

        PrepararFilaSemRepeticao();
        AtualizarUI();
        CarregarProximaNoticia();
    }

    void PrepararFilaSemRepeticao()
    {
        filaNoticias = new List<DadosNoticiaTutorial3>(listaNoticias);

        if (embaralharOrdem)
        {
            for (int i = filaNoticias.Count - 1; i > 0; i--)
            {
                int indiceAleatorio = Random.Range(0, i + 1);
                DadosNoticiaTutorial3 temp = filaNoticias[i];
                filaNoticias[i] = filaNoticias[indiceAleatorio];
                filaNoticias[indiceAleatorio] = temp;
            }
        }
    }

    void Update()
    {
        if (!jogoAtivo) return;

        bool bloqueado = DialogoEstaAtivo;
        if (botaoLancar != null) botaoLancar.interactable = !bloqueado;
        if (botaoRevisao != null) botaoRevisao.interactable = !bloqueado;

        if (bloqueado) return;

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            AtualizarUI();
            EncerrarJogo(false);
            return;
        }

        AtualizarUI();
    }

    void CarregarProximaNoticia()
    {
        if (filaNoticias.Count == 0)
        {
            EncerrarJogo(true);
            return;
        }

        if (textoFeedbackErro != null)
            textoFeedbackErro.gameObject.SetActive(false);

        noticiaAtual = filaNoticias[0];
        filaNoticias.RemoveAt(0);

        if (textoTituloFonte != null)
            textoTituloFonte.text = noticiaAtual.tituloFonteOficial;

        if (textoCorpoFonte != null)
            textoCorpoFonte.text = noticiaAtual.textoFonteOficial;

        if (imagemFonteUI != null)
        {
            if (noticiaAtual.imagemFonteOficial != null)
            {
                imagemFonteUI.gameObject.SetActive(true);
                imagemFonteUI.sprite = noticiaAtual.imagemFonteOficial;
            }
            else
            {
                imagemFonteUI.gameObject.SetActive(false);
            }
        }

        if (textoMancheteNoticia != null)
            textoMancheteNoticia.text = noticiaAtual.mancheteNoticia;

        if (textoCorpoNoticia != null)
            textoCorpoNoticia.text = noticiaAtual.corpoNoticia;

        if (imagemNoticiaUI != null)
        {
            if (noticiaAtual.imagemNoticia != null)
            {
                imagemNoticiaUI.gameObject.SetActive(true);
                imagemNoticiaUI.sprite = noticiaAtual.imagemNoticia;
            }
            else
            {
                imagemNoticiaUI.gameObject.SetActive(false);
            }
        }

        AtualizarUI();
    }

    public void AvaliarDecisao(bool escolheuLancar)
    {
        if (!jogoAtivo || DialogoEstaAtivo) return;

        bool acertou = (escolheuLancar == noticiaAtual.noticiaVerdadeira);

        if (!acertou)
        {
            tempoRestante = Mathf.Max(0f, tempoRestante - penalidadeErroSegundos);
            AtualizarUI();

            if (textoFeedbackErro != null)
            {
                textoFeedbackErro.gameObject.SetActive(true);
                textoFeedbackErro.text = $"Decisão incorreta! -{penalidadeErroSegundos:0}s. Tente novamente.";
            }

            if (tempoRestante <= 0f)
            {
                EncerrarJogo(false);
            }

            return;
        }

        noticiasChecadas++;
        CarregarProximaNoticia();
    }

    void AtualizarUI()
    {
        if (textoCronometro != null)
        {
            int minutos = Mathf.FloorToInt(tempoRestante / 60f);
            int segundos = Mathf.FloorToInt(tempoRestante % 60f);
            textoCronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        }

        if (textoContadorNoticias != null)
        {
            int numeroAtual = Mathf.Min(noticiasChecadas + 1, totalNoticias);
            textoContadorNoticias.text = $"{numeroAtual}/{totalNoticias}";
        }
    }

    void EncerrarJogo(bool venceu)
    {
        jogoAtivo = false;

        if (botaoLancar != null) botaoLancar.interactable = false;
        if (botaoRevisao != null) botaoRevisao.interactable = false;

        if (venceu)
        {
            if (painelVitoria != null) painelVitoria.SetActive(true);
        }
        else
        {
            if (painelDerrota != null) painelDerrota.SetActive(true);
        }
    }

    public void ContinuarJogo()
    {
        if (painelPause != null)
            painelPause.SetActive(false);

        Time.timeScale = 1f;
    }

    public void ReiniciarCena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarParaMapa()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaMapa);
    }
}