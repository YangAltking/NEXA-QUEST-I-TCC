using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class PortaSaidaTutorial : MonoBehaviour
{
    [Header("Aviso Visual (Exclamação / Botão E)")]
    [Tooltip("Arraste aqui o objeto do ícone 'E' que aparece quando o jogador pisa na porta.")]
    public GameObject iconeInteracao;

    [Header("Tela de Vitória (Quando concluiu tudo e apertou E na porta)")]
    [Tooltip("Arraste aqui o painel da Tela de Vitória deste mundo/tutorial.")]
    public GameObject painelVitoria;
    [Tooltip("Arraste aqui o botão da setinha para voltar à seleção de fases.")]
    public Button botaoVoltarVitoria;

    [Header("Painel de Aviso (Quando ainda faltam desafios/tutoriais)")]
    [Tooltip("Arraste aqui o painel de UI que avisa que a porta está trancada.")]
    public GameObject painelAvisoBloqueado;
    [Tooltip("Opcional: Arraste o TextMeshPro do painel se quiser definir o texto pelo Inspector.")]
    public TextMeshProUGUI textoAvisoBloqueado;
    [TextArea(2, 4)]
    public string mensagemBloqueado = "Conclua todos os tutoriais para sair!";
    [Tooltip("Opcional: Botão de 'OK / Fechar' dentro do painel de aviso.")]
    public Button botaoFecharAviso;

    [Header("Chaves Salvas dos 3 Desafios / Tutoriais (PlayerPrefs)")]
    public string chaveTutorial1 = "Tutorial1Concluido";
    public string chaveTutorial2 = "Tutorial2Concluido";
    public string chaveTutorial3 = "Tutorial3Concluido";

    [Header("Chave de Desbloqueio do Próximo Mundo")]
    public string chaveProximoMundoLiberado = "TutorialConcluido";

    [Header("Destino ao Clicar na Setinha da Vitória")]
    [Tooltip("Nome exato da cena de seleção de fases / mapa.")]
    public string nomeCenaDestino = "SelecaoFases";
    public Key teclaInteracao = Key.E;

    private bool jogadorNaPorta = false;
    private bool avisoAberto = false;
    private bool vitoriaAberta = false;
    private int frameQueAbriuPainel = -1;

    void Start()
    {
        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (painelVitoria != null)
            painelVitoria.SetActive(false);

        if (painelAvisoBloqueado != null)
            painelAvisoBloqueado.SetActive(false);

        if (botaoVoltarVitoria != null)
        {
            botaoVoltarVitoria.onClick.RemoveAllListeners();
            botaoVoltarVitoria.onClick.AddListener(VoltarParaSelecaoDeFases);
        }

        if (botaoFecharAviso != null)
        {
            botaoFecharAviso.onClick.RemoveAllListeners();
            botaoFecharAviso.onClick.AddListener(FecharPainelAviso);
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Se a Tela de Vitória já está aberta, aguarda o clique na setinha (ou Enter/Espaço, se quiser)
        if (vitoriaAberta) return;

        // 1. Se o painel de bloqueio estiver aberto, fecha com E, Espaço ou Enter
        if (avisoAberto && Time.frameCount != frameQueAbriuPainel)
        {
            if (Keyboard.current[teclaInteracao].wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame ||
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                FecharPainelAviso();
            }
            return;
        }

        // 2. Se o jogador está pisando na porta e apertou E
        if (jogadorNaPorta && !avisoAberto && Keyboard.current[teclaInteracao].wasPressedThisFrame)
        {
            if (TodosTutoriaisConcluidos())
            {
                AbrirTelaVitoria();
            }
            else
            {
                AbrirPainelAviso();
            }
        }
    }

    public bool TodosTutoriaisConcluidos()
    {
        bool t1 = PlayerPrefs.GetInt(chaveTutorial1, 0) == 1;
        bool t2 = PlayerPrefs.GetInt(chaveTutorial2, 0) == 1;
        bool t3 = PlayerPrefs.GetInt(chaveTutorial3, 0) == 1;

        return t1 && t2 && t3;
    }

    void AbrirTelaVitoria()
    {
        vitoriaAberta = true;
        frameQueAbriuPainel = Time.frameCount;

        // Já salva a liberação do próximo mundo assim que abre a vitória
        PlayerPrefs.SetInt(chaveProximoMundoLiberado, 1);
        PlayerPrefs.Save();

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        Time.timeScale = 0f;
    }

    public void VoltarParaSelecaoDeFases()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nomeCenaDestino);
    }

    void AbrirPainelAviso()
    {
        avisoAberto = true;
        frameQueAbriuPainel = Time.frameCount;

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (textoAvisoBloqueado != null)
            textoAvisoBloqueado.text = mensagemBloqueado;

        if (painelAvisoBloqueado != null)
            painelAvisoBloqueado.SetActive(true);

        Time.timeScale = 0f;
    }

    public void FecharPainelAviso()
    {
        avisoAberto = false;

        if (painelAvisoBloqueado != null)
            painelAvisoBloqueado.SetActive(false);

        Time.timeScale = 1f;

        if (jogadorNaPorta && iconeInteracao != null)
            iconeInteracao.SetActive(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.gameObject.name != "Player") return;

        jogadorNaPorta = true;

        if (!avisoAberto && !vitoriaAberta && iconeInteracao != null)
            iconeInteracao.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.gameObject.name != "Player") return;

        jogadorNaPorta = false;

        if (iconeInteracao != null)
            iconeInteracao.SetActive(false);

        if (avisoAberto)
            FecharPainelAviso();
    }
}